namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.10, Recursion: methods that call themselves, base cases, the call stack, keeping it from overflowing, and when to use a loop instead.</summary>
internal static class Unit_1_10
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ThinkingRecursively(),
        BaseCaseAndRecursiveCase(),
        TheCallStack(),
        StackOverflow(),
        RecursionVsLoops(),
        ClassicProblems(),
    ];

    private static LessonContent ThinkingRecursively() => new()
    {
        LessonId = "1.10.1",
        Concept = """
            A method that calls itself is **recursive**, and the technique is called **recursion**. It sounds like a riddle, but it's one of the most useful ideas in programming: solve a problem by solving a **smaller version of the same problem**.

            Here's a countdown that calls itself:

            ```
            Countdown(3);

            void Countdown(int n)
            {
                if (n == 0)
                {
                    Console.WriteLine("Charge!");
                    return;
                }
                Console.WriteLine(n);
                Countdown(n - 1);
            }
            ```

            It prints 3, 2, 1 and `Charge!`. `Countdown(3)` prints 3, then hands the rest of the job, a countdown from 2, to `Countdown(2)`. That prints 2 and hands a countdown from 1 to `Countdown(1)`. Finally `Countdown(0)` is reached, and it doesn't call anything: it just shouts and returns.

            Think of a hero at the top of a dungeon who wants to know how many floors lie below her. She can't see the bottom. But she can walk down one flight and ask the guard there, "How many floors are below you?" That guard does the same, and so on, until a guard on the lowest floor says "None: there are no stairs down here." Each guard adds one to the answer from below and passes it back up. Nobody sees the whole dungeon. Each person handles one small step and trusts the rest.

            **Every recursive method has two parts:**

            - A **base case**: an input small enough to answer directly, without calling itself. In `Countdown`, that's `n == 0`.
            - A **recursive case**: the method does a little work and calls itself on a **smaller** input. In `Countdown`, that's printing `n` and calling `Countdown(n - 1)`.

            Lesson 1.10.2 looks at both parts closely.

            **How to think recursively:**

            1. **Find the smallest case** and answer it directly.
            2. **Assume the method already works** for anything smaller. Don't trace every call in your head: trust it, the way each guard trusts the one below.
            3. **Use the smaller answer** to build the answer for the input you were given.

            Take the total of the numbers from 1 to `n`. The smallest case is `n == 0`, whose total is 0. For anything bigger, if `SumTo(n - 1)` already gives the total up to `n - 1`, then the total up to `n` is just `n + SumTo(n - 1)`:

            ```
            int SumTo(int n) => n == 0 ? 0 : n + SumTo(n - 1);
            ```

            **Each call is a separate call.** When a method calls itself, it's an ordinary call (lesson 1.9.2): the caller pauses until it finishes. Each call has its own parameters and locals (lesson 1.9.10), so the `n` in `Countdown(3)` and the `n` in `Countdown(2)` are different variables that happen to share a name.

            **Before or after the call.** Work done before the recursive call happens on the way down, in order. Work done after it happens on the way back up, in reverse. Move the `WriteLine` below the recursive call in `Countdown`, and it counts up instead.

            **Common errors:**

            - No base case, or one that's never reached: the method calls itself until the program crashes with a **stack overflow** (lesson 1.10.4).
            - **CS0161**: not all code paths return a value. A recursive method that returns a value is missing a `return`, often in its base case.
            """,
        UnderTheHood = """
            To the runtime, a recursive call is nothing special. In the IL, `Countdown` calling itself is the same `call` instruction as a call to any other method (lesson 1.9.2). It just happens to name the method it's in.

            What makes recursion work is the **call stack** (lesson 1.9.1). Each call gets its own **stack frame**, holding its own parameters and locals. While `Countdown(0)` runs, the frames for `Countdown(3)`, `Countdown(2)` and `Countdown(1)` are all still on the stack underneath it, each paused at its recursive call, each with its own `n`. When `Countdown(0)` returns, its frame is removed, and `Countdown(1)` carries on from where it paused. Lesson 1.10.3 walks through this frame by frame.

            A paused call keeps its frame until it finishes, so a recursion 1,000 calls deep holds 1,000 frames at once. The stack has a fixed size, and lesson 1.10.4 shows what happens when it runs out. Some languages promise to turn certain kinds of recursion into loops for you. C# makes no such promise, so plan as if every recursive call takes a frame.

            Recursion is as old as programming languages. Lisp, designed in 1958, was built around it, and many languages today use recursion where a C# program would usually use a loop. Anything you can write with a loop can be written with recursion, and any recursion can be turned into a loop, sometimes with extra bookkeeping. Lesson 1.10.5 compares the two.
            """,
        Examples =
        [
            new WorkedExample(
                "A countdown that calls itself",
                """
                Countdown(3);

                void Countdown(int n)
                {
                    if (n == 0)
                    {
                        Console.WriteLine("Charge!");
                        return;
                    }
                    Console.WriteLine(n);
                    Countdown(n - 1);
                }
                """,
                """
                Follow the calls:

                1. `Countdown(3)`: 3 isn't 0, so it prints 3 and calls `Countdown(2)`.
                2. `Countdown(2)` prints 2 and calls `Countdown(1)`.
                3. `Countdown(1)` prints 1 and calls `Countdown(0)`.
                4. `Countdown(0)` is the base case. It prints `Charge!` and returns without calling anything.
                5. Each paused call then reaches its closing brace and returns too, and the program ends.

                Every call made the problem smaller by one, so the calls were sure to reach 0. Try `Countdown(5)`, then try changing the base case's message.
                """),
            new WorkedExample(
                "Echoes of a spell",
                """
                Console.WriteLine(EchoDamage(40));
                Console.WriteLine(EchoDamage(12));

                int EchoDamage(int damage)
                {
                    if (damage == 0)
                    {
                        return 0;
                    }
                    return damage + EchoDamage(damage / 2);
                }
                """,
                """
                An echo spell hits for its damage, then echoes for half of that, rounded down, then half again, until an echo has no strength left. What's the total?

                - **The smallest case:** an echo of 0 does 0 damage.
                - **Trust the smaller call:** `EchoDamage(20)` gives the total of every echo after the first hit.
                - **Combine:** the whole spell is 40 plus that.

                So `EchoDamage(40)` is 40 + 20 + 10 + 5 + 2 + 1 + 0, which is 78, and `EchoDamage(12)` is 12 + 6 + 3 + 1 + 0, which is 22. Halving a positive whole number always reaches 0 in the end, so the calls always stop.
                """),
            new WorkedExample(
                "Down and back up",
                """
                Console.WriteLine("Down:");
                Countdown(3);
                Console.WriteLine("Up:");
                CountUp(3);

                void Countdown(int n)
                {
                    if (n == 0)
                    {
                        return;
                    }
                    Console.WriteLine(n);
                    Countdown(n - 1);
                }

                void CountUp(int n)
                {
                    if (n == 0)
                    {
                        return;
                    }
                    CountUp(n - 1);
                    Console.WriteLine(n);
                }
                """,
                """
                The two methods are the same, except for the order of two lines.

                - `Countdown` prints before it calls itself, so the numbers come out on the way down: 3, 2, 1.
                - `CountUp` calls itself first. `CountUp(3)` can't print until `CountUp(2)` has finished, which can't print until `CountUp(1)` has finished. The smallest call prints first, and the numbers come out on the way back up: 1, 2, 3.

                Work before the recursive call happens in order. Work after it happens in reverse.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Show(3);

                void Show(int n)
                {
                    if (n == 0)
                    {
                        return;
                    }
                    Show(n - 1);
                    Console.Write(n);
                }
                """,
                "What does this print?",
                ["123", "321", "3", "0123"],
                0,
                "Each call prints after its recursive call has finished, so the smallest call, Show(1), prints first. Show(0) prints nothing."),
            new PredictQuestion(
                """
                Console.WriteLine(SumTo(4));

                int SumTo(int n) => n == 0 ? 0 : n + SumTo(n - 1);
                """,
                "What does this print?",
                ["10", "4", "0", "24"],
                0,
                "4 + 3 + 2 + 1 + 0. The base case gives 0, and each call adds its own n on the way back up."),
            new PredictQuestion(
                """
                Console.WriteLine(Cry(3));

                string Cry(int n) => n == 0 ? "!" : "A" + Cry(n - 1);
                """,
                "What does this print?",
                ["AAA!", "A!", "!AAA", "AAA"],
                0,
                "Cry(0) is the base case, \"!\". Each call above it puts an A in front: \"A!\", then \"AA!\", then \"AAA!\"."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Finish the countdown",
                Prompt = "The base case is written. Add the recursive call, so `Countdown(5)` prints 5, 4, 3, 2 and 1 on separate lines, then `The gate opens!` Don't use a loop.",
                StarterCode = """
                    Countdown(5);

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("The gate opens!");
                            return;
                        }
                        Console.WriteLine(n);
                        // Call Countdown for the next number down.
                    }
                    """,
                ExpectedOutput = "5\n4\n3\n2\n1\nThe gate opens!",
                MustContain = ["Countdown(n - 1);"],
                MustNotContain = ["for (", "while ("],
                Hint = "The method calls itself with a number one smaller than its own n.",
                Solution = """
                    Countdown(5);

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("The gate opens!");
                            return;
                        }
                        Console.WriteLine(n);
                        Countdown(n - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Sum to n",
                Prompt = "Write `SumTo` recursively, without a loop. When `n` is 0 the total is 0. Otherwise it's `n` plus the total up to `n - 1`. The program should print `10` and `55`.",
                StarterCode = """
                    Console.WriteLine(SumTo(4));
                    Console.WriteLine(SumTo(10));

                    int SumTo(int n)
                    {
                        // Base case: when n is 0, the total is 0.
                        // Recursive case: n plus the total up to n - 1.
                    }
                    """,
                ExpectedOutput = "10\n55",
                MustContain = ["SumTo(n - 1)"],
                MustNotContain = ["for (", "while (", "55"],
                Hint = "An if for the base case that returns 0, then return n + SumTo(n - 1).",
                Solution = """
                    Console.WriteLine(SumTo(4));
                    Console.WriteLine(SumTo(10));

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
                Id = "1.10.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Count up",
                Prompt = "Write `CountUp` so that `CountUp(4)` prints 1, 2, 3 and 4 on separate lines. Use recursion, not a loop. The trick is to make the recursive call before you print.",
                StarterCode = """
                    CountUp(4);

                    void CountUp(int n)
                    {
                        // Print 1 to n, one per line, using recursion.
                    }
                    """,
                ExpectedOutput = "1\n2\n3\n4",
                MustContain = ["CountUp(n - 1);"],
                MustNotContain = ["for (", "while ("],
                Hint = "When n is 0, there's nothing to print: just return. Otherwise, count up to n - 1 first, and then print n.",
                Solution = """
                    CountUp(4);

                    void CountUp(int n)
                    {
                        if (n == 0)
                        {
                            return;
                        }
                        CountUp(n - 1);
                        Console.WriteLine(n);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Slimes",
                Prompt = "A slime splits in two every round. Write `int Slimes(int rounds)` recursively: after 0 rounds there's 1 slime, and after any other number of rounds there are twice as many as one round earlier. The program should print `After 0 rounds: 1 slime`, `After 3 rounds: 8 slimes` and `After 5 rounds: 32 slimes`.",
                StarterCode = """
                    Console.WriteLine($"After 0 rounds: {Slimes(0)} slime");
                    Console.WriteLine($"After 3 rounds: {Slimes(3)} slimes");
                    Console.WriteLine($"After 5 rounds: {Slimes(5)} slimes");

                    // Write Slimes here.
                    """,
                ExpectedOutput = "After 0 rounds: 1 slime\nAfter 3 rounds: 8 slimes\nAfter 5 rounds: 32 slimes",
                MustContain = ["Slimes(rounds - 1)"],
                MustNotContain = ["for (", "while (", "32"],
                Hint = "The base case is rounds == 0, which gives 1. The recursive case doubles the slimes from one round earlier.",
                Solution = """
                    Console.WriteLine($"After 0 rounds: {Slimes(0)} slime");
                    Console.WriteLine($"After 3 rounds: {Slimes(3)} slimes");
                    Console.WriteLine($"After 5 rounds: {Slimes(5)} slimes");

                    int Slimes(int rounds) => rounds == 0 ? 1 : 2 * Slimes(rounds - 1);
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A rune's power",
                Prompt = "A rune's power is the sum of its number's digits: rune 1234 has power 1 + 2 + 3 + 4 = 10. Write `int Power(int rune)` recursively. A number below 10 is a single digit, so its power is itself. Otherwise, `rune % 10` is its last digit and `rune / 10` is the rest of the number.",
                StarterCode = """
                    Console.WriteLine($"Rune 7 has power {Power(7)}");
                    Console.WriteLine($"Rune 1234 has power {Power(1234)}");
                    Console.WriteLine($"Rune 9081 has power {Power(9081)}");

                    // Write Power here.
                    """,
                ExpectedOutput = "Rune 7 has power 7\nRune 1234 has power 10\nRune 9081 has power 18",
                MustContain = ["Power(rune / 10)"],
                MustNotContain = ["for (", "while (", "18"],
                Hint = "The power of 1234 is its last digit, 4, plus the power of 123. Trust the smaller call to get that.",
                Solution = """
                    Console.WriteLine($"Rune 7 has power {Power(7)}");
                    Console.WriteLine($"Rune 1234 has power {Power(1234)}");
                    Console.WriteLine($"Rune 9081 has power {Power(9081)}");

                    int Power(int rune) => rune < 10 ? rune : rune % 10 + Power(rune / 10);
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "War cry",
                Prompt = "Write `string WarCry(string word, int times)` recursively. Shouting once is the base case: `WarCry(\"Ember\", 1)` is `Ember!`. Shouting more times is the word, `!` and a space, followed by the war cry one time shorter. The program should print `Ember!`, `Ember! Ember! Ember!` and `Hold! Hold!`.",
                StarterCode = """
                    Console.WriteLine(WarCry("Ember", 1));
                    Console.WriteLine(WarCry("Ember", 3));
                    Console.WriteLine(WarCry("Hold", 2));

                    // Write WarCry here.
                    """,
                ExpectedOutput = "Ember!\nEmber! Ember! Ember!\nHold! Hold!",
                MustContain = ["WarCry(word, times - 1)"],
                MustNotContain = ["for (", "while ("],
                Hint = "The base case is times == 1, which returns the word and !. The recursive case joins $\"{word}! \" to the shorter war cry.",
                Solution = """
                    Console.WriteLine(WarCry("Ember", 1));
                    Console.WriteLine(WarCry("Ember", 3));
                    Console.WriteLine(WarCry("Hold", 2));

                    string WarCry(string word, int times) => times == 1 ? $"{word}!" : $"{word}! " + WarCry(word, times - 1);
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Bundles of loot",
                Prompt = "Two piles of loot are split into identical bundles, as big as possible. The biggest bundle size is the **greatest common divisor** of the two piles, and Euclid described a method for finding it over 2,000 years ago. In modern form it's a recursive rule: the divisor of `a` and `b` is `a` when `b` is 0, and otherwise it's the divisor of `b` and `a % b`. Write `int Gcd(int a, int b)` from that rule.",
                StarterCode = """
                    Console.WriteLine($"48 and 36: bundles of {Gcd(48, 36)}");
                    Console.WriteLine($"17 and 5: bundles of {Gcd(17, 5)}");
                    Console.WriteLine($"30 and 45: bundles of {Gcd(30, 45)}");

                    // Write Gcd here.
                    """,
                ExpectedOutput = "48 and 36: bundles of 12\n17 and 5: bundles of 1\n30 and 45: bundles of 15",
                MustContain = ["Gcd(b, a % b)"],
                MustNotContain = ["for (", "while ("],
                Hint = "Translate the rule word for word: a conditional operator that checks b == 0. You don't need to understand why Euclid's rule works to trust it.",
                Solution = """
                    Console.WriteLine($"48 and 36: bundles of {Gcd(48, 36)}");
                    Console.WriteLine($"17 and 5: bundles of {Gcd(17, 5)}");
                    Console.WriteLine($"30 and 45: bundles of {Gcd(30, 45)}");

                    int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The staircase",
                Prompt = """
                    Draw a staircase of `#` with two recursive methods and no loops:

                    - `string Row(int width)` returns `width` `#` characters: an empty string for 0, otherwise `#` followed by a row one shorter.
                    - `void Stairs(int height)` prints the staircase: nothing for 0, otherwise the stairs one shorter, then a row as wide as `height`.

                    `Stairs(4)` should print:

                    ```
                    #
                    ##
                    ###
                    ####
                    ```
                    """,
                StarterCode = """
                    Stairs(4);

                    // Write Row and Stairs here.
                    """,
                ExpectedOutput = "#\n##\n###\n####",
                MustContain = ["Row(width - 1)", "Stairs(height - 1)"],
                MustNotContain = ["for (", "while (", "new string("],
                Hint = "Stairs is like CountUp: draw the smaller staircase first, then this step's row. Row is like WarCry, with an empty string as its base case.",
                Solution = """
                    Stairs(4);

                    void Stairs(int height)
                    {
                        if (height == 0)
                        {
                            return;
                        }
                        Stairs(height - 1);
                        Console.WriteLine(Row(height));
                    }

                    string Row(int width) => width == 0 ? "" : "#" + Row(width - 1);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.1.d1",
                Prompt = "Should count down `3`, `2`, `1`, then print `Charge!`. It counts up instead.",
                BrokenCode = """
                    Countdown(3);
                    Console.WriteLine("Charge!");

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            return;
                        }
                        Countdown(n - 1);
                        Console.WriteLine(n);
                    }
                    """,
                ExpectedOutput = "3\n2\n1\nCharge!",
                Hint = "Work after the recursive call happens on the way back up, in reverse. Which line should come first?",
                Solution = """
                    Countdown(3);
                    Console.WriteLine("Charge!");

                    void Countdown(int n)
                    {
                        if (n == 0)
                        {
                            return;
                        }
                        Console.WriteLine(n);
                        Countdown(n - 1);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.1.d2",
                Prompt = "A dragon's hoard starts at 10 gold and doubles every night. Should print `After 3 nights: 80 gold`. It prints `After 3 nights: 0 gold`.",
                BrokenCode = """
                    Console.WriteLine($"After 3 nights: {Hoard(3)} gold");

                    int Hoard(int nights)
                    {
                        if (nights == 0)
                        {
                            return 0;
                        }
                        return 2 * Hoard(nights - 1);
                    }
                    """,
                ExpectedOutput = "After 3 nights: 80 gold",
                Hint = "Every answer is built from the base case's answer. Twice nothing is still nothing. How much is in the hoard after 0 nights?",
                Solution = """
                    Console.WriteLine($"After 3 nights: {Hoard(3)} gold");

                    int Hoard(int nights)
                    {
                        if (nights == 0)
                        {
                            return 10;
                        }
                        return 2 * Hoard(nights - 1);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a recursive method?",
                null,
                ["A method that calls itself", "A method that runs inside a loop", "A method with no parameters", "A method that returns another method"],
                0,
                "It solves a problem by calling itself on a smaller version of the same problem."),
            new QuizQuestion(
                "What are the two parts of every recursive method?",
                null,
                ["A base case answered directly, and a recursive case that calls itself on a smaller input", "A loop and a counter", "A header and a return type", "An if and an else, always"],
                0,
                "The base case stops the calls. The recursive case makes progress towards it."),
            new QuizQuestion(
                "Why must the recursive case call itself on a smaller input?",
                null,
                ["So the calls eventually reach the base case and stop", "To save memory in each frame", "Because C# requires parameters to shrink", "So the method runs faster"],
                0,
                "If the input never shrinks, the base case is never reached, and the calls never stop."),
            new QuizQuestion(
                "`Countdown(3)` calls `Countdown(2)`. Do the two calls share the variable `n`?",
                null,
                ["No: each call has its own n", "Yes: the method has a single n", "Only if n is declared static", "Yes, so Countdown(2) changes Countdown(3)'s n to 2"],
                0,
                "Each call gets its own parameters and locals, in its own stack frame."),
            new QuizQuestion(
                "A recursive method prints its number after its recursive call. In what order do the numbers come out?",
                null,
                ["From the smallest input up, as the calls return", "From the largest input down", "Only the base case prints", "In a different order each run"],
                0,
                "The smallest call finishes first, so its print happens first."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.1.c1", "What is recursion?", "Solving a problem by solving a smaller version of the same problem: a method that calls itself."),
            new RecapCard("1.10.1.c2", "Base case and recursive case?", "The base case answers directly, without calling itself. The recursive case calls itself on a smaller input and uses the answer."),
            new RecapCard("1.10.1.c3", "How do you think recursively?", "Answer the smallest case, assume the method works for smaller inputs, and build the full answer from the smaller one."),
            new RecapCard("1.10.1.c4", "Work before vs after the recursive call?", "Before it happens on the way down, in order. After it happens on the way back up, in reverse."),
        ],
    };

    private static LessonContent BaseCaseAndRecursiveCase() => new()
    {
        LessonId = "1.10.2",
        Concept = """
            Lesson 1.10.1 split every recursive method into two parts. This lesson is about getting both parts right, because almost every bug in recursive code is in one of them.

            **The base case** is an input you can answer without recursion. It's where the calls stop. Choose the simplest input the problem allows: 0 floors, a single letter, the end of a string, an empty pile of gold.

            **The recursive case** has three jobs:

            1. **Make the problem smaller**: call the method on an input that's closer to a base case.
            2. **Trust the answer** that call gives back.
            3. **Combine**: use that answer, plus a little work of its own, to answer the input it was given.

            In `SumTo`, the recursive case makes the problem smaller with `n - 1`, trusts `SumTo(n - 1)`, and combines by adding `n`.

            Think of a relay of riders carrying a message across the mountains to the capital. Each rider carries it one stage closer and hands it on. The last rider, at the capital's gate, doesn't hand it on: she delivers it. That's the base case. A rider who rode in circles, or the wrong way, would mean the message never arrived.

            **A base case you can trust:**

            - **Check it first.** Put the base case at the top of the method, as a guard clause (lesson 1.7.8). Then the recursive case below it knows the input is big enough to work on.
            - **Every input must reach it.** Ask what happens for 0, for 1, for negative numbers and for empty strings. `if (n == 0)` works for `SumTo(5)`, but `SumTo(-3)` goes -4, -5, -6 and never meets 0. `if (n <= 0)` catches them all.
            - **There can be more than one.** Searching a scroll for a rune has two: "ran out of letters", which answers `false`, and "found it", which answers `true`.
            - **Its answer matters.** Every bigger answer is built on it. If the sum of nothing were 1 instead of 0, every total would be one too big.

            **A recursive case you can trust:**

            - **Every call must move closer to a base case**: `n - 1` from a positive `n`, `index + 1` towards the end of a string, `gold / 2` towards 0.
            - **Pass `n - 1`, never `n--`.** `Countdown(n--)` passes the old value of `n`, so the next call gets the same number, and so does the one after that, forever.
            - **It can call itself more than once.** Counting the routes through a grid of rooms is "the routes that start east, plus the routes that start south": two recursive calls, each on a smaller grid.
            - **Return what it returns.** In a method that returns a value, a recursive call on its own line throws the answer away. Write `return Find(...)`, not just `Find(...)`.

            **Common errors:**

            - **CS0161**: not all code paths return a value. A base case or a recursive case is missing its `return`.
            - A stack overflow: some input never reaches a base case (lesson 1.10.4).
            - Answers that are all wrong by the same amount: usually the base case returns the wrong value.
            """,
        UnderTheHood = """
            **No compiler can check that recursion ends.** The C# compiler checks types, names and that every path returns a value, but it doesn't try to prove that your calls reach a base case. It couldn't, in general: deciding whether any program finishes is the **halting problem**, which Alan Turing proved impossible to solve in 1936. Making sure every input reaches a base case is your job, and asking "what about 0, negatives and empty?" is how professionals do it.

            **Why trusting the smaller call works.** Mathematicians call the argument **induction**. The base case is right. And if the method is right for an input of size `n - 1`, the recursive case makes it right for `n`. So it's right for 1 because it's right for 0, right for 2 because it's right for 1, and so on, for every size. For that chain to hold, every call has to move to a smaller size, and sizes can't keep shrinking forever without hitting a base case.

            **Arguments are worked out before the call** (lesson 1.9.3). In `Countdown(n - 1)`, the subtraction happens first, and the new call gets the result in its own fresh `n`. The value of the expression `n--` is `n`'s old value, though: the decrement happens to the caller's own copy, after the value has been taken. That's why it never makes progress.

            **Two calls can cost far more than twice as much.** When a recursive case calls itself twice, each of those calls makes two more, and so on. Counting the routes to a room 3 east and 3 south takes 39 calls; 10 east and 10 south takes over 350,000. Lesson 1.10.6 shows the classic example, Fibonacci, and how to tame it.
            """,
        Examples =
        [
            new WorkedExample(
                "Base case first, and safe for every input",
                """
                Console.WriteLine(SumTo(5));
                Console.WriteLine(SumTo(0));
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
                """
                The base case comes first, as a guard clause, and it uses `<=`.

                - `SumTo(5)` makes the problem smaller each time, down to `SumTo(0)`, and adds up to 15.
                - `SumTo(0)` hits the base case at once: 0.
                - `SumTo(-3)` hits it at once too, because -3 is less than 0.

                With `n == 0`, the first two calls would still work, but `SumTo(-3)` would count down -4, -5, -6 and never stop. Treating "0 or less" as the base case makes every int safe.
                """),
            new WorkedExample(
                "Two base cases",
                """
                Console.WriteLine(HasRune("ashen hills", 'h', 0));
                Console.WriteLine(HasRune("ashen hills", 'z', 0));

                bool HasRune(string scroll, char rune, int index)
                {
                    if (index == scroll.Length)
                    {
                        return false;
                    }
                    if (scroll[index] == rune)
                    {
                        return true;
                    }
                    return HasRune(scroll, rune, index + 1);
                }
                """,
                """
                `HasRune` searches a scroll one letter at a time. `index` says where it's looking.

                - **Base case 1:** `index` has reached the end, so every letter has been checked: `false`.
                - **Base case 2:** the letter at `index` is the rune: `true`.
                - **Recursive case:** look at the rest of the scroll, from `index + 1`, and return whatever that finds.

                Each call moves one letter closer to the end, so the first base case is always reached if the second isn't. The first line prints `True` after three calls, because the `h` is the third letter. The second prints `False`, after checking all 11 letters.
                """),
            new WorkedExample(
                "Calling itself twice",
                """
                Console.WriteLine(Hits(5));
                Console.WriteLine(Hits(8));
                Console.WriteLine(Hits(1));

                int Hits(int size)
                {
                    if (size < 2)
                    {
                        return 0;
                    }
                    int half = size / 2;
                    return 1 + Hits(half) + Hits(size - half);
                }
                """,
                """
                Each hit splits a slime into two smaller ones: one of size `size / 2` and one with the rest. A slime of size 1 can't split. How many hits does it take to break a slime down completely?

                - **Base case:** a slime smaller than 2 needs no hits.
                - **Recursive case:** one hit now, plus the hits for each of the two halves. That's two recursive calls, each on a smaller slime.

                `Hits(5)` splits into 2 and 3, which need 1 and 2 hits, so the answer is 1 + 1 + 2 = 4. It prints 4, 7 and 0. Notice the pattern: a slime of size `n` always takes `n - 1` hits, because each hit makes one more slime. The recursion found the answer without you needing to know that.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(SumTo(-2));

                int SumTo(int n)
                {
                    if (n == 0)
                    {
                        return 0;
                    }
                    return n + SumTo(n - 1);
                }
                """,
                "What happens?",
                ["It never reaches 0, so it calls itself until the stack overflows", "It prints 0", "It prints -3", "Error CS0161"],
                0,
                "-2, -3, -4... moves away from 0. A base case of n <= 0 would stop it at once."),
            new PredictQuestion(
                """
                Console.WriteLine(Crates(3));

                int Crates(int height) => height <= 0 ? 1 : height + Crates(height - 1);
                """,
                "What does this print?",
                ["7", "6", "3", "1"],
                0,
                "3 + 2 + 1, plus the base case's 1. An empty stack should have 0 crates, so every answer comes out one too big."),
            new PredictQuestion(
                """
                Console.WriteLine(Routes(1, 2));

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
                ["3", "2", "4", "1"],
                0,
                "Routes(0, 2) is 1 and Routes(1, 1) is Routes(0, 1) + Routes(1, 0), which is 2. So 1 + 2 = 3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The missing base case",
                Prompt = "A stack of crates has 1 crate on top, 2 below it, and so on, so a stack 4 high holds 4 + 3 + 2 + 1 = 10. The compiler says **CS0161**: not all code paths return a value. When `height` isn't above 0, there are no crates. Add the base case's `return`, so the program prints `10` and `1`.",
                StarterCode = """
                    Console.WriteLine(Crates(4));
                    Console.WriteLine(Crates(1));

                    int Crates(int height)
                    {
                        if (height > 0)
                        {
                            return height + Crates(height - 1);
                        }
                        // The base case is missing.
                    }
                    """,
                ExpectedOutput = "10\n1",
                MustContain = ["return 0;"],
                Hint = "When the if doesn't run, the method reaches its end without returning anything. What's the right answer for a stack of no crates?",
                Solution = """
                    Console.WriteLine(Crates(4));
                    Console.WriteLine(Crates(1));

                    int Crates(int height)
                    {
                        if (height > 0)
                        {
                            return height + Crates(height - 1);
                        }
                        return 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Count down from anything",
                Prompt = "Write `Countdown` recursively so every int reaches the base case. When `n` is 0 or less, it prints `Go!` and stops. Otherwise it prints `n` and counts down from `n - 1`. The program should print 3, 2 and 1, then `Go!`, then `Go!` again for the -2.",
                StarterCode = """
                    Countdown(3);
                    Countdown(-2);

                    void Countdown(int n)
                    {
                        // Base case: when n is 0 or less, print Go! and stop.
                        // Recursive case: print n, then count down from n - 1.
                    }
                    """,
                ExpectedOutput = "3\n2\n1\nGo!\nGo!",
                MustContain = ["n <= 0", "Countdown(n - 1);"],
                MustNotContain = ["for (", "while ("],
                Hint = "Put the base case first, as a guard clause with return. With <=, a negative start is caught straight away.",
                Solution = """
                    Countdown(3);
                    Countdown(-2);

                    void Countdown(int n)
                    {
                        if (n <= 0)
                        {
                            Console.WriteLine("Go!");
                            return;
                        }
                        Console.WriteLine(n);
                        Countdown(n - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the runes",
                Prompt = "Write `int CountRune(string scroll, char rune, int index)`, which counts how many times `rune` appears from `index` to the end of the scroll. Past the last letter, the count is 0. Otherwise it's 1 or 0 for the letter at `index`, plus the count for the rest. No loops. The program should print `3`, `2` and `0`.",
                StarterCode = """
                    Console.WriteLine(CountRune("the drowned bell", 'e', 0));
                    Console.WriteLine(CountRune("the drowned bell", 'l', 0));
                    Console.WriteLine(CountRune("the drowned bell", 'z', 0));

                    int CountRune(string scroll, char rune, int index)
                    {
                        // Base case: past the last letter, there are no more runes.
                        // Recursive case: 1 or 0 for this letter, plus the count for the rest.
                    }
                    """,
                ExpectedOutput = "3\n2\n0",
                MustContain = ["CountRune(scroll, rune, index + 1)"],
                MustNotContain = ["for (", "while (", "foreach ("],
                Hint = "The base case is index == scroll.Length. In the recursive case, work out this letter's 1 or 0 with the conditional operator, and add the count from index + 1.",
                Solution = """
                    Console.WriteLine(CountRune("the drowned bell", 'e', 0));
                    Console.WriteLine(CountRune("the drowned bell", 'l', 0));
                    Console.WriteLine(CountRune("the drowned bell", 'z', 0));

                    int CountRune(string scroll, char rune, int index)
                    {
                        if (index == scroll.Length)
                        {
                            return 0;
                        }
                        int here = scroll[index] == rune ? 1 : 0;
                        return here + CountRune(scroll, rune, index + 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Halve until small",
                Prompt = "A miser halves his pile of gold, rounding down, until it's below 10. Write `int Halvings(int gold)` recursively: a pile below 10 needs 0 halvings, and any other pile needs 1 plus the halvings of `gold / 2`. The program should print `100 gold: 4 halvings`, `9 gold: 0 halvings` and `64 gold: 3 halvings`.",
                StarterCode = """
                    Console.WriteLine($"100 gold: {Halvings(100)} halvings");
                    Console.WriteLine($"9 gold: {Halvings(9)} halvings");
                    Console.WriteLine($"64 gold: {Halvings(64)} halvings");

                    // Write Halvings here.
                    """,
                ExpectedOutput = "100 gold: 4 halvings\n9 gold: 0 halvings\n64 gold: 3 halvings",
                MustContain = ["Halvings(gold / 2)"],
                MustNotContain = ["for (", "while ("],
                Hint = "gold / 2 always gets smaller for a pile of 10 or more, so every call moves towards the base case.",
                Solution = """
                    Console.WriteLine($"100 gold: {Halvings(100)} halvings");
                    Console.WriteLine($"9 gold: {Halvings(9)} halvings");
                    Console.WriteLine($"64 gold: {Halvings(64)} halvings");

                    int Halvings(int gold) => gold < 10 ? 0 : 1 + Halvings(gold / 2);
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "All the same rune",
                Prompt = "Write `bool AllSame(string runes, int index)`, which checks that every letter from `index` onwards is the same as the one after it. It has two base cases: when `index` has reached the last letter or beyond (`index >= runes.Length - 1`), there's nothing left to compare, so it's `true`; when the letter at `index` differs from the next one, it's `false`. Otherwise, check from `index + 1`.",
                StarterCode = """
                    Check("aaaa");
                    Check("aaba");
                    Check("z");

                    void Check(string runes) => Console.WriteLine($"{runes}: {AllSame(runes, 0)}");

                    // Write AllSame here.
                    """,
                ExpectedOutput = "aaaa: True\naaba: False\nz: True",
                MustContain = ["AllSame(runes, index + 1)"],
                MustNotContain = ["for (", "while (", "foreach ("],
                Hint = "Write the two base cases first, each with its own return, then return the recursive call.",
                Solution = """
                    Check("aaaa");
                    Check("aaba");
                    Check("z");

                    void Check(string runes) => Console.WriteLine($"{runes}: {AllSame(runes, 0)}");

                    bool AllSame(string runes, int index)
                    {
                        if (index >= runes.Length - 1)
                        {
                            return true;
                        }
                        if (runes[index] != runes[index + 1])
                        {
                            return false;
                        }
                        return AllSame(runes, index + 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Routes through the dungeon",
                Prompt = "A dungeon is a grid of rooms, and every door leads east or south. Write `int Routes(int east, int south)`, the number of different routes to a room that many steps east and south. If either number is 0, there's only one route: straight along. Otherwise, the routes are the ones that start by going east, plus the ones that start by going south. The program should print `2`, `6` and `10`.",
                StarterCode = """
                    Console.WriteLine(Routes(1, 1));
                    Console.WriteLine(Routes(2, 2));
                    Console.WriteLine(Routes(2, 3));

                    // Write Routes here.
                    """,
                ExpectedOutput = "2\n6\n10",
                MustContain = ["Routes(east - 1, south)", "Routes(east, south - 1)"],
                MustNotContain = ["for (", "while ("],
                Hint = "Going east first leaves one fewer step east to make. Going south first leaves one fewer step south. Add the two counts.",
                Solution = """
                    Console.WriteLine(Routes(1, 1));
                    Console.WriteLine(Routes(2, 2));
                    Console.WriteLine(Routes(2, 3));

                    int Routes(int east, int south)
                    {
                        if (east == 0 || south == 0)
                        {
                            return 1;
                        }
                        return Routes(east - 1, south) + Routes(east, south - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Find a rune",
                Prompt = "Write `int FindRune(string scroll, char rune, int index)`, which returns the position of the first `rune` at or after `index`, or -1 if there isn't one. Like `HasRune`, it has two base cases, but these return a position instead of true or false. The program should print `w is at 7`, `b is at 12` and `z is at -1`.",
                StarterCode = """
                    Find('w');
                    Find('b');
                    Find('z');

                    void Find(char rune) => Console.WriteLine($"{rune} is at {FindRune("the drowned bell", rune, 0)}");

                    // Write FindRune here.
                    """,
                ExpectedOutput = "w is at 7\nb is at 12\nz is at -1",
                MustContain = ["FindRune(scroll, rune, index + 1)"],
                MustNotContain = ["for (", "while (", "IndexOf"],
                Hint = "At the end of the scroll, return -1. When the letter at index is the rune, return index. Otherwise, return what the search from index + 1 finds.",
                Solution = """
                    Find('w');
                    Find('b');
                    Find('z');

                    void Find(char rune) => Console.WriteLine($"{rune} is at {FindRune("the drowned bell", rune, 0)}");

                    int FindRune(string scroll, char rune, int index)
                    {
                        if (index == scroll.Length)
                        {
                            return -1;
                        }
                        if (scroll[index] == rune)
                        {
                            return index;
                        }
                        return FindRune(scroll, rune, index + 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Routes around a trap",
                Prompt = """
                    The room one step east and one step south of the start, at (1, 1), holds a trap, and no route may pass through it. Write `int SafeRoutes(int east, int south)`, which counts the routes from the start, (0, 0), to the room `east` steps east and `south` steps south. You'll need three base cases, in this order:

                    - A position off the grid, with a negative number, has 0 routes.
                    - The trap has 0 routes.
                    - The start itself has 1 route.

                    Otherwise, the routes to a room are the routes to the room west of it, `(east - 1, south)`, plus the routes to the room north of it, `(east, south - 1)`. The program should print `2`, `4` and `8` safe routes.
                    """,
                StarterCode = """
                    Show(2, 2);
                    Show(2, 3);
                    Show(3, 3);

                    void Show(int east, int south) => Console.WriteLine($"To ({east}, {south}): {SafeRoutes(east, south)} safe routes");

                    // Write SafeRoutes here.
                    """,
                ExpectedOutput = "To (2, 2): 2 safe routes\nTo (2, 3): 4 safe routes\nTo (3, 3): 8 safe routes",
                MustContain = ["SafeRoutes(east - 1, south)", "SafeRoutes(east, south - 1)"],
                MustNotContain = ["for (", "while ("],
                Hint = "Each base case is an if with its own return. The off-grid check comes first, so the recursive case can step west and north without worrying about the edges.",
                Solution = """
                    Show(2, 2);
                    Show(2, 3);
                    Show(3, 3);

                    void Show(int east, int south) => Console.WriteLine($"To ({east}, {south}): {SafeRoutes(east, south)} safe routes");

                    int SafeRoutes(int east, int south)
                    {
                        if (east < 0 || south < 0)
                        {
                            return 0;
                        }
                        if (east == 1 && south == 1)
                        {
                            return 0;
                        }
                        if (east == 0 && south == 0)
                        {
                            return 1;
                        }
                        return SafeRoutes(east - 1, south) + SafeRoutes(east, south - 1);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.2.d1",
                Prompt = "Should print `True` and then `False`. The compiler says **CS0161**: not all code paths return a value.",
                BrokenCode = """
                    Console.WriteLine(HasRune("ashen hills", 'h', 0));
                    Console.WriteLine(HasRune("ashen hills", 'z', 0));

                    bool HasRune(string scroll, char rune, int index)
                    {
                        if (index == scroll.Length)
                        {
                            return false;
                        }
                        if (scroll[index] == rune)
                        {
                            return true;
                        }
                        HasRune(scroll, rune, index + 1);
                    }
                    """,
                ExpectedOutput = "True\nFalse",
                Hint = "The recursive call works out the answer for the rest of the scroll, and then the answer is thrown away. Hand it back.",
                Solution = """
                    Console.WriteLine(HasRune("ashen hills", 'h', 0));
                    Console.WriteLine(HasRune("ashen hills", 'z', 0));

                    bool HasRune(string scroll, char rune, int index)
                    {
                        if (index == scroll.Length)
                        {
                            return false;
                        }
                        if (scroll[index] == rune)
                        {
                            return true;
                        }
                        return HasRune(scroll, rune, index + 1);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.2.d2",
                Prompt = "A word is mirrored if it reads the same both ways. Should print `level: True` and then `abba: True`. It prints the first line, then crashes with **IndexOutOfRangeException: Index was outside the bounds of the array.**",
                BrokenCode = """
                    Check("level");
                    Check("abba");

                    void Check(string word) => Console.WriteLine($"{word}: {IsMirrored(word, 0, word.Length - 1)}");

                    bool IsMirrored(string word, int left, int right)
                    {
                        if (left == right)
                        {
                            return true;
                        }
                        if (word[left] != word[right])
                        {
                            return false;
                        }
                        return IsMirrored(word, left + 1, right - 1);
                    }
                    """,
                ExpectedOutput = "level: True\nabba: True",
                Hint = "In a word with an odd number of letters, left and right meet in the middle. In an even one, they step straight past each other. Which comparison catches both?",
                Solution = """
                    Check("level");
                    Check("abba");

                    void Check(string word) => Console.WriteLine($"{word}: {IsMirrored(word, 0, word.Length - 1)}");

                    bool IsMirrored(string word, int left, int right)
                    {
                        if (left >= right)
                        {
                            return true;
                        }
                        if (word[left] != word[right])
                        {
                            return false;
                        }
                        return IsMirrored(word, left + 1, right - 1);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What should a base case be?",
                null,
                ["The simplest input, answered directly without calling the method again", "The biggest input the method can handle", "The last line of the method", "A call with the same input"],
                0,
                "It's where the calls stop, so it must be answerable on its own."),
            new QuizQuestion(
                "Why is `if (n <= 0)` safer than `if (n == 0)` as SumTo's base case?",
                null,
                ["Negative inputs reach it too, instead of counting down forever", "It runs faster", "== can't compare ints", "It gives a different answer for SumTo(5)"],
                0,
                "Every possible input must reach a base case. <= covers 0 and everything below it."),
            new QuizQuestion(
                "What's wrong with the recursive call `Countdown(n--)`?",
                null,
                ["It passes n's old value, so the next call gets the same number and never gets closer to the base case", "Nothing: it's the same as n - 1", "-- isn't allowed inside an argument", "It skips every other number"],
                0,
                "The value of n-- is n before the decrement. Pass n - 1 instead."),
            new QuizQuestion(
                "In a method that returns a value, what's wrong with a recursive case that's just `Find(word, index + 1);`?",
                null,
                ["Its answer is thrown away; it needs return in front, or it's CS0161", "Recursive calls must be stored in a variable first", "Nothing", "index + 1 should be index++"],
                0,
                "The smaller call works out the answer, so hand it back: return Find(word, index + 1);"),
            new QuizQuestion(
                "Can a recursive method have more than one base case, or call itself more than once?",
                null,
                ["Yes to both", "No to both", "More than one base case, but only one call", "More than one call, but only one base case"],
                0,
                "A search has a found case and a not-found case. Counting routes adds two smaller counts."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.2.c1", "What makes a good base case?", "The simplest input, checked first, answered directly. Every possible input, including 0, negatives and empty ones, must reach a base case."),
            new RecapCard("1.10.2.c2", "The three jobs of a recursive case?", "Call itself on a smaller input, trust the answer, and combine it with a little work of its own."),
            new RecapCard("1.10.2.c3", "Why pass n - 1 and not n--?", "n-- gives the old value, so the next call gets the same number and never gets smaller. n - 1 passes the smaller number."),
            new RecapCard("1.10.2.c4", "Can recursion branch?", "Yes. A recursive case can call itself several times, like routes east plus routes south, but the number of calls grows fast."),
        ],
    };

    private static LessonContent TheCallStack() => new()
    {
        LessonId = "1.10.3",
        Concept = """
            Every call gets a **stack frame** (lesson 1.9.1): a block of memory holding its parameters, its locals and the place to return to. The frames of all the calls that haven't finished yet are kept on the **call stack**. With recursion, the call stack stops being a detail and becomes the thing to understand, because one method has many frames on it at once.

            A stack works like a pile of plates: you can only put a plate on top, and only take the top one off. The last one on is the first one off, which is called **LIFO**: last in, first out.

            Think of a hero on her way to the castle with a quest. A farmer stops her to ask for help finding his goat, so she puts the castle quest aside. While she's searching, a child asks for help with a stuck kite, so she puts the goat aside too. She can only work on the newest favour. When the kite is free, she goes back to the goat, exactly where she left off, and only then to the castle.

            **Watching SumTo(3).** Here's the stack at each moment, with the top first:

            1. `SumTo(3)` is called. Stack: `SumTo(3)`.
            2. It needs `SumTo(2)`, so it pauses and that call goes on top. Stack: `SumTo(2)`, `SumTo(3)`.
            3. The same happens twice more. Stack: `SumTo(0)`, `SumTo(1)`, `SumTo(2)`, `SumTo(3)`. Four frames, each with its own `n`.
            4. `SumTo(0)` is the base case. It returns 0, and its frame comes off.
            5. `SumTo(1)` carries on from where it paused, works out 1 + 0, returns 1 and comes off. Then `SumTo(2)` returns 3, and `SumTo(3)` returns 6.

            Going down and adding frames is often called **winding**. Coming back and removing them is **unwinding**. Every recursive method does both: the work before its recursive call happens while winding, and the work after it while unwinding.

            **Depth is what matters.** The **depth** is the number of frames on the stack at once. For `SumTo(n)`, the deepest moment has `n + 1` frames. A method that calls itself twice can make a huge number of calls while staying shallow, because each branch finishes and leaves the stack before the next one starts. `Routes(3, 3)` from lesson 1.10.2 makes 39 calls, but never has more than 6 of its frames on the stack at once.

            **Tracing by hand.** To follow recursion on paper, write each call on its own line, indented one step further than the call that made it, and write down its return value when it finishes. A program can draw the same picture: give the method a `depth` parameter, pass `depth + 1` to each recursive call, and indent each line by `depth`. This lesson's examples do exactly that.

            **Where you'll see the stack.** When a program crashes, the error report includes a **stack trace**: the frames that were on the stack at that moment, newest first (lesson 4.1.9). Debuggers show the same list while a program is paused (lesson 4.3.3).

            **Common mistakes:**

            - Passing `depth` instead of `depth + 1`, so a trace never indents.
            - Counting frames on the way in with `depth++` and forgetting `depth--` on the way out, so the count only ever grows.
            - Expecting work after the recursive call to happen in the same order as the work before it. It happens in reverse.
            """,
        UnderTheHood = """
            The call stack is a real region of memory, set aside for each thread when it starts. The processor keeps the address of the top in a register called the **stack pointer**. Calling a method moves the stack pointer to make room for the new frame, and returning moves it back. That's all it takes, which is why calls and local variables are so cheap. On the processors in phones and PCs, the stack grows downwards: each new frame sits at a lower address than the one before.

            A frame typically holds the **return address**, which says where to carry on in the caller, the method's locals, some saved registers, and sometimes arguments and temporary values. How big a frame is depends on the method and on how it was compiled: a method with many locals needs a bigger frame, and a debug build keeps more on the stack than an optimised one.

            When a method returns, its frame isn't wiped. The stack pointer simply moves back, and the next call writes over the old memory. C#'s rule that you must give a local a value before reading it (CS0165) means you can never see those leftovers.

            Every thread has a stack of its own. The programs in this course run on one thread, so there's one call stack to think about; Part 8 shows programs that do several things at once.

            A stack trace comes from the runtime walking the frames. From each frame's return address it can tell which method the frame belongs to, and where that method paused. The same walk is how it finds the code that handles an error, when there is some (unit 4.1).
            """,
        Examples =
        [
            new WorkedExample(
                "Watching SumTo wind and unwind",
                """
                int total = SumTo(3, 0);
                Console.WriteLine($"Total: {total}");

                int SumTo(int n, int depth)
                {
                    Indent(depth);
                    Console.WriteLine($"SumTo({n}) starts");
                    if (n == 0)
                    {
                        Indent(depth);
                        Console.WriteLine("SumTo(0) returns 0");
                        return 0;
                    }
                    int result = n + SumTo(n - 1, depth + 1);
                    Indent(depth);
                    Console.WriteLine($"SumTo({n}) returns {result}");
                    return result;
                }

                void Indent(int depth)
                {
                    for (int i = 0; i < depth; i++)
                    {
                        Console.Write("  ");
                    }
                }
                """,
                """
                `depth` counts how many `SumTo` frames are below this one, and `Indent` prints two spaces for each, so the output draws the stack sideways:

                ```
                SumTo(3) starts
                  SumTo(2) starts
                    SumTo(1) starts
                      SumTo(0) starts
                      SumTo(0) returns 0
                    SumTo(1) returns 1
                  SumTo(2) returns 3
                SumTo(3) returns 6
                Total: 6
                ```

                - Reading down the `starts` lines, the stack winds: each call pauses, and a new frame goes on top.
                - At `SumTo(0)` it turns round. Each `returns` line is a frame coming off, in reverse order.
                - Each call's `returns` line sits at the same depth as its `starts` line, because each frame kept its own `n` and `depth`.

                Try `SumTo(5, 0)` and look at the shape.
                """),
            new WorkedExample(
                "Each frame remembers its own floor",
                """
                Descend(1);

                void Descend(int floor)
                {
                    Console.WriteLine($"Down to floor {floor}");
                    if (floor < 3)
                    {
                        Descend(floor + 1);
                    }
                    Console.WriteLine($"Back up from floor {floor}");
                }
                """,
                """
                `Descend` prints once on the way down and once on the way back up.

                1. `Descend(1)`, `Descend(2)` and `Descend(3)` each print their `Down to` line and, apart from the last, call the next floor down.
                2. On floor 3, the `if` is false, so it prints `Back up from floor 3` and returns.
                3. `Descend(2)` carries on after its call and prints `Back up from floor 2`. Then `Descend(1)` prints its line.

                After the recursive call came back, each frame still knew its own floor, even though two other `floor` variables had come and gone in the meantime. Try changing `3` to `5`.
                """),
            new WorkedExample(
                "Many calls, shallow stack",
                """
                int calls = 0;
                int depth = 0;
                int deepest = 0;
                Console.WriteLine($"Routes: {Routes(3, 3)}");
                Console.WriteLine($"Calls: {calls}, deepest stack: {deepest}");

                int Routes(int east, int south)
                {
                    calls++;
                    depth++;
                    deepest = Math.Max(deepest, depth);
                    int result = east == 0 || south == 0 ? 1 : Routes(east - 1, south) + Routes(east, south - 1);
                    depth--;
                    return result;
                }
                """,
                """
                `Routes` captures three top-level variables (lesson 1.9.9) to measure itself.

                - `calls` goes up by one at every call and never comes down.
                - `depth` goes up when a call starts and down when it ends, so it always equals the number of `Routes` frames on the stack.
                - `deepest` remembers the biggest `depth` ever seen.

                It prints `Routes: 20`, then `Calls: 39, deepest stack: 6`. The first branch has finished and left the stack before the second branch starts, so the stack only ever holds the current chain of calls. Depth is what uses up the stack, and lesson 1.10.4 shows why that matters. Try `Routes(5, 5)`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Visit(1);

                void Visit(int room)
                {
                    Console.Write($"in{room} ");
                    if (room < 3)
                    {
                        Visit(room + 1);
                    }
                    Console.Write($"out{room} ");
                }
                """,
                "What does this print?",
                ["in1 in2 in3 out3 out2 out1", "in1 out1 in2 out2 in3 out3", "in1 in2 in3 out1 out2 out3", "in3 in2 in1 out1 out2 out3"],
                0,
                "Each call prints in, waits for the deeper calls to finish, then prints out. The last call in is the first out."),
            new PredictQuestion(
                """
                Console.WriteLine(SumTo(4));

                int SumTo(int n) => n == 0 ? 0 : n + SumTo(n - 1);
                """,
                "At the deepest moment, how many SumTo frames are on the stack?",
                ["5", "4", "1", "10"],
                0,
                "SumTo(4), SumTo(3), SumTo(2), SumTo(1) and SumTo(0) are all unfinished when SumTo(0) runs."),
            new PredictQuestion(
                """
                Show(2);

                void Show(int n)
                {
                    if (n < 0)
                    {
                        return;
                    }
                    Console.Write($"{n} ");
                    Show(n - 1);
                    Console.Write($"{n} ");
                }
                """,
                "What does this print?",
                ["2 1 0 0 1 2", "2 1 0", "2 2 1 1 0 0", "0 1 2 2 1 0"],
                0,
                "The first Write happens while winding, in order. The second happens while unwinding, in reverse. Show(-1) prints nothing."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Down and back up",
                Prompt = "Write `Descend` so that `Descend(1, 3)` prints `Down to floor 1`, `Down to floor 2` and `Down to floor 3`, then `Back up from floor 3`, `Back up from floor 2` and `Back up from floor 1`. Each call prints its `Down to` line, goes one floor deeper unless it's on the bottom floor, then prints its `Back up` line.",
                StarterCode = """
                    Descend(1, 3);

                    void Descend(int floor, int bottom)
                    {
                        // Print the Down line, go one floor deeper unless this is the bottom,
                        // then print the Back up line.
                    }
                    """,
                ExpectedOutput = "Down to floor 1\nDown to floor 2\nDown to floor 3\nBack up from floor 3\nBack up from floor 2\nBack up from floor 1",
                MustContain = ["Descend(floor + 1, bottom);"],
                MustNotContain = ["for (", "while ("],
                Hint = "Three statements: a WriteLine, an if around the recursive call (floor < bottom), and another WriteLine.",
                Solution = """
                    Descend(1, 3);

                    void Descend(int floor, int bottom)
                    {
                        Console.WriteLine($"Down to floor {floor}");
                        if (floor < bottom)
                        {
                            Descend(floor + 1, bottom);
                        }
                        Console.WriteLine($"Back up from floor {floor}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The mirror",
                Prompt = "Write `Mirror` so that `Mirror(3)` prints `3 2 1 | 1 2 3` on one line. Each call writes its number and a space, mirrors `n - 1`, then writes its number and a space again. When `n` is 0, it writes `| ` instead and stops. Use `Console.Write`, not `WriteLine`.",
                StarterCode = """
                    Mirror(3);
                    Console.WriteLine();

                    void Mirror(int n)
                    {
                        // When n is 0, write "| " and stop.
                        // Otherwise write n, mirror n - 1, then write n again.
                    }
                    """,
                ExpectedOutput = "3 2 1 | 1 2 3",
                MustContain = ["Mirror(n - 1);"],
                MustNotContain = ["for (", "while ("],
                Hint = "The first Write happens while the stack winds and the second while it unwinds, so the second half comes out reversed.",
                Solution = """
                    Mirror(3);
                    Console.WriteLine();

                    void Mirror(int n)
                    {
                        if (n == 0)
                        {
                            Console.Write("| ");
                            return;
                        }
                        Console.Write($"{n} ");
                        Mirror(n - 1);
                        Console.Write($"{n} ");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Answers on the way up",
                Prompt = "Each call should report its answer as it returns. Add one line after the recursive call, so the program prints `SumTo(0) returns 0`, `SumTo(1) returns 1`, `SumTo(2) returns 3` and `SumTo(3) returns 6`. Notice the order: the smallest call finishes first.",
                StarterCode = """
                    SumTo(3);

                    int SumTo(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("SumTo(0) returns 0");
                            return 0;
                        }
                        int result = n + SumTo(n - 1);
                        // Print the line for this call here.
                        return result;
                    }
                    """,
                ExpectedOutput = "SumTo(0) returns 0\nSumTo(1) returns 1\nSumTo(2) returns 3\nSumTo(3) returns 6",
                MustNotContain = ["returns 3", "returns 6"],
                Hint = "Use interpolation with n and result. The line runs after the recursive call has come back, so it runs while the stack unwinds.",
                Solution = """
                    SumTo(3);

                    int SumTo(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("SumTo(0) returns 0");
                            return 0;
                        }
                        int result = n + SumTo(n - 1);
                        Console.WriteLine($"SumTo({n}) returns {result}");
                        return result;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Indent by depth",
                Prompt = "`Indent` is written. Add the recursive call inside the `if`, passing `n - 1` and one level deeper, so the output draws the stack: `Dive(3)` at the left edge, then `Dive(2)`, `Dive(1)` and `Dive(0)`, each indented two spaces more than the line before.",
                StarterCode = """
                    Dive(3, 0);

                    void Dive(int n, int depth)
                    {
                        Indent(depth);
                        Console.WriteLine($"Dive({n})");
                        if (n > 0)
                        {
                            // Call Dive for n - 1, one level deeper.
                        }
                    }

                    void Indent(int depth)
                    {
                        for (int i = 0; i < depth; i++)
                        {
                            Console.Write("  ");
                        }
                    }
                    """,
                ExpectedOutput = "Dive(3)\n  Dive(2)\n    Dive(1)\n      Dive(0)",
                MustContain = ["Dive(n - 1, depth + 1);"],
                Hint = "Both arguments change: n gets smaller and depth gets bigger.",
                Solution = """
                    Dive(3, 0);

                    void Dive(int n, int depth)
                    {
                        Indent(depth);
                        Console.WriteLine($"Dive({n})");
                        if (n > 0)
                        {
                            Dive(n - 1, depth + 1);
                        }
                    }

                    void Indent(int depth)
                    {
                        for (int i = 0; i < depth; i++)
                        {
                            Console.Write("  ");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Every frame keeps its own",
                Prompt = "Write `Charge` so that `Charge(3)` prints `Power 1: boosted 10`, `Power 2: boosted 20` and `Power 3: boosted 30`. When `power` is 0, it stops. Otherwise it works out `int boosted = power * 10;` first, then calls `Charge(power - 1)`, then prints its line. Each frame keeps its own `boosted` while the deeper calls run.",
                StarterCode = """
                    Charge(3);

                    void Charge(int power)
                    {
                        // Stop at 0. Otherwise: work out boosted, recurse, then print.
                    }
                    """,
                ExpectedOutput = "Power 1: boosted 10\nPower 2: boosted 20\nPower 3: boosted 30",
                MustContain = ["int boosted = power * 10;", "Charge(power - 1);"],
                MustNotContain = ["for (", "while ("],
                Hint = "boosted is declared before the recursive call and printed after it. The deeper calls have boosted variables of their own, so they can't disturb it.",
                Solution = """
                    Charge(3);

                    void Charge(int power)
                    {
                        if (power == 0)
                        {
                            return;
                        }
                        int boosted = power * 10;
                        Charge(power - 1);
                        Console.WriteLine($"Power {power}: boosted {boosted}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "How deep, how many?",
                Prompt = "Measure `Routes(2, 3)`. Add one to `calls` and to `depth` when a call starts, update `deepest` with `Math.Max`, and take one off `depth` just before the call returns. With two `return`s, it's easiest to work out the answer into a variable first, so there's only one. The program should print `Routes: 10` and `Calls: 19, deepest stack: 5`.",
                StarterCode = """
                    int calls = 0;
                    int depth = 0;
                    int deepest = 0;
                    Console.WriteLine($"Routes: {Routes(2, 3)}");
                    Console.WriteLine($"Calls: {calls}, deepest stack: {deepest}");

                    int Routes(int east, int south)
                    {
                        // Count this call, and track the depth on the way in and out.
                        if (east == 0 || south == 0)
                        {
                            return 1;
                        }
                        return Routes(east - 1, south) + Routes(east, south - 1);
                    }
                    """,
                ExpectedOutput = "Routes: 10\nCalls: 19, deepest stack: 5",
                MustContain = ["depth--", "Math.Max("],
                Hint = "Start the method with calls++, depth++ and deepest = Math.Max(deepest, depth). Store the answer in result with the conditional operator, then depth-- and return result.",
                Solution = """
                    int calls = 0;
                    int depth = 0;
                    int deepest = 0;
                    Console.WriteLine($"Routes: {Routes(2, 3)}");
                    Console.WriteLine($"Calls: {calls}, deepest stack: {deepest}");

                    int Routes(int east, int south)
                    {
                        calls++;
                        depth++;
                        deepest = Math.Max(deepest, depth);
                        int result = east == 0 || south == 0 ? 1 : Routes(east - 1, south) + Routes(east, south - 1);
                        depth--;
                        return result;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Who's still waiting?",
                Prompt = """
                    Write `void Climb(int n, string waiting)`. Each call adds ` Climb(3)`, with its own `n` and a space in front, to the end of `waiting`, and passes the longer text down to `Climb(n - 1, ...)`. When that call comes back, it prints `Climb(3) finishes`. The base case, `n == 0`, prints `At the base. Still waiting:` followed by `waiting`. `Climb(3, "")` should print:

                    ```
                    At the base. Still waiting: Climb(3) Climb(2) Climb(1)
                    Climb(1) finishes
                    Climb(2) finishes
                    Climb(3) finishes
                    ```
                    """,
                StarterCode = """
                    Climb(3, "");

                    // Write Climb here.
                    """,
                ExpectedOutput = "At the base. Still waiting: Climb(3) Climb(2) Climb(1)\nClimb(1) finishes\nClimb(2) finishes\nClimb(3) finishes",
                MustContain = ["Climb(n - 1, "],
                MustNotContain = ["for (", "while (", "Climb(3) Climb(2)"],
                Hint = "The second argument of the recursive call is an interpolated string: waiting, then a space, then Climb and this call's n in brackets.",
                Solution = """
                    Climb(3, "");

                    void Climb(int n, string waiting)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine($"At the base. Still waiting:{waiting}");
                            return;
                        }
                        Climb(n - 1, $"{waiting} Climb({n})");
                        Console.WriteLine($"Climb({n}) finishes");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Trace Euclid",
                Prompt = """
                    Write `int Gcd(int a, int b, int depth)`, using Euclid's rule from lesson 1.10.1, so that it prints a trace of its own calls. Each call prints `Gcd(48, 36)` with its own numbers on the way in, and `= 12` with its own result on the way out, both indented by its depth. `Indent` is written. The program should print:

                    ```
                    Gcd(48, 36)
                      Gcd(36, 12)
                        Gcd(12, 0)
                        = 12
                      = 12
                    = 12
                    --
                    Gcd(17, 5)
                      Gcd(5, 2)
                        Gcd(2, 1)
                          Gcd(1, 0)
                          = 1
                        = 1
                      = 1
                    = 1
                    ```
                    """,
                StarterCode = """
                    Gcd(48, 36, 0);
                    Console.WriteLine("--");
                    Gcd(17, 5, 0);

                    void Indent(int depth)
                    {
                        for (int i = 0; i < depth; i++)
                        {
                            Console.Write("  ");
                        }
                    }

                    // Write Gcd here.
                    """,
                ExpectedOutput = "Gcd(48, 36)\n  Gcd(36, 12)\n    Gcd(12, 0)\n    = 12\n  = 12\n= 12\n--\nGcd(17, 5)\n  Gcd(5, 2)\n    Gcd(2, 1)\n      Gcd(1, 0)\n      = 1\n    = 1\n  = 1\n= 1",
                MustContain = ["Gcd(b, a % b, depth + 1)"],
                MustNotContain = ["Gcd(36, 12)", "= 12\""],
                Hint = "Print the way-in line first. Work out result with the conditional operator: a when b is 0, otherwise the recursive call one level deeper. Then print the way-out line and return result.",
                Solution = """
                    Gcd(48, 36, 0);
                    Console.WriteLine("--");
                    Gcd(17, 5, 0);

                    void Indent(int depth)
                    {
                        for (int i = 0; i < depth; i++)
                        {
                            Console.Write("  ");
                        }
                    }

                    int Gcd(int a, int b, int depth)
                    {
                        Indent(depth);
                        Console.WriteLine($"Gcd({a}, {b})");
                        int result = b == 0 ? a : Gcd(b, a % b, depth + 1);
                        Indent(depth);
                        Console.WriteLine($"= {result}");
                        return result;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.3.d1",
                Prompt = "Should print `Deepest: 4`: during `Dig(3)`, four frames of `Dig` are on the stack at once, and `Dig(2)` only needs three. It prints `Deepest: 7`.",
                BrokenCode = """
                    int depth = 0;
                    int deepest = 0;
                    Dig(3);
                    Dig(2);
                    Console.WriteLine($"Deepest: {deepest}");

                    void Dig(int n)
                    {
                        depth++;
                        deepest = Math.Max(deepest, depth);
                        if (n > 0)
                        {
                            Dig(n - 1);
                        }
                    }
                    """,
                ExpectedOutput = "Deepest: 4",
                Hint = "depth should count the frames on the stack right now. A frame comes off when its call returns, so does depth ever go back down?",
                Solution = """
                    int depth = 0;
                    int deepest = 0;
                    Dig(3);
                    Dig(2);
                    Console.WriteLine($"Deepest: {deepest}");

                    void Dig(int n)
                    {
                        depth++;
                        deepest = Math.Max(deepest, depth);
                        if (n > 0)
                        {
                            Dig(n - 1);
                        }
                        depth--;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.3.d2",
                Prompt = "Should print each quest indented by how deep it is, two spaces per level, starting with `Quest 1 begins` at the left edge and `  Quest 2 begins` under it. Every line comes out at the left edge instead.",
                BrokenCode = """
                    Quest(1, 0);

                    void Quest(int step, int depth)
                    {
                        Indent(depth);
                        Console.WriteLine($"Quest {step} begins");
                        if (step < 3)
                        {
                            Quest(step + 1, depth);
                        }
                        Indent(depth);
                        Console.WriteLine($"Quest {step} done");
                    }

                    void Indent(int depth)
                    {
                        for (int i = 0; i < depth; i++)
                        {
                            Console.Write("  ");
                        }
                    }
                    """,
                ExpectedOutput = "Quest 1 begins\n  Quest 2 begins\n    Quest 3 begins\n    Quest 3 done\n  Quest 2 done\nQuest 1 done",
                Hint = "Each deeper call should know it's one level further down. What does the recursive call pass as its depth?",
                Solution = """
                    Quest(1, 0);

                    void Quest(int step, int depth)
                    {
                        Indent(depth);
                        Console.WriteLine($"Quest {step} begins");
                        if (step < 3)
                        {
                            Quest(step + 1, depth + 1);
                        }
                        Indent(depth);
                        Console.WriteLine($"Quest {step} done");
                    }

                    void Indent(int depth)
                    {
                        for (int i = 0; i < depth; i++)
                        {
                            Console.Write("  ");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a stack frame hold?",
                null,
                ["One call's parameters, its local variables and where to return to", "The whole program's code", "Only the method's return value", "Every variable in the program"],
                0,
                "Each call that hasn't finished has a frame of its own on the call stack."),
            new QuizQuestion(
                "The call stack is LIFO. What does that mean for recursion?",
                null,
                ["The most recent call finishes first, then the one that called it", "The first call finishes first", "Calls finish in any order", "All the calls finish at the same moment"],
                0,
                "Last in, first out: the base case finishes first, and the first call finishes last."),
            new QuizQuestion(
                "SumTo(3) calls SumTo(2), and so on down to SumTo(0). When SumTo(0) returns, what happens next?",
                null,
                ["SumTo(1) carries on from where it paused", "The program ends", "SumTo(3) carries on", "SumTo(0) is called again"],
                0,
                "SumTo(1)'s frame is now on top, so it continues with the value SumTo(0) returned."),
            new QuizQuestion(
                "Routes(3, 3) makes 39 calls. Why is the stack never more than 6 frames deep?",
                null,
                ["Each branch finishes and leaves the stack before the next starts, so only the current chain of calls is ever on it", "The runtime deletes frames it doesn't need", "Only 6 of the calls are real", "The stack can only hold 6 frames"],
                0,
                "Depth counts unfinished calls, not total calls."),
            new QuizQuestion(
                "Where will you see the call stack when a program crashes?",
                null,
                ["In the stack trace, which lists the frames, newest first", "In the program's last line of output", "Nowhere: it's hidden", "In a file the runtime saves next to the program"],
                0,
                "Lesson 4.1.9 shows how to read one."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.3.c1", "What is the call stack?", "The pile of stack frames for calls that haven't finished. Each call puts a frame on top, and each return takes it off."),
            new RecapCard("1.10.3.c2", "What does LIFO mean?", "Last in, first out: the newest call is always the one that finishes first."),
            new RecapCard("1.10.3.c3", "Winding and unwinding?", "Winding is the calls going deeper, adding frames. Unwinding is them returning, removing frames in reverse order."),
            new RecapCard("1.10.3.c4", "Depth vs total calls?", "Depth is how many frames are on the stack at once. A branching recursion can make many calls and still stay shallow."),
        ],
    };

    private static LessonContent StackOverflow() => new()
    {
        LessonId = "1.10.4",
        Concept = """
            The call stack isn't endless. Its size is fixed when the thread starts, and every call that hasn't finished yet holds a frame on it. If calls keep piling up, the stack runs out of room. That's a **stack overflow**, and in .NET it's fatal: the runtime ends the program on the spot. No error handling can catch it (unit 4.1 covers the errors that can be caught), and no more of your code runs. Your program runs inside Sharpen, so an overflow can close the app itself.

            Remember the hero from lesson 1.10.3, who puts one favour aside to help with another. If every favour leads to another, she never finishes any of them. The pile of half-done favours grows, until she can't carry a single note more.

            **Why it happens.** Almost always, some input never reaches a base case:

            1. **No base case at all.** The method always calls itself.
            2. **A base case that gets stepped over.** `Countdown(n - 2)` with `if (n == 0)` works from 4 (4, 2, 0), but not from 5 (5, 3, 1, -1 and on forever).
            3. **A step in the wrong direction.** Climbing to `floor - 1` towards a top floor that's above you.
            4. **A step that changes nothing.** `Countdown(n--)` passes the same `n` every time (lesson 1.10.2).
            5. **A method calling itself by mistake.** An overload meant to forward to another overload (lesson 1.9.6), but whose arguments match itself: `public static int Damage(int attack) => Damage(attack);` calls the same method forever. Unit 2.2 shows the same trap in a property.

            Even correct recursion overflows if it goes **too deep**. `SumTo(10)` needs 11 frames, but `SumTo(1000000)` would need a million and one, far more than a thread's stack has room for. When the depth grows with the size of the input, and the input can be big, use a loop instead (lesson 1.10.5).

            **How to prevent it:**

            - **Make sure every input reaches a base case.** Check 0, 1, negatives and empty inputs, as in lesson 1.10.2. Use `<=` or `>=` in a base case, so nothing can step over it.
            - **Make every step a real step** towards the base case, and pass `n - 1`, never `n--`.
            - **Add a depth limit** when you can't be sure. Pass a `depth` parameter, add 1 on each call, and stop with a clear result when it reaches a maximum. Real programs do this: a JSON reader (unit 4.8) handed a file nested a million levels deep must refuse it rather than crash, and .NET's `System.Text.Json` refuses to go more than 64 levels deep unless you change its `MaxDepth` setting.
            - **Keep the depth small,** or use a loop.

            **Don't run one to see what happens.** You don't need to see an overflow to understand it, and running one ends your program. Every program in this lesson stops itself first, with a depth limit or with a base case that every input reaches.

            **Common errors:**

            - There's no compiler error for endless recursion: the compiler can't tell (lesson 1.10.2). The only warning you get is the crash.
            - A method that's meant to call an overload but calls itself. Read forwarding calls carefully: do the arguments really match the other overload?
            """,
        UnderTheHood = """
            **How the runtime notices.** Just past the end of each thread's stack, the operating system puts a **guard page**: memory that causes a fault when it's touched. When a deep recursion pushes the stack pointer into it, the processor raises the fault, and the runtime knows the stack is gone.

            **Why it can't be caught.** Handling an error means running more code, and running code needs stack space, which is exactly what has run out. A program in that state can't be trusted to carry on safely, so since .NET Framework 2.0 the runtime simply ends the process. The type `StackOverflowException` still exists, but your code will never catch one.

            **How deep is too deep?** It depends on the size of the stack and the size of each frame, so there's no single number. A method with more locals uses more stack per call, a debug build uses more than an optimised one, and different platforms give threads different stack sizes. A recursion that's fine 10,000 levels deep on one machine might overflow on another. That's another reason to keep depth modest, or to limit it.

            **Checking before going deeper.** Code that really must recurse to unknown depths, such as a compiler working through deeply nested code, can call `RuntimeHelpers.EnsureSufficientExecutionStack()`, from `System.Runtime.CompilerServices`. If the stack is close to running out, it throws an `InsufficientExecutionStackException`: an ordinary error that can be caught, while there's still room to handle it.

            **Tail calls.** When the recursive call is the very last thing a method does, as in `return Gcd(b, a % b);`, some languages reuse the current frame instead of adding a new one, so the stack never grows. The .NET runtime can sometimes do this in optimised code, but C# doesn't promise it, so don't rely on it.
            """,
        Examples =
        [
            new WorkedExample(
                "A safety net catches a stepped-over base case",
                """
                Countdown(5, 0);

                void Countdown(int n, int depth)
                {
                    if (depth == 8)
                    {
                        Console.WriteLine("Stopped at depth 8. Is the base case reachable?");
                        return;
                    }
                    if (n == 0)
                    {
                        Console.WriteLine("Go!");
                        return;
                    }
                    Console.Write($"{n} ");
                    Countdown(n - 2, depth + 1);
                }
                """,
                """
                This countdown goes down in twos, and its base case is `n == 0`. From 5, it goes 5, 3, 1, -1, -3: it steps right over 0.

                Without the first `if`, it would keep going until the stack overflowed. With it, every call passes `depth + 1`, and the ninth call, at depth 8, stops and says so. It prints `5 3 1 -1 -3 -5 -7 -9 Stopped at depth 8. Is the base case reachable?`

                The depth limit didn't fix the bug, but it turned a crash into a clear message about where to look. Try `Countdown(4, 0)`: 4, 2, 0 lands on the base case, so it prints `4 2 Go!`.
                """),
            new WorkedExample(
                "A base case nothing can step over",
                """
                Countdown(5);
                Countdown(4);
                Countdown(-3);

                void Countdown(int n)
                {
                    if (n <= 0)
                    {
                        Console.WriteLine("Go!");
                        return;
                    }
                    Console.Write($"{n} ");
                    Countdown(n - 2);
                }
                """,
                """
                The fix is one character: `<=` instead of `==`.

                - From 5, the countdown goes 5, 3, 1, then -1 is 0 or less, so it prints `5 3 1 Go!`.
                - From 4, it lands on 0 exactly: `4 2 Go!`.
                - From -3, it's already 0 or less: just `Go!`.

                Every whole number either lands on 0 or jumps past it, and `<=` catches both. When a base case is a boundary, make it the whole region beyond the boundary, not a single point on it.
                """),
            new WorkedExample(
                "Forwarding without calling yourself",
                """
                Console.WriteLine(Combat.Damage(20, 6));
                Console.WriteLine(Combat.Damage(20));

                static class Combat
                {
                    public static int Damage(int attack, int armour) => Math.Max(attack - armour, 1);

                    public static int Damage(int attack) => Damage(attack, 0);
                }
                """,
                """
                The one-argument overload forwards to the two-argument one, with no armour (lesson 1.9.6).

                - `Damage(20, 6)` runs the full overload: 14.
                - `Damage(20)` forwards to `Damage(20, 0)`: 20.

                The danger is in the forwarding line. Written as `Damage(attack)`, with the 0 forgotten, overload resolution picks the overload that takes one int, which is the method itself. It would call itself forever and overflow. The compiler can't warn you, so read forwarding calls carefully and count the arguments.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                void Countdown(int n)
                {
                    if (n == 0)
                    {
                        return;
                    }
                    Countdown(n - 2);
                }
                """,
                "Which call overflows the stack?",
                ["Countdown(5): it goes 5, 3, 1, -1 and never lands on 0", "Countdown(4)", "Both of them", "Neither: the compiler stops it"],
                0,
                "Steps of 2 from an even number land on 0. From an odd number, they jump over it. A base case of n <= 0 would catch both."),
            new PredictQuestion(
                """
                Countdown(3);

                void Countdown(int n)
                {
                    if (n == 0)
                    {
                        return;
                    }
                    Console.WriteLine(n);
                    Countdown(n--);
                }
                """,
                "What happens?",
                ["It prints 3 over and over until the stack overflows", "It prints 3, 2 and 1", "It prints 3 once", "Error: -- isn't allowed in an argument"],
                0,
                "n-- hands over n's old value, so every call gets 3 and none gets closer to 0."),
            new PredictQuestion(
                """
                Console.WriteLine(Shop.Price(10));

                static class Shop
                {
                    public static int Price(int cost, int count) => cost * count;

                    public static int Price(int cost) => Price(cost);
                }
                """,
                "What happens?",
                ["The one-argument Price calls itself forever, and the stack overflows", "It prints 10", "It prints 0", "Error CS0121, because the call is ambiguous"],
                0,
                "Price(cost) has one argument, so it picks the one-argument overload: itself. It should be Price(cost, 1)."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Never step over it",
                Prompt = "Write `Countdown` so it counts down in twos and stops for any start. When `n` is 0 or less, it prints `Go!` and stops. Otherwise it writes `n` and a space, and counts down from `n - 2`. The program should print `6 4 2 Go!` and `5 3 1 Go!`.",
                StarterCode = """
                    Countdown(6);
                    Countdown(5);

                    void Countdown(int n)
                    {
                        // Count down by twos. Stop with Go! at 0 or below.
                    }
                    """,
                ExpectedOutput = "6 4 2 Go!\n5 3 1 Go!",
                MustContain = ["n <= 0", "Countdown(n - 2);"],
                MustNotContain = ["for (", "while ("],
                Hint = "Use Console.Write for the numbers, so they stay on one line, and Console.WriteLine for Go!, which ends the line.",
                Solution = """
                    Countdown(6);
                    Countdown(5);

                    void Countdown(int n)
                    {
                        if (n <= 0)
                        {
                            Console.WriteLine("Go!");
                            return;
                        }
                        Console.Write($"{n} ");
                        Countdown(n - 2);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A real step",
                Prompt = "Add the recursive call, so `Countdown(3)` prints 3, 2 and 1, then `Charge!`. Pass a smaller number with `n - 1`. Don't use `--` in the argument: it would pass the same number every time.",
                StarterCode = """
                    Countdown(3);

                    void Countdown(int n)
                    {
                        if (n <= 0)
                        {
                            Console.WriteLine("Charge!");
                            return;
                        }
                        Console.WriteLine(n);
                        // Call Countdown with a smaller number here.
                    }
                    """,
                ExpectedOutput = "3\n2\n1\nCharge!",
                MustContain = ["Countdown(n - 1);"],
                MustNotContain = ["n--", "--n"],
                Hint = "n - 1 works out a new, smaller value and passes that. n itself doesn't need to change.",
                Solution = """
                    Countdown(3);

                    void Countdown(int n)
                    {
                        if (n <= 0)
                        {
                            Console.WriteLine("Charge!");
                            return;
                        }
                        Console.WriteLine(n);
                        Countdown(n - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Dive with a limit",
                Prompt = "The sea cave has no bottom, so the only way to stop is a depth limit. Write `void Dive(int depth)`. Its base case is `depth > 4`: it prints `Too deep. Swim back up!` and stops. Otherwise it prints `Depth 1` with the real depth and dives to `depth + 1`. `Dive(1)` should print `Depth 1` to `Depth 4`, then the warning.",
                StarterCode = """
                    Dive(1);

                    void Dive(int depth)
                    {
                        // Write the base case first: deeper than 4, print the warning and stop.
                    }
                    """,
                ExpectedOutput = "Depth 1\nDepth 2\nDepth 3\nDepth 4\nToo deep. Swim back up!",
                MustContain = ["depth > 4", "Dive(depth + 1);"],
                MustNotContain = ["for (", "while ("],
                Hint = "The base case is a guard clause at the top. With >, a depth that somehow skipped 5 would still be caught.",
                Solution = """
                    Dive(1);

                    void Dive(int depth)
                    {
                        if (depth > 4)
                        {
                            Console.WriteLine("Too deep. Swim back up!");
                            return;
                        }
                        Console.WriteLine($"Depth {depth}");
                        Dive(depth + 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Will it end?",
                Prompt = "Read each recursive method described in the comments. For each, print `ends` if the call shown reaches a base case, or `overflows` if it never does. Don't write the methods: just print five words, one per line, in order.",
                StarterCode = """
                    // 1. Countdown(5), with: if (n <= 0) return; Countdown(n - 1);
                    // 2. Countdown(5), with: if (n == 0) return; Countdown(n - 2);
                    // 3. Climb(1), with: if (floor >= 10) return; Climb(floor + 3);
                    // 4. Halve(64), with: if (gold == 0) return; Halve(gold / 2);
                    // 5. Shrink(4), with: if (size == 0) return; Shrink(size--);

                    Console.WriteLine("?");
                    """,
                ExpectedOutput = "ends\noverflows\nends\nends\noverflows",
                Hint = "Write out the values each one passes: 5, 3, 1... and 1, 4, 7... and 64, 32... For number 5, remember what value size-- hands over.",
                Solution = """
                    // 1. Countdown(5), with: if (n <= 0) return; Countdown(n - 1);
                    // 2. Countdown(5), with: if (n == 0) return; Countdown(n - 2);
                    // 3. Climb(1), with: if (floor >= 10) return; Climb(floor + 3);
                    // 4. Halve(64), with: if (gold == 0) return; Halve(gold / 2);
                    // 5. Shrink(4), with: if (size == 0) return; Shrink(size--);

                    Console.WriteLine("ends");
                    Console.WriteLine("overflows");
                    Console.WriteLine("ends");
                    Console.WriteLine("ends");
                    Console.WriteLine("overflows");
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Forward, don't loop",
                Prompt = "Add an overload `public static int Damage(int attack)` to `Combat`. It forwards to the two-argument `Damage` with an armour of 0. Be careful: `Damage(attack)` inside it would call itself forever. The program should print `14` and `20`.",
                StarterCode = """
                    Console.WriteLine(Combat.Damage(20, 6));
                    Console.WriteLine(Combat.Damage(20));

                    static class Combat
                    {
                        public static int Damage(int attack, int armour) => Math.Max(attack - armour, 1);

                        // Add Damage(int attack) here.
                    }
                    """,
                ExpectedOutput = "14\n20",
                MustContain = ["public static int Damage(int attack)", "Damage(attack, 0)"],
                Hint = "Count the arguments in the forwarding call: two arguments pick the two-parameter overload.",
                Solution = """
                    Console.WriteLine(Combat.Damage(20, 6));
                    Console.WriteLine(Combat.Damage(20));

                    static class Combat
                    {
                        public static int Damage(int attack, int armour) => Math.Max(attack - armour, 1);

                        public static int Damage(int attack) => Damage(attack, 0);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From either side",
                Prompt = "Write `ToZero` so every whole number reaches the base case, `n == 0`. Positive numbers step down by 1, and negative numbers step up by 1. Each call writes `n` and a space; the base case prints `0` with `WriteLine`. The program should print `3 2 1 0`, `-2 -1 0` and `0`.",
                StarterCode = """
                    ToZero(3);
                    ToZero(-2);
                    ToZero(0);

                    void ToZero(int n)
                    {
                        // Print n, then take one step towards 0. Stop after printing 0.
                    }
                    """,
                ExpectedOutput = "3 2 1 0\n-2 -1 0\n0",
                MustContain = ["n + 1", "n - 1"],
                MustNotContain = ["for (", "while ("],
                Hint = "The conditional operator can choose the next value: n > 0 ? n - 1 : n + 1. Either way, the step is towards 0.",
                Solution = """
                    ToZero(3);
                    ToZero(-2);
                    ToZero(0);

                    void ToZero(int n)
                    {
                        if (n == 0)
                        {
                            Console.WriteLine("0");
                            return;
                        }
                        Console.Write($"{n} ");
                        ToZero(n > 0 ? n - 1 : n + 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Give up gracefully",
                Prompt = "The tower's stairs only go up. Write `int FindTreasure(int floor, int treasureFloor, int depth)`. It returns `floor` when that's the treasure's floor. As a safety net, when `depth` reaches 10 it gives up and returns -1. Otherwise it climbs to `floor + 1` with `depth + 1`. Check for the treasure first. The treasure below you can never be found by climbing, and without the net, that search would never end.",
                StarterCode = """
                    Report(FindTreasure(1, 4, 0));
                    Report(FindTreasure(1, 30, 0));
                    Report(FindTreasure(5, 2, 0));

                    void Report(int floor) => Console.WriteLine(floor == -1 ? "Gave up after 10 floors." : $"Treasure on floor {floor}!");

                    // Write FindTreasure here.
                    """,
                ExpectedOutput = "Treasure on floor 4!\nGave up after 10 floors.\nGave up after 10 floors.",
                MustContain = ["FindTreasure(floor + 1, treasureFloor, depth + 1)", "return -1;"],
                MustNotContain = ["for (", "while ("],
                Hint = "Two base cases, each a guard clause with its own return, then the recursive call. The depth limit is what makes the third search stop.",
                Solution = """
                    Report(FindTreasure(1, 4, 0));
                    Report(FindTreasure(1, 30, 0));
                    Report(FindTreasure(5, 2, 0));

                    void Report(int floor) => Console.WriteLine(floor == -1 ? "Gave up after 10 floors." : $"Treasure on floor {floor}!");

                    int FindTreasure(int floor, int treasureFloor, int depth)
                    {
                        if (floor == treasureFloor)
                        {
                            return floor;
                        }
                        if (depth == 10)
                        {
                            return -1;
                        }
                        return FindTreasure(floor + 1, treasureFloor, depth + 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The portal maze",
                Prompt = """
                    A maze of portals sends you from room `n` to room `n / 2` when `n` is even, or to room `3 * n + 1` when it's odd. Room 1 is the exit. Nobody has ever proved that every room leads to the exit: mathematicians call this the **Collatz conjecture**, and it's still unsolved. So you'll need a safety net.

                    Write `int Jumps(int room, int depth)`, the number of jumps from `room` to the exit, or -1 if it would take more than 20. In room 1, the answer is `depth`, the jumps made so far. When `depth` reaches 20, give up with -1. Otherwise, jump to the next room with `depth + 1`. The program should print:

                    ```
                    Room 1: 0 jumps
                    Room 6: 8 jumps
                    Room 7: 16 jumps
                    Room 27: lost in the maze
                    ```
                    """,
                StarterCode = """
                    Report(1);
                    Report(6);
                    Report(7);
                    Report(27);

                    void Report(int room)
                    {
                        int jumps = Jumps(room, 0);
                        Console.WriteLine(jumps == -1 ? $"Room {room}: lost in the maze" : $"Room {room}: {jumps} jumps");
                    }

                    // Write Jumps here.
                    """,
                ExpectedOutput = "Room 1: 0 jumps\nRoom 6: 8 jumps\nRoom 7: 16 jumps\nRoom 27: lost in the maze",
                MustContain = ["depth + 1", "return -1;"],
                MustNotContain = ["for (", "while ("],
                Hint = "Check for the exit first, then the depth limit. Work out the next room with the conditional operator and room % 2 == 0, then return the jumps from there.",
                Solution = """
                    Report(1);
                    Report(6);
                    Report(7);
                    Report(27);

                    void Report(int room)
                    {
                        int jumps = Jumps(room, 0);
                        Console.WriteLine(jumps == -1 ? $"Room {room}: lost in the maze" : $"Room {room}: {jumps} jumps");
                    }

                    int Jumps(int room, int depth)
                    {
                        if (room == 1)
                        {
                            return depth;
                        }
                        if (depth == 20)
                        {
                            return -1;
                        }
                        int next = room % 2 == 0 ? room / 2 : 3 * room + 1;
                        return Jumps(next, depth + 1);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.4.d1",
                Prompt = "Should print `7 5 3 1 Go!`. The safety net fires instead: it prints `7 5 3 1 -1 -3 -5 -7 -9 -11 Stopped at depth 10.`",
                BrokenCode = """
                    Countdown(7, 0);

                    void Countdown(int n, int depth)
                    {
                        if (depth == 10)
                        {
                            Console.WriteLine("Stopped at depth 10.");
                            return;
                        }
                        if (n == 0)
                        {
                            Console.WriteLine("Go!");
                            return;
                        }
                        Console.Write($"{n} ");
                        Countdown(n - 2, depth + 1);
                    }
                    """,
                ExpectedOutput = "7 5 3 1 Go!",
                Hint = "Steps of 2 from 7 never land on 0 exactly. Make the base case cover everything at or below 0.",
                Solution = """
                    Countdown(7, 0);

                    void Countdown(int n, int depth)
                    {
                        if (depth == 10)
                        {
                            Console.WriteLine("Stopped at depth 10.");
                            return;
                        }
                        if (n <= 0)
                        {
                            Console.WriteLine("Go!");
                            return;
                        }
                        Console.Write($"{n} ");
                        Countdown(n - 2, depth + 1);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.4.d2",
                Prompt = "Should climb from floor 1 to the top, printing `Floor 1`, `Floor 2`, `Floor 3`, then `Floor 4: the top!` Instead it goes down through `Floor 0` and `Floor -1` until the safety net prints `Lost on the stairs.`",
                BrokenCode = """
                    Climb(1, 4, 0);

                    void Climb(int floor, int top, int depth)
                    {
                        if (depth == 10)
                        {
                            Console.WriteLine("Lost on the stairs.");
                            return;
                        }
                        if (floor == top)
                        {
                            Console.WriteLine($"Floor {floor}: the top!");
                            return;
                        }
                        Console.WriteLine($"Floor {floor}");
                        Climb(floor - 1, top, depth + 1);
                    }
                    """,
                ExpectedOutput = "Floor 1\nFloor 2\nFloor 3\nFloor 4: the top!",
                Hint = "Every call has to move towards the base case. Is the top above or below floor 1?",
                Solution = """
                    Climb(1, 4, 0);

                    void Climb(int floor, int top, int depth)
                    {
                        if (depth == 10)
                        {
                            Console.WriteLine("Lost on the stairs.");
                            return;
                        }
                        if (floor == top)
                        {
                            Console.WriteLine($"Floor {floor}: the top!");
                            return;
                        }
                        Console.WriteLine($"Floor {floor}");
                        Climb(floor + 1, top, depth + 1);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a stack overflow?",
                null,
                ["The call stack running out of room because too many calls haven't finished", "A number too big for its type", "A loop that never ends", "Too many variables in one method"],
                0,
                "Every unfinished call holds a frame, and the stack has a fixed size."),
            new QuizQuestion(
                "What can catch a stack overflow in .NET?",
                null,
                ["Nothing: the runtime ends the process", "A try and catch around the call", "An if in the base case", "The compiler, before the program runs"],
                0,
                "There's no stack left to run error-handling code on, so the runtime stops the program at once."),
            new QuizQuestion(
                "What's the most common cause of a stack overflow?",
                null,
                ["An input that never reaches a base case", "A method with too many parameters", "Returning a value from a recursive method", "Calling a method from inside a loop"],
                0,
                "No base case, a step over it, a step the wrong way, or a step that changes nothing."),
            new QuizQuestion(
                "How does a depth limit help?",
                null,
                ["It stops the recursion with a clear result before the stack runs out, even if a base case is never reached", "It makes each frame smaller", "It makes the stack bigger", "It turns the recursion into a loop"],
                0,
                "Pass depth + 1 to each call, and stop when it reaches the limit."),
            new QuizQuestion(
                "Why might a correct recursive method still overflow?",
                null,
                ["Its depth grows with the input, and a big enough input needs more frames than the stack can hold", "Correct methods can never overflow", "Because it returns a value", "Because its base case comes first"],
                0,
                "When the input can be large, a loop is safer (lesson 1.10.5)."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.4.c1", "What is a stack overflow?", "The call stack running out of room. In .NET, the runtime ends the program at once, and it can't be caught."),
            new RecapCard("1.10.4.c2", "How does a base case get missed?", "There isn't one, a step jumps over it, a step goes the wrong way, a step changes nothing (n--), or a method calls itself by mistake."),
            new RecapCard("1.10.4.c3", "How do you guard recursion?", "Base cases with <= or >=, a real step towards them on every call, and a depth limit when you can't be sure."),
            new RecapCard("1.10.4.c4", "When should you avoid recursion?", "When its depth grows with an input that can be large. Use a loop instead (lesson 1.10.5)."),
        ],
    };

    private static LessonContent RecursionVsLoops() => new()
    {
        LessonId = "1.10.5",
        Concept = """
            Lesson 1.10.1 promised that anything a loop can do, recursion can do, and the other way round. So which should you use? This lesson puts them side by side, shows you how to turn one into the other, and gives you a rule for choosing.

            Here's the total of 1 to `n`, both ways:

            ```
            int SumTo(int n) => n <= 0 ? 0 : n + SumTo(n - 1);

            int SumToLoop(int n)
            {
                int total = 0;
                while (n > 0)
                {
                    total += n;
                    n--;
                }
                return total;
            }
            ```

            Both give 10 for 4. The recursive one reads like the definition. The loop keeps a running total in one variable and needs no extra frames at all.

            Think of counting the gold in a long row of chests. You can walk along the row keeping one tally in your head: that's a loop. Or you can count the first chest and ask a helper to count the rest, who does the same, and so on: that's recursion, and it needs one helper waiting for every chest. For a row, the tally is simpler. But if chests can hold smaller chests, which hold smaller chests still, a single tally gets awkward: you'd have to remember which chests you've opened and where you were in each one. Helpers handle that naturally. Each deals with one chest and hands its inner chests to new helpers.

            **Turning recursion into a loop.** When a method calls itself once, it converts in three steps. Compare the two versions of `SumTo` above:

            1. **An accumulator starts with the base case's answer.** An **accumulator** is a variable that builds up the answer. The total of no numbers is 0, so `total` starts at 0.
            2. **The loop runs until the base case.** The recursion stopped at `n <= 0`, so the loop runs while `n > 0`.
            3. **Each pass does the combine step and makes the input smaller.** `total += n` is the recursion's `n + ...`, and `n--` is its `n - 1`.

            A parameter is the method's own copy (lesson 1.9.3), so counting `n` down inside the loop doesn't affect the caller.

            **Carrying the answer down.** Recursion can use an accumulator too, by passing the answer so far as a parameter:

            ```
            int SumTo(int n, int total) => n <= 0 ? total : SumTo(n - 1, total + n);
            ```

            Call it as `SumTo(4, 0)`. Each call adds its own `n` before calling, so the base case already holds the finished answer, and nothing happens on the way back up. When the recursive call is the very last thing a method does, it's a **tail call**, and the method is a loop in disguise: its parameters are the loop's variables. C# doesn't promise to turn it into a loop for you (lesson 1.10.4), so when you see this shape in C#, a loop is usually the better choice.

            **Which to choose?**

            - **Use a loop for work in a straight line:** counting, summing, walking along a string, repeating until something happens. Recursion would go one level deeper for every step, and a big input could overflow the stack. A loop doesn't get deeper.
            - **Use recursion when the problem branches or nests:** routes that split east and south, folders inside folders, quests with sub-quests that have sub-quests. The depth is only as deep as the nesting, which is usually small, and a loop would need you to keep your own list of where you've been.

            A rule of thumb: one smaller problem at each step, use a loop. Several smaller problems, or data nested inside itself, use recursion.

            **What about speed?** A loop just updates its variables. A recursive call also sets up a frame and returns from it. For small inputs, the difference is far too small to notice, so choose whichever is clearer. For big inputs, the loop wins, and it can't overflow the stack.

            **Common errors:**

            - **CS0165**: use of unassigned local variable. You declared the accumulator, `int total;`, without giving it a starting value.
            - An accumulator that starts at the wrong value, so every answer is wrong by the same amount. It's the loop version of a base case with the wrong answer (lesson 1.10.2).
            - A loop that stops one step too early or too late. The recursion's base case tells you exactly where to stop.
            """,
        UnderTheHood = """
            **What each compiles to.** A loop compiles to a test and a jump backwards in the IL: the same method keeps running, in the same frame, and its variables often live in the processor's registers the whole time. A recursive call compiles to a `call` instruction, which saves a return address, sets up a new frame, and later returns and removes it. That's a small amount of work, but it happens on every step.

            **Inlining.** The JIT compiler often copies a small method's body straight into its caller, which is called **inlining**. It removes the cost of the call entirely, and it's one reason small methods are cheap. A method can't be copied into itself over and over, though, so recursive calls generally stay real calls.

            **Tail calls in .NET.** The IL has a `tail.` prefix that tells the runtime a call can reuse the current frame. F# uses it; the C# compiler doesn't emit it. The JIT can still turn some tail calls into jumps in optimised code, but nothing guarantees it, so in C# a tail-recursive method a million calls deep can still overflow.

            **Turning branching recursion into a loop.** A method that calls itself twice, like `Routes`, can't be converted with a single accumulator, because there's more than one piece of unfinished work at a time. The loop has to keep its own list of work still to do, called a **stack** of its own, and that's exactly what the call stack was doing for you. .NET's `Stack<T>` (lesson 3.3.2) lives on the heap, which can grow far bigger than a thread's call stack, so professional code that walks trees of unknown depth, such as a huge folder tree or a deeply nested save file, often does it that way. Lesson 14.3.8 writes depth-first search both ways.

            **Measure before you worry.** For everyday sizes, clarity matters far more than the cost of a call. When speed really matters, measure it (unit 13.4) rather than guessing.
            """,
        Examples =
        [
            new WorkedExample(
                "The same total, two ways",
                """
                Console.WriteLine(SumTo(4));
                Console.WriteLine(SumToLoop(4));

                int SumTo(int n) => n <= 0 ? 0 : n + SumTo(n - 1);

                int SumToLoop(int n)
                {
                    int total = 0;
                    while (n > 0)
                    {
                        total += n;
                        n--;
                    }
                    return total;
                }
                """,
                """
                Both lines print 10. Match up the parts:

                - **Base case's answer:** the recursion returns 0 for `n <= 0`, and the loop's `total` starts at 0.
                - **When to stop:** the recursion stops at `n <= 0`, and the loop runs while `n > 0`, which is the opposite.
                - **Combine:** the recursion adds `n` to the smaller answer, and the loop adds `n` to `total`.
                - **Make it smaller:** the recursion passes `n - 1`, and the loop does `n--`.

                The recursion adds the numbers on the way back up, as 0 + 1 + 2 + 3 + 4. The loop adds them on the way down, as 4 + 3 + 2 + 1. For addition the order doesn't matter. Try `SumToLoop(100)`: 5050.
                """),
            new WorkedExample(
                "Carrying the answer down",
                """
                Console.WriteLine(Loot(4, 0));
                Console.WriteLine(LootLoop(4));

                int Loot(int chests, int gold)
                {
                    if (chests <= 0)
                    {
                        return gold;
                    }
                    return Loot(chests - 1, gold + chests * 10);
                }

                int LootLoop(int chests)
                {
                    int gold = 0;
                    while (chests > 0)
                    {
                        gold += chests * 10;
                        chests--;
                    }
                    return gold;
                }
                """,
                """
                Chest number 4 holds 40 gold, chest 3 holds 30, and so on. `Loot` carries the gold found so far in its second parameter:

                1. `Loot(4, 0)` opens chest 4 and calls `Loot(3, 40)`.
                2. `Loot(3, 40)` calls `Loot(2, 70)`, which calls `Loot(1, 90)`, which calls `Loot(0, 100)`.
                3. `Loot(0, 100)` is the base case. It returns 100, and every call above it hands that straight back.

                The recursive call is the last thing `Loot` does, so it's a tail call, and the loop beside it is the same method in a different shape: `chests` and `gold` are the loop's variables. Both lines print 100.
                """),
            new WorkedExample(
                "A loop for the long road, recursion for the branching one",
                """
                Console.WriteLine($"Sum to a million: {SumTo(1_000_000):N0}");
                Console.WriteLine($"Routes through a 3 by 3 dungeon: {Routes(3, 3)}");

                long SumTo(int n)
                {
                    long total = 0;
                    for (int i = 1; i <= n; i++)
                    {
                        total += i;
                    }
                    return total;
                }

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
                Each problem gets the tool that fits it.

                - **Summing to a million** is a straight line. Recursion would need a million and one frames on the stack at once, and could overflow. The loop needs one frame, and its `long` total holds the answer, `500,000,500,000`.
                - **Counting routes** branches: every room's routes are the routes from two smaller problems. The recursion is four lines and is only 6 frames deep. A loop version would need a table of answers or its own list of unfinished work.

                It prints `Sum to a million: 500,000,500,000` and `Routes through a 3 by 3 dungeon: 20`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int damage = 40;
                int total = 0;
                while (damage > 0)
                {
                    total += damage;
                    damage /= 2;
                }
                Console.WriteLine(total);
                """,
                "This loop does the same job as EchoDamage from lesson 1.10.1. What does it print?",
                ["78", "40", "77", "80"],
                0,
                "40 + 20 + 10 + 5 + 2 + 1. Then damage is 0, the base case, so the loop stops."),
            new PredictQuestion(
                """
                Console.WriteLine(Sum(3, 10));

                int Sum(int n, int total) => n <= 0 ? total : Sum(n - 1, total + n);
                """,
                "What does this print?",
                ["16", "6", "10", "13"],
                0,
                "The accumulator starts at 10, and the calls add 3, 2 and 1 to it: Sum(2, 13), Sum(1, 15), Sum(0, 16)."),
            new PredictQuestion(
                """
                int total = 1;
                for (int n = 4; n > 0; n--)
                {
                    total += n;
                }
                Console.WriteLine(total);
                """,
                "This is meant to work out SumTo(4). What does it print?",
                ["11", "10", "24", "1"],
                0,
                "The accumulator started at 1, not at the base case's answer, 0. So the total is one too big."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Count down with a loop",
                Prompt = "Here's `Countdown` written with recursion. Rewrite its body with a `while` loop and no recursive call, so `Countdown(5)` still prints 5, 4, 3, 2 and 1 on separate lines, then `The gate opens!`",
                StarterCode = """
                    Countdown(5);

                    void Countdown(int n)
                    {
                        if (n <= 0)
                        {
                            Console.WriteLine("The gate opens!");
                            return;
                        }
                        Console.WriteLine(n);
                        Countdown(n - 1);
                    }
                    """,
                ExpectedOutput = "5\n4\n3\n2\n1\nThe gate opens!",
                MustContain = ["while ("],
                MustNotContain = ["Countdown(n - 1)"],
                Hint = "The base case, n <= 0, is where the loop stops, so loop while n > 0. Inside, print n and make it smaller. The message comes after the loop.",
                Solution = """
                    Countdown(5);

                    void Countdown(int n)
                    {
                        while (n > 0)
                        {
                            Console.WriteLine(n);
                            n--;
                        }
                        Console.WriteLine("The gate opens!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Sum with a for loop",
                Prompt = "Rewrite `SumTo` with a `for` loop instead of recursion. Start an accumulator at the base case's answer, 0, and add each number from 1 to `n`. The program should print `10` and `5050`.",
                StarterCode = """
                    Console.WriteLine(SumTo(4));
                    Console.WriteLine(SumTo(100));

                    int SumTo(int n) => n <= 0 ? 0 : n + SumTo(n - 1);
                    """,
                ExpectedOutput = "10\n5050",
                MustContain = ["for ("],
                MustNotContain = ["SumTo(n - 1)", "5050"],
                Hint = "The method needs a body with braces now: int total = 0;, then a for loop from 1 up to and including n, then return total;",
                Solution = """
                    Console.WriteLine(SumTo(4));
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
                Id = "1.10.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A rune's power, looped",
                Prompt = "`Power` adds up a rune's digits with recursion, as in lesson 1.10.1. Rewrite it with a `while` loop: while `rune` is above 0, add its last digit, `rune % 10`, to a total, then drop that digit with `rune /= 10`. The program should print the same three lines.",
                StarterCode = """
                    Console.WriteLine($"Rune 7 has power {Power(7)}");
                    Console.WriteLine($"Rune 1234 has power {Power(1234)}");
                    Console.WriteLine($"Rune 9081 has power {Power(9081)}");

                    int Power(int rune) => rune < 10 ? rune : rune % 10 + Power(rune / 10);
                    """,
                ExpectedOutput = "Rune 7 has power 7\nRune 1234 has power 10\nRune 9081 has power 18",
                MustContain = ["while (", "rune /= 10"],
                MustNotContain = ["Power(rune / 10)"],
                Hint = "Start a total at 0. Each pass adds one digit and removes it, so rune shrinks to 0 and the loop ends.",
                Solution = """
                    Console.WriteLine($"Rune 7 has power {Power(7)}");
                    Console.WriteLine($"Rune 1234 has power {Power(1234)}");
                    Console.WriteLine($"Rune 9081 has power {Power(9081)}");

                    int Power(int rune)
                    {
                        int total = 0;
                        while (rune > 0)
                        {
                            total += rune % 10;
                            rune /= 10;
                        }
                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Carry the XP down",
                Prompt = "Each floor of a tower has a guard worth `floor * 15` XP. Write `int Xp(int floor, int earned)` recursively, with `earned` as the accumulator. When `floor` is 0 or less, return `earned`. Otherwise, return the XP for one floor fewer, with this floor's XP added to `earned`. No loops. The program should print `Clearing 4 floors: 150 XP` and `Clearing 3 floors: 90 XP`.",
                StarterCode = """
                    Console.WriteLine($"Clearing 4 floors: {Xp(4, 0)} XP");
                    Console.WriteLine($"Clearing 3 floors: {Xp(3, 0)} XP");

                    // Write Xp here.
                    """,
                ExpectedOutput = "Clearing 4 floors: 150 XP\nClearing 3 floors: 90 XP",
                MustContain = ["Xp(floor - 1, earned + floor * 15)"],
                MustNotContain = ["for (", "while ("],
                Hint = "The base case returns the accumulator, which already holds the finished answer. The recursive call is the last thing the method does.",
                Solution = """
                    Console.WriteLine($"Clearing 4 floors: {Xp(4, 0)} XP");
                    Console.WriteLine($"Clearing 3 floors: {Xp(3, 0)} XP");

                    int Xp(int floor, int earned) => floor <= 0 ? earned : Xp(floor - 1, earned + floor * 15);
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Backwards with a loop",
                Prompt = "`Reverse` turns a word back to front with recursion. Rewrite it as `string Reverse(string word)` with a `for` loop that counts down from the last index to 0, adding each letter to a result that starts as `\"\"`. Change `Show` to call `Reverse(word)`. The output stays the same.",
                StarterCode = """
                    Show("Ember");
                    Show("Hollowmere");
                    Show("a");

                    void Show(string word) => Console.WriteLine($"{word} backwards is {Reverse(word, word.Length - 1)}");

                    string Reverse(string word, int index) => index < 0 ? "" : word[index] + Reverse(word, index - 1);
                    """,
                ExpectedOutput = "Ember backwards is rebmE\nHollowmere backwards is eremwolloH\na backwards is a",
                MustContain = ["for (", "string Reverse(string word)"],
                MustNotContain = ["Reverse(word, index - 1)"],
                Hint = "Start i at word.Length - 1 and loop while i >= 0, with i--. result += word[i] adds a char to the end of a string.",
                Solution = """
                    Show("Ember");
                    Show("Hollowmere");
                    Show("a");

                    void Show(string word) => Console.WriteLine($"{word} backwards is {Reverse(word)}");

                    string Reverse(string word)
                    {
                        string result = "";
                        for (int i = word.Length - 1; i >= 0; i--)
                        {
                            result += word[i];
                        }
                        return result;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A million porters",
                Prompt = "A guild pays its porters by number: porter 1 gets 1 copper, porter 2 gets 2, and so on. Write `long Wages(int porters)` with a `for` loop: recursion a million calls deep could overflow the stack. Use a `long` total, because the answer is too big for an `int`. The program should print `10 porters: 55 copper` and `1,000,000 porters: 500,000,500,000 copper`.",
                StarterCode = """
                    Console.WriteLine($"10 porters: {Wages(10):N0} copper");
                    Console.WriteLine($"1,000,000 porters: {Wages(1_000_000):N0} copper");

                    // Write Wages here, with a loop.
                    """,
                ExpectedOutput = "10 porters: 55 copper\n1,000,000 porters: 500,000,500,000 copper",
                MustContain = ["for ("],
                MustNotContain = ["Wages(porters - 1)", "500,000,500"],
                Hint = "long total = 0;, then a for loop from 1 up to and including porters that adds each porter's number. An int total would overflow long before the end.",
                Solution = """
                    Console.WriteLine($"10 porters: {Wages(10):N0} copper");
                    Console.WriteLine($"1,000,000 porters: {Wages(1_000_000):N0} copper");

                    long Wages(int porters)
                    {
                        long total = 0;
                        for (int porter = 1; porter <= porters; porter++)
                        {
                            total += porter;
                        }
                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "From loop to recursion",
                Prompt = "This loop counts the nights until a dragon's hoard, doubling every night, reaches a target. Rewrite `Nights` as recursion with an accumulator: `int Nights(int hoard, int target, int nights)`. When `hoard` has reached `target`, return `nights`. Otherwise, return the nights for a hoard twice as big, one night later. Pass 0 nights in the two calls at the top. No loops.",
                StarterCode = """
                    Console.WriteLine($"10 gold reaches 80 in {Nights(10, 80)} nights");
                    Console.WriteLine($"10 gold reaches 1000 in {Nights(10, 1000)} nights");

                    int Nights(int hoard, int target)
                    {
                        int nights = 0;
                        while (hoard < target)
                        {
                            hoard *= 2;
                            nights++;
                        }
                        return nights;
                    }
                    """,
                ExpectedOutput = "10 gold reaches 80 in 3 nights\n10 gold reaches 1000 in 7 nights",
                MustContain = ["Nights(hoard * 2, target, nights + 1)"],
                MustNotContain = ["while (", "for ("],
                Hint = "The loop's condition, hoard < target, is the opposite of the base case: hoard >= target. Each pass of the loop becomes one call, with the changed values as its arguments.",
                Solution = """
                    Console.WriteLine($"10 gold reaches 80 in {Nights(10, 80, 0)} nights");
                    Console.WriteLine($"10 gold reaches 1000 in {Nights(10, 1000, 0)} nights");

                    int Nights(int hoard, int target, int nights) =>
                        hoard >= target ? nights : Nights(hoard * 2, target, nights + 1);
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Digits left to right",
                Prompt = """
                    `SpellOut` prints a rune's digits from left to right, with a space after each. The recursive `Digits` does it naturally: it prints the digits before the last one first, then the last one, on the way back up. Work on the way back up is the hard kind to turn into a loop, because a loop only goes forwards.

                    Rewrite `SpellOut` with loops and delete `Digits`:

                    1. Find the place value of the first digit: start `place` at 1, and multiply it by 10 while `place * 10 <= rune`.
                    2. Then, while `place` is above 0, write the digit `rune / place % 10` and a space, and divide `place` by 10.

                    The program should print `4 0 7 1`, `9` and `3 0 0` on separate lines.
                    """,
                StarterCode = """
                    SpellOut(4071);
                    SpellOut(9);
                    SpellOut(300);

                    void SpellOut(int rune)
                    {
                        Digits(rune);
                        Console.WriteLine();
                    }

                    void Digits(int rune)
                    {
                        if (rune >= 10)
                        {
                            Digits(rune / 10);
                        }
                        Console.Write($"{rune % 10} ");
                    }
                    """,
                ExpectedOutput = "4 0 7 1\n9\n3 0 0",
                MustContain = ["while ("],
                MustNotContain = ["Digits(rune / 10)"],
                Hint = "For 4071, the first loop takes place to 1000. Then 4071 / 1000 % 10 is 4, 4071 / 100 % 10 is 0, and so on down to place 1. The recursion kept its place on the stack; the loop keeps it in a variable.",
                Solution = """
                    SpellOut(4071);
                    SpellOut(9);
                    SpellOut(300);

                    void SpellOut(int rune)
                    {
                        int place = 1;
                        while (place * 10 <= rune)
                        {
                            place *= 10;
                        }
                        while (place > 0)
                        {
                            Console.Write($"{rune / place % 10} ");
                            place /= 10;
                        }
                        Console.WriteLine();
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.5.d1",
                Prompt = "This loop replaced a recursive `SumTo`. Should print `10` and then `0`. It prints `11` and then `1`.",
                BrokenCode = """
                    Console.WriteLine(SumTo(4));
                    Console.WriteLine(SumTo(0));

                    int SumTo(int n)
                    {
                        int total = 1;
                        while (n > 0)
                        {
                            total += n;
                            n--;
                        }
                        return total;
                    }
                    """,
                ExpectedOutput = "10\n0",
                Hint = "Every answer is one too big, so look at where the answer starts. The accumulator starts as the base case's answer: what's the total of no numbers at all?",
                Solution = """
                    Console.WriteLine(SumTo(4));
                    Console.WriteLine(SumTo(0));

                    int SumTo(int n)
                    {
                        int total = 0;
                        while (n > 0)
                        {
                            total += n;
                            n--;
                        }
                        return total;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.5.d2",
                Prompt = "Should count down `3`, `2` and `1`, then print `Charge!`. It prints `3` and `2`, then `Charge!`.",
                BrokenCode = """
                    Countdown(3);

                    void Countdown(int n)
                    {
                        while (n > 1)
                        {
                            Console.WriteLine(n);
                            n--;
                        }
                        Console.WriteLine("Charge!");
                    }
                    """,
                ExpectedOutput = "3\n2\n1\nCharge!",
                Hint = "The recursive version's base case was n <= 0. The loop should keep going for every n that isn't a base case.",
                Solution = """
                    Countdown(3);

                    void Countdown(int n)
                    {
                        while (n > 0)
                        {
                            Console.WriteLine(n);
                            n--;
                        }
                        Console.WriteLine("Charge!");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.5.d3",
                Prompt = "Should print `10`. The compiler says **CS0165**: Use of unassigned local variable 'total'.",
                BrokenCode = """
                    Console.WriteLine(Wages(4));

                    int Wages(int porters)
                    {
                        int total;
                        for (int porter = 1; porter <= porters; porter++)
                        {
                            total += porter;
                        }
                        return total;
                    }
                    """,
                ExpectedOutput = "10",
                Hint = "total += porter reads total before adding to it, so total needs a value first. Start it at the base case's answer.",
                Solution = """
                    Console.WriteLine(Wages(4));

                    int Wages(int porters)
                    {
                        int total = 0;
                        for (int porter = 1; porter <= porters; porter++)
                        {
                            total += porter;
                        }
                        return total;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which job suits a loop better than recursion?",
                null,
                ["Adding up the numbers from 1 to a million", "Counting every file in folders inside folders", "Counting routes that branch east and south at every room", "Following a quest whose sub-quests have sub-quests"],
                0,
                "It's a straight line of steps. Recursion would need a frame for every number; a loop needs one frame."),
            new QuizQuestion(
                "When you turn a recursive method into a loop, what should the accumulator start as?",
                null,
                ["The base case's answer", "1, always", "The input, n", "Nothing: it doesn't need a starting value"],
                0,
                "The base case's answer is what you'd get with no steps at all, so it's where the total starts. Without a value it's CS0165."),
            new QuizQuestion(
                "What does an accumulator parameter do in a recursive method?",
                null,
                ["It carries the answer so far down to the next call, so the base case returns the finished answer", "It counts how deep the recursion is", "It stores every frame on the stack", "It makes the method run on the way back up"],
                0,
                "SumTo(n - 1, total + n) passes the growing total down. Nothing is left to do on the way back up."),
            new QuizQuestion(
                "Why might SumTo(1_000_000) work as a loop but crash as recursion?",
                null,
                ["The recursion needs about a million frames on the stack at once; the loop runs in one frame", "Loops can use bigger numbers than methods", "The recursive version returns the wrong answer", "Recursion can't add numbers above 1,000"],
                0,
                "Depth is what uses up the stack, and a loop has no depth."),
            new QuizQuestion(
                "When is recursion usually the clearer choice?",
                null,
                ["When the problem branches, or the data is nested inside itself", "Whenever a method would need a loop", "When the input is very large", "When speed matters most"],
                0,
                "Folders inside folders and routes that split are natural recursion. A loop would need its own list of unfinished work."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.5.c1", "How do you turn recursion into a loop?", "Start an accumulator at the base case's answer, loop until the base case, and on each pass do the combine step and make the input smaller."),
            new RecapCard("1.10.5.c2", "Loop or recursion?", "A loop for work in a straight line, like counting and summing. Recursion when the problem branches or the data nests, like folders inside folders."),
            new RecapCard("1.10.5.c3", "What is an accumulator parameter?", "A parameter that carries the answer so far down the calls, so the base case returns the finished answer and nothing happens on the way back up."),
            new RecapCard("1.10.5.c4", "Does C# turn tail calls into loops?", "It doesn't promise to. When the recursive call is the last thing a method does, write the loop yourself."),
        ],
    };

    private static LessonContent ClassicProblems() => new()
    {
        LessonId = "1.10.6",
        Concept = """
            Three problems turn up in almost every introduction to recursion, because each one teaches something different. **Factorial** is the simplest recursion there is. **Fibonacci** shows how branching recursion can explode. **Folder trees** show where recursion is the natural tool, and a loop isn't.

            **Factorial.** The **factorial** of `n`, written `n!`, multiplies every whole number from 1 to `n`: `4!` is 4 × 3 × 2 × 1, which is 24. It counts the ways to put things in order: four heroes can file through a narrow pass in 24 different orders. It has a recursive definition: `0!` is 1, and `n!` is `n` times `(n - 1)!`. That translates straight into C#:

            ```
            long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
            ```

            Factorials grow astonishingly fast. `12!` is 479,001,600, which fits in an `int`, but `13!` is over 6 billion, which doesn't. That's why `Factorial` returns a `long`, which holds everything up to `20!`. `21!` overflows even a `long`, and without `checked` the answer silently wraps round to nonsense (lesson 1.5.5).

            **Fibonacci.** Each number in the **Fibonacci sequence** is the sum of the two before it: 0, 1, 1, 2, 3, 5, 8, 13, 21... Leonardo of Pisa, known as Fibonacci, used it in 1202 to count breeding rabbits. Its definition has two base cases and two recursive calls:

            ```
            long Fib(int n) => n <= 1 ? n : Fib(n - 1) + Fib(n - 2);
            ```

            It's correct, and it's a disaster. `Fib(5)` calls `Fib(4)` and `Fib(3)`, but `Fib(4)` calls `Fib(3)` again, and each of those calls `Fib(2)`... The same answers are worked out over and over. `Fib(30)` makes 2,692,537 calls, and `Fib(50)` would make over 40 billion.

            **Taming it.** Carry the last two numbers along as parameters, as lesson 1.10.5 carried an accumulator:

            ```
            long Fib(int n, long current, long next) => n <= 0 ? current : Fib(n - 1, next, current + next);
            ```

            Call it as `Fib(50, 0, 1)`. Each call shifts the pair one step along the sequence and makes just one more call, so `Fib(50)` takes 51 calls instead of 40 billion. A loop does the same. The other cure is to remember each answer the first time it's worked out, and look it up after that, which is called **memoisation**. It needs somewhere to keep the answers, such as an array (unit 1.11) or a dictionary (unit 3.2), and lesson 14.3.11 builds it into a technique.

            **Folder trees.** A folder holds files and more folders, which hold files and more folders. Data shaped like this, where each part can hold more parts of the same kind, is called a **tree**: the top folder is its **root**, and the folders branch out below it. Think of a traveller's pack: it holds a rope and a pouch, the pouch holds flint and a purse, and the purse holds coins. To list everything, you empty the pack, and whenever you find a container, you empty that the same way.

            A simple loop can walk through one folder, but it can't know how deep the folders go. Recursion can. To count the files in a folder, count the files directly inside it, then add the count for each folder inside it, worked out the same way:

            ```
            int CountFiles(string folder)
            {
                int count = Directory.GetFiles(folder).Length;
                foreach (string inner in Directory.GetDirectories(folder))
                {
                    count += CountFiles(inner);
                }
                return count;
            }
            ```

            `Directory.GetFiles` gives the paths of the files directly inside a folder, and `Directory.GetDirectories` the folders, both as a `string[]`, the array of strings you met in lesson 1.8.4. Unit 4.7 covers files and folders properly. Notice there's no `if`: the base case is a folder with no folders inside, where the `foreach` simply runs zero times.

            The same shape works for anything nested: bags inside chests, sub-quests inside quests, menus inside menus. And .NET can do this particular walk for you: `Directory.GetFiles(folder, "*", SearchOption.AllDirectories)` returns the files at every level.

            **Common errors:**

            - Factorials in an `int` past `12!`, or in a `long` past `20!`, overflow with no error, giving a wrong answer.
            - The two-call Fibonacci for a big `n` runs for minutes or longer. When Sharpen checks an exercise, it stops a program after 10 seconds.
            - A folder walk that counts the folder's own files but never calls itself for the folders inside, or calls itself and throws the answer away.
            - Printing a real folder's contents without sorting them first. The file system decides the order, and it can differ from one device to another, so sort the names (lesson 1.11.4) or work out something where order doesn't matter, like a count.
            """,
        UnderTheHood = """
            **How fast is fast?** `20!` is 2,432,902,008,176,640,000, and `long.MaxValue` is 9,223,372,036,854,775,807, so `21!`, at about 51 billion billion, doesn't fit. Wrap the multiplication in `checked` and the overflow throws an `OverflowException` instead of giving a wrong answer (lesson 1.5.5). For factorials of any size, `BigInteger` from `System.Numerics` (lesson 1.2.5) grows to fit, limited only by memory.

            **Counting Fibonacci's calls.** Each call of the two-call `Fib(n)` makes one call for itself plus all the calls of `Fib(n - 1)` and `Fib(n - 2)`. That works out to exactly 2 × `Fib(n + 1)` − 1 calls: the cost grows as fast as the answer itself. Each step up multiplies the work by about 1.618, a number called the golden ratio, so `Fib(40)` takes over a hundred times as long as `Fib(30)`.

            **Slow, but not deep.** For all those calls, `Fib(50)` is never more than 50 frames deep (lesson 1.10.3): each branch finishes before the next starts. It won't overflow the stack. It just takes forever. Too deep and too slow are different problems with different cures.

            **Memoisation in numbers.** With every answer remembered, each `Fib(k)` is worked out once, and every other request for it is a quick look-up, so `Fib(n)` needs only about 2n calls. Trading a little memory for a lot of time like this is one of the most common moves in programming.

            **Paths and separators.** `Directory.GetFiles("Saves")` returns paths that start with the folder you gave it, such as `Saves/slot1.json`. Android and Linux separate folders with `/`, and Windows with `\`, so code that needs just the name uses `Path.GetFileName(path)` rather than cutting the string by hand.

            **Very deep trees.** A folder tree is only as deep as its nesting, which is usually a handful of levels, so recursion is safe. Code that must handle trees of any depth keeps its own list of folders still to visit, as lesson 1.10.5 described, instead of relying on the call stack.
            """,
        Examples =
        [
            new WorkedExample(
                "Lining up the party",
                """
                for (int heroes = 2; heroes <= 5; heroes++)
                {
                    Console.WriteLine($"{heroes} heroes can line up in {Factorial(heroes)} ways");
                }
                Console.WriteLine($"20! = {Factorial(20):N0}");

                long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
                """,
                """
                `Factorial` is the definition written as code. `Factorial(4)` is 4 × `Factorial(3)`, which is 3 × `Factorial(2)`, which is 2 × `Factorial(1)`, the base case, 1. Multiplying on the way back up gives 24.

                The loop prints 2, 6, 24 and 120 ways for 2 to 5 heroes. Then `20!` prints as `2,432,902,008,176,640,000`, which only fits because `Factorial` returns a `long`. `n * Factorial(n - 1)` multiplies an `int` by a `long`, so the result is a `long` too (lesson 1.5.1).

                Try `Factorial(21)`: it overflows, and prints a negative number.
                """),
            new WorkedExample(
                "Fibonacci, slow and fast",
                """
                int calls = 0;
                Console.WriteLine($"Slow: Fib(25) = {SlowFib(25)}, using {calls:N0} calls");
                Console.WriteLine($"Fast: Fib(25) = {FastFib(25, 0, 1)}");
                Console.WriteLine($"Fast: Fib(90) = {FastFib(90, 0, 1):N0}");

                long SlowFib(int n)
                {
                    calls++;
                    return n <= 1 ? n : SlowFib(n - 1) + SlowFib(n - 2);
                }

                long FastFib(int n, long current, long next) => n <= 0 ? current : FastFib(n - 1, next, current + next);
                """,
                """
                `SlowFib` counts its own calls in `calls`, a top-level variable it captures (lesson 1.9.9). It prints `Slow: Fib(25) = 75025, using 242,785 calls`.

                `FastFib` carries a pair of neighbours along the sequence:

                1. `FastFib(25, 0, 1)` holds Fib(0) and Fib(1).
                2. The next call holds Fib(1) and Fib(2), then Fib(2) and Fib(3), and so on.
                3. After 25 steps, `current` holds Fib(25), and the base case returns it.

                That's 26 calls instead of 242,785. `FastFib(90, 0, 1)` prints `2,880,067,194,370,816,120` almost instantly. The slow version would need about 9 billion billion calls. Try raising 25 to 30 and watch the count.
                """),
            new WorkedExample(
                "Walking a real folder tree",
                """
                Directory.CreateDirectory("Saves/Ayla/Backups");
                Directory.CreateDirectory("Saves/Bram");
                File.WriteAllText("Saves/settings.json", "{}");
                File.WriteAllText("Saves/Ayla/slot1.json", "{}");
                File.WriteAllText("Saves/Ayla/slot2.json", "{}");
                File.WriteAllText("Saves/Ayla/Backups/slot1.bak", "{}");
                File.WriteAllText("Saves/Bram/slot1.json", "{}");
                File.WriteAllText("Saves/Bram/map.txt", "Ashford to Hollowmere");

                Console.WriteLine($"Files: {CountFiles("Saves")}");
                Console.WriteLine($"Levels deep: {Depth("Saves")}");

                int CountFiles(string folder)
                {
                    int count = Directory.GetFiles(folder).Length;
                    foreach (string inner in Directory.GetDirectories(folder))
                    {
                        count += CountFiles(inner);
                    }
                    return count;
                }

                int Depth(string folder)
                {
                    int deepest = 0;
                    foreach (string inner in Directory.GetDirectories(folder))
                    {
                        deepest = Math.Max(deepest, Depth(inner));
                    }
                    return deepest + 1;
                }
                """,
                """
                The first eight lines build a small tree of save files in the program's own folder. `CreateDirectory` makes every folder along the path, so `Saves/Ayla/Backups` makes all three.

                - `CountFiles("Saves")` counts `settings.json`, then asks `CountFiles` for `Saves/Ayla`, which counts its own two files and asks about `Backups`, and so on. It prints `Files: 6`.
                - `Depth` asks each folder inside for its depth, keeps the deepest, and adds one for itself. `Backups` and `Bram` have no folders inside, so they're 1 deep, `Ayla` is 2, and `Saves` is 3.

                Neither answer depends on the order the folders come back in, which is why they're safe to print. Try adding a folder inside `Backups`.
                """),
            new WorkedExample(
                "A tree written in code",
                """
                PrintTree("Saves", "");

                void PrintTree(string folder, string indent)
                {
                    Console.WriteLine($"{indent}{folder}/");
                    foreach (string file in Files(folder))
                    {
                        Console.WriteLine($"{indent}  {file}");
                    }
                    foreach (string inner in Folders(folder))
                    {
                        PrintTree(inner, indent + "  ");
                    }
                }

                string[] Folders(string folder) => folder switch
                {
                    "Saves" => ["Ayla", "Bram"],
                    "Ayla" => ["Backups"],
                    _ => [],
                };

                string[] Files(string folder) => folder switch
                {
                    "Saves" => ["settings.json"],
                    "Ayla" => ["slot1.json", "slot2.json"],
                    "Backups" => ["slot1.bak"],
                    "Bram" => ["slot1.json", "map.txt"],
                    _ => [],
                };
                """,
                """
                To print a tree in a fixed order, this program describes the same tree in code. `Folders` and `Files` work like `Directory.GetDirectories` and `GetFiles`: each takes a folder's name and returns a `string[]` of what's directly inside, using a switch expression (lesson 1.7.6). `[]` is an empty array, for anything not listed.

                `PrintTree` prints the folder, then its files, one step further in, then calls itself for each inner folder with `indent + "  "`. Each frame keeps its own `indent` (lesson 1.10.3), so the indentation shows how deep each line is:

                ```
                Saves/
                  settings.json
                  Ayla/
                    slot1.json
                    slot2.json
                    Backups/
                      slot1.bak
                  Bram/
                    slot1.json
                    map.txt
                ```

                The exercises use trees written this way. Try giving `Bram` a folder of his own.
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
                "5 × 4 × 3 × 2 × 1. 15 would be adding instead of multiplying, and 24 is 4!."),
            new PredictQuestion(
                """
                Console.WriteLine(Fib(6));

                long Fib(int n) => n <= 1 ? n : Fib(n - 1) + Fib(n - 2);
                """,
                "What does this print?",
                ["8", "5", "13", "6"],
                0,
                "The sequence goes 0, 1, 1, 2, 3, 5, 8, so Fib(6) is 8. Fib(0) is the first number, not Fib(1)."),
            new PredictQuestion(
                """
                Console.WriteLine(Count("Pack"));

                int Count(string bag)
                {
                    int total = Items(bag);
                    foreach (string inner in Bags(bag))
                    {
                        total += Count(inner);
                    }
                    return total;
                }

                int Items(string bag) => bag == "Pack" ? 2 : 3;

                string[] Bags(string bag) => bag == "Pack" ? ["Pouch", "Purse"] : [];
                """,
                "The pack holds 2 items and two bags, and each bag holds 3 items. What does this print?",
                ["8", "2", "5", "6"],
                0,
                "2 items in the pack, plus 3 in each of the two bags. The bags hold no bags, so their loops run zero times."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Factorial",
                Prompt = "Write `long Factorial(int n)` recursively, with no loop. When `n` is 1 or less, the answer is 1. Otherwise it's `n` times the factorial of `n - 1`. The program should print `0! = 1`, `5! = 120` and `10! = 3628800`.",
                StarterCode = """
                    Console.WriteLine($"0! = {Factorial(0)}");
                    Console.WriteLine($"5! = {Factorial(5)}");
                    Console.WriteLine($"10! = {Factorial(10)}");

                    // Write Factorial here.
                    """,
                ExpectedOutput = "0! = 1\n5! = 120\n10! = 3628800",
                MustContain = ["Factorial(n - 1)"],
                MustNotContain = ["for (", "while (", "3628800"],
                Hint = "One line with the conditional operator: the base case's 1, or n * Factorial(n - 1).",
                Solution = """
                    Console.WriteLine($"0! = {Factorial(0)}");
                    Console.WriteLine($"5! = {Factorial(5)}");
                    Console.WriteLine($"10! = {Factorial(10)}");

                    long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The classic Fibonacci",
                Prompt = "Write `long Fib(int n)` the classic way, with two recursive calls: when `n` is 1 or less, the answer is `n` itself, and otherwise it's `Fib(n - 1) + Fib(n - 2)`. The loop at the top prints the first eleven numbers: `0 1 1 2 3 5 8 13 21 34 55`.",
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
                MustNotContain = ["34"],
                Hint = "Fib(0) is 0 and Fib(1) is 1, so for both base cases the answer is just n.",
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
                Id = "1.10.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the save files",
                Prompt = "The save folders are written in code, as in the last example. Write `int CountFiles(string folder)`: start a count at the number of files directly inside, `Files(folder).Length`, then loop over `Folders(folder)` and add `CountFiles` of each inner folder to the count with `+=`. The program should print `Saves holds 6 files`, `Ayla holds 3 files` and `Bram holds 2 files`.",
                StarterCode = """
                    Console.WriteLine($"Saves holds {CountFiles("Saves")} files");
                    Console.WriteLine($"Ayla holds {CountFiles("Ayla")} files");
                    Console.WriteLine($"Bram holds {CountFiles("Bram")} files");

                    // Write CountFiles here.

                    string[] Folders(string folder) => folder switch
                    {
                        "Saves" => ["Ayla", "Bram"],
                        "Ayla" => ["Backups"],
                        _ => [],
                    };

                    string[] Files(string folder) => folder switch
                    {
                        "Saves" => ["settings.json"],
                        "Ayla" => ["slot1.json", "slot2.json"],
                        "Backups" => ["slot1.bak"],
                        "Bram" => ["slot1.json", "map.txt"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "Saves holds 6 files\nAyla holds 3 files\nBram holds 2 files",
                MustContain = ["+= CountFiles("],
                Hint = "Look back at the CountFiles in this lesson's Concept: swap Directory.GetFiles for Files and Directory.GetDirectories for Folders.",
                Solution = """
                    Console.WriteLine($"Saves holds {CountFiles("Saves")} files");
                    Console.WriteLine($"Ayla holds {CountFiles("Ayla")} files");
                    Console.WriteLine($"Bram holds {CountFiles("Bram")} files");

                    int CountFiles(string folder)
                    {
                        int count = Files(folder).Length;
                        foreach (string inner in Folders(folder))
                        {
                            count += CountFiles(inner);
                        }
                        return count;
                    }

                    string[] Folders(string folder) => folder switch
                    {
                        "Saves" => ["Ayla", "Bram"],
                        "Ayla" => ["Backups"],
                        _ => [],
                    };

                    string[] Files(string folder) => folder switch
                    {
                        "Saves" => ["settings.json"],
                        "Ayla" => ["slot1.json", "slot2.json"],
                        "Backups" => ["slot1.bak"],
                        "Bram" => ["slot1.json", "map.txt"],
                        _ => [],
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Fibonacci, fast",
                Prompt = "Write `long Fib(int n, long current, long next)`, which carries a pair of neighbours along the sequence. When `n` is 0 or less, return `current`. Otherwise, take one step: return `Fib` for `n - 1`, with `next` as the new current and `current + next` as the new next. No loops. The program should print `Fib(10) = 55`, `Fib(50) = 12,586,269,025` and `Fib(80) = 23,416,728,348,467,685`.",
                StarterCode = """
                    Console.WriteLine($"Fib(10) = {Fib(10, 0, 1)}");
                    Console.WriteLine($"Fib(50) = {Fib(50, 0, 1):N0}");
                    Console.WriteLine($"Fib(80) = {Fib(80, 0, 1):N0}");

                    // Write Fib here.
                    """,
                ExpectedOutput = "Fib(10) = 55\nFib(50) = 12,586,269,025\nFib(80) = 23,416,728,348,467,685",
                MustContain = ["Fib(n - 1, next, current + next)"],
                MustNotContain = ["for (", "while ("],
                Hint = "It's one line with the conditional operator. Fib(80) makes only 81 calls this way; the two-call version would never finish.",
                Solution = """
                    Console.WriteLine($"Fib(10) = {Fib(10, 0, 1)}");
                    Console.WriteLine($"Fib(50) = {Fib(50, 0, 1):N0}");
                    Console.WriteLine($"Fib(80) = {Fib(80, 0, 1):N0}");

                    long Fib(int n, long current, long next) => n <= 0 ? current : Fib(n - 1, next, current + next);
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "How deep do the saves go?",
                Prompt = "Write `int Depth(string folder)`. Start `deepest` at 0, and for each inner folder, keep the bigger of `deepest` and that folder's `Depth`, using `Math.Max`. Return `deepest + 1`, counting the folder itself. A folder with nothing inside is 1 deep. The program should print `Depth of Saves: 3`, `Depth of Ayla: 2` and `Depth of Bram: 1`.",
                StarterCode = """
                    Console.WriteLine($"Depth of Saves: {Depth("Saves")}");
                    Console.WriteLine($"Depth of Ayla: {Depth("Ayla")}");
                    Console.WriteLine($"Depth of Bram: {Depth("Bram")}");

                    // Write Depth here.

                    string[] Folders(string folder) => folder switch
                    {
                        "Saves" => ["Ayla", "Bram"],
                        "Ayla" => ["Backups"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "Depth of Saves: 3\nDepth of Ayla: 2\nDepth of Bram: 1",
                MustContain = ["Math.Max(", "Depth(inner)"],
                Hint = "Name the loop variable inner. For Bram, the loop runs zero times, so deepest stays 0 and the answer is 1.",
                Solution = """
                    Console.WriteLine($"Depth of Saves: {Depth("Saves")}");
                    Console.WriteLine($"Depth of Ayla: {Depth("Ayla")}");
                    Console.WriteLine($"Depth of Bram: {Depth("Bram")}");

                    int Depth(string folder)
                    {
                        int deepest = 0;
                        foreach (string inner in Folders(folder))
                        {
                            deepest = Math.Max(deepest, Depth(inner));
                        }
                        return deepest + 1;
                    }

                    string[] Folders(string folder) => folder switch
                    {
                        "Saves" => ["Ayla", "Bram"],
                        "Ayla" => ["Backups"],
                        _ => [],
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Count the calls",
                Prompt = "Find out how much work the classic `Fib` does. Give it a body with braces: add one to `calls` at the start, then return the same answer as before. `Report` resets `calls` before each run. The program should print `Fib(10) = 55, using 177 calls` and `Fib(20) = 6765, using 21,891 calls`.",
                StarterCode = """
                    int calls = 0;
                    Report(10);
                    Report(20);

                    void Report(int n)
                    {
                        calls = 0;
                        long answer = Fib(n);
                        Console.WriteLine($"Fib({n}) = {answer}, using {calls:N0} calls");
                    }

                    long Fib(int n) => n <= 1 ? n : Fib(n - 1) + Fib(n - 2);
                    """,
                ExpectedOutput = "Fib(10) = 55, using 177 calls\nFib(20) = 6765, using 21,891 calls",
                MustContain = ["calls++"],
                Hint = "Fib can change calls because it's a top-level variable that Fib captures. Doubling n from 10 to 20 multiplied the work by more than a hundred.",
                Solution = """
                    int calls = 0;
                    Report(10);
                    Report(20);

                    void Report(int n)
                    {
                        calls = 0;
                        long answer = Fib(n);
                        Console.WriteLine($"Fib({n}) = {answer}, using {calls:N0} calls");
                    }

                    long Fib(int n)
                    {
                        calls++;
                        return n <= 1 ? n : Fib(n - 1) + Fib(n - 2);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Empty the pack",
                Prompt = """
                    A traveller's pack holds items and smaller containers. Write `void Show(string container, string indent)`, which prints:

                    1. The container's name and a colon, after `indent`.
                    2. Each of its `Items`, after `indent` and two more spaces.
                    3. Each of its inner `Containers`, shown the same way by calling `Show` with `indent + "  "`.

                    `Show("Pack", "")` should print:

                    ```
                    Pack:
                      Rope
                      Torch
                      Pouch:
                        Flint
                        Purse:
                          12 gold
                      Scroll case:
                        Map
                        Letter
                    ```
                    """,
                StarterCode = """
                    Show("Pack", "");

                    // Write Show here.

                    string[] Containers(string container) => container switch
                    {
                        "Pack" => ["Pouch", "Scroll case"],
                        "Pouch" => ["Purse"],
                        _ => [],
                    };

                    string[] Items(string container) => container switch
                    {
                        "Pack" => ["Rope", "Torch"],
                        "Pouch" => ["Flint"],
                        "Purse" => ["12 gold"],
                        "Scroll case" => ["Map", "Letter"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "Pack:\n  Rope\n  Torch\n  Pouch:\n    Flint\n    Purse:\n      12 gold\n  Scroll case:\n    Map\n    Letter",
                MustContain = ["indent + \"  \""],
                MustNotContain = ["    Flint"],
                Hint = "It's the same shape as PrintTree in the last example: one WriteLine for the name, a foreach over the items, and a foreach over the containers that calls Show.",
                Solution = """
                    Show("Pack", "");

                    void Show(string container, string indent)
                    {
                        Console.WriteLine($"{indent}{container}:");
                        foreach (string item in Items(container))
                        {
                            Console.WriteLine($"{indent}  {item}");
                        }
                        foreach (string inner in Containers(container))
                        {
                            Show(inner, indent + "  ");
                        }
                    }

                    string[] Containers(string container) => container switch
                    {
                        "Pack" => ["Pouch", "Scroll case"],
                        "Pouch" => ["Purse"],
                        _ => [],
                    };

                    string[] Items(string container) => container switch
                    {
                        "Pack" => ["Rope", "Torch"],
                        "Pouch" => ["Flint"],
                        "Purse" => ["12 gold"],
                        "Scroll case" => ["Map", "Letter"],
                        _ => [],
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Find a save file",
                Prompt = """
                    Write `string FindFile(string folder, string path, string name)`, which searches `folder` and everything inside it for a file called `name`. `path` is the folder's full path so far, such as `Saves/Ayla`. It returns the file's full path, or `""` if it isn't there:

                    1. If one of the folder's own `Files` is `name`, return the path, a `/` and the file's name.
                    2. Otherwise, for each inner folder, search it with the path extended by a `/` and the inner folder's name. If that search found something (it isn't `""`), return it.
                    3. If nothing was found anywhere, return `""`.

                    The program should print:

                    ```
                    slot1.bak is at Saves/Ayla/Backups/slot1.bak
                    map.txt is at Saves/Bram/map.txt
                    dragon.json: not found
                    ```
                    """,
                StarterCode = """
                    Find("slot1.bak");
                    Find("map.txt");
                    Find("dragon.json");

                    void Find(string name)
                    {
                        string path = FindFile("Saves", "Saves", name);
                        Console.WriteLine(path == "" ? $"{name}: not found" : $"{name} is at {path}");
                    }

                    // Write FindFile here.

                    string[] Folders(string folder) => folder switch
                    {
                        "Saves" => ["Ayla", "Bram"],
                        "Ayla" => ["Backups"],
                        _ => [],
                    };

                    string[] Files(string folder) => folder switch
                    {
                        "Saves" => ["settings.json"],
                        "Ayla" => ["slot1.json", "slot2.json"],
                        "Backups" => ["slot1.bak"],
                        "Bram" => ["slot1.json", "map.txt"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "slot1.bak is at Saves/Ayla/Backups/slot1.bak\nmap.txt is at Saves/Bram/map.txt\ndragon.json: not found",
                MustContain = ["FindFile(inner, "],
                MustNotContain = ["Saves/Ayla/Backups"],
                Hint = "Name the inner loop's variable inner. Store each inner search's answer in a variable and only return it when it isn't \"\". Returning it straight away would give up after the first inner folder, even when the file is in the next one.",
                Solution = """
                    Find("slot1.bak");
                    Find("map.txt");
                    Find("dragon.json");

                    void Find(string name)
                    {
                        string path = FindFile("Saves", "Saves", name);
                        Console.WriteLine(path == "" ? $"{name}: not found" : $"{name} is at {path}");
                    }

                    string FindFile(string folder, string path, string name)
                    {
                        foreach (string file in Files(folder))
                        {
                            if (file == name)
                            {
                                return $"{path}/{file}";
                            }
                        }
                        foreach (string inner in Folders(folder))
                        {
                            string found = FindFile(inner, $"{path}/{inner}", name);
                            if (found != "")
                            {
                                return found;
                            }
                        }
                        return "";
                    }

                    string[] Folders(string folder) => folder switch
                    {
                        "Saves" => ["Ayla", "Bram"],
                        "Ayla" => ["Backups"],
                        _ => [],
                    };

                    string[] Files(string folder) => folder switch
                    {
                        "Saves" => ["settings.json"],
                        "Ayla" => ["slot1.json", "slot2.json"],
                        "Backups" => ["slot1.bak"],
                        "Bram" => ["slot1.json", "map.txt"],
                        _ => [],
                    };
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.6.d1",
                Prompt = "Should print `12! = 479001600` and `13! = 6227020800`. The first line is right, but the second prints `13! = 1932053504`.",
                BrokenCode = """
                    Console.WriteLine($"12! = {Factorial(12)}");
                    Console.WriteLine($"13! = {Factorial(13)}");

                    int Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
                    """,
                ExpectedOutput = "12! = 479001600\n13! = 6227020800",
                Hint = "13! is over 6 billion, and an int stops at about 2.1 billion. The multiplication overflowed and wrapped round without an error. Which type holds bigger whole numbers?",
                Solution = """
                    Console.WriteLine($"12! = {Factorial(12)}");
                    Console.WriteLine($"13! = {Factorial(13)}");

                    long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.6.d2",
                Prompt = "Should print `Files in Saves: 6`. It prints `Files in Saves: 1`.",
                BrokenCode = """
                    Console.WriteLine($"Files in Saves: {CountFiles("Saves")}");

                    int CountFiles(string folder)
                    {
                        int count = Files(folder).Length;
                        foreach (string inner in Folders(folder))
                        {
                            CountFiles(inner);
                        }
                        return count;
                    }

                    string[] Folders(string folder) => folder switch
                    {
                        "Saves" => ["Ayla", "Bram"],
                        "Ayla" => ["Backups"],
                        _ => [],
                    };

                    string[] Files(string folder) => folder switch
                    {
                        "Saves" => ["settings.json"],
                        "Ayla" => ["slot1.json", "slot2.json"],
                        "Backups" => ["slot1.bak"],
                        "Bram" => ["slot1.json", "map.txt"],
                        _ => [],
                    };
                    """,
                ExpectedOutput = "Files in Saves: 6",
                Hint = "Every inner folder is counted, but what happens to each answer? Only Saves's own file reaches the total.",
                Solution = """
                    Console.WriteLine($"Files in Saves: {CountFiles("Saves")}");

                    int CountFiles(string folder)
                    {
                        int count = Files(folder).Length;
                        foreach (string inner in Folders(folder))
                        {
                            count += CountFiles(inner);
                        }
                        return count;
                    }

                    string[] Folders(string folder) => folder switch
                    {
                        "Saves" => ["Ayla", "Bram"],
                        "Ayla" => ["Backups"],
                        _ => [],
                    };

                    string[] Files(string folder) => folder switch
                    {
                        "Saves" => ["settings.json"],
                        "Ayla" => ["slot1.json", "slot2.json"],
                        "Backups" => ["slot1.bak"],
                        "Bram" => ["slot1.json", "map.txt"],
                        _ => [],
                    };
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.6.d3",
                Prompt = "Should print `55`, which is `Fib(10)`. It prints `10`.",
                BrokenCode = """
                    Console.WriteLine(Fib(10, 0, 1));

                    long Fib(int n, long current, long next) => n <= 0 ? current : Fib(n - 1, current + next, next);
                    """,
                ExpectedOutput = "55",
                Hint = "Each step should slide the pair one place along the sequence: the old next becomes the new current. Trace the first two calls with 0 and 1.",
                Solution = """
                    Console.WriteLine(Fib(10, 0, 1));

                    long Fib(int n, long current, long next) => n <= 0 ? current : Fib(n - 1, next, current + next);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does Factorial return a long instead of an int?",
                null,
                ["13! is over 6 billion, too big for an int, so int answers go wrong from 13! on", "Recursive methods must return long", "long makes the recursion faster", "int can't be multiplied"],
                0,
                "int stops at about 2.1 billion. long holds every factorial up to 20!."),
            new QuizQuestion(
                "Why is the two-call recursive Fibonacci so slow?",
                null,
                ["Each call makes two more, so the same answers are worked out again and again", "Its stack gets so deep it overflows", "Adding long numbers is slow", "It has two base cases"],
                0,
                "Fib(30) makes over 2.6 million calls, but is never more than 30 frames deep."),
            new QuizQuestion(
                "How does carrying the last two numbers along fix Fibonacci?",
                null,
                ["Each call makes only one more call, so Fib(n) takes about n calls", "It stores every answer in an array", "It makes the calls run in parallel", "It skips the base cases"],
                0,
                "Fib(n - 1, next, current + next) moves the pair one step along the sequence each time."),
            new QuizQuestion(
                "When counting the files in a folder tree, what is the base case?",
                null,
                ["A folder with no folders inside, where the loop over inner folders runs zero times", "The root folder", "A folder with exactly one file", "There isn't one, so it overflows"],
                0,
                "No if is needed: an empty loop makes no recursive calls."),
            new QuizQuestion(
                "Why sort the names before printing what's in a real folder?",
                null,
                ["The file system decides the order, and it can differ between devices", "Directory.GetFiles always returns them backwards", "Unsorted names can't be printed", "Sorting makes the recursion end"],
                0,
                "Counts and totals don't depend on the order, but a printed list does."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.6.c1", "What is n!?", "n × (n − 1) × ... × 1, with 0! = 1. It grows so fast that 13! doesn't fit in an int and 21! doesn't fit in a long."),
            new RecapCard("1.10.6.c2", "Why is two-call Fibonacci slow, and what fixes it?", "It works out the same answers again and again: Fib(30) makes over 2.6 million calls. Carry the last two numbers along, or use a loop."),
            new RecapCard("1.10.6.c3", "How do you walk a folder tree?", "Handle the files in this folder, then call the same method for each folder inside. A folder with no folders inside is the base case."),
            new RecapCard("1.10.6.c4", "What is memoisation?", "Remembering each answer the first time it's worked out, and looking it up after that, instead of working it out again."),
        ],
    };
}
