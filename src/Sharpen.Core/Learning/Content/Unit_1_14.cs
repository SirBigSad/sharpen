namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.14, Recursion: methods that call themselves on a smaller version of the same problem, the base case that stops
/// them and the recursive case that moves towards it, the call stack that keeps track of every call, the stack overflow
/// when it runs out of room, when a loop is the better tool, and the classic problems, ending with a cave explorer built
/// from recursive methods.
/// </summary>
internal static class Unit_1_14
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ThinkingRecursively(),
        BaseCaseAndRecursiveCase(),
        TheCallStack(),
        StackOverflow(),
        RecursionVsLoops(),
        ClassicProblems(),
        ProjectCaveExplorer(),
    ];

    private static LessonContent ThinkingRecursively() => new()
    {
        LessonId = "1.14.1",
        Concept = """
            Some problems have a smaller copy of themselves inside. Counting down from 3 means: say 3, then count down from 2. Counting down from 2 means: say 2, then count down from 1. Each time, what's left is the same job, only smaller. **Recursion** is solving a problem this way: a method calls itself on a smaller version of the same problem, again and again, until the problem is so small that the answer is obvious.

            Think of a set of nesting dolls. To find the smallest doll, open the one in front of you. If there's a doll inside, do exactly the same with that one. When you reach a doll that doesn't open, you've found it. You never need a new plan for the next doll: it's one plan, used on something smaller each time.

            Games are full of problems shaped like this: a countdown before a fight, a chest with a smaller chest inside, a cave where every chamber leads to more chambers, a quest made of smaller quests.

            **A method that calls itself:**

            ```
            Countdown(3);

            void Countdown(int n)
            {
                if (n == 0)
                {
                    Console.WriteLine("Charge!");
                }
                else
                {
                    Console.WriteLine(n);
                    Countdown(n - 1);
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

            - `Countdown(3);` at the top calls the method, as you've done since unit 1.7.
            - When n isn't 0, the method prints n and then calls `Countdown(n - 1)`: itself, with a number one smaller. A method that calls itself is **recursive**.
            - So `Countdown(3)` prints 3 and calls `Countdown(2)`, which prints 2 and calls `Countdown(1)`, which prints 1 and calls `Countdown(0)`.
            - `Countdown(0)` takes the other path. It prints `Charge!` and calls nothing more, so that's where the calls stop.
            - Every call has its own n, just as every call in lesson 1.7.7 had its own variables. While `Countdown(1)` runs, the n in `Countdown(3)` is still 3.

            **Answers can come from smaller answers.** A method that returns a value can call itself to get part of its answer. A goblin camp stacks its crates in rows: 4 crates on the bottom row, 3 on the row above, then 2, then 1 on top. The crates in a stack 4 rows high are the 4 in the bottom row, plus the crates in the 3 rows above it, which are a smaller stack of the same shape:

            ```
            int Crates(int rows)
            {
                if (rows == 0)
                {
                    return 0;
                }

                return rows + Crates(rows - 1);
            }
            ```

            `Crates(4)` is 4 + `Crates(3)`, which is 3 + `Crates(2)`, and so on down to `Crates(0)`, which is 0 with no more calls. Altogether that's 4 + 3 + 2 + 1 + 0, which is 10.

            **How to think recursively:**

            1. Find the smaller copy of the problem inside it. Counting down from 3 is "say 3, then count down from 2".
            2. Find the smallest version, which can be answered without calling the method again. Counting down from 0 is just "Charge!".
            3. Make sure every call moves closer to that smallest version. Here n is one smaller each time.
            4. Trust the smaller call. When you write `Countdown(n - 1)`, don't follow it all the way down in your head: assume it does its job, and check that your own part is right.

            Lesson 1.14.2 names the two parts every recursive method has.

            **Common mistakes:**

            - Calling the method with the same value, as in `Countdown(n);`. Nothing gets smaller, so the calls never stop, and the program crashes. Lesson 1.14.4 shows why. Until then, check that every call you write makes the problem smaller.
            - Leaving out the check for the smallest version. Without the `if`, the method calls itself forever too.
            - Calling the method and ignoring its answer. `Crates(rows - 1);` on a line of its own works out the smaller stack's crates and throws them away.
            """,
        UnderTheHood = """
            When a method calls itself, the computer does exactly what it does for any other call (lesson 1.7.8): it notes where to come back to, makes fresh parameters for the new call, and runs the method body from the top. A call to the same method isn't special in any way. That's why each call has its own n: `Countdown(3)` waits at its call, with its n still 3, while `Countdown(2)` runs with an n of 2. The calls share the method's code, and nothing else.

            You can watch it in the debugger (lesson 1.6.2). Put a breakpoint on the line `Console.WriteLine(n);` in Countdown, run, and tap Continue each time it pauses. It pauses three times, and the variables show n as 3, then 2, then 1, because each pause is in a different call.

            Mathematicians described things this way long before there were computers: the total of the numbers from 1 to 4 is 4, plus the total from 1 to 3. Recursion lets you write a description like that straight into code. For a countdown, a loop is just as easy, and lesson 1.14.5 compares the two. Recursion really earns its place with problems that branch, like a chamber with three passages leading out of it, each to more chambers. Lesson 1.14.6 shows those.
            """,
        Words =
        [
            new GlossaryWord("recursive", "Calling itself. A recursive method solves a problem by calling itself on a smaller version of the same problem."),
        ],
        Examples =
        [
            new WorkedExample(
                "Countdown to battle",
                """
                Countdown(3);

                void Countdown(int n)
                {
                    if (n == 0)
                    {
                        Console.WriteLine("Charge!");
                    }
                    else
                    {
                        Console.WriteLine(n);
                        Countdown(n - 1);
                    }
                }
                """,
                """
                This prints `3`, `2`, `1` and `Charge!`. Follow the calls:

                1. The top line calls `Countdown(3)`. n isn't 0, so it prints 3 and calls `Countdown(2)`.
                2. `Countdown(2)` prints 2 and calls `Countdown(1)`, which prints 1 and calls `Countdown(0)`.
                3. In `Countdown(0)`, n is 0, so it prints `Charge!` and makes no call. The calls stop there.

                One short method did the whole countdown, because every number after the first is the same job, one smaller.

                **Try this:** change the first line to `Countdown(5);`. The method doesn't change at all, and it counts down from 5.
                """),
            new WorkedExample(
                "A row of stars",
                """
                Stars(5);
                Stars(2);

                void Stars(int count)
                {
                    if (count == 0)
                    {
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.Write("*");
                        Stars(count - 1);
                    }
                }
                """,
                """
                This prints a row of five stars, and under it a row of two.

                To draw 5 stars, `Stars(5)` draws one with `Console.Write` and leaves the other 4 to `Stars(4)`. That call draws one and leaves 3, and so on. `Stars(0)` has no stars left to draw, so it just ends the line with `Console.WriteLine()`. Then `Stars(2)` starts a fresh row.

                Every call uses Write, which stays on the same line (lesson 1.1.3), so all the stars from one row end up together.

                **Try this:** draw the stars with `#` instead, and add a third row of 8.
                """),
            new WorkedExample(
                "Crates in a stack",
                """
                Console.WriteLine($"4 rows: {Crates(4)} crates");
                Console.WriteLine($"7 rows: {Crates(7)} crates");

                int Crates(int rows)
                {
                    if (rows == 0)
                    {
                        return 0;
                    }

                    return rows + Crates(rows - 1);
                }
                """,
                """
                This prints `4 rows: 10 crates` and `7 rows: 28 crates`.

                `Crates(4)` needs the crates in a stack of 3 rows, so it calls `Crates(3)`, and waits for the answer. That call waits for `Crates(2)`, and so on down to `Crates(0)`, which returns 0 straight away. Then the answers come back: `Crates(1)` is 1 + 0, `Crates(2)` is 2 + 1, `Crates(3)` is 3 + 3, and `Crates(4)` is 4 + 6, which is 10.

                **Try this:** add a line that prints the crates in a stack of 10 rows. Work out the answer first: 10 + 9 + 8 and so on.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Shout(2);

                void Shout(int n)
                {
                    if (n == 0)
                    {
                        Console.WriteLine("Go!");
                    }
                    else
                    {
                        Console.WriteLine("Ready");
                        Shout(n - 1);
                    }
                }
                """,
                "What does this print?",
                ["Ready, Ready, then Go!", "Ready, then Go!", "Ready and Ready, with no Go!", "Go!, then Ready, Ready"],
                0,
                "Shout(2) and Shout(1) each print Ready and call Shout with one less. Shout(0) prints Go! and makes no more calls."),
            new PredictQuestion(
                """
                Console.WriteLine(Crates(3));

                int Crates(int rows)
                {
                    if (rows == 0)
                    {
                        return 0;
                    }

                    return rows + Crates(rows - 1);
                }
                """,
                "What does this print?",
                ["6", "3", "0", "9"],
                0,
                "Crates(3) is 3 + Crates(2), which is 2 + Crates(1), which is 1 + Crates(0), which is 0. So it's 3 + 2 + 1 + 0, which is 6."),
            new PredictQuestion(
                """
                Countdown(5);

                void Countdown(int n)
                {
                    if (n == 0)
                    {
                        Console.WriteLine("Charge!");
                    }
                    else
                    {
                        Console.WriteLine(n);
                        Countdown(n - 1);
                    }
                }
                """,
                "Countdown(5) prints 5. Which call does it make next?",
                ["Countdown(4)", "Countdown(5), again", "Countdown(0)", "None: the method has finished"],
                0,
                "The call passes n - 1, and n is 5 in this call, so the next call is Countdown(4): the same job, one smaller."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Finish the countdown",
                Prompt = """
                    `Countdown` prints its number but never calls itself, so it stops after `3`. Add the line that calls `Countdown` with a number one smaller, so the program prints:

                    ```text
                    3
                    2
                    1
                    Charge!
                    ```
                    """,
                StarterCode = """
                    Countdown(3);

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("Charge!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            // Call Countdown here, with a number one smaller.
                        }
                    }
                    """,
                ExpectedOutput = "3\n2\n1\nCharge!",
                MustContain = ["Countdown(n - 1)"],
                Hint = "The call goes just after the WriteLine: the method's own name, with n - 1 in the brackets, and a semicolon.",
                Solution = """
                    Countdown(3);

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("Charge!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Countdown(n - 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Count down from 5",
                Prompt = """
                    Write a recursive method `void Countdown(int n)`. When n is 0, it prints `Fight!`. Otherwise it prints n and calls `Countdown(n - 1)`. Call it with 5, so the program prints:

                    ```text
                    5
                    4
                    3
                    2
                    1
                    Fight!
                    ```
                    """,
                ExpectedOutput = "5\n4\n3\n2\n1\nFight!",
                MustContain = ["void Countdown(int n)", "Countdown(n - 1)"],
                MustNotContain = ["for (", "while ("],
                Hint = "Use the lesson's shape: an if for n == 0 that prints Fight!, and an else that prints n and makes the smaller call.",
                Solution = """
                    Countdown(5);

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("Fight!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Countdown(n - 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A row of stars",
                Prompt = """
                    Write a recursive method `void Stars(int count)` that draws a row of `count` stars on one line. When count is 0, it ends the line with `Console.WriteLine();`. Otherwise it writes one `*` with `Console.Write` and calls `Stars(count - 1)` for the rest. Draw a row of 6 and then a row of 3:

                    ```text
                    ******
                    ***
                    ```
                    """,
                ExpectedOutput = "******\n***",
                MustContain = ["void Stars(int count)", "Stars(count - 1)"],
                MustNotContain = ["for (", "while (", "**"],
                Hint = "Each call draws just one star. The call for count 0 has nothing left to draw, so it finishes the line.",
                Solution = """
                    Stars(6);
                    Stars(3);

                    void Stars(int count)
                    {
                        if (count == 0)
                        {
                            Console.WriteLine();
                        }
                        else
                        {
                            Console.Write("*");
                            Stars(count - 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e4",
                Tier = ExerciseTier.Core,
                Title = "All the crates",
                Prompt = """
                    `Crates` should add up the crates in a stack: `rows` crates in the bottom row, plus the crates in the smaller stack above it. Right now it only counts the bottom row. Change its last line so the program prints:

                    ```text
                    10
                    55
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Crates(4));
                    Console.WriteLine(Crates(10));

                    int Crates(int rows)
                    {
                        if (rows == 0)
                        {
                            return 0;
                        }

                        return rows;
                    }
                    """,
                ExpectedOutput = "10\n55",
                MustContain = ["Crates(rows - 1)"],
                Hint = "The crates above the bottom row are Crates(rows - 1). Add them to this row's crates.",
                Solution = """
                    Console.WriteLine(Crates(4));
                    Console.WriteLine(Crates(10));

                    int Crates(int rows)
                    {
                        if (rows == 0)
                        {
                            return 0;
                        }

                        return rows + Crates(rows - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: add them up",
                Prompt = """
                    Without looking back, write a recursive method `int SumTo(int n)` that adds up the whole numbers from 1 to n. The smallest version is an n of 0, whose total is 0. Print the totals for 5 and for 100:

                    ```text
                    15
                    5050
                    ```
                    """,
                ExpectedOutput = "15\n5050",
                MustContain = ["SumTo(n - 1)"],
                MustNotContain = ["for (", "while (", "5050"],
                Hint = "The total from 1 to n is n plus the total from 1 to n - 1. When n is 0, return 0.",
                Solution = """
                    Console.WriteLine(SumTo(5));
                    Console.WriteLine(SumTo(100));

                    int SumTo(int n)
                    {
                        if (n == 0)
                        {
                            return 0;
                        }

                        return n + SumTo(n - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Slimes split",
                Prompt = """
                    A slime splits in half when it's hit, and the halves split again, until they're too small. Write a recursive method `void Split(int size)`. When size is 1 or less, it prints `A slime of size 1 can't split.`, with its own size in place of the 1. Otherwise it prints `A slime of size 16 splits.`, again with its own size, and calls `Split(size / 2)`. Call `Split(16)` and then `Split(12)`:

                    ```text
                    A slime of size 16 splits.
                    A slime of size 8 splits.
                    A slime of size 4 splits.
                    A slime of size 2 splits.
                    A slime of size 1 can't split.
                    A slime of size 12 splits.
                    A slime of size 6 splits.
                    A slime of size 3 splits.
                    A slime of size 1 can't split.
                    ```

                    Here the problem gets smaller by halving, not by taking 1 away. Halving 3 gives 1, because integer division drops the half (lesson 1.10.1).
                    """,
                ExpectedOutput = "A slime of size 16 splits.\nA slime of size 8 splits.\nA slime of size 4 splits.\nA slime of size 2 splits.\nA slime of size 1 can't split.\nA slime of size 12 splits.\nA slime of size 6 splits.\nA slime of size 3 splits.\nA slime of size 1 can't split.",
                MustContain = ["Split(size / 2)"],
                MustNotContain = ["for (", "while ("],
                Hint = "Use $\"...\" with {size} for both messages. The if checks size <= 1; the else prints the split message and makes the smaller call.",
                Solution = """
                    Split(16);
                    Split(12);

                    void Split(int size)
                    {
                        if (size <= 1)
                        {
                            Console.WriteLine($"A slime of size {size} can't split.");
                        }
                        else
                        {
                            Console.WriteLine($"A slime of size {size} splits.");
                            Split(size / 2);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count down in fives",
                Prompt = """
                    This countdown goes down one at a time. Change its recursive call so it counts down in fives, and prints:

                    ```text
                    20
                    15
                    10
                    5
                    Charge!
                    ```
                    """,
                StarterCode = """
                    Countdown(20);

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("Charge!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Countdown(n - 1);
                        }
                    }
                    """,
                ExpectedOutput = "20\n15\n10\n5\nCharge!",
                MustContain = ["Countdown(n - 5)"],
                Hint = "Only the number in the recursive call changes. From 20, steps of 5 land exactly on 0.",
                Solution = """
                    Countdown(20);

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("Charge!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Countdown(n - 5);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Up the tower",
                Prompt = """
                    The stairs up to the wizard's study are drawn one step per line, each a `#` longer than the last. Write a recursive method `void Stairs(int step, int top)`. While step is no bigger than top, it prints a line of `step` # signs and calls `Stairs(step + 1, top)`. Once step goes past top, it does nothing, so the calls stop. Call `Stairs(1, 4)`:

                    ```text
                    #
                    ##
                    ###
                    ####
                    ```

                    The numbers go up, but the problem still gets smaller: the steps left to draw, from step to top, are one fewer on each call. `"".PadRight(step, '#')` makes a line of step # signs (lesson 1.9.11).
                    """,
                ExpectedOutput = "#\n##\n###\n####",
                MustContain = ["Stairs(step + 1, top)"],
                MustNotContain = ["for (", "while ("],
                Hint = "One if is enough: if (step <= top), print the line and make the call. When it's false, the method simply ends.",
                Solution = """
                    Stairs(1, 4);

                    void Stairs(int step, int top)
                    {
                        if (step <= top)
                        {
                            Console.WriteLine("".PadRight(step, '#'));
                            Stairs(step + 1, top);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Poison over time",
                Prompt = """
                    A poison deals its damage, then grows weaker: the next turn it deals half as much, rounded down, and so on until it deals 0. Write a recursive method `int PoisonTotal(int damage)` that returns the total damage over all the turns. When damage is 0, the total is 0. Otherwise it's damage plus the total for `damage / 2`. Print the totals for a poison of 20 and a poison of 7:

                    ```text
                    A poison of 20 deals 38 in total.
                    A poison of 7 deals 11 in total.
                    ```

                    Check the first by hand: 20 + 10 + 5 + 2 + 1 is 38.
                    """,
                ExpectedOutput = "A poison of 20 deals 38 in total.\nA poison of 7 deals 11 in total.",
                MustContain = ["PoisonTotal(damage / 2)"],
                MustNotContain = ["for (", "while (", "38"],
                Hint = "It has the same shape as Crates: return 0 when damage is 0, and otherwise return damage + PoisonTotal(damage / 2).",
                Solution = """
                    Console.WriteLine($"A poison of 20 deals {PoisonTotal(20)} in total.");
                    Console.WriteLine($"A poison of 7 deals {PoisonTotal(7)} in total.");

                    int PoisonTotal(int damage)
                    {
                        if (damage == 0)
                        {
                            return 0;
                        }

                        return damage + PoisonTotal(damage / 2);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.1.d1",
                Prompt = """
                    This countdown should print:

                    ```text
                    3
                    2
                    1
                    Charge!
                    ```

                    But it prints only `Charge!`. Fix it.
                    """,
                BrokenCode = """
                    Countdown(3);

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine(n);
                            Countdown(n - 1);
                        }
                        else
                        {
                            Console.WriteLine("Charge!");
                        }
                    }
                    """,
                ExpectedOutput = "3\n2\n1\nCharge!",
                Hint = "Which value of n is the smallest version, where the calls should stop? The other path is the one that should print n and call itself.",
                Solution = """
                    Countdown(3);

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("Charge!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Countdown(n - 1);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is recursion?",
                null,
                ["A method solving a problem by calling itself on a smaller version of the same problem", "A loop written inside a method", "Two methods with the same name", "Running a program twice to check it"],
                0,
                "A recursive method hands a smaller copy of its problem to another call of itself, until the problem is small enough to answer directly."),
            new QuizQuestion(
                "What's wrong with this method?",
                """
                void Countdown(int n)
                {
                    if (n == 0)
                    {
                        Console.WriteLine("Charge!");
                    }
                    else
                    {
                        Console.WriteLine(n);
                        Countdown(n);
                    }
                }
                """,
                ["It calls itself with the same n, so the problem never gets smaller and the calls never stop", "Nothing: it counts down from n", "It should call Countdown(n + 1)", "A method isn't allowed to call itself"],
                0,
                "Every call must move closer to the smallest version. Countdown(n) hands the next call exactly the same problem, forever."),
            new QuizQuestion(
                "Countdown(3) has just called Countdown(2). What is n in Countdown(3) now?",
                null,
                ["Still 3: every call has its own n", "2, because the newest call changed it", "0", "Nothing: it lost its n when it made the call"],
                0,
                "Each call gets its own parameters, as with any method call. Countdown(2) has an n of its own, and Countdown(3)'s is untouched."),
            new QuizQuestion(
                "Why must each recursive call work on a smaller problem?",
                null,
                ["So the calls keep moving towards the smallest version, where they stop", "Because C# only allows smaller numbers as arguments", "To make the output shorter", "So the compiler can find the method"],
                0,
                "If the problem never shrinks, the smallest version is never reached, and the method keeps calling itself."),
            new QuizQuestion(
                "What does Crates(2) return?",
                """
                int Crates(int rows)
                {
                    if (rows == 0)
                    {
                        return 0;
                    }

                    return rows + Crates(rows - 1);
                }
                """,
                ["3", "2", "1", "0"],
                0,
                "Crates(2) is 2 + Crates(1), and Crates(1) is 1 + Crates(0), which is 0. So it's 2 + 1 + 0, which is 3."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.1.c1", "What is recursion?", "Solving a problem with a method that calls itself on a smaller version of the same problem."),
            new RecapCard("1.14.1.c2", "What stops a recursive method calling itself forever?", "A check for the smallest version of the problem, which is answered without another call. Every call must move closer to it."),
            new RecapCard("1.14.1.c3", "Do the calls of a recursive method share their parameters?", "No. Each call has its own, just like any other method call."),
            new RecapCard("1.14.1.c4", "How do you count down from 3, thinking recursively?", "Say 3, then count down from 2: the same job, one smaller."),
        ],
    };

    private static LessonContent BaseCaseAndRecursiveCase() => new()
    {
        LessonId = "1.14.2",
        Concept = """
            Every recursive method in the last lesson had two paths through it: one that answered straight away, and one that called the method again. Those two paths have names, and once you look for them on purpose, writing a recursive method becomes a recipe.

            **The two parts:**

            - The **base case** is the simplest version of the problem, answered straight away, with no more calls. It's what stops the recursion. In Countdown, it's an n of 0, which just prints `Charge!`.
            - The **recursive case** is the part that calls the method itself on a smaller problem, and uses what that call does or gives back. In Countdown, it prints n and calls `Countdown(n - 1)`.

            Think of climbing down a ladder. If your feet are on the ground, you're done: that's the base case. If not, step down one rung, then climb down the rest of the ladder: that's the recursive case. The rest of the ladder is a shorter ladder, so every step brings the ground closer.

            **A recursive method, part by part.** A rune's power doubles with each level, and a level 0 rune has a power of 1:

            ```
            Console.WriteLine(RunePower(3));

            int RunePower(int level)
            {
                if (level == 0)
                {
                    return 1;
                }

                return 2 * RunePower(level - 1);
            }
            ```

            ```text
            8
            ```

            - `if (level == 0)` checks for the base case first, and `return 1;` answers it, with no call.
            - `return 2 * RunePower(level - 1);` is the recursive case. It asks for the power one level down, and doubles it.
            - `RunePower(3)` is 2 × `RunePower(2)`, which is 2 × `RunePower(1)`, which is 2 × `RunePower(0)`, which is 1. Doubling on the way back gives 2, then 4, then 8.

            **Writing one, step by step:**

            1. Write the base case first. Ask: what's the simplest input, and what's its answer without any more calls?
            2. Write the recursive case. Ask: if I had the answer for a slightly smaller problem, how would I finish the job? Call the method for that smaller problem, and use its answer.
            3. Check that every recursive call moves towards the base case.
            4. Check that every input reaches it. If a call could jump past the base case, test with `<=` instead of `==`: `n <= 0` catches 0 and every number below it.

            **Smaller doesn't have to mean a smaller number.** Text gets smaller when you leave off its first character with `Substring(1)`, and its base case is empty text. This method counts the `g` characters, the gold, in a row of a map:

            ```
            int CountGold(string row)
            {
                if (row.Length == 0)
                {
                    return 0;
                }

                int here = row[0] == 'g' ? 1 : 0;
                return here + CountGold(row.Substring(1));
            }
            ```

            `CountGold("g.g")` is 1 + `CountGold(".g")`, which is 0 + `CountGold("g")`, which is 1 + `CountGold("")`, which is 0: 2 gold in all. An array works the same way: pass along the index you've reached, add 1 on each call, and the base case is the index reaching the array's Length.

            **Common mistakes:**

            - A method that returns a value, with no return for its base case: **CS0161**, `not all code paths return a value`. When the `if` doesn't run, the method reaches its end with no answer to give back.
            - A base case that can be jumped over. With `if (n == 0)` and a call to `Hop(n - 2)`, `Hop(5)` goes 5, 3, 1, -1 and on, never landing on 0, so it never stops. `n <= 0` fixes it.
            - A wrong answer in the base case. Every other answer is built from it, so if RunePower's base case returned 0, every answer would be 0.
            - Calling the method but not using its answer. `RunePower(level - 1);` on a line of its own works out the smaller answer and throws it away.
            """,
        UnderTheHood = """
            Why can you trust the smaller call? Think of a row of dominoes. If the first one falls, and every domino knocks over the next one, then every domino falls, however long the row is. Recursion works the same way. If the base case gives the right answer, and the recursive case gives the right answer whenever the smaller call does, then every answer is right: `RunePower(0)` is right, so `RunePower(1)` is, so `RunePower(2)` is, and so on up. That's why you only ever need to check two things, never every call.

            The compiler checks part of this for you: every path through a method that returns a value must end in a return, or you get CS0161. It can't check the rest: that the base case is reachable, and that its answer is right. A base case that's never reached breaks none of C#'s rules, so the program compiles and runs, and nothing stops the calls. Lesson 1.14.4 shows what happens then.

            Some problems need more than one base case. A method that steps down two at a time, for example, might finish on 0 or on 1, and each needs its own answer. Lesson 1.14.6 meets a famous method with two base cases.
            """,
        Examples =
        [
            new WorkedExample(
                "The rune's power",
                """
                for (int level = 0; level <= 4; level++)
                {
                    Console.WriteLine($"Level {level}: power {RunePower(level)}");
                }

                int RunePower(int level)
                {
                    // Base case: a level 0 rune has power 1.
                    if (level == 0)
                    {
                        return 1;
                    }

                    // Recursive case: double the power one level down.
                    return 2 * RunePower(level - 1);
                }
                """,
                """
                This prints the powers for levels 0 to 4: 1, 2, 4, 8 and 16.

                The comments label the two parts. For level 0, the base case answers at once. For level 4, the recursive case asks for level 3's power, which asks for level 2's, and so on down to the base case. Each answer comes back doubled.

                **Try this:** change the base case to `return 3;`. Every power changes, to 3, 6, 12, 24 and 48, because every answer is built from the base case's.
                """),
            new WorkedExample(
                "Gold on the map",
                """
                Console.WriteLine(CountGold("..g..gg."));
                Console.WriteLine(CountGold("....."));

                int CountGold(string row)
                {
                    if (row.Length == 0)
                    {
                        return 0;
                    }

                    int here = row[0] == 'g' ? 1 : 0;
                    return here + CountGold(row.Substring(1));
                }
                """,
                """
                This prints `3`, then `0`.

                - The base case is empty text, which has no gold.
                - The recursive case looks at the first character, `row[0]`. `here` is 1 if it's a `g` and 0 if not, using the conditional operator from lesson 1.12.1.
                - `row.Substring(1)` is the rest of the row, one character shorter, so every call is closer to empty text.

                **Try this:** count the dots instead of the gold. Only the character in single quotes needs to change.
                """),
            new WorkedExample(
                "Adding up the loot",
                """
                int[] loot = [12, 30, 5, 8];
                Console.WriteLine($"Total: {Total(loot, 0)} gold");

                int Total(int[] values, int index)
                {
                    if (index == values.Length)
                    {
                        return 0;
                    }

                    return values[index] + Total(values, index + 1);
                }
                """,
                """
                This prints `Total: 55 gold`.

                The array itself never gets smaller. What gets smaller is the part still to add up: from `index` to the end. `Total(loot, 0)` is 12 plus the total from index 1, which is 30 plus the total from index 2, and so on. When index reaches 4, the array's Length, there's nothing left, and the base case returns 0.

                **Try this:** call `Total(loot, 2)`. It adds up only the last two values: 13.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int RunePower(int level)
                {
                    if (level == 0)
                    {
                        return 1;
                    }

                    return 2 * RunePower(level - 1);
                }
                """,
                "Which line is the base case's answer?",
                ["return 1;", "return 2 * RunePower(level - 1);", "if (level == 0)", "int RunePower(int level)"],
                0,
                "The base case answers the simplest input straight away. return 1; gives level 0's answer without another call. The other return is the recursive case."),
            new PredictQuestion(
                """
                void Hop(int n)
                {
                    if (n == 0)
                    {
                        Console.WriteLine("Landed!");
                    }
                    else
                    {
                        Console.WriteLine(n);
                        Hop(n - 2);
                    }
                }
                """,
                "Which of these calls would never stop?",
                ["Hop(5)", "Hop(4)", "Hop(0)", "Hop(2)"],
                0,
                "From 5, the calls go 5, 3, 1, -1 and on, jumping straight past 0, so the base case is never reached. From an even number they land on 0. With n <= 0, every call would stop."),
            new PredictQuestion(
                """
                Console.WriteLine(RunePower(3));

                int RunePower(int level)
                {
                    if (level == 0)
                    {
                        return 0;
                    }

                    return 2 * RunePower(level - 1);
                }
                """,
                "The base case gives the wrong answer. What does this print?",
                ["0", "8", "6", "1"],
                0,
                "Every answer is built from the base case's. RunePower(0) is 0, and doubling 0 gives 0, again and again."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Add the base case",
                Prompt = """
                    This program won't compile: **CS0161**, `not all code paths return a value`. When level is 0, the `if` doesn't run, and the method reaches its end with no answer. Add the base case, so a level 0 rune has a power of 1, and the program prints:

                    ```text
                    8
                    1
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(RunePower(3));
                    Console.WriteLine(RunePower(0));

                    int RunePower(int level)
                    {
                        if (level > 0)
                        {
                            return 2 * RunePower(level - 1);
                        }
                    }
                    """,
                ExpectedOutput = "8\n1",
                MustContain = ["RunePower(level - 1)"],
                Hint = "When level isn't above 0, the method needs an answer of its own. Add a return after the if's closing brace.",
                Solution = """
                    Console.WriteLine(RunePower(3));
                    Console.WriteLine(RunePower(0));

                    int RunePower(int level)
                    {
                        if (level > 0)
                        {
                            return 2 * RunePower(level - 1);
                        }

                        return 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The storm rune",
                Prompt = """
                    A storm rune triples its power with each level, and a level 0 storm rune has a power of 1. Write a recursive method `int StormPower(int level)`: the base case is level 0, and the recursive case is 3 times the power one level down. Print levels 0 to 4 with a for loop:

                    ```text
                    Level 0: 1
                    Level 1: 3
                    Level 2: 9
                    Level 3: 27
                    Level 4: 81
                    ```
                    """,
                ExpectedOutput = "Level 0: 1\nLevel 1: 3\nLevel 2: 9\nLevel 3: 27\nLevel 4: 81",
                MustContain = ["StormPower(level - 1)"],
                MustNotContain = ["Math.Pow", "81"],
                Hint = "Write the base case first: if level is 0, return 1. Then return 3 times StormPower(level - 1).",
                Solution = """
                    for (int level = 0; level <= 4; level++)
                    {
                        Console.WriteLine($"Level {level}: {StormPower(level)}");
                    }

                    int StormPower(int level)
                    {
                        if (level == 0)
                        {
                            return 1;
                        }

                        return 3 * StormPower(level - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Down the tower stairs",
                Prompt = """
                    A goblin leaps down the tower stairs two at a time. Write a recursive method `void Hop(int step)`. When step is 0 or less, it prints `Landed!`. Otherwise it prints the step and calls `Hop(step - 2)`. Test the base case with `step <= 0`, so it works whether the goblin starts on an odd step or an even one. Call `Hop(7)` and then `Hop(6)`:

                    ```text
                    7
                    5
                    3
                    1
                    Landed!
                    6
                    4
                    2
                    Landed!
                    ```
                    """,
                ExpectedOutput = "7\n5\n3\n1\nLanded!\n6\n4\n2\nLanded!",
                MustContain = ["step <= 0", "Hop(step - 2)"],
                Hint = "From 7, the calls go 7, 5, 3, 1 and then -1. With step <= 0, -1 is caught by the base case too.",
                Solution = """
                    Hop(7);
                    Hop(6);

                    void Hop(int step)
                    {
                        if (step <= 0)
                        {
                            Console.WriteLine("Landed!");
                        }
                        else
                        {
                            Console.WriteLine(step);
                            Hop(step - 2);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e4",
                Tier = ExerciseTier.Core,
                Title = "One crate too many",
                Prompt = """
                    `Crates` should count the crates in a stack, so 4 rows is 4 + 3 + 2 + 1, which is 10. But every answer comes out one too big, because the base case gives the wrong answer: a stack of no rows has no crates. Fix the base case so the program prints:

                    ```text
                    10
                    1
                    0
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Crates(4));
                    Console.WriteLine(Crates(1));
                    Console.WriteLine(Crates(0));

                    int Crates(int rows)
                    {
                        if (rows == 0)
                        {
                            return 1;
                        }

                        return rows + Crates(rows - 1);
                    }
                    """,
                ExpectedOutput = "10\n1\n0",
                Hint = "Every answer is built on the base case's answer. How many crates are in a stack with no rows?",
                Solution = """
                    Console.WriteLine(Crates(4));
                    Console.WriteLine(Crates(1));
                    Console.WriteLine(Crates(0));

                    int Crates(int rows)
                    {
                        if (rows == 0)
                        {
                            return 0;
                        }

                        return rows + Crates(rows - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Gold in a row",
                Prompt = """
                    Write a recursive method `int CountGold(string row)` that counts the `g` characters in a row of a map. The base case is empty text, which has no gold. The recursive case looks at the first character, `row[0]`, and adds the gold in the rest of the row, `row.Substring(1)`. Print the gold in the rows `g..g.gg` and `......`:

                    ```text
                    Row 1: 4 gold
                    Row 2: 0 gold
                    ```
                    """,
                ExpectedOutput = "Row 1: 4 gold\nRow 2: 0 gold",
                MustContain = ["CountGold(row.Substring(1))"],
                MustNotContain = ["for (", "foreach", "while ("],
                Hint = "Base case: if row.Length is 0, return 0. Then work out 1 or 0 for the first character, and add CountGold of the rest.",
                Solution = """
                    Console.WriteLine($"Row 1: {CountGold("g..g.gg")} gold");
                    Console.WriteLine($"Row 2: {CountGold("......")} gold");

                    int CountGold(string row)
                    {
                        if (row.Length == 0)
                        {
                            return 0;
                        }

                        int here = row[0] == 'g' ? 1 : 0;
                        return here + CountGold(row.Substring(1));
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: total the loot",
                Prompt = """
                    Without looking back, write a recursive method `int Total(int[] values, int index)` that adds up an array from `index` to the end. The base case is index reaching the array's Length, with a total of 0. Use it on a bag of loot worth `[7, 20, 3, 15]`, adding up the whole bag and then only from index 2:

                    ```text
                    Whole bag: 45
                    From index 2: 18
                    ```
                    """,
                ExpectedOutput = "Whole bag: 45\nFrom index 2: 18",
                MustContain = ["index + 1"],
                MustNotContain = ["for (", "foreach", "while (", "45"],
                Hint = "The recursive case is values[index] plus the total from index + 1.",
                Solution = """
                    int[] loot = [7, 20, 3, 15];
                    Console.WriteLine($"Whole bag: {Total(loot, 0)}");
                    Console.WriteLine($"From index 2: {Total(loot, 2)}");

                    int Total(int[] values, int index)
                    {
                        if (index == values.Length)
                        {
                            return 0;
                        }

                        return values[index] + Total(values, index + 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Lit or dark: two base cases",
                Prompt = """
                    Lanterns line a corridor, numbered from 0. Lantern 0 is lit, lantern 1 is dark, and every lantern after that matches the one two before it. Write a recursive method `bool IsLit(int lantern)` with two base cases, for lanterns 0 and 1, and a recursive case that asks about `lantern - 2`. Print whether lanterns 6 and 9 are lit:

                    ```text
                    Lantern 6: lit
                    Lantern 9: dark
                    ```
                    """,
                ExpectedOutput = "Lantern 6: lit\nLantern 9: dark",
                MustContain = ["IsLit(lantern - 2)"],
                MustNotContain = ["%"],
                Hint = "Two ifs before the recursive case: lantern 0 returns true, lantern 1 returns false. To print the words, store IsLit(6) ? \"lit\" : \"dark\" in a string first.",
                Solution = """
                    string six = IsLit(6) ? "lit" : "dark";
                    string nine = IsLit(9) ? "lit" : "dark";
                    Console.WriteLine($"Lantern 6: {six}");
                    Console.WriteLine($"Lantern 9: {nine}");

                    bool IsLit(int lantern)
                    {
                        if (lantern == 0)
                        {
                            return true;
                        }

                        if (lantern == 1)
                        {
                            return false;
                        }

                        return IsLit(lantern - 2);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The dwarven lock",
                Prompt = """
                    A dwarven lock shows a number. Its code comes from adding up the number's digits, then adding up the digits of that, until only one digit is left. 4729 gives 4 + 7 + 2 + 9, which is 22, and 22 gives 2 + 2, which is 4.

                    Write two recursive methods:

                    - `int DigitSum(int number)`. The base case is a number below 10, which is its own digit sum. Otherwise it's the last digit, `number % 10`, plus the digit sum of the rest, `number / 10`.
                    - `int LockCode(int number)`. The base case is a number below 10, which is the code. Otherwise it's the lock code of the number's digit sum.

                    Print the codes for 4729 and 98765:

                    ```text
                    Lock 4729: code 4
                    Lock 98765: code 8
                    ```
                    """,
                ExpectedOutput = "Lock 4729: code 4\nLock 98765: code 8",
                MustContain = ["DigitSum(number / 10)"],
                MustNotContain = ["for (", "while ("],
                Hint = "DigitSum(4729) is 9 + DigitSum(472). LockCode's recursive case is a call inside a call: LockCode(DigitSum(number)).",
                Solution = """
                    Console.WriteLine($"Lock 4729: code {LockCode(4729)}");
                    Console.WriteLine($"Lock 98765: code {LockCode(98765)}");

                    int DigitSum(int number)
                    {
                        if (number < 10)
                        {
                            return number;
                        }

                        return number % 10 + DigitSum(number / 10);
                    }

                    int LockCode(int number)
                    {
                        if (number < 10)
                        {
                            return number;
                        }

                        return LockCode(DigitSum(number));
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.2.d1",
                Prompt = """
                    `Crates` should add up a stack of crates, 4 + 3 + 2 + 1, and print:

                    ```text
                    Crates in 4 rows: 10
                    ```

                    But it prints `Crates in 4 rows: 4`. The recursive case does call the method: look at what happens to its answer.
                    """,
                BrokenCode = """
                    Console.WriteLine($"Crates in 4 rows: {Crates(4)}");

                    int Crates(int rows)
                    {
                        if (rows == 0)
                        {
                            return 0;
                        }

                        Crates(rows - 1);
                        return rows;
                    }
                    """,
                ExpectedOutput = "Crates in 4 rows: 10",
                Hint = "The smaller stack's crates come back from the call, but nothing stores or uses them. Add them to this row's crates in the return.",
                Solution = """
                    Console.WriteLine($"Crates in 4 rows: {Crates(4)}");

                    int Crates(int rows)
                    {
                        if (rows == 0)
                        {
                            return 0;
                        }

                        return rows + Crates(rows - 1);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is the base case?",
                null,
                ["The simplest version of the problem, answered straight away with no more calls", "The first call the program makes", "The part that calls the method again", "The biggest input the method can handle"],
                0,
                "The base case is where the recursion stops: an input so simple that the method answers it without calling itself."),
            new QuizQuestion(
                "What does the recursive case do?",
                null,
                ["Calls the method on a smaller problem, and uses what comes back", "Answers the problem straight away", "Stops the recursion", "Checks the input is valid"],
                0,
                "The recursive case hands a smaller problem to another call, then finishes the job with its answer, as in 2 * RunePower(level - 1)."),
            new QuizQuestion(
                "Why is n <= 0 often a safer base case than n == 0?",
                null,
                ["It also catches numbers below 0, so a call that jumps past 0 still stops", "It runs faster", "The compiler insists on it", "It makes the method's answers bigger"],
                0,
                "If the steps can skip 0, or the input starts below it, n == 0 is never true. n <= 0 stops the calls either way."),
            new QuizQuestion(
                "This method won't compile. Which error does it get?",
                """
                int Power(int level)
                {
                    if (level > 0)
                    {
                        return 2 * Power(level - 1);
                    }
                }
                """,
                ["CS0161: not all code paths return a value", "CS1002: ; expected", "CS0103: The name 'Power' does not exist in the current context", "None: it compiles"],
                0,
                "When level is 0 or less, the if doesn't run and the method ends without a return. The missing return is the base case."),
            new QuizQuestion(
                "By mistake, RunePower's base case returns 0 instead of 1. What does RunePower(5) give?",
                null,
                ["0", "32", "10", "1"],
                0,
                "Every answer is built from the base case's answer. Doubling 0 always gives 0."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.2.c1", "What is the base case?", "The simplest version of the problem, answered straight away with no more calls. It stops the recursion."),
            new RecapCard("1.14.2.c2", "What is the recursive case?", "The part that calls the method on a smaller problem and uses what comes back."),
            new RecapCard("1.14.2.c3", "Which part do you write first?", "The base case: the simplest input and its answer. Then the recursive case, which moves towards it."),
            new RecapCard("1.14.2.c4", "What does CS0161 usually mean in a recursive method?", "Not all code paths return a value: the base case has no return."),
        ],
    };

    private static LessonContent TheCallStack() => new()
    {
        LessonId = "1.14.3",
        Concept = """
            Lesson 1.7.8 said the computer keeps a list of the calls that are running, so it knows where to go back to when each one finishes. With recursion, that list explains almost everything: one method can have many calls on it at once, each paused, each with its own values.

            The **call stack** is that list: the methods that are running, each waiting for the one it called to finish. Each call's entry on it is a **stack frame**, which holds that call's parameters and local variables, and the place to go back to when it's done.

            Think of a pile of notes on a desk. You're halfway through a job when something interrupts you, so you write down where you were, put the note on the pile, and deal with the interruption. If that gets interrupted too, another note goes on top. When an interruption is over, you take the top note and carry on from where it says. The newest note is always the first one you come back to.

            **Down and back up:**

            ```
            Dive(3);

            void Dive(int depth)
            {
                if (depth == 0)
                {
                    Console.WriteLine("The bottom of the well.");
                }
                else
                {
                    Console.WriteLine($"Going down: {depth}");
                    Dive(depth - 1);
                    Console.WriteLine($"Coming up: {depth}");
                }
            }
            ```

            ```text
            Going down: 3
            Going down: 2
            Going down: 1
            The bottom of the well.
            Coming up: 1
            Coming up: 2
            Coming up: 3
            ```

            **The stack, step by step.** The top of the stack is written first:

            1. `Dive(3)` starts and prints `Going down: 3`. Stack: Dive(3).
            2. It calls `Dive(2)` and pauses at that call. A new frame goes on top. Stack: Dive(2), Dive(3).
            3. The same happens twice more. Stack: Dive(0), Dive(1), Dive(2), Dive(3). That's four frames, each with its own depth.
            4. `Dive(0)` is the base case. It prints the bottom of the well and finishes, so its frame comes off.
            5. Now `Dive(1)` is on top again. It carries on from where it paused, on the line after its call, and prints `Coming up: 1`. Then it finishes, and its frame comes off.
            6. `Dive(2)` and then `Dive(3)` do the same.

            Under them all is one more frame: the statements at the top of your file, waiting for `Dive(3)` to finish.

            **What it means for your code:**

            - The newest call always finishes first. The stack only changes at the top: a call puts a frame there, and finishing takes it off.
            - Code before the recursive call runs on the way down, in order: 3, 2, 1.
            - Code after the recursive call runs on the way back up, in reverse: 1, 2, 3. Each paused call still has its own depth, so it prints its own number.
            - Answers are built on the way back up. In RunePower from lesson 1.14.2, each frame waits for the one above it, and does its doubling as that one comes off.

            How many frames there are at once is how deep the recursion goes. At its deepest, `Dive(3)` has four Dive frames on the stack, and `Dive(100)` would have 101.

            **Common mistakes:**

            - Expecting code after the recursive call to run before the deeper calls. It waits until every deeper call has finished.
            - Counting with a local variable inside a recursive method. Every frame gets a fresh one (lesson 1.7.7), so it never adds up across calls. Pass the count along as a parameter, or return it.
            """,
        UnderTheHood = """
            The call stack is a real area of the computer's memory, set aside when your program starts. The computer keeps track of where its top is. A call makes room for its frame just by moving the top along, and finishing moves it back. Nothing has to be searched for or tidied up, which is why calling a method is so quick.

            Its name comes from a stack of plates: you only ever put a plate on top, and only ever take the top one off. Programmers call that order last in, first out.

            The debugger shows the stack at work. Put a breakpoint on the `Coming up` line in Dive, and run. Each time it pauses, the variables show a different depth, 1, then 2, then 3, because each pause is in a different frame. While a program is paused inside a method, Step out (lesson 1.6.3) runs the rest of the frame on top and stops in the one underneath. With recursion, that's the same method, one call further out.

            Lessons 1.7.7 and 1.13.7 said each call gets its own small area of memory for its parameters and local variables, made when the call starts and cleared away when it ends. That area is its stack frame. So a local variable's lifetime is its frame's: from when the frame goes on the stack until it comes off. Lesson 2.11.2 comes back to the stack, and to the other place a program keeps its data.
            """,
        Examples =
        [
            new WorkedExample(
                "Down the well and back up",
                """
                Dive(3);

                void Dive(int depth)
                {
                    if (depth == 0)
                    {
                        Console.WriteLine("The bottom of the well.");
                    }
                    else
                    {
                        Console.WriteLine($"Going down: {depth}");
                        Dive(depth - 1);
                        Console.WriteLine($"Coming up: {depth}");
                    }
                }
                """,
                """
                This prints three `Going down` lines, `The bottom of the well.`, and three `Coming up` lines.

                The `Going down` lines run before the recursive call, so they come out as the stack grows: 3, 2, 1. The `Coming up` lines run after it, so each waits until every deeper call has finished, and they come out as the frames come off: 1, 2, 3.

                **Try this:** call `Dive(5)` instead. Before you run it, predict the last line it prints.
                """),
            new WorkedExample(
                "Drawing the stack sideways",
                """
                Enter(1, 3);

                void Enter(int chamber, int deepest)
                {
                    string indent = "".PadRight((chamber - 1) * 2);
                    Console.WriteLine($"{indent}Into chamber {chamber}");
                    if (chamber < deepest)
                    {
                        Enter(chamber + 1, deepest);
                    }

                    Console.WriteLine($"{indent}Out of chamber {chamber}");
                }
                """,
                """
                The output draws the stack on its side:

                ```text
                Into chamber 1
                  Into chamber 2
                    Into chamber 3
                    Out of chamber 3
                  Out of chamber 2
                Out of chamber 1
                ```

                Each frame has its own `indent`, two spaces for each chamber deeper, so you can see how many frames are on the stack at every line. Chamber 3 is the base case: it's the deepest, so it makes no call. Each `Out of` line lines up with its own `Into`, because it comes from the same frame.

                **Try this:** call `Enter(1, 5)`, and watch the picture grow two levels deeper.
                """),
            new WorkedExample(
                "Answers on the way back up",
                """
                Console.WriteLine($"Total: {SumTo(3)}");

                int SumTo(int n)
                {
                    if (n == 0)
                    {
                        Console.WriteLine("SumTo(0) gives back 0");
                        return 0;
                    }

                    int rest = SumTo(n - 1);
                    int answer = n + rest;
                    Console.WriteLine($"SumTo({n}) gives back {answer}");
                    return answer;
                }
                """,
                """
                This prints:

                ```text
                SumTo(0) gives back 0
                SumTo(1) gives back 1
                SumTo(2) gives back 3
                SumTo(3) gives back 6
                Total: 6
                ```

                `SumTo(3)` can't work out its answer until `SumTo(2)` has given back its own, and so on down. So the base case answers first, and each frame finishes its sum as the frame above it comes off. `Total: 6` is printed last, because the WriteLine at the top waits for `SumTo(3)` like everything else.

                **Try this:** call `SumTo(5)`, and predict all six of its lines first.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Echo(3);

                void Echo(int n)
                {
                    if (n > 0)
                    {
                        Echo(n - 1);
                        Console.WriteLine(n);
                    }
                }
                """,
                "What does this print?",
                ["1, 2, 3", "3, 2, 1", "3", "Nothing: no line is ever reached"],
                0,
                "The WriteLine comes after the recursive call, so it runs on the way back up. Echo(1) is the first to get there, then Echo(2), then Echo(3)."),
            new PredictQuestion(
                """
                Dive(4);

                void Dive(int depth)
                {
                    if (depth == 0)
                    {
                        Console.WriteLine("The bottom of the well.");
                    }
                    else
                    {
                        Console.WriteLine($"Going down: {depth}");
                        Dive(depth - 1);
                        Console.WriteLine($"Coming up: {depth}");
                    }
                }
                """,
                "While The bottom of the well. is being printed, how many Dive frames are on the stack?",
                ["5", "4", "1", "0"],
                0,
                "Dive(4), Dive(3), Dive(2) and Dive(1) are all paused at their calls, and Dive(0) is running on top of them: five frames."),
            new PredictQuestion(
                """
                Mirror(2);

                void Mirror(int n)
                {
                    if (n == 0)
                    {
                        Console.WriteLine("|");
                    }
                    else
                    {
                        Console.WriteLine(n);
                        Mirror(n - 1);
                        Console.WriteLine(n);
                    }
                }
                """,
                "What does this print, line by line?",
                ["2, 1, |, 1, 2", "2, 1, |, 2, 1", "2, 1, |", "|, 1, 2"],
                0,
                "The first WriteLine runs on the way down, giving 2 and 1. The base case prints the bar. The second WriteLine runs on the way back up, newest frame first, giving 1 and then 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Coming back up",
                Prompt = """
                    This `Dive` only goes down. Add a line just after the recursive call that prints `Coming up: ` and the depth, so the program prints:

                    ```text
                    Going down: 3
                    Going down: 2
                    Going down: 1
                    The bottom of the well.
                    Coming up: 1
                    Coming up: 2
                    Coming up: 3
                    ```
                    """,
                StarterCode = """
                    Dive(3);

                    void Dive(int depth)
                    {
                        if (depth == 0)
                        {
                            Console.WriteLine("The bottom of the well.");
                        }
                        else
                        {
                            Console.WriteLine($"Going down: {depth}");
                            Dive(depth - 1);
                        }
                    }
                    """,
                ExpectedOutput = "Going down: 3\nGoing down: 2\nGoing down: 1\nThe bottom of the well.\nComing up: 1\nComing up: 2\nComing up: 3",
                Hint = "The new line goes after Dive(depth - 1);, inside the else. It runs as each frame finishes, so the numbers come out in reverse.",
                Solution = """
                    Dive(3);

                    void Dive(int depth)
                    {
                        if (depth == 0)
                        {
                            Console.WriteLine("The bottom of the well.");
                        }
                        else
                        {
                            Console.WriteLine($"Going down: {depth}");
                            Dive(depth - 1);
                            Console.WriteLine($"Coming up: {depth}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Count up",
                Prompt = """
                    Write a recursive method `void CountUp(int n)` that prints the numbers from 1 to n. When n is 0, it does nothing. Otherwise it first calls `CountUp(n - 1)`, which prints 1 to n - 1, and only then prints n. Call `CountUp(4)`:

                    ```text
                    1
                    2
                    3
                    4
                    ```
                    """,
                ExpectedOutput = "1\n2\n3\n4",
                MustContain = ["CountUp(n - 1)"],
                MustNotContain = ["for (", "while ("],
                Hint = "One if: if (n > 0), make the call first and print n after it. The print waits for the deeper calls, so 1 comes out first.",
                Solution = """
                    CountUp(4);

                    void CountUp(int n)
                    {
                        if (n > 0)
                        {
                            CountUp(n - 1);
                            Console.WriteLine(n);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Down and up",
                Prompt = """
                    Write a recursive method `void Bounce(int n)`. When n is 0, it prints `Bottom`. Otherwise it prints `Down` and n, calls `Bounce(n - 1)`, then prints `Up` and n. Call `Bounce(2)`:

                    ```text
                    Down 2
                    Down 1
                    Bottom
                    Up 1
                    Up 2
                    ```
                    """,
                ExpectedOutput = "Down 2\nDown 1\nBottom\nUp 1\nUp 2",
                MustContain = ["Bounce(n - 1)"],
                MustNotContain = ["for (", "while ("],
                Hint = "In the else: a WriteLine for Down, the recursive call, and a WriteLine for Up.",
                Solution = """
                    Bounce(2);

                    void Bounce(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("Bottom");
                        }
                        else
                        {
                            Console.WriteLine($"Down {n}");
                            Bounce(n - 1);
                            Console.WriteLine($"Up {n}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: down the well",
                Prompt = """
                    Without looking back, write the `Dive` method from this lesson's Concept, and call `Dive(2)`:

                    ```text
                    Going down: 2
                    Going down: 1
                    The bottom of the well.
                    Coming up: 1
                    Coming up: 2
                    ```
                    """,
                ExpectedOutput = "Going down: 2\nGoing down: 1\nThe bottom of the well.\nComing up: 1\nComing up: 2",
                MustContain = ["Dive("],
                MustNotContain = ["Going down: 2", "Coming up: 2"],
                Hint = "A base case for depth 0, and a recursive case with three lines: print going down, call with depth - 1, print coming up.",
                Solution = """
                    Dive(2);

                    void Dive(int depth)
                    {
                        if (depth == 0)
                        {
                            Console.WriteLine("The bottom of the well.");
                        }
                        else
                        {
                            Console.WriteLine($"Going down: {depth}");
                            Dive(depth - 1);
                            Console.WriteLine($"Coming up: {depth}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Read the runes backwards",
                Prompt = """
                    A spell only works when its runes are read backwards. Write a recursive method `void Backwards(string text)` that writes text in reverse, on one line. When text is empty, it does nothing. Otherwise it first calls `Backwards(text.Substring(1))` for the rest of the text, and only then writes the first character, `text[0]`, with `Console.Write`. Read `EMBER` and then `heal` backwards, each on a line of its own:

                    ```text
                    REBME
                    laeh
                    ```
                    """,
                ExpectedOutput = "REBME\nlaeh",
                MustContain = ["Backwards(text.Substring(1))"],
                MustNotContain = ["for (", "while (", "Reverse", "REBME"],
                Hint = "Writing the first character after the call means it waits until the rest has been written, so it comes out last. Add a Console.WriteLine(); after each word to end its line.",
                Solution = """
                    Backwards("EMBER");
                    Console.WriteLine();
                    Backwards("heal");
                    Console.WriteLine();

                    void Backwards(string text)
                    {
                        if (text.Length > 0)
                        {
                            Backwards(text.Substring(1));
                            Console.Write(text[0]);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Totals on the way up",
                Prompt = """
                    Chest 1 holds 10 gold, chest 2 holds 20, and chest 3 holds 30. `Gold` adds them up. Add one line, just before `return total;`, that prints the total so far as each frame finishes, so the program prints:

                    ```text
                    After chest 1: 10 gold
                    After chest 2: 30 gold
                    After chest 3: 60 gold
                    Total: 60 gold
                    ```

                    The totals come out from chest 1 upwards, because the line runs on the way back up.
                    """,
                StarterCode = """
                    Console.WriteLine($"Total: {Gold(3)} gold");

                    int Gold(int chests)
                    {
                        if (chests == 0)
                        {
                            return 0;
                        }

                        int total = Gold(chests - 1) + chests * 10;
                        return total;
                    }
                    """,
                ExpectedOutput = "After chest 1: 10 gold\nAfter chest 2: 30 gold\nAfter chest 3: 60 gold\nTotal: 60 gold",
                Hint = "Use $\"After chest {chests}: {total} gold\". Each frame has its own chests and its own total.",
                Solution = """
                    Console.WriteLine($"Total: {Gold(3)} gold");

                    int Gold(int chests)
                    {
                        if (chests == 0)
                        {
                            return 0;
                        }

                        int total = Gold(chests - 1) + chests * 10;
                        Console.WriteLine($"After chest {chests}: {total} gold");
                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Damage rolls in reverse",
                Prompt = """
                    Write a recursive method `void PrintBackwards(int[] values, int index)` that prints an array's numbers from last to first. When index reaches the array's Length, it does nothing. Otherwise it first calls itself for `index + 1`, and only then prints `values[index]`. Use it on the damage rolls `[4, 9, 2, 7]`, starting at index 0:

                    ```text
                    7
                    2
                    9
                    4
                    ```
                    """,
                ExpectedOutput = "7\n2\n9\n4",
                MustContain = ["PrintBackwards(values, index + 1)"],
                MustNotContain = ["for (", "foreach", "while ("],
                Hint = "if (index < values.Length): call for index + 1 first, then print values[index]. The first element is printed last, as its frame finishes.",
                Solution = """
                    int[] rolls = [4, 9, 2, 7];
                    PrintBackwards(rolls, 0);

                    void PrintBackwards(int[] values, int index)
                    {
                        if (index < values.Length)
                        {
                            PrintBackwards(values, index + 1);
                            Console.WriteLine(values[index]);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Into the chambers",
                Prompt = """
                    Write a recursive method `void Explore(int chamber, int deepest)` that prints a trip down into a cave and back out, indented two spaces for each chamber deeper. It prints `Into chamber` and the number. Then, if the chamber isn't the deepest, it explores the next chamber; if it is the deepest, it prints `Treasure!`, indented two spaces more. Last of all, it prints `Out of chamber` and the number. `"".PadRight((chamber - 1) * 2)` gives the indent. Call `Explore(1, 3)`:

                    ```text
                    Into chamber 1
                      Into chamber 2
                        Into chamber 3
                          Treasure!
                        Out of chamber 3
                      Out of chamber 2
                    Out of chamber 1
                    ```
                    """,
                ExpectedOutput = "Into chamber 1\n  Into chamber 2\n    Into chamber 3\n      Treasure!\n    Out of chamber 3\n  Out of chamber 2\nOut of chamber 1",
                MustContain = ["Explore(chamber + 1, deepest)"],
                MustNotContain = ["for (", "while ("],
                Hint = "Store the indent in a local variable at the top, so the Into and Out of lines from the same frame line up. The base case is chamber == deepest: that's where the treasure is.",
                Solution = """
                    Explore(1, 3);

                    void Explore(int chamber, int deepest)
                    {
                        string indent = "".PadRight((chamber - 1) * 2);
                        Console.WriteLine($"{indent}Into chamber {chamber}");
                        if (chamber < deepest)
                        {
                            Explore(chamber + 1, deepest);
                        }
                        else
                        {
                            Console.WriteLine($"{indent}  Treasure!");
                        }

                        Console.WriteLine($"{indent}Out of chamber {chamber}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.3.d1",
                Prompt = """
                    `Climb` should print the steps in the order you climb them, from the bottom up:

                    ```text
                    Step 1
                    Step 2
                    Step 3
                    ```

                    But it prints them from 3 down to 1. Fix it without changing the call at the top.
                    """,
                BrokenCode = """
                    Climb(3);

                    void Climb(int step)
                    {
                        if (step > 0)
                        {
                            Console.WriteLine($"Step {step}");
                            Climb(step - 1);
                        }
                    }
                    """,
                ExpectedOutput = "Step 1\nStep 2\nStep 3",
                Hint = "Code before the recursive call runs on the way down; code after it runs on the way back up, in reverse.",
                Solution = """
                    Climb(3);

                    void Climb(int step)
                    {
                        if (step > 0)
                        {
                            Climb(step - 1);
                            Console.WriteLine($"Step {step}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is the call stack?",
                null,
                ["The list of methods that are running, each waiting for the one it called to finish", "A list of every method written in your file", "The order the methods are written in", "A pile of everything the program has printed"],
                0,
                "Each running call has an entry on the call stack. The one on top is running now, and the ones underneath are paused at their calls."),
            new QuizQuestion(
                "What does a stack frame hold?",
                null,
                ["One call's parameters and local variables, and where to go back to", "Every variable in the program", "The method's code", "The output of the call"],
                0,
                "Every call gets its own frame. That's why each call of a recursive method has its own copy of its parameters."),
            new QuizQuestion(
                "In a recursive method, when does code after the recursive call run?",
                null,
                ["On the way back up, once every deeper call has finished", "Before the recursive call", "Never", "At the same time as the deeper calls"],
                0,
                "The call pauses its frame until the deeper calls are all done. Then the frame carries on with the next line, newest frame first."),
            new QuizQuestion(
                "Dive(1) has called Dive(0). Which one finishes first?",
                null,
                ["Dive(0): the newest call always finishes first", "Dive(1), because it started first", "They finish together", "Whichever has less code"],
                0,
                "The stack is last in, first out. Dive(1) is paused until Dive(0), on top of it, has finished."),
            new QuizQuestion(
                "How many Dive frames are on the stack at the deepest point of Dive(5)?",
                null,
                ["6", "5", "1", "15"],
                0,
                "Dive(5) down to Dive(0) are all on the stack at once when the base case runs: that's six frames."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.3.c1", "What is the call stack?", "The list of methods that are running, each waiting for the one it called to finish."),
            new RecapCard("1.14.3.c2", "What is a stack frame?", "One call's entry on the call stack, holding its parameters, its local variables and where to go back to."),
            new RecapCard("1.14.3.c3", "In a recursive method, which code runs on the way down, and which on the way back up?", "Code before the recursive call runs on the way down, in order. Code after it runs on the way back up, in reverse."),
            new RecapCard("1.14.3.c4", "Which call on the stack finishes first?", "The newest one, on top: last in, first out."),
        ],
    };

    private static LessonContent StackOverflow() => new()
    {
        LessonId = "1.14.4",
        Concept = """
            The call stack doesn't go on forever. It has a fixed amount of room, and every call that hasn't finished takes up a frame of it. If calls keep piling up without finishing, the room runs out. That's a **stack overflow**, and it's a crash.

            The usual cause is a recursive method that never reaches its base case. Each call makes another call, which makes another, and none of them ever finishes, so the frames pile up until there's no room left.

            Think of stacking crates in a cellar with a low ceiling. As long as crates come off as fast as they go on, the pile stays low. Keep adding crates and never take any off, and sooner or later you hit the ceiling.

            **What happens.** A stack overflow isn't like the exceptions from lesson 1.3.5. Unit 4.1 shows how a program can catch most exceptions and carry on, but a stack overflow can't be caught: .NET ends the program on the spot, with no chance to save anything. Your program runs inside Sharpen, so it can close Sharpen too. Don't run one to see what happens. Every program in this lesson stops itself before the stack runs out.

            **Four ways to overflow the stack:**

            1. No base case at all.
            2. A base case that some inputs jump past, such as `if (n == 0)` with a call to `Hop(n - 2)`, started from an odd number.
            3. A recursive call that doesn't get smaller, such as `Countdown(n)` or `Countdown(n + 1)`.
            4. Recursion that's correct but far too deep. `SumTo(10)` needs 11 frames, and SumTo of a huge number would need a huge number of frames. When the depth grows with the input, and the input can be big, use a loop instead (lesson 1.14.5).

            The compiler doesn't warn you about any of these. The code breaks none of C#'s rules, so it compiles, and the problem only shows when it runs.

            **A safety net: a depth limit.** While you're testing a recursive method, hand each call its depth, and stop if it gets too deep:

            ```
            Hop(5, 0);

            void Hop(int n, int depth)
            {
                if (depth > 6)
                {
                    Console.WriteLine("Too deep: is the base case ever reached?");
                }
                else if (n == 0)
                {
                    Console.WriteLine("Landed!");
                }
                else
                {
                    Console.WriteLine(n);
                    Hop(n - 2, depth + 1);
                }
            }
            ```

            ```text
            5
            3
            1
            -1
            -3
            -5
            -7
            Too deep: is the base case ever reached?
            ```

            Each call passes on `depth + 1`, so depth counts how many Hop frames are under this one. Without the first `if`, this would never stop. With it, the program stops at a depth of 7 and tells you why. Change `n == 0` to `n <= 0`, and it prints 5, 3, 1 and `Landed!`.

            **How to stay safe:**

            1. Write the base case first, and make sure every input reaches it. Prefer `n <= 0` to `n == 0`.
            2. Check that every recursive call moves towards the base case.
            3. Check for input the method can't handle before you start, with a guard clause (lesson 1.12.5).
            4. Keep recursion shallow. If the depth grows with a big input, use a loop.
            5. When you're not sure, add a depth limit while you test.

            **Common mistakes:**

            - Two methods that call each other, with no base case to stop them. The calls go round in a circle, A, B, A, B, and pile up on the stack just the same.
            - An overload that's meant to hand its work to another overload, but calls itself instead (lesson 1.13.2). Inside `Heal(int amount)`, writing `Heal(amount)` when you meant `Heal(amount, 0)` calls the same method forever. Count the arguments.
            """,
        UnderTheHood = """
            **Why it can't be caught.** Dealing with an error means running more code, and running code needs room on the stack: exactly what has run out. A program in that state can't be trusted to carry on safely, so .NET ends it at once.

            **How deep is too deep?** It depends on how much room the stack has and how big each frame is, so there's no single number. A method with more parameters and local variables has bigger frames, so it runs out sooner. Sharpen gives your programs plenty of room, so recursion a few thousand calls deep is no problem. What overflows is recursion that never stops, or that goes as deep as a huge input.

            **Why some languages don't overflow here.** When the recursive call is the very last thing a method does, some languages reuse the method's frame for the call instead of making a new one, so the stack never grows. .NET can sometimes do this as it turns your program into machine instructions, but C# doesn't promise it, so plan as if every call takes a frame.
            """,
        Examples =
        [
            new WorkedExample(
                "A depth limit catches the bug",
                """
                Hop(5, 0);

                void Hop(int n, int depth)
                {
                    if (depth > 6)
                    {
                        Console.WriteLine("Too deep: is the base case ever reached?");
                    }
                    else if (n == 0)
                    {
                        Console.WriteLine("Landed!");
                    }
                    else
                    {
                        Console.WriteLine(n);
                        Hop(n - 2, depth + 1);
                    }
                }
                """,
                """
                This prints 5, 3, 1, -1, -3, -5 and -7, and then `Too deep: is the base case ever reached?`

                From 5, steps of 2 jump straight past 0, so `n == 0` is never true. The depth limit is checked first, so the eighth call, at a depth of 7, prints a message instead of calling again, and the calls stop.

                **Try this:** change `n == 0` to `n <= 0`. Now -1 counts as landed, and the output is 5, 3, 1 and `Landed!`. The depth limit is still there, but it's never needed.
                """),
            new WorkedExample(
                "The base case, fixed for good",
                """
                Hop(5);
                Hop(4);
                Hop(-3);

                void Hop(int n)
                {
                    if (n <= 0)
                    {
                        Console.WriteLine("Landed!");
                    }
                    else
                    {
                        Console.WriteLine(n);
                        Hop(n - 2);
                    }
                }
                """,
                """
                This prints 5, 3, 1 and `Landed!`, then 4, 2 and `Landed!`, then just `Landed!`.

                An odd start, an even start and a negative start all reach the base case, because `n <= 0` catches 0 and everything below it. Every input reaches the base case, so this version needs no depth limit at all.

                **Try this:** add `Hop(1);` and `Hop(0);`. Predict each one's output first.
                """),
            new WorkedExample(
                "Taking turns",
                """
                HeroTurn(4);

                void HeroTurn(int roundsLeft)
                {
                    if (roundsLeft <= 0)
                    {
                        Console.WriteLine("The fight is over.");
                    }
                    else
                    {
                        Console.WriteLine("Ayla swings her sword.");
                        GoblinTurn(roundsLeft - 1);
                    }
                }

                void GoblinTurn(int roundsLeft)
                {
                    if (roundsLeft <= 0)
                    {
                        Console.WriteLine("The fight is over.");
                    }
                    else
                    {
                        Console.WriteLine("The goblin jabs back.");
                        HeroTurn(roundsLeft - 1);
                    }
                }
                """,
                """
                This prints Ayla's swing, the goblin's jab, Ayla's swing, the goblin's jab, and `The fight is over.`

                Neither method calls itself, but they call each other, so it's still recursion: HeroTurn calls GoblinTurn, which calls HeroTurn, and every one of those calls has a frame on the stack. The same rules apply. Each method has a base case, and each call passes `roundsLeft - 1`, so the rounds run out.

                **Try this:** call `HeroTurn(3)`. Whose turn is the last one before the fight is over?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                void Hop(int n)
                {
                    if (n == 0)
                    {
                        Console.WriteLine("Landed!");
                    }
                    else
                    {
                        Console.WriteLine(n);
                        Hop(n - 2);
                    }
                }
                """,
                "Which of these calls would overflow the stack?",
                ["Hop(7)", "Hop(6)", "Hop(0)", "Hop(2)"],
                0,
                "From 7, the calls go 7, 5, 3, 1, -1 and on, never landing on 0, so frames pile up until the stack runs out. The even starts land on 0."),
            new PredictQuestion(
                """
                Countdown(3);

                void Countdown(int n)
                {
                    if (n == 0)
                    {
                        Console.WriteLine("Go!");
                    }
                    else
                    {
                        Console.WriteLine(n);
                        Countdown(n + 1);
                    }
                }
                """,
                "What happens when this runs?",
                ["It prints 3, 4, 5 and on, until the stack overflows and the program crashes", "It prints 3, 2, 1 and Go!", "It won't compile: CS0161", "It prints 3, then stops"],
                0,
                "n + 1 moves away from the base case, not towards it. Every call makes another, none finishes, and the stack runs out of room."),
            new PredictQuestion(
                """
                Fall(10, 0);

                void Fall(int height, int depth)
                {
                    if (depth == 3)
                    {
                        Console.WriteLine("Stopped at depth 3.");
                    }
                    else if (height <= 0)
                    {
                        Console.WriteLine("Landed.");
                    }
                    else
                    {
                        Console.WriteLine(height);
                        Fall(height - 1, depth + 1);
                    }
                }
                """,
                "What does this print?",
                ["10, 9, 8, then Stopped at depth 3.", "10 down to 1, then Landed.", "10, 9, 8, 7, then Stopped at depth 3.", "Stopped at depth 3. on its own"],
                0,
                "The calls at depths 0, 1 and 2 print 10, 9 and 8. The fourth call has a depth of 3, so the limit stops it before it prints anything else."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.4.e1",
                Tier = ExerciseTier.Core,
                Title = "A base case every hop reaches",
                Prompt = """
                    It's lucky this `Hop` has a depth limit: from 7, its base case is never reached, so only the limit stops it. Fix the base case so every hop lands, and the program prints:

                    ```text
                    7
                    5
                    3
                    1
                    Landed!
                    ```

                    Keep the depth limit: it's your safety net while you test.
                    """,
                StarterCode = """
                    Hop(7, 0);

                    void Hop(int n, int depth)
                    {
                        if (depth > 6)
                        {
                            Console.WriteLine("Too deep: is the base case ever reached?");
                        }
                        else if (n == 0)
                        {
                            Console.WriteLine("Landed!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Hop(n - 2, depth + 1);
                        }
                    }
                    """,
                ExpectedOutput = "7\n5\n3\n1\nLanded!",
                MustContain = ["n <= 0"],
                Hint = "From 7, the steps go 7, 5, 3, 1, -1. Which comparison catches -1 as well as 0?",
                Solution = """
                    Hop(7, 0);

                    void Hop(int n, int depth)
                    {
                        if (depth > 6)
                        {
                            Console.WriteLine("Too deep: is the base case ever reached?");
                        }
                        else if (n <= 0)
                        {
                            Console.WriteLine("Landed!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Hop(n - 2, depth + 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A countdown for any number",
                Prompt = """
                    Write a recursive method `void Countdown(int n)` whose base case catches 0 and every number below it, with `n <= 0`, and prints `Charge!`. Otherwise it prints n and calls `Countdown(n - 1)`. Call it with 3, and then with -4, which goes straight to the base case:

                    ```text
                    3
                    2
                    1
                    Charge!
                    Charge!
                    ```

                    Use `<=`, not `==`: with `n == 0`, the call with -4 would never reach the base case.
                    """,
                ExpectedOutput = "3\n2\n1\nCharge!\nCharge!",
                MustContain = ["n <= 0", "Countdown(n - 1)"],
                MustNotContain = ["for (", "while ("],
                Hint = "It's the countdown from lesson 1.14.1, with n <= 0 in the base case's if.",
                Solution = """
                    Countdown(3);
                    Countdown(-4);

                    void Countdown(int n)
                    {
                        if (n <= 0)
                        {
                            Console.WriteLine("Charge!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Countdown(n - 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Only so much rope",
                Prompt = """
                    Your rope is only long enough for three floors. Write a recursive method `void Descend(int floor, int depth)` that climbs down a tower, one floor per call, with depth counting the calls. Check the rope first: when depth is 3, print `Out of rope!`. Then the base case: when floor is 0 or less, print `Reached the bottom.` Otherwise print `Floor` and the number, and call `Descend(floor - 1, depth + 1)`. Call `Descend(2, 0)` and then `Descend(10, 0)`:

                    ```text
                    Floor 2
                    Floor 1
                    Reached the bottom.
                    Floor 10
                    Floor 9
                    Floor 8
                    Out of rope!
                    ```
                    """,
                ExpectedOutput = "Floor 2\nFloor 1\nReached the bottom.\nFloor 10\nFloor 9\nFloor 8\nOut of rope!",
                MustContain = ["depth + 1"],
                MustNotContain = ["for (", "while ("],
                Hint = "An if, an else if and an else, in that order: the rope, then the bottom, then a floor and the call.",
                Solution = """
                    Descend(2, 0);
                    Descend(10, 0);

                    void Descend(int floor, int depth)
                    {
                        if (depth == 3)
                        {
                            Console.WriteLine("Out of rope!");
                        }
                        else if (floor <= 0)
                        {
                            Console.WriteLine("Reached the bottom.");
                        }
                        else
                        {
                            Console.WriteLine($"Floor {floor}");
                            Descend(floor - 1, depth + 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The missing base case",
                Prompt = """
                    This countdown has no base case at all, so only its depth limit stops it: it prints 3, 2, 1, 0, -1 and -2, then gives up. Add the base case between the depth limit and the else: when n is 0 or less, print `Charge!`. Then the program prints:

                    ```text
                    3
                    2
                    1
                    Charge!
                    ```

                    Keep the depth limit: it's your safety net while you test.
                    """,
                StarterCode = """
                    Countdown(3, 0);

                    void Countdown(int n, int depth)
                    {
                        if (depth > 5)
                        {
                            Console.WriteLine("Too deep: is the base case ever reached?");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Countdown(n - 1, depth + 1);
                        }
                    }
                    """,
                ExpectedOutput = "3\n2\n1\nCharge!",
                MustContain = ["n <= 0"],
                Hint = "Add an else if (n <= 0) straight after the depth limit's block, with the WriteLine for Charge! inside it.",
                Solution = """
                    Countdown(3, 0);

                    void Countdown(int n, int depth)
                    {
                        if (depth > 5)
                        {
                            Console.WriteLine("Too deep: is the base case ever reached?");
                        }
                        else if (n <= 0)
                        {
                            Console.WriteLine("Charge!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Countdown(n - 1, depth + 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From either side",
                Prompt = """
                    Write a recursive method `void ToZero(int n)` that walks a number to 0 from either side. When n is 0, it prints `Zero!`. When n is above 0, it prints n and calls `ToZero(n - 1)`. When n is below 0, it prints n and calls `ToZero(n + 1)`. Call `ToZero(3)` and then `ToZero(-2)`:

                    ```text
                    3
                    2
                    1
                    Zero!
                    -2
                    -1
                    Zero!
                    ```

                    Here `n == 0` is safe, because every call steps towards 0, whichever side it starts on.
                    """,
                ExpectedOutput = "3\n2\n1\nZero!\n-2\n-1\nZero!",
                MustContain = ["ToZero(n - 1)", "ToZero(n + 1)"],
                MustNotContain = ["for (", "while ("],
                Hint = "An if for n == 0, an else if for n > 0, and an else for the numbers below 0. Each recursive case steps the other way.",
                Solution = """
                    ToZero(3);
                    ToZero(-2);

                    void ToZero(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("Zero!");
                        }
                        else if (n > 0)
                        {
                            Console.WriteLine(n);
                            ToZero(n - 1);
                        }
                        else
                        {
                            Console.WriteLine(n);
                            ToZero(n + 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Trading blows",
                Prompt = """
                    Ayla, with 20 HP, fights a goblin with 18 HP. Her sword deals 7 and the goblin's spear deals 4. Write two methods that call each other:

                    - `void HeroTurn(int heroHealth, int goblinHealth)` takes 7 off goblinHealth. If that leaves it at 0 or less, it prints `Ayla strikes. The goblin falls!`. Otherwise it prints `Ayla strikes. Goblin:` and the goblin's health with ` HP`, and calls `GoblinTurn`.
                    - `void GoblinTurn(int heroHealth, int goblinHealth)` does the same the other way round: it takes 4 off heroHealth, then prints `The goblin strikes. Ayla falls!` or `The goblin strikes. Ayla:` and her health with ` HP`, and calls `HeroTurn`.

                    Call `HeroTurn(20, 18)`:

                    ```text
                    Ayla strikes. Goblin: 11 HP
                    The goblin strikes. Ayla: 16 HP
                    Ayla strikes. Goblin: 4 HP
                    The goblin strikes. Ayla: 12 HP
                    Ayla strikes. The goblin falls!
                    ```

                    Someone's health goes down on every call, so the fight always reaches a base case.
                    """,
                ExpectedOutput = "Ayla strikes. Goblin: 11 HP\nThe goblin strikes. Ayla: 16 HP\nAyla strikes. Goblin: 4 HP\nThe goblin strikes. Ayla: 12 HP\nAyla strikes. The goblin falls!",
                MustContain = ["GoblinTurn(heroHealth, goblinHealth)", "HeroTurn(heroHealth, goblinHealth)"],
                MustNotContain = ["for (", "while ("],
                Hint = "Each method starts with -= on its target's health, then an if for 0 or less. A parameter is the method's own copy, so changing it is fine.",
                Solution = """
                    HeroTurn(20, 18);

                    void HeroTurn(int heroHealth, int goblinHealth)
                    {
                        goblinHealth -= 7;
                        if (goblinHealth <= 0)
                        {
                            Console.WriteLine("Ayla strikes. The goblin falls!");
                        }
                        else
                        {
                            Console.WriteLine($"Ayla strikes. Goblin: {goblinHealth} HP");
                            GoblinTurn(heroHealth, goblinHealth);
                        }
                    }

                    void GoblinTurn(int heroHealth, int goblinHealth)
                    {
                        heroHealth -= 4;
                        if (heroHealth <= 0)
                        {
                            Console.WriteLine("The goblin strikes. Ayla falls!");
                        }
                        else
                        {
                            Console.WriteLine($"The goblin strikes. Ayla: {heroHealth} HP");
                            HeroTurn(heroHealth, goblinHealth);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a total that always stops",
                Prompt = """
                    Without looking back, write a recursive method `int SumTo(int n)` whose base case works for every input: when n is 0 or less, the total is 0. Otherwise it's n plus `SumTo(n - 1)`. Print the totals for 4 and for -3:

                    ```text
                    10
                    0
                    ```
                    """,
                ExpectedOutput = "10\n0",
                MustContain = ["n <= 0", "SumTo(n - 1)"],
                MustNotContain = ["for (", "while ("],
                Hint = "With n <= 0 in the base case, SumTo(-3) returns 0 straight away.",
                Solution = """
                    Console.WriteLine(SumTo(4));
                    Console.WriteLine(SumTo(-3));

                    int SumTo(int n)
                    {
                        if (n <= 0)
                        {
                            return 0;
                        }

                        return n + SumTo(n - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The portal maze",
                Prompt = """
                    Every room in a maze has a portal, which always sends you to the same room. Write `int PortalFrom(int room)` with a switch expression: room 1 sends you to 4, room 4 to 2, room 2 to 7, room 3 to 5, room 5 back to 3, and any other room to 7. Room 7 is the way out.

                    Then write a recursive method `void Travel(int room, int jumps)`. It prints `Room` and the room's number. Then, if the room is 7, it prints `Out after 3 jumps!`, with its own number of jumps. If not, and jumps has reached 4, it prints `Lost in the maze.` Otherwise it jumps through the portal: `Travel(PortalFrom(room), jumps + 1)`. Travel from room 1 and then from room 3, each starting with 0 jumps:

                    ```text
                    Room 1
                    Room 4
                    Room 2
                    Room 7
                    Out after 3 jumps!
                    Room 3
                    Room 5
                    Room 3
                    Room 5
                    Room 3
                    Lost in the maze.
                    ```

                    Rooms 3 and 5 send you round in a circle. Without the limit on jumps, that trip would never end, and the stack would overflow.
                    """,
                ExpectedOutput = "Room 1\nRoom 4\nRoom 2\nRoom 7\nOut after 3 jumps!\nRoom 3\nRoom 5\nRoom 3\nRoom 5\nRoom 3\nLost in the maze.",
                MustContain = ["switch", "jumps + 1"],
                MustNotContain = ["for (", "while ("],
                Hint = "In Travel: print the room, then if (room == 7), else if (jumps == 4), else the jump. The switch expression needs a _ arm for every other room.",
                Solution = """
                    Travel(1, 0);
                    Travel(3, 0);

                    void Travel(int room, int jumps)
                    {
                        Console.WriteLine($"Room {room}");
                        if (room == 7)
                        {
                            Console.WriteLine($"Out after {jumps} jumps!");
                        }
                        else if (jumps == 4)
                        {
                            Console.WriteLine("Lost in the maze.");
                        }
                        else
                        {
                            Travel(PortalFrom(room), jumps + 1);
                        }
                    }

                    int PortalFrom(int room) => room switch
                    {
                        1 => 4,
                        4 => 2,
                        2 => 7,
                        3 => 5,
                        5 => 3,
                        _ => 7,
                    };
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.4.d1",
                Prompt = """
                    This potion needs three more stirs, and should print:

                    ```text
                    Stir... 3 to go
                    Stir... 2 to go
                    Stir... 1 to go
                    The potion is ready.
                    ```

                    Instead the stirs go up, 3, 4, 5 and on, until the depth limit gives up with `Gave up: the potion never finished.` Without that limit, the stack would overflow. Fix the recursive case.
                    """,
                BrokenCode = """
                    Brew(3, 0);

                    void Brew(int stirsLeft, int depth)
                    {
                        if (depth > 10)
                        {
                            Console.WriteLine("Gave up: the potion never finished.");
                        }
                        else if (stirsLeft <= 0)
                        {
                            Console.WriteLine("The potion is ready.");
                        }
                        else
                        {
                            Console.WriteLine($"Stir... {stirsLeft} to go");
                            Brew(stirsLeft + 1, depth + 1);
                        }
                    }
                    """,
                ExpectedOutput = "Stir... 3 to go\nStir... 2 to go\nStir... 1 to go\nThe potion is ready.",
                Hint = "Every call must move towards the base case. Does stirsLeft + 1 get closer to 0, or further away?",
                Solution = """
                    Brew(3, 0);

                    void Brew(int stirsLeft, int depth)
                    {
                        if (depth > 10)
                        {
                            Console.WriteLine("Gave up: the potion never finished.");
                        }
                        else if (stirsLeft <= 0)
                        {
                            Console.WriteLine("The potion is ready.");
                        }
                        else
                        {
                            Console.WriteLine($"Stir... {stirsLeft} to go");
                            Brew(stirsLeft - 1, depth + 1);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a stack overflow?",
                null,
                ["A crash when calls pile up so deep that the call stack runs out of room", "A number too big for its type", "A loop that never ends", "Too many variables in one method"],
                0,
                "Every call that hasn't finished holds a frame, and the stack has a fixed amount of room. When it's full, the program crashes."),
            new QuizQuestion(
                "What's the most common cause of a stack overflow?",
                null,
                ["A recursive method that never reaches its base case", "Too many if statements", "A method with too many parameters", "Printing too much output"],
                0,
                "If the base case is never reached, every call makes another and none of them finish, so the frames pile up."),
            new QuizQuestion(
                "Why should you never run a stack overflow on purpose in Sharpen?",
                null,
                ["It can't be caught: the program ends at once, and it can close Sharpen too", "It deletes your code", "It only happens on a computer", "It takes hours to happen"],
                0,
                "There's no room left on the stack to run any code that could deal with it, so .NET ends the program. Your program runs inside Sharpen."),
            new QuizQuestion(
                "What does a depth limit do?",
                null,
                ["Stops the recursion with a message before the stack runs out, even if the base case is never reached", "Makes the stack bigger", "Makes each frame smaller", "Turns the recursion into a loop"],
                0,
                "Each call passes its depth on, and the method stops when the depth gets too big. It's a safety net while you test."),
            new QuizQuestion(
                "Why might a correct recursive method still overflow the stack?",
                null,
                ["Its depth grows with the input, and a huge input needs more frames than the stack has room for", "Correct methods never overflow", "Because it returns a value", "Because its base case is written first"],
                0,
                "Every level of depth is a frame. A recursion that goes one level deeper for each step of a huge input can run out of room even with a perfect base case."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.4.c1", "What is a stack overflow?", "A crash when calls pile up so deep that the call stack runs out of room. It can't be caught: the program ends at once."),
            new RecapCard("1.14.4.c2", "How do you make sure every input reaches the base case?", "Test with <= rather than ==, and make every recursive call move towards the base case."),
            new RecapCard("1.14.4.c3", "What is a depth limit for?", "A safety net while testing: each call passes its depth on, and the method stops with a message if it goes too deep."),
            new RecapCard("1.14.4.c4", "What should you use when recursion would go as deep as a huge input?", "A loop, which adds no frames to the stack however many times it goes round."),
        ],
    };

    private static LessonContent RecursionVsLoops() => new()
    {
        LessonId = "1.14.5",
        Concept = """
            You've now seen loops (unit 1.5) and recursion do the same jobs: counting down, adding up, walking through an array. That's no accident. Anything a simple recursive method does, a loop can do too, and the other way round. A solution that uses a loop instead of recursion is called **iterative**, from iteration: one trip round a loop. So which should you use?

            Think of two journeys. Walking down a long, straight corridor, you just keep putting one foot in front of the other: that's a loop. Exploring a cave where every chamber splits into several passages is different. You go down one passage, then have to come back and try the next, so you need to remember every place you still have to come back to. Recursion remembers that for you, on the call stack.

            **The same job, both ways:**

            ```
            Console.WriteLine(SumTo(10));
            Console.WriteLine(SumToLoop(10));

            int SumTo(int n)
            {
                if (n <= 0)
                {
                    return 0;
                }

                return n + SumTo(n - 1);
            }

            int SumToLoop(int n)
            {
                int total = 0;
                for (int i = 1; i <= n; i++)
                {
                    total += i;
                }

                return total;
            }
            ```

            ```text
            55
            55
            ```

            **Turning recursion into a loop:**

            1. The base case's answer becomes the starting value: `return 0;` becomes `int total = 0;`. For a method that multiplies, such as RunePower, it's 1.
            2. The work each recursive case does becomes the loop's body: adding n becomes `total += i;`.
            3. Each smaller step becomes one trip round the loop, and reaching the base case becomes the loop's end.

            **When to use a loop:**

            - For work in a straight line: counting, totals, going through an array, asking again until the input is right.
            - When the input can be big. A loop makes no calls, so it adds no frames to the stack, and it can't overflow however many times it goes round. It's usually a little faster too.

            **When to use recursion:**

            - When the problem branches: each step leads to several smaller problems of the same kind. Rooms with passages to more rooms, bags with bags inside, quests made of smaller quests.
            - When it reads much more clearly than a loop, and the depth stays small.

            **A problem that branches.** In a dungeon laid out as a grid, a hero can only move east or south. How many different routes lead to a room 2 steps east and 2 steps south? From any room, the hero can go east first or south first, so the routes are the routes after an east step plus the routes after a south step. Once there are no steps left in one direction, there's only one route: straight on.

            ```
            int Routes(int east, int south)
            {
                if (east == 0 || south == 0)
                {
                    return 1;
                }

                return Routes(east - 1, south) + Routes(east, south - 1);
            }
            ```

            `Routes(2, 2)` is 6. Each call makes two calls, which make two more each, and the call stack keeps track of where to come back to. To do this with loops alone, you'd need to keep your own record of the branches still to try, or a table of answers, which takes a lot more planning.

            **Common mistakes:**

            - The wrong starting value in the loop. It's the base case's answer: 0 for a total, 1 for a product.
            - A loop that stops one step short, with `i < n` where the recursion included n itself.
            - Recursion for a long, straight job with a big input, such as adding up the numbers to a million. Use a loop.
            """,
        UnderTheHood = """
            Every call costs a little: a frame is made, the arguments are copied in, and the program jumps to the method and back. A loop just goes round. For a few hundred calls, the difference is far too small to notice, so choose whichever reads better. It only starts to matter with millions of calls, and the depth matters long before that (lesson 1.14.4).

            Recursion that branches makes lots of calls but doesn't go very deep. `Routes(2, 2)` makes 11 calls, but there are never more than 4 Routes frames on the stack at once, because each branch finishes and its frames come off before the next branch starts. The stack only ever holds the path you're on right now.

            Some recursive methods carry their answer along with them, instead of building it on the way back. A `SumTo(int n, int total)` could add n to total and pass both on to `SumTo(n - 1, total + n)`, so the base case just returns the total it's handed. That shape is the closest thing to a loop: the parameters are the loop's variables, and each call is one trip round. Lesson 1.14.6 uses it to make a slow method fast.
            """,
        Examples =
        [
            new WorkedExample(
                "The same sum, two ways",
                """
                Console.WriteLine(SumTo(10));
                Console.WriteLine(SumToLoop(10));

                int SumTo(int n)
                {
                    if (n <= 0)
                    {
                        return 0;
                    }

                    return n + SumTo(n - 1);
                }

                int SumToLoop(int n)
                {
                    int total = 0;
                    for (int i = 1; i <= n; i++)
                    {
                        total += i;
                    }

                    return total;
                }
                """,
                """
                Both lines print `55`.

                Put them side by side. The base case's `return 0;` became `int total = 0;`. The recursive case's `n + ...` became `total += i;`, once for each number. The recursive version needs 11 frames at its deepest; the loop needs none, just one variable that changes.

                **Try this:** change both calls to use 1000. The answers still match, and the loop still uses no extra frames.
                """),
            new WorkedExample(
                "The rune's power, as a loop",
                """
                for (int level = 0; level <= 4; level++)
                {
                    Console.WriteLine($"Level {level}: {RunePower(level)}");
                }

                int RunePower(int level)
                {
                    int power = 1;
                    for (int i = 1; i <= level; i++)
                    {
                        power *= 2;
                    }

                    return power;
                }
                """,
                """
                This prints the powers 1, 2, 4, 8 and 16, just like the recursive RunePower from lesson 1.14.2.

                The base case said a level 0 rune has power 1, so `power` starts at 1. The recursive case doubled the power one level down, so the loop doubles it once for each level. For level 0, the loop doesn't go round at all, and the answer is the starting 1.

                **Try this:** make it a storm rune, which triples its power with each level.
                """),
            new WorkedExample(
                "Routes through the dungeon",
                """
                Console.WriteLine($"2 east, 2 south: {Routes(2, 2)} routes");
                Console.WriteLine($"3 east, 3 south: {Routes(3, 3)} routes");
                Console.WriteLine($"4 east, 1 south: {Routes(4, 1)} routes");

                int Routes(int east, int south)
                {
                    if (east == 0 || south == 0)
                    {
                        return 1;
                    }

                    return Routes(east - 1, south) + Routes(east, south - 1);
                }
                """,
                """
                This prints 6, 20 and 5 routes.

                Every call that isn't a base case branches two ways: one call for stepping east first, one for stepping south first. Both get smaller, because each takes one step off a direction. When either direction has no steps left, there's only one way to go, so the base case returns 1.

                With only 1 step south, the hero just chooses where to take it, before any of the 4 east steps or after one of them, so there are 5 routes.

                **Try this:** work out `Routes(2, 1)` by hand, following both branches, then run it to check.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int power = 1;
                for (int level = 1; level <= 3; level++)
                {
                    power *= 2;
                }

                Console.WriteLine(power);
                """,
                "What does this print?",
                ["8", "6", "16", "1"],
                0,
                "power starts at 1 and doubles three times: 2, 4, 8. It's RunePower(3), as a loop."),
            new PredictQuestion(
                """
                Console.WriteLine(Routes(2, 1));

                int Routes(int east, int south)
                {
                    if (east == 0 || south == 0)
                    {
                        return 1;
                    }

                    return Routes(east - 1, south) + Routes(east, south - 1);
                }
                """,
                "What does this print?",
                ["3", "2", "1", "4"],
                0,
                "Routes(2, 1) is Routes(1, 1) + Routes(2, 0). Routes(1, 1) is Routes(0, 1) + Routes(1, 0), which is 2, and Routes(2, 0) is 1. That's 3."),
            new PredictQuestion(
                """
                Console.WriteLine(SumToLoop(4));

                int SumToLoop(int n)
                {
                    int total = 1;
                    for (int i = 1; i <= n; i++)
                    {
                        total += i;
                    }

                    return total;
                }
                """,
                "This loop was meant to replace SumTo. What does it print?",
                ["11", "10", "4", "0"],
                0,
                "The total starts at 1 instead of 0, the base case's answer, so every answer is one too big: 1 + 1 + 2 + 3 + 4 is 11."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Countdown with a loop",
                Prompt = """
                    Rewrite `Countdown` with a for loop instead of recursion, so it prints exactly the same thing:

                    ```text
                    5
                    4
                    3
                    2
                    1
                    Charge!
                    ```

                    When you've finished, the method shouldn't call itself any more.
                    """,
                StarterCode = """
                    Countdown(5);

                    void Countdown(int n)
                    {
                        if (n <= 0)
                        {
                            Console.WriteLine("Charge!");
                        }
                        else
                        {
                            Console.WriteLine(n);
                            Countdown(n - 1);
                        }
                    }
                    """,
                ExpectedOutput = "5\n4\n3\n2\n1\nCharge!",
                MustContain = ["for ("],
                MustNotContain = ["Countdown(n - 1)"],
                Hint = "Count i down from n while i > 0, printing i each time round. After the loop, print Charge!, which was the base case.",
                Solution = """
                    Countdown(5);

                    void Countdown(int n)
                    {
                        for (int i = n; i > 0; i--)
                        {
                            Console.WriteLine(i);
                        }

                        Console.WriteLine("Charge!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Add them up with a loop",
                Prompt = """
                    Write `int SumTo(int n)` with a for loop, not recursion. Start the total at 0, the base case's answer, and add each number from 1 to n. Print the totals for 10 and 100:

                    ```text
                    55
                    5050
                    ```
                    """,
                ExpectedOutput = "55\n5050",
                MustContain = ["for ("],
                MustNotContain = ["SumTo(n - 1)", "5050"],
                Hint = "int total = 0; then a for loop from 1 up to and including n, adding i each time. Return the total after the loop.",
                Solution = """
                    Console.WriteLine(SumTo(10));
                    Console.WriteLine(SumTo(100));

                    int SumTo(int n)
                    {
                        int total = 0;
                        for (int i = 1; i <= n; i++)
                        {
                            total += i;
                        }

                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The storm rune, looped",
                Prompt = """
                    A storm rune's power is 1 at level 0, and triples with each level. Lesson 1.14.2 wrote it recursively; write `int StormPower(int level)` with a for loop instead: start at 1, and multiply by 3, level times. Print levels 0 to 4:

                    ```text
                    Level 0: 1
                    Level 1: 3
                    Level 2: 9
                    Level 3: 27
                    Level 4: 81
                    ```
                    """,
                ExpectedOutput = "Level 0: 1\nLevel 1: 3\nLevel 2: 9\nLevel 3: 27\nLevel 4: 81",
                MustContain = ["for ("],
                MustNotContain = ["StormPower(level - 1)", "Math.Pow", "81"],
                Hint = "It's the looped RunePower from the examples, with *= 3 in place of *= 2.",
                Solution = """
                    for (int level = 0; level <= 4; level++)
                    {
                        Console.WriteLine($"Level {level}: {StormPower(level)}");
                    }

                    int StormPower(int level)
                    {
                        int power = 1;
                        for (int i = 1; i <= level; i++)
                        {
                            power *= 3;
                        }

                        return power;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From a loop to recursion",
                Prompt = """
                    This `Stars` uses a loop. Rewrite it recursively, with no loop: the base case, a count of 0, ends the line, and the recursive case writes one `*` and calls `Stars(count - 1)`. The output stays the same:

                    ```text
                    ******
                    **
                    ```
                    """,
                StarterCode = """
                    Stars(6);
                    Stars(2);

                    void Stars(int count)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            Console.Write("*");
                        }

                        Console.WriteLine();
                    }
                    """,
                ExpectedOutput = "******\n**",
                MustContain = ["Stars(count - 1)"],
                MustNotContain = ["for (", "while ("],
                Hint = "The loop's body becomes the recursive case, and what came after the loop becomes the base case.",
                Solution = """
                    Stars(6);
                    Stars(2);

                    void Stars(int count)
                    {
                        if (count == 0)
                        {
                            Console.WriteLine();
                        }
                        else
                        {
                            Console.Write("*");
                            Stars(count - 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: both ways",
                Prompt = """
                    Without looking back, write the same total twice: `int SumRecursive(int n)`, which calls itself, and `int SumLoop(int n)`, which uses a for loop. Both add up the numbers from 1 to n. Print both for 6, and then both for 0, side by side:

                    ```text
                    21 21
                    0 0
                    ```
                    """,
                ExpectedOutput = "21 21\n0 0",
                MustContain = ["SumRecursive(n - 1)", "for ("],
                MustNotContain = ["21"],
                Hint = "SumRecursive: return 0 when n <= 0, otherwise n + SumRecursive(n - 1). SumLoop: a total that starts at 0, with i going from 1 to n.",
                Solution = """
                    Console.WriteLine($"{SumRecursive(6)} {SumLoop(6)}");
                    Console.WriteLine($"{SumRecursive(0)} {SumLoop(0)}");

                    int SumRecursive(int n)
                    {
                        if (n <= 0)
                        {
                            return 0;
                        }

                        return n + SumRecursive(n - 1);
                    }

                    int SumLoop(int n)
                    {
                        int total = 0;
                        for (int i = 1; i <= n; i++)
                        {
                            total += i;
                        }

                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Poison, looped",
                Prompt = """
                    Lesson 1.14.1's poison deals its damage, then half as much the next turn, and so on until it deals 0. Write `int PoisonTotal(int damage)` with a while loop instead of recursion: while damage is above 0, add it to the total and halve it with `damage /= 2`. Print the totals for 20 and 7:

                    ```text
                    A poison of 20 deals 38 in total.
                    A poison of 7 deals 11 in total.
                    ```
                    """,
                ExpectedOutput = "A poison of 20 deals 38 in total.\nA poison of 7 deals 11 in total.",
                MustContain = ["while (", "damage /= 2"],
                MustNotContain = ["PoisonTotal(damage / 2)", "38"],
                Hint = "Start the total at 0, the base case's answer. The parameter is the method's own copy, so halving it in the loop is fine.",
                Solution = """
                    Console.WriteLine($"A poison of 20 deals {PoisonTotal(20)} in total.");
                    Console.WriteLine($"A poison of 7 deals {PoisonTotal(7)} in total.");

                    int PoisonTotal(int damage)
                    {
                        int total = 0;
                        while (damage > 0)
                        {
                            total += damage;
                            damage /= 2;
                        }

                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The biggest hit, both ways",
                Prompt = """
                    Find the biggest hit in an array, both ways:

                    - `int BiggestLoop(int[] values)` goes through the array with a foreach loop, keeping the biggest so far with `Math.Max`.
                    - `int BiggestFrom(int[] values, int index)` is recursive. When index is the last index, the answer is that value. Otherwise it's the bigger of `values[index]` and `BiggestFrom(values, index + 1)`.

                    Print both for the hits `[14, 31, 9, 27]`:

                    ```text
                    Loop: 31
                    Recursion: 31
                    ```
                    """,
                ExpectedOutput = "Loop: 31\nRecursion: 31",
                MustContain = ["foreach", "BiggestFrom(values, index + 1)"],
                MustNotContain = ["Max()", "Array.Sort"],
                Hint = "The last index is values.Length - 1. In the loop, start biggest at values[0].",
                Solution = """
                    int[] hits = [14, 31, 9, 27];
                    Console.WriteLine($"Loop: {BiggestLoop(hits)}");
                    Console.WriteLine($"Recursion: {BiggestFrom(hits, 0)}");

                    int BiggestLoop(int[] values)
                    {
                        int biggest = values[0];
                        foreach (int value in values)
                        {
                            biggest = Math.Max(biggest, value);
                        }

                        return biggest;
                    }

                    int BiggestFrom(int[] values, int index)
                    {
                        if (index == values.Length - 1)
                        {
                            return values[index];
                        }

                        return Math.Max(values[index], BiggestFrom(values, index + 1));
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The rogue's routes",
                Prompt = """
                    A rogue moving through the grid dungeon can step east, step south, or slip diagonally: one step east and one south at once. Write a recursive method `int RogueRoutes(int east, int south)` that counts the rogue's routes. The base case is the same as Routes: when either direction has no steps left, there's 1 route. The recursive case branches three ways: after an east step, after a south step, and after a diagonal step. Print the routes for three rooms:

                    ```text
                    1 east, 1 south: 3 routes
                    2 east, 2 south: 13 routes
                    3 east, 3 south: 63 routes
                    ```

                    This is a job for recursion: every room branches.
                    """,
                ExpectedOutput = "1 east, 1 south: 3 routes\n2 east, 2 south: 13 routes\n3 east, 3 south: 63 routes",
                MustContain = ["RogueRoutes(east - 1, south - 1)"],
                MustNotContain = ["for (", "while (", "63"],
                Hint = "Add three calls together: RogueRoutes(east - 1, south), RogueRoutes(east, south - 1) and RogueRoutes(east - 1, south - 1).",
                Solution = """
                    Console.WriteLine($"1 east, 1 south: {RogueRoutes(1, 1)} routes");
                    Console.WriteLine($"2 east, 2 south: {RogueRoutes(2, 2)} routes");
                    Console.WriteLine($"3 east, 3 south: {RogueRoutes(3, 3)} routes");

                    int RogueRoutes(int east, int south)
                    {
                        if (east == 0 || south == 0)
                        {
                            return 1;
                        }

                        return RogueRoutes(east - 1, south) + RogueRoutes(east, south - 1) + RogueRoutes(east - 1, south - 1);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.5.d1",
                Prompt = """
                    This loop replaced a recursive SumTo, which gave 55 for 10. It should print `55`, but it prints `45`. Fix the loop.
                    """,
                BrokenCode = """
                    Console.WriteLine(SumTo(10));

                    int SumTo(int n)
                    {
                        int total = 0;
                        for (int i = 1; i < n; i++)
                        {
                            total += i;
                        }

                        return total;
                    }
                    """,
                ExpectedOutput = "55",
                Hint = "The recursive version added n itself before going smaller. Does this loop ever add 10?",
                Solution = """
                    Console.WriteLine(SumTo(10));

                    int SumTo(int n)
                    {
                        int total = 0;
                        for (int i = 1; i <= n; i++)
                        {
                            total += i;
                        }

                        return total;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does iterative mean?",
                null,
                ["Solving a problem with a loop rather than with recursion", "Solving a problem with recursion", "Running a program again and again to test it", "Writing the same code twice"],
                0,
                "Iterative comes from iteration, one trip round a loop. An iterative solution repeats with a loop instead of calls."),
            new QuizQuestion(
                "Which job suits a loop best?",
                null,
                ["Adding up the numbers from 1 to a million", "Exploring a cave where every chamber has passages to more chambers", "Counting the items in bags that hold more bags", "Counting routes that branch at every room"],
                0,
                "Adding up is work in a straight line, and the input is big. A loop does it without adding any frames to the stack. The others all branch."),
            new QuizQuestion(
                "Which job suits recursion best?",
                null,
                ["Counting everything in a bag that can hold bags, which can hold more bags", "Printing the numbers from 1 to 10", "Asking for input until it's valid", "Adding up an array"],
                0,
                "Bags inside bags branch and nest, and recursion follows every branch and comes back. The others are straight lines, which suit a loop."),
            new QuizQuestion(
                "You turn the recursive RunePower into a loop. What should power start at?",
                null,
                ["1, the base case's answer", "0", "The level", "2"],
                0,
                "The base case's answer becomes the starting value. Starting a product at 0 would make every answer 0."),
            new QuizQuestion(
                "Why can't a loop overflow the stack?",
                null,
                ["It makes no calls, so it adds no frames, however many times it goes round", "The compiler checks loops", "Loops can only go round a thousand times", "It can, if the loop is long enough"],
                0,
                "Only calls put frames on the stack. A loop repeats inside one frame."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.5.c1", "What does iterative mean?", "Solving a problem with a loop rather than with recursion."),
            new RecapCard("1.14.5.c2", "When is a loop the better choice?", "For work in a straight line, especially with a big input: a loop adds no frames, so it can't overflow the stack."),
            new RecapCard("1.14.5.c3", "When is recursion the better choice?", "When the problem branches or nests, like rooms leading to more rooms, and the depth stays small."),
            new RecapCard("1.14.5.c4", "Turning recursion into a loop, what becomes the starting value?", "The base case's answer: 0 for a total, 1 for a product."),
        ],
    };

    private static LessonContent ClassicProblems() => new()
    {
        LessonId = "1.14.6",
        Concept = """
            Three problems turn up in almost every introduction to recursion, because each one teaches something different. Factorial is recursion at its simplest. Fibonacci shows how a method with two recursive calls can repeat the same work over and over. And folder trees show the kind of problem recursion is really made for.

            **Factorial.** The **factorial** of a number is every whole number from 1 up to it, multiplied together. It's written with an exclamation mark: 4! is 4 × 3 × 2 × 1, which is 24. It counts the ways to put things in order: four heroes can line up to cross a narrow bridge in 24 different orders. Its definition is already recursive, because 4! is 4 × 3!. The base case is 1! (and 0!), which is 1:

            ```
            long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
            ```

            Factorials grow fast. 12! is 479,001,600, which fits in an int, but 13! is over 6 billion, which doesn't. That's why Factorial returns a long, which holds every factorial up to 20!. 21! is too big even for a long, and it overflows with no error, as lesson 1.10.7 showed.

            **Fibonacci.** In the **Fibonacci sequence**, each number is the two before it added together: 0, 1, 1, 2, 3, 5, 8, 13, 21 and on. The method has two base cases, for the first two numbers, and two recursive calls:

            ```
            long Fib(int n) => n <= 1 ? n : Fib(n - 1) + Fib(n - 2);
            ```

            It's right, but it's slow. `Fib(5)` calls `Fib(4)` and `Fib(3)`, but `Fib(4)` calls `Fib(3)` again, and each of those calls `Fib(2)`. The same answers are worked out over and over: `Fib(25)` makes 242,785 calls. The cure is to stop repeating work. Carry the last two numbers along as you go, the way a loop would, and each step needs just one call:

            ```
            long FastFib(int n, long current, long next) => n == 0 ? current : FastFib(n - 1, next, current + next);
            ```

            `FastFib(25, 0, 1)` starts with the first two numbers, and each call moves the pair one step along the sequence. After 25 steps, `current` holds the answer: 26 calls instead of 242,785.

            **Folder trees.** A folder holds files and more folders, which hold files and more folders. Data shaped like this, where each part can hold more parts of the same kind, is called a **tree**. Games are full of them: bags inside bags, chambers off chambers, quests made of smaller quests.

            A loop can go through one folder, but it can't know how deep the folders go. Recursion can. To count the files in a folder, count the ones directly inside it, then add the count for each folder inside it, worked out the same way. This program describes a small tree of save folders, with switch expressions saying what's inside each one:

            ```
            Console.WriteLine(CountFiles("Saves"));

            int CountFiles(string folder)
            {
                int count = FilesIn(folder).Length;
                foreach (string inner in FoldersIn(folder))
                {
                    count += CountFiles(inner);
                }

                return count;
            }

            string[] FoldersIn(string folder) => folder switch
            {
                "Saves" => ["Ayla", "Bram"],
                "Ayla" => ["Backups"],
                _ => [],
            };

            string[] FilesIn(string folder) => folder switch
            {
                "Saves" => ["settings.txt"],
                "Ayla" => ["slot1.sav", "slot2.sav"],
                "Backups" => ["slot1.old"],
                "Bram" => ["slot1.sav"],
                _ => [],
            };
            ```

            ```text
            5
            ```

            CountFiles has no `if`, and yet it has a base case: a folder with no folders inside, where the foreach goes round zero times and the method returns straight away. `[]` is an empty array. Real folders on a phone work exactly the same way, and unit 4.7 shows how to read them.

            **Common mistakes:**

            - Factorials in an int past 12!, or in a long past 20!. They overflow without an error, and the answer is wrong.
            - The two-call Fib with a big n. It never goes more than n frames deep, so it won't overflow the stack, but it can run for minutes. When Sharpen checks an exercise, it stops the program after 10 seconds.
            - A tree walk that calls itself for the inner folders but throws the answer away: `CountFiles(inner);` instead of `count += CountFiles(inner);`.
            """,
        UnderTheHood = """
            **How big is 20!?** It's 2,432,902,008,176,640,000. The biggest value a long can hold is 9,223,372,036,854,775,807, so 21!, at about 51 billion billion, doesn't fit.

            **Counting Fibonacci's calls.** The two-call `Fib(n)` makes 2 × `Fib(n + 1)` - 1 calls in all, so its work grows as fast as its answers do. Each step up multiplies the work by about 1.6: `Fib(30)` makes 2,692,537 calls, and `Fib(40)` over 330 million.

            **Remembering answers.** Another cure keeps each answer in an array the first time it's worked out, and looks it up every time after that, so each `Fib(k)` is worked out only once. Trading a little memory for a lot of time like this is one of the most common moves in programming, and lesson 15.3.11 builds it into a technique.

            **Trees are usually shallow.** A folder tree is only as deep as its folders are nested, which is usually a handful of levels, so recursion is safe for it, even when the tree is huge. What uses up the stack is how far down a tree goes, not how many folders it has.
            """,
        Words =
        [
            new GlossaryWord("factorial", "A number multiplied by every whole number below it, down to 1. The factorial of 4, written 4!, is 4 × 3 × 2 × 1, which is 24."),
            new GlossaryWord("Fibonacci sequence", "The numbers 0, 1, 1, 2, 3, 5, 8 and on, where each one is the two before it added together."),
            new GlossaryWord("tree", "Data where each part can hold more parts of the same kind, such as folders inside folders, or bags inside bags."),
        ],
        Examples =
        [
            new WorkedExample(
                "Lining up the party",
                """
                for (int heroes = 2; heroes <= 5; heroes++)
                {
                    Console.WriteLine($"{heroes} heroes can line up in {Factorial(heroes)} ways.");
                }

                Console.WriteLine($"20! = {Factorial(20):N0}");

                long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
                """,
                """
                The loop prints 2, 6, 24 and 120 ways for 2 to 5 heroes. Then `20! = 2,432,902,008,176,640,000`, with commas from the N0 format (lesson 1.11.9).

                `Factorial` is the definition written as code. `Factorial(4)` is 4 × `Factorial(3)`, which is 3 × `Factorial(2)`, which is 2 × `Factorial(1)`, the base case, 1. Multiplying on the way back gives 24. `n * Factorial(n - 1)` multiplies an int by a long, so the answer is a long too, and there's room for 20!.

                **Try this:** print `Factorial(21)`. It overflows, and prints a negative number.
                """),
            new WorkedExample(
                "Fibonacci, slow and fast",
                """
                int calls = 0;
                long slow = SlowFib(20, ref calls);
                Console.WriteLine($"Slow: Fib(20) = {slow}, in {calls:N0} calls");
                Console.WriteLine($"Fast: Fib(20) = {FastFib(20, 0, 1)}");
                Console.WriteLine($"Fast: Fib(80) = {FastFib(80, 0, 1):N0}");

                long SlowFib(int n, ref int count)
                {
                    count++;
                    if (n <= 1)
                    {
                        return n;
                    }

                    return SlowFib(n - 1, ref count) + SlowFib(n - 2, ref count);
                }

                long FastFib(int n, long current, long next) => n == 0 ? current : FastFib(n - 1, next, current + next);
                """,
                """
                This prints:

                ```text
                Slow: Fib(20) = 6765, in 21,891 calls
                Fast: Fib(20) = 6765
                Fast: Fib(80) = 23,416,728,348,467,685
                ```

                SlowFib counts its own calls in `calls`, which it's handed with ref (lesson 1.13.3), so every call adds to the same variable.

                FastFib carries a pair of neighbours along the sequence. `FastFib(20, 0, 1)` holds Fib(0) and Fib(1); the next call holds Fib(1) and Fib(2); and so on. After 20 steps, `current` holds Fib(20), and the base case hands it back. That's 21 calls instead of 21,891. For Fib(80), the slow version would need about 76 million billion calls.

                **Try this:** change every 20 in the code to 25, and watch the count of slow calls grow to 242,785.
                """),
            new WorkedExample(
                "A save-folder tree",
                """
                PrintTree("Saves", 0);

                void PrintTree(string folder, int depth)
                {
                    string indent = "".PadRight(depth * 2);
                    Console.WriteLine($"{indent}{folder}/");
                    foreach (string file in FilesIn(folder))
                    {
                        Console.WriteLine($"{indent}  {file}");
                    }

                    foreach (string inner in FoldersIn(folder))
                    {
                        PrintTree(inner, depth + 1);
                    }
                }

                string[] FoldersIn(string folder) => folder switch
                {
                    "Saves" => ["Ayla", "Bram"],
                    "Ayla" => ["Backups"],
                    _ => [],
                };

                string[] FilesIn(string folder) => folder switch
                {
                    "Saves" => ["settings.txt"],
                    "Ayla" => ["slot1.sav", "slot2.sav"],
                    "Backups" => ["slot1.old"],
                    "Bram" => ["slot1.sav"],
                    _ => [],
                };
                """,
                """
                This prints the whole tree, indented by depth:

                ```text
                Saves/
                  settings.txt
                  Ayla/
                    slot1.sav
                    slot2.sav
                    Backups/
                      slot1.old
                  Bram/
                    slot1.sav
                ```

                PrintTree prints the folder's name, then its files, two spaces further in, then calls itself for each folder inside, one level deeper. Each frame keeps its own `indent` (lesson 1.14.3), so every line shows how deep it is. Bram is printed after the whole of Ayla's branch, Backups included, because the call for Ayla has to finish first.

                **Try this:** give Bram a folder of his own, called `Maps`, with a file `world.map` in it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Factorial(5));

                long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
                """,
                "What does this print?",
                ["120", "15", "24", "5"],
                0,
                "5 × 4 × 3 × 2 × 1 is 120. 15 would be adding instead of multiplying, and 24 is 4!."),
            new PredictQuestion(
                """
                Console.WriteLine(Fib(6));

                long Fib(int n) => n <= 1 ? n : Fib(n - 1) + Fib(n - 2);
                """,
                "What does this print?",
                ["8", "5", "13", "6"],
                0,
                "The sequence goes 0, 1, 1, 2, 3, 5, 8, and Fib(0) is the first number, so Fib(6) is 8."),
            new PredictQuestion(
                """
                Console.WriteLine(CountItems("Pack"));

                int CountItems(string bag)
                {
                    int total = ItemsIn(bag);
                    foreach (string inner in BagsIn(bag))
                    {
                        total += CountItems(inner);
                    }

                    return total;
                }

                int ItemsIn(string bag) => bag == "Pack" ? 2 : 3;

                string[] BagsIn(string bag) => bag switch
                {
                    "Pack" => ["Pouch", "Purse"],
                    _ => [],
                };
                """,
                "The pack holds 2 items and two bags, and each of those bags holds 3 items. What does this print?",
                ["8", "2", "5", "6"],
                0,
                "2 items in the pack, plus 3 in the pouch and 3 in the purse. The pouch and purse hold no bags, so their foreach loops go round zero times."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Lining up the heroes",
                Prompt = """
                    Write `long Factorial(int n)` recursively: when n is 1 or less, the answer is 1, and otherwise it's n times the factorial of n - 1. Use it to print how many ways 3, 4 and 6 heroes can line up:

                    ```text
                    3 heroes: 6 ways
                    4 heroes: 24 ways
                    6 heroes: 720 ways
                    ```
                    """,
                ExpectedOutput = "3 heroes: 6 ways\n4 heroes: 24 ways\n6 heroes: 720 ways",
                MustContain = ["Factorial(n - 1)"],
                MustNotContain = ["for (", "while (", "720"],
                Hint = "One line with the conditional operator: n <= 1 ? 1 : n * Factorial(n - 1). Or an if for the base case, then a return.",
                Solution = """
                    Console.WriteLine($"3 heroes: {Factorial(3)} ways");
                    Console.WriteLine($"4 heroes: {Factorial(4)} ways");
                    Console.WriteLine($"6 heroes: {Factorial(6)} ways");

                    long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The classic Fibonacci",
                Prompt = """
                    Write `long Fib(int n)` the classic way, with two recursive calls: when n is 1 or less, the answer is n itself, and otherwise it's `Fib(n - 1) + Fib(n - 2)`. The loop at the top then prints the first eleven numbers of the sequence:

                    ```text
                    0 1 1 2 3 5 8 13 21 34 55
                    ```
                    """,
                StarterCode = """
                    for (int n = 0; n <= 10; n++)
                    {
                        Console.Write($"{Fib(n)} ");
                    }

                    Console.WriteLine();

                    // Write Fib here.
                    """,
                ExpectedOutput = "0 1 1 2 3 5 8 13 21 34 55",
                MustContain = ["Fib(n - 1) + Fib(n - 2)"],
                Hint = "Both base cases fit in one test: when n <= 1, Fib(0) is 0 and Fib(1) is 1, so the answer is n.",
                Solution = """
                    for (int n = 0; n <= 10; n++)
                    {
                        Console.Write($"{Fib(n)} ");
                    }

                    Console.WriteLine();

                    long Fib(int n) => n <= 1 ? n : Fib(n - 1) + Fib(n - 2);
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Everything in the pack",
                Prompt = """
                    A traveller's pack is a tree. It holds 3 items, a pouch and a quiver; the pouch holds 2 items and a purse; the purse holds 5 coins; and the quiver holds 12 arrows. `BagsIn` and `ItemsIn` say what's directly inside each bag. Write a recursive `int CountItems(string bag)` that starts with the bag's own items, then adds `CountItems` for each bag inside it, with a foreach. It should print:

                    ```text
                    Items in the pack: 22
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"Items in the pack: {CountItems("Pack")}");

                    // Write CountItems here.

                    string[] BagsIn(string bag) => bag switch
                    {
                        "Pack" => ["Pouch", "Quiver"],
                        "Pouch" => ["Purse"],
                        _ => [],
                    };

                    int ItemsIn(string bag) => bag switch
                    {
                        "Pack" => 3,
                        "Pouch" => 2,
                        "Purse" => 5,
                        "Quiver" => 12,
                        _ => 0,
                    };
                    """,
                ExpectedOutput = "Items in the pack: 22",
                MustContain = ["foreach"],
                MustNotContain = ["22"],
                Hint = "It has the same shape as CountFiles: a total that starts at ItemsIn(bag), and a foreach over BagsIn(bag) that adds CountItems of each one.",
                Solution = """
                    Console.WriteLine($"Items in the pack: {CountItems("Pack")}");

                    int CountItems(string bag)
                    {
                        int total = ItemsIn(bag);
                        foreach (string inner in BagsIn(bag))
                        {
                            total += CountItems(inner);
                        }

                        return total;
                    }

                    string[] BagsIn(string bag) => bag switch
                    {
                        "Pack" => ["Pouch", "Quiver"],
                        "Pouch" => ["Purse"],
                        _ => [],
                    };

                    int ItemsIn(string bag) => bag switch
                    {
                        "Pack" => 3,
                        "Pouch" => 2,
                        "Purse" => 5,
                        "Quiver" => 12,
                        _ => 0,
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: Fibonacci",
                Prompt = """
                    Without looking back, write the classic two-call `long Fib(int n)`, and print Fib(10) and Fib(15):

                    ```text
                    55
                    610
                    ```
                    """,
                ExpectedOutput = "55\n610",
                MustContain = ["Fib(n - 2)"],
                MustNotContain = ["for (", "while (", "610"],
                Hint = "Two base cases in one: when n is 0 or 1, the answer is n. Otherwise add the two numbers before it.",
                Solution = """
                    Console.WriteLine(Fib(10));
                    Console.WriteLine(Fib(15));

                    long Fib(int n) => n <= 1 ? n : Fib(n - 1) + Fib(n - 2);
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Fibonacci, fast",
                Prompt = """
                    Write `long FastFib(int n, long current, long next)`, which carries two neighbours along the sequence. When n is 0, the answer is current. Otherwise it calls `FastFib(n - 1, next, current + next)`. Start it with 0 and 1, the first two numbers, and print Fib(50) and Fib(90), which the two-call version could never finish in time:

                    ```text
                    Fib(50) = 12586269025
                    Fib(90) = 2880067194370816120
                    ```
                    """,
                ExpectedOutput = "Fib(50) = 12586269025\nFib(90) = 2880067194370816120",
                MustContain = ["FastFib(n - 1, next, current + next)"],
                MustNotContain = ["Fib(n - 2)", "12586269025"],
                Hint = "One line with the conditional operator, like Fib. Call it as FastFib(50, 0, 1).",
                Solution = """
                    Console.WriteLine($"Fib(50) = {FastFib(50, 0, 1)}");
                    Console.WriteLine($"Fib(90) = {FastFib(90, 0, 1)}");

                    long FastFib(int n, long current, long next) => n == 0 ? current : FastFib(n - 1, next, current + next);
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Draw the folder tree",
                Prompt = """
                    Write a recursive `void PrintTree(string folder, int depth)` that prints a folder tree. It prints the folder's name and a `/`, indented two spaces for each level of depth. Then it prints each of the folder's files, two spaces further in. Then it calls itself for each folder inside, with `depth + 1`. It should print:

                    ```text
                    Quests/
                      notes.txt
                      Main/
                        chapter1.txt
                        chapter2.txt
                      Side/
                        wolves.txt
                        Hunts/
                          bear.txt
                    ```
                    """,
                StarterCode = """
                    PrintTree("Quests", 0);

                    // Write PrintTree here.

                    string[] FoldersIn(string folder) => folder switch
                    {
                        "Quests" => ["Main", "Side"],
                        "Side" => ["Hunts"],
                        _ => [],
                    };

                    string[] FilesIn(string folder) => folder switch
                    {
                        "Quests" => ["notes.txt"],
                        "Main" => ["chapter1.txt", "chapter2.txt"],
                        "Side" => ["wolves.txt"],
                        "Hunts" => ["bear.txt"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "Quests/\n  notes.txt\n  Main/\n    chapter1.txt\n    chapter2.txt\n  Side/\n    wolves.txt\n    Hunts/\n      bear.txt",
                MustContain = ["depth + 1"],
                MustNotContain = ["chapter1.txt\")"],
                Hint = "string indent = \"\".PadRight(depth * 2); then one WriteLine for the folder, a foreach for the files, and a foreach for the folders that makes the recursive call.",
                Solution = """
                    PrintTree("Quests", 0);

                    void PrintTree(string folder, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        Console.WriteLine($"{indent}{folder}/");
                        foreach (string file in FilesIn(folder))
                        {
                            Console.WriteLine($"{indent}  {file}");
                        }

                        foreach (string inner in FoldersIn(folder))
                        {
                            PrintTree(inner, depth + 1);
                        }
                    }

                    string[] FoldersIn(string folder) => folder switch
                    {
                        "Quests" => ["Main", "Side"],
                        "Side" => ["Hunts"],
                        _ => [],
                    };

                    string[] FilesIn(string folder) => folder switch
                    {
                        "Quests" => ["notes.txt"],
                        "Main" => ["chapter1.txt", "chapter2.txt"],
                        "Side" => ["wolves.txt"],
                        "Hunts" => ["bear.txt"],
                        _ => [],
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count the calls",
                Prompt = """
                    Find out how hard the two-call Fibonacci works. Write `long SlowFib(int n, ref int count)`, which adds 1 to count every time it runs, then works like the classic Fib, passing `ref count` on to both of its calls. Print the answers and the counts for 10 and 15, setting the count back to 0 before each one:

                    ```text
                    Fib(10) = 55 in 177 calls
                    Fib(15) = 610 in 1973 calls
                    ```
                    """,
                ExpectedOutput = "Fib(10) = 55 in 177 calls\nFib(15) = 610 in 1973 calls",
                MustContain = ["ref count"],
                MustNotContain = ["177", "1973"],
                Hint = "Keep a variable calls at the top and pass it as SlowFib(10, ref calls). Store the answer in a variable before printing, so the count is complete when you print it.",
                Solution = """
                    int calls = 0;
                    long answer = SlowFib(10, ref calls);
                    Console.WriteLine($"Fib(10) = {answer} in {calls} calls");

                    calls = 0;
                    answer = SlowFib(15, ref calls);
                    Console.WriteLine($"Fib(15) = {answer} in {calls} calls");

                    long SlowFib(int n, ref int count)
                    {
                        count++;
                        if (n <= 1)
                        {
                            return n;
                        }

                        return SlowFib(n - 1, ref count) + SlowFib(n - 2, ref count);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Quests inside quests",
                Prompt = """
                    A big quest is made of smaller quests, which can have parts of their own, and every quest gives some XP. Write:

                    - `string[] PartsOf(string quest)`, a switch expression. The Lost Lantern is made of Find the Map and Cross the Marsh; Cross the Marsh is made of Build a Raft; any other quest has no parts.
                    - `int XpOf(string quest)`, another switch expression. The Lost Lantern gives 200, Find the Map 80, Cross the Marsh 120 and Build a Raft 50; any other quest gives 0.
                    - A recursive `int TotalXp(string quest)`: the quest's own XP, plus the total XP of each of its parts.

                    Then print:

                    ```text
                    The Lost Lantern: 450 XP in all
                    Cross the Marsh: 170 XP in all
                    ```
                    """,
                ExpectedOutput = "The Lost Lantern: 450 XP in all\nCross the Marsh: 170 XP in all",
                MustContain = ["foreach", "switch"],
                MustNotContain = ["450", "170"],
                Hint = "TotalXp has the same shape as CountFiles: start at XpOf(quest), then add TotalXp for each part in a foreach.",
                Solution = """
                    Console.WriteLine($"The Lost Lantern: {TotalXp("The Lost Lantern")} XP in all");
                    Console.WriteLine($"Cross the Marsh: {TotalXp("Cross the Marsh")} XP in all");

                    int TotalXp(string quest)
                    {
                        int total = XpOf(quest);
                        foreach (string part in PartsOf(quest))
                        {
                            total += TotalXp(part);
                        }

                        return total;
                    }

                    string[] PartsOf(string quest) => quest switch
                    {
                        "The Lost Lantern" => ["Find the Map", "Cross the Marsh"],
                        "Cross the Marsh" => ["Build a Raft"],
                        _ => [],
                    };

                    int XpOf(string quest) => quest switch
                    {
                        "The Lost Lantern" => 200,
                        "Find the Map" => 80,
                        "Cross the Marsh" => 120,
                        "Build a Raft" => 50,
                        _ => 0,
                    };
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.6.d1",
                Prompt = """
                    There are 5 save files in this tree, so the program should print `5`. It prints `1`: only the file directly inside Saves is counted. Fix CountFiles.
                    """,
                BrokenCode = """
                    Console.WriteLine(CountFiles("Saves"));

                    int CountFiles(string folder)
                    {
                        int count = FilesIn(folder).Length;
                        foreach (string inner in FoldersIn(folder))
                        {
                            CountFiles(inner);
                        }

                        return count;
                    }

                    string[] FoldersIn(string folder) => folder switch
                    {
                        "Saves" => ["Ayla", "Bram"],
                        "Ayla" => ["Backups"],
                        _ => [],
                    };

                    string[] FilesIn(string folder) => folder switch
                    {
                        "Saves" => ["settings.txt"],
                        "Ayla" => ["slot1.sav", "slot2.sav"],
                        "Backups" => ["slot1.old"],
                        "Bram" => ["slot1.sav"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "5",
                Hint = "The call inside the foreach works out each inner folder's count. What happens to the number it gives back?",
                Solution = """
                    Console.WriteLine(CountFiles("Saves"));

                    int CountFiles(string folder)
                    {
                        int count = FilesIn(folder).Length;
                        foreach (string inner in FoldersIn(folder))
                        {
                            count += CountFiles(inner);
                        }

                        return count;
                    }

                    string[] FoldersIn(string folder) => folder switch
                    {
                        "Saves" => ["Ayla", "Bram"],
                        "Ayla" => ["Backups"],
                        _ => [],
                    };

                    string[] FilesIn(string folder) => folder switch
                    {
                        "Saves" => ["settings.txt"],
                        "Ayla" => ["slot1.sav", "slot2.sav"],
                        "Backups" => ["slot1.old"],
                        "Bram" => ["slot1.sav"],
                        _ => [],
                    };
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is 4!, the factorial of 4?",
                null,
                ["24: 4 × 3 × 2 × 1", "10: 4 + 3 + 2 + 1", "16: 4 × 4", "4"],
                0,
                "A factorial multiplies every whole number from 1 up to the number. Adding them gives 10, which is something else."),
            new QuizQuestion(
                "Why does Factorial return a long, not an int?",
                null,
                ["Factorials grow so fast that 13! is already too big for an int", "A long is faster to work with", "Recursive methods must return a long", "So it can hold numbers with a decimal point"],
                0,
                "12! is the biggest factorial that fits in an int. A long holds them up to 20!."),
            new QuizQuestion(
                "Why is the two-call Fib so slow for big numbers?",
                null,
                ["It works out the same smaller answers over and over", "It goes so deep that the stack overflows", "Adding long numbers is slow", "It has two base cases"],
                0,
                "Fib(n - 1) and Fib(n - 2) each repeat most of the other's work, so the number of calls grows as fast as the answers. It's never more than n frames deep, though."),
            new QuizQuestion(
                "In programming, what is a tree?",
                null,
                ["Data where each part can hold more parts of the same kind, like folders inside folders", "A list of numbers in order", "A loop inside a loop", "A method with two recursive calls"],
                0,
                "Folders in folders, bags in bags and quests made of quests are all trees. Recursion is the natural way to walk through one."),
            new QuizQuestion(
                "CountFiles has no if. Where is its base case?",
                null,
                ["A folder with no folders inside: the foreach goes round zero times, and the method returns", "There isn't one, so it overflows the stack", "In the switch expression's _ arm", "At the top of the program"],
                0,
                "When FoldersIn gives back an empty array, there are no more calls to make, and the method returns its own count."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.6.c1", "What is a factorial?", "A number multiplied by every whole number below it, down to 1. 4! is 24, and it's the number of ways to put 4 things in order."),
            new RecapCard("1.14.6.c2", "Why is the two-call Fibonacci slow, and how do you fix it?", "It works out the same answers over and over. Carry the last two numbers along instead, so each step needs one call."),
            new RecapCard("1.14.6.c3", "How do you walk a tree with recursion?", "Deal with this part's own contents, then call the method for each part inside it. A part with nothing inside is the base case."),
        ],
    };

    private static LessonContent ProjectCaveExplorer() => new()
    {
        LessonId = "1.14.7",
        Concept = """
            **What you'll build:** an explorer for the Ember Caves. The caves are a tree: each chamber has passages leading deeper, to more chambers, and some chambers hold gold. Your program maps the whole cave, counts its chambers and its gold, finds how deep it goes, and finds the way to any chamber. Every one of those jobs is a recursive method.

            **A sample run:**

            ```text
            THE EMBER CAVES

            Entrance
              Mossy Hall (12 gold)
                Crystal Pool (30 gold)
                Bat Roost (5 gold)
                  Narrow Crack
              Collapsed Tunnel (8 gold)
                Dragon's Lair (100 gold)

            Chambers: 7
            Gold: 155
            Deepest chamber: 3 passages in
            Way to Dragon's Lair: Entrance > Collapsed Tunnel > Dragon's Lair
            Way to Narrow Crack: Entrance > Mossy Hall > Bat Roost > Narrow Crack
            No way to Sunken Shrine.
            ```

            **The plan:**

            1. The cave as data: a switch expression saying where each chamber's passages lead, and a test that prints two of them.
            2. The map: a recursive method that prints each chamber, indented two spaces for each passage deeper.
            3. The gold: a second switch expression, and each chamber's gold on its line of the map.
            4. Count the chambers.
            5. Count the gold.
            6. Find how deep the deepest chamber is.
            7. Find the way to the dragon's lair.
            8. Find the way to any chamber, and say so when there's no way through.

            Each step is one exercise, and each starts from your code from the step before, so by the last one you have the whole explorer. Run it after every step.

            Every recursive method in it has the same shape, the one CountFiles had in lesson 1.14.6: do this chamber's part of the job, then call the same method for each chamber its passages lead to. A chamber with no passages is the base case, where the foreach goes round zero times. Put each method under a comment that says what it's for, and keep the two switch expressions, the cave's data, at the bottom of the file.
            """,
        UnderTheHood = """
            Programmers build a recursive program the way they build any other: in small steps, running it after each one. Here, that starts with the data. Before any recursive method exists, step 1 prints where two chambers lead, to check the switch expression says what you meant. A typo in a chamber's name would quietly send it to the `_` arm, with no passages, and no error to warn you.

            Each recursive method is tested from the bottom up. Try it first on a chamber with no passages, the base case: `CountChambers("Narrow Crack")` should be 1. Then on a chamber one level up: `CountChambers("Bat Roost")` should be 2. If those are right, the domino reasoning from lesson 1.14.2 says the rest will be too.

            When an answer comes out wrong, trace a small branch by hand (lesson 1.6.1), writing down each call and what it gives back. Or put a breakpoint inside the method, and watch the chamber change from stop to stop.

            Exploring a tree like this, going all the way down one passage before trying the next, is called depth-first search. Lesson 15.3.8 comes back to it, along with maps whose passages loop back on themselves, where an explorer has to remember where it's already been.
            """,
        Examples =
        [
            new WorkedExample(
                "The ranger guild",
                """
                ShowRanks("Guildmaster Oren", 0);
                Console.WriteLine($"Members: {CountMembers("Guildmaster Oren")}");

                void ShowRanks(string member, int depth)
                {
                    string indent = "".PadRight(depth * 2);
                    Console.WriteLine($"{indent}{member}");
                    foreach (string next in LedBy(member))
                    {
                        ShowRanks(next, depth + 1);
                    }
                }

                int CountMembers(string member)
                {
                    int count = 1;
                    foreach (string next in LedBy(member))
                    {
                        count += CountMembers(next);
                    }

                    return count;
                }

                string[] LedBy(string member) => member switch
                {
                    "Guildmaster Oren" => ["Captain Rhea", "Captain Tam"],
                    "Captain Rhea" => ["Scout Wren", "Scout Ash"],
                    _ => [],
                };
                """,
                """
                This prints the guild's ranks as a tree, and then how many members it has:

                ```text
                Guildmaster Oren
                  Captain Rhea
                    Scout Wren
                    Scout Ash
                  Captain Tam
                Members: 5
                ```

                A guild is a tree too: each member leads more members. `LedBy` is the data, and both methods have the shape the explorer uses: do this member's part, then the same for each member they lead. The scouts and Captain Tam lead nobody, so they're the base cases.

                **Try this:** give Captain Tam a scout of his own. Both methods pick him up without any change to their code.
                """),
            new WorkedExample(
                "Is the book in the library?",
                """
                Console.WriteLine(Holds("Library", "Map of the Marsh"));
                Console.WriteLine(Holds("Library", "Book of Storms"));

                bool Holds(string shelf, string book)
                {
                    if (Array.IndexOf(BooksOn(shelf), book) >= 0)
                    {
                        return true;
                    }

                    foreach (string inner in ShelvesIn(shelf))
                    {
                        if (Holds(inner, book))
                        {
                            return true;
                        }
                    }

                    return false;
                }

                string[] ShelvesIn(string shelf) => shelf switch
                {
                    "Library" => ["History", "Maps"],
                    "Maps" => ["Old Maps"],
                    _ => [],
                };

                string[] BooksOn(string shelf) => shelf switch
                {
                    "Library" => ["Guide to Emberfall"],
                    "History" => ["The First Kings"],
                    "Maps" => ["Roads of the West"],
                    "Old Maps" => ["Map of the Marsh"],
                    _ => [],
                };
                """,
                """
                This prints `True`, then `False`.

                Holds is a search. It has two ways to finish: it finds the book on this shelf and returns true at once, or it has looked everywhere below this shelf and returns false. As soon as one inner shelf says true, there's no need to look at the rest, so it returns straight away. `Array.IndexOf` (lesson 1.8.8) gives -1 when the book isn't on the shelf.

                Step 7 of the project searches the same way, but hands back the way it found instead of just true.

                **Try this:** put the Book of Storms on the History shelf, and run it again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Count("Hall"));

                int Count(string room)
                {
                    int count = 1;
                    foreach (string next in DoorsFrom(room))
                    {
                        count += Count(next);
                    }

                    return count;
                }

                string[] DoorsFrom(string room) => room switch
                {
                    "Hall" => ["Kitchen", "Stairs"],
                    "Stairs" => ["Attic"],
                    _ => [],
                };
                """,
                "What does this print?",
                ["4", "3", "2", "1"],
                0,
                "The hall counts itself, then the kitchen (1) and the stairs, which count themselves and the attic (2). That's 1 + 1 + 2, which is 4."),
            new PredictQuestion(
                """
                Show("Oren", 0);

                void Show(string member, int depth)
                {
                    string indent = "".PadRight(depth * 2);
                    Console.WriteLine($"{indent}{member}");
                    foreach (string next in LedBy(member))
                    {
                        Show(next, depth + 1);
                    }
                }

                string[] LedBy(string member) => member switch
                {
                    "Oren" => ["Rhea"],
                    "Rhea" => ["Wren"],
                    _ => [],
                };
                """,
                "How many spaces come before Wren on her line?",
                ["4", "2", "0", "6"],
                0,
                "Oren is at depth 0, Rhea at depth 1 and Wren at depth 2. Two spaces for each level of depth makes 4."),
            new PredictQuestion(
                """
                Console.WriteLine(WayTo("A", "Z") == "");

                string WayTo(string room, string target)
                {
                    if (room == target)
                    {
                        return room;
                    }

                    foreach (string next in DoorsFrom(room))
                    {
                        string way = WayTo(next, target);
                        if (way != "")
                        {
                            return $"{room} > {way}";
                        }
                    }

                    return "";
                }

                string[] DoorsFrom(string room) => room switch
                {
                    "A" => ["B", "C"],
                    _ => [],
                };
                """,
                "There's no room called Z. What does this print?",
                ["True", "False", "A > B > C", "Nothing: it never finishes"],
                0,
                "B and C have no doors, so each gives back empty text. A tries both, finds no way, and gives back empty text too, so the comparison is true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the cave as data",
                Prompt = """
                    Without looking back, write the start of the explorer. First, a method `string[] PassagesFrom(string chamber)`, a switch expression saying where each chamber's passages lead:

                    - The Entrance leads to the Mossy Hall and the Collapsed Tunnel.
                    - The Mossy Hall leads to the Crystal Pool and the Bat Roost.
                    - The Bat Roost leads to the Narrow Crack.
                    - The Collapsed Tunnel leads to the Dragon's Lair.
                    - Every other chamber has no passages: `[]`.

                    Then print the title, a blank line, and, as a test, where the Entrance and the Mossy Hall lead, using `string.Join(", ", ...)`:

                    ```text
                    THE EMBER CAVES

                    Entrance leads to: Mossy Hall, Collapsed Tunnel
                    Mossy Hall leads to: Crystal Pool, Bat Roost
                    ```

                    Write the names exactly as here, capitals and all: they're how chambers find each other.
                    """,
                ExpectedOutput = "THE EMBER CAVES\n\nEntrance leads to: Mossy Hall, Collapsed Tunnel\nMossy Hall leads to: Crystal Pool, Bat Roost",
                MustContain = ["switch", "string.Join"],
                MustNotContain = ["Mossy Hall, Collapsed"],
                Hint = "Each arm of the switch expression is a chamber's name in quotes, =>, and a collection expression of names, like [\"Narrow Crack\"]. The last arm is _ => [].",
                Solution = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Console.WriteLine("Entrance leads to: " + string.Join(", ", PassagesFrom("Entrance")));
                    Console.WriteLine("Mossy Hall leads to: " + string.Join(", ", PassagesFrom("Mossy Hall")));

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the map",
                Prompt = """
                    Replace the two test lines with a call to a recursive method `void Map(string chamber, int depth)`, starting from the Entrance at depth 0. Map prints the chamber's name, indented two spaces for each level of depth, then calls itself for each chamber its passages lead to, one level deeper:

                    ```text
                    THE EMBER CAVES

                    Entrance
                      Mossy Hall
                        Crystal Pool
                        Bat Roost
                          Narrow Crack
                      Collapsed Tunnel
                        Dragon's Lair
                    ```
                    """,
                StarterCode = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Console.WriteLine("Entrance leads to: " + string.Join(", ", PassagesFrom("Entrance")));
                    Console.WriteLine("Mossy Hall leads to: " + string.Join(", ", PassagesFrom("Mossy Hall")));

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "THE EMBER CAVES\n\nEntrance\n  Mossy Hall\n    Crystal Pool\n    Bat Roost\n      Narrow Crack\n  Collapsed Tunnel\n    Dragon's Lair",
                MustContain = ["depth + 1"],
                MustNotContain = ["leads to"],
                Hint = "string indent = \"\".PadRight(depth * 2); then a WriteLine for the chamber, and a foreach over PassagesFrom(chamber) that calls Map with depth + 1.",
                Solution = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        Console.WriteLine($"{indent}{chamber}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the gold",
                Prompt = """
                    Add a second switch expression at the bottom, `int GoldIn(string chamber)`: the Mossy Hall holds 12 gold, the Crystal Pool 30, the Bat Roost 5, the Collapsed Tunnel 8 and the Dragon's Lair 100, and every other chamber 0. Then make Map show each chamber's gold after its name, but only when there is some:

                    ```text
                    THE EMBER CAVES

                    Entrance
                      Mossy Hall (12 gold)
                        Crystal Pool (30 gold)
                        Bat Roost (5 gold)
                          Narrow Crack
                      Collapsed Tunnel (8 gold)
                        Dragon's Lair (100 gold)
                    ```
                    """,
                StarterCode = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        Console.WriteLine($"{indent}{chamber}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "THE EMBER CAVES\n\nEntrance\n  Mossy Hall (12 gold)\n    Crystal Pool (30 gold)\n    Bat Roost (5 gold)\n      Narrow Crack\n  Collapsed Tunnel (8 gold)\n    Dragon's Lair (100 gold)",
                MustContain = ["GoldIn("],
                Hint = "In Map, work out a piece of text first: $\" ({gold} gold)\" when gold > 0, or \"\" when it isn't. The conditional operator does it in one line. Then add it to the end of the line Map prints.",
                Solution = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: count the chambers",
                Prompt = """
                    Write a recursive method `int CountChambers(string chamber)` that counts a chamber and every chamber beyond it. Under the map, print a blank line and the count for the whole cave:

                    ```text
                    THE EMBER CAVES

                    Entrance
                      Mossy Hall (12 gold)
                        Crystal Pool (30 gold)
                        Bat Roost (5 gold)
                          Narrow Crack
                      Collapsed Tunnel (8 gold)
                        Dragon's Lair (100 gold)

                    Chambers: 7
                    ```
                    """,
                StarterCode = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
                ExpectedOutput = "THE EMBER CAVES\n\nEntrance\n  Mossy Hall (12 gold)\n    Crystal Pool (30 gold)\n    Bat Roost (5 gold)\n      Narrow Crack\n  Collapsed Tunnel (8 gold)\n    Dragon's Lair (100 gold)\n\nChambers: 7",
                MustContain = ["CountChambers("],
                MustNotContain = ["Chambers: 7"],
                Hint = "Start a count at 1, for this chamber, then add CountChambers for each chamber its passages lead to. Test it on the Narrow Crack first: it should be 1.",
                Solution = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);
                    Console.WriteLine();
                    Console.WriteLine($"Chambers: {CountChambers("Entrance")}");

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Counts a chamber and every chamber beyond it
                    int CountChambers(string chamber)
                    {
                        int count = 1;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            count += CountChambers(next);
                        }

                        return count;
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: count the gold",
                Prompt = """
                    Write a recursive method `int TotalGold(string chamber)` that adds up the gold in a chamber and every chamber beyond it. Print the total for the whole cave under the count of chambers:

                    ```text
                    THE EMBER CAVES

                    Entrance
                      Mossy Hall (12 gold)
                        Crystal Pool (30 gold)
                        Bat Roost (5 gold)
                          Narrow Crack
                      Collapsed Tunnel (8 gold)
                        Dragon's Lair (100 gold)

                    Chambers: 7
                    Gold: 155
                    ```
                    """,
                StarterCode = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);
                    Console.WriteLine();
                    Console.WriteLine($"Chambers: {CountChambers("Entrance")}");

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Counts a chamber and every chamber beyond it
                    int CountChambers(string chamber)
                    {
                        int count = 1;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            count += CountChambers(next);
                        }

                        return count;
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
                ExpectedOutput = "THE EMBER CAVES\n\nEntrance\n  Mossy Hall (12 gold)\n    Crystal Pool (30 gold)\n    Bat Roost (5 gold)\n      Narrow Crack\n  Collapsed Tunnel (8 gold)\n    Dragon's Lair (100 gold)\n\nChambers: 7\nGold: 155",
                MustContain = ["TotalGold("],
                MustNotContain = ["Gold: 155"],
                Hint = "It's CountChambers with one change: start the total at GoldIn(chamber) instead of 1.",
                Solution = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);
                    Console.WriteLine();
                    Console.WriteLine($"Chambers: {CountChambers("Entrance")}");
                    Console.WriteLine($"Gold: {TotalGold("Entrance")}");

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Counts a chamber and every chamber beyond it
                    int CountChambers(string chamber)
                    {
                        int count = 1;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            count += CountChambers(next);
                        }

                        return count;
                    }

                    // Adds up the gold in a chamber and every chamber beyond it
                    int TotalGold(string chamber)
                    {
                        int total = GoldIn(chamber);
                        foreach (string next in PassagesFrom(chamber))
                        {
                            total += TotalGold(next);
                        }

                        return total;
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the deepest chamber",
                Prompt = """
                    Write a recursive method `int Deepest(string chamber)` that gives the number of passages from a chamber down to the deepest chamber beyond it. A chamber with no passages gives 0. Otherwise it's the biggest of `1 + Deepest(next)` over all the chambers its passages lead to. Print it for the whole cave:

                    ```text
                    THE EMBER CAVES

                    Entrance
                      Mossy Hall (12 gold)
                        Crystal Pool (30 gold)
                        Bat Roost (5 gold)
                          Narrow Crack
                      Collapsed Tunnel (8 gold)
                        Dragon's Lair (100 gold)

                    Chambers: 7
                    Gold: 155
                    Deepest chamber: 3 passages in
                    ```

                    The Narrow Crack is the deepest: three passages in, through the Mossy Hall and the Bat Roost.
                    """,
                StarterCode = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);
                    Console.WriteLine();
                    Console.WriteLine($"Chambers: {CountChambers("Entrance")}");
                    Console.WriteLine($"Gold: {TotalGold("Entrance")}");

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Counts a chamber and every chamber beyond it
                    int CountChambers(string chamber)
                    {
                        int count = 1;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            count += CountChambers(next);
                        }

                        return count;
                    }

                    // Adds up the gold in a chamber and every chamber beyond it
                    int TotalGold(string chamber)
                    {
                        int total = GoldIn(chamber);
                        foreach (string next in PassagesFrom(chamber))
                        {
                            total += TotalGold(next);
                        }

                        return total;
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
                ExpectedOutput = "THE EMBER CAVES\n\nEntrance\n  Mossy Hall (12 gold)\n    Crystal Pool (30 gold)\n    Bat Roost (5 gold)\n      Narrow Crack\n  Collapsed Tunnel (8 gold)\n    Dragon's Lair (100 gold)\n\nChambers: 7\nGold: 155\nDeepest chamber: 3 passages in",
                MustContain = ["Deepest("],
                MustNotContain = ["3 passages"],
                Hint = "Keep the deepest so far in a local variable that starts at 0, and update it in the foreach with Math.Max (lesson 1.10.3).",
                Solution = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);
                    Console.WriteLine();
                    Console.WriteLine($"Chambers: {CountChambers("Entrance")}");
                    Console.WriteLine($"Gold: {TotalGold("Entrance")}");
                    Console.WriteLine($"Deepest chamber: {Deepest("Entrance")} passages in");

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Counts a chamber and every chamber beyond it
                    int CountChambers(string chamber)
                    {
                        int count = 1;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            count += CountChambers(next);
                        }

                        return count;
                    }

                    // Adds up the gold in a chamber and every chamber beyond it
                    int TotalGold(string chamber)
                    {
                        int total = GoldIn(chamber);
                        foreach (string next in PassagesFrom(chamber))
                        {
                            total += TotalGold(next);
                        }

                        return total;
                    }

                    // How many passages lead from a chamber down to the deepest chamber beyond it
                    int Deepest(string chamber)
                    {
                        int deepest = 0;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            deepest = Math.Max(deepest, 1 + Deepest(next));
                        }

                        return deepest;
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e7",
                Tier = ExerciseTier.Challenge,
                Title = "Step 7: the way to the lair",
                Prompt = """
                    Write a recursive method `string WayTo(string chamber, string target)` that finds the way from a chamber to the target, as the chambers' names joined with ` > `. It has two base cases:

                    - The chamber is the target: the way is just the chamber's name.
                    - The chamber has no passages left to try: there's no way through, so it returns empty text, `""`.

                    Otherwise it asks each chamber its passages lead to for the way from there. The first one that isn't empty text is the way: put this chamber's name and ` > ` in front of it, and return it. If none of them has a way, return `""`. Print the way to the Dragon's Lair:

                    ```text
                    THE EMBER CAVES

                    Entrance
                      Mossy Hall (12 gold)
                        Crystal Pool (30 gold)
                        Bat Roost (5 gold)
                          Narrow Crack
                      Collapsed Tunnel (8 gold)
                        Dragon's Lair (100 gold)

                    Chambers: 7
                    Gold: 155
                    Deepest chamber: 3 passages in
                    Way to Dragon's Lair: Entrance > Collapsed Tunnel > Dragon's Lair
                    ```
                    """,
                StarterCode = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);
                    Console.WriteLine();
                    Console.WriteLine($"Chambers: {CountChambers("Entrance")}");
                    Console.WriteLine($"Gold: {TotalGold("Entrance")}");
                    Console.WriteLine($"Deepest chamber: {Deepest("Entrance")} passages in");

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Counts a chamber and every chamber beyond it
                    int CountChambers(string chamber)
                    {
                        int count = 1;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            count += CountChambers(next);
                        }

                        return count;
                    }

                    // Adds up the gold in a chamber and every chamber beyond it
                    int TotalGold(string chamber)
                    {
                        int total = GoldIn(chamber);
                        foreach (string next in PassagesFrom(chamber))
                        {
                            total += TotalGold(next);
                        }

                        return total;
                    }

                    // How many passages lead from a chamber down to the deepest chamber beyond it
                    int Deepest(string chamber)
                    {
                        int deepest = 0;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            deepest = Math.Max(deepest, 1 + Deepest(next));
                        }

                        return deepest;
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
                ExpectedOutput = "THE EMBER CAVES\n\nEntrance\n  Mossy Hall (12 gold)\n    Crystal Pool (30 gold)\n    Bat Roost (5 gold)\n      Narrow Crack\n  Collapsed Tunnel (8 gold)\n    Dragon's Lair (100 gold)\n\nChambers: 7\nGold: 155\nDeepest chamber: 3 passages in\nWay to Dragon's Lair: Entrance > Collapsed Tunnel > Dragon's Lair",
                MustContain = ["WayTo("],
                MustNotContain = ["Entrance > Collapsed"],
                Hint = "In the foreach: string way = WayTo(next, target); and if (way != \"\"), return $\"{chamber} > {way}\". After the foreach, return \"\".",
                Solution = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);
                    Console.WriteLine();
                    Console.WriteLine($"Chambers: {CountChambers("Entrance")}");
                    Console.WriteLine($"Gold: {TotalGold("Entrance")}");
                    Console.WriteLine($"Deepest chamber: {Deepest("Entrance")} passages in");
                    Console.WriteLine($"Way to Dragon's Lair: {WayTo("Entrance", "Dragon's Lair")}");

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Counts a chamber and every chamber beyond it
                    int CountChambers(string chamber)
                    {
                        int count = 1;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            count += CountChambers(next);
                        }

                        return count;
                    }

                    // Adds up the gold in a chamber and every chamber beyond it
                    int TotalGold(string chamber)
                    {
                        int total = GoldIn(chamber);
                        foreach (string next in PassagesFrom(chamber))
                        {
                            total += TotalGold(next);
                        }

                        return total;
                    }

                    // How many passages lead from a chamber down to the deepest chamber beyond it
                    int Deepest(string chamber)
                    {
                        int deepest = 0;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            deepest = Math.Max(deepest, 1 + Deepest(next));
                        }

                        return deepest;
                    }

                    // The way from a chamber to the target, or "" if there's no way through
                    string WayTo(string chamber, string target)
                    {
                        if (chamber == target)
                        {
                            return chamber;
                        }

                        foreach (string next in PassagesFrom(chamber))
                        {
                            string way = WayTo(next, target);
                            if (way != "")
                            {
                                return $"{chamber} > {way}";
                            }
                        }

                        return "";
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the way to anywhere",
                Prompt = """
                    Finish the explorer. Write a method `void ShowWay(string target)` that finds the way from the Entrance to the target with WayTo. If there's a way, it prints `Way to`, the target, a colon and the way. If WayTo gives back empty text, it prints `No way to` and the target, with a full stop. Replace the last line at the top with three calls to ShowWay: for the Dragon's Lair, the Narrow Crack and the Sunken Shrine, which isn't in these caves at all. This is the finished explorer:

                    ```text
                    THE EMBER CAVES

                    Entrance
                      Mossy Hall (12 gold)
                        Crystal Pool (30 gold)
                        Bat Roost (5 gold)
                          Narrow Crack
                      Collapsed Tunnel (8 gold)
                        Dragon's Lair (100 gold)

                    Chambers: 7
                    Gold: 155
                    Deepest chamber: 3 passages in
                    Way to Dragon's Lair: Entrance > Collapsed Tunnel > Dragon's Lair
                    Way to Narrow Crack: Entrance > Mossy Hall > Bat Roost > Narrow Crack
                    No way to Sunken Shrine.
                    ```
                    """,
                StarterCode = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);
                    Console.WriteLine();
                    Console.WriteLine($"Chambers: {CountChambers("Entrance")}");
                    Console.WriteLine($"Gold: {TotalGold("Entrance")}");
                    Console.WriteLine($"Deepest chamber: {Deepest("Entrance")} passages in");
                    Console.WriteLine($"Way to Dragon's Lair: {WayTo("Entrance", "Dragon's Lair")}");

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Counts a chamber and every chamber beyond it
                    int CountChambers(string chamber)
                    {
                        int count = 1;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            count += CountChambers(next);
                        }

                        return count;
                    }

                    // Adds up the gold in a chamber and every chamber beyond it
                    int TotalGold(string chamber)
                    {
                        int total = GoldIn(chamber);
                        foreach (string next in PassagesFrom(chamber))
                        {
                            total += TotalGold(next);
                        }

                        return total;
                    }

                    // How many passages lead from a chamber down to the deepest chamber beyond it
                    int Deepest(string chamber)
                    {
                        int deepest = 0;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            deepest = Math.Max(deepest, 1 + Deepest(next));
                        }

                        return deepest;
                    }

                    // The way from a chamber to the target, or "" if there's no way through
                    string WayTo(string chamber, string target)
                    {
                        if (chamber == target)
                        {
                            return chamber;
                        }

                        foreach (string next in PassagesFrom(chamber))
                        {
                            string way = WayTo(next, target);
                            if (way != "")
                            {
                                return $"{chamber} > {way}";
                            }
                        }

                        return "";
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
                ExpectedOutput = "THE EMBER CAVES\n\nEntrance\n  Mossy Hall (12 gold)\n    Crystal Pool (30 gold)\n    Bat Roost (5 gold)\n      Narrow Crack\n  Collapsed Tunnel (8 gold)\n    Dragon's Lair (100 gold)\n\nChambers: 7\nGold: 155\nDeepest chamber: 3 passages in\nWay to Dragon's Lair: Entrance > Collapsed Tunnel > Dragon's Lair\nWay to Narrow Crack: Entrance > Mossy Hall > Bat Roost > Narrow Crack\nNo way to Sunken Shrine.",
                MustContain = ["ShowWay("],
                MustNotContain = ["Mossy Hall > Bat"],
                Hint = "Store WayTo(\"Entrance\", target) in a string, then an if and an else: one for empty text, one for a real way.",
                Solution = """
                    // The Ember Caves explorer
                    Console.WriteLine("THE EMBER CAVES");
                    Console.WriteLine();
                    Map("Entrance", 0);
                    Console.WriteLine();
                    Console.WriteLine($"Chambers: {CountChambers("Entrance")}");
                    Console.WriteLine($"Gold: {TotalGold("Entrance")}");
                    Console.WriteLine($"Deepest chamber: {Deepest("Entrance")} passages in");
                    ShowWay("Dragon's Lair");
                    ShowWay("Narrow Crack");
                    ShowWay("Sunken Shrine");

                    // Prints a chamber, then every chamber beyond it, one level deeper
                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        int gold = GoldIn(chamber);
                        string goldText = gold > 0 ? $" ({gold} gold)" : "";
                        Console.WriteLine($"{indent}{chamber}{goldText}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    // Counts a chamber and every chamber beyond it
                    int CountChambers(string chamber)
                    {
                        int count = 1;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            count += CountChambers(next);
                        }

                        return count;
                    }

                    // Adds up the gold in a chamber and every chamber beyond it
                    int TotalGold(string chamber)
                    {
                        int total = GoldIn(chamber);
                        foreach (string next in PassagesFrom(chamber))
                        {
                            total += TotalGold(next);
                        }

                        return total;
                    }

                    // How many passages lead from a chamber down to the deepest chamber beyond it
                    int Deepest(string chamber)
                    {
                        int deepest = 0;
                        foreach (string next in PassagesFrom(chamber))
                        {
                            deepest = Math.Max(deepest, 1 + Deepest(next));
                        }

                        return deepest;
                    }

                    // The way from a chamber to the target, or "" if there's no way through
                    string WayTo(string chamber, string target)
                    {
                        if (chamber == target)
                        {
                            return chamber;
                        }

                        foreach (string next in PassagesFrom(chamber))
                        {
                            string way = WayTo(next, target);
                            if (way != "")
                            {
                                return $"{chamber} > {way}";
                            }
                        }

                        return "";
                    }

                    // Prints the way to a chamber, or says there isn't one
                    void ShowWay(string target)
                    {
                        string way = WayTo("Entrance", target);
                        if (way == "")
                        {
                            Console.WriteLine($"No way to {target}.");
                        }
                        else
                        {
                            Console.WriteLine($"Way to {target}: {way}");
                        }
                    }

                    // Where each chamber's passages lead
                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };

                    // How much gold lies in each chamber
                    int GoldIn(string chamber) => chamber switch
                    {
                        "Mossy Hall" => 12,
                        "Crystal Pool" => 30,
                        "Bat Roost" => 5,
                        "Collapsed Tunnel" => 8,
                        "Dragon's Lair" => 100,
                        _ => 0,
                    };
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.7.d1",
                Prompt = """
                    This map should be indented, two spaces for each passage deeper:

                    ```text
                    Entrance
                      Mossy Hall
                        Crystal Pool
                        Bat Roost
                          Narrow Crack
                      Collapsed Tunnel
                        Dragon's Lair
                    ```

                    But every chamber comes out at the left edge. Fix Map.
                    """,
                BrokenCode = """
                    Map("Entrance", 0);

                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        Console.WriteLine($"{indent}{chamber}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth);
                        }
                    }

                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "Entrance\n  Mossy Hall\n    Crystal Pool\n    Bat Roost\n      Narrow Crack\n  Collapsed Tunnel\n    Dragon's Lair",
                Hint = "Each frame works out its indent from its own depth. Does the depth ever change from one call to the next?",
                Solution = """
                    Map("Entrance", 0);

                    void Map(string chamber, int depth)
                    {
                        string indent = "".PadRight(depth * 2);
                        Console.WriteLine($"{indent}{chamber}");
                        foreach (string next in PassagesFrom(chamber))
                        {
                            Map(next, depth + 1);
                        }
                    }

                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.7.d2",
                Prompt = """
                    This should print:

                    ```text
                    Way to the lair: Entrance > Collapsed Tunnel > Dragon's Lair
                    ```

                    But it prints `Way to the lair: Entrance > Mossy Hall >`, and stops. WayTo gives up after the first passage it tries. Fix it so it only returns a way that really reaches the target, and tries the next passage when one doesn't.
                    """,
                BrokenCode = """
                    Console.WriteLine($"Way to the lair: {WayTo("Entrance", "Dragon's Lair")}");

                    string WayTo(string chamber, string target)
                    {
                        if (chamber == target)
                        {
                            return chamber;
                        }

                        foreach (string next in PassagesFrom(chamber))
                        {
                            return $"{chamber} > {WayTo(next, target)}";
                        }

                        return "";
                    }

                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "Way to the lair: Entrance > Collapsed Tunnel > Dragon's Lair",
                Hint = "Store what WayTo(next, target) gives back, and only return when it isn't empty text. Otherwise the foreach should go on to the next passage.",
                Solution = """
                    Console.WriteLine($"Way to the lair: {WayTo("Entrance", "Dragon's Lair")}");

                    string WayTo(string chamber, string target)
                    {
                        if (chamber == target)
                        {
                            return chamber;
                        }

                        foreach (string next in PassagesFrom(chamber))
                        {
                            string way = WayTo(next, target);
                            if (way != "")
                            {
                                return $"{chamber} > {way}";
                            }
                        }

                        return "";
                    }

                    string[] PassagesFrom(string chamber) => chamber switch
                    {
                        "Entrance" => ["Mossy Hall", "Collapsed Tunnel"],
                        "Mossy Hall" => ["Crystal Pool", "Bat Roost"],
                        "Bat Roost" => ["Narrow Crack"],
                        "Collapsed Tunnel" => ["Dragon's Lair"],
                        _ => [],
                    };
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "You've just written CountChambers. Which chamber should you test it on first?",
                null,
                ["One with no passages, such as the Narrow Crack: the base case", "The Entrance, so the whole cave is tested at once", "A chamber that doesn't exist", "None: test everything once the explorer is finished"],
                0,
                "If the base case is right, check one level up next. If both are right, every chamber will be, as the domino reasoning from lesson 1.14.2 says."),
            new QuizQuestion(
                "Why does WayTo give back empty text when there's no way through?",
                null,
                ["So the chamber before it can tell that passage was a dead end, and try the next one", "Because empty text takes less memory", "It's how C# reports an error", "To stop the stack overflowing"],
                0,
                "Empty text can never be a real way, so it works as a signal: each caller checks for it before using the answer."),
            new QuizQuestion(
                "Map, CountChambers and TotalGold share one shape. What is it?",
                null,
                ["Do this chamber's part, then call the same method for each chamber its passages lead to", "A for loop from 1 to 7", "An if for every chamber's name", "A call to Map inside each of them"],
                0,
                "Each one handles one chamber and trusts the recursive calls with the rest. A chamber with no passages is the base case."),
            new QuizQuestion(
                "If a passage led from the Dragon's Lair back to the Entrance, what would Map do?",
                null,
                ["Go round and round the loop until the stack overflowed", "Print the cave twice and stop", "Exactly the same as before", "Stop with a compiler error"],
                0,
                "The cave wouldn't be a tree any more. Map would follow the passage back to the Entrance, and from there to the lair again, forever."),
            new QuizQuestion(
                "Why build the explorer one method at a time, running it after each?",
                null,
                ["A mistake shows up straight away, in the part you just added", "The compiler can only check one method at a time", "Recursive methods must be written in order", "To make the program run faster"],
                0,
                "If the output was right before the last change, the last change is the place to look."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.7.c1", "What shape do the cave explorer's methods share?", "Do this chamber's part, then call the same method for each chamber beyond it. A chamber with no passages is the base case."),
            new RecapCard("1.14.7.c2", "How can a recursive search say it found nothing?", "Return a value that can't be a real answer, such as empty text, and have each caller check for it before using the answer."),
            new RecapCard("1.14.7.c3", "How do you test a recursive method?", "From the bottom up: first on a base case, then one level up. If both are right, the rest follows."),
        ],
    };
}
