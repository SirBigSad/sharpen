namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.10, Numbers in depth: what whole-number division really does, the order operators go in, the Math class, the
/// other number types and their ranges, floating-point surprises, overflow, rounding rules, constants and other ways to
/// write numbers, and single bits, ending with a damage calculator that puts them all to work.
/// </summary>
internal static class Unit_1_10
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        IntegerDivisionAndRemainder(),
        OrderOfOperations(),
        TheMathClass(),
        MoreWholeNumberTypes(),
        FloatDoubleAndDecimal(),
        FloatingPointSurprises(),
        OverflowCheckedAndUnchecked(),
        RoundingProperly(),
        ConstantsAndNumberLiterals(),
        BitwiseAndShiftOperators(),
        ProjectDamageCalculator(),
    ];

    private static LessonContent IntegerDivisionAndRemainder() => new()
    {
        LessonId = "1.10.1",
        Concept = """
            Share 17 gold coins between 5 heroes. Each hero gets 3 coins, and 2 are left in the pot. Nobody gets 3.4 coins, because you can't cut a coin into pieces. C# divides whole numbers the same way, and this lesson shows both halves of the answer: the share, and what's left over.

            **Dividing whole numbers.** When both sides of `/` are ints, C# does **integer division**: the answer is a whole number too, and anything left over is thrown away. Lesson 1.2.2 showed that `7 / 2` is 3.

            **What's left over.** The `%` operator gives the **remainder**: what's left after dividing whole numbers. `7 % 2` is 1, because 2 goes into 7 three times, which makes 6, and 1 is left. You'll also hear % called **modulo**, or mod for short. It's written with a percent sign, but it has nothing to do with percentages.

            Think of dealing out coins one round at a time: one to each hero, then another to each, until there aren't enough for a full round. The number of rounds is the `/` answer, and the coins still in your hand are the `%` answer.

            **A program that shares the loot:**

            ```
            int coins = 17;
            int heroes = 5;
            Console.WriteLine($"Each hero gets {coins / heroes} coins.");
            Console.WriteLine($"Left in the pot: {coins % heroes}");
            ```

            ```text
            Each hero gets 3 coins.
            Left in the pot: 2
            ```

            **Piece by piece:**

            - `coins / heroes` is 17 / 5. Five goes into 17 three whole times, so the answer is 3, and the 2 left over is thrown away.
            - `coins % heroes` is 17 % 5: the 2 that `/` threw away.
            - Check it: 3 shares of 5 make 15, and 15 + 2 is 17. The share times the heroes, plus the remainder, always gives back what you started with.

            **The rules:**

            1. An int divided by an int gives an int. The fraction is dropped, never rounded: `19 / 10` is 1, not 2.
            2. `%` gives what's left: `19 % 10` is 9.
            3. When the left number is the smaller one, `/` gives 0 and `%` gives the left number back: `3 / 5` is 0, and `3 % 5` is 3.
            4. To keep the fraction, make either side a double: `17.0 / 5` is 3.4. Storing the answer in a double isn't enough. In `double share = 17 / 5;` the two ints are divided first, so share is 3.
            5. `%=` is a shortcut like `+=`: `turn %= 4;` means `turn = turn % 4;`.

            **What % is good for:**

            - Every so often: `level % 5 == 0` is true at levels 5, 10, 15 and so on.
            - Even or odd: `number % 2 == 0` is true when the number is even.
            - Splitting units: 135 minutes is `135 / 60` hours and `135 % 60` minutes, so 2 hours and 15 minutes.
            - Going round in a circle: `(hour + 5) % 24` keeps a clock between 0 and 23, so 5 hours after 22:00 is 3:00, not 27:00.

            **Negative numbers.** The `/` answer moves towards zero, so `-7 / 2` is -3, not -4. The remainder takes the sign of the left number, so `-7 % 2` is -1. Game numbers are nearly always positive, so this rarely comes up.

            **Common mistakes:**

            - Dividing by zero. `10 / 0` stops the compiler with **CS0020**, `Division by constant zero`. Dividing by a variable that holds 0 gets past the compiler, but stops the program when it runs, with `DivideByZeroException: Attempted to divide by zero.` The same goes for `%`. If a number could be 0, check it with `if` before you divide by it.
            - An average that loses its fraction. With two ints, `total / count` is a whole number. Keep the total in a double, and the answer keeps its fraction.
            - Mixing up the two: `/` is how many times it fits, `%` is what's left over.
            """,
        UnderTheHood = """
            Division and remainder are two halves of one sum. For any two ints, as long as the right one isn't 0, `(a / b) * b + a % b` gives back `a` exactly. With 17 and 5, that's 3 × 5 + 2, which is 17.

            That rule is also why the remainder of a negative number is negative. `-7 / 2` is -3, because dropping the half moves the answer towards zero. And -3 × 2 is -6, so the remainder has to be -1 to get back to -7.

            Dropping the fraction towards zero is how the processor's own division works, so C#'s rule costs nothing extra. Nothing is worked out with a fraction and then chopped: the whole-number answer is all the processor ever makes.

            Why can't the compiler catch every division by zero? It only knows the values written in your code. When the 0 is right there, as in `10 / 0`, it can see the problem and stops. When the 0 comes from a variable, perhaps typed in by the player, it could be anything, so the problem can only show up when the program runs. Numbers with a decimal point follow different rules: dividing a double by zero doesn't stop the program at all, as lesson 1.10.6 shows.
            """,
        Words =
        [
            new GlossaryWord("modulo", "Another name for the remainder operator, %. People often shorten it to mod."),
        ],
        Examples =
        [
            new WorkedExample(
                "Sharing the loot",
                """
                int coins = 17;
                int heroes = 5;
                int share = coins / heroes;
                int left = coins % heroes;
                Console.WriteLine($"Each hero gets {share} coins.");
                Console.WriteLine($"Left in the pot: {left}");
                Console.WriteLine($"Check: {share * heroes + left}");
                """,
                """
                This prints `Each hero gets 3 coins.`, then `Left in the pot: 2`, then `Check: 17`.

                - `coins / heroes` is integer division: 5 goes into 17 three whole times, so share is 3.
                - `coins % heroes` is the remainder, the 2 coins that didn't make a full round.
                - The last line puts the two halves back together: 3 × 5 + 2 is 17, the coins you started with.

                **Try this:** change heroes to 4. Predict both answers before you run it.
                """),
            new WorkedExample(
                "Splitting units",
                """
                int minutes = 135;
                int hours = minutes / 60;
                int leftOver = minutes % 60;
                Console.WriteLine($"The journey takes {hours} hours and {leftOver} minutes.");

                int copper = 1234;
                Console.WriteLine($"{copper} copper is {copper / 100} silver and {copper % 100} copper.");
                """,
                """
                This prints `The journey takes 2 hours and 15 minutes.` and `1234 copper is 12 silver and 34 copper.`

                The same pair of operators splits any amount into bigger and smaller units. `/` counts the whole hours, or the whole silver coins, and `%` gives what's left in the smaller unit.

                There are 100 copper in a silver here, so `copper / 100` is 12 and `copper % 100` is 34.

                **Try this:** change minutes to 59. You get 0 hours and 59 minutes, because 60 doesn't fit into 59 at all.
                """),
            new WorkedExample(
                "Every fifth level",
                """
                for (int level = 1; level <= 12; level++)
                {
                    if (level % 5 == 0)
                    {
                        Console.WriteLine($"Level {level}: a new talent row!");
                    }
                    else if (level % 2 == 0)
                    {
                        Console.WriteLine($"Level {level}: +1 Might");
                    }
                    else
                    {
                        Console.WriteLine($"Level {level}: +1 Vigour");
                    }
                }
                """,
                """
                This prints twelve lines. Levels 5 and 10 get a talent row; the other even levels get Might, and the odd ones Vigour.

                - `level % 5 == 0` asks "does 5 go into the level with nothing left over?" That's true at 5, 10, 15 and so on.
                - `level % 2 == 0` asks the same about 2, which is what "even" means.
                - The order matters: level 10 is even too, but the first condition that's true wins, so it gets the talent row.

                **Try this:** make talent rows come every 4 levels instead, by changing one number.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(20 / 6);
                """,
                "What does this print?",
                ["3", "3.33", "4", "2"],
                0,
                "Both sides are ints, so this is integer division. 6 goes into 20 three whole times, and the 2 left over is thrown away. Nothing is rounded up."),
            new PredictQuestion(
                """
                Console.WriteLine(20 % 6);
                """,
                "What does this print?",
                ["2", "3", "0", "3.33"],
                0,
                "% gives the remainder. Three 6s make 18, and 20 - 18 leaves 2."),
            new PredictQuestion(
                """
                Console.WriteLine(4 % 10);
                """,
                "What does this print?",
                ["4", "0", "10", "0.4"],
                0,
                "10 doesn't go into 4 at all, so all 4 are left over. When the left number is smaller, % gives it straight back."),
            new PredictQuestion(
                """
                double share = 9 / 2;
                Console.WriteLine(share);
                """,
                "What does this print?",
                ["4", "4.5", "5", "4.0"],
                0,
                "9 / 2 is worked out first, with two ints, so it's integer division: 4. Only then is it stored in the double. A whole double prints without .0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.1.e1",
                Tier = ExerciseTier.Core,
                Title = "What's left over",
                Prompt = """
                    This program shares 23 coins between 4 heroes and prints each share. Add a line that uses `%` to print what's left over:

                    ```text
                    Each hero gets 5 coins.
                    Left over: 3
                    ```
                    """,
                StarterCode = """
                    int coins = 23;
                    int heroes = 4;
                    Console.WriteLine($"Each hero gets {coins / heroes} coins.");
                    """,
                ExpectedOutput = "Each hero gets 5 coins.\nLeft over: 3",
                MustContain = ["%"],
                MustNotContain = ["Left over: 3"],
                Hint = "The remainder of the same division is coins % heroes. Put it in braces in an interpolated string, like the share.",
                Solution = """
                    int coins = 23;
                    int heroes = 4;
                    Console.WriteLine($"Each hero gets {coins / heroes} coins.");
                    Console.WriteLine($"Left over: {coins % heroes}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Full quivers",
                Prompt = """
                    You have 50 arrows, and a quiver holds 12. Write a program that keeps both numbers in int variables, then prints how many quivers you can fill and how many arrows are spare:

                    ```text
                    Full quivers: 4
                    Spare arrows: 2
                    ```
                    """,
                ExpectedOutput = "Full quivers: 4\nSpare arrows: 2",
                MustContain = ["/", "%"],
                MustNotContain = ["Full quivers: 4", "Spare arrows: 2"],
                Hint = "How many times 12 fits into 50 is integer division, with /. What's left after that is the remainder, with %.",
                Solution = """
                    int arrows = 50;
                    int perQuiver = 12;
                    Console.WriteLine($"Full quivers: {arrows / perQuiver}");
                    Console.WriteLine($"Spare arrows: {arrows % perQuiver}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Even or odd",
                Prompt = """
                    Write a program that asks for a number and says whether it's even or odd. A number is even when dividing it by 2 leaves nothing over.

                    The check types `7`, so the output should be:

                    ```text
                    Pick a number:
                    7 is odd.
                    ```

                    For an even number, such as 10, it should print `10 is even.`
                    """,
                Input = ["7"],
                ExpectedOutput = "Pick a number:\n7 is odd.",
                MustContain = ["% 2"],
                Hint = "Read the number with int.Parse. Then if number % 2 == 0, it's even; else it's odd.",
                Solution = """
                    Console.WriteLine("Pick a number:");
                    int number = int.Parse(Console.ReadLine() ?? "");
                    if (number % 2 == 0)
                    {
                        Console.WriteLine($"{number} is even.");
                    }
                    else
                    {
                        Console.WriteLine($"{number} is odd.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e4",
                Tier = ExerciseTier.Core,
                Title = "The long road",
                Prompt = """
                    Write a program that asks how many minutes a journey takes, and prints it in hours and minutes.

                    The check types `135`, so the output should be:

                    ```text
                    How many minutes is the journey?
                    That's 2 hours and 15 minutes.
                    ```
                    """,
                Input = ["135"],
                ExpectedOutput = "How many minutes is the journey?\nThat's 2 hours and 15 minutes.",
                MustContain = ["/ 60", "% 60"],
                Hint = "There are 60 minutes in an hour. The whole hours are minutes / 60, and the minutes left over are minutes % 60.",
                Solution = """
                    Console.WriteLine("How many minutes is the journey?");
                    int minutes = int.Parse(Console.ReadLine() ?? "");
                    int hours = minutes / 60;
                    int leftOver = minutes % 60;
                    Console.WriteLine($"That's {hours} hours and {leftOver} minutes.");
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the coin purse",
                Prompt = """
                    Without looking back, write a program that turns a pile of copper into gold, silver and copper. There are 100 copper in a silver and 100 silver in a gold, so 10000 copper make a gold.

                    The check types `123456`, so the output should be:

                    ```text
                    How much copper?
                    12 gold, 34 silver and 56 copper
                    ```
                    """,
                Input = ["123456"],
                ExpectedOutput = "How much copper?\n12 gold, 34 silver and 56 copper",
                MustContain = ["%"],
                Hint = "Gold is copper / 10000. The silver comes from what's left after the gold, (copper % 10000) / 100. The copper is copper % 100.",
                Solution = """
                    Console.WriteLine("How much copper?");
                    int copper = int.Parse(Console.ReadLine() ?? "");
                    int gold = copper / 10000;
                    int silver = (copper % 10000) / 100;
                    int leftOver = copper % 100;
                    Console.WriteLine($"{gold} gold, {silver} silver and {leftOver} copper");
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The dragon's turn",
                Prompt = """
                    Write a program that runs 9 turns of a fight with a for loop. On every third turn the dragon breathes fire; on the others it circles:

                    ```text
                    Turn 1: the dragon circles.
                    Turn 2: the dragon circles.
                    Turn 3: the dragon breathes fire!
                    Turn 4: the dragon circles.
                    Turn 5: the dragon circles.
                    Turn 6: the dragon breathes fire!
                    Turn 7: the dragon circles.
                    Turn 8: the dragon circles.
                    Turn 9: the dragon breathes fire!
                    ```
                    """,
                ExpectedOutput = "Turn 1: the dragon circles.\nTurn 2: the dragon circles.\nTurn 3: the dragon breathes fire!\nTurn 4: the dragon circles.\nTurn 5: the dragon circles.\nTurn 6: the dragon breathes fire!\nTurn 7: the dragon circles.\nTurn 8: the dragon circles.\nTurn 9: the dragon breathes fire!",
                MustContain = ["for (", "% 3"],
                Hint = "Every third turn is a turn that 3 goes into with nothing left over: turn % 3 == 0.",
                Solution = """
                    for (int turn = 1; turn <= 9; turn++)
                    {
                        if (turn % 3 == 0)
                        {
                            Console.WriteLine($"Turn {turn}: the dragon breathes fire!");
                        }
                        else
                        {
                            Console.WriteLine($"Turn {turn}: the dragon circles.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Round the clock",
                Prompt = """
                    The camp clock runs from 0 to 23. This program sets off at 22:00 and adds 5 hours, but it prints `27:00`. Use `%` so the clock goes back round past midnight:

                    ```text
                    You set off at 22:00.
                    You arrive at 3:00.
                    ```
                    """,
                StarterCode = """
                    int start = 22;
                    int arrive = start + 5;
                    Console.WriteLine($"You set off at {start}:00.");
                    Console.WriteLine($"You arrive at {arrive}:00.");
                    """,
                ExpectedOutput = "You set off at 22:00.\nYou arrive at 3:00.",
                MustContain = ["% 24"],
                MustNotContain = ["3:00."],
                Hint = "A day has 24 hours. The remainder after dividing by 24 is always between 0 and 23. Put brackets round the sum first.",
                Solution = """
                    int start = 22;
                    int arrive = (start + 5) % 24;
                    Console.WriteLine($"You set off at {start}:00.");
                    Console.WriteLine($"You arrive at {arrive}:00.");
                    """,
            },
            new Exercise
            {
                Id = "1.10.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The night watch",
                Prompt = """
                    Four companions take turns keeping watch: Ayla, Bram, Cole and Dara, then back to Ayla. Write a program with their names in an array, and a for loop over nights 1 to 6 that picks each night's name with `%`:

                    ```text
                    Night 1: Ayla keeps watch.
                    Night 2: Bram keeps watch.
                    Night 3: Cole keeps watch.
                    Night 4: Dara keeps watch.
                    Night 5: Ayla keeps watch.
                    Night 6: Bram keeps watch.
                    ```
                    """,
                ExpectedOutput = "Night 1: Ayla keeps watch.\nNight 2: Bram keeps watch.\nNight 3: Cole keeps watch.\nNight 4: Dara keeps watch.\nNight 5: Ayla keeps watch.\nNight 6: Bram keeps watch.",
                MustContain = ["%"],
                MustNotContain = ["Ayla keeps", "Bram keeps"],
                Hint = "Night 1 needs index 0, so start from night - 1. Then % names.Length keeps the index going 0, 1, 2, 3, 0, 1.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    for (int night = 1; night <= 6; night++)
                    {
                        string name = names[(night - 1) % names.Length];
                        Console.WriteLine($"Night {night}: {name} keeps watch.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.1.d1",
                Prompt = "This program should print `Average hit: 12.33`, but it prints `Average hit: 12.00`. Find out why, and fix it.",
                BrokenCode = """
                    int total = 10 + 15 + 12;
                    double average = total / 3;
                    Console.WriteLine($"Average hit: {average:F2}");
                    """,
                ExpectedOutput = "Average hit: 12.33",
                Hint = "Both sides of the / are ints, so it's integer division, and the fraction is gone before the answer reaches the double. Make one side a double.",
                Solution = """
                    int total = 10 + 15 + 12;
                    double average = total / 3.0;
                    Console.WriteLine($"Average hit: {average:F2}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.1.d2",
                Prompt = """
                    This program stops with `DivideByZeroException: Attempted to divide by zero.` The party is empty, so there's nobody to share with. Make it check first, and print this when the party is empty:

                    ```text
                    Nobody to share with.
                    ```

                    When there is a party, it should still print each share as it does now.
                    """,
                BrokenCode = """
                    int gold = 90;
                    int party = 0;
                    Console.WriteLine($"Each share: {gold / party}");
                    """,
                ExpectedOutput = "Nobody to share with.",
                Hint = "Before dividing, check whether party is 0 with an if. Only divide in the else.",
                Solution = """
                    int gold = 90;
                    int party = 0;
                    if (party == 0)
                    {
                        Console.WriteLine("Nobody to share with.");
                    }
                    else
                    {
                        Console.WriteLine($"Each share: {gold / party}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In C#, what is 23 / 4?",
                null,
                ["5", "5.75", "6", "3"],
                0,
                "Both are ints, so it's integer division. 4 goes into 23 five whole times, and the 3 left over is thrown away. It's never rounded up."),
            new QuizQuestion(
                "What is 23 % 4?",
                null,
                ["3", "5", "0.75", "4"],
                0,
                "% gives the remainder. Five 4s make 20, and 3 is left over."),
            new QuizQuestion(
                "Which condition is true at levels 5, 10, 15 and so on?",
                null,
                ["level % 5 == 0", "level / 5 == 0", "level % 5 == 5", "level / 5 == 1"],
                0,
                "A multiple of 5 leaves nothing over when divided by 5, so its remainder is 0. A remainder can never be 5 itself."),
            new QuizQuestion(
                "What happens when a program divides an int by a variable that holds 0?",
                null,
                ["It stops with a DivideByZeroException while it runs", "It prints 0", "It prints the number unchanged", "Nothing: the line is skipped"],
                0,
                "There's no answer, so the program stops with an exception. The compiler only catches it, as CS0020, when the 0 is written right there in the code."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(-7 / 2);",
                ["-3", "-4", "-3.5", "3"],
                0,
                "Integer division drops the fraction, and the answer moves towards zero: -3.5 becomes -3, not -4."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.1.c1", "What does integer division do with what's left over?", "It throws it away: 17 / 5 is 3. The answer is never rounded up."),
            new RecapCard("1.10.1.c2", "What does the % operator give?", "The remainder, what's left after dividing whole numbers: 17 % 5 is 2."),
            new RecapCard("1.10.1.c3", "How do you test whether a number is even?", "number % 2 == 0. An even number leaves nothing over when you divide it by 2."),
            new RecapCard("1.10.1.c4", "Why is double share = 17 / 5; equal to 3?", "The two ints are divided first, as integer division. Make one side a double, 17.0 / 5, to get 3.4."),
        ],
    };

    private static LessonContent OrderOfOperations() => new()
    {
        LessonId = "1.10.2",
        Concept = """
            What is `2 + 3 * 4`? Add first and it's 20; multiply first and it's 14. A program can't have two answers, so C# has a rule for which operator goes first. That rule is called **precedence**: which operators are worked out first. Lesson 1.2.2 gave you the start of it: `*` and `/` come before `+` and `-`. This lesson gives you the whole order, for every operator you know.

            **Why it matters.** Game formulas have several operators in a row: damage is attack plus a bonus, times a multiplier, minus armour. Get the order wrong, and every hit in the game is wrong, without a single error message.

            Think of a turn in a board game: roll, then move, then draw a card. Everyone follows the same order, so nobody argues about what happens. Precedence is that order for operators.

            **The smallest example:**

            ```
            Console.WriteLine(2 + 3 * 4);
            Console.WriteLine((2 + 3) * 4);
            ```

            ```text
            14
            20
            ```

            - In the first line, `*` goes first: 3 * 4 is 12, then 2 + 12 is 14.
            - In the second, the brackets go first: 2 + 3 is 5, then 5 * 4 is 20.

            **The same level goes left to right.** When two operators have the same precedence, C# works from left to right:

            - `20 - 5 - 3` is 20 - 5, which is 15, then 15 - 3, which is 12. It isn't 18.
            - `100 / 10 / 2` is 10 / 2, which is 5.
            - `7 / 2 * 2` is 6, not 7: with ints, 7 / 2 is 3 first, and 3 * 2 is 6.

            **The whole order.** From first to last, for the operators you've met:

            1. Anything in brackets, the innermost first.
            2. A minus sign in front of a value, as in `-damage`, and `!`.
            3. `*`, `/` and `%`.
            4. `+` and `-`.
            5. `<`, `>`, `<=` and `>=`.
            6. `==` and `!=`.
            7. `&&`.
            8. `||`.
            9. `??`.
            10. `=`, `+=` and the other assignments, last of all.

            So in `health - damage > 0`, the subtraction happens before the comparison. In `bool ready = level >= 5 && gold > 100;` the `&&` joins the two comparisons, not the numbers either side of it, and the answer is stored last of all.

            **Brackets win.** When you're not sure, add brackets. They cost nothing when the program runs, and they show the next reader exactly what you meant: `(attack - armour) * 2`.

            **Common traps:**

            - Averages: `a + b + c / 3` divides only c. Write `(a + b + c) / 3`.
            - Text: `"Total: " + 2 + 3` is `Total: 23`. The `+` goes left to right, and once the left side is text, `+` joins instead of adding. Write `"Total: " + (2 + 3)`, or use interpolation, `$"Total: {2 + 3}"`, which works out the sum inside the braces.
            - Percentages with ints: `done / total * 100` divides first, and 3 / 8 is 0, so you get 0. Multiply first: `done * 100 / total` is 37.

            **Common mistakes:**

            - Taking away from text: `"Health: " + health - damage` joins first, making text, then tries to take a number away from it. That's **CS0019**, `Operator '-' cannot be applied to operands of type 'string' and 'int'`. Put brackets round the maths.
            - `!` in front of a comparison: `!health > 0` applies `!` to health first, and health is an int, not a bool. That's **CS0023**, `Operator '!' cannot be applied to operand of type 'int'`. Write `!(health > 0)`, or more simply `health <= 0`.
            - A bracket without its partner: **CS1026**, `) expected`.
            """,
        UnderTheHood = """
            The order is settled once, when the compiler reads your code, not each time the program runs. Reading `2 + 3 * 4`, the compiler notes that the `*` belongs to 3 and 4, and that the `+` adds 2 to whatever the `*` gives. Brackets only change how the pieces are grouped. That's why they're free: by the time the program runs, there are no brackets left, just the operations in the right order.

            When every value is written in the code, the compiler goes further and works out the answer itself, following the same order. `2 + 3 * 4` goes into your program as the number 14.

            Precedence decides which operators go first. It doesn't change the order the values are fetched in: C# always works out the pieces of an expression from left to right. In `Attack() + Bonus() * 2`, where Attack and Bonus are methods of your own, Attack is called before Bonus, even though the `*` is done before the `+`. Most of the time you'll never notice, but it matters when a method also prints something.

            The full table has more levels, for operators you haven't met yet. The two in lesson 1.10.10, for example, have places of their own. Whenever you're unsure where an operator fits, brackets settle it.
            """,
        Examples =
        [
            new WorkedExample(
                "Multiply first",
                """
                int attack = 20;
                int bonus = 3;
                int damage = attack + bonus * 2;
                Console.WriteLine($"Damage: {damage}");
                int doubled = (attack + bonus) * 2;
                Console.WriteLine($"Doubled hit: {doubled}");
                """,
                """
                This prints `Damage: 26` and `Doubled hit: 46`.

                - In `attack + bonus * 2`, the `*` goes first: 3 * 2 is 6, then 20 + 6 is 26. Only the bonus is doubled.
                - In `(attack + bonus) * 2`, the brackets go first: 20 + 3 is 23, then 23 * 2 is 46. The whole hit is doubled.

                Both lines are correct C#. Which one is right depends on what the game's rule says, so the brackets are how you write the rule down.

                **Try this:** change the bonus to 10, and predict both answers before you run it.
                """),
            new WorkedExample(
                "Averages need brackets",
                """
                int first = 12;
                int second = 15;
                int third = 9;
                Console.WriteLine(first + second + third / 3);
                Console.WriteLine((first + second + third) / 3);
                """,
                """
                This prints `30`, then `12`.

                The first line divides only `third`: 9 / 3 is 3, and 12 + 15 + 3 is 30. That's not an average at all.

                The second line adds all three in brackets first, 36, and then divides by 3. That's the real average, 12.

                **Try this:** change third to 10. The average is now 37 / 3, and integer division gives 12 again. Lesson 1.10.1 shows why.
                """),
            new WorkedExample(
                "Text and numbers",
                """
                int sword = 15;
                int shield = 8;
                Console.WriteLine("Total: " + sword + shield);
                Console.WriteLine("Total: " + (sword + shield));
                Console.WriteLine($"Total: {sword + shield}");
                """,
                """
                This prints `Total: 158`, then `Total: 23` twice.

                - Line 3 goes left to right. `"Total: " + sword` joins first, making the text `Total: 15`. Then `+ shield` joins 8 onto that text, giving `Total: 158`.
                - Line 4 brackets the sum, so 15 + 8 is worked out first, and 23 is joined on.
                - Line 5 uses interpolation. The sum is inside the braces, so it's worked out before it goes into the text.

                **Try this:** change line 3 to `sword + shield + " in total"`. The numbers come first now, so they're added before any text appears.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(10 - 4 - 3);
                """,
                "What does this print?",
                ["3", "9", "-3", "17"],
                0,
                "Both operators are -, so they go left to right: 10 - 4 is 6, then 6 - 3 is 3. You'd only get 9 by doing 4 - 3 first."),
            new PredictQuestion(
                """
                Console.WriteLine(20 / 2 * 5);
                """,
                "What does this print?",
                ["50", "2", "20", "10"],
                0,
                "/ and * have the same precedence, so they go left to right: 20 / 2 is 10, then 10 * 5 is 50."),
            new PredictQuestion(
                """
                Console.WriteLine(2 + 8 / 2);
                """,
                "What does this print?",
                ["6", "5", "4", "10"],
                0,
                "/ goes before +: 8 / 2 is 4, then 2 + 4 is 6. To add first, you'd need (2 + 8) / 2."),
            new PredictQuestion(
                """
                Console.WriteLine("Gold: " + 5 + 5);
                """,
                "What does this print?",
                ["Gold: 55", "Gold: 10", "An error", "Gold: 5 5"],
                0,
                "+ goes left to right. \"Gold: \" + 5 is the text Gold: 5, and joining another 5 onto text gives Gold: 55."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Fix the average",
                Prompt = """
                    This program should print the average of three hits, but it prints `Average: 30`. Add brackets so it prints:

                    ```text
                    Average: 12
                    ```
                    """,
                StarterCode = """
                    int first = 12;
                    int second = 15;
                    int third = 9;
                    int average = first + second + third / 3;
                    Console.WriteLine($"Average: {average}");
                    """,
                ExpectedOutput = "Average: 12",
                MustContain = [") / 3"],
                Hint = "Only third is divided at the moment, because / goes before +. Bracket the three values so they're added first.",
                Solution = """
                    int first = 12;
                    int second = 15;
                    int third = 9;
                    int average = (first + second + third) / 3;
                    Console.WriteLine($"Average: {average}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Health from the formula",
                Prompt = """
                    A hero's health is 40, plus 14 for each level, plus 10 for each point of Vigour. Write a program with `level` set to 7 and `vigour` set to 4, that works out the health in one expression and prints:

                    ```text
                    Health: 178
                    ```

                    This one needs no brackets: think about why.
                    """,
                ExpectedOutput = "Health: 178",
                MustContain = ["* 14", "* 10"],
                MustNotContain = ["178"],
                Hint = "40 + level * 14 + vigour * 10. Both multiplications happen first, then the additions, left to right.",
                Solution = """
                    int level = 7;
                    int vigour = 4;
                    int health = 40 + level * 14 + vigour * 10;
                    Console.WriteLine($"Health: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Splitting the bill",
                Prompt = """
                    Two heroes buy 3 potions at 12 gold each, and pay 4 gold for delivery. They split the whole bill equally. Write a program with those four numbers in variables, that works out each hero's part in one expression and prints:

                    ```text
                    Each hero pays 20 gold.
                    ```
                    """,
                ExpectedOutput = "Each hero pays 20 gold.",
                MustNotContain = ["20 gold"],
                Hint = "The whole bill is potions * price + delivery. Bracket it, so all of it is divided by the number of heroes.",
                Solution = """
                    int potions = 3;
                    int price = 12;
                    int delivery = 4;
                    int heroes = 2;
                    int each = (potions * price + delivery) / heroes;
                    Console.WriteLine($"Each hero pays {each} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Quest progress",
                Prompt = """
                    This program should show how much of the quest log is done, as a percentage, but it prints `Quests done: 0%`. Change the order of the maths so it prints:

                    ```text
                    Quests done: 37%
                    ```
                    """,
                StarterCode = """
                    int done = 3;
                    int total = 8;
                    int percent = done / total * 100;
                    Console.WriteLine($"Quests done: {percent}%");
                    """,
                ExpectedOutput = "Quests done: 37%",
                MustContain = ["done * 100"],
                Hint = "Left to right, done / total comes first, and 3 / 8 is 0 with ints. Multiply by 100 first, then divide.",
                Solution = """
                    int done = 3;
                    int total = 8;
                    int percent = done * 100 / total;
                    Console.WriteLine($"Quests done: {percent}%");
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the tax collector",
                Prompt = """
                    Without looking back, write a program with `gold` set to 240. The tax collector takes 15 percent, which is `gold * 15 / 100`. Print the tax, and what's left:

                    ```text
                    Tax: 36 gold
                    Left: 204 gold
                    ```
                    """,
                ExpectedOutput = "Tax: 36 gold\nLeft: 204 gold",
                MustContain = ["15 / 100"],
                MustNotContain = ["36", "204"],
                Hint = "Keep the tax in a variable: gold * 15 / 100 multiplies first, so nothing is lost. What's left is gold - tax.",
                Solution = """
                    int gold = 240;
                    int tax = gold * 15 / 100;
                    Console.WriteLine($"Tax: {tax} gold");
                    Console.WriteLine($"Left: {gold - tax} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Joining with brackets",
                Prompt = """
                    Write a program with `sword` set to 15 and `shield` set to 8. Using `+` to join the text, not `$"..."`, print:

                    ```text
                    Total: 23 gold
                    ```
                    """,
                ExpectedOutput = "Total: 23 gold",
                MustContain = ["+ ("],
                MustNotContain = ["$\"", "23"],
                Hint = "Without brackets, + joins 15 and then 8 onto the text. Bracket sword + shield so the numbers are added first.",
                Solution = """
                    int sword = 15;
                    int shield = 8;
                    Console.WriteLine("Total: " + (sword + shield) + " gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Taking away from text",
                Prompt = """
                    This program won't run: the compiler reports **CS0019**, `Operator '-' cannot be applied to operands of type 'string' and 'int'`. Keep the `+`, and add brackets so it prints:

                    ```text
                    Health: 32
                    ```
                    """,
                StarterCode = """
                    int health = 50;
                    int damage = 18;
                    Console.WriteLine("Health: " + health - damage);
                    """,
                ExpectedOutput = "Health: 32",
                MustContain = ["+ ("],
                Hint = "Left to right, \"Health: \" + health is text first, and you can't take a number away from text. Bracket the subtraction.",
                Solution = """
                    int health = 50;
                    int damage = 18;
                    Console.WriteLine("Health: " + (health - damage));
                    """,
            },
            new Exercise
            {
                Id = "1.10.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Three kinds of hit",
                Prompt = """
                    Write a program that asks for an attack and an armour, then prints three kinds of hit:

                    - A normal hit is the attack minus the armour.
                    - A critical hit is twice the normal hit, plus 5.
                    - A glancing blow is half the normal hit, with integer division.

                    Work each one out from attack and armour in a single expression. The check types `30` and then `12`, so the output should be:

                    ```text
                    Attack?
                    Armour?
                    Normal hit: 18
                    Critical hit: 41
                    Glancing blow: 9
                    ```
                    """,
                Input = ["30", "12"],
                ExpectedOutput = "Attack?\nArmour?\nNormal hit: 18\nCritical hit: 41\nGlancing blow: 9",
                MustContain = [") * 2", ") / 2"],
                Hint = "Bracket attack - armour wherever the whole hit is doubled or halved: (attack - armour) * 2 + 5.",
                Solution = """
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine($"Normal hit: {attack - armour}");
                    Console.WriteLine($"Critical hit: {(attack - armour) * 2 + 5}");
                    Console.WriteLine($"Glancing blow: {(attack - armour) / 2}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.2.d1",
                Prompt = "A healing potion restores half of the hero's missing health. With 40 health out of 100, it should print `The potion restores 30 health.`, but it prints 80. Fix the order of the maths.",
                BrokenCode = """
                    int maxHealth = 100;
                    int health = 40;
                    int heal = maxHealth - health / 2;
                    Console.WriteLine($"The potion restores {heal} health.");
                    """,
                ExpectedOutput = "The potion restores 30 health.",
                Hint = "/ goes before -, so only health is halved. The missing health is maxHealth - health: bracket it before halving.",
                Solution = """
                    int maxHealth = 100;
                    int health = 40;
                    int heal = (maxHealth - health) / 2;
                    Console.WriteLine($"The potion restores {heal} health.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.2.d2",
                Prompt = "This program won't run: the compiler reports **CS0023**, `Operator '!' cannot be applied to operand of type 'int'`. Fix the condition so it prints `The hero has fallen.`",
                BrokenCode = """
                    int health = 0;
                    if (!health > 0)
                    {
                        Console.WriteLine("The hero has fallen.");
                    }
                    """,
                ExpectedOutput = "The hero has fallen.",
                Hint = "! goes before >, so it's applied to health on its own, and health is an int. Ask the question directly: is health 0 or less?",
                Solution = """
                    int health = 0;
                    if (health <= 0)
                    {
                        Console.WriteLine("The hero has fallen.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In a + b * c, which part is worked out first?",
                null,
                ["b * c", "a + b", "Whichever is written first", "It depends on the numbers"],
                0,
                "* has higher precedence than +, so b * c is worked out first and then added to a."),
            new QuizQuestion(
                "What is 20 - 5 - 3?",
                null,
                ["12", "18", "8", "22"],
                0,
                "Operators at the same level go left to right: 20 - 5 is 15, then 15 - 3 is 12."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(\"Total: \" + 2 + 3);",
                ["Total: 23", "Total: 5", "An error", "Total: 2 3"],
                0,
                "+ goes left to right. Once the left side is text, + joins: first 2, then 3. Brackets, \"Total: \" + (2 + 3), add first."),
            new QuizQuestion(
                "Why write (attack - armour) * 2 with brackets?",
                null,
                ["So the subtraction happens before the multiplication", "Brackets make the program run faster", "C# needs brackets round every subtraction", "So the answer is rounded"],
                0,
                "Without them, * goes first, and only the armour is doubled. Brackets make the subtraction happen first."),
            new QuizQuestion(
                "In health - damage > 0, what happens first?",
                null,
                ["The subtraction", "The comparison", "Both at once", "It's an error without brackets"],
                0,
                "Arithmetic comes before comparisons, so health - damage is worked out first, and then compared with 0."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.2.c1", "What is precedence?", "The order operators are worked out in. Brackets go first, then *, / and %, then + and -."),
            new RecapCard("1.10.2.c2", "What is 20 - 5 - 3, and why?", "12. Operators at the same level go from left to right: 20 - 5 first, then - 3."),
            new RecapCard("1.10.2.c3", "How do you write the average of a, b and c?", "(a + b + c) / 3. Without the brackets, only c is divided."),
            new RecapCard("1.10.2.c4", "Why does \"Total: \" + 2 + 3 give Total: 23?", "+ goes left to right, and once the left side is text it joins. Bracket the sum: \"Total: \" + (2 + 3)."),
        ],
    };

    private static LessonContent TheMathClass() => new()
    {
        LessonId = "1.10.3",
        Concept = """
            Some sums come up again and again in a game: the bigger of two numbers, keeping health between 0 and its maximum, the distance between two places on a map. You could build each one from operators and if statements, but you don't have to. C# comes with them ready-made and tested, in `Math`.

            **What Math is.** `Math` is a collection of methods for numbers that comes with C#, so it's always there. C# calls a named collection like this a class; lesson 1.13.1 shows how to make your own. You call its methods the way you call `Console.WriteLine`: `Math`, a dot, the method's name, and the arguments in brackets. Each one hands back a return value, so a call can go anywhere a number can: in a variable, in a sum, or in braces inside a string.

            Think of the tables at the back of a rulebook. Nobody works out the odds from scratch in the middle of a game. They look the answer up and carry on.

            **A hit that always does something:**

            ```
            int attack = 6;
            int armour = 10;
            int damage = Math.Max(attack - armour, 1);
            Console.WriteLine($"Damage: {damage}");
            ```

            ```text
            Damage: 1
            ```

            - `Math.Max` is the method that gives back the bigger of two numbers.
            - Its two arguments are `attack - armour`, which is -4, and 1.
            - The bigger of -4 and 1 is 1, so damage is 1. However thick the armour, every hit does at least 1.

            **The methods you'll use most:**

            - `Math.Max(a, b)` gives the bigger of two values, and `Math.Min(a, b)` the smaller. Watch out: `Math.Max(damage, 1)` means "at least 1", and `Math.Min(health, maxHealth)` means "at most maxHealth". The names feel backwards in those jobs, so read them slowly.
            - `Math.Clamp(value, low, high)` keeps a value between two limits: `Math.Clamp(morale, 0, 100)` is never below 0 or above 100.
            - `Math.Abs(x)` gives the distance from zero, never negative: `Math.Abs(-12)` is 12. So `Math.Abs(a - b)` is how far apart a and b are, whichever is bigger.
            - `Math.Pow(x, y)` multiplies x by itself y times: `Math.Pow(2, 3)` is 2 × 2 × 2, which is 8.
            - `Math.Sqrt(x)` is the square root: the number that, multiplied by itself, gives x. `Math.Sqrt(25)` is 5.
            - `Math.Floor(x)` rounds a double down, `Math.Ceiling(x)` rounds it up, and `Math.Round(x)` goes to the nearest whole number.
            - `Math.PI` is the number pi, 3.141592653589793. It's a value, not a method, so it has no brackets.

            **What comes back:**

            1. Max, Min, Clamp and Abs give back the type you give them: ints in, an int out. Give them a double, and you get a double.
            2. Pow and Sqrt always give back a double. So do Floor, Ceiling and Round when you give them a double.
            3. A double that happens to be whole prints without a point, so `Math.Sqrt(25)` prints `5`.

            **Halves go to the even number.** `Math.Round(2.5)` is 2, but `Math.Round(3.5)` is 4. That surprises nearly everyone. Lesson 1.10.8 explains why, and shows how to choose another way.

            **Common mistakes:**

            - A double answer stored in an int: `int bonus = Math.Pow(2, 3);` is **CS0266**, `Cannot implicitly convert type 'double' to 'int'`, even though 8 is whole. Store it in a double. Lesson 1.11.4 shows how to turn a double into an int.
            - Leaving off `Math.`: `Max(a, b)` on its own is **CS0103**, `The name 'Max' does not exist in the current context`.
            - A wrong capital: `Math.max` is **CS0117**, `'Math' does not contain a definition for 'max'`.
            - The wrong number of arguments: `Math.Max(a, b, c)` is **CS1501**, `No overload for method 'Max' takes 3 arguments`. For three values, put one call inside another: `Math.Max(a, Math.Max(b, c))`.
            - Max where you meant Min. It compiles, and does the opposite of what you wanted.
            """,
        UnderTheHood = """
            Many of Math's methods are a few lines of C# you could write yourself. `Math.Max(a, b)` does what an if statement would: if a is bigger, hand back a, otherwise hand back b. `Math.Abs(x)` hands back x, or -x if x is negative. Using Math's versions saves you writing them, and testing them, again and again.

            Others are harder. A square root can't be worked out with a simple sum, but processors have an instruction for it, which `Math.Sqrt` can use. That's far faster than any loop you could write.

            Why does Max give back an int for ints and a double for doubles? Because there isn't just one Max. Math has a Max for ints, a Max for doubles, and more for types you'll meet soon, all with the same name. C# picks the one that matches the arguments you give it. Lesson 1.13.2 shows how to write methods like that.

            Pow has only one version, for doubles, because powers quickly stop being whole numbers: `Math.Pow(2, -1)` is 0.5, a half, and a power of 0.5 is a square root.
            """,
        Examples =
        [
            new WorkedExample(
                "At least, and at most",
                """
                int health = 85;
                int maxHealth = 100;
                int potion = 30;
                health = Math.Min(health + potion, maxHealth);
                Console.WriteLine($"Health: {health}/{maxHealth}");

                int attack = 6;
                int armour = 10;
                int damage = Math.Max(attack - armour, 1);
                Console.WriteLine($"Damage: {damage}");
                """,
                """
                This prints `Health: 100/100` and `Damage: 1`.

                - 85 + 30 is 115, and the smaller of 115 and 100 is 100. Math.Min sets a ceiling: health can't go over the maximum.
                - 6 - 10 is -4, and the bigger of -4 and 1 is 1. Math.Max sets a floor: damage can't go below 1.

                **Try this:** change the potion to 10. Now 95 is the smaller, so health is 95.
                """),
            new WorkedExample(
                "Limits and distances",
                """
                int morale = 90;
                morale = Math.Clamp(morale + 25, 0, 100);
                Console.WriteLine($"Morale: {morale}");
                morale = Math.Clamp(morale - 130, 0, 100);
                Console.WriteLine($"Morale: {morale}");

                int you = 3;
                int wolf = 11;
                Console.WriteLine($"The wolf is {Math.Abs(wolf - you)} steps away.");
                """,
                """
                This prints `Morale: 100`, `Morale: 0` and `The wolf is 8 steps away.`

                - 90 + 25 is 115, which Clamp brings down to the top limit, 100.
                - 100 - 130 is -30, which Clamp brings up to the bottom limit, 0.
                - 11 - 3 is 8. `Math.Abs` means the answer would still be 8 if the wolf and you swapped places, because the distance from zero of -8 is 8.

                **Try this:** move the wolf to 1. The sum is now 1 - 3, but the distance still comes out positive.
                """),
            new WorkedExample(
                "Roots, powers and rounding up",
                """
                double distance = Math.Sqrt(6 * 6 + 8 * 8);
                Console.WriteLine($"Distance to the tower: {distance} miles");

                double xpNeeded = 200 * Math.Pow(1.1, 3);
                Console.WriteLine($"XP for level 4: {xpNeeded:F0}");

                int potions = 23;
                double bags = Math.Ceiling(potions / 5.0);
                Console.WriteLine($"Bags needed: {bags}");
                """,
                """
                This prints `Distance to the tower: 10 miles`, `XP for level 4: 266` and `Bags needed: 5`.

                - The tower is 6 miles east and 8 miles north. The straight-line distance is the square root of 6 × 6 + 8 × 8, which is the square root of 100: 10.
                - Each level needs 10% more XP than the one before, so three levels up from 200 is 200 × 1.1 × 1.1 × 1.1, about 266.2. F0 shows it with no decimal places.
                - 23 potions, 5 to a bag, is 4.6 bags. You can't carry 0.6 of a bag, so Ceiling rounds up to 5. With `/ 5.0`, the division keeps its fraction; with `/ 5`, integer division would give 4 before Ceiling ever saw it.

                **Try this:** change the potions to 25. Exactly 5 bags, and Ceiling leaves a whole number as it is.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Math.Max(3, 8));
                """,
                "What does this print?",
                ["8", "3", "11", "True"],
                0,
                "Math.Max gives back the bigger of its two arguments: 8."),
            new PredictQuestion(
                """
                int health = 130;
                Console.WriteLine(Math.Min(health, 100));
                """,
                "What does this print?",
                ["100", "130", "30", "230"],
                0,
                "Math.Min gives back the smaller of the two, so it acts as a ceiling: 130 is brought down to 100."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Ceiling(7.1));
                """,
                "What does this print?",
                ["8", "7", "7.1", "8.0"],
                0,
                "Ceiling always rounds up, even for .1. The answer is a double, 8, which prints without a point."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Abs(4 - 15));
                """,
                "What does this print?",
                ["11", "-11", "19", "4"],
                0,
                "4 - 15 is -11, and Math.Abs gives the distance from zero, which is never negative: 11."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.3.e1",
                Tier = ExerciseTier.Core,
                Title = "At least 1 damage",
                Prompt = """
                    This program prints `Damage: -4`, because the armour is thicker than the attack. Use `Math.Max` so every hit does at least 1 damage:

                    ```text
                    Damage: 1
                    ```
                    """,
                StarterCode = """
                    int attack = 6;
                    int armour = 10;
                    int damage = attack - armour;
                    Console.WriteLine($"Damage: {damage}");
                    """,
                ExpectedOutput = "Damage: 1",
                MustContain = ["Math.Max("],
                Hint = "Math.Max(attack - armour, 1) gives the bigger of the two: the real damage, or 1 when the real damage is smaller.",
                Solution = """
                    int attack = 6;
                    int armour = 10;
                    int damage = Math.Max(attack - armour, 1);
                    Console.WriteLine($"Damage: {damage}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Healing has a limit",
                Prompt = """
                    Write a program where a hero with 50 health out of 100 drinks two potions, each healing 30. Use `Math.Min` so health never goes over the maximum, and print the health after each potion:

                    ```text
                    Health: 80/100
                    Health: 100/100
                    ```
                    """,
                ExpectedOutput = "Health: 80/100\nHealth: 100/100",
                MustContain = ["Math.Min("],
                MustNotContain = ["80/", "100/"],
                Hint = "After each potion: health = Math.Min(health + 30, maxHealth). Then print health and maxHealth in braces.",
                Solution = """
                    int health = 50;
                    int maxHealth = 100;
                    int potion = 30;
                    health = Math.Min(health + potion, maxHealth);
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    health = Math.Min(health + potion, maxHealth);
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e3",
                Tier = ExerciseTier.Core,
                Title = "How far apart",
                Prompt = """
                    Ayla stands at 3 on the road, and the wolf at 11. Write a program with those two positions in variables, that uses `Math.Abs` to print the distance both ways round:

                    ```text
                    From Ayla to the wolf: 8 steps
                    From the wolf to Ayla: 8 steps
                    ```
                    """,
                ExpectedOutput = "From Ayla to the wolf: 8 steps\nFrom the wolf to Ayla: 8 steps",
                MustContain = ["Math.Abs("],
                MustNotContain = ["8 steps"],
                Hint = "wolf - ayla is 8 and ayla - wolf is -8. Math.Abs turns both into 8.",
                Solution = """
                    int ayla = 3;
                    int wolf = 11;
                    Console.WriteLine($"From Ayla to the wolf: {Math.Abs(wolf - ayla)} steps");
                    Console.WriteLine($"From the wolf to Ayla: {Math.Abs(ayla - wolf)} steps");
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Enough bags",
                Prompt = """
                    You have 23 potions, and a bag holds 5. Write a program that uses `Math.Ceiling` to work out how many bags you need, so that no potion is left behind:

                    ```text
                    Bags needed: 5
                    ```
                    """,
                ExpectedOutput = "Bags needed: 5",
                MustContain = ["Math.Ceiling("],
                MustNotContain = ["needed: 5"],
                Hint = "Divide by 5.0, not 5, so the answer keeps its fraction: 4.6. Then Math.Ceiling rounds it up.",
                Solution = """
                    int potions = 23;
                    double bags = Math.Ceiling(potions / 5.0);
                    Console.WriteLine($"Bags needed: {bags}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: distance on the map",
                Prompt = """
                    Without looking back, write a program that works out the straight-line distance from a camp at (2, 3) to a tower at (8, 11). Find how far apart they are across (dx) and up (dy); the distance is the square root of dx × dx + dy × dy.

                    ```text
                    Distance: 10
                    ```
                    """,
                ExpectedOutput = "Distance: 10",
                MustContain = ["Math.Sqrt("],
                MustNotContain = ["Distance: 10"],
                Hint = "dx is 8 - 2 and dy is 11 - 3. Math.Sqrt(dx * dx + dy * dy) gives back a double.",
                Solution = """
                    int campX = 2;
                    int campY = 3;
                    int towerX = 8;
                    int towerY = 11;
                    int dx = towerX - campX;
                    int dy = towerY - campY;
                    double distance = Math.Sqrt(dx * dx + dy * dy);
                    Console.WriteLine($"Distance: {distance}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Morale stays in range",
                Prompt = """
                    The party's morale starts at 80 and must stay between 0 and 100. Write a program with the changes `[35, -150, 40]` in an array. For each change, add it and use `Math.Clamp` to keep morale in range, then print it:

                    ```text
                    Morale: 100
                    Morale: 0
                    Morale: 40
                    ```
                    """,
                ExpectedOutput = "Morale: 100\nMorale: 0\nMorale: 40",
                MustContain = ["Math.Clamp("],
                MustNotContain = ["Morale: 100", "Morale: 0"],
                Hint = "A foreach loop over the changes. Inside: morale = Math.Clamp(morale + change, 0, 100); then print it.",
                Solution = """
                    int morale = 80;
                    int[] changes = [35, -150, 40];
                    foreach (int change in changes)
                    {
                        morale = Math.Clamp(morale + change, 0, 100);
                        Console.WriteLine($"Morale: {morale}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The XP curve",
                Prompt = """
                    Each level needs 10% more XP than the one before. Level 1 needs 200, level 2 needs 200 × 1.1, level 3 needs 200 × 1.1 × 1.1, and so on, so level n needs `200 * Math.Pow(1.1, n - 1)`. Write a program that prints levels 1 to 5, with no decimal places:

                    ```text
                    Level 1: 200 XP
                    Level 2: 220 XP
                    Level 3: 242 XP
                    Level 4: 266 XP
                    Level 5: 293 XP
                    ```
                    """,
                ExpectedOutput = "Level 1: 200 XP\nLevel 2: 220 XP\nLevel 3: 242 XP\nLevel 4: 266 XP\nLevel 5: 293 XP",
                MustContain = ["Math.Pow("],
                Hint = "A for loop over the levels. Pow gives back a double, so store the XP in a double and show it with :F0.",
                Solution = """
                    for (int level = 1; level <= 5; level++)
                    {
                        double xp = 200 * Math.Pow(1.1, level - 1);
                        Console.WriteLine($"Level {level}: {xp:F0} XP");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A fair fight",
                Prompt = """
                    A wolf with 30 health and 8 armour takes four attacks: `[14, 6, 22, 9]`. Write a program where each hit does the attack minus the armour, but always at least 1, and the wolf's health never goes below 0. Keep track of the biggest hit with `Math.Max` too:

                    ```text
                    Hit for 6. Wolf health: 24
                    Hit for 1. Wolf health: 23
                    Hit for 14. Wolf health: 9
                    Hit for 1. Wolf health: 8
                    Biggest hit: 14
                    ```
                    """,
                ExpectedOutput = "Hit for 6. Wolf health: 24\nHit for 1. Wolf health: 23\nHit for 14. Wolf health: 9\nHit for 1. Wolf health: 8\nBiggest hit: 14",
                MustContain = ["Math.Max("],
                MustNotContain = ["Biggest hit: 14"],
                Hint = "In a foreach loop: damage = Math.Max(attack - armour, 1), health = Math.Max(health - damage, 0), biggest = Math.Max(biggest, damage).",
                Solution = """
                    int[] attacks = [14, 6, 22, 9];
                    int armour = 8;
                    int health = 30;
                    int biggest = 0;
                    foreach (int attack in attacks)
                    {
                        int damage = Math.Max(attack - armour, 1);
                        health = Math.Max(health - damage, 0);
                        biggest = Math.Max(biggest, damage);
                        Console.WriteLine($"Hit for {damage}. Wolf health: {health}");
                    }
                    Console.WriteLine($"Biggest hit: {biggest}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.3.d1",
                Prompt = "A hero with 50 health drinks a potion that heals 20, so this should print `Health: 70/100`. It prints `Health: 100/100` instead. Find the mix-up.",
                BrokenCode = """
                    int health = 50;
                    int maxHealth = 100;
                    int heal = 20;
                    health = Math.Max(health + heal, maxHealth);
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    """,
                ExpectedOutput = "Health: 70/100",
                Hint = "The bigger of 70 and 100 is 100. To keep health at most maxHealth, you want the smaller of the two.",
                Solution = """
                    int health = 50;
                    int maxHealth = 100;
                    int heal = 20;
                    health = Math.Min(health + heal, maxHealth);
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.3.d2",
                Prompt = "This program won't run: the compiler reports **CS0266**, `Cannot implicitly convert type 'double' to 'int'`. Fix it so it prints `Bonus: 8`.",
                BrokenCode = """
                    int level = 3;
                    int bonus = Math.Pow(2, level);
                    Console.WriteLine($"Bonus: {bonus}");
                    """,
                ExpectedOutput = "Bonus: 8",
                Hint = "Math.Pow always gives back a double, even when the answer is whole. Give the variable a type that can hold it.",
                Solution = """
                    int level = 3;
                    double bonus = Math.Pow(2, level);
                    Console.WriteLine($"Bonus: {bonus}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Math.Max(damage, 1) make sure of?",
                null,
                ["That damage is at least 1", "That damage is at most 1", "That damage is exactly 1", "That damage has 1 decimal place"],
                0,
                "Max gives back the bigger value, so anything below 1 becomes 1, and anything above 1 stays as it is."),
            new QuizQuestion(
                "Which keeps morale between 0 and 100?",
                null,
                ["Math.Clamp(morale, 0, 100)", "Math.Max(morale, 100)", "Math.Abs(morale - 100)", "Math.Round(morale, 100)"],
                0,
                "Clamp takes a value and two limits, and brings the value inside them."),
            new QuizQuestion(
                "What type does Math.Sqrt give back?",
                null,
                ["A double, always", "An int, when you give it an int", "Whatever type you give it", "A string"],
                0,
                "Sqrt and Pow always give back a double, because their answers are so often fractions."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(Math.Floor(9.99));",
                ["9", "10", "9.99", "9.9"],
                0,
                "Floor always rounds down, however close the number is to the next one up."),
            new QuizQuestion(
                "Why is int bonus = Math.Pow(2, 3); an error?",
                null,
                ["Pow gives back a double, and C# won't put a double in an int for you", "2 to the power of 3 isn't a whole number", "Pow needs three arguments", "Math must be written in small letters"],
                0,
                "It's CS0266. The answer, 8, is whole, but its type is double. Store it in a double instead."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.3.c1", "What's the difference between Math.Max and Math.Min?", "Max gives back the bigger of two values, Min the smaller. Math.Max(damage, 1) means at least 1; Math.Min(health, maxHealth) means at most maxHealth."),
            new RecapCard("1.10.3.c2", "How do you keep a value between two limits?", "Math.Clamp(value, low, high), such as Math.Clamp(morale, 0, 100)."),
            new RecapCard("1.10.3.c3", "What type do Math.Pow and Math.Sqrt give back?", "Always a double, even when the answer is a whole number."),
            new RecapCard("1.10.3.c4", "How do you round a double up, or down?", "Math.Ceiling rounds up and Math.Floor rounds down. Both give back a double."),
        ],
    };

    private static LessonContent MoreWholeNumberTypes() => new()
    {
        LessonId = "1.10.4",
        Concept = """
            An int holds whole numbers up to 2,147,483,647: just over two billion. That's plenty for health, gold and levels. But some numbers grow bigger, such as all the gold in a kingdom's treasury, or the time you've played, counted in thousandths of a second. Others are always small, such as a colour's brightness from 0 to 255. C# has other whole-number types for both.

            **Every type has a range.** A type's **range** is the smallest and largest values it can hold. Each type keeps its values in a fixed amount of memory, and more memory means a wider range.

            Think of the distance counter in a car. With 4 digits, it counts up to 9,999; with 6 digits, up to 999,999. More digits, more room.

            **The four you'll meet most:**

            - `byte`: 0 to 255.
            - `short`: -32,768 to 32,767.
            - `int`: -2,147,483,648 to 2,147,483,647, about 2.1 billion either way.
            - `long`: about 9.2 quintillion either way. The top is 9,223,372,036,854,775,807, which is 19 digits.

            **A program with a long:**

            ```
            long kingdomGold = 5000000000;
            Console.WriteLine($"Gold in the kingdom: {kingdomGold}");
            Console.WriteLine($"Biggest int: {int.MaxValue}");
            ```

            ```text
            Gold in the kingdom: 5000000000
            Biggest int: 2147483647
            ```

            - `long` is declared like an int: the type, the name, `=` and a value.
            - A whole number written in code is an int if it fits. If it doesn't, C# picks a bigger type that can hold it, so 5000000000 becomes a long. You can also write a capital L after any whole number to make it a long: `25L`.
            - `int.MaxValue` is the largest value an int can hold. Every whole-number type has a MaxValue and a MinValue: `byte.MaxValue` is 255, and `long.MinValue` is the most negative long.

            **Types that can't go below zero.** A type that holds only zero and positive numbers is **unsigned**. It uses the room a minus sign would need for bigger positive numbers instead. `byte` is unsigned. So are `ushort`, `uint` and `ulong`, the unsigned partners of short, int and long. And `sbyte` is byte's partner that can be negative, from -128 to 127. You'll rarely need these four: they're mostly for raw data.

            **Which to choose:**

            1. `int` for whole numbers, unless you have a reason not to. It's what C# expects nearly everywhere.
            2. `long` when a number might pass two billion: totals over a whole game, money across a world, or time in thousandths of a second.
            3. `byte` for small raw values from 0 to 255, such as the red, green and blue of a colour.
            4. `short` hardly ever. You'll meet it when a file format asks for one.

            **Smaller fits into bigger.** Every int fits in a long, so `long total = gold;` works when gold is an int. The other way round doesn't, because a long might be too big for an int.

            **Maths happens in the type of the values.** Two ints give an int answer, even when you store it in a long. If that int answer is too big for an int, it goes wrong before it ever reaches the long; lesson 1.10.7 shows how. Make one of the values a long first, and the maths is done with longs. Maths on bytes and shorts gives an int answer too.

            **Common mistakes:**

            - A number too big for its type: `byte level = 300;` is **CS0031**, `Constant value '300' cannot be converted to a 'byte'`.
            - A long stored in an int: `int stars = 5000000000;` is **CS0266**, `Cannot implicitly convert type 'long' to 'int'`. The number is a long, so the variable must be one too.
            - Adding two bytes into a byte: `byte total = a + b;` is **CS0266**, `Cannot implicitly convert type 'int' to 'byte'`, because the answer is an int. Store it in an int.
            """,
        UnderTheHood = """
            Each type takes a fixed amount of memory, measured in bytes. That's where the byte type gets its name: it takes exactly one. A short takes 2 bytes, an int 4 and a long 8.

            One byte of memory can be set in 256 different ways, so the byte type has 256 values: 0 to 255. Two bytes can be set in 256 × 256 = 65,536 ways. The short type shares those between negative numbers, zero and positive numbers: -32,768 to 32,767. There's one more negative than positive because zero takes one of the places on the positive side. An int's 4 bytes give about 4.3 billion ways, shared the same way, which is where 2,147,483,647 comes from.

            Why not use long for everything? Memory, mostly. A million longs take twice the memory of a million ints. And the rest of C# is built around int: an array's Length is an int, and so is the counter in nearly every for loop. Picking int keeps everything the same type, with nothing to convert.

            Why does adding two bytes give an int? The processor does its whole-number maths on at least 4 bytes at a time, so small values are widened to ints before they're added. C# is honest about it, and makes the answer an int.
            """,
        Words =
        [
            new GlossaryWord("unsigned", "Holding only zero and positive whole numbers. byte, ushort, uint and ulong are unsigned types."),
        ],
        Examples =
        [
            new WorkedExample(
                "How big is each type?",
                """
                Console.WriteLine($"byte: {byte.MinValue} to {byte.MaxValue}");
                Console.WriteLine($"short: {short.MinValue} to {short.MaxValue}");
                Console.WriteLine($"int: {int.MinValue} to {int.MaxValue}");
                Console.WriteLine($"long: {long.MinValue} to {long.MaxValue}");
                """,
                """
                This prints each type's range:

                ```text
                byte: 0 to 255
                short: -32768 to 32767
                int: -2147483648 to 2147483647
                long: -9223372036854775808 to 9223372036854775807
                ```

                MinValue and MaxValue belong to each type, so you write the type, a dot and the name, just as you write `int.Parse`. You never need to remember the numbers: ask the type.

                **Try this:** add a line for `uint`. Its MinValue is 0, and its MaxValue is about twice int's.
                """),
            new WorkedExample(
                "The kingdom's treasury",
                """
                long treasury = 0;
                int[] taxes = [900000000, 850000000, 1200000000, 1100000000];
                foreach (int tax in taxes)
                {
                    treasury += tax;
                }
                Console.WriteLine($"Treasury: {treasury} gold");
                Console.WriteLine($"Too big for an int? {treasury > int.MaxValue}");
                """,
                """
                This prints `Treasury: 4050000000 gold` and `Too big for an int? True`.

                - Each year's tax fits in an int, so the array holds ints.
                - The total doesn't fit in an int, so it's kept in a long. `treasury += tax` adds an int to a long, and the maths is done with longs.
                - `treasury > int.MaxValue` compares the long with the biggest int: true.

                **Try this:** change `long treasury` to `int treasury`. There's no error, but the treasury comes out negative, because the total went past the top of an int's range. Lesson 1.10.7 shows what happened.
                """),
            new WorkedExample(
                "Colours in bytes",
                """
                byte red = 255;
                byte green = 140;
                byte blue = 0;
                Console.WriteLine($"Ember orange is {red}, {green}, {blue}.");
                int brightness = red + green + blue;
                Console.WriteLine($"Total brightness: {brightness}");
                """,
                """
                This prints `Ember orange is 255, 140, 0.` and `Total brightness: 395`.

                Screens mix every colour from red, green and blue, each from 0 to 255, so a byte is a perfect fit for each one.

                Adding bytes gives an int, which is why brightness is an int. That's lucky here: 395 wouldn't fit in a byte.

                **Try this:** set green to 256. The compiler reports CS0031, because 256 is outside a byte's range.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(byte.MaxValue);
                """,
                "What does this print?",
                ["255", "256", "127", "65535"],
                0,
                "A byte holds 0 to 255. There are 256 values, but 0 is one of them, so the biggest is 255."),
            new PredictQuestion(
                """
                long stars = 6000000000;
                int moons = 3;
                long total = stars + moons;
                Console.WriteLine(total);
                """,
                "What does this print?",
                ["6000000003", "An error: an int can't be added to a long", "3", "6000000000"],
                0,
                "An int fits in a long, so moons joins the maths as a long, and the answer is a long."),
            new PredictQuestion(
                """
                long x = int.MaxValue;
                x = x + 1;
                Console.WriteLine(x);
                """,
                "What does this print?",
                ["2147483648", "-2147483648", "An error", "2147483647"],
                0,
                "x is a long, so x + 1 is done with longs, and a long has plenty of room for one more than the biggest int."),
            new PredictQuestion(
                """
                byte level = 300;
                Console.WriteLine(level);
                """,
                "What happens?",
                ["Error CS0031: 300 doesn't fit in a byte", "It prints 255", "It prints 44", "It prints 300"],
                0,
                "300 is outside a byte's range, 0 to 255, and the compiler can see that from the code, so the program never runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Too many stars",
                Prompt = """
                    This program won't run: the compiler reports **CS0266**, `Cannot implicitly convert type 'long' to 'int'`. Change the variable's type so it prints:

                    ```text
                    Stars: 5000000000
                    ```
                    """,
                StarterCode = """
                    int stars = 5000000000;
                    Console.WriteLine($"Stars: {stars}");
                    """,
                ExpectedOutput = "Stars: 5000000000",
                MustContain = ["long "],
                Hint = "5000000000 is too big for an int, so C# makes it a long. The variable has to be a long to hold it.",
                Solution = """
                    long stars = 5000000000;
                    Console.WriteLine($"Stars: {stars}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Ask the type",
                Prompt = """
                    Write a program that prints the ranges of byte and short, using their MinValue and MaxValue rather than typing the numbers:

                    ```text
                    byte: 0 to 255
                    short: -32768 to 32767
                    ```
                    """,
                ExpectedOutput = "byte: 0 to 255\nshort: -32768 to 32767",
                MustContain = ["MinValue", "MaxValue"],
                MustNotContain = ["255", "32767"],
                Hint = "byte.MinValue and byte.MaxValue go in braces in an interpolated string. short works the same way.",
                Solution = """
                    Console.WriteLine($"byte: {byte.MinValue} to {byte.MaxValue}");
                    Console.WriteLine($"short: {short.MinValue} to {short.MaxValue}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The royal treasury",
                Prompt = """
                    The royal treasury has 3 vaults, each holding 900000000 gold. Write a program that keeps one vault's gold in a long, works out the total by multiplying, and prints:

                    ```text
                    Each vault: 900000000 gold
                    Treasury: 2700000000 gold
                    ```
                    """,
                ExpectedOutput = "Each vault: 900000000 gold\nTreasury: 2700000000 gold",
                MustContain = ["long "],
                MustNotContain = ["2700000000"],
                Hint = "Declare long vault = 900000000;. Because vault is a long, vault * 3 is done with longs, and the answer fits.",
                Solution = """
                    long vault = 900000000;
                    long treasury = vault * 3;
                    Console.WriteLine($"Each vault: {vault} gold");
                    Console.WriteLine($"Treasury: {treasury} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Will it fit in a byte?",
                Prompt = """
                    Write a program that asks for a whole number and says whether it fits in a byte. Use `byte.MinValue` and `byte.MaxValue` for the limits.

                    The check types `300`, so the output should be:

                    ```text
                    Pick a number:
                    300 doesn't fit in a byte.
                    ```

                    For a number such as 200, it should print `200 fits in a byte.`
                    """,
                Input = ["300"],
                ExpectedOutput = "Pick a number:\n300 doesn't fit in a byte.",
                MustContain = ["byte.MaxValue", "byte.MinValue"],
                Hint = "Read an int. It fits when it's >= byte.MinValue && <= byte.MaxValue.",
                Solution = """
                    Console.WriteLine("Pick a number:");
                    int number = int.Parse(Console.ReadLine() ?? "");
                    if (number >= byte.MinValue && number <= byte.MaxValue)
                    {
                        Console.WriteLine($"{number} fits in a byte.");
                    }
                    else
                    {
                        Console.WriteLine($"{number} doesn't fit in a byte.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: sand on the shore",
                Prompt = """
                    Without looking back, write a program that keeps 9000000000 grains of sand in a variable of the right type, then prints it, and whether it's bigger than the biggest int:

                    ```text
                    Grains of sand: 9000000000
                    Bigger than an int can hold? True
                    ```
                    """,
                ExpectedOutput = "Grains of sand: 9000000000\nBigger than an int can hold? True",
                MustContain = ["int.MaxValue"],
                MustNotContain = ["True"],
                Hint = "The number needs a long. Compare it with int.MaxValue using >, and put the comparison in braces.",
                Solution = """
                    long grains = 9000000000;
                    Console.WriteLine($"Grains of sand: {grains}");
                    Console.WriteLine($"Bigger than an int can hold? {grains > int.MaxValue}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Time played",
                Prompt = """
                    Write a program that asks how many hours you've played, and prints the time in thousandths of a second: hours × 60 × 60 × 1000. Keep the hours in a long, so all the maths is done with longs.

                    The check types `2000`, so the output should be:

                    ```text
                    Hours played?
                    That's 7200000000 thousandths of a second.
                    ```
                    """,
                Input = ["2000"],
                ExpectedOutput = "Hours played?\nThat's 7200000000 thousandths of a second.",
                MustContain = ["long "],
                Hint = "long hours = int.Parse(...) works, because every int fits in a long. Then hours * 60 * 60 * 1000 is done with longs.",
                Solution = """
                    Console.WriteLine("Hours played?");
                    long hours = int.Parse(Console.ReadLine() ?? "");
                    long thousandths = hours * 60 * 60 * 1000;
                    Console.WriteLine($"That's {thousandths} thousandths of a second.");
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Bytes add up to an int",
                Prompt = """
                    This program won't run: the compiler reports **CS0266**, `Cannot implicitly convert type 'int' to 'byte'`, on line 3. Keep arrows and bolts as bytes, and change only the total, so it prints:

                    ```text
                    Ammunition: 35
                    ```
                    """,
                StarterCode = """
                    byte arrows = 20;
                    byte bolts = 15;
                    byte total = arrows + bolts;
                    Console.WriteLine($"Ammunition: {total}");
                    """,
                ExpectedOutput = "Ammunition: 35",
                MustContain = ["byte arrows", "byte bolts", "int total"],
                Hint = "Adding two bytes gives an int. Store the answer in a type it fits in.",
                Solution = """
                    byte arrows = 20;
                    byte bolts = 15;
                    int total = arrows + bolts;
                    Console.WriteLine($"Ammunition: {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The dragon's hoard",
                Prompt = """
                    A dragon's hoard starts at 1 gold on day 1 and doubles every day. Write a program that keeps the hoard in a long and goes through days 1 to 40. Print the hoard on every tenth day, and remember the first day the hoard was bigger than an int can hold:

                    ```text
                    Day 10: 512 gold
                    Day 20: 524288 gold
                    Day 30: 536870912 gold
                    Day 40: 549755813888 gold
                    An int would have run out on day 32.
                    ```
                    """,
                ExpectedOutput = "Day 10: 512 gold\nDay 20: 524288 gold\nDay 30: 536870912 gold\nDay 40: 549755813888 gold\nAn int would have run out on day 32.",
                MustContain = ["long ", "int.MaxValue"],
                MustNotContain = ["549755813888", "day 32"],
                Hint = "Start firstTooBig at 0. Each day: if it's still 0 and hoard > int.MaxValue, set it to the day; print on days where day % 10 == 0; then double the hoard.",
                Solution = """
                    long hoard = 1;
                    int firstTooBig = 0;
                    for (int day = 1; day <= 40; day++)
                    {
                        if (firstTooBig == 0 && hoard > int.MaxValue)
                        {
                            firstTooBig = day;
                        }
                        if (day % 10 == 0)
                        {
                            Console.WriteLine($"Day {day}: {hoard} gold");
                        }
                        hoard *= 2;
                    }
                    Console.WriteLine($"An int would have run out on day {firstTooBig}.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.4.d1",
                Prompt = "30000 days is 2592000000 seconds, so this should print `Seconds: 2592000000`. It prints a negative number instead, even though the answer goes into a long. Fix it.",
                BrokenCode = """
                    int days = 30000;
                    long seconds = days * 24 * 60 * 60;
                    Console.WriteLine($"Seconds: {seconds}");
                    """,
                ExpectedOutput = "Seconds: 2592000000",
                Hint = "Every value in the multiplication is an int, so it's done with ints, and the answer is too big for one before it reaches the long. Make days a long.",
                Solution = """
                    long days = 30000;
                    long seconds = days * 24 * 60 * 60;
                    Console.WriteLine($"Seconds: {seconds}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a type's range?",
                null,
                ["The smallest and largest values it can hold", "How many variables of that type a program can have", "How many decimal places it keeps", "How far apart two of its values are"],
                0,
                "A byte's range is 0 to 255; an int's is about 2.1 billion either way of zero."),
            new QuizQuestion(
                "Which type would you choose for a gold total that might pass three billion?",
                null,
                ["long", "int", "short", "byte"],
                0,
                "An int stops just past two billion. A long goes to about 9.2 quintillion."),
            new QuizQuestion(
                "What does unsigned mean?",
                null,
                ["The type holds only zero and positive numbers", "The type has no name", "The type can hold decimals", "The type's values can't change"],
                0,
                "byte, ushort, uint and ulong are unsigned. They can't hold negatives, so their positive range is bigger."),
            new QuizQuestion(
                "Why is byte total = a + b; an error, when a and b are bytes?",
                null,
                ["Maths on bytes gives an int, and C# won't put an int in a byte for you", "Bytes can't be added", "The answer is always over 255", "byte variables can't be changed"],
                0,
                "It's CS0266. Adding bytes gives an int answer, so store it in an int."),
            new QuizQuestion(
                "What does int.MaxValue hold?",
                null,
                ["2147483647, the largest int", "The largest number C# can hold", "How much memory an int takes", "The last int you assigned"],
                0,
                "Every whole-number type has a MaxValue and a MinValue, so you never need to remember the limits."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.4.c1", "What is the range of an int?", "-2,147,483,648 to 2,147,483,647, about 2.1 billion either way. int.MinValue and int.MaxValue hold the limits."),
            new RecapCard("1.10.4.c2", "When should you use a long?", "When a whole number might pass about two billion, such as a total over a whole game."),
            new RecapCard("1.10.4.c3", "What is a byte's range?", "0 to 255. It's unsigned, so it can't be negative."),
            new RecapCard("1.10.4.c4", "Why can long seconds = days * 86400; go wrong when days is an int?", "The multiplication is done with ints, and can go past an int's range before the answer reaches the long. Make days a long."),
        ],
    };

    private static LessonContent FloatDoubleAndDecimal() => new()
    {
        LessonId = "1.10.5",
        Concept = """
            Lesson 1.3.3 gave you double for numbers with a decimal point, and warned that most of them are stored a tiny bit off. C# has two more types for numbers like that: float and decimal. The three differ in how much memory they take, how many digits they keep, and whether a value like 0.1 is stored exactly.

            **The three types:**

            - `double` is the everyday choice. It keeps about 15 to 17 digits. Any number written with a decimal point, like 2.5, is a double.
            - A **float** takes half the memory of a double, but keeps only about 7 digits. Game engines use it for positions and speeds, and Part 5 uses it for game maths.
            - A **decimal** counts in tenths and hundredths, the way people write prices, so values such as 0.1 are exact. It keeps 28 or 29 digits, and it's the type for money.

            **Suffixes say which.** A **suffix** is a letter after a number that says its type. Write `f` for a float and `m` for a decimal: think "m for money". The L for long in the last lesson was a suffix too.

            Think of three tools for weighing things. A kitchen scale handles almost anything: that's double. A pocket scale is smaller and rougher: that's float. A jeweller's scale is exact to the last grain, and slower to use, so it's kept for valuables: that's decimal.

            **All three in one program:**

            ```
            decimal price = 12.99m;
            float speed = 2.5f;
            double distance = 7.25;
            Console.WriteLine($"Price: {price} gold");
            Console.WriteLine($"Speed: {speed} miles an hour");
            Console.WriteLine($"Distance: {distance} miles");
            ```

            ```text
            Price: 12.99 gold
            Speed: 2.5 miles an hour
            Distance: 7.25 miles
            ```

            - `12.99m` is a decimal, because of its m, so it can go in a decimal variable.
            - `2.5f` is a float, because of its f.
            - `7.25` has no suffix, so it's a double.

            **Why decimal for money.** As doubles, `0.1 + 0.2` is 0.30000000000000004. As decimals, `0.1m + 0.2m` is exactly 0.3. A shop that's a fraction of a coin out on every sale soon has a ledger that doesn't add up, so money belongs in decimals.

            **Decimals remember their places.** `2.50m` prints as `2.50`, last 0 and all, and `2.50m * 3` prints `7.50`. A double forgets: 2.50 as a double prints as `2.5`. Format specifiers such as `{price:F2}` work on all three types when you want a set number of places.

            **The rules:**

            1. A number with a point is a double, unless it has a suffix.
            2. Write f for a float and m for a decimal. A capital F or M works too.
            3. Whole numbers fit into all three: `decimal gold = 5;` is fine.
            4. decimal doesn't mix with double or float in a sum. Keep money in decimals all the way through.
            5. Choose double for measurements, decimal for money, and float when something asks for one.

            **Common mistakes:**

            - A missing suffix: `decimal price = 2.99;` is **CS0664**, `Literal of type double cannot be implicitly converted to type 'decimal'; use an 'M' suffix to create a literal of this type`. `float speed = 1.5;` is CS0664 too, asking for an F.
            - Mixing types in a sum: with a decimal price, `price * 1.2` is **CS0019**, `Operator '*' cannot be applied to operands of type 'decimal' and 'double'`. Write `price * 1.2m`.
            - A double variable stored in a decimal or a float: **CS0266**, because C# won't risk changing the value for you.
            """,
        UnderTheHood = """
            A float takes 4 bytes of memory, a double 8 and a decimal 16.

            float and double store a number as a row of digits in twos, and a note of where the point goes. Because the point can move, they handle huge numbers and tiny ones equally well, but most tenths and hundredths can't be written exactly in twos, which is where 0.30000000000000004 comes from. Lesson 1.10.6 looks at that closely.

            A decimal stores its digits as a whole number, plus how many of them come after the point. 12.99m is 1299 with 2 digits after the point. 0.1m is 1 with one digit after the point, which is exact. That's also why 2.50m remembers its last 0: it's 250 with 2 digits after the point. Multiplying decimals adds their places together, so `1.5m * 1.5m` is 2.25, and `2.50m * 3` is 7.50.

            Processors have built-in maths for float and double, but not for decimal, so decimal maths is done in software and takes many times longer. For a shop's prices that never matters. For a million moving sparks in a game engine it does, which is one reason engines use float.

            Dividing a decimal by zero stops the program with a DivideByZeroException, as it does for an int. A float or a double doesn't stop: lesson 1.10.6 shows what you get instead.
            """,
        Examples =
        [
            new WorkedExample(
                "Three types side by side",
                """
                decimal price = 12.99m;
                float speed = 2.5f;
                double distance = 7.25;
                Console.WriteLine($"Price: {price} gold");
                Console.WriteLine($"Speed: {speed} miles an hour");
                Console.WriteLine($"Distance: {distance} miles");
                """,
                """
                This prints `Price: 12.99 gold`, `Speed: 2.5 miles an hour` and `Distance: 7.25 miles`.

                The suffixes do the work: m makes 12.99 a decimal, f makes 2.5 a float, and 7.25, with no suffix, is a double. Each value matches its variable's type, so nothing needs converting.

                **Try this:** delete the m from 12.99m. The compiler reports CS0664 and asks for an M.
                """),
            new WorkedExample(
                "Exact money",
                """
                double a = 0.1 + 0.2;
                decimal b = 0.1m + 0.2m;
                Console.WriteLine($"As doubles: {a}");
                Console.WriteLine($"As decimals: {b}");

                decimal price = 2.50m;
                Console.WriteLine($"Price: {price}");
                Console.WriteLine($"Three of them: {price * 3}");
                """,
                """
                This prints:

                ```text
                As doubles: 0.30000000000000004
                As decimals: 0.3
                Price: 2.50
                Three of them: 7.50
                ```

                The doubles show the tiny error from lesson 1.3.3. The decimals count in tenths, so 0.1 and 0.2 are exact, and so is their sum.

                2.50m keeps its two places, and so does 2.50m * 3, because 3 has none to add.

                **Try this:** change b's line to `decimal b = 0.1m + 0.2;`. The compiler reports CS0019: a decimal and a double can't be added.
                """),
            new WorkedExample(
                "The shop till",
                """
                decimal potion = 12.99m;
                decimal arrow = 0.15m;
                decimal total = potion * 2 + arrow * 20;
                Console.WriteLine($"2 potions and 20 arrows: {total} gold");
                decimal paid = 30m;
                Console.WriteLine($"Change: {paid - total} gold");
                """,
                """
                This prints `2 potions and 20 arrows: 28.98 gold` and `Change: 1.02 gold`.

                Two potions are 25.98 and twenty arrows are 3.00, so the bill is 28.98. Every value is a decimal, or a whole number, which fits in a decimal, so every sum is exact to the hundredth.

                `30m` is a decimal with no places; 30m - 28.98m keeps the two places of 28.98.

                **Try this:** buy 3 potions instead of 2, and work out the change in your head before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                decimal price = 4.50m;
                Console.WriteLine(price);
                """,
                "What does this print?",
                ["4.50", "4.5", "4.50m", "4"],
                0,
                "A decimal remembers how many places it was written with, so the last 0 stays. The m is only in the code; it's never printed."),
            new PredictQuestion(
                """
                decimal total = 0.1m + 0.2m;
                Console.WriteLine(total == 0.3m);
                """,
                "What does this print?",
                ["True", "False", "0.3", "An error"],
                0,
                "Decimals store tenths exactly, so 0.1m + 0.2m is exactly 0.3m. With doubles, the same comparison would be false."),
            new PredictQuestion(
                """
                decimal price = 9.99;
                Console.WriteLine(price);
                """,
                "What happens?",
                ["Error CS0664: the number needs an m", "It prints 9.99", "It prints 10", "Error CS0019"],
                0,
                "9.99 with no suffix is a double, and C# won't turn a double into a decimal for you. Write 9.99m."),
            new PredictQuestion(
                """
                float speed = 1.5f;
                double hours = 3;
                Console.WriteLine(speed * hours);
                """,
                "What does this print?",
                ["4.5", "An error: float and double can't mix", "4", "4.50"],
                0,
                "A float fits in a double, so float and double mix fine, and the answer is a double: 4.5. It's decimal that won't mix with them."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Add the suffix",
                Prompt = """
                    This program won't run: the compiler reports **CS0664**, which ends `use an 'M' suffix to create a literal of this type`. Fix it so it prints:

                    ```text
                    Price: 4.99 gold
                    ```
                    """,
                StarterCode = """
                    decimal price = 4.99;
                    Console.WriteLine($"Price: {price} gold");
                    """,
                ExpectedOutput = "Price: 4.99 gold",
                Hint = "4.99 on its own is a double. Put an m straight after the number to make it a decimal.",
                Solution = """
                    decimal price = 4.99m;
                    Console.WriteLine($"Price: {price} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The potion bill",
                Prompt = """
                    A potion costs 12.99 gold. Write a program that keeps the price in a decimal, works out the cost of 3 potions, and prints:

                    ```text
                    Total: 38.97 gold
                    ```
                    """,
                ExpectedOutput = "Total: 38.97 gold",
                MustContain = ["decimal ", "12.99m"],
                MustNotContain = ["38.97"],
                Hint = "decimal price = 12.99m;. A decimal times a whole number is a decimal, so price * 3 can go straight into a decimal.",
                Solution = """
                    decimal price = 12.99m;
                    decimal total = price * 3;
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Exact or not",
                Prompt = """
                    Write a program that adds 0.1 and 0.2 twice: once as doubles and once as decimals. Print both answers:

                    ```text
                    As doubles: 0.30000000000000004
                    As decimals: 0.3
                    ```
                    """,
                ExpectedOutput = "As doubles: 0.30000000000000004\nAs decimals: 0.3",
                MustContain = ["0.1m", "0.2m"],
                MustNotContain = ["0.30000000000000004"],
                Hint = "Two variables: a double holding 0.1 + 0.2, and a decimal holding 0.1m + 0.2m. Print each in braces.",
                Solution = """
                    double asDoubles = 0.1 + 0.2;
                    decimal asDecimals = 0.1m + 0.2m;
                    Console.WriteLine($"As doubles: {asDoubles}");
                    Console.WriteLine($"As decimals: {asDecimals}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A float for speed",
                Prompt = """
                    A horse runs at 12.5 miles an hour. Write a program that keeps the speed in a float, works out how many hours 50 miles takes, and prints:

                    ```text
                    Speed: 12.5
                    Hours for 50 miles: 4
                    ```
                    """,
                ExpectedOutput = "Speed: 12.5\nHours for 50 miles: 4",
                MustContain = ["float ", "12.5f"],
                MustNotContain = ["miles: 4"],
                Hint = "float speed = 12.5f;. A whole number divided by a float gives a float, so 50 / speed can go in a float.",
                Solution = """
                    float speed = 12.5f;
                    float hours = 50 / speed;
                    Console.WriteLine($"Speed: {speed}");
                    Console.WriteLine($"Hours for 50 miles: {hours}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: arrows and a bow",
                Prompt = """
                    Without looking back, write a program that buys 4 arrows at 0.15 gold each and a bow at 30.00 gold, with every price in a decimal:

                    ```text
                    Arrows: 0.60 gold
                    Bow: 30.00 gold
                    Total: 30.60 gold
                    ```
                    """,
                ExpectedOutput = "Arrows: 0.60 gold\nBow: 30.00 gold\nTotal: 30.60 gold",
                MustContain = ["0.15m", "30.00m"],
                MustNotContain = ["0.60", "30.60"],
                Hint = "Write the bow's price as 30.00m, so it keeps both places. The arrows cost 4 * 0.15m.",
                Solution = """
                    decimal arrowPrice = 0.15m;
                    decimal arrows = arrowPrice * 4;
                    decimal bow = 30.00m;
                    Console.WriteLine($"Arrows: {arrows} gold");
                    Console.WriteLine($"Bow: {bow} gold");
                    Console.WriteLine($"Total: {arrows + bow} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The tax on a sword",
                Prompt = """
                    A sword costs 80.00 gold, and the town adds a tax of 0.05 of the price. Write a program with both numbers in decimals that prints the tax and the total.

                    Multiplying decimals adds their places together, so the tax comes out as 4.0000. Show both values with two places, using `:F2`:

                    ```text
                    Tax: 4.00 gold
                    Total: 84.00 gold
                    ```
                    """,
                ExpectedOutput = "Tax: 4.00 gold\nTotal: 84.00 gold",
                MustContain = ["decimal ", ":F2"],
                MustNotContain = ["4.00 gold", "84.00"],
                Hint = "tax = price * rate. Then the total is price + tax. Put :F2 after each value inside the braces.",
                Solution = """
                    decimal price = 80.00m;
                    decimal rate = 0.05m;
                    decimal tax = price * rate;
                    Console.WriteLine($"Tax: {tax:F2} gold");
                    Console.WriteLine($"Total: {price + tax:F2} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Don't mix them",
                Prompt = """
                    This program won't run: the compiler reports **CS0019**, `Operator '*' cannot be applied to operands of type 'decimal' and 'double'`. Fix it, keeping the price a decimal, so it prints:

                    ```text
                    Sale price: 45.00 gold
                    ```
                    """,
                StarterCode = """
                    decimal price = 50.00m;
                    decimal salePrice = price * 0.9;
                    Console.WriteLine($"Sale price: {salePrice:F2} gold");
                    """,
                ExpectedOutput = "Sale price: 45.00 gold",
                MustContain = ["0.9m"],
                Hint = "0.9 with no suffix is a double. Make it a decimal, so both sides of * are decimals.",
                Solution = """
                    decimal price = 50.00m;
                    decimal salePrice = price * 0.9m;
                    Console.WriteLine($"Sale price: {salePrice:F2} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The merchant's receipt",
                Prompt = """
                    Write a program with three arrays: the items `["Potion", "Rope", "Arrow"]`, their prices `[12.99m, 4.50m, 0.75m]` in a decimal array, and how many of each were bought, `[2, 3, 10]`. Print a line for each item and the total:

                    ```text
                    2 x Potion at 12.99 = 25.98
                    3 x Rope at 4.50 = 13.50
                    10 x Arrow at 0.75 = 7.50
                    Total: 46.98 gold
                    ```
                    """,
                ExpectedOutput = "2 x Potion at 12.99 = 25.98\n3 x Rope at 4.50 = 13.50\n10 x Arrow at 0.75 = 7.50\nTotal: 46.98 gold",
                MustContain = ["decimal[]", "for ("],
                MustNotContain = ["25.98", "46.98"],
                Hint = "A for loop over the indexes. Each line's cost is counts[i] * prices[i]; add it to a decimal total that starts at 0.",
                Solution = """
                    string[] items = ["Potion", "Rope", "Arrow"];
                    decimal[] prices = [12.99m, 4.50m, 0.75m];
                    int[] counts = [2, 3, 10];
                    decimal total = 0;
                    for (int i = 0; i < items.Length; i++)
                    {
                        decimal cost = counts[i] * prices[i];
                        total += cost;
                        Console.WriteLine($"{counts[i]} x {items[i]} at {prices[i]} = {cost}");
                    }
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.5.d1",
                Prompt = "A stall sells ten charms at 0.1 gold each, so this should print `Total: 1.0 gold`. It prints `Total: 0.9999999999999999 gold`. Change the types so the money is exact.",
                BrokenCode = """
                    double gold = 0;
                    for (int sale = 1; sale <= 10; sale++)
                    {
                        gold += 0.1;
                    }
                    Console.WriteLine($"Total: {gold} gold");
                    """,
                ExpectedOutput = "Total: 1.0 gold",
                Hint = "Money belongs in a decimal. Change the variable's type, and give 0.1 the suffix that makes it a decimal too.",
                Solution = """
                    decimal gold = 0;
                    for (int sale = 1; sale <= 10; sale++)
                    {
                        gold += 0.1m;
                    }
                    Console.WriteLine($"Total: {gold} gold");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which type is best for a shop's prices?",
                null,
                ["decimal", "double", "float", "byte"],
                0,
                "decimal counts in tenths and hundredths, so prices like 0.1 are exact and totals always add up."),
            new QuizQuestion(
                "What type is 2.5f?",
                null,
                ["float", "double", "decimal", "string"],
                0,
                "The f suffix makes it a float. Without a suffix, 2.5 would be a double; with m, a decimal."),
            new QuizQuestion(
                "Why does decimal price = 2.99; give an error?",
                null,
                ["2.99 is a double, and it needs an m to be a decimal", "Prices can't have decimal points", "A decimal needs quotes round the number", "2.99 is too big for a decimal"],
                0,
                "It's CS0664. A number with a point and no suffix is a double. Write 2.99m."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(1.50m + 1.25m);",
                ["2.75", "2.750", "2.8", "An error"],
                0,
                "Adding decimals keeps the places of the one with the most: both have 2, so the answer is 2.75."),
            new QuizQuestion(
                "What's float's advantage over double?",
                null,
                ["It takes half the memory", "It keeps more digits", "It stores 0.1 exactly", "It can hold bigger numbers"],
                0,
                "A float takes 4 bytes to a double's 8, but keeps only about 7 digits to a double's 15 to 17."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.5.c1", "When do you use decimal?", "For money, and anything where tenths and hundredths must be exact. Its numbers need an m, as in 12.99m."),
            new RecapCard("1.10.5.c2", "Which suffixes make a float and a decimal?", "f for a float (2.5f) and m for a decimal (2.5m). Without one, a number with a point is a double."),
            new RecapCard("1.10.5.c3", "Can a decimal and a double be in one sum?", "No: that's CS0019. Make every number a decimal, as in price * 1.2m."),
            new RecapCard("1.10.5.c4", "What does 2.50m print as?", "2.50. A decimal remembers how many places it has; as a double, 2.50 prints as 2.5."),
        ],
    };

    private static LessonContent FloatingPointSurprises() => new()
    {
        LessonId = "1.10.6",
        Concept = """
            double and float are **floating-point** types. They store a number as digits in twos, plus a note of where the point goes, and that point can float to any position. So one type can hold the width of a hair or the distance to a star. The price is that most decimals, like 0.1, can't be written exactly in twos, so the computer stores the nearest value it can. Each error is tiny, far too small to see. But in a few places it shows, and this lesson is a guide to them, so you can spot them before a player does.

            Think of measuring a long road with a ruler that's a hair too short. One measurement is near enough. Lay the ruler end to end a thousand times, and you're well out.

            **The smallest surprise:**

            ```
            double total = 0.1 + 0.2;
            Console.WriteLine(total);
            Console.WriteLine(total == 0.3);
            ```

            ```text
            0.30000000000000004
            False
            ```

            - 0.1 and 0.2 are each stored a tiny bit off.
            - Their sum is a tiny bit off in a different way from the stored 0.3.
            - `==` asks whether two values are exactly the same, so the answer is False.

            **Surprise 1: == after maths.** After any arithmetic, two doubles that should be equal often aren't, quite. So don't ask whether they're equal; ask whether they're close. `Math.Abs(a - b)` is how far apart they are, and `Math.Abs(a - b) < 0.000001` is true when they're within a millionth. How close is close enough depends on what you measure: for weights in kilos, a millionth is plenty.

            **Surprise 2: errors add up.** Add 0.1 ten times and you get 0.9999999999999999, not 1. So a loop that counts up in tenths with a double can go round one time too many. Count with an int instead, and work out the double from it: `step / 10.0`.

            **Surprise 3: dividing by zero doesn't stop.** With ints, dividing by zero stops the program. With doubles, `10.0 / 0` gives infinity, a special double bigger than every other, and `0.0 / 0` gives NaN, short for "not a number". The program carries on, and every sum they touch goes wrong too. `double.IsInfinity(x)` and `double.IsNaN(x)` check for them, but the better habit is to check the number you're dividing by before you divide.

            **Not everything is off.** Halves, quarters, eighths and whole numbers are stored exactly, so `0.5 + 0.25 == 0.75` is true. That's why some sums look perfect and others don't.

            **The habits:**

            1. Compare doubles by checking they're close, never with `==` after maths.
            2. Count with ints, and work out the double from the count.
            3. Keep money in a decimal, or as whole copper in an int or a long.
            4. Round only when you show a number, with F2 or Math.Round, not part of the way through.
            5. Check what you're dividing by before you divide.

            **Common mistakes:** none of these is an error. The compiler can't warn you, because the code is fine; the maths is just slightly off. That's what makes them surprises.
            """,
        UnderTheHood = """
            Why can't 0.1 be exact? In twos, 0.1 is 0.000110011001100... with the 1100 repeating forever, just as one third in tens is 0.3333... forever. A double keeps about 53 digits in twos, so the rest are cut off, and the stored value is about 0.1000000000000000055511151231257827.

            When C# prints a double, it prints the shortest text that leads back to exactly the same double. For the stored 0.1, that's `0.1`, so it looks perfect. The sum of 0.1 and 0.2 lands on a slightly different double, and the shortest text for that one is `0.30000000000000004`.

            Whole numbers are exact in a double only up to 9,007,199,254,740,992. Past that, the gaps between doubles are bigger than 1. A float, with fewer digits, runs out much sooner: at 16,777,216, adding 1 to a float changes nothing, because 16,777,217 can't be stored. A world clock or a lifetime XP total kept in a float would quietly stop counting.

            Infinity and NaN come from a standard that almost every processor follows for floating-point maths. Dividing by zero gives an answer under its rules, so nothing stops. NaN has one more oddity: it isn't equal to anything, not even itself, so `x == x` is false when x is NaN. That's why double.IsNaN exists.
            """,
        Examples =
        [
            new WorkedExample(
                "Close, not equal",
                """
                double total = 0.1 + 0.2;
                Console.WriteLine(total);
                Console.WriteLine(total == 0.3);
                Console.WriteLine(Math.Abs(total - 0.3) < 0.000001);
                """,
                """
                This prints `0.30000000000000004`, `False`, then `True`.

                - `total == 0.3` asks whether they're exactly the same. They aren't, by a tiny amount.
                - `Math.Abs(total - 0.3)` is that tiny amount, about 0.00000000000000004. That's less than a millionth, so the last line is True.

                **Try this:** change 0.3 in the last line to 0.31. They're a hundredth apart now, so it prints False.
                """),
            new WorkedExample(
                "Count with an int",
                """
                int steps = 0;
                for (double t = 0; t < 1; t += 0.1)
                {
                    steps++;
                }
                Console.WriteLine($"Counting by 0.1 with a double: {steps} steps");

                for (int step = 1; step <= 10; step++)
                {
                    Console.Write($"{step / 10.0} ");
                }
                Console.WriteLine();
                """,
                """
                The first loop should go round 10 times, but it prints `Counting by 0.1 with a double: 11 steps`. After ten additions, t is 0.9999999999999999, which is still less than 1, so the loop goes round once more.

                The second loop counts with an int, which is always exact, and works out each tenth by dividing: `0.1 0.2 0.3 0.4 0.5 0.6 0.7 0.8 0.9 1`. Each division starts fresh, so no error builds up.

                **Try this:** in the second loop, print `step * 0.1` instead. Some of the values show their tiny errors, such as 0.30000000000000004.
                """),
            new WorkedExample(
                "Infinity and NaN",
                """
                double total = 0;
                int hits = 0;
                double average = total / hits;
                Console.WriteLine($"Average is a number? {!double.IsNaN(average)}");

                double speed = 10.0 / 0;
                Console.WriteLine($"Speed is infinite? {double.IsInfinity(speed)}");
                """,
                """
                This prints `Average is a number? False` and `Speed is infinite? True`. Neither division stops the program.

                - 0 divided by 0 has no sensible answer, so a double gives NaN.
                - 10 divided by 0 gives infinity.

                With ints, both would stop the program with a DivideByZeroException. With doubles, the program carries on with values that spoil every sum they meet.

                **Try this:** print `average + 5`. NaN plus anything is still NaN.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(0.1 + 0.2 == 0.3);
                """,
                "What does this print?",
                ["False", "True", "0.3", "An error"],
                0,
                "0.1 and 0.2 are each stored a tiny bit off, so their sum isn't exactly the stored 0.3."),
            new PredictQuestion(
                """
                Console.WriteLine(0.5 + 0.25 == 0.75);
                """,
                "What does this print?",
                ["True", "False", "0.75", "An error"],
                0,
                "Halves and quarters are stored exactly in a double, so this sum is exact and the comparison is true."),
            new PredictQuestion(
                """
                double x = 5.0 / 0;
                Console.WriteLine(double.IsInfinity(x));
                """,
                "What does this print?",
                ["True", "False", "It stops with a DivideByZeroException", "Error CS0020"],
                0,
                "Dividing a double by zero doesn't stop anything: the answer is infinity. Only whole-number division by zero stops the program."),
            new PredictQuestion(
                """
                Console.WriteLine(0.1 * 3);
                """,
                "What does this print?",
                ["0.30000000000000004", "0.3", "0.30", "0.299999"],
                0,
                "0.1 is stored a tiny bit off, and multiplying by 3 makes the error just big enough to show."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Close enough",
                Prompt = """
                    A potion weighs 0.1 kg and a bundle of herbs 0.2 kg, and the pack is listed as 0.3 kg. This program compares them with `==` and says they don't match. Change the condition to check they're within 0.000001 of each other, so it prints:

                    ```text
                    The pack weighs 0.3 kg, as listed.
                    ```
                    """,
                StarterCode = """
                    double potion = 0.1;
                    double herbs = 0.2;
                    double total = potion + herbs;
                    if (total == 0.3)
                    {
                        Console.WriteLine("The pack weighs 0.3 kg, as listed.");
                    }
                    else
                    {
                        Console.WriteLine("The weights don't match!");
                    }
                    """,
                ExpectedOutput = "The pack weighs 0.3 kg, as listed.",
                MustContain = ["Math.Abs("],
                Hint = "Math.Abs(total - 0.3) is how far apart they are. Check that it's less than 0.000001.",
                Solution = """
                    double potion = 0.1;
                    double herbs = 0.2;
                    double total = potion + herbs;
                    if (Math.Abs(total - 0.3) < 0.000001)
                    {
                        Console.WriteLine("The pack weighs 0.3 kg, as listed.");
                    }
                    else
                    {
                        Console.WriteLine("The weights don't match!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Half-mile markers",
                Prompt = """
                    Write a program that puts a marker every half mile along a 2-mile road. Count the markers with an int from 1 to 4, and work out each distance as `marker / 2.0`:

                    ```text
                    Marker at 0.5 miles
                    Marker at 1 miles
                    Marker at 1.5 miles
                    Marker at 2 miles
                    ```
                    """,
                ExpectedOutput = "Marker at 0.5 miles\nMarker at 1 miles\nMarker at 1.5 miles\nMarker at 2 miles",
                MustContain = ["/ 2.0", "for (int"],
                MustNotContain = ["1.5"],
                Hint = "A for loop with an int counter from 1 to 4. Inside: double miles = marker / 2.0; then print it.",
                Solution = """
                    for (int marker = 1; marker <= 4; marker++)
                    {
                        double miles = marker / 2.0;
                        Console.WriteLine($"Marker at {miles} miles");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Three tenths",
                Prompt = """
                    Write a program that works out `0.1 * 3` into a double, then prints it, whether it `==` 0.3, and whether it's within 0.000001 of 0.3:

                    ```text
                    0.30000000000000004
                    False
                    True
                    ```
                    """,
                ExpectedOutput = "0.30000000000000004\nFalse\nTrue",
                MustContain = ["Math.Abs(", "=="],
                MustNotContain = ["0.30000000000000004", "True", "False"],
                Hint = "Print the double itself, then the comparison value == 0.3, then Math.Abs(value - 0.3) < 0.000001.",
                Solution = """
                    double value = 0.1 * 3;
                    Console.WriteLine(value);
                    Console.WriteLine(value == 0.3);
                    Console.WriteLine(Math.Abs(value - 0.3) < 0.000001);
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Money in copper",
                Prompt = """
                    One way to keep money exact is to count whole copper in an int: there's nothing after the point to go wrong. There are 100 copper in a gold, and a potion costs 1250 copper. Write a program that buys 3 potions and prints the total, first in copper, then in gold and copper:

                    ```text
                    Total: 3750 copper
                    That's 37 gold and 50 copper.
                    ```
                    """,
                ExpectedOutput = "Total: 3750 copper\nThat's 37 gold and 50 copper.",
                MustContain = ["/ 100", "% 100"],
                MustNotContain = ["3750", "37 gold"],
                Hint = "int total = 1250 * 3;. Then lesson 1.10.1's pair: total / 100 is the gold, total % 100 the copper.",
                Solution = """
                    int potionPrice = 1250;
                    int total = potionPrice * 3;
                    Console.WriteLine($"Total: {total} copper");
                    Console.WriteLine($"That's {total / 100} gold and {total % 100} copper.");
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: close enough",
                Prompt = """
                    Without looking back, write a method `CloseEnough(double a, double b)` that gives back true when a and b are within 0.000001 of each other. Put it at the bottom of the file, and use it to print:

                    ```text
                    0.1 + 0.2 is close to 0.3: True
                    0.1 + 0.2 is close to 0.31: False
                    ```
                    """,
                ExpectedOutput = "0.1 + 0.2 is close to 0.3: True\n0.1 + 0.2 is close to 0.31: False",
                MustContain = ["Math.Abs(", "CloseEnough("],
                MustNotContain = ["True", "False"],
                Hint = "bool CloseEnough(double a, double b) => Math.Abs(a - b) < 0.000001; Call it inside the braces of each line.",
                Solution = """
                    Console.WriteLine($"0.1 + 0.2 is close to 0.3: {CloseEnough(0.1 + 0.2, 0.3)}");
                    Console.WriteLine($"0.1 + 0.2 is close to 0.31: {CloseEnough(0.1 + 0.2, 0.31)}");

                    bool CloseEnough(double a, double b) => Math.Abs(a - b) < 0.000001;
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Averages with no hits",
                Prompt = """
                    Write a program with the damage from three fights in a double array, `[45, 0, 30]`, and the number of hits in each in an int array, `[3, 0, 4]`. Print each fight's average damage per hit with one decimal place. Check the hits before dividing, so a fight with no hits never makes NaN:

                    ```text
                    Fight 1: 15.0 average
                    Fight 2: no hits
                    Fight 3: 7.5 average
                    ```
                    """,
                ExpectedOutput = "Fight 1: 15.0 average\nFight 2: no hits\nFight 3: 7.5 average",
                MustContain = ["if ("],
                MustNotContain = ["15.0", "7.5"],
                Hint = "A for loop over the fights. If hits[i] == 0, print no hits; otherwise divide and show it with :F1.",
                Solution = """
                    double[] damage = [45, 0, 30];
                    int[] hits = [3, 0, 4];
                    for (int i = 0; i < damage.Length; i++)
                    {
                        if (hits[i] == 0)
                        {
                            Console.WriteLine($"Fight {i + 1}: no hits");
                        }
                        else
                        {
                            double average = damage[i] / hits[i];
                            Console.WriteLine($"Fight {i + 1}: {average:F1} average");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Charging the spell",
                Prompt = """
                    A spell charges by 0.1 each turn and is ready at 1.0. This program keeps charging while `charge != 1.0`, but the charge never lands on exactly 1.0, so it only stops at its 20-turn safety limit. Change the condition to keep going while the charge is more than 0.000001 away from 1.0, so it prints:

                    ```text
                    The spell is charged after 10 turns.
                    ```
                    """,
                StarterCode = """
                    double charge = 0;
                    int turns = 0;
                    while (charge != 1.0 && turns < 20)
                    {
                        charge += 0.1;
                        turns++;
                    }
                    Console.WriteLine($"The spell is charged after {turns} turns.");
                    """,
                ExpectedOutput = "The spell is charged after 10 turns.",
                MustContain = ["Math.Abs("],
                Hint = "Replace charge != 1.0 with Math.Abs(charge - 1.0) > 0.000001. Keep the safety limit.",
                Solution = """
                    double charge = 0;
                    int turns = 0;
                    while (Math.Abs(charge - 1.0) > 0.000001 && turns < 20)
                    {
                        charge += 0.1;
                        turns++;
                    }
                    Console.WriteLine($"The spell is charged after {turns} turns.");
                    """,
            },
            new Exercise
            {
                Id = "1.10.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A thousand sales",
                Prompt = """
                    A stall makes 1000 sales of 0.1 gold each. Write a program that adds them up twice in one loop, once in a double and once in a decimal, then prints both totals and whether each is exactly 100:

                    ```text
                    As a double: 99.9999999999986
                    As a decimal: 100.0
                    Double is exactly 100? False
                    Decimal is exactly 100? True
                    ```
                    """,
                ExpectedOutput = "As a double: 99.9999999999986\nAs a decimal: 100.0\nDouble is exactly 100? False\nDecimal is exactly 100? True",
                MustContain = ["0.1m", "for ("],
                MustNotContain = ["99.9999999999986", "100.0", "True", "False"],
                Hint = "Start both totals at 0. In a loop that runs 1000 times, add 0.1 to the double and 0.1m to the decimal. Then compare each with == 100.",
                Solution = """
                    double asDouble = 0;
                    decimal asDecimal = 0;
                    for (int sale = 1; sale <= 1000; sale++)
                    {
                        asDouble += 0.1;
                        asDecimal += 0.1m;
                    }
                    Console.WriteLine($"As a double: {asDouble}");
                    Console.WriteLine($"As a decimal: {asDecimal}");
                    Console.WriteLine($"Double is exactly 100? {asDouble == 100}");
                    Console.WriteLine($"Decimal is exactly 100? {asDecimal == 100}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.6.d1",
                Prompt = "A torch burns a tenth of its length each hour, so it should last 10 hours, and this should print `The torch lasts 10 hours.` It prints 11. Count with an int instead of adding 0.1 to a double.",
                BrokenCode = """
                    int hours = 0;
                    for (double burnt = 0; burnt < 1; burnt += 0.1)
                    {
                        hours++;
                    }
                    Console.WriteLine($"The torch lasts {hours} hours.");
                    """,
                ExpectedOutput = "The torch lasts 10 hours.",
                Hint = "After ten additions of 0.1, burnt is 0.9999999999999999, still less than 1. Count tenths with an int from 0 while it's less than 10.",
                Solution = """
                    int hours = 0;
                    for (int tenths = 0; tenths < 10; tenths++)
                    {
                        hours++;
                    }
                    Console.WriteLine($"The torch lasts {hours} hours.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is 0.1 + 0.2 == 0.3 false for doubles?",
                null,
                ["0.1 and 0.2 are stored a tiny bit off, so their sum isn't exactly the stored 0.3", "== doesn't work on doubles", "C# rounds 0.1 + 0.2 down to 0.2", "0.3 is too small for a double"],
                0,
                "Most decimals can't be written exactly in twos, so each is stored as the nearest value it can be."),
            new QuizQuestion(
                "What's the safe way to check two doubles are equal after some maths?",
                null,
                ["Check they're very close, as in Math.Abs(a - b) < 0.000001", "Compare them with == twice", "Compare them as text", "Round one of them and not the other"],
                0,
                "Exact equality fails over tiny errors. Asking whether they're within a small amount of each other doesn't."),
            new QuizQuestion(
                "What does dividing a double by zero give?",
                null,
                ["Infinity, or NaN for 0.0 / 0, and the program carries on", "A DivideByZeroException", "Zero", "Error CS0020"],
                0,
                "Floating-point maths has answers for division by zero, so nothing stops. The values spoil later sums, so check first."),
            new QuizQuestion(
                "Which of these sums is exact with doubles?",
                null,
                ["0.5 + 0.25", "0.1 + 0.2", "0.1 * 3", "1.1 + 2.2"],
                0,
                "Halves and quarters can be written exactly in twos. Tenths can't."),
            new QuizQuestion(
                "What's the best counter for a loop that goes up in tenths?",
                null,
                ["An int, with each tenth worked out from it", "A double, adding 0.1 each time", "A float, adding 0.1f each time", "A decimal that starts at 0.1"],
                0,
                "An int counts exactly. Adding 0.1 to a double builds up errors, so the loop can run once too often."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.6.c1", "What is floating-point?", "How double and float store numbers: digits in twos plus where the point goes. Most decimals, like 0.1, end up a tiny bit off."),
            new RecapCard("1.10.6.c2", "How do you compare two doubles after some maths?", "Check they're close, not equal: Math.Abs(a - b) < 0.000001."),
            new RecapCard("1.10.6.c3", "What happens when a double is divided by zero?", "No crash: you get infinity, or NaN for 0.0 / 0. Check what you're dividing by first."),
            new RecapCard("1.10.6.c4", "Why count a loop with an int rather than adding 0.1 to a double?", "Each 0.1 is a tiny bit off and the errors add up, so the loop can go round one time too many."),
        ],
    };

    private static LessonContent OverflowCheckedAndUnchecked() => new()
    {
        LessonId = "1.10.7",
        Concept = """
            Give a hero int.MaxValue gold, then one more coin. You'd expect 2,147,483,648. You get -2,147,483,648: the richest hero in the land is suddenly the deepest in debt. That's **overflow**: when a calculation's answer is too big, or too small, for its type. C# doesn't stop and doesn't warn you. The number wraps round to the other end of the range, and the program carries on with a wrong answer.

            Think of the distance counter in an old car. When it passes 99,999 it rolls over to 00,000, and the car looks brand new. Nothing broke; the counter just ran out of digits.

            **The smallest overflow:**

            ```
            int gold = int.MaxValue;
            gold++;
            Console.WriteLine(gold);
            ```

            ```text
            -2147483648
            ```

            - gold starts at the very top of an int's range.
            - `++` goes one past it. There's no room, so the value wraps round to the bottom of the range, int.MinValue.
            - Unsigned types wrap too: a byte holding 0 that goes down by 1 becomes 255.

            **Making overflow stop the program.** The word **checked** makes overflow throw an exception instead of quietly giving a wrong number. Use it round one calculation, in brackets, or round a block of statements:

            ```
            int gold = 2000000000;
            int reward = 500;
            int total = checked(gold + reward);
            checked
            {
                gold += reward;
                gold++;
            }
            Console.WriteLine(total);
            ```

            Here nothing overflows, so it prints `2000000500`. But if an answer inside were too big, the program would stop on that line with `OverflowException: Arithmetic operation resulted in an overflow.` Stopping sounds worse than carrying on, but a wrong number saved into a game can spoil hours of play before anyone notices. An exception points straight at the line that went wrong.

            **unchecked says wrapping is fine.** `unchecked(...)` is the opposite: it tells the reader, and the compiler, that wrapping is what you want here. You'll rarely need it, but you'll see it in code that scrambles numbers on purpose.

            **Values written in the code are checked anyway.** When every value in a sum is written in the code, the compiler works it out itself, and catches the overflow: `int big = int.MaxValue + 1;` is **CS0220**, `The operation overflows at compile time in checked mode`. Put `unchecked(...)` round the sum if you really mean it to wrap.

            **What it covers.** Overflow and checked are about whole-number types. double and float never wrap: an answer too big becomes infinity. decimal always stops with an OverflowException, checked or not.

            **The best fixes:**

            1. A bigger type, when the number can really grow: make it a long.
            2. A limit, when the game has one: `Math.Min(gold + reward, 999999)`.
            3. A check before the sum: `gold > int.MaxValue - reward` is true when adding would go past the top.
            4. `checked` round the sums that matter, so an overflow you didn't expect stops at the line that caused it.

            **Common mistakes:**

            - Expecting an error. Outside checked, overflow gives no error and no warning, just a wrong number.
            - Checking after adding: `if (gold + reward > int.MaxValue)` is never true, because gold + reward has already wrapped by the time it's compared. Check before, with a subtraction.
            - A long answer from int maths, as in lesson 1.10.4: the ints overflow before the long ever sees the answer.
            """,
        UnderTheHood = """
            Why does the top wrap round to the bottom? An int is 4 bytes of memory, which can hold about 4.3 billion different patterns, and C# shares them between the negative numbers and the rest. The pattern for 2,147,483,647 is the last one of the positives. Adding 1 moves to the next pattern along, and that one stands for -2,147,483,648. The processor just adds; it's the meaning of the patterns that wraps round, like a counter rolling over.

            Without checked, C# asks the processor for a plain addition. With checked, it asks for one that also tests whether the answer fitted, and throws the exception if it didn't. That test costs a tiny amount of time on every sum, which is why it isn't switched on everywhere. In Sharpen, and in most C# projects, sums are unchecked unless you say otherwise; a project setting can switch checking on for all of them.

            The compiler's own check, CS0220, comes from the compiler doing the sum itself while it builds your program. It always checks its own sums, which is why the message says "in checked mode".

            Gaming history is full of overflow. A score that passes the top of its type, or a counter that goes below 0 on an unsigned type and jumps to its maximum, can turn a game upside down. A long or a check costs almost nothing, so use one wherever a number could grow without limit.
            """,
        Examples =
        [
            new WorkedExample(
                "Going past the end",
                """
                int gold = int.MaxValue;
                Console.WriteLine($"Gold: {gold}");
                gold++;
                Console.WriteLine($"One more coin: {gold}");

                byte arrows = 0;
                arrows--;
                Console.WriteLine($"Arrows after one shot too many: {arrows}");
                """,
                """
                This prints:

                ```text
                Gold: 2147483647
                One more coin: -2147483648
                Arrows after one shot too many: 255
                ```

                - One past the top of an int's range wraps round to the bottom.
                - One below the bottom of a byte's range, 0, wraps round to its top, 255.

                Neither line gives an error. The program carries on, happily wrong.

                **Try this:** put `checked` in front of a block round `gold++;`, like this: `checked { gold++; }`. Run it, and the program stops with an OverflowException on that line.
                """),
            new WorkedExample(
                "A checked bill",
                """
                int price = 120;
                int count = 30;
                int total = checked(price * count);
                Console.WriteLine($"Total: {total} gold");
                """,
                """
                This prints `Total: 3600 gold`. The answer fits easily, so checked changes nothing.

                That's the point: checked costs nothing to read and very little to run, and it only does anything when something has gone wrong.

                **Try this:** change count to 30000000. The answer, 3,600,000,000, is too big for an int, and the program stops with `OverflowException: Arithmetic operation resulted in an overflow.` Without checked, it would print a negative total instead.
                """),
            new WorkedExample(
                "Check before you add",
                """
                int gold = 2147483000;
                int[] rewards = [500, 1000, 100];
                foreach (int reward in rewards)
                {
                    if (gold > int.MaxValue - reward)
                    {
                        Console.WriteLine($"Your purse is full. You leave the {reward} gold.");
                    }
                    else
                    {
                        gold += reward;
                        Console.WriteLine($"You take {reward} gold. Gold: {gold}");
                    }
                }
                """,
                """
                This prints:

                ```text
                You take 500 gold. Gold: 2147483500
                Your purse is full. You leave the 1000 gold.
                You take 100 gold. Gold: 2147483600
                ```

                `int.MaxValue - reward` is the most gold you can have and still add the reward. It can't overflow, because it takes away from the top. If gold is more than that, adding would go past the top, so the reward is left behind.

                **Try this:** change the check to `gold + reward > int.MaxValue`. It's never true, because the sum wraps before it's compared, so the 1000 is taken and gold goes negative.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int x = int.MaxValue;
                x++;
                Console.WriteLine(x);
                """,
                "What does this print?",
                ["-2147483648", "2147483648", "2147483647", "Nothing: it stops with an exception"],
                0,
                "Outside checked, overflow wraps round with no error. One past the top of an int's range is the bottom, int.MinValue."),
            new PredictQuestion(
                """
                byte b = 255;
                b++;
                Console.WriteLine(b);
                """,
                "What does this print?",
                ["0", "256", "255", "-1"],
                0,
                "255 is the top of a byte's range, so one more wraps round to the bottom, 0."),
            new PredictQuestion(
                """
                int x = int.MaxValue;
                int y = checked(x + 1);
                Console.WriteLine(y);
                """,
                "What happens when this runs?",
                ["It stops with an OverflowException", "It prints -2147483648", "It prints 2147483648", "Error CS0220"],
                0,
                "Inside checked, overflow throws an exception instead of wrapping. x is a variable, so the compiler can't see the overflow; it happens when the program runs."),
            new PredictQuestion(
                """
                int big = int.MaxValue + 1;
                Console.WriteLine(big);
                """,
                "What happens?",
                ["Error CS0220: the compiler sees the overflow", "It prints -2147483648", "It stops with an OverflowException", "It prints 2147483648"],
                0,
                "Both values are written in the code, so the compiler works out the sum itself, and it always checks its own sums."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A purse big enough",
                Prompt = """
                    This program adds a reward to a hero's gold, but the total overflows and it prints a negative number. Change the type so the answer fits, and it prints:

                    ```text
                    Gold: 2500000000
                    ```
                    """,
                StarterCode = """
                    int gold = 2000000000;
                    gold += 500000000;
                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 2500000000",
                MustContain = ["long "],
                Hint = "2,500,000,000 is past the top of an int's range. Which type from lesson 1.10.4 has room?",
                Solution = """
                    long gold = 2000000000;
                    gold += 500000000;
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.7.e2",
                Tier = ExerciseTier.Core,
                Title = "See the wrap",
                Prompt = """
                    Write a program that puts int.MaxValue in an int, prints it, adds 1 with `++` and prints it again. Then do the same going down: a byte holding 0, printed before and after `--`:

                    ```text
                    Before: 2147483647
                    After: -2147483648
                    Byte before: 0
                    Byte after: 255
                    ```
                    """,
                ExpectedOutput = "Before: 2147483647\nAfter: -2147483648\nByte before: 0\nByte after: 255",
                MustContain = ["int.MaxValue", "++", "--"],
                MustNotContain = ["2147483647", "2147483648", "255"],
                Hint = "int value = int.MaxValue; then value++. For the byte: byte small = 0; then small--.",
                Solution = """
                    int value = int.MaxValue;
                    Console.WriteLine($"Before: {value}");
                    value++;
                    Console.WriteLine($"After: {value}");
                    byte small = 0;
                    Console.WriteLine($"Byte before: {small}");
                    small--;
                    Console.WriteLine($"Byte after: {small}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A checked bill",
                Prompt = """
                    Write a program with the price of a sword, 120 gold, and the number bought, 30, in int variables. Work out the total inside `checked(...)`, so an overflow would stop the program, and print:

                    ```text
                    Total: 3600 gold
                    ```
                    """,
                ExpectedOutput = "Total: 3600 gold",
                MustContain = ["checked("],
                MustNotContain = ["3600"],
                Hint = "int total = checked(price * count); works out the sum just as before, but with overflow checking switched on.",
                Solution = """
                    int price = 120;
                    int count = 30;
                    int total = checked(price * count);
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.7.e4",
                Tier = ExerciseTier.Core,
                Title = "The purse limit",
                Prompt = """
                    A purse holds at most 999999 gold. Write a program where the hero has 999000 gold and finds 5000 more. Use `Math.Min` so the gold stops at the limit, and say so when it's full:

                    ```text
                    Gold: 999999
                    Your purse is full.
                    ```
                    """,
                ExpectedOutput = "Gold: 999999\nYour purse is full.",
                MustContain = ["Math.Min("],
                MustNotContain = ["Gold: 999999"],
                Hint = "gold = Math.Min(gold + found, maxGold). Then if gold == maxGold, print that the purse is full.",
                Solution = """
                    int maxGold = 999999;
                    int gold = 999000;
                    int found = 5000;
                    gold = Math.Min(gold + found, maxGold);
                    Console.WriteLine($"Gold: {gold}");
                    if (gold == maxGold)
                    {
                        Console.WriteLine("Your purse is full.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: check before adding",
                Prompt = """
                    Without looking back, write a program where a hero with 2147483000 gold is offered rewards of 500, 1000 and 100, in an array. Before taking each one, check whether it would go past int.MaxValue; if it would, leave it:

                    ```text
                    You take 500 gold. Gold: 2147483500
                    Your purse is full. You leave the 1000 gold.
                    You take 100 gold. Gold: 2147483600
                    ```
                    """,
                ExpectedOutput = "You take 500 gold. Gold: 2147483500\nYour purse is full. You leave the 1000 gold.\nYou take 100 gold. Gold: 2147483600",
                MustContain = ["int.MaxValue -"],
                MustNotContain = ["2147483500", "2147483600"],
                Hint = "The check is gold > int.MaxValue - reward. Taking away from the top can't overflow, but adding to gold could.",
                Solution = """
                    int gold = 2147483000;
                    int[] rewards = [500, 1000, 100];
                    foreach (int reward in rewards)
                    {
                        if (gold > int.MaxValue - reward)
                        {
                            Console.WriteLine($"Your purse is full. You leave the {reward} gold.");
                        }
                        else
                        {
                            gold += reward;
                            Console.WriteLine($"You take {reward} gold. Gold: {gold}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Out of arrows",
                Prompt = """
                    A byte can't go below 0: one more `--` wraps it round to 255, and suddenly the archer has a full quiver. Write a program with 2 arrows in a byte that tries 3 shots in a for loop. Before each shot, check: if there are no arrows left, say so instead of taking one away:

                    ```text
                    Arrows: 1
                    Arrows: 0
                    Out of arrows!
                    ```
                    """,
                ExpectedOutput = "Arrows: 1\nArrows: 0\nOut of arrows!",
                MustContain = ["byte ", "--"],
                Hint = "Inside the loop: if arrows == 0, print Out of arrows!; else arrows-- and print the count.",
                Solution = """
                    byte arrows = 2;
                    for (int shot = 1; shot <= 3; shot++)
                    {
                        if (arrows == 0)
                        {
                            Console.WriteLine("Out of arrows!");
                        }
                        else
                        {
                            arrows--;
                            Console.WriteLine($"Arrows: {arrows}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Wrapping on purpose",
                Prompt = """
                    This program won't run: the compiler reports **CS0220**, `The operation overflows at compile time in checked mode`. Here the wrap is wanted. Tell the compiler so with `unchecked(...)`, so it prints:

                    ```text
                    -2147483648
                    ```
                    """,
                StarterCode = """
                    int wrapped = int.MaxValue + 1;
                    Console.WriteLine(wrapped);
                    """,
                ExpectedOutput = "-2147483648",
                MustContain = ["unchecked("],
                Hint = "Put unchecked( before int.MaxValue + 1 and a ) after it, so the whole sum is inside the brackets.",
                Solution = """
                    int wrapped = unchecked(int.MaxValue + 1);
                    Console.WriteLine(wrapped);
                    """,
            },
            new Exercise
            {
                Id = "1.10.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The cursed coin",
                Prompt = """
                    A cursed coin doubles the XP it holds every night, starting with 1000000 on night 1. Keep the XP in an int. Print night 1, then keep doubling, and printing, while it's safe: doubling is safe while the XP is no more than `int.MaxValue / 2`. Finish with a line saying why it stopped:

                    ```text
                    Night 1: 1000000 XP
                    Night 2: 2000000 XP
                    Night 3: 4000000 XP
                    Night 4: 8000000 XP
                    Night 5: 16000000 XP
                    Night 6: 32000000 XP
                    Night 7: 64000000 XP
                    Night 8: 128000000 XP
                    Night 9: 256000000 XP
                    Night 10: 512000000 XP
                    Night 11: 1024000000 XP
                    Night 12: 2048000000 XP
                    Doubling again would overflow, so the curse ends.
                    ```
                    """,
                ExpectedOutput = "Night 1: 1000000 XP\nNight 2: 2000000 XP\nNight 3: 4000000 XP\nNight 4: 8000000 XP\nNight 5: 16000000 XP\nNight 6: 32000000 XP\nNight 7: 64000000 XP\nNight 8: 128000000 XP\nNight 9: 256000000 XP\nNight 10: 512000000 XP\nNight 11: 1024000000 XP\nNight 12: 2048000000 XP\nDoubling again would overflow, so the curse ends.",
                MustContain = ["int.MaxValue / 2", "while ("],
                MustNotContain = ["2048000000"],
                Hint = "Print night 1 first. Then while (xp <= int.MaxValue / 2): double xp, add 1 to the night, and print. The loop's condition is the safety check.",
                Solution = """
                    int xp = 1000000;
                    int night = 1;
                    Console.WriteLine($"Night {night}: {xp} XP");
                    while (xp <= int.MaxValue / 2)
                    {
                        xp *= 2;
                        night++;
                        Console.WriteLine($"Night {night}: {xp} XP");
                    }
                    Console.WriteLine("Doubling again would overflow, so the curse ends.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.7.d1",
                Prompt = "This program stops with `OverflowException: Arithmetic operation resulted in an overflow.` The checked is doing its job: the answer is too big for an int. Keep the checked, and change the types so it prints `Total: 5000000000`.",
                BrokenCode = """
                    int gold = 5000000;
                    int total = checked(gold * 1000);
                    Console.WriteLine($"Total: {total}");
                    """,
                ExpectedOutput = "Total: 5000000000",
                Hint = "Make gold a long, so the multiplication is done with longs, and make total a long to hold the answer.",
                Solution = """
                    long gold = 5000000;
                    long total = checked(gold * 1000);
                    Console.WriteLine($"Total: {total}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.7.d2",
                Prompt = "This program should say `Your purse is full.`, because 1000 more gold would go past int.MaxValue. Instead it takes the gold, and prints a negative number. Fix the check.",
                BrokenCode = """
                    int gold = 2147483000;
                    int reward = 1000;
                    if (gold + reward > int.MaxValue)
                    {
                        Console.WriteLine("Your purse is full.");
                    }
                    else
                    {
                        gold += reward;
                        Console.WriteLine($"Gold: {gold}");
                    }
                    """,
                ExpectedOutput = "Your purse is full.",
                Hint = "gold + reward has already wrapped round to a negative number before it's compared. Compare gold with int.MaxValue - reward instead.",
                Solution = """
                    int gold = 2147483000;
                    int reward = 1000;
                    if (gold > int.MaxValue - reward)
                    {
                        Console.WriteLine("Your purse is full.");
                    }
                    else
                    {
                        gold += reward;
                        Console.WriteLine($"Gold: {gold}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is overflow?",
                null,
                ["An answer too big or too small for its type", "A loop that never ends", "Too many variables in one program", "More output than the console can show"],
                0,
                "Every type has a range. An answer outside it doesn't fit, and with ints it wraps round to the other end."),
            new QuizQuestion(
                "What happens, unless you say otherwise, when an int goes past int.MaxValue?",
                null,
                ["It wraps round to int.MinValue, with no error", "The program stops", "It stays at int.MaxValue", "It turns into a long"],
                0,
                "Sums are unchecked unless you say otherwise, so overflow quietly wraps round."),
            new QuizQuestion(
                "What does checked do?",
                null,
                ["Makes overflow stop the program with an OverflowException", "Fixes overflow by switching to a long", "Checks the spelling of a sum", "Rounds the answer to fit"],
                0,
                "It doesn't stop overflow happening; it makes sure you find out, at the line where it happened."),
            new QuizQuestion(
                "Why is if (gold + reward > int.MaxValue) no use as a check?",
                null,
                ["gold + reward has already wrapped before it's compared", "int.MaxValue can't be compared with anything", "It only works inside checked", "> doesn't work on ints"],
                0,
                "No int is ever bigger than int.MaxValue. Check before adding: gold > int.MaxValue - reward."),
            new QuizQuestion(
                "When does the compiler report CS0220?",
                null,
                ["When a sum of values written in the code overflows", "When any int is bigger than a million", "When you forget to use checked", "When a double is divided by zero"],
                0,
                "The compiler works out sums of values written in the code itself, and always checks them."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.7.c1", "What is overflow?", "An answer too big or too small for its type. With whole numbers it wraps round to the other end of the range, with no error."),
            new RecapCard("1.10.7.c2", "What does checked(...) do?", "Makes overflow inside it throw an OverflowException, instead of quietly giving a wrong number."),
            new RecapCard("1.10.7.c3", "How do you check that gold + reward won't overflow?", "Before adding: if gold > int.MaxValue - reward, the sum would go past the top."),
            new RecapCard("1.10.7.c4", "What's usually the best fix for overflow?", "A bigger type, such as long, when the number can really grow; or a limit, with Math.Min, when the game has one."),
        ],
    };

    private static LessonContent RoundingProperly() => new()
    {
        LessonId = "1.10.8",
        Concept = """
            Lesson 1.10.3 showed that `Math.Round(2.5)` is 2, but `Math.Round(3.5)` is 4. That isn't a mistake. When a value is exactly halfway between two neighbours, something has to decide which way it goes, and C# has a rule for it. This lesson shows that rule, how to choose a different one, and how to round to a set number of decimal places.

            **Rounding to places.** `Math.Round(value, digits)` keeps that many decimal places: `Math.Round(7.456, 2)` is 7.46. It gives back the type you give it: a double for a double, and a decimal for a decimal.

            **Only halves need a rule.** Most values are nearer one neighbour than the other: 2.4 rounds to 2 and 2.6 to 3, whatever the rule. The question is only for values exactly halfway, such as 2.5, or 0.125 rounded to two places.

            **The default: to the even neighbour.** Unless you say otherwise, a value exactly halfway goes to whichever neighbour is even: 2.5 becomes 2, 3.5 becomes 4, and 4.5 becomes 4. This is **banker's rounding**. If halves always went up, totals made from thousands of rounded values would creep upwards. Going to the even neighbour sends half of the halves up and half down, so totals stay fair.

            Think of splitting 7 coins between two companions: someone has to get the odd one. A rounding rule is the agreement about who. Whatever you choose, choose it on purpose.

            **Choosing the rule.** Give Math.Round a MidpointRounding value as its last argument:

            - `MidpointRounding.ToEven` is the default: banker's rounding.
            - `MidpointRounding.AwayFromZero` sends halves away from zero, the way most people learn at school: 2.5 becomes 3, and -2.5 becomes -3.

            ```
            Console.WriteLine(Math.Round(2.5));
            Console.WriteLine(Math.Round(2.5, MidpointRounding.AwayFromZero));
            Console.WriteLine(Math.Round(2.665m, 2));
            Console.WriteLine(Math.Round(2.665m, 2, MidpointRounding.AwayFromZero));
            ```

            ```text
            2
            3
            2.66
            2.67
            ```

            - Line 1 gives no rule, so it's banker's rounding: 2.5 goes to the even neighbour, 2.
            - Line 2 sends the half away from zero, to 3.
            - Line 3 rounds 2.665 to 2 places. It's exactly halfway between 2.66 and 2.67, and 6 is even, so it's 2.66.
            - Line 4 sends that half away from zero: 2.67.

            MidpointRounding has three more values, ToZero, ToNegativeInfinity and ToPositiveInfinity. They aren't about halves at all: they push every value the same way, towards zero, down or up.

            **Which rule when:**

            1. Numbers you show the player: AwayFromZero, because it's what people expect.
            2. Totals over many values: the default, so they don't drift.
            3. A game rule that says "rounded down" or "rounded up": Math.Floor or Math.Ceiling.

            **Use decimals when halves matter.** A double that looks halfway, such as 2.675, is really stored a tiny bit above or below it (lesson 1.10.6), so the rule may never come into play. The decimal 2.675m is exactly halfway, so the rule you choose always decides. For money, round decimals.

            **Round once, at the end.** Rounding part of the way through can push a value over a halfway point it never reached. 2.46 rounded to one place is 2.5, and 2.5 rounded away from zero is 3. But 2.46 rounded once, straight to a whole number, is 2.

            **Rounding isn't formatting.** `{price:F2}` only changes the text that's shown. Math.Round changes the value itself. Use Math.Round when the rounded number is kept or used again, such as a price stored in a shop, and a format specifier when you're only showing it.

            **Common mistakes:**

            - Leaving out the type's name: `Math.Round(2.5, AwayFromZero)` is **CS0103**, `The name 'AwayFromZero' does not exist in the current context`. Write `MidpointRounding.AwayFromZero`.
            - Rounding an int: when gold is an int, `Math.Round(gold / 3)` is **CS0121**, which begins `The call is ambiguous between the following methods or properties`. There's no Math.Round for ints, and C# can't choose between the double one and the decimal one. Divide by 3.0, so there's a fraction to round.
            - Expecting an int back: `int whole = Math.Round(2.7);` is **CS0266**, because the answer is a double. Lesson 1.11.4 shows how to turn it into an int.
            """,
        UnderTheHood = """
            Why is banker's rounding fairer? Round 0.5, 1.5, 2.5 and 3.5 to whole numbers. Their real total is 8. Rounding every half up gives 1 + 2 + 3 + 4, which is 10: two too many. Rounding to even gives 0 + 2 + 2 + 4, which is 8, exactly right. Over thousands of sales, a bias like that adds up to real money, which is why banks have long used this rule. It's also the rule processors use when the answer to a floating-point sum falls exactly halfway between two values they can store.

            A decimal stores its digits exactly, so Math.Round sees 2.665m as truly halfway, and the rule you pass is the one that decides. A double is usually a tiny bit away from the decimal you wrote. Math.Round works on the stored value, so for doubles the halfway rule only matters for values that really are halfway, such as 2.5, which can be stored exactly.

            Math.Round can keep up to 15 decimal places for a double and 28 for a decimal. Asking for more stops the program with an exception, because no double or decimal has more places to keep.
            """,
        Examples =
        [
            new WorkedExample(
                "Halves, both ways",
                """
                double[] values = [0.5, 1.5, 2.5, 3.5];
                foreach (double value in values)
                {
                    double toEven = Math.Round(value);
                    double away = Math.Round(value, MidpointRounding.AwayFromZero);
                    Console.WriteLine($"{value}: to even {toEven}, away from zero {away}");
                }
                """,
                """
                This prints:

                ```text
                0.5: to even 0, away from zero 1
                1.5: to even 2, away from zero 2
                2.5: to even 2, away from zero 3
                3.5: to even 4, away from zero 4
                ```

                Every value here is exactly halfway, so the rule decides each one. To even, they go to 0, 2, 2 and 4, which add up to 8, the same as the values. Away from zero, they go to 1, 2, 3 and 4, which add up to 10.

                **Try this:** add -2.5 to the array. To even, it's -2; away from zero, it's -3.
                """),
            new WorkedExample(
                "Prices to the penny",
                """
                decimal price = 12.345m;
                Console.WriteLine(Math.Round(price, 2));
                Console.WriteLine(Math.Round(price, 2, MidpointRounding.AwayFromZero));

                decimal discounted = price * 0.9m;
                Console.WriteLine(discounted);
                Console.WriteLine(Math.Round(discounted, 2));
                """,
                """
                This prints `12.34`, `12.35`, `11.1105` and `11.11`.

                - 12.345 is exactly halfway between 12.34 and 12.35. Banker's rounding picks the even 4; away from zero picks 12.35.
                - A tenth off gives 11.1105, with four places, because multiplying decimals adds their places together.
                - 11.1105 isn't halfway: it's nearer 11.11, so both rules agree.

                **Try this:** change the price to 12.355m. The first two lines now agree, because 6 is the even neighbour and it's also away from zero.
                """),
            new WorkedExample(
                "Round once, at the end",
                """
                decimal reading = 2.46m;
                decimal twice = Math.Round(Math.Round(reading, 1), MidpointRounding.AwayFromZero);
                decimal once = Math.Round(reading, MidpointRounding.AwayFromZero);
                Console.WriteLine($"Rounded twice: {twice}");
                Console.WriteLine($"Rounded once: {once}");
                """,
                """
                This prints `Rounded twice: 3` and `Rounded once: 2`.

                The first line rounds 2.46 to one place, 2.5, and then rounds that to a whole number. 2.5 is exactly halfway, so away from zero takes it to 3. But 2.46 was never halfway: it's nearer 2. Rounding once, at the end, gets that right.

                **Try this:** change the reading to 2.44m. Rounded to one place it's 2.4, so both ways now give 2.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Math.Round(4.5));
                """,
                "What does this print?",
                ["4", "5", "4.5", "4.0"],
                0,
                "4.5 is exactly halfway, and the default is banker's rounding: to the even neighbour, 4."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Round(4.5, MidpointRounding.AwayFromZero));
                """,
                "What does this print?",
                ["5", "4", "4.5", "An error"],
                0,
                "AwayFromZero sends a half away from zero, so 4.5 goes up to 5."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Round(7.456, 2));
                """,
                "What does this print?",
                ["7.46", "7.45", "7.5", "7"],
                0,
                "The second argument keeps 2 decimal places. 7.456 is nearer 7.46 than 7.45, so no halfway rule is needed."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Round(-2.5, MidpointRounding.AwayFromZero));
                """,
                "What does this print?",
                ["-3", "-2", "3", "-2.5"],
                0,
                "Away from zero means further from 0 on either side, so for a negative number it goes down: -3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Round like a shopkeeper",
                Prompt = """
                    A shopkeeper rounds a price of 2.5 gold to the nearest whole coin, and expects 3. This program prints `Price: 2 gold`, because of banker's rounding. Choose the rule that sends halves away from zero, so it prints:

                    ```text
                    Price: 3 gold
                    ```
                    """,
                StarterCode = """
                    double price = 2.5;
                    Console.WriteLine($"Price: {Math.Round(price)} gold");
                    """,
                ExpectedOutput = "Price: 3 gold",
                MustContain = ["MidpointRounding.AwayFromZero"],
                Hint = "Give Math.Round a second argument: MidpointRounding.AwayFromZero.",
                Solution = """
                    double price = 2.5;
                    Console.WriteLine($"Price: {Math.Round(price, MidpointRounding.AwayFromZero)} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Halves to even",
                Prompt = """
                    Write a program with the doubles `[1.5, 2.5, 3.5, 4.5]` in an array. Round each one with Math.Round's default rule, and print:

                    ```text
                    1.5 rounds to 2
                    2.5 rounds to 2
                    3.5 rounds to 4
                    4.5 rounds to 4
                    ```
                    """,
                ExpectedOutput = "1.5 rounds to 2\n2.5 rounds to 2\n3.5 rounds to 4\n4.5 rounds to 4",
                MustContain = ["Math.Round(", "foreach ("],
                MustNotContain = ["rounds to 2", "rounds to 4"],
                Hint = "A foreach over the array. Print the value and Math.Round(value) in braces.",
                Solution = """
                    double[] values = [1.5, 2.5, 3.5, 4.5];
                    foreach (double value in values)
                    {
                        Console.WriteLine($"{value} rounds to {Math.Round(value)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.8.e3",
                Tier = ExerciseTier.Core,
                Title = "A price rise",
                Prompt = """
                    A potion costs 9.99 gold, and the price goes up by 15%, which is multiplying by 1.15. Write a program with both numbers as decimals that rounds the new price to 2 places with Math.Round, and prints:

                    ```text
                    New price: 11.49 gold
                    ```
                    """,
                ExpectedOutput = "New price: 11.49 gold",
                MustContain = ["Math.Round(", "decimal "],
                MustNotContain = ["11.49"],
                Hint = "9.99m * 1.15m is 11.4885. Math.Round(newPrice, 2) keeps two places.",
                Solution = """
                    decimal price = 9.99m;
                    decimal newPrice = Math.Round(price * 1.15m, 2);
                    Console.WriteLine($"New price: {newPrice} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Away from zero, both ways",
                Prompt = """
                    Write a program that rounds 2.5 and -2.5 away from zero, and prints:

                    ```text
                    2.5 becomes 3
                    -2.5 becomes -3
                    ```
                    """,
                ExpectedOutput = "2.5 becomes 3\n-2.5 becomes -3",
                MustContain = ["MidpointRounding.AwayFromZero"],
                MustNotContain = ["becomes 3", "becomes -3"],
                Hint = "Math.Round(value, MidpointRounding.AwayFromZero) for each. Away from zero means down for a negative number.",
                Solution = """
                    double up = 2.5;
                    double down = -2.5;
                    Console.WriteLine($"{up} becomes {Math.Round(up, MidpointRounding.AwayFromZero)}");
                    Console.WriteLine($"{down} becomes {Math.Round(down, MidpointRounding.AwayFromZero)}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the bank and the school",
                Prompt = """
                    Without looking back, write a program that rounds the decimal 0.125 to 2 places twice: once with the default rule, and once away from zero:

                    ```text
                    Banker's rounding: 0.12
                    Away from zero: 0.13
                    ```
                    """,
                ExpectedOutput = "Banker's rounding: 0.12\nAway from zero: 0.13",
                MustContain = ["Math.Round(", "MidpointRounding.AwayFromZero", "0.125m"],
                MustNotContain = [": 0.12", ": 0.13"],
                Hint = "0.125 is exactly halfway between 0.12 and 0.13. Math.Round(value, 2) for the default; add MidpointRounding.AwayFromZero for the other.",
                Solution = """
                    decimal value = 0.125m;
                    Console.WriteLine($"Banker's rounding: {Math.Round(value, 2)}");
                    Console.WriteLine($"Away from zero: {Math.Round(value, 2, MidpointRounding.AwayFromZero)}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Fair shares",
                Prompt = """
                    Three companions split 100 gold. Write a program with the gold as a decimal that works out each share, rounded to 2 places. Rounded shares don't always add up to what you started with, so print what they add up to, and what's left in the pot:

                    ```text
                    Each share: 33.33 gold
                    Shared out: 99.99 gold
                    Left in the pot: 0.01 gold
                    ```
                    """,
                ExpectedOutput = "Each share: 33.33 gold\nShared out: 99.99 gold\nLeft in the pot: 0.01 gold",
                MustContain = ["Math.Round(", "decimal "],
                MustNotContain = ["33.33", "99.99", "0.01"],
                Hint = "share = Math.Round(gold / 3, 2). What's shared out is share * 3, and what's left is gold minus that.",
                Solution = """
                    decimal gold = 100m;
                    decimal share = Math.Round(gold / 3, 2);
                    decimal sharedOut = share * 3;
                    Console.WriteLine($"Each share: {share} gold");
                    Console.WriteLine($"Shared out: {sharedOut} gold");
                    Console.WriteLine($"Left in the pot: {gold - sharedOut} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Name the rule",
                Prompt = """
                    This program won't run: the compiler reports **CS0103**, `The name 'AwayFromZero' does not exist in the current context`. Fix it so it prints:

                    ```text
                    7
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Math.Round(6.5, AwayFromZero));
                    """,
                ExpectedOutput = "7",
                MustContain = ["MidpointRounding.AwayFromZero"],
                Hint = "AwayFromZero belongs to MidpointRounding, so write the type's name and a dot in front of it.",
                Solution = """
                    Console.WriteLine(Math.Round(6.5, MidpointRounding.AwayFromZero));
                    """,
            },
            new Exercise
            {
                Id = "1.10.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Quest rewards",
                Prompt = """
                    Three quests give a base XP of `[45, 33, 27]`, in a decimal array, and a bonus multiplies each by 1.5. Print each reward rounded away from zero, as the player sees it. Then show why you round once, at the end: print the sum of the rounded rewards, and the exact total rounded once:

                    ```text
                    Quest 1: 68 XP
                    Quest 2: 50 XP
                    Quest 3: 41 XP
                    Sum of rounded rewards: 159 XP
                    Total rounded once: 158 XP
                    ```
                    """,
                ExpectedOutput = "Quest 1: 68 XP\nQuest 2: 50 XP\nQuest 3: 41 XP\nSum of rounded rewards: 159 XP\nTotal rounded once: 158 XP",
                MustContain = ["MidpointRounding.AwayFromZero", "decimal[]"],
                MustNotContain = ["68", "159", "158"],
                Hint = "In a loop, work out each exact reward. Add it to an exact total, round it away from zero, print it, and add the rounded one to a second total. Round the exact total once, after the loop.",
                Solution = """
                    decimal[] baseXp = [45, 33, 27];
                    decimal bonus = 1.5m;
                    decimal exactTotal = 0;
                    decimal roundedTotal = 0;
                    for (int i = 0; i < baseXp.Length; i++)
                    {
                        decimal exact = baseXp[i] * bonus;
                        decimal shown = Math.Round(exact, MidpointRounding.AwayFromZero);
                        exactTotal += exact;
                        roundedTotal += shown;
                        Console.WriteLine($"Quest {i + 1}: {shown} XP");
                    }
                    Console.WriteLine($"Sum of rounded rewards: {roundedTotal} XP");
                    Console.WriteLine($"Total rounded once: {Math.Round(exactTotal, MidpointRounding.AwayFromZero)} XP");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.8.d1",
                Prompt = "This program won't run: the compiler reports **CS0121**, which begins `The call is ambiguous between the following methods or properties`. 11 gold shared 4 ways is 2.75 each, so it should print `Each share: 3`. Fix it.",
                BrokenCode = """
                    int gold = 11;
                    double share = Math.Round(gold / 4);
                    Console.WriteLine($"Each share: {share}");
                    """,
                ExpectedOutput = "Each share: 3",
                Hint = "gold / 4 divides two ints, so it's an int, and Math.Round has no version for ints. Divide by 4.0 so there's a fraction to round.",
                Solution = """
                    int gold = 11;
                    double share = Math.Round(gold / 4.0);
                    Console.WriteLine($"Each share: {share}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is banker's rounding?",
                null,
                ["Sending a value exactly halfway to the even neighbour", "Always rounding halves up", "Always rounding down", "Rounding to two decimal places"],
                0,
                "2.5 becomes 2 and 3.5 becomes 4. It's Math.Round's default, and it keeps totals from drifting."),
            new QuizQuestion(
                "What does Math.Round(2.5) give?",
                null,
                ["2", "3", "2.5", "An error"],
                0,
                "With no rule given, a half goes to the even neighbour, and 2 is even."),
            new QuizQuestion(
                "How do you round halves away from zero?",
                null,
                ["Math.Round(value, MidpointRounding.AwayFromZero)", "Math.Round(value, AwayFromZero)", "Math.Ceiling(value)", "Math.Round(value, 0.5)"],
                0,
                "The rule is a MidpointRounding value, written with its type's name. Ceiling rounds everything up, not just halves."),
            new QuizQuestion(
                "Why round money as decimals rather than doubles?",
                null,
                ["A decimal holds a value like 2.675 exactly, so the halfway rule you choose always applies", "Math.Round doesn't work on doubles", "Rounding decimals is faster", "A double can't have two decimal places"],
                0,
                "A double that looks halfway is usually stored a tiny bit off, so it may not really be halfway at all."),
            new QuizQuestion(
                "What's the difference between {price:F2} and Math.Round(price, 2)?",
                null,
                ["F2 only changes the text shown; Math.Round changes the value", "There's no difference", "F2 rounds up and Math.Round rounds down", "Math.Round only works on ints"],
                0,
                "Use a format specifier to show a number, and Math.Round when the rounded value is kept or used again."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.8.c1", "What is banker's rounding?", "Sending a value exactly halfway to the even neighbour: 2.5 becomes 2, 3.5 becomes 4. It's Math.Round's default."),
            new RecapCard("1.10.8.c2", "How do you round 2.5 to 3?", "Math.Round(2.5, MidpointRounding.AwayFromZero)."),
            new RecapCard("1.10.8.c3", "How do you round to two decimal places?", "Math.Round(value, 2), adding MidpointRounding.AwayFromZero as a third argument to choose the rule for halves."),
            new RecapCard("1.10.8.c4", "Why round once, at the end?", "Rounding part of the way through can push a value over a halfway point it never reached: 2.46 becomes 2.5, then 3, when it's really nearer 2."),
        ],
    };

    private static LessonContent ConstantsAndNumberLiterals() => new()
    {
        LessonId = "1.10.9",
        Concept = """
            Some values never change while a program runs: the level cap, the number of copper in a gold, the name of the game. A **constant** is a named value that can never change, and you make one with `const`.

            **A program with constants:**

            ```
            const int MaxLevel = 60;
            const int CopperPerGold = 100;
            int level = 58;
            Console.WriteLine($"Levels to go: {MaxLevel - level}");
            Console.WriteLine($"250 copper is {250 / CopperPerGold} gold.");
            ```

            ```text
            Levels to go: 2
            250 copper is 2 gold.
            ```

            - `const` goes in front of the type, and makes this a constant rather than a variable.
            - `int MaxLevel = 60` looks just like a variable: the type, the name and the value.
            - From then on, `MaxLevel` means 60 everywhere you use it.

            Think of a character sheet and a rulebook. Your health is written on the sheet in pencil, and it changes all the time. The level cap is printed in the rulebook: everyone reads it, and nobody rubs it out.

            **Why use one?**

            - A name for a number. A bare 60 in the middle of a sum is a mystery; `MaxLevel` explains itself.
            - One place to change. If the cap rises to 70, you change one line, not every 60 in the program.
            - Safety. Nothing can change a constant by accident.

            Constants are usually named with a capital letter at the start of every word, like `MaxLevel`, so they stand out from variables.

            **The rules:**

            1. Give it its value straight away.
            2. The value must be known before the program runs: values written in the code, other constants, and sums of them. `const int SecondsPerHour = 60 * 60;` is fine.
            3. It can never be assigned again.
            4. Constants can be numbers, bools, chars and strings.

            **More ways to write numbers.** Every number you've written so far has been in tens. C# has three more ways to write a number in your code:

            - A **digit separator** is an underscore inside a number, there to make it easier to read: `1_000_000` is one million. The compiler ignores it.
            - **Hexadecimal**, or hex, counts in sixteens. Its digits are 0 to 9 and then A to F for ten to fifteen, and it's written with 0x in front. `0xFF` is 15 sixteens and 15 ones, which is 255. You'll meet hex in colour codes, such as 0xFF8C00 for ember orange.
            - **Binary** counts in twos, with only the digits 0 and 1, and it's written with 0b in front. `0b101` is one 4, no 2s and one 1, which is 5. Lesson 1.10.10 uses binary to switch single digits on and off.

            **They're only spellings.** `255`, `0xFF` and `0b1111_1111` are the same int, and printing any of them prints 255. To show a number in hex or binary, use a format specifier: `{255:X}` shows `FF`, and `{5:B4}` shows `0101`. X means hex, B means binary, and the number after it is the least number of digits to show.

            **Common mistakes:**

            - No value: `const int MaxLevel;` is **CS0145**, `A const field requires a value to be provided`.
            - A value that comes from a variable: `const int Cap = level * 10;` is **CS0133**, `The expression being assigned to 'Cap' must be constant`. If it depends on something that changes, it's a variable.
            - Changing a constant: `MaxLevel = 70;` is **CS0131**, `The left-hand side of an assignment must be a variable, property or indexer`.
            """,
        UnderTheHood = """
            A constant isn't a box at all. Wherever you use its name, the compiler puts the value itself: `Console.WriteLine(MaxLevel);` turns into exactly the same program as `Console.WriteLine(60);`. That's why a constant's value must be known before the program runs, and why it can't change: there's nothing in memory to change.

            The compiler also works out sums of constants itself. `const int SecondsPerDay = 24 * 60 * 60;` puts 86400 straight into the program, with nothing left to multiply when it runs. It's the same reason the compiler caught `int.MaxValue + 1` in lesson 1.10.7.

            Underscores, 0x and 0b only exist in your code. The compiler reads each number, throws the underscores away and works out its value, so `255`, `0xFF` and `0b1111_1111` turn into exactly the same program.

            Why is hex so popular with programmers? Each hex digit stands for exactly four binary digits: F is 1111, so 0xFF is 0b1111_1111. Long rows of 0s and 1s are hard to read, and hex is a short way to write them. A colour like 0xFF8C00 is three pairs of hex digits: FF for red, 8C for green and 00 for blue, each from 0 to 255.
            """,
        Examples =
        [
            new WorkedExample(
                "Names for numbers",
                """
                const int MaxLevel = 60;
                const int CopperPerGold = 100;
                int level = 58;
                Console.WriteLine($"Levels to go: {MaxLevel - level}");
                Console.WriteLine($"250 copper is {250 / CopperPerGold} gold.");
                """,
                """
                This prints `Levels to go: 2` and `250 copper is 2 gold.`

                Read the sums aloud: "the max level minus the level", "250 divided by the copper per gold". The names say what the numbers mean, so nobody has to guess what 60 and 100 are for.

                **Try this:** add `MaxLevel = 70;` on a new line. The compiler reports CS0131: a constant can't be changed.
                """),
            new WorkedExample(
                "Numbers that are easy to read",
                """
                int townGold = 1_250_000;
                long kingdomGold = 4_050_000_000;
                Console.WriteLine($"Town: {townGold} gold");
                Console.WriteLine($"Kingdom: {kingdomGold} gold");
                """,
                """
                This prints `Town: 1250000 gold` and `Kingdom: 4050000000 gold`.

                The underscores make the numbers easy to check in the code: you can see at a glance that the second is over four billion, so it needs a long. They're never printed, because they aren't part of the number.

                **Try this:** move an underscore, as in `12_50_000`. It's still the same number: the compiler doesn't mind where they go, as long as they're between digits.
                """),
            new WorkedExample(
                "Hex and binary",
                """
                int fromHex = 0xFF;
                int fromBinary = 0b101;
                Console.WriteLine($"0xFF is {fromHex}");
                Console.WriteLine($"0b101 is {fromBinary}");
                Console.WriteLine($"255 in hex: {255:X}");
                Console.WriteLine($"5 in binary: {5:B4}");
                const int EmberOrange = 0xFF8C00;
                Console.WriteLine($"Ember orange: {EmberOrange:X6}");
                """,
                """
                This prints:

                ```text
                0xFF is 255
                0b101 is 5
                255 in hex: FF
                5 in binary: 0101
                Ember orange: FF8C00
                ```

                - Numbers written in hex or binary are ordinary ints, so they print in tens.
                - `:X` shows a number in hex, and `:B4` shows it in binary with at least 4 digits.
                - `:X6` shows at least 6 hex digits, which is how colour codes are written.

                **Try this:** print `{EmberOrange}` with no format specifier. It's 16747520, which is why colours are written in hex.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(0x10);
                """,
                "What does this print?",
                ["16", "10", "0x10", "2"],
                0,
                "0x10 is hex: one sixteen and no ones. Numbers always print in tens unless you ask otherwise."),
            new PredictQuestion(
                """
                Console.WriteLine(0b110);
                """,
                "What does this print?",
                ["6", "110", "3", "4"],
                0,
                "0b110 is binary: one 4, one 2 and no 1s, which is 6."),
            new PredictQuestion(
                """
                Console.WriteLine(1_000 + 1);
                """,
                "What does this print?",
                ["1001", "1_001", "An error", "2"],
                0,
                "The underscore is a digit separator, so 1_000 is just 1000. It's never printed."),
            new PredictQuestion(
                """
                const int MaxLevel = 60;
                MaxLevel = 70;
                Console.WriteLine(MaxLevel);
                """,
                "What happens?",
                ["Error CS0131: a constant can't be assigned", "It prints 70", "It prints 60", "It prints 130"],
                0,
                "A constant can never change, so assigning to it is an error, and the program never runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Name the number",
                Prompt = """
                    This program works, but nobody reading it knows what 60 is. Add a constant, `const int MaxLevel = 60;`, and use it in the sum instead of 60, so it still prints:

                    ```text
                    Levels to the cap: 8
                    ```
                    """,
                StarterCode = """
                    int level = 52;
                    Console.WriteLine($"Levels to the cap: {60 - level}");
                    """,
                ExpectedOutput = "Levels to the cap: 8",
                MustContain = ["const int MaxLevel = 60;", "MaxLevel - level"],
                Hint = "Put the constant on the first line. Then replace 60 in the braces with MaxLevel.",
                Solution = """
                    const int MaxLevel = 60;
                    int level = 52;
                    Console.WriteLine($"Levels to the cap: {MaxLevel - level}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Copper, silver and gold",
                Prompt = """
                    Write a program with two constants, `CopperPerSilver` and `SilverPerGold`, both 100, and a third, `CopperPerGold`, worked out from those two. Print:

                    ```text
                    A gold is 10000 copper.
                    ```
                    """,
                ExpectedOutput = "A gold is 10000 copper.",
                MustContain = ["const int CopperPerSilver", "const int SilverPerGold", "const int CopperPerGold"],
                MustNotContain = ["10000", "10_000"],
                Hint = "A constant's value can be a sum of other constants: const int CopperPerGold = CopperPerSilver * SilverPerGold;",
                Solution = """
                    const int CopperPerSilver = 100;
                    const int SilverPerGold = 100;
                    const int CopperPerGold = CopperPerSilver * SilverPerGold;
                    Console.WriteLine($"A gold is {CopperPerGold} copper.");
                    """,
            },
            new Exercise
            {
                Id = "1.10.9.e3",
                Tier = ExerciseTier.Core,
                Title = "A readable hoard",
                Prompt = """
                    A dragon's hoard holds 2,750,000 gold, and a tribute of 10,000 more arrives. Write both numbers in your code with digit separators, and print:

                    ```text
                    Hoard: 2750000 gold
                    After the tribute: 2760000 gold
                    ```
                    """,
                ExpectedOutput = "Hoard: 2750000 gold\nAfter the tribute: 2760000 gold",
                MustContain = ["2_750_000", "10_000"],
                MustNotContain = ["2760000", "2_760_000"],
                Hint = "Put an underscore between each group of three digits: 2_750_000. Add the tribute with +=.",
                Solution = """
                    int hoard = 2_750_000;
                    Console.WriteLine($"Hoard: {hoard} gold");
                    hoard += 10_000;
                    Console.WriteLine($"After the tribute: {hoard} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.10.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Hex to tens",
                Prompt = """
                    Write a program that keeps 0x1F, 0xFF and 0x100 in int variables, written in hex, and prints what each one is:

                    ```text
                    0x1F is 31
                    0xFF is 255
                    0x100 is 256
                    ```
                    """,
                ExpectedOutput = "0x1F is 31\n0xFF is 255\n0x100 is 256",
                MustContain = ["= 0x1F", "= 0xFF", "= 0x100"],
                MustNotContain = ["31", "255", "256"],
                Hint = "int small = 0x1F; and so on. Each prints in tens, because it's an ordinary int.",
                Solution = """
                    int small = 0x1F;
                    int middle = 0xFF;
                    int large = 0x100;
                    Console.WriteLine($"0x1F is {small}");
                    Console.WriteLine($"0xFF is {middle}");
                    Console.WriteLine($"0x100 is {large}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the rulebook",
                Prompt = """
                    Without looking back, write a program with two constants: the level cap, 60, and the health a hero gains each level, 14. With `level` set to 20, print:

                    ```text
                    Health from levels: 280
                    Levels left: 40
                    ```
                    """,
                ExpectedOutput = "Health from levels: 280\nLevels left: 40",
                MustContain = ["const int"],
                MustNotContain = ["280", "40"],
                Hint = "const int MaxLevel = 60; and const int HealthPerLevel = 14;. Then level * HealthPerLevel and MaxLevel - level.",
                Solution = """
                    const int MaxLevel = 60;
                    const int HealthPerLevel = 14;
                    int level = 20;
                    Console.WriteLine($"Health from levels: {level * HealthPerLevel}");
                    Console.WriteLine($"Levels left: {MaxLevel - level}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Binary there and back",
                Prompt = """
                    Write a program that keeps 0b1010 and 0b1111_0000 in int variables, written in binary. Print each in tens, then back in binary with 8 digits, using `:B8`:

                    ```text
                    10 is 00001010
                    240 is 11110000
                    ```
                    """,
                ExpectedOutput = "10 is 00001010\n240 is 11110000",
                MustContain = ["0b1010", "0b1111_0000", ":B8"],
                MustNotContain = ["10 is", "240", "00001010", "11110000"],
                Hint = "Each line puts the same variable in braces twice: once on its own, and once with :B8.",
                Solution = """
                    int small = 0b1010;
                    int large = 0b1111_0000;
                    Console.WriteLine($"{small} is {small:B8}");
                    Console.WriteLine($"{large} is {large:B8}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Not a constant after all",
                Prompt = """
                    This program won't run: the compiler reports **CS0133**, `The expression being assigned to 'GoldCap' must be constant`. The cap depends on the level, which can change, so it can't be a constant. Make it an ordinary variable called `goldCap`, so it prints:

                    ```text
                    Gold cap: 1200
                    ```
                    """,
                StarterCode = """
                    int level = 12;
                    const int GoldCap = level * 100;
                    Console.WriteLine($"Gold cap: {GoldCap}");
                    """,
                ExpectedOutput = "Gold cap: 1200",
                MustContain = ["level * 100", "goldCap"],
                MustNotContain = ["const"],
                Hint = "Take away const, and rename it in the camelCase that variables use.",
                Solution = """
                    int level = 12;
                    int goldCap = level * 100;
                    Console.WriteLine($"Gold cap: {goldCap}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Colour codes",
                Prompt = """
                    A colour code such as 0xFF8C00 is three pairs of hex digits: red, green and blue, each from 0 to 255. Write a program with the constant `const int EmberOrange = 0xFF8C00;` that prints it with `:X6`, then pulls out each part with `/` and `%`:

                    - Red is the colour divided by 65536, which is 256 × 256.
                    - Green is the colour divided by 256, then `% 256`.
                    - Blue is the colour `% 256`.

                    ```text
                    Colour: FF8C00
                    Red: 255
                    Green: 140
                    Blue: 0
                    ```
                    """,
                ExpectedOutput = "Colour: FF8C00\nRed: 255\nGreen: 140\nBlue: 0",
                MustContain = ["0xFF8C00", "% 256", ":X6"],
                MustNotContain = ["255", "140"],
                Hint = "Dividing by 256 drops the last pair of hex digits, and % 256 keeps only the last pair. Bracket the division before taking % 256 for green.",
                Solution = """
                    const int EmberOrange = 0xFF8C00;
                    int red = EmberOrange / 65536;
                    int green = (EmberOrange / 256) % 256;
                    int blue = EmberOrange % 256;
                    Console.WriteLine($"Colour: {EmberOrange:X6}");
                    Console.WriteLine($"Red: {red}");
                    Console.WriteLine($"Green: {green}");
                    Console.WriteLine($"Blue: {blue}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.9.d1",
                Prompt = "This program won't run: the compiler reports **CS0131**, `The left-hand side of an assignment must be a variable, property or indexer`. Every hero starts with the same gold, so StartingGold is rightly a constant, but this hero's gold changes. Keep the constant, add a variable for the gold, and make it print `Gold: 75`.",
                BrokenCode = """
                    const int StartingGold = 50;
                    StartingGold += 25;
                    Console.WriteLine($"Gold: {StartingGold}");
                    """,
                ExpectedOutput = "Gold: 75",
                Hint = "A constant can never be assigned, not even with +=. Make a variable that starts with the constant's value, and change that.",
                Solution = """
                    const int StartingGold = 50;
                    int gold = StartingGold;
                    gold += 25;
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a constant?",
                null,
                ["A named value that can never change, made with const", "A variable that holds a number", "A value that can change only once", "A number written in hex"],
                0,
                "const int MaxLevel = 60; gives the value 60 a name, and nothing can change it."),
            new QuizQuestion(
                "Which of these is an error?",
                null,
                ["const int Cap = level * 10;", "const int Cap = 60;", "const int SecondsPerHour = 60 * 60;", "const string Title = \"Emberfall\";"],
                0,
                "level is a variable, so its value isn't known before the program runs. That's CS0133."),
            new QuizQuestion(
                "What is 0xFF?",
                null,
                ["255", "15", "256", "100"],
                0,
                "Hex counts in sixteens: F is 15, so 0xFF is 15 sixteens and 15 ones, 240 + 15."),
            new QuizQuestion(
                "What is 0b101?",
                null,
                ["5", "101", "3", "6"],
                0,
                "Binary counts in twos: one 4, no 2s and one 1."),
            new QuizQuestion(
                "What does a digit separator do?",
                null,
                ["Makes a number easier to read; the compiler ignores it", "Splits a number into two numbers", "Makes the number a long", "Prints a comma in the output"],
                0,
                "1_000_000 is exactly the same number as 1000000. The underscores are only for people reading the code."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.9.c1", "How do you make a constant?", "Write const before the type: const int MaxLevel = 60;. It needs a value straight away, and can never change."),
            new RecapCard("1.10.9.c2", "Why use a constant instead of a bare number?", "Its name says what the number means, and if the value ever changes, you change one line."),
            new RecapCard("1.10.9.c3", "What are 0xFF and 0b101?", "255 written in hexadecimal, and 5 written in binary. They print as 255 and 5."),
            new RecapCard("1.10.9.c4", "What does 1_000_000 mean?", "One million. The underscores are digit separators, there only to make the number easier to read."),
        ],
    };

    private static LessonContent BitwiseAndShiftOperators() => new()
    {
        LessonId = "1.10.10",
        Concept = """
            Every number in a computer is stored as a row of **bits**. A **bit** is the smallest piece of data a computer stores: a single 0 or 1. When you wrote numbers in binary in the last lesson, like `0b0101`, each digit was one bit. Most of the time you never think about them. But sometimes single bits are handy: one int can hold 32 separate yes-or-no answers, one in each bit, such as which status effects a hero is suffering from.

            Think of a row of light switches on a wall. Each switch is on or off, and the whole row together tells you how the room is lit. The number is the row, and each bit is one switch.

            **Giving each bit a meaning:**

            ```
            const int Poisoned = 0b0001;
            const int Burning = 0b0010;
            const int Stunned = 0b0100;
            int effects = 0;
            effects = effects | Poisoned;
            effects = effects | Stunned;
            Console.WriteLine($"Effects: {effects:B4}");
            Console.WriteLine($"Stunned? {(effects & Stunned) != 0}");
            Console.WriteLine($"Burning? {(effects & Burning) != 0}");
            ```

            ```text
            Effects: 0101
            Stunned? True
            Burning? False
            ```

            - Each constant has exactly one bit switched on, a different one each time.
            - `|` switches bits on: a bit is on in the answer if it's on in either side. After two `|`s, the Poisoned and Stunned bits are both on.
            - `&` keeps only the bits that are on in both sides. `effects & Stunned` is Stunned's bit if effects has it, and 0 if it doesn't, so `!= 0` asks "is that switch on?"
            - `{effects:B4}` shows the row of switches, as you saw in lesson 1.10.9.

            **The four bitwise operators.** A **bitwise operator** works on each bit of a number separately, lining two numbers up bit by bit:

            - `&` (and): a bit is on only if it's on in both. `0b1100 & 0b1010` is `0b1000`.
            - `|` (or): a bit is on if it's on in either. `0b1100 | 0b1010` is `0b1110`.
            - `^` (exclusive or): a bit is on if it's on in one but not both. `0b1100 ^ 0b1010` is `0b0110`. It's handy for flipping a switch.
            - `~` (not): flips every bit. `effects & ~Poisoned` keeps every bit except Poisoned's, which switches poison off.

            They have shortcuts, like `+=`: `effects |= Burning;` switches Burning on, and `effects &= ~Burning;` switches it off again. They look like `&&` and `||` from lesson 1.4.7, but those work on bools, one true or false at a time; these work on every bit of a number at once.

            **Shifts.** A **shift** moves all of a number's bits left or right. `1 << 3` moves a 1 three places left, giving `0b1000`, which is 8. One place left doubles a number, and one place right halves it, dropping any remainder: `40 >> 1` is 20, and `7 >> 1` is 3. `1 << n` is a quick way to make a number with only one bit switched on.

            **The rules:**

            1. Give each yes-or-no its own bit: 1, 2, 4, 8, 16 and so on, each double the one before. `1 << 0`, `1 << 1`, `1 << 2` and so on make them for you.
            2. Switch on with `|`, test with `&`, switch off with `& ~`, and flip with `^`.
            3. Always put brackets round a test: `(effects & Stunned) != 0`.

            **Common mistakes:**

            - No brackets round the test: in `effects & Stunned != 0`, the `!=` goes first, so C# tries to `&` an int with a bool. That's **CS0019**, `Operator '&' cannot be applied to operands of type 'int' and 'bool'`.
            - `&&` where you meant `&`: `effects && Stunned` is **CS0019** too, because `&&` only works on bools.
            - Two effects sharing a bit: if Burning and Stunned were both 2, switching one on would switch both on.
            - `^` for "to the power of": `2 ^ 3` is 1, not 8. For powers, use Math.Pow, or `1 << n` for powers of 2.
            """,
        UnderTheHood = """
            An int is 32 bits. The rightmost bit is worth 1, the next 2, then 4, 8, 16 and so on, doubling each time. The leftmost bit is special: it's worth -2,147,483,648, and it's how negative numbers are stored. That's why int.MaxValue is 2,147,483,647: every bit on except the leftmost.

            `~` flips every bit, the leftmost one included, so `~0` is -1, with all 32 bits on. For any int, `~x` is the same as `-x - 1`. In a test like `effects & ~Poisoned`, you never need to think about that: all that matters is which bits are on.

            The processor has an instruction for each of these operators, so they're about as fast as anything a program can do. Storing 32 yes-or-no answers in one int also takes a fraction of the memory of 32 bools, which matters when a game saves the state of thousands of things.

            Shifting left by n multiplies by 2 to the power n: `5 << 3` is 40. Bits shifted off the left end are lost, so a big enough shift overflows, like any multiplication.

            Unit 1.16 shows a tidier way to give bits names, built on exactly these operators.
            """,
        Examples =
        [
            new WorkedExample(
                "Effects on and off",
                """
                const int Poisoned = 0b0001;
                const int Burning = 0b0010;
                const int Stunned = 0b0100;
                int effects = 0;
                effects |= Poisoned;
                effects |= Burning;
                Console.WriteLine($"After the fire trap: {effects:B4}");
                effects &= ~Poisoned;
                Console.WriteLine($"After an antidote: {effects:B4}");
                effects ^= Stunned;
                Console.WriteLine($"Stunned for a turn: {effects:B4}");
                effects ^= Stunned;
                Console.WriteLine($"The stun wears off: {effects:B4}");
                """,
                """
                This prints:

                ```text
                After the fire trap: 0011
                After an antidote: 0010
                Stunned for a turn: 0110
                The stun wears off: 0010
                ```

                - `|=` switches on the Poisoned and Burning bits.
                - `~Poisoned` has every bit on except Poisoned's, so `&=` with it switches only poison off. Burning stays.
                - `^=` flips the Stunned bit: on the first time, off the second.

                **Try this:** switch Burning on twice with `|=`. Nothing changes the second time, because a switch that's on stays on.
                """),
            new WorkedExample(
                "Testing a bit",
                """
                const int Poisoned = 0b0001;
                const int Burning = 0b0010;
                const int Stunned = 0b0100;
                int effects = Burning | Stunned;
                Console.WriteLine($"Poisoned? {(effects & Poisoned) != 0}");
                Console.WriteLine($"Burning? {(effects & Burning) != 0}");
                if ((effects & Stunned) != 0)
                {
                    Console.WriteLine("You're stunned, and lose your turn.");
                }
                """,
                """
                This prints `Poisoned? False`, `Burning? True` and `You're stunned, and lose your turn.`

                `effects & Poisoned` keeps only the bits that are on in both. Poisoned's bit isn't on in effects, so the answer is 0, and `!= 0` is False. Burning's bit is on in both, so that answer is 2, and the test is True.

                The brackets matter: without them, `!=` would go first.

                **Try this:** remove the brackets in the if, and read the CS0019 message.
                """),
            new WorkedExample(
                "Shifting bits",
                """
                for (int bit = 0; bit < 5; bit++)
                {
                    int value = 1 << bit;
                    Console.WriteLine($"1 << {bit} is {value} ({value:B5})");
                }
                int gold = 40;
                Console.WriteLine($"Half of {gold} is {gold >> 1}");
                Console.WriteLine($"Double {gold} is {gold << 1}");
                """,
                """
                This prints:

                ```text
                1 << 0 is 1 (00001)
                1 << 1 is 2 (00010)
                1 << 2 is 4 (00100)
                1 << 3 is 8 (01000)
                1 << 4 is 16 (10000)
                Half of 40 is 20
                Double 40 is 80
                ```

                Each shift moves the single 1 one more place left, and each place is worth double the one before. Shifting 40 right by one halves it; shifting left by one doubles it.

                **Try this:** shift 41 right by one. You get 20 again, because the bit that falls off the right end is lost, like a remainder.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(0b1100 & 0b1010);
                """,
                "What does this print?",
                ["8", "14", "6", "0"],
                0,
                "& keeps the bits that are on in both. Only the 8 bit is on in both, so the answer is 0b1000, which is 8."),
            new PredictQuestion(
                """
                Console.WriteLine(0b1100 | 0b1010);
                """,
                "What does this print?",
                ["14", "8", "6", "22"],
                0,
                "| keeps the bits that are on in either: 8, 4 and 2, which make 0b1110, 14."),
            new PredictQuestion(
                """
                Console.WriteLine(1 << 4);
                """,
                "What does this print?",
                ["16", "4", "5", "14"],
                0,
                "Moving a 1 four places left doubles it four times: 2, 4, 8, 16."),
            new PredictQuestion(
                """
                Console.WriteLine(2 ^ 3);
                """,
                "What does this print?",
                ["1", "8", "6", "9"],
                0,
                "^ is exclusive or, not a power. 0b10 ^ 0b11 keeps the bit that's on in only one of them: 0b01, which is 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Catch fire",
                Prompt = """
                    This hero is poisoned. Before printing, switch the Burning bit on too, with `|=`, so it prints:

                    ```text
                    Effects: 0011
                    ```
                    """,
                StarterCode = """
                    const int Poisoned = 0b0001;
                    const int Burning = 0b0010;
                    int effects = Poisoned;
                    Console.WriteLine($"Effects: {effects:B4}");
                    """,
                ExpectedOutput = "Effects: 0011",
                MustContain = ["|= Burning"],
                Hint = "effects |= Burning; switches on Burning's bit and leaves every other bit as it was.",
                Solution = """
                    const int Poisoned = 0b0001;
                    const int Burning = 0b0010;
                    int effects = Poisoned;
                    effects |= Burning;
                    Console.WriteLine($"Effects: {effects:B4}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.10.e2",
                Tier = ExerciseTier.Core,
                Title = "What's wrong with the hero?",
                Prompt = """
                    Write a program with three constants written in binary: Poisoned is `0b0001`, Burning `0b0010` and Stunned `0b0100`. Set `effects` to `Poisoned | Stunned`, then test each bit with `&` and print:

                    ```text
                    Poisoned: True
                    Burning: False
                    Stunned: True
                    ```
                    """,
                ExpectedOutput = "Poisoned: True\nBurning: False\nStunned: True",
                MustContain = ["& Poisoned)", "& Burning)", "& Stunned)"],
                MustNotContain = ["True", "False"],
                Hint = "Each test is (effects & Poisoned) != 0, in braces in the string. Keep the brackets.",
                Solution = """
                    const int Poisoned = 0b0001;
                    const int Burning = 0b0010;
                    const int Stunned = 0b0100;
                    int effects = Poisoned | Stunned;
                    Console.WriteLine($"Poisoned: {(effects & Poisoned) != 0}");
                    Console.WriteLine($"Burning: {(effects & Burning) != 0}");
                    Console.WriteLine($"Stunned: {(effects & Stunned) != 0}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Shifting gold",
                Prompt = """
                    Write a program with `gold` set to 96. Use shifts, not `*` or `/`, to print half, a quarter and double:

                    ```text
                    Half: 48
                    Quarter: 24
                    Double: 192
                    ```
                    """,
                ExpectedOutput = "Half: 48\nQuarter: 24\nDouble: 192",
                MustContain = [">> 1", ">> 2", "<< 1"],
                MustNotContain = ["48", "24", "192"],
                Hint = "One place right halves; two places right halves twice; one place left doubles.",
                Solution = """
                    int gold = 96;
                    Console.WriteLine($"Half: {gold >> 1}");
                    Console.WriteLine($"Quarter: {gold >> 2}");
                    Console.WriteLine($"Double: {gold << 1}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.10.e4",
                Tier = ExerciseTier.Core,
                Title = "The antidote",
                Prompt = """
                    Write a program with Poisoned as `0b0001` and Burning as `0b0010`. The hero starts with both. Print the effects with `:B4`, then drink an antidote that switches only Poisoned off, with `&= ~`, and print them again:

                    ```text
                    Before: 0011
                    After: 0010
                    ```
                    """,
                ExpectedOutput = "Before: 0011\nAfter: 0010",
                MustContain = ["&= ~Poisoned"],
                MustNotContain = ["Before: 0011", "After: 0010"],
                Hint = "Start with effects = Poisoned | Burning. Then effects &= ~Poisoned; keeps every bit except Poisoned's.",
                Solution = """
                    const int Poisoned = 0b0001;
                    const int Burning = 0b0010;
                    int effects = Poisoned | Burning;
                    Console.WriteLine($"Before: {effects:B4}");
                    effects &= ~Poisoned;
                    Console.WriteLine($"After: {effects:B4}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: four switches",
                Prompt = """
                    Without looking back, write a program with four constants made with shifts: Poisoned is `1 << 0`, Burning `1 << 1`, Stunned `1 << 2` and Slowed `1 << 3`. Start with no effects, switch on Burning and Slowed, then print the effects with `:B4` and whether the hero is slowed:

                    ```text
                    Effects: 1010
                    Slowed? True
                    ```
                    """,
                ExpectedOutput = "Effects: 1010\nSlowed? True",
                MustContain = ["1 << 3", "|="],
                MustNotContain = ["1010", "True"],
                Hint = "const int Slowed = 1 << 3;. Switch on with |=, and test with (effects & Slowed) != 0.",
                Solution = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;
                    const int Stunned = 1 << 2;
                    const int Slowed = 1 << 3;
                    int effects = 0;
                    effects |= Burning;
                    effects |= Slowed;
                    Console.WriteLine($"Effects: {effects:B4}");
                    Console.WriteLine($"Slowed? {(effects & Slowed) != 0}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Lights in the camp",
                Prompt = """
                    A camp has two lights: the fire is the bit `0b01`, and the lantern is `0b10`. Both start off. Write a program that flips the fire, then the lantern, then the fire again, with `^=`, printing both bits with `:B2` after each flip:

                    ```text
                    Lights: 01
                    Lights: 11
                    Lights: 10
                    ```
                    """,
                ExpectedOutput = "Lights: 01\nLights: 11\nLights: 10",
                MustContain = ["^= Fire", "^= Lantern"],
                MustNotContain = ["Lights: 0", "Lights: 1"],
                Hint = "const int Fire = 0b01; and const int Lantern = 0b10;. Each lights ^= flips one switch and leaves the other alone.",
                Solution = """
                    const int Fire = 0b01;
                    const int Lantern = 0b10;
                    int lights = 0;
                    lights ^= Fire;
                    Console.WriteLine($"Lights: {lights:B2}");
                    lights ^= Lantern;
                    Console.WriteLine($"Lights: {lights:B2}");
                    lights ^= Fire;
                    Console.WriteLine($"Lights: {lights:B2}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Bracket the test",
                Prompt = """
                    This program won't run: the compiler reports **CS0019**, `Operator '&' cannot be applied to operands of type 'int' and 'bool'`. Add brackets to the test so it prints:

                    ```text
                    You're stunned!
                    ```
                    """,
                StarterCode = """
                    const int Stunned = 0b0100;
                    int effects = 0b0110;
                    if (effects & Stunned != 0)
                    {
                        Console.WriteLine("You're stunned!");
                    }
                    """,
                ExpectedOutput = "You're stunned!",
                MustContain = ["(effects & Stunned) != 0"],
                Hint = "!= goes before &, so Stunned != 0 is worked out first, and that's a bool. Bracket effects & Stunned.",
                Solution = """
                    const int Stunned = 0b0100;
                    int effects = 0b0110;
                    if ((effects & Stunned) != 0)
                    {
                        Console.WriteLine("You're stunned!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.10.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The status list",
                Prompt = """
                    Write a program with the effects' names in an array, `["Poisoned", "Burning", "Stunned", "Slowed"]`, where name i stands for the bit `1 << i`. The hero's effects are `0b1011`. Print the bits, then the name of every effect whose bit is on, and how many there are:

                    ```text
                    Effects: 1011
                    - Poisoned
                    - Burning
                    - Slowed
                    3 effects in all.
                    ```
                    """,
                ExpectedOutput = "Effects: 1011\n- Poisoned\n- Burning\n- Slowed\n3 effects in all.",
                MustContain = ["1 << i", "for ("],
                MustNotContain = ["- Poisoned", "3 effects"],
                Hint = "Loop i from 0 to names.Length - 1. If (effects & (1 << i)) != 0, print names[i] and add 1 to a counter.",
                Solution = """
                    string[] names = ["Poisoned", "Burning", "Stunned", "Slowed"];
                    int effects = 0b1011;
                    int count = 0;
                    Console.WriteLine($"Effects: {effects:B4}");
                    for (int i = 0; i < names.Length; i++)
                    {
                        if ((effects & (1 << i)) != 0)
                        {
                            Console.WriteLine($"- {names[i]}");
                            count++;
                        }
                    }
                    Console.WriteLine($"{count} effects in all.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.10.d1",
                Prompt = "The bonus should be 2 to the power of the level, so at level 3 this should print `Bonus: 8`. It prints `Bonus: 1`. Fix it, keeping the bonus an int.",
                BrokenCode = """
                    int level = 3;
                    int bonus = 2 ^ level;
                    Console.WriteLine($"Bonus: {bonus}");
                    """,
                ExpectedOutput = "Bonus: 8",
                Hint = "^ is exclusive or, not a power. 2 to the power of n is a 1 shifted n places left.",
                Solution = """
                    int level = 3;
                    int bonus = 1 << level;
                    Console.WriteLine($"Bonus: {bonus}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a bit?",
                null,
                ["The smallest piece of data: a single 0 or 1", "A small int", "One digit of a hex number", "Another name for a byte"],
                0,
                "Every number is stored as a row of bits. An int is 32 of them."),
            new QuizQuestion(
                "How do you switch on the Burning bit in effects, and leave the others alone?",
                null,
                ["effects |= Burning;", "effects &= Burning;", "effects = Burning;", "effects ^= ~Burning;"],
                0,
                "| keeps every bit that's on in either side, so Burning's bit goes on and the rest stay as they were."),
            new QuizQuestion(
                "Why is effects & Stunned != 0 an error?",
                null,
                ["!= goes before &, so it tries to & an int with a bool", "& can't be used with constants", "Stunned must be a bool", "!= doesn't work on ints"],
                0,
                "It's CS0019. Bracket the test: (effects & Stunned) != 0."),
            new QuizQuestion(
                "What is 1 << 3?",
                null,
                ["8", "3", "4", "13"],
                0,
                "Moving a 1 three places left makes 0b1000. Each place left doubles it: 2, 4, 8."),
            new QuizQuestion(
                "What does 2 ^ 3 give in C#?",
                null,
                ["1, because ^ is exclusive or", "8, because ^ is to the power of", "6", "9"],
                0,
                "0b10 ^ 0b11 keeps the bit that's on in only one of them. For powers, use Math.Pow, or 1 << n for powers of 2."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.10.c1", "What is a bit?", "The smallest piece of data a computer stores: a single 0 or 1. An int is a row of 32 of them."),
            new RecapCard("1.10.10.c2", "How do you switch a bit on, test it, and switch it off?", "On: effects |= Burning. Test: (effects & Burning) != 0. Off: effects &= ~Burning."),
            new RecapCard("1.10.10.c3", "What does a shift do?", "Moves every bit left (<<) or right (>>). One place left doubles a number; one place right halves it."),
            new RecapCard("1.10.10.c4", "Is ^ 'to the power of' in C#?", "No: ^ is exclusive or, so 2 ^ 3 is 1. For powers, use Math.Pow, or 1 << n for powers of 2."),
        ],
    };

    private static LessonContent ProjectDamageCalculator() => new()
    {
        LessonId = "1.10.11",
        Concept = """
            Time to put the whole unit to work. Every combat system runs on a damage formula, and designers spend hours tuning one: how much armour blocks, what a status effect does, how hard a critical hit lands. In this project you'll build a damage calculator that works it all out and shows each step, so you can see exactly where every point of damage comes from.

            **What you'll build.** The calculator asks for an attack and an armour value, then:

            - Works out how much the armour blocks: attack × armour ÷ (armour + 100), with integer division.
            - Works out the hit: the attack minus what's blocked, but never less than 1.
            - Asks which status effects the attacker has, as a number whose bits are switches: 1 for weakened, 2 for exposed, 3 for both. Weakened halves the hit; exposed adds a quarter.
            - Works out a critical hit, 1.5 times the hit, rounded the way players expect.
            - Asks for the enemy's health, and works out how many hits it takes, and how far the last hit goes past what was needed.
            - Finishes with a lifetime total: the damage from landing this hit 100000 times a day for 1000 days.

            **A sample run.** If you type `40`, `60`, `2` and then `150`, the program prints:

            ```text
            DAMAGE CALCULATOR
            Attack?
            Armour?
            Armour turns 15 of the blow.
            Effects? (0 none, 1 weakened, 2 exposed, 3 both)
            Exposed: a quarter more damage.
            Hit: 31
            Critical hit: 47
            Enemy health?
            Hits to defeat: 5
            Overkill: 5
            100000 hits a day for 1000 days: 3100000000 damage
            ```

            **The plan.** You'll build it in eight steps, running it after each one:

            1. Ask for the attack and the armour, and work out how much the armour blocks.
            2. Work out the hit, never less than 1.
            3. Ask for the status effects, and halve the hit when the attacker is weakened.
            4. Add a quarter when the target is exposed.
            5. Work out the critical hit, rounded away from zero.
            6. Ask for the enemy's health, and work out how many hits it takes.
            7. Work out the overkill: how much the last hit goes past what was needed.
            8. Add the lifetime total, in a long, with overflow checked.

            Every number that sets a rule, such as the 100 in the armour formula, goes in a constant. Every step uses something from this unit, and nothing new. If a step goes wrong, the lesson it comes from is the place to look.
            """,
        UnderTheHood = """
            A calculator like this is only useful if its numbers are right, so programmers build it the way this project does: one rule at a time, checking each against a sum worked out by hand.

            **Test with numbers you can check.** An attack of 40 against 60 armour blocks 40 × 60 ÷ 160, which is 2400 ÷ 160, exactly 15. Work it out on paper first, then run the program, and you'll know at once whether the formula is right.

            **Test each rule alone, then together.** Step 3 checks weakened on its own; step 4 checks both effects at once. If both together went wrong, you'd already know each one works by itself, so the problem would be in how they combine.

            **Try the edges.** Once it works, try values at the edges: 0 armour, which should block nothing; huge armour, which should still leave a hit of 1; an attack that divides the enemy's health exactly, which should need no extra hit and leave no overkill. Edges are where bugs hide.

            **Name every rule.** The 100 in the armour formula, the 1.5 for a critical hit and the bits for each effect all go in constants. When a designer decides that armour should count for more, that's a one-line change in one obvious place. Emberfall's designers tune numbers like these constantly, so the habit pays off for as long as the game is being made.

            **Watch the types.** The hit is an int, the critical hit a double, and the lifetime total a long. Each type was picked for its job: whole points of damage, a value to round, and a total too big for an int.
            """,
        Examples =
        [
            new WorkedExample(
                "A healing calculator",
                """
                const int PotionPercent = 30;
                const int MaxHealth = 120;
                int health = 50;
                int heal = MaxHealth * PotionPercent / 100;
                int newHealth = Math.Min(health + heal, MaxHealth);
                Console.WriteLine($"The potion heals {heal}.");
                Console.WriteLine($"Health: {newHealth}/{MaxHealth}");
                int missing = MaxHealth - health;
                int potionsToFull = missing / heal;
                if (missing % heal != 0)
                {
                    potionsToFull++;
                }
                Console.WriteLine($"Potions to full health: {potionsToFull}");
                """,
                """
                This prints `The potion heals 36.`, `Health: 86/120` and `Potions to full health: 2`.

                It has the project's shape on a smaller scale: rules in constants, a formula worked out with whole numbers, Math.Min keeping a value in range, and the / and % pair to count how many it takes.

                - 120 × 30 ÷ 100 is 36. Multiplying first keeps the maths exact.
                - 50 + 36 is 86, below the maximum, so Math.Min leaves it alone.
                - 70 health is missing. 36 goes into 70 once, with 34 left over, so a second potion is needed.

                **Try this:** change PotionPercent to 35. Predict all three lines before you run it.
                """),
            new WorkedExample(
                "A shop's bill",
                """
                const decimal TaxRate = 0.05m;
                decimal price = 24.90m;
                int count = 3;
                decimal subtotal = price * count;
                decimal tax = Math.Round(subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);
                Console.WriteLine($"Subtotal: {subtotal} gold");
                Console.WriteLine($"Tax: {tax} gold");
                Console.WriteLine($"Total: {subtotal + tax} gold");
                """,
                """
                This prints `Subtotal: 74.70 gold`, `Tax: 3.74 gold` and `Total: 78.44 gold`.

                Another calculator built from the unit's pieces: money in decimals, a rate in a constant, and a rounding rule chosen on purpose.

                The exact tax is 3.735, exactly halfway between 3.73 and 3.74. Away from zero takes it to 3.74, and so would banker's rounding here, because 4 is even.

                **Try this:** change the count to 5. The exact tax is 6.225, and now the two rules disagree: away from zero gives 6.23, banker's rounding 6.22.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int attack = 50;
                int armour = 100;
                Console.WriteLine(attack * armour / (armour + 100));
                """,
                "What does this print?",
                ["25", "0", "50", "2500"],
                0,
                "The brackets go first: 200. Then left to right: 50 × 100 is 5000, and 5000 / 200 is 25. With 100 armour, half the attack is blocked."),
            new PredictQuestion(
                """
                int health = 90;
                int damage = 30;
                int hits = health / damage;
                if (health % damage != 0)
                {
                    hits++;
                }
                Console.WriteLine(hits);
                """,
                "What does this print?",
                ["3", "4", "2", "0"],
                0,
                "30 goes into 90 exactly 3 times, with nothing left over, so no extra hit is needed."),
            new PredictQuestion(
                """
                const int Weakened = 0b01;
                const int Exposed = 0b10;
                int effects = 2;
                Console.WriteLine((effects & Weakened) != 0);
                Console.WriteLine((effects & Exposed) != 0);
                """,
                "What does this print?",
                ["False, then True", "True, then False", "True, then True", "False, then False"],
                0,
                "2 is 0b10: only the exposed bit is on. & with Weakened's bit gives 0; & with Exposed's gives 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.10.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the armour",
                Prompt = """
                    Without looking back, write the first part of the calculator. Print the title, ask for the attack and the armour, and read each as an int. Then work out how much the armour blocks: attack × armour ÷ (armour + 100), with integer division. Keep the 100 in a constant, `const int ArmourScale = 100;`, at the top.

                    The check types `40` and then `60`, so the output should be:

                    ```text
                    DAMAGE CALCULATOR
                    Attack?
                    Armour?
                    Armour turns 15 of the blow.
                    ```
                    """,
                Input = ["40", "60"],
                ExpectedOutput = "DAMAGE CALCULATOR\nAttack?\nArmour?\nArmour turns 15 of the blow.",
                MustContain = ["const int ArmourScale = 100;", "(armour + ArmourScale)"],
                MustNotContain = ["15"],
                Hint = "attack * armour / (armour + ArmourScale) multiplies first, then divides by the bracketed sum: 2400 / 160.",
                Solution = """
                    const int ArmourScale = 100;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    """,
            },
            new Exercise
            {
                Id = "1.10.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the hit",
                Prompt = """
                    The hit is the attack minus what's blocked, but never less than 1. Add `const int MinDamage = 1;` at the top, work out the hit with `Math.Max`, and print it.

                    The check types `40` and `60` again, so the output should be:

                    ```text
                    DAMAGE CALCULATOR
                    Attack?
                    Armour?
                    Armour turns 15 of the blow.
                    Hit: 25
                    ```
                    """,
                StarterCode = """
                    const int ArmourScale = 100;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    """,
                Input = ["40", "60"],
                ExpectedOutput = "DAMAGE CALCULATOR\nAttack?\nArmour?\nArmour turns 15 of the blow.\nHit: 25",
                MustContain = ["const int MinDamage = 1;", "Math.Max(attack - blocked, MinDamage)"],
                MustNotContain = ["25"],
                Hint = "int damage = Math.Max(attack - blocked, MinDamage); then print it after the armour line.",
                Solution = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);
                    Console.WriteLine($"Hit: {damage}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: weakened",
                Prompt = """
                    Now the status effects. Add `const int Weakened = 0b01;` at the top. After working out the hit, ask `Effects? (0 none, 1 weakened, 2 exposed, 3 both)` and read the answer as an int. If the Weakened bit is on, halve the hit with `>> 1`, keeping it at least MinDamage, and say so. The hit is printed after the effects.

                    The check types `40`, `60` and `1`, so the output should be:

                    ```text
                    DAMAGE CALCULATOR
                    Attack?
                    Armour?
                    Armour turns 15 of the blow.
                    Effects? (0 none, 1 weakened, 2 exposed, 3 both)
                    Weakened: damage halved.
                    Hit: 12
                    ```
                    """,
                StarterCode = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);
                    Console.WriteLine($"Hit: {damage}");
                    """,
                Input = ["40", "60", "1"],
                ExpectedOutput = "DAMAGE CALCULATOR\nAttack?\nArmour?\nArmour turns 15 of the blow.\nEffects? (0 none, 1 weakened, 2 exposed, 3 both)\nWeakened: damage halved.\nHit: 12",
                MustContain = ["const int Weakened = 0b01;", "(effects & Weakened) != 0", ">> 1"],
                Hint = "Move the line that prints the hit below the new code. Inside the if: damage = Math.Max(damage >> 1, MinDamage);",
                Solution = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.11.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: exposed",
                Prompt = """
                    Add `const int Exposed = 0b10;` at the top. After the weakened check, if the Exposed bit is on, add a quarter of the hit to it, with integer division, and say so.

                    The check types `40`, `60` and `3`, for both effects, so the output should be:

                    ```text
                    DAMAGE CALCULATOR
                    Attack?
                    Armour?
                    Armour turns 15 of the blow.
                    Effects? (0 none, 1 weakened, 2 exposed, 3 both)
                    Weakened: damage halved.
                    Exposed: a quarter more damage.
                    Hit: 15
                    ```
                    """,
                StarterCode = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    """,
                Input = ["40", "60", "3"],
                ExpectedOutput = "DAMAGE CALCULATOR\nAttack?\nArmour?\nArmour turns 15 of the blow.\nEffects? (0 none, 1 weakened, 2 exposed, 3 both)\nWeakened: damage halved.\nExposed: a quarter more damage.\nHit: 15",
                MustContain = ["const int Exposed = 0b10;", "(effects & Exposed) != 0"],
                Hint = "A second if, straight after the first: damage += damage / 4;. 3 is 0b11, so both ifs run: 25 halves to 12, and 12 + 3 is 15.",
                Solution = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;
                    const int Exposed = 0b10;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    if ((effects & Exposed) != 0)
                    {
                        damage += damage / 4;
                        Console.WriteLine("Exposed: a quarter more damage.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the critical hit",
                Prompt = """
                    A critical hit does 1.5 times the hit. Add `const double CritMultiplier = 1.5;` at the top, and after printing the hit, work out the critical hit with Math.Round, sending halves away from zero, as players expect. With banker's rounding, 46.5 would show as 46.

                    The check types `40`, `60` and `2`, so the output should be:

                    ```text
                    DAMAGE CALCULATOR
                    Attack?
                    Armour?
                    Armour turns 15 of the blow.
                    Effects? (0 none, 1 weakened, 2 exposed, 3 both)
                    Exposed: a quarter more damage.
                    Hit: 31
                    Critical hit: 47
                    ```
                    """,
                StarterCode = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;
                    const int Exposed = 0b10;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    if ((effects & Exposed) != 0)
                    {
                        damage += damage / 4;
                        Console.WriteLine("Exposed: a quarter more damage.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    """,
                Input = ["40", "60", "2"],
                ExpectedOutput = "DAMAGE CALCULATOR\nAttack?\nArmour?\nArmour turns 15 of the blow.\nEffects? (0 none, 1 weakened, 2 exposed, 3 both)\nExposed: a quarter more damage.\nHit: 31\nCritical hit: 47",
                MustContain = ["const double CritMultiplier = 1.5;", "MidpointRounding.AwayFromZero"],
                MustNotContain = ["47"],
                Hint = "double crit = Math.Round(damage * CritMultiplier, MidpointRounding.AwayFromZero);. An int times a double is a double.",
                Solution = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;
                    const int Exposed = 0b10;
                    const double CritMultiplier = 1.5;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    if ((effects & Exposed) != 0)
                    {
                        damage += damage / 4;
                        Console.WriteLine("Exposed: a quarter more damage.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    double crit = Math.Round(damage * CritMultiplier, MidpointRounding.AwayFromZero);
                    Console.WriteLine($"Critical hit: {crit}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: hits to defeat",
                Prompt = """
                    At the end, ask `Enemy health?` and read it as an int. Work out how many hits it takes to bring the enemy to 0: the health divided by the hit, plus one more if anything is left over.

                    The check types `40`, `60`, `2` and `150`, so the output should be:

                    ```text
                    DAMAGE CALCULATOR
                    Attack?
                    Armour?
                    Armour turns 15 of the blow.
                    Effects? (0 none, 1 weakened, 2 exposed, 3 both)
                    Exposed: a quarter more damage.
                    Hit: 31
                    Critical hit: 47
                    Enemy health?
                    Hits to defeat: 5
                    ```
                    """,
                StarterCode = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;
                    const int Exposed = 0b10;
                    const double CritMultiplier = 1.5;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    if ((effects & Exposed) != 0)
                    {
                        damage += damage / 4;
                        Console.WriteLine("Exposed: a quarter more damage.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    double crit = Math.Round(damage * CritMultiplier, MidpointRounding.AwayFromZero);
                    Console.WriteLine($"Critical hit: {crit}");
                    """,
                Input = ["40", "60", "2", "150"],
                ExpectedOutput = "DAMAGE CALCULATOR\nAttack?\nArmour?\nArmour turns 15 of the blow.\nEffects? (0 none, 1 weakened, 2 exposed, 3 both)\nExposed: a quarter more damage.\nHit: 31\nCritical hit: 47\nEnemy health?\nHits to defeat: 5",
                MustContain = ["% damage"],
                Hint = "int hits = enemyHealth / damage;. Then if enemyHealth % damage != 0, hits++.",
                Solution = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;
                    const int Exposed = 0b10;
                    const double CritMultiplier = 1.5;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    if ((effects & Exposed) != 0)
                    {
                        damage += damage / 4;
                        Console.WriteLine("Exposed: a quarter more damage.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    double crit = Math.Round(damage * CritMultiplier, MidpointRounding.AwayFromZero);
                    Console.WriteLine($"Critical hit: {crit}");

                    Console.WriteLine("Enemy health?");
                    int enemyHealth = int.Parse(Console.ReadLine() ?? "");
                    int hits = enemyHealth / damage;
                    if (enemyHealth % damage != 0)
                    {
                        hits++;
                    }
                    Console.WriteLine($"Hits to defeat: {hits}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: overkill",
                Prompt = """
                    The last hit usually does more than the enemy has left. Work out that overkill, the damage from all the hits minus the enemy's health, and print it.

                    The check types `40`, `60`, `2` and `150`, so the output should be:

                    ```text
                    DAMAGE CALCULATOR
                    Attack?
                    Armour?
                    Armour turns 15 of the blow.
                    Effects? (0 none, 1 weakened, 2 exposed, 3 both)
                    Exposed: a quarter more damage.
                    Hit: 31
                    Critical hit: 47
                    Enemy health?
                    Hits to defeat: 5
                    Overkill: 5
                    ```
                    """,
                StarterCode = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;
                    const int Exposed = 0b10;
                    const double CritMultiplier = 1.5;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    if ((effects & Exposed) != 0)
                    {
                        damage += damage / 4;
                        Console.WriteLine("Exposed: a quarter more damage.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    double crit = Math.Round(damage * CritMultiplier, MidpointRounding.AwayFromZero);
                    Console.WriteLine($"Critical hit: {crit}");

                    Console.WriteLine("Enemy health?");
                    int enemyHealth = int.Parse(Console.ReadLine() ?? "");
                    int hits = enemyHealth / damage;
                    if (enemyHealth % damage != 0)
                    {
                        hits++;
                    }
                    Console.WriteLine($"Hits to defeat: {hits}");
                    """,
                Input = ["40", "60", "2", "150"],
                ExpectedOutput = "DAMAGE CALCULATOR\nAttack?\nArmour?\nArmour turns 15 of the blow.\nEffects? (0 none, 1 weakened, 2 exposed, 3 both)\nExposed: a quarter more damage.\nHit: 31\nCritical hit: 47\nEnemy health?\nHits to defeat: 5\nOverkill: 5",
                MustContain = ["hits * damage"],
                Hint = "Five hits of 31 do 155 damage, and the enemy had 150. * goes before -, so hits * damage - enemyHealth needs no brackets.",
                Solution = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;
                    const int Exposed = 0b10;
                    const double CritMultiplier = 1.5;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    if ((effects & Exposed) != 0)
                    {
                        damage += damage / 4;
                        Console.WriteLine("Exposed: a quarter more damage.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    double crit = Math.Round(damage * CritMultiplier, MidpointRounding.AwayFromZero);
                    Console.WriteLine($"Critical hit: {crit}");

                    Console.WriteLine("Enemy health?");
                    int enemyHealth = int.Parse(Console.ReadLine() ?? "");
                    int hits = enemyHealth / damage;
                    if (enemyHealth % damage != 0)
                    {
                        hits++;
                    }
                    Console.WriteLine($"Hits to defeat: {hits}");
                    int overkill = hits * damage - enemyHealth;
                    Console.WriteLine($"Overkill: {overkill}");
                    """,
            },
            new Exercise
            {
                Id = "1.10.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the lifetime total",
                Prompt = """
                    Finish with a fun statistic: the damage from landing this hit 100000 times a day for 1000 days. That's far past the top of an int's range. Add two constants, `HitsPerDay` and `Days`, written with digit separators. Keep the total in a long, start it at the hit, and multiply inside `checked(...)`, so an overflow could never pass unnoticed.

                    The check types `40`, `60`, `2` and `150`, so the output should be:

                    ```text
                    DAMAGE CALCULATOR
                    Attack?
                    Armour?
                    Armour turns 15 of the blow.
                    Effects? (0 none, 1 weakened, 2 exposed, 3 both)
                    Exposed: a quarter more damage.
                    Hit: 31
                    Critical hit: 47
                    Enemy health?
                    Hits to defeat: 5
                    Overkill: 5
                    100000 hits a day for 1000 days: 3100000000 damage
                    ```
                    """,
                StarterCode = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;
                    const int Exposed = 0b10;
                    const double CritMultiplier = 1.5;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    if ((effects & Exposed) != 0)
                    {
                        damage += damage / 4;
                        Console.WriteLine("Exposed: a quarter more damage.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    double crit = Math.Round(damage * CritMultiplier, MidpointRounding.AwayFromZero);
                    Console.WriteLine($"Critical hit: {crit}");

                    Console.WriteLine("Enemy health?");
                    int enemyHealth = int.Parse(Console.ReadLine() ?? "");
                    int hits = enemyHealth / damage;
                    if (enemyHealth % damage != 0)
                    {
                        hits++;
                    }
                    Console.WriteLine($"Hits to defeat: {hits}");
                    int overkill = hits * damage - enemyHealth;
                    Console.WriteLine($"Overkill: {overkill}");
                    """,
                Input = ["40", "60", "2", "150"],
                ExpectedOutput = "DAMAGE CALCULATOR\nAttack?\nArmour?\nArmour turns 15 of the blow.\nEffects? (0 none, 1 weakened, 2 exposed, 3 both)\nExposed: a quarter more damage.\nHit: 31\nCritical hit: 47\nEnemy health?\nHits to defeat: 5\nOverkill: 5\n100000 hits a day for 1000 days: 3100000000 damage",
                MustContain = ["long ", "checked(", "100_000", "1_000"],
                MustNotContain = ["3100000000"],
                Hint = "long lifetime = damage;. Because lifetime is a long, lifetime * HitsPerDay * Days is done with longs.",
                Solution = """
                    const int ArmourScale = 100;
                    const int MinDamage = 1;
                    const int Weakened = 0b01;
                    const int Exposed = 0b10;
                    const double CritMultiplier = 1.5;
                    const int HitsPerDay = 100_000;
                    const int Days = 1_000;

                    Console.WriteLine("DAMAGE CALCULATOR");
                    Console.WriteLine("Attack?");
                    int attack = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Armour?");
                    int armour = int.Parse(Console.ReadLine() ?? "");

                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    int damage = Math.Max(attack - blocked, MinDamage);

                    Console.WriteLine("Effects? (0 none, 1 weakened, 2 exposed, 3 both)");
                    int effects = int.Parse(Console.ReadLine() ?? "");
                    if ((effects & Weakened) != 0)
                    {
                        damage = Math.Max(damage >> 1, MinDamage);
                        Console.WriteLine("Weakened: damage halved.");
                    }
                    if ((effects & Exposed) != 0)
                    {
                        damage += damage / 4;
                        Console.WriteLine("Exposed: a quarter more damage.");
                    }
                    Console.WriteLine($"Hit: {damage}");
                    double crit = Math.Round(damage * CritMultiplier, MidpointRounding.AwayFromZero);
                    Console.WriteLine($"Critical hit: {crit}");

                    Console.WriteLine("Enemy health?");
                    int enemyHealth = int.Parse(Console.ReadLine() ?? "");
                    int hits = enemyHealth / damage;
                    if (enemyHealth % damage != 0)
                    {
                        hits++;
                    }
                    Console.WriteLine($"Hits to defeat: {hits}");
                    int overkill = hits * damage - enemyHealth;
                    Console.WriteLine($"Overkill: {overkill}");

                    long lifetime = damage;
                    lifetime = checked(lifetime * HitsPerDay * Days);
                    Console.WriteLine($"{HitsPerDay} hits a day for {Days} days: {lifetime} damage");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.10.11.d1",
                Prompt = "With an attack of 40 and 60 armour, this should print `Armour turns 15 of the blow.` It prints that the armour turns 0. Find the brackets that break the formula.",
                BrokenCode = """
                    const int ArmourScale = 100;
                    int attack = 40;
                    int armour = 60;
                    int blocked = attack * (armour / (armour + ArmourScale));
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    """,
                ExpectedOutput = "Armour turns 15 of the blow.",
                Hint = "The extra brackets make 60 / 160 happen first, and with integer division that's 0. Multiply first, then divide.",
                Solution = """
                    const int ArmourScale = 100;
                    int attack = 40;
                    int armour = 60;
                    int blocked = attack * armour / (armour + ArmourScale);
                    Console.WriteLine($"Armour turns {blocked} of the blow.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.10.11.d2",
                Prompt = "A hit of 31 should make a critical hit of 46.5, shown as `Critical hit: 47`. This prints `Critical hit: 46`. Fix the rounding.",
                BrokenCode = """
                    const double CritMultiplier = 1.5;
                    int damage = 31;
                    double crit = Math.Round(damage * CritMultiplier);
                    Console.WriteLine($"Critical hit: {crit}");
                    """,
                ExpectedOutput = "Critical hit: 47",
                Hint = "With no rule given, Math.Round uses banker's rounding, and 46 is the even neighbour. Choose the rule that sends halves away from zero.",
                Solution = """
                    const double CritMultiplier = 1.5;
                    int damage = 31;
                    double crit = Math.Round(damage * CritMultiplier, MidpointRounding.AwayFromZero);
                    Console.WriteLine($"Critical hit: {crit}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the armour formula multiply before it divides?",
                null,
                ["Dividing first, with whole numbers, would throw the fraction away and give 0", "Multiplying is faster than dividing", "C# always multiplies first, whatever the brackets", "So the answer is a double"],
                0,
                "60 / 160 is 0 with integer division. 2400 / 160 keeps all the information until the last step, and gives 15."),
            new QuizQuestion(
                "What does Math.Max(attack - blocked, MinDamage) make sure of?",
                null,
                ["Every hit does at least MinDamage", "Every hit does at most MinDamage", "Armour never blocks anything", "The attack is never more than the armour"],
                0,
                "Max gives the bigger of the two, so a hit can never fall below the floor the constant sets."),
            new QuizQuestion(
                "Why is one more hit added when enemyHealth % damage isn't 0?",
                null,
                ["Any health left over after the full hits needs one more hit", "To round the answer down", "Because % gives the number of hits", "To stop a division by zero"],
                0,
                "Integer division counts the full hits that fit. A remainder means the enemy is still standing after them."),
            new QuizQuestion(
                "Why is the lifetime total kept in a long?",
                null,
                ["It goes far past the top of an int's range", "A long is faster than an int", "checked only works with longs", "Damage must always be a long"],
                0,
                "3,100,000,000 is bigger than int.MaxValue. As an int, it would overflow; checked would catch that, but a long avoids it."),
            new QuizQuestion(
                "Why are the effect values 0b01 and 0b10?",
                null,
                ["Each needs its own bit, so both can be switched on at once", "Binary numbers are faster", "Constants must be written in binary", "So they print in binary"],
                0,
                "With a bit each, 3 (0b11) means both effects, and & can test each one separately."),
        ],
        RecapCards =
        [
            new RecapCard("1.10.11.c1", "How do you count the hits it takes, with whole numbers?", "health / damage, plus one more if health % damage isn't 0."),
            new RecapCard("1.10.11.c2", "How does the calculator test for a status effect?", "With & and a constant for the effect's bit: (effects & Weakened) != 0."),
            new RecapCard("1.10.11.c3", "Why round the critical hit with MidpointRounding.AwayFromZero?", "So 46.5 shows as 47, as players expect. The default, banker's rounding, would give 46."),
            new RecapCard("1.10.11.c4", "Why put rules like the armour scale in constants?", "Each gets a name that says what it means, and tuning the game becomes a one-line change."),
        ],
    };
}
