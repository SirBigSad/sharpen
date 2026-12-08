namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.2, Values and variables: text and numbers, maths, variables of text and whole numbers, changing them,
/// naming them, and putting values into text, ending with a character sheet. Every program prints with what unit
/// 1.1 taught and what each lesson adds, so the learner meets nothing before it's explained.
/// </summary>
internal static class Unit_1_2
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TextAndNumbers(),
        DoingMaths(),
        Variables(),
        WholeNumbers(),
        ChangingAVariable(),
        NamingThingsWell(),
        JoiningText(),
        PuttingValuesInText(),
        Shortcuts(),
        ProjectCharacterSheet(),
    ];

    private static LessonContent TextAndNumbers() => new()
    {
        LessonId = "1.2.1",
        Concept = """
            Everything a program works with is made of values. A **value** is a single piece of data: a name like "Ayla", or a number like 120. This lesson is about the two kinds of value you'll use most, text and numbers.

            A game is full of both. The hero's name is text. Her health, her gold and her level are numbers. Text is for reading; numbers are for counting and doing maths, which is the next lesson.

            **Text goes in quotes.** You've already met text in code: a string, between double quotes, like `"Ayla"`.

            **Numbers don't.** To write a number, write its digits on their own:

            ```
            Console.WriteLine(120);
            ```

            ```text
            120
            ```

            `Console.WriteLine` and its brackets work just as before. What's different is inside the brackets: `120` with no quotes. Without quotes, C# reads it as a number, not as text.

            A value written straight into your code, like `120` or `"Ayla"`, is called a **literal**: it's literally that value, written out.

            **Text and numbers are different things.** Think of the number on a front door and the coins in your purse. A 42 on a door is a label: nobody adds door numbers together. 42 gold coins is an amount you can add to and spend. In C#, `"42"` is like the door number and `42` is like the coins. Both print as 42, but only the number can do maths.

            **Labels and numbers together.** Write prints a label and stays on the line; WriteLine then prints the number and ends the line:

            ```
            Console.Write("Gold: ");
            Console.WriteLine(50);
            ```

            ```text
            Gold: 50
            ```

            **How to write a number:**

            1. Digits only, with no quotes.
            2. No commas or spaces inside it: write `1000`, not `1,000`.
            3. Whole numbers for now. Numbers with a decimal point, like 2.5, come in unit 1.3, and negative numbers come with maths in the next lesson.

            **The common mistake.** Text without its quotes isn't text any more. In `Console.WriteLine(Ayla);` C# thinks `Ayla` is the name of something and goes looking for it. There's nothing called Ayla, so the compiler stops with **CS0103** (`The name 'Ayla' does not exist in the current context`). Put the quotes back: `"Ayla"`.
            """,
        UnderTheHood = """
            Text and numbers are stored differently. A string is kept as a row of characters, in order: `"50"` is the character 5 followed by the character 0. A number is kept as an amount, in the computer's own way of counting, ready for maths.

            When you print a number, C# turns it into digits at that moment. That's why `Console.WriteLine(007);` prints `7`: the number stored is seven, and the zeros in front were never part of it. `Console.WriteLine("007");` prints `007`, because a string keeps every character exactly as written.

            So which should you use? If it's an amount you might count, add up or compare, such as health, gold or a level, make it a number. If it's for reading, such as a name, or a code where every digit matters, such as a door code `"0451"`, make it text.
            """,
        Examples =
        [
            new WorkedExample(
                "A number on its own",
                """
                Console.WriteLine(120);
                """,
                """
                This prints `120`.

                There are no quotes around 120, so it's a number literal, not text. WriteLine prints it the same way it prints a string: the digits, then a line break.

                **Try this:** put double quotes around 120 and run it again. The output doesn't change, but now the value is text, which can't do maths.
                """),
            new WorkedExample(
                "Labels and numbers",
                """
                Console.Write("Health: ");
                Console.WriteLine(120);
                Console.Write("Gold: ");
                Console.WriteLine(45);
                """,
                """
                This prints two lines: `Health: 120` and `Gold: 45`.

                Each label is a string, printed with Write so the line stays open, with its space inside the quotes. Each number is printed with WriteLine, which ends the line.

                **Try this:** add a third pair of statements that prints `Level: 3`, with 3 as a number.
                """),
            new WorkedExample(
                "Text keeps every digit",
                """
                Console.Write("Door code: ");
                Console.WriteLine("0451");
                Console.Write("As a number: ");
                Console.WriteLine(0451);
                """,
                """
                The first line prints `Door code: 0451`. The second prints `As a number: 451`.

                `"0451"` is text, so every character is printed, including the 0 at the front. `0451` without quotes is the number four hundred and fifty-one, and a number has no zeros in front.

                **Try this:** change both values to `0007` and predict what each line prints before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(007);
                """,
                "What does this print?",
                ["7", "007", "Nothing: a number can't start with 0", "\"007\""],
                0,
                "Without quotes, 007 is a number, and the number is seven. Zeros in front aren't part of a number, so only 7 is printed."),
            new PredictQuestion(
                """
                Console.Write("Level ");
                Console.WriteLine(3);
                """,
                "What does this print?",
                ["Level 3", "Level3", "Level and 3 on separate lines", "Level \"3\""],
                0,
                "Write prints Level and its space and stays on the line, then WriteLine adds the number 3 and ends the line."),
            new PredictQuestion(
                """
                Console.WriteLine(Gold);
                """,
                "What happens when you run this?",
                ["Error CS0103: without quotes, Gold is read as a name, and nothing has that name", "It prints Gold", "It prints 0", "It prints a blank line"],
                0,
                "Text needs its quotes. Without them, C# looks for something called Gold, finds nothing, and the compiler stops with CS0103."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Take off the quotes",
                Prompt = "This program prints 50 as text. Change it so 50 is a number instead. The output stays `50`, but the code has no quotes in it.",
                StarterCode = """
                    Console.WriteLine("50");
                    """,
                ExpectedOutput = "50",
                MustNotContain = ["\""],
                Hint = "A number is written as digits on their own, with no quotes around them.",
                Solution = """
                    Console.WriteLine(50);
                    """,
            },
            new Exercise
            {
                Id = "1.2.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A number of your own",
                Prompt = """
                    Write a program that prints the number 100, written as a number, not as text:

                    ```text
                    100
                    ```
                    """,
                ExpectedOutput = "100",
                MustNotContain = ["\""],
                Hint = "It's the same shape as printing a string, but with no quotes around the value.",
                Solution = """
                    Console.WriteLine(100);
                    """,
            },
            new Exercise
            {
                Id = "1.2.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Gold",
                Prompt = """
                    Write a program that prints this line. Print the label `Gold: ` as text with Write, then 50 as a number with WriteLine:

                    ```text
                    Gold: 50
                    ```
                    """,
                ExpectedOutput = "Gold: 50",
                MustContain = ["Console.Write("],
                MustNotContain = ["50\""],
                Hint = "Two statements: Console.Write(\"Gold: \"); for the label, with its space inside the quotes, then Console.WriteLine with the number and no quotes.",
                Solution = """
                    Console.Write("Gold: ");
                    Console.WriteLine(50);
                    """,
            },
            new Exercise
            {
                Id = "1.2.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Three stats",
                Prompt = """
                    Write a program that prints these three stats. Each label is text and each value is a number:

                    ```text
                    Level: 3
                    Health: 120
                    Gold: 45
                    ```
                    """,
                ExpectedOutput = "Level: 3\nHealth: 120\nGold: 45",
                MustContain = ["Console.Write("],
                MustNotContain = ["3\"", "120\"", "45\""],
                Hint = "Three pairs of statements: a Write for each label, then a WriteLine for each number.",
                Solution = """
                    Console.Write("Level: ");
                    Console.WriteLine(3);
                    Console.Write("Health: ");
                    Console.WriteLine(120);
                    Console.Write("Gold: ");
                    Console.WriteLine(45);
                    """,
            },
            new Exercise
            {
                Id = "1.2.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the zeros",
                Prompt = "The vault in the old keep opens with the code 007. This program prints `Code: 7`, because the code is written as a number. Change it so it prints `Code: 007`.",
                StarterCode = """
                    Console.Write("Code: ");
                    Console.WriteLine(007);
                    """,
                ExpectedOutput = "Code: 007",
                Hint = "A number loses its zeros in front. Text keeps every character exactly.",
                Solution = """
                    Console.Write("Code: ");
                    Console.WriteLine("007");
                    """,
            },
            new Exercise
            {
                Id = "1.2.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a hero card",
                Prompt = """
                    Without looking back, write a program that prints this card. The name and class are text; the level is a number:

                    ```text
                    Name: Ayla
                    Class: Ranger
                    Level: 4
                    ```
                    """,
                ExpectedOutput = "Name: Ayla\nClass: Ranger\nLevel: 4",
                MustContain = ["Console.Write("],
                MustNotContain = ["4\""],
                Hint = "Every line is a label printed with Write, then a value printed with WriteLine. Only the 4 goes without quotes.",
                Solution = """
                    Console.Write("Name: ");
                    Console.WriteLine("Ayla");
                    Console.Write("Class: ");
                    Console.WriteLine("Ranger");
                    Console.Write("Level: ");
                    Console.WriteLine(4);
                    """,
            },
            new Exercise
            {
                Id = "1.2.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Finish the price list",
                Prompt = """
                    This program starts the price list of a smithy. Finish it so it prints the whole list, with each price as a number:

                    ```text
                    THE RUSTY ANVIL
                    Dagger: 15
                    Shield: 40
                    Helmet: 25
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("THE RUSTY ANVIL");
                    Console.Write("Dagger: ");
                    Console.WriteLine(15);
                    """,
                ExpectedOutput = "THE RUSTY ANVIL\nDagger: 15\nShield: 40\nHelmet: 25",
                MustNotContain = ["40\"", "25\""],
                Hint = "Copy the pattern of the dagger's two statements for the shield and the helmet.",
                Solution = """
                    Console.WriteLine("THE RUSTY ANVIL");
                    Console.Write("Dagger: ");
                    Console.WriteLine(15);
                    Console.Write("Shield: ");
                    Console.WriteLine(40);
                    Console.Write("Helmet: ");
                    Console.WriteLine(25);
                    """,
            },
            new Exercise
            {
                Id = "1.2.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A quest notice",
                Prompt = """
                    Write a program that prints this notice from the town board. Every number in it must be written as a number, not inside a string. The reward line is three pieces: the label, the number 50, then ` gold`.

                    ```text
                    +--------------------+
                    QUEST: The Wolf Den
                    Reward: 50 gold
                    Experience: 120
                    Level needed: 3
                    +--------------------+
                    ```
                    """,
                ExpectedOutput = "+--------------------+\nQUEST: The Wolf Den\nReward: 50 gold\nExperience: 120\nLevel needed: 3\n+--------------------+",
                MustContain = ["Console.Write("],
                MustNotContain = ["50 gold", "120\"", "3\""],
                Hint = "For the reward line: Write the label, Write the number, then WriteLine the word gold with a space in front of it.",
                Solution = """
                    Console.WriteLine("+--------------------+");
                    Console.WriteLine("QUEST: The Wolf Den");
                    Console.Write("Reward: ");
                    Console.Write(50);
                    Console.WriteLine(" gold");
                    Console.Write("Experience: ");
                    Console.WriteLine(120);
                    Console.Write("Level needed: ");
                    Console.WriteLine(3);
                    Console.WriteLine("+--------------------+");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.1.d1",
                Prompt = "This program should print `Ayla`, but it won't run. The compiler shows **CS0103**: `The name 'Ayla' does not exist in the current context`. Fix it.",
                BrokenCode = """
                    Console.WriteLine(Ayla);
                    """,
                ExpectedOutput = "Ayla",
                Hint = "Without quotes, C# reads Ayla as the name of something, not as text.",
                Solution = """
                    Console.WriteLine("Ayla");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a value?",
                null,
                ["A single piece of data, such as 42 or \"Ayla\"", "A line of code", "A method that prints", "Any number, but never text"],
                0,
                "A value is one piece of data. Text like \"Ayla\" and numbers like 42 are both values."),
            new QuizQuestion(
                "Which of these is a number, not text?",
                null,
                ["15", "\"15\"", "\"fifteen\"", "\"1 5\""],
                0,
                "A number is written as digits with no quotes. Anything in double quotes is text, even if it's made of digits."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(0042);",
                ["42", "0042", "Nothing: it's an error", "\"0042\""],
                0,
                "0042 without quotes is the number forty-two. The zeros in front aren't part of the number, so 42 is printed."),
            new QuizQuestion(
                "What is a literal?",
                null,
                ["A value written straight into the code, like 42 or \"Hello\"", "A word that C# can't understand", "The output of a program", "Text that has been printed"],
                0,
                "A literal is a value written out in the code itself: 120 is a number literal, \"Ayla\" is a string literal."),
            new QuizQuestion(
                "Why does this stop with error CS0103?",
                "Console.WriteLine(Bram);",
                ["Without quotes, Bram is read as a name, and nothing has that name", "Names can't be printed", "WriteLine only prints numbers", "Bram should be written in capitals"],
                0,
                "Text needs double quotes. Without them, C# looks for something called Bram, and there isn't anything."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.1.c1", "What's the difference between 50 and \"50\" in code?", "50 is a number, which can do maths. \"50\" is text: the characters 5 and 0."),
            new RecapCard("1.2.1.c2", "What is a literal?", "A value written straight into the code, like 120 or \"Ayla\"."),
            new RecapCard("1.2.1.c3", "What does Console.WriteLine(007); print?", "7. A number has no zeros in front. To keep them, use the string \"007\"."),
            new RecapCard("1.2.1.c4", "How do you print a label and a number on one line?", "Console.Write(\"Gold: \"); for the label, then Console.WriteLine(50); for the number."),
        ],
    };

    private static LessonContent DoingMaths() => new()
    {
        LessonId = "1.2.2",
        Concept = """
            Games are full of sums: damage taken away from health, gold added after a quest, the price of three potions. You don't have to work them out yourself: C# can do the maths.

            **Operators do the maths.** An **operator** is a symbol that does something with values. C# has four for arithmetic:

            - `+` adds: `12 + 30` is 42.
            - `-` takes away: `50 - 18` is 32.
            - `*` multiplies: `3 * 12` is 36. It's a star because there's no × on a keyboard.
            - `/` divides: `60 / 4` is 15.

            **A program that does a sum:**

            ```
            Console.WriteLine(12 + 30);
            ```

            ```text
            42
            ```

            Inside the brackets are two numbers with the + operator between them. C# works out the answer first, and then WriteLine prints it. It's like a calculator: you type the sum, and it shows the answer, not the keys you pressed.

            A piece of code that works out to a value is called an **expression**. `12 + 30` is an expression, and its value is 42. A single number like `42` is an expression too: it simply works out to itself. Anywhere C# wants a value, you can write an expression instead.

            **Quotes stop the maths.** `Console.WriteLine("12 + 30");` prints `12 + 30`, because everything inside quotes is text, printed exactly as it is. Leave the quotes off when you want the answer.

            **The rules:**

            1. Put the operator between the two values: `50 - 18`.
            2. Spaces around an operator are optional, but they make sums easier to read, so the habit is one space on each side.
            3. As in school maths, `*` and `/` are worked out before `+` and `-`, so `2 + 3 * 4` is 14. Brackets go first: `(2 + 3) * 4` is 20. Unit 1.10 has more on the order.
            4. A minus sign in front of a number makes it negative, such as `-5`. Answers can be negative too: `10 - 15` is -5.
            5. Dividing whole numbers gives a whole number: `7 / 2` is 3, and the half is dropped. Unit 1.10 shows how to get what's left over.

            **Common mistakes:**

            - Maths on text: `"12" * 3` stops with **CS0019** (`Operator '*' cannot be applied to operands of type 'string' and 'int'`). The quotes made 12 into text, and text can't be multiplied. (`int` is C#'s name for a whole number, as lesson 1.2.4 explains.) Take the quotes off.
            - A sum on its own: `12 + 30;` as a whole statement is error **CS0201**. Working out an answer and doing nothing with it is almost always a mistake, so C# doesn't allow it. Print it instead.
            - Dividing by zero: `10 / 0` has no answer, so the compiler stops with **CS0020** (`Division by constant zero`).
            """,
        UnderTheHood = """
            When the compiler finds a sum made only of values written in the code, like `12 + 30`, it works out the answer while it's turning your code into a program. The program that runs already holds 42, so there's nothing left to add. That's also how `10 / 0` is caught before the program even starts: the compiler tries the division, and it has no answer.

            Whole-number maths in C# is exact. There's no rounding: `1000 * 1000` is exactly 1000000, and `7 / 2` is exactly 3, because whole numbers can't hold the half. Numbers with a decimal point, which unit 1.3 introduces, follow different rules.

            The symbols were chosen because they're on every keyboard, where × and ÷ aren't. Almost every programming language uses the same four.
            """,
        Examples =
        [
            new WorkedExample(
                "A sum",
                """
                Console.WriteLine(12 + 30);
                """,
                """
                This prints `42`.

                `12 + 30` is an expression: two number literals and the + operator. C# works out its value, 42, and that's what WriteLine receives and prints.

                **Try this:** change the + to `*` and predict the answer before you run it.
                """),
            new WorkedExample(
                "All four operators",
                """
                Console.Write("Health after the hit: ");
                Console.WriteLine(120 - 35);
                Console.Write("Three potions cost: ");
                Console.WriteLine(3 * 12);
                Console.Write("Each hero's share: ");
                Console.WriteLine(90 / 3);
                Console.Write("Gold after selling a pelt: ");
                Console.WriteLine(45 + 8);
                """,
                """
                This prints four lines: `Health after the hit: 85`, `Three potions cost: 36`, `Each hero's share: 30` and `Gold after selling a pelt: 53`.

                Each label is text, printed with Write. Each answer comes from an expression inside a WriteLine: a take-away, a multiply, a divide and an add.

                **Try this:** make the troll hit harder by changing 35 to 50. Only the first answer changes.
                """),
            new WorkedExample(
                "Health from a formula",
                """
                // Health is 40, plus 14 for each level, plus 10 for each point of Vigour
                Console.Write("Health at level 3 with 5 Vigour: ");
                Console.WriteLine(40 + 3 * 14 + 5 * 10);
                """,
                """
                This prints `Health at level 3 with 5 Vigour: 132`.

                The comment says what the sum means. The expression has two multiplies, and they're worked out first: 3 * 14 is 42 and 5 * 10 is 50. Then the adds, from left to right: 40 + 42 + 50 is 132.

                **Try this:** work out level 4 with 5 Vigour in your head, then change the 3 to 4 and check.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(2 + 3 * 4);
                """,
                "What does this print?",
                ["14", "20", "2 + 3 * 4", "234"],
                0,
                "* is worked out before +, so it's 2 + 12, which is 14. To add first, you'd write (2 + 3) * 4."),
            new PredictQuestion(
                """
                Console.WriteLine("10 - 4");
                """,
                "What does this print?",
                ["10 - 4", "6", "An error: text can't be taken away", "\"10 - 4\""],
                0,
                "Everything in quotes is text, printed exactly as it is, so no maths happens."),
            new PredictQuestion(
                """
                Console.WriteLine(7 / 2);
                """,
                "What does this print?",
                ["3", "3.5", "4", "1"],
                0,
                "Dividing whole numbers gives a whole number. 7 / 2 is 3, and the half is dropped, not rounded up."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The answer, not the sum",
                Prompt = "This program prints `20 + 15`. Change it so it prints the answer instead. Don't type the answer yourself: let C# work it out.",
                StarterCode = """
                    Console.WriteLine("20 + 15");
                    """,
                ExpectedOutput = "35",
                MustNotContain = ["35", "\""],
                Hint = "Everything in quotes is printed exactly. Take the quotes away so it's a sum.",
                Solution = """
                    Console.WriteLine(20 + 15);
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Three potions",
                Prompt = """
                    A healing potion costs 12 gold. Write a program that works out the price of 3 potions with `*` and prints it:

                    ```text
                    36
                    ```
                    """,
                ExpectedOutput = "36",
                MustContain = ["*"],
                MustNotContain = ["36"],
                Hint = "Put the sum inside Console.WriteLine( ), with no quotes: the number of potions, *, and the price.",
                Solution = """
                    Console.WriteLine(3 * 12);
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e3",
                Tier = ExerciseTier.Core,
                Title = "After the hit",
                Prompt = """
                    Ayla has 50 health and a bandit hits her for 18. Write a program that prints her health after the hit, working it out with `-`:

                    ```text
                    Health: 32
                    ```
                    """,
                ExpectedOutput = "Health: 32",
                MustContain = ["-"],
                MustNotContain = ["32"],
                Hint = "Print the label with Write, then WriteLine the expression 50 - 18.",
                Solution = """
                    Console.Write("Health: ");
                    Console.WriteLine(50 - 18);
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Share the loot",
                Prompt = """
                    Four heroes share 60 gold equally. Write a program that works out each share with `/` and prints:

                    ```text
                    Each hero gets: 15
                    ```
                    """,
                ExpectedOutput = "Each hero gets: 15",
                MustContain = ["/"],
                MustNotContain = ["15"],
                Hint = "Divide the gold by the number of heroes: 60 / 4.",
                Solution = """
                    Console.Write("Each hero gets: ");
                    Console.WriteLine(60 / 4);
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Brackets first",
                Prompt = "A bundle is a 10-gold sword and a 5-gold shield, and you're buying two bundles. This program prints 20, because it multiplies before it adds. Add brackets so it works out one bundle first, then doubles it, and prints `30`.",
                StarterCode = """
                    Console.WriteLine(10 + 5 * 2);
                    """,
                ExpectedOutput = "30",
                MustNotContain = ["30"],
                Hint = "Whatever is inside brackets is worked out first. Which two numbers make one bundle?",
                Solution = """
                    Console.WriteLine((10 + 5) * 2);
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: health from a formula",
                Prompt = """
                    Without looking back, write a program that works out a hero's health in one expression: 40, plus 14 for each of 5 levels, plus 10 for each of 6 points of Vigour. It should print:

                    ```text
                    Health: 170
                    ```
                    """,
                ExpectedOutput = "Health: 170",
                MustContain = ["*", "+"],
                MustNotContain = ["170"],
                Hint = "* comes before +, so 40 + 5 * 14 + 6 * 10 works out both multiplies first, with no brackets needed.",
                Solution = """
                    Console.Write("Health: ");
                    Console.WriteLine(40 + 5 * 14 + 6 * 10);
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "XP to go",
                Prompt = """
                    Reaching level 2 takes 165 experience points (XP), and Bram has 98. Write a program that works out how many more he needs:

                    ```text
                    XP to level 2: 67
                    ```
                    """,
                ExpectedOutput = "XP to level 2: 67",
                MustContain = ["-"],
                MustNotContain = ["67"],
                Hint = "Take what he has away from what he needs.",
                Solution = """
                    Console.Write("XP to level 2: ");
                    Console.WriteLine(165 - 98);
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Four hits",
                Prompt = """
                    A goblin has 75 health, and each of your hits does 14 damage. Write a program that prints this, working out the last number with one expression:

                    ```text
                    Goblin health: 75
                    Each hit: 14
                    After 4 hits: 19
                    ```
                    """,
                ExpectedOutput = "Goblin health: 75\nEach hit: 14\nAfter 4 hits: 19",
                MustContain = ["*", "-"],
                MustNotContain = ["19"],
                Hint = "The damage from 4 hits is 4 * 14. Since * comes before -, 75 - 4 * 14 takes all of it away at once.",
                Solution = """
                    Console.Write("Goblin health: ");
                    Console.WriteLine(75);
                    Console.Write("Each hit: ");
                    Console.WriteLine(14);
                    Console.Write("After 4 hits: ");
                    Console.WriteLine(75 - 4 * 14);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.2.d1",
                Prompt = "This program should print `Arrows in three quivers: 60`, but it won't run. The compiler shows **CS0019**: `Operator '*' cannot be applied to operands of type 'string' and 'int'`. Fix it.",
                BrokenCode = """
                    Console.Write("Arrows in three quivers: ");
                    Console.WriteLine("20" * 3);
                    """,
                ExpectedOutput = "Arrows in three quivers: 60",
                Hint = "The error says one side of the * is a string. Which number has quotes it doesn't need?",
                Solution = """
                    Console.Write("Arrows in three quivers: ");
                    Console.WriteLine(20 * 3);
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.2.d2",
                Prompt = "A night at the inn is 4 gold for the room and 3 gold for supper. This program should print the price of two nights, `14`, but it prints `10`. Fix it.",
                BrokenCode = """
                    Console.WriteLine(4 + 3 * 2);
                    """,
                ExpectedOutput = "14",
                Hint = "* is worked out before +, so only the supper is being doubled. Brackets go first.",
                Solution = """
                    Console.WriteLine((4 + 3) * 2);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an operator?",
                null,
                ["A symbol that does something with values, such as + or *", "A number written in the code", "A method that prints answers", "The brackets around a value"],
                0,
                "Operators are symbols like +, -, * and / that do something with the values on either side."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(10 - 4 * 2);",
                ["2", "12", "10 - 4 * 2", "16"],
                0,
                "4 * 2 is worked out first, giving 8, and 10 - 8 is 2. You'd get 12 only with brackets: (10 - 4) * 2."),
            new QuizQuestion(
                "What is an expression?",
                null,
                ["Any piece of code that works out to a value, such as 3 * 12", "A line of code that ends with a semicolon", "Text between double quotes", "A mistake in a sum"],
                0,
                "An expression works out to a value. 3 * 12 works out to 36, and a single number like 42 works out to itself."),
            new QuizQuestion(
                "Why does this stop with error CS0019?",
                "Console.WriteLine(\"5\" * 2);",
                ["\"5\" is text, and * can't multiply text", "* only works on even numbers", "The answer is too big", "WriteLine can't print sums"],
                0,
                "The quotes make 5 a string. Arithmetic needs numbers on both sides of the operator."),
            new QuizQuestion(
                "What does 9 / 2 work out to in C#?",
                null,
                ["4", "4.5", "5", "An error"],
                0,
                "Dividing whole numbers gives a whole number, and the half is dropped, so 9 / 2 is 4."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.2.c1", "What are C#'s four arithmetic operators?", "+ adds, - takes away, * multiplies and / divides."),
            new RecapCard("1.2.2.c2", "What is an expression?", "Any piece of code that works out to a value, such as 3 * 12, or just 42."),
            new RecapCard("1.2.2.c3", "What is 2 + 3 * 4, and why?", "14. * and / are worked out before + and -. Brackets change the order: (2 + 3) * 4 is 20."),
            new RecapCard("1.2.2.c4", "What is 7 / 2 in C#?", "3. Dividing whole numbers gives a whole number, and what's left over is dropped."),
        ],
    };

    private static LessonContent Variables() => new()
    {
        LessonId = "1.2.3",
        Concept = """
            So far every value has been written straight into the statement that uses it. Real programs need to remember things: the hero's name, typed once and used all through the game.

            A **variable** is a named box that holds a value. You make the box once and put a value in it. From then on, you use the box's name wherever you want the value.

            Picture a game that says the hero's name in twenty places. Written out twenty times, renaming her means twenty changes, and missing one leaves the old name behind. With a variable, the name is written once, and everything else uses the box.

            Think of the labelled jars in a kitchen. The label says "Sugar" and stays the same; what's inside is the value. When a recipe says "add the sugar", you don't need to know what it looks like: you go to the jar with that label.

            **Making a variable:**

            ```
            string heroName = "Ayla";
            Console.WriteLine(heroName);
            ```

            ```text
            Ayla
            ```

            The first line makes the box. Piece by piece:

            - `string` is the variable's **type**: the kind of value it holds. `string` means text, so this box holds strings.
            - `heroName` is the variable's name, which you choose. Names can't have spaces, so two words are joined, with the second starting with a capital letter. Lesson 1.2.6 is all about names.
            - `=` puts the value on its right into the box.
            - `"Ayla"` is the value that goes in.
            - `;` ends the statement, as always.

            Making a variable like this is called declaring it. To **declare** a variable is to create it by giving its type and its name. Here you also give it its first value at the same time, which is the usual way.

            **Using it.** On the second line, `heroName` has no quotes, so it means "the value in the box called heroName", and WriteLine prints Ayla. With quotes, `"heroName"` would just be the text heroName.

            **Use it as often as you like.** Reading a variable doesn't empty it:

            ```
            string heroName = "Ayla";
            Console.Write(heroName);
            Console.WriteLine(" draws her bow.");
            Console.Write(heroName);
            Console.WriteLine(" hits the target.");
            ```

            ```text
            Ayla draws her bow.
            Ayla hits the target.
            ```

            Change `"Ayla"` to `"Wren"` on the first line, and both lines change.

            **The rules:**

            1. Declare a variable before you use it: the type, the name, =, the value and a semicolon.
            2. Use its name, without quotes, to get its value.
            3. Each variable has one type, and only values of that type go in it. A string variable holds text.
            4. Names are case-sensitive: `heroName` and `heroname` are different names.
            5. Give a variable its value when you declare it. Lesson 1.2.5 shows how to change it later.

            **Common mistakes:**

            - Using a variable on a line above the one that declares it. Statements run from top to bottom, so the box doesn't exist yet: **CS0841** (`Cannot use local variable 'heroName' before it is declared`). Move the declaration up.
            - A typo or a wrong capital in the name: **CS0103**, because nothing has that name.
            - Declaring a variable with no value, like `string title;`, and then reading it: **CS0165** (`Use of unassigned local variable 'title'`). There's nothing in the box to read.
            - Declaring a variable and never using it isn't an error, but it's usually a slip, so the compiler gives a warning: `string title = "Ranger";` with title never used gets **CS0219**.
            """,
        UnderTheHood = """
            When your program runs, each variable gets its own place in the computer's memory. Every time your code uses the name, the program goes to that place and reads the value that's there. Reading copies the value out and leaves the box as it was, which is why you can use a variable as many times as you like.

            The type is how C# keeps you safe. The compiler checks every use of every variable before the program runs. If you try to put the wrong kind of value in a box, the program never starts: you get an error straight away, instead of a game that goes wrong halfway through a fight.

            C# also has a rule that matches the way statements run, from top to bottom: a variable can only be used below the line that declares it. That's why using one too early is an error, even when the declaration is just one line further down.
            """,
        Examples =
        [
            new WorkedExample(
                "A box with a name",
                """
                string heroName = "Ayla";
                Console.WriteLine(heroName);
                """,
                """
                This prints `Ayla`.

                The first line declares a variable: its type is string, its name is heroName, and it holds "Ayla". The second line uses the name without quotes, so WriteLine prints the value inside the box.

                **Try this:** change "Ayla" to a name of your own. The second line doesn't need to change at all.
                """),
            new WorkedExample(
                "Two variables",
                """
                string heroName = "Bram";
                string heroClass = "Guardian";
                Console.Write("Hero: ");
                Console.WriteLine(heroName);
                Console.Write("Class: ");
                Console.WriteLine(heroClass);
                Console.Write(heroName);
                Console.WriteLine(" raises his shield.");
                """,
                """
                This prints `Hero: Bram`, `Class: Guardian` and `Bram raises his shield.`

                The first two lines declare two string variables, each with its own name and value. The rest prints them, mixing variables with text: Write keeps the line open, so `heroName` and `" raises his shield."` end up on the same line.

                **Try this:** change Bram's class to Ley-mage. Only the second line needs to change.
                """),
            new WorkedExample(
                "Name or text?",
                """
                string companion = "Wren";
                Console.WriteLine(companion);
                Console.WriteLine("companion");
                """,
                """
                This prints `Wren`, then `companion`.

                The second line uses the variable's name, so it prints the value inside: Wren. The third line has quotes, so it's just a string that happens to spell the same word, and it's printed as it is.

                **Try this:** remove the quotes on the third line, and both lines print Wren.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string hero = "Ayla";
                Console.WriteLine("hero");
                """,
                "What does this print?",
                ["hero", "Ayla", "\"hero\"", "Nothing: it's an error"],
                0,
                "\"hero\" is in quotes, so it's text, printed as it is. To print the variable's value, write hero without quotes."),
            new PredictQuestion(
                """
                string potion = "Healing draught";
                Console.WriteLine(potion);
                Console.WriteLine(potion);
                """,
                "What does this print?",
                ["Healing draught, twice, on two lines", "Healing draught once: reading the box empties it", "potion, twice", "An error: a variable can only be used once"],
                0,
                "Reading a variable copies its value out and leaves the box as it was, so you can use it as often as you like."),
            new PredictQuestion(
                """
                Console.WriteLine(weapon);
                string weapon = "Longbow";
                """,
                "What happens when you run this?",
                ["Error CS0841: weapon is used before it's declared", "It prints Longbow", "It prints weapon", "It prints a blank line"],
                0,
                "Statements run from top to bottom, so on the first line the box doesn't exist yet. The compiler stops with CS0841."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Use the box",
                Prompt = "This program puts \"Ayla\" in a variable, but prints the word heroName instead of her name. Fix the second line so it prints `Ayla`, using the variable.",
                StarterCode = """
                    string heroName = "Ayla";
                    Console.WriteLine("heroName");
                    """,
                ExpectedOutput = "Ayla",
                MustNotContain = ["\"heroName\"", "WriteLine(\"Ayla\")"],
                Hint = "With quotes, it's just text. A variable is used by its name alone.",
                Solution = """
                    string heroName = "Ayla";
                    Console.WriteLine(heroName);
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Your first variable",
                Prompt = """
                    Write a program that declares a string variable called `heroClass` holding `Ranger`, then prints it using the variable:

                    ```text
                    Ranger
                    ```
                    """,
                ExpectedOutput = "Ranger",
                MustContain = ["string heroClass"],
                MustNotContain = ["WriteLine(\"Ranger\")"],
                Hint = "Two lines: string heroClass = \"Ranger\"; and then a WriteLine with the variable's name in the brackets.",
                Solution = """
                    string heroClass = "Ranger";
                    Console.WriteLine(heroClass);
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Twice from one box",
                Prompt = """
                    Write a program with a string variable called `name` holding `Bram`. Use the variable for both lines:

                    ```text
                    Bram
                    Bram enters the inn.
                    ```
                    """,
                ExpectedOutput = "Bram\nBram enters the inn.",
                MustContain = ["string name"],
                MustNotContain = ["WriteLine(\"Bram\")", "\"Bram enters"],
                Hint = "For the second line, Write the variable and then WriteLine the rest, starting with a space.",
                Solution = """
                    string name = "Bram";
                    Console.WriteLine(name);
                    Console.Write(name);
                    Console.WriteLine(" enters the inn.");
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Rename the town",
                Prompt = """
                    This program welcomes the player to Emberfall. Change one line so that both lines say `Ashford` instead:

                    ```text
                    Welcome to Ashford
                    The roads of Ashford are quiet tonight.
                    ```
                    """,
                StarterCode = """
                    string town = "Emberfall";
                    Console.Write("Welcome to ");
                    Console.WriteLine(town);
                    Console.Write("The roads of ");
                    Console.Write(town);
                    Console.WriteLine(" are quiet tonight.");
                    """,
                ExpectedOutput = "Welcome to Ashford\nThe roads of Ashford are quiet tonight.",
                MustNotContain = ["Emberfall", "\"Ashford\")"],
                Hint = "The town's name is only written once, in the variable. Change the value there.",
                Solution = """
                    string town = "Ashford";
                    Console.Write("Welcome to ");
                    Console.WriteLine(town);
                    Console.Write("The roads of ");
                    Console.Write(town);
                    Console.WriteLine(" are quiet tonight.");
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: hero and companion",
                Prompt = """
                    Without looking back, write a program with two string variables, one for the hero, Ayla, and one for her companion, Wren. Print them with labels:

                    ```text
                    Hero: Ayla
                    Companion: Wren
                    ```
                    """,
                ExpectedOutput = "Hero: Ayla\nCompanion: Wren",
                MustContain = ["string "],
                MustNotContain = ["\"Ayla\")", "\"Wren\")", "Hero: Ayla", "Companion: Wren"],
                Hint = "Declare both variables first: type, name, =, value, semicolon. Then a Write for each label and a WriteLine for each variable.",
                Solution = """
                    string hero = "Ayla";
                    string companion = "Wren";
                    Console.Write("Hero: ");
                    Console.WriteLine(hero);
                    Console.Write("Companion: ");
                    Console.WriteLine(companion);
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The Smoky Cellar",
                Prompt = """
                    Write a program with a string variable called `room` holding `Smoky Cellar`, and use it in both sentences:

                    ```text
                    You enter the Smoky Cellar.
                    The Smoky Cellar smells of old ale.
                    ```
                    """,
                ExpectedOutput = "You enter the Smoky Cellar.\nThe Smoky Cellar smells of old ale.",
                MustContain = ["string room"],
                MustNotContain = ["the Smoky", "The Smoky"],
                Hint = "Each sentence is three pieces: a Write for the text before the name, a Write for the variable, and a WriteLine for the rest.",
                Solution = """
                    string room = "Smoky Cellar";
                    Console.Write("You enter the ");
                    Console.Write(room);
                    Console.WriteLine(".");
                    Console.Write("The ");
                    Console.Write(room);
                    Console.WriteLine(" smells of old ale.");
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Add a home town",
                Prompt = """
                    This program prints Cole's name and class. Add a string variable called `homeTown` holding `Stonereach`, and a line that prints it:

                    ```text
                    Name: Cole
                    Class: Ley-mage
                    Home: Stonereach
                    ```
                    """,
                StarterCode = """
                    string heroName = "Cole";
                    string heroClass = "Ley-mage";
                    Console.Write("Name: ");
                    Console.WriteLine(heroName);
                    Console.Write("Class: ");
                    Console.WriteLine(heroClass);
                    """,
                ExpectedOutput = "Name: Cole\nClass: Ley-mage\nHome: Stonereach",
                MustContain = ["string homeTown"],
                MustNotContain = ["WriteLine(\"Stonereach\")"],
                Hint = "Declare the new variable at the top with the others, then print it the same way as the other two.",
                Solution = """
                    string heroName = "Cole";
                    string heroClass = "Ley-mage";
                    string homeTown = "Stonereach";
                    Console.Write("Name: ");
                    Console.WriteLine(heroName);
                    Console.Write("Class: ");
                    Console.WriteLine(heroClass);
                    Console.Write("Home: ");
                    Console.WriteLine(homeTown);
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A wanted poster",
                Prompt = """
                    Write a program that prints this poster. Keep the wolf's name, its crime and where it was last seen in three string variables, and use the name variable all three times the name appears:

                    ```text
                    ==== WANTED ====
                    Grey Fang
                    Crime: raiding the farms
                    Last seen: Ashwood
                    Grey Fang is dangerous. Do not face Grey Fang alone.
                    ================
                    ```
                    """,
                ExpectedOutput = "==== WANTED ====\nGrey Fang\nCrime: raiding the farms\nLast seen: Ashwood\nGrey Fang is dangerous. Do not face Grey Fang alone.\n================",
                MustContain = ["string "],
                MustNotContain = ["WriteLine(\"Grey Fang\")", "\"Grey Fang is", "face Grey", "raiding the farms\")", "\"Ashwood\")"],
                Hint = "The long line is four pieces: the name, the text up to \"face \", the name again, and \" alone.\" to finish the line.",
                Solution = """
                    string outlaw = "Grey Fang";
                    string crime = "raiding the farms";
                    string lastSeen = "Ashwood";
                    Console.WriteLine("==== WANTED ====");
                    Console.WriteLine(outlaw);
                    Console.Write("Crime: ");
                    Console.WriteLine(crime);
                    Console.Write("Last seen: ");
                    Console.WriteLine(lastSeen);
                    Console.Write(outlaw);
                    Console.Write(" is dangerous. Do not face ");
                    Console.Write(outlaw);
                    Console.WriteLine(" alone.");
                    Console.WriteLine("================");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.3.d1",
                Prompt = "This program should print `You drink the healing draught`, but it won't run. The compiler shows **CS0841**: `Cannot use local variable 'potion' before it is declared`. Fix it.",
                BrokenCode = """
                    Console.Write("You drink the ");
                    Console.WriteLine(potion);
                    string potion = "healing draught";
                    """,
                ExpectedOutput = "You drink the healing draught",
                Hint = "Statements run from top to bottom. Where does the box need to be made?",
                Solution = """
                    string potion = "healing draught";
                    Console.Write("You drink the ");
                    Console.WriteLine(potion);
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.3.d2",
                Prompt = "This program should print `Ayla`, but it won't run. The compiler shows **CS0103**: `The name 'heroname' does not exist in the current context`. Fix it.",
                BrokenCode = """
                    string heroName = "Ayla";
                    Console.WriteLine(heroname);
                    """,
                ExpectedOutput = "Ayla",
                Hint = "Names are case-sensitive. Compare the name in the declaration with the one in WriteLine, letter by letter.",
                Solution = """
                    string heroName = "Ayla";
                    Console.WriteLine(heroName);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a variable?",
                null,
                ["A named box that holds a value, so the program can use it later", "A value written straight into the code", "A method that stores text", "A line of code that changes itself"],
                0,
                "A variable has a name and holds a value. Using the name gives you the value."),
            new QuizQuestion(
                "In string heroName = \"Ayla\";, what is string?",
                null,
                ["The variable's type: it holds text", "The variable's name", "The value in the variable", "A method that prints"],
                0,
                "The type comes first and says what kind of value the variable holds. heroName is the name and \"Ayla\" is the value."),
            new QuizQuestion(
                "What does this print?",
                "string place = \"Ashwood\";\nConsole.WriteLine(\"place\");",
                ["place", "Ashwood", "\"place\"", "Nothing: it's an error"],
                0,
                "\"place\" is in quotes, so it's text. Without the quotes, it would mean the variable, and Ashwood would be printed."),
            new QuizQuestion(
                "What does it mean to declare a variable?",
                null,
                ["To create it, by giving its type and its name", "To print its value", "To delete it", "To check its spelling"],
                0,
                "Declaring makes the box: string title = \"Ranger\"; declares a string variable called title and gives it a value."),
            new QuizQuestion(
                "Why does this stop with error CS0165?",
                "string title;\nConsole.WriteLine(title);",
                ["title was declared with no value, so there's nothing to read", "title is a word C# keeps for itself", "WriteLine can't print variables", "The semicolon on the first line is wrong"],
                0,
                "A box with nothing in it can't be read. Give the variable a value when you declare it."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.3.c1", "What is a variable?", "A named box that holds a value, so your program can remember it and use it later."),
            new RecapCard("1.2.3.c2", "How do you declare a string variable called town holding Emberfall?", "string town = \"Emberfall\"; with the type, the name, =, the value and a semicolon."),
            new RecapCard("1.2.3.c3", "What's the difference between Console.WriteLine(town) and Console.WriteLine(\"town\")?", "Without quotes, town means the variable's value. With quotes, it's just the text town."),
            new RecapCard("1.2.3.c4", "What does error CS0841 mean?", "A variable is used on a line above its declaration. Move the declaration up."),
        ],
    };

    private static LessonContent WholeNumbers() => new()
    {
        LessonId = "1.2.4",
        Concept = """
            A string variable holds text. To hold a number, such as health, gold or a level, a variable needs a type made for numbers. The one you'll use most is **int**, C#'s type for whole numbers.

            An **integer** is a whole number: no fractions and no decimal point. 7, 0, 250 and -15 are all integers. `int` is short for integer.

            A hero's health starts at 120, goes down when she's hit and up when she drinks a potion. That's maths, and maths needs numbers, not text. Think of a scoreboard: it only ever shows a number, and the number can go up and down.

            **A program with an int:**

            ```
            int health = 120;
            Console.Write("Health: ");
            Console.WriteLine(health);
            ```

            ```text
            Health: 120
            ```

            It's built just like a string variable: the type `int`, the name `health`, `=`, the value and a semicolon. The value is a number, so it has no quotes.

            **Maths with variables.** A variable's name works anywhere its value would, and that includes sums. The answer can go straight into a new variable:

            ```
            int health = 120;
            int damage = 35;
            int healthLeft = health - damage;
            Console.Write("Health left: ");
            Console.WriteLine(healthLeft);
            ```

            ```text
            Health left: 85
            ```

            On the third line, C# reads health (120) and damage (35), works out 120 - 35, and puts 85 in a new box called healthLeft. A variable's name on its own is an expression: it works out to the value inside the box.

            **The rules:**

            1. An int holds a whole number: positive, negative or zero.
            2. Its values are written without quotes.
            3. It holds numbers from about minus two billion to about two billion: exactly -2,147,483,648 to 2,147,483,647. That's plenty for health and gold.
            4. Dividing one int by another gives an int: `25 / 4` is 6.
            5. Numbers with a decimal point, like 2.5, need a different type, which unit 1.3 teaches.

            **Common mistakes:**

            - Quotes around a number: `int gold = "50";` stops with **CS0029** (`Cannot implicitly convert type 'string' to 'int'`). With quotes, "50" is text, and text doesn't go in an int box. Take the quotes off.
            - The other way round: `string level = 5;` is **CS0029** too, from 'int' to 'string'. Use int for numbers and string for text.
            - A capital I: `Int gold = 50;` is **CS0246**, because C# is case-sensitive and there's no type called Int. It's `int`, all in small letters, like `string`.
            """,
        UnderTheHood = """
            Every int takes the same amount of memory, whatever number is in it: 0 takes as much room as 2,000,000,000. That room has space for about four billion different numbers, half of them negative, which is where an int's limits come from.

            Because the room is fixed, a sum whose answer is too big for an int can't fit. Unit 1.10 shows what happens then, and the bigger number types C# has for huge numbers.

            An int is stored as an amount, ready for maths; a string such as `"120"` is stored as characters. They print the same, but only the int can be added to or multiplied. That's why the compiler won't let you put one in the other's box: it's protecting you from a sum that would make no sense.
            """,
        Examples =
        [
            new WorkedExample(
                "An int variable",
                """
                int health = 120;
                Console.Write("Health: ");
                Console.WriteLine(health);
                """,
                """
                This prints `Health: 120`.

                The first line declares an int variable called health and puts 120 in it, with no quotes. The other two lines print a label and then the variable's value.

                **Try this:** change 120 to -5 and run it. An int can hold a negative number too.
                """),
            new WorkedExample(
                "Maths with variables",
                """
                int gold = 40;
                int reward = 25;
                int total = gold + reward;
                Console.Write("Gold after the quest: ");
                Console.WriteLine(total);
                """,
                """
                This prints `Gold after the quest: 65`.

                gold and reward hold the two amounts. The third line adds the values in the two boxes and puts the answer, 65, in a third box called total. The last two lines print it.

                **Try this:** add a fourth variable, a 10-gold bonus, and include it in the total.
                """),
            new WorkedExample(
                "Health from a formula",
                """
                int level = 3;
                int vigour = 5;
                int maxHealth = 40 + level * 14 + vigour * 10;
                Console.Write("Max health: ");
                Console.WriteLine(maxHealth);
                """,
                """
                This prints `Max health: 132`.

                It's the formula from lesson 1.2.2, but with variables in place of the numbers. C# reads level (3) and vigour (5), works out the multiplies first, then the adds: 40 + 42 + 50.

                **Try this:** change level to 10. The formula line stays exactly the same, and the answer changes to 230.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 50;
                int price = 80;
                Console.WriteLine(gold - price);
                """,
                "What does this print?",
                ["-30", "30", "0", "An error: an int can't go below zero"],
                0,
                "50 - 80 is -30. An int can hold negative numbers, so the answer is printed with its minus sign."),
            new PredictQuestion(
                """
                int arrows = 25;
                int quivers = 4;
                Console.WriteLine(arrows / quivers);
                """,
                "What does this print?",
                ["6", "6.25", "7", "21"],
                0,
                "Dividing one int by another gives an int. 25 / 4 is 6, and what's left over is dropped."),
            new PredictQuestion(
                """
                int gold = "100";
                Console.WriteLine(gold);
                """,
                "What happens when you run this?",
                ["Error CS0029: \"100\" is text, and an int holds numbers", "It prints 100", "It prints \"100\"", "It prints 0"],
                0,
                "The quotes make \"100\" a string, and a string can't go in an int variable, so the compiler stops with CS0029."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The right box",
                Prompt = "This program won't run: the compiler shows **CS0029**, `Cannot implicitly convert type 'int' to 'string'`. Change the variable's type so it runs and prints `Gold: 50`.",
                StarterCode = """
                    string gold = 50;
                    Console.Write("Gold: ");
                    Console.WriteLine(gold);
                    """,
                ExpectedOutput = "Gold: 50",
                MustContain = ["int gold"],
                Hint = "50 is a whole number with no quotes, so the box needs to be a number type.",
                Solution = """
                    int gold = 50;
                    Console.Write("Gold: ");
                    Console.WriteLine(gold);
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Health",
                Prompt = """
                    Write a program that declares an int variable called `health` holding 100, then prints it with a label:

                    ```text
                    Health: 100
                    ```
                    """,
                ExpectedOutput = "Health: 100",
                MustContain = ["int health"],
                MustNotContain = ["100\"", "(100)"],
                Hint = "int health = 100; makes the box. Then Write the label and WriteLine the variable.",
                Solution = """
                    int health = 100;
                    Console.Write("Health: ");
                    Console.WriteLine(health);
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Quest reward",
                Prompt = """
                    Ayla has 40 gold and a quest pays 25. Write a program with three int variables, `gold`, `reward` and `total`, where total is worked out by adding the other two. Print:

                    ```text
                    Gold after the quest: 65
                    ```
                    """,
                ExpectedOutput = "Gold after the quest: 65",
                MustContain = ["int total", "+"],
                MustNotContain = ["65"],
                Hint = "int total = gold + reward; adds the values in the two boxes.",
                Solution = """
                    int gold = 40;
                    int reward = 25;
                    int total = gold + reward;
                    Console.Write("Gold after the quest: ");
                    Console.WriteLine(total);
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Armour",
                Prompt = """
                    A bandit's blow does 34 damage, but your coat turns 14 of it. Write a program with int variables `attack`, `armour` and `damage`, where damage is attack take away armour. Print:

                    ```text
                    Damage taken: 20
                    ```
                    """,
                ExpectedOutput = "Damage taken: 20",
                MustContain = ["int damage", "-"],
                MustNotContain = ["20"],
                Hint = "int damage = attack - armour; works out the answer from the two boxes.",
                Solution = """
                    int attack = 34;
                    int armour = 14;
                    int damage = attack - armour;
                    Console.Write("Damage taken: ");
                    Console.WriteLine(damage);
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: max health",
                Prompt = """
                    Without looking back, write a program with int variables `level` (5) and `vigour` (6), and a third, `maxHealth`, worked out as 40, plus 14 for each level, plus 10 for each point of Vigour. Print:

                    ```text
                    Max health: 170
                    ```
                    """,
                ExpectedOutput = "Max health: 170",
                MustContain = ["int level", "int vigour", "int maxHealth", "*"],
                MustNotContain = ["170"],
                Hint = "The formula is 40 + level * 14 + vigour * 10. Multiplies are worked out first, so it needs no brackets.",
                Solution = """
                    int level = 5;
                    int vigour = 6;
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    Console.Write("Max health: ");
                    Console.WriteLine(maxHealth);
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Split the loot",
                Prompt = """
                    Four heroes split 90 gold. Each gets an equal share in whole coins, and the rest goes in the party's chest. Write a program with int variables `loot`, `heroes`, `share` and `leftOver`. Work out share with `/`, and leftOver as the loot minus all four shares. Print:

                    ```text
                    Each share: 22
                    Left over: 2
                    ```
                    """,
                ExpectedOutput = "Each share: 22\nLeft over: 2",
                MustContain = ["/", "*", "int leftOver"],
                MustNotContain = ["22"],
                Hint = "share is loot / heroes, which drops what doesn't divide. All four shares together are share * heroes; take that away from loot.",
                Solution = """
                    int loot = 90;
                    int heroes = 4;
                    int share = loot / heroes;
                    int leftOver = loot - share * heroes;
                    Console.Write("Each share: ");
                    Console.WriteLine(share);
                    Console.Write("Left over: ");
                    Console.WriteLine(leftOver);
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Fix the types",
                Prompt = """
                    This program won't run, because two of its variables have the wrong type for their values. Fix both so it prints:

                    ```text
                    Ayla | Level 4 | Gold 120
                    ```
                    """,
                StarterCode = """
                    string heroName = "Ayla";
                    int level = "4";
                    string gold = 120;
                    Console.Write(heroName);
                    Console.Write(" | Level ");
                    Console.Write(level);
                    Console.Write(" | Gold ");
                    Console.WriteLine(gold);
                    """,
                ExpectedOutput = "Ayla | Level 4 | Gold 120",
                MustContain = ["int level = 4;", "int gold = 120;"],
                Hint = "Numbers go in int variables, without quotes. Text goes in string variables, with quotes.",
                Solution = """
                    string heroName = "Ayla";
                    int level = 4;
                    int gold = 120;
                    Console.Write(heroName);
                    Console.Write(" | Level ");
                    Console.Write(level);
                    Console.Write(" | Gold ");
                    Console.WriteLine(gold);
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "After the fight",
                Prompt = """
                    Ayla starts a fight with 150 health. A wolf bites her for 11 damage in each of 3 rounds, then she drinks a potion that heals 30. Write a program that keeps each of those numbers in an int variable and works out the rest, printing:

                    ```text
                    Health at the start: 150
                    Damage over 3 rounds: 33
                    Health after the fight: 117
                    Health after a potion: 147
                    ```
                    """,
                ExpectedOutput = "Health at the start: 150\nDamage over 3 rounds: 33\nHealth after the fight: 117\nHealth after a potion: 147",
                MustContain = ["int ", "*"],
                MustNotContain = ["33", "117", "147"],
                Hint = "Work it out in steps, each in its own variable: the damage is the bite times the rounds, then take the damage away, then add the potion.",
                Solution = """
                    int startHealth = 150;
                    int bite = 11;
                    int rounds = 3;
                    int potion = 30;
                    int damage = bite * rounds;
                    int afterFight = startHealth - damage;
                    int afterPotion = afterFight + potion;
                    Console.Write("Health at the start: ");
                    Console.WriteLine(startHealth);
                    Console.Write("Damage over 3 rounds: ");
                    Console.WriteLine(damage);
                    Console.Write("Health after the fight: ");
                    Console.WriteLine(afterFight);
                    Console.Write("Health after a potion: ");
                    Console.WriteLine(afterPotion);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.4.d1",
                Prompt = "This program should print `Gold: 250`, but it won't run. The compiler shows **CS0029**: `Cannot implicitly convert type 'string' to 'int'`. Fix it.",
                BrokenCode = """
                    int gold = "250";
                    Console.Write("Gold: ");
                    Console.WriteLine(gold);
                    """,
                ExpectedOutput = "Gold: 250",
                Hint = "An int holds a number. What makes \"250\" text instead of a number?",
                Solution = """
                    int gold = 250;
                    Console.Write("Gold: ");
                    Console.WriteLine(gold);
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.4.d2",
                Prompt = "This program should print `Level: 7`, but it won't run. The compiler shows **CS0246**: `The type or namespace name 'Int' could not be found`. Fix it.",
                BrokenCode = """
                    Int level = 7;
                    Console.Write("Level: ");
                    Console.WriteLine(level);
                    """,
                ExpectedOutput = "Level: 7",
                Hint = "C# is case-sensitive. How is the whole-number type spelt?",
                Solution = """
                    int level = 7;
                    Console.Write("Level: ");
                    Console.WriteLine(level);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What kind of value does an int hold?",
                null,
                ["A whole number, such as 7, 0 or -15", "Any text", "A number with a decimal point, such as 2.5", "Only numbers above zero"],
                0,
                "int is C#'s type for whole numbers, positive, negative or zero. Text goes in a string."),
            new QuizQuestion(
                "Which line declares an int correctly?",
                null,
                ["int gold = 50;", "int gold = \"50\";", "Int gold = 50;", "int gold = 50"],
                0,
                "The type is int in small letters, the number has no quotes, and the statement ends with a semicolon."),
            new QuizQuestion(
                "What does this print?",
                "int a = 9;\nint b = 2;\nConsole.WriteLine(a / b);",
                ["4", "4.5", "5", "18"],
                0,
                "Both are ints, so the answer is an int: 9 / 2 is 4, and what's left over is dropped."),
            new QuizQuestion(
                "What is an integer?",
                null,
                ["A whole number, with no fraction or decimal point", "Any number at all", "A number written in quotes", "A number bigger than zero"],
                0,
                "An integer is a whole number, such as 3, 0 or -40. int is short for integer."),
            new QuizQuestion(
                "Why does int gold = \"50\"; stop with error CS0029?",
                null,
                ["\"50\" is text, and an int variable can only hold whole numbers", "50 is too big for an int", "gold is a word C# keeps for itself", "The semicolon is in the wrong place"],
                0,
                "Quotes make 50 a string. Take them off, and it's a number that fits in an int."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.4.c1", "What is int?", "C#'s type for whole numbers, such as 120, 0 or -15. It's short for integer."),
            new RecapCard("1.2.4.c2", "How do you declare an int called gold holding 50?", "int gold = 50; with no quotes around the number."),
            new RecapCard("1.2.4.c3", "Can you use variables in a sum?", "Yes. A variable's name works anywhere its value would: int total = gold + reward;"),
            new RecapCard("1.2.4.c4", "What's the biggest number an int can hold?", "2,147,483,647, a little over two billion."),
        ],
    };

    private static LessonContent ChangingAVariable() => new()
    {
        LessonId = "1.2.5",
        Concept = """
            Health goes down in a fight. Gold goes up after a quest. A variable's value isn't fixed: you can put a new one in whenever you like.

            To **assign** a variable is to put a value into it with `=`. The value that was there before is replaced.

            Think of the board behind the bar at an inn that shows tonight's stew. When the stew changes, the old name is wiped off and the new one written in its place. The board is the same; only what's on it has changed.

            **Changing a variable:**

            ```
            int gold = 10;
            Console.WriteLine(gold);
            gold = 25;
            Console.WriteLine(gold);
            ```

            ```text
            10
            25
            ```

            Line by line: the first line declares gold and gives it 10, and the second prints it. The third line has no type in front, so it doesn't make a new box: it puts 25 into the box called gold, and the 10 is gone. The fourth line prints the new value, 25.

            So the type is written once, when you declare a variable. After that, its name and `=` are enough.

            **= means "becomes".** In maths, = says that two sides are the same. In C# it's an instruction: work out the right side, then store it in the variable on the left. Read `gold = 25;` as "gold becomes 25".

            **Using the old value to make the new one.** This is where it gets useful:

            ```
            int health = 100;
            health = health - 30;
            Console.WriteLine(health);
            ```

            ```text
            70
            ```

            `health = health - 30;` would be nonsense in maths, but in C# it's three steps, in order: read health (100), work out 100 - 30, and store 70 back in health. That's how a hero takes damage.

            **The rules:**

            1. Declare once, with the type. Assign as often as you like, without it.
            2. The right side is worked out first, then stored in the variable on the left.
            3. The new value must suit the variable's type: text for a string, a whole number for an int.
            4. A variable holds one value at a time. Whenever you use it, you get the value it has at that moment.
            5. You can declare a variable without a value, `int score;`, and assign it later, `score = 12;`, as long as it gets a value before anything reads it.

            **Common mistakes:**

            - Writing the type again: `int gold = 25;` when gold already exists asks for a second box with the same name. The error is **CS0128** (`A local variable or function named 'gold' is already defined in this scope`). Drop the type to change the box you have.
            - The variable on the wrong side: `25 = gold;` or `health - 30 = health;` stops with **CS0131** (`The left-hand side of an assignment must be a variable, property or indexer`). The box being filled always goes on the left.
            """,
        UnderTheHood = """
            A variable is one place in memory, and assigning writes over whatever was there. Nothing keeps the old value: once `gold = 25;` has run, the 10 is gone for good. If you'll need an old value later, copy it into another variable first.

            Copying is what happens when the right side is another variable:

            ```
            int healthBefore = 100;
            int health = healthBefore;
            health = health - 40;
            Console.WriteLine(healthBefore);
            Console.WriteLine(health);
            ```

            ```text
            100
            60
            ```

            `int health = healthBefore;` copies the value 100 into a new box. The two boxes aren't linked, so taking 40 from health leaves healthBefore as it was.

            The steps of `health = health - 40;` really do happen in that order. The right side is worked out completely, using the value health has now, and only then is the answer stored. That's why a variable can appear on both sides.
            """,
        Examples =
        [
            new WorkedExample(
                "A new value",
                """
                int gold = 10;
                Console.WriteLine(gold);
                gold = 25;
                Console.WriteLine(gold);
                """,
                """
                This prints `10` and then `25`.

                The first line declares gold with 10 in it. The third line assigns it: no type, just the name, `=` and the new value. Each WriteLine prints the value gold has when that line runs.

                **Try this:** add `gold = 0;` and another WriteLine at the end, as if a thief struck.
                """),
            new WorkedExample(
                "Taking damage and healing",
                """
                int health = 100;
                Console.Write("Health: ");
                Console.WriteLine(health);
                health = health - 35;
                Console.Write("After the troll's club: ");
                Console.WriteLine(health);
                health = health + 20;
                Console.Write("After a potion: ");
                Console.WriteLine(health);
                """,
                """
                This prints `Health: 100`, `After the troll's club: 65` and `After a potion: 85`.

                Each assignment uses health's current value to make the next one: 100 - 35 is 65, then 65 + 20 is 85. The same variable tells the story of the fight.

                **Try this:** add a second club blow of 35 before the potion. What does the last line print now?
                """),
            new WorkedExample(
                "Changing text",
                """
                string location = "the Sleeping Fox inn";
                Console.Write("You are in ");
                Console.WriteLine(location);
                location = "the market square";
                Console.Write("You are in ");
                Console.WriteLine(location);
                """,
                """
                This prints `You are in the Sleeping Fox inn`, then `You are in the market square`.

                String variables can be assigned too. The two pairs of print statements are identical; only the value in location has changed between them.

                **Try this:** add a third move, to the town gate, with one assignment and the same two print statements.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 20;
                gold = gold + 15;
                gold = gold - 5;
                Console.WriteLine(gold);
                """,
                "What does this print?",
                ["30", "20", "35", "15"],
                0,
                "Each line uses gold's current value: 20 + 15 is 35, then 35 - 5 is 30."),
            new PredictQuestion(
                """
                int level = 1;
                Console.WriteLine(level);
                level = 2;
                """,
                "What does this print?",
                ["1", "2", "1, then 2", "Nothing"],
                0,
                "WriteLine prints the value level has when it runs, which is 1. The change to 2 comes after, and nothing prints it."),
            new PredictQuestion(
                """
                int a = 5;
                int b = a;
                a = 9;
                Console.WriteLine(b);
                """,
                "What does this print?",
                ["5", "9", "14", "An error: b can't copy a"],
                0,
                "int b = a; copies the value 5 into b. The boxes aren't linked, so changing a afterwards doesn't change b."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A new amount",
                Prompt = """
                    This program prints Ayla's gold. Add statements at the end that assign 25 to gold and print it again:

                    ```text
                    Gold: 10
                    Gold: 25
                    ```
                    """,
                StarterCode = """
                    int gold = 10;
                    Console.Write("Gold: ");
                    Console.WriteLine(gold);
                    """,
                ExpectedOutput = "Gold: 10\nGold: 25",
                MustContain = ["gold = 25;"],
                MustNotContain = ["(25)", "int gold = 25"],
                Hint = "Assigning has no type in front: just the name, =, the new value and a semicolon. Then print it the same way as before.",
                Solution = """
                    int gold = 10;
                    Console.Write("Gold: ");
                    Console.WriteLine(gold);
                    gold = 25;
                    Console.Write("Gold: ");
                    Console.WriteLine(gold);
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Take a hit",
                Prompt = """
                    Write a program with an int variable `health` holding 100. Print it, then take 30 damage by changing health itself with `health = health - 30;`, and print it again:

                    ```text
                    Health: 100
                    Health: 70
                    ```
                    """,
                ExpectedOutput = "Health: 100\nHealth: 70",
                MustContain = ["health = health - 30"],
                MustNotContain = ["70"],
                Hint = "The right side is worked out first, with health's current value, and the answer is stored back in health.",
                Solution = """
                    int health = 100;
                    Console.Write("Health: ");
                    Console.WriteLine(health);
                    health = health - 30;
                    Console.Write("Health: ");
                    Console.WriteLine(health);
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Moving on",
                Prompt = """
                    Write a program with one string variable, `location`, that starts as `the Inn`. Print where the player is, then assign `the Market` to location and print it again:

                    ```text
                    You are in: the Inn
                    You are in: the Market
                    ```
                    """,
                ExpectedOutput = "You are in: the Inn\nYou are in: the Market",
                MustContain = ["location = \"the Market\";"],
                MustNotContain = ["WriteLine(\"the"],
                Hint = "Declare location with its first value. Later, location = \"the Market\"; changes it, with no type in front.",
                Solution = """
                    string location = "the Inn";
                    Console.Write("You are in: ");
                    Console.WriteLine(location);
                    location = "the Market";
                    Console.Write("You are in: ");
                    Console.WriteLine(location);
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Level up",
                Prompt = """
                    Write a program with an int variable `level` holding 1. Print it, print `Level up!`, add 1 to level with `level = level + 1;`, and print it again:

                    ```text
                    Level: 1
                    Level up!
                    Level: 2
                    ```
                    """,
                ExpectedOutput = "Level: 1\nLevel up!\nLevel: 2",
                MustContain = ["level = level + 1"],
                MustNotContain = ["(2)"],
                Hint = "Five statements for the output and one assignment in the middle. The assignment goes after Level up! and before the last two prints.",
                Solution = """
                    int level = 1;
                    Console.Write("Level: ");
                    Console.WriteLine(level);
                    Console.WriteLine("Level up!");
                    level = level + 1;
                    Console.Write("Level: ");
                    Console.WriteLine(level);
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a day's gold",
                Prompt = """
                    Without looking back, write a program where Bram starts with 20 gold, earns 35 from a quest, then spends 12 on arrows. Use one int variable, `gold`, change it with assignments, and print it after each step:

                    ```text
                    Gold: 20
                    Gold: 55
                    Gold: 43
                    ```
                    """,
                ExpectedOutput = "Gold: 20\nGold: 55\nGold: 43",
                MustContain = ["gold = gold"],
                MustNotContain = ["55", "43"],
                Hint = "Each change is gold = gold + something or gold = gold - something, followed by the same two print statements.",
                Solution = """
                    int gold = 20;
                    Console.Write("Gold: ");
                    Console.WriteLine(gold);
                    gold = gold + 35;
                    Console.Write("Gold: ");
                    Console.WriteLine(gold);
                    gold = gold - 12;
                    Console.Write("Gold: ");
                    Console.WriteLine(gold);
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Swap hands",
                Prompt = """
                    Ayla wants her sword in her right hand and her shield in her left. Add statements where the comment is to swap the values of the two variables, without typing "sword" or "shield" again. You'll need a third variable, `spare`, to hold one of them while you move the other:

                    ```text
                    Left hand: shield
                    Right hand: sword
                    ```
                    """,
                StarterCode = """
                    string leftHand = "sword";
                    string rightHand = "shield";
                    // Swap them here
                    Console.Write("Left hand: ");
                    Console.WriteLine(leftHand);
                    Console.Write("Right hand: ");
                    Console.WriteLine(rightHand);
                    """,
                ExpectedOutput = "Left hand: shield\nRight hand: sword",
                MustContain = ["spare"],
                MustNotContain = ["leftHand = \"shield\"", "rightHand = \"sword\""],
                Hint = "Copy leftHand into spare first. Then leftHand can take rightHand's value, and rightHand can take what's in spare.",
                Solution = """
                    string leftHand = "sword";
                    string rightHand = "shield";
                    string spare = leftHand;
                    leftHand = rightHand;
                    rightHand = spare;
                    Console.Write("Left hand: ");
                    Console.WriteLine(leftHand);
                    Console.Write("Right hand: ");
                    Console.WriteLine(rightHand);
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Critical hit",
                Prompt = """
                    Write a program with an int variable `damage` holding 14. Print it, then double it with `damage = damage * 2;` for a critical hit, and print it again:

                    ```text
                    Damage: 14
                    Critical hit! Damage: 28
                    ```
                    """,
                ExpectedOutput = "Damage: 14\nCritical hit! Damage: 28",
                MustContain = ["damage = damage * 2"],
                MustNotContain = ["28"],
                Hint = "The second line's label is just a longer string for Write: \"Critical hit! Damage: \".",
                Solution = """
                    int damage = 14;
                    Console.Write("Damage: ");
                    Console.WriteLine(damage);
                    damage = damage * 2;
                    Console.Write("Critical hit! Damage: ");
                    Console.WriteLine(damage);
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Two rounds",
                Prompt = """
                    Ayla (100 health) fights a wolf (40 health). Each round her arrow does 12 damage and the wolf's bite does 7. Write a program with int variables `wolfHealth`, `aylaHealth`, `arrow` and `bite`. Print the health of both, then for each round print its title, change both health values with assignments, and print them again:

                    ```text
                    Wolf: 40  Ayla: 100
                    Round 1
                    Wolf: 28  Ayla: 93
                    Round 2
                    Wolf: 16  Ayla: 86
                    ```

                    There are two spaces before `Ayla`.
                    """,
                ExpectedOutput = "Wolf: 40  Ayla: 100\nRound 1\nWolf: 28  Ayla: 93\nRound 2\nWolf: 16  Ayla: 86",
                MustContain = ["wolfHealth = wolfHealth - ", "aylaHealth = aylaHealth - "],
                MustNotContain = ["28", "93", "16", "86"],
                Hint = "Each health line is four pieces: Write \"Wolf: \", Write wolfHealth, Write \"  Ayla: \", WriteLine aylaHealth. Each round is wolfHealth = wolfHealth - arrow; and aylaHealth = aylaHealth - bite;.",
                Solution = """
                    int wolfHealth = 40;
                    int aylaHealth = 100;
                    int arrow = 12;
                    int bite = 7;
                    Console.Write("Wolf: ");
                    Console.Write(wolfHealth);
                    Console.Write("  Ayla: ");
                    Console.WriteLine(aylaHealth);
                    Console.WriteLine("Round 1");
                    wolfHealth = wolfHealth - arrow;
                    aylaHealth = aylaHealth - bite;
                    Console.Write("Wolf: ");
                    Console.Write(wolfHealth);
                    Console.Write("  Ayla: ");
                    Console.WriteLine(aylaHealth);
                    Console.WriteLine("Round 2");
                    wolfHealth = wolfHealth - arrow;
                    aylaHealth = aylaHealth - bite;
                    Console.Write("Wolf: ");
                    Console.Write(wolfHealth);
                    Console.Write("  Ayla: ");
                    Console.WriteLine(aylaHealth);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.5.d1",
                Prompt = "This program should print `10` and then `25`, but it won't run. The compiler shows **CS0128**: `A local variable or function named 'gold' is already defined in this scope`. Fix it.",
                BrokenCode = """
                    int gold = 10;
                    Console.WriteLine(gold);
                    int gold = 25;
                    Console.WriteLine(gold);
                    """,
                ExpectedOutput = "10\n25",
                Hint = "The type is written once, when the variable is declared. To change it, use only its name and =.",
                Solution = """
                    int gold = 10;
                    Console.WriteLine(gold);
                    gold = 25;
                    Console.WriteLine(gold);
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.5.d2",
                Prompt = "Bram has 50 gold and buys a 30-gold sword. This program should print `Gold after buying a sword: 20`, but it prints 50. Fix it.",
                BrokenCode = """
                    int gold = 50;
                    Console.Write("Gold after buying a sword: ");
                    Console.WriteLine(gold);
                    gold = gold - 30;
                    """,
                ExpectedOutput = "Gold after buying a sword: 20",
                Hint = "A variable gives the value it has at the moment it's used. When does the sword get paid for?",
                Solution = """
                    int gold = 50;
                    gold = gold - 30;
                    Console.Write("Gold after buying a sword: ");
                    Console.WriteLine(gold);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to assign a variable?",
                null,
                ["To put a value into it with =, replacing the old one", "To create it by giving its type", "To print its value", "To check whether it equals something"],
                0,
                "Assigning stores a new value in an existing variable. Whatever was there before is gone."),
            new QuizQuestion(
                "What does this print?",
                "int arrows = 12;\narrows = arrows - 5;\nConsole.WriteLine(arrows);",
                ["7", "12", "17", "arrows - 5"],
                0,
                "The right side is worked out with arrows' current value, 12 - 5, and the 7 is stored back in arrows."),
            new QuizQuestion(
                "How should you read gold = 25; aloud?",
                null,
                ["gold becomes 25", "gold is equal to 25, which might be true or false", "25 becomes gold", "make a new variable called gold"],
                0,
                "In C#, = is an instruction: store the value on the right in the variable on the left."),
            new QuizQuestion(
                "Why does this stop with error CS0128?",
                "int level = 1;\nint level = 2;",
                ["The second line declares a second variable with the same name. Drop the int to assign instead", "level can't hold 2", "A variable can only be given one value, ever", "The numbers need quotes"],
                0,
                "Writing the type declares a new variable, and the name level is already taken. level = 2; changes the one you have."),
            new QuizQuestion(
                "Which line takes 10 away from health?",
                null,
                ["health = health - 10;", "health - 10;", "health - 10 = health;", "int health = health - 10;"],
                0,
                "The variable being changed goes on the left, and the right side works out its new value."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.5.c1", "What does gold = 25; do?", "It puts 25 into the existing variable gold, replacing whatever was there."),
            new RecapCard("1.2.5.c2", "Do you write the type when you assign a variable?", "No. The type is written once, when you declare it. Writing it again is error CS0128."),
            new RecapCard("1.2.5.c3", "In health = health - 30;, what happens first?", "The right side is worked out with health's current value. Then the answer is stored back in health."),
            new RecapCard("1.2.5.c4", "After int b = a; and then a = 9;, does b change?", "No. b got a copy of a's value, and the two boxes aren't linked."),
        ],
    };

    private static LessonContent NamingThingsWell() => new()
    {
        LessonId = "1.2.6",
        Concept = """
            You choose the names of your variables, and good names make a program read almost like English. `goldCoins` tells you what's inside; `x` tells you nothing. This lesson is about the rules C# sets for names, and the habits that make them clear.

            You'll read your code far more often than you write it. In a game with a hundred variables, `damage`, `armour` and `healthLeft` explain themselves. `d`, `a` and `h2` mean a trip back up the program to work out what they were.

            Think of jars in a kitchen again. A jar labelled "Flour" saves you opening it to look. A jar labelled "Stuff 2" doesn't.

            **The rules.** Break one, and the code won't run:

            1. A name is made of letters, digits and underscores, `_`. No spaces, dashes or other symbols.
            2. It can't start with a digit: `level2` is fine, `2ndLevel` isn't.
            3. It can't be a keyword. A **keyword** is a word that already means something special in C#, such as `int` or `string`, so it can't be used as a name. C# has more than 70 of them, and you'll meet many as the course goes on.
            4. Capitals matter. C# is case-sensitive, so `gold` and `Gold` are two different names.

            **The habits.** Break one, and the code still runs, but people struggle to read it:

            1. Write variable names in **camelCase**: the first word all in small letters, and each word after it starting with a capital, with no spaces: `gold`, `goldCoins`, `maxHealth`, `questGiverName`. The capitals stick up like the humps on a camel's back.
            2. Say what's inside: `potionCount`, not `p` or `num`.
            3. Use whole words, or short forms everyone knows: `experience` or `xp`, not `exprnc`.
            4. Never have two names that differ only in their capitals.

            **The same program, twice:**

            ```
            int a = 120;
            int b = 35;
            int c = a - b;
            ```

            ```
            int health = 120;
            int damage = 35;
            int healthLeft = health - damage;
            ```

            Both work out the same number. Only the second tells you what the number is.

            **Common mistakes:**

            - A name with a space, like `gold coins`. C# sees two names next to each other, and the compiler stops with errors on that line. Join the words in camelCase: `goldCoins`.
            - Using a name with different capitals from its declaration, such as `GoldCoins` when you declared `goldCoins`. As far as C# can tell that's another name, and nothing has it: **CS0103**.
            - Wanting the same name for two things, such as gold before and after shopping. That's **CS0128**. Pick names that say how they differ: `goldBefore` and `goldAfter`.
            """,
        UnderTheHood = """
            Names are for people. The compiler uses them while it checks your code, which is how an error can tell you exactly which name is wrong. But the program it builds keeps track of each variable by its position, not its name, so a long, clear name costs nothing when the program runs: `healthAfterTheTrollFight` is exactly as quick as `h`.

            Why camelCase? Programmers needed a way to write several words without spaces, and each language's community settled on its own style. C# uses camelCase for variables, and a style with a capital at the start of every word for some other things, which later units show. Following the same style as everyone else means you can read anyone's C#, and they can read yours.

            Underscores are allowed, so `gold_coins` would run, but it isn't the C# style for a variable. Keep to camelCase, and your code will look like the C# you'll read everywhere else.
            """,
        Examples =
        [
            new WorkedExample(
                "Names that explain themselves",
                """
                int goldCoins = 120;
                int potionPrice = 15;
                int goldAfterShopping = goldCoins - potionPrice;
                Console.Write("Gold after shopping: ");
                Console.WriteLine(goldAfterShopping);
                """,
                """
                This prints `Gold after shopping: 105`.

                Every name is in camelCase and says what it holds. You can read the third line out loud and it makes sense: gold after shopping is gold coins take away the potion price.

                **Try this:** rename potionPrice to p everywhere it appears. The program still works, but the third line no longer explains itself.
                """),
            new WorkedExample(
                "Capitals make a different name",
                """
                int gold = 50;
                int Gold = 999;
                Console.WriteLine(gold);
                Console.WriteLine(Gold);
                """,
                """
                This prints `50` and then `999`.

                Because C# is case-sensitive, gold and Gold are two separate variables. The program runs, and that's the danger: a slip of the Shift key reads the wrong box, and nothing warns you.

                **Try this:** rename Gold to bankGold. Now nobody reading the code could mix them up.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int potions = 3;
                int Potions = 8;
                Console.WriteLine(potions);
                """,
                "What does this print?",
                ["3", "8", "11", "Error CS0128: potions is declared twice"],
                0,
                "potions and Potions differ in a capital letter, so they're two different variables. WriteLine reads the one with a small p."),
            new PredictQuestion(
                """
                int maxHealth = 150;
                int max_health = 150;
                int MaxHealth = 150;
                int maxhealth = 150;
                """,
                "All four names are allowed. Which one is written in camelCase, the C# style for variables?",
                ["maxHealth", "max_health", "MaxHealth", "maxhealth"],
                0,
                "camelCase starts in small letters and gives each word after the first a capital: maxHealth."),
            new PredictQuestion(
                """
                string heroName = "Ayla";
                Console.WriteLine(HeroName);
                """,
                "What happens when you run this?",
                ["Error CS0103: nothing is called HeroName", "It prints Ayla", "It prints HeroName", "It prints heroName"],
                0,
                "Names are case-sensitive. The variable is heroName, with a small h, so HeroName is a name nothing has."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Rename x",
                Prompt = """
                    This program works, but its variable is called `x`. Rename it to `goldCoins` everywhere, so it still prints:

                    ```text
                    Gold coins: 120
                    ```
                    """,
                StarterCode = """
                    int x = 120;
                    Console.Write("Gold coins: ");
                    Console.WriteLine(x);
                    """,
                ExpectedOutput = "Gold coins: 120",
                MustContain = ["int goldCoins", "WriteLine(goldCoins)"],
                MustNotContain = ["int x", "(x)"],
                Hint = "The name appears twice: where it's declared and where it's printed. Change both.",
                Solution = """
                    int goldCoins = 120;
                    Console.Write("Gold coins: ");
                    Console.WriteLine(goldCoins);
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Two good names",
                Prompt = """
                    Write a program with a string variable `heroName` holding `Ayla` and an int variable `maxHealth` holding 150. Print both in one sentence:

                    ```text
                    Ayla has 150 max health.
                    ```
                    """,
                ExpectedOutput = "Ayla has 150 max health.",
                MustContain = ["heroName", "maxHealth"],
                MustNotContain = ["\"Ayla has", "150 max"],
                Hint = "Four pieces on one line: Write the name, Write \" has \", Write the number, then WriteLine \" max health.\".",
                Solution = """
                    string heroName = "Ayla";
                    int maxHealth = 150;
                    Console.Write(heroName);
                    Console.Write(" has ");
                    Console.Write(maxHealth);
                    Console.WriteLine(" max health.");
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e3",
                Tier = ExerciseTier.Core,
                Title = "No spaces",
                Prompt = """
                    This program won't run, because its variable's name has a space in it. Rename it to `arrowsLeft` everywhere, so it prints:

                    ```text
                    Arrows: 12
                    ```
                    """,
                StarterCode = """
                    int arrows left = 12;
                    Console.Write("Arrows: ");
                    Console.WriteLine(arrows left);
                    """,
                ExpectedOutput = "Arrows: 12",
                MustContain = ["arrowsLeft"],
                Hint = "Join the two words, and start the second with a capital: that's camelCase.",
                Solution = """
                    int arrowsLeft = 12;
                    Console.Write("Arrows: ");
                    Console.WriteLine(arrowsLeft);
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Into camelCase",
                Prompt = """
                    Turn each of these into a camelCase name and make the variable: "potions in bag" holding 8, "quest giver" holding `Old Maren`, and "current mana" holding 45. Then print them:

                    ```text
                    Potions in bag: 8
                    Quest giver: Old Maren
                    Current mana: 45
                    ```
                    """,
                ExpectedOutput = "Potions in bag: 8\nQuest giver: Old Maren\nCurrent mana: 45",
                MustContain = ["potionsInBag", "questGiver", "currentMana"],
                MustNotContain = ["8\"", "45\"", "\"Old Maren\")"],
                Hint = "The first word stays in small letters and every word after it starts with a capital: potionsInBag.",
                Solution = """
                    int potionsInBag = 8;
                    string questGiver = "Old Maren";
                    int currentMana = 45;
                    Console.Write("Potions in bag: ");
                    Console.WriteLine(potionsInBag);
                    Console.Write("Quest giver: ");
                    Console.WriteLine(questGiver);
                    Console.Write("Current mana: ");
                    Console.WriteLine(currentMana);
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the enemy",
                Prompt = """
                    Without looking back, write a program with three variables in camelCase: the enemy's name (`Grey Wolf`), the enemy's health (40) and the enemy's damage (6). Name them `enemyName`, `enemyHealth` and `enemyDamage`, and print:

                    ```text
                    Enemy: Grey Wolf
                    Health: 40
                    Bite: 6
                    ```
                    """,
                ExpectedOutput = "Enemy: Grey Wolf\nHealth: 40\nBite: 6",
                MustContain = ["enemyName", "enemyHealth", "enemyDamage"],
                MustNotContain = ["40\"", "6\"", "(40)", "(6)", "\"Grey Wolf\")"],
                Hint = "Pick the right type for each: text in a string, whole numbers in an int. Then a Write and a WriteLine for each line.",
                Solution = """
                    string enemyName = "Grey Wolf";
                    int enemyHealth = 40;
                    int enemyDamage = 6;
                    Console.Write("Enemy: ");
                    Console.WriteLine(enemyName);
                    Console.Write("Health: ");
                    Console.WriteLine(enemyHealth);
                    Console.Write("Bite: ");
                    Console.WriteLine(enemyDamage);
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Say what's inside",
                Prompt = """
                    This program works out the price of some potions, but its names say nothing. Rename `a` to `potionPrice`, `b` to `potionCount` and `c` to `totalPrice`, so it still prints:

                    ```text
                    Total price: 36
                    ```
                    """,
                StarterCode = """
                    int a = 12;
                    int b = 3;
                    int c = a * b;
                    Console.Write("Total price: ");
                    Console.WriteLine(c);
                    """,
                ExpectedOutput = "Total price: 36",
                MustContain = ["int potionPrice", "int potionCount", "int totalPrice"],
                MustNotContain = ["int a ", "int b ", "int c ", "(c)"],
                Hint = "Each name appears in more than one place. Rename every one of them, including inside the sum.",
                Solution = """
                    int potionPrice = 12;
                    int potionCount = 3;
                    int totalPrice = potionPrice * potionCount;
                    Console.Write("Total price: ");
                    Console.WriteLine(totalPrice);
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One name, one meaning",
                Prompt = """
                    This program has two variables whose names differ only by a capital G, which is easy to mix up. Rename `gold` to `goldBefore` and `Gold` to `goldAfter`, so it still prints:

                    ```text
                    Gold before: 80
                    Gold after: 55
                    ```
                    """,
                StarterCode = """
                    int gold = 80;
                    int Gold = gold - 25;
                    Console.Write("Gold before: ");
                    Console.WriteLine(gold);
                    Console.Write("Gold after: ");
                    Console.WriteLine(Gold);
                    """,
                ExpectedOutput = "Gold before: 80\nGold after: 55",
                MustContain = ["int goldBefore", "int goldAfter"],
                MustNotContain = ["int gold ", "int Gold", "(gold)", "(Gold)"],
                Hint = "Rename each one everywhere it appears, including inside the sum on the second line.",
                Solution = """
                    int goldBefore = 80;
                    int goldAfter = goldBefore - 25;
                    Console.Write("Gold before: ");
                    Console.WriteLine(goldBefore);
                    Console.Write("Gold after: ");
                    Console.WriteLine(goldAfter);
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The merchant's stall",
                Prompt = """
                    Write a program for a merchant's stall. Make a camelCase variable for each of these: the merchant's name (`Hollis`), the item's name (`Iron dagger`), the item's price (15) and the number of items in stock (4). Name them `merchantName`, `itemName`, `itemPrice` and `itemsInStock`. Then work out the value of all the stock in a fifth variable, `stockValue`, and print:

                    ```text
                    Merchant: Hollis
                    Item: Iron dagger
                    Price: 15
                    In stock: 4
                    Stock value: 60
                    ```
                    """,
                ExpectedOutput = "Merchant: Hollis\nItem: Iron dagger\nPrice: 15\nIn stock: 4\nStock value: 60",
                MustContain = ["merchantName", "itemName", "itemPrice", "itemsInStock", "stockValue", "*"],
                MustNotContain = ["60"],
                Hint = "The stock is worth the price of one item times the number in stock.",
                Solution = """
                    string merchantName = "Hollis";
                    string itemName = "Iron dagger";
                    int itemPrice = 15;
                    int itemsInStock = 4;
                    int stockValue = itemPrice * itemsInStock;
                    Console.Write("Merchant: ");
                    Console.WriteLine(merchantName);
                    Console.Write("Item: ");
                    Console.WriteLine(itemName);
                    Console.Write("Price: ");
                    Console.WriteLine(itemPrice);
                    Console.Write("In stock: ");
                    Console.WriteLine(itemsInStock);
                    Console.Write("Stock value: ");
                    Console.WriteLine(stockValue);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.6.d1",
                Prompt = "This program should print `Gold coins: 120`, but it won't run. The compiler shows **CS0103**: `The name 'GoldCoins' does not exist in the current context`. Fix it.",
                BrokenCode = """
                    int goldCoins = 120;
                    Console.Write("Gold coins: ");
                    Console.WriteLine(GoldCoins);
                    """,
                ExpectedOutput = "Gold coins: 120",
                Hint = "C# is case-sensitive. Compare the declared name with the one being printed, capital by capital.",
                Solution = """
                    int goldCoins = 120;
                    Console.Write("Gold coins: ");
                    Console.WriteLine(goldCoins);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is camelCase?",
                null,
                ["Writing a name of several words with no spaces, each word after the first starting with a capital: goldCoins", "Writing every letter as a capital: GOLDCOINS", "Putting underscores between the words: gold_coins", "Starting every word with a capital: GoldCoins"],
                0,
                "camelCase starts in small letters and gives each later word a capital, like the humps on a camel."),
            new QuizQuestion(
                "Which of these is a keyword?",
                null,
                ["int", "gold", "heroName", "level2"],
                0,
                "int already means something in C#: the whole-number type. The others are ordinary names you could choose."),
            new QuizQuestion(
                "Which name breaks C#'s rules, so the code won't run?",
                null,
                ["2ndPlace", "secondPlace", "place2", "_place"],
                0,
                "A name can't start with a digit. Digits are fine later in the name, and an underscore is allowed."),
            new QuizQuestion(
                "Why is potionCount a better name than p?",
                null,
                ["It says what the variable holds, so the code explains itself", "It makes the program run faster", "C# doesn't allow one-letter names", "Longer names use less memory"],
                0,
                "Names are for people. p runs just as well, but potionCount tells every reader what's in the box."),
            new QuizQuestion(
                "What happens when you run this?",
                "int gold = 5;\nConsole.WriteLine(Gold);",
                ["Error CS0103: Gold and gold are different names, and nothing is called Gold", "It prints 5", "It prints 0", "It prints Gold"],
                0,
                "C# is case-sensitive. The variable is gold, with a small g, so Gold doesn't exist."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.6.c1", "What is camelCase?", "Writing a name of several words with no spaces, each word after the first starting with a capital: maxHealth."),
            new RecapCard("1.2.6.c2", "What can a variable's name be made of?", "Letters, digits and underscores. It can't start with a digit, contain a space, or be a keyword."),
            new RecapCard("1.2.6.c3", "What is a keyword?", "A word with a special meaning in C#, such as int or string, so it can't be used as a name."),
            new RecapCard("1.2.6.c4", "Are gold and Gold the same variable?", "No. C# is case-sensitive, so they're different names. Never use both."),
        ],
    };

    private static LessonContent JoiningText() => new()
    {
        LessonId = "1.2.7",
        Concept = """
            So far, a label and a number have taken two statements: a Write for the label and a WriteLine for the number. With `+`, you can join them into one piece of text instead.

            Joining pieces of text end to end is called **concatenation**. In C#, the + operator does it whenever one side of it is a string.

            Game messages are built from pieces. "Ayla hits the wolf for 12 damage." has a name, a number, and words around them, and the name and the number change from one hit to the next. Joining builds the sentence from whatever the variables hold.

            Think of coupling the carriages of a train: each piece is hooked onto the end of the one before, in order, with nothing added between them.

            **Joining a label and a number:**

            ```
            int gold = 75;
            Console.WriteLine("Gold: " + gold);
            ```

            ```text
            Gold: 75
            ```

            Inside the brackets are the string `"Gold: "`, the + operator and the variable gold. Because one side is text, + joins instead of adding: the number 75 becomes the text 75 and is hooked onto the end, making `Gold: 75`. Then WriteLine prints it.

            **Joining several pieces.** Chain as many as you like, with a + between each pair:

            ```
            string heroName = "Ayla";
            int damage = 12;
            Console.WriteLine(heroName + " hits the wolf for " + damage + " damage.");
            ```

            ```text
            Ayla hits the wolf for 12 damage.
            ```

            **Joined text is a value.** That means it can also go in a variable: `string title = heroName + " the Bold";`.

            **The rules:**

            1. + adds when both sides are numbers, and joins when either side is a string.
            2. No spaces are added for you. Put them inside the quotes, as in `"Gold: "`.
            3. A chain is worked out from left to right, one + at a time.

            **The left-to-right trap:**

            ```
            Console.WriteLine("Total: " + 2 + 3);
            ```

            ```text
            Total: 23
            ```

            `"Total: " + 2` is worked out first, and makes the text `Total: 2`. Then `+ 3` joins a 3 onto that text. To add the numbers first, put them in brackets, which are always worked out first: `"Total: " + (2 + 3)` gives `Total: 5`.

            **Common mistakes:**

            - Missing spaces: `"Hero:" + heroName` gives `Hero:Ayla`.
            - Taking away inside a join: `"Gold left: " + gold - price` stops with **CS0019** (`Operator '-' cannot be applied to operands of type 'string' and 'int'`). The join happens first and makes text, and you can't take a number away from text. Bracket the sum: `"Gold left: " + (gold - price)`.
            """,
        UnderTheHood = """
            Joining never changes the strings you started with. Each join makes a brand-new string holding both pieces, and the old ones are left as they were. When one piece is a number, C# first turns it into text, the same way WriteLine does when it prints a number.

            A long chain doesn't make a new string at every + along the way, though. The compiler turns the whole chain into one use of a ready-made method, `string.Concat`, which joins all the pieces in one go.

            Whether + adds or joins is decided by what's on each side of it, one + at a time. `2 + 3` with no text in sight is maths, and the answer is 5. The moment a string appears on either side, that + joins, and every + after it in the chain is joining onto text.
            """,
        Examples =
        [
            new WorkedExample(
                "A label and a value",
                """
                int gold = 75;
                Console.WriteLine("Gold: " + gold);
                """,
                """
                This prints `Gold: 75`.

                One side of the + is the string "Gold: ", so the + joins: gold's value is turned into text and added to the end. One WriteLine now does the work of a Write and a WriteLine.

                **Try this:** take the space out of "Gold: " and see the label and the number run together.
                """),
            new WorkedExample(
                "A sentence from pieces",
                """
                string heroName = "Ayla";
                string enemy = "wolf";
                int damage = 12;
                Console.WriteLine(heroName + " hits the " + enemy + " for " + damage + " damage.");
                """,
                """
                This prints `Ayla hits the wolf for 12 damage.`

                The sentence is six pieces joined from left to right: a variable, some text, a variable, some text, a variable and the end of the sentence. Every piece of text has its spaces inside its quotes.

                **Try this:** change enemy to "bandit" and damage to 18. The sentence changes, and the statement that prints it doesn't.
                """),
            new WorkedExample(
                "Brackets for the sum",
                """
                int gold = 50;
                int reward = 30;
                Console.WriteLine("Gold: " + gold + reward);
                Console.WriteLine("Gold: " + (gold + reward));
                """,
                """
                This prints `Gold: 5030`, then `Gold: 80`.

                On the third line, "Gold: " + gold is worked out first and makes text, so reward is joined on too, giving 5030. On the fourth line, the brackets go first: gold + reward has no text in it, so it adds up to 80, and then 80 is joined onto the label.

                **Try this:** move the brackets to ("Gold: " + gold) + reward and predict the output before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Level " + 2 + 3);
                """,
                "What does this print?",
                ["Level 23", "Level 5", "Level 2 3", "An error: text and numbers can't be joined"],
                0,
                "Left to right: \"Level \" + 2 makes the text Level 2, and then 3 is joined on, giving Level 23."),
            new PredictQuestion(
                """
                Console.WriteLine(2 + 3 + " potions");
                """,
                "What does this print?",
                ["5 potions", "23 potions", "2 + 3 potions", "An error"],
                0,
                "Left to right: 2 + 3 has no text, so it adds up to 5. Then 5 + \" potions\" joins, giving 5 potions."),
            new PredictQuestion(
                """
                string first = "Ash";
                string second = "wood";
                Console.WriteLine(first + second);
                """,
                "What does this print?",
                ["Ashwood", "Ash wood", "first + second", "An error: strings can't be added"],
                0,
                "Both sides are strings, so + joins them. No space is added between the pieces."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.7.e1",
                Tier = ExerciseTier.Core,
                Title = "One line, not two",
                Prompt = "This program prints `Welcome, Ayla` with a Write and a WriteLine. Rewrite the printing as a single WriteLine that joins the text and the variable with `+`.",
                StarterCode = """
                    string hero = "Ayla";
                    Console.Write("Welcome, ");
                    Console.WriteLine(hero);
                    """,
                ExpectedOutput = "Welcome, Ayla",
                MustContain = ["+"],
                MustNotContain = ["Console.Write("],
                Hint = "Inside WriteLine's brackets: the string \"Welcome, \", then +, then the variable.",
                Solution = """
                    string hero = "Ayla";
                    Console.WriteLine("Welcome, " + hero);
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Gold in one line",
                Prompt = """
                    Write a program with an int variable `gold` holding 75, and print it with a label using one WriteLine and `+`:

                    ```text
                    Gold: 75
                    ```
                    """,
                ExpectedOutput = "Gold: 75",
                MustContain = ["+"],
                MustNotContain = ["75\"", "Console.Write("],
                Hint = "Join the label and the variable: \"Gold: \" + gold. The space goes inside the quotes.",
                Solution = """
                    int gold = 75;
                    Console.WriteLine("Gold: " + gold);
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A title",
                Prompt = """
                    Write a program with a string variable `heroName` holding `Bram`, and print his title by joining the variable and some text:

                    ```text
                    Bram the Bold
                    ```
                    """,
                ExpectedOutput = "Bram the Bold",
                MustContain = ["+"],
                MustNotContain = ["\"Bram the"],
                Hint = "The text you join on needs a space at the start: \" the Bold\".",
                Solution = """
                    string heroName = "Bram";
                    Console.WriteLine(heroName + " the Bold");
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Keep the greeting",
                Prompt = """
                    Write a program with a string variable `name` holding `Wren`. Make a second string variable, `greeting`, by joining `"Hail, "`, name and `"!"`. Then print greeting:

                    ```text
                    Hail, Wren!
                    ```
                    """,
                ExpectedOutput = "Hail, Wren!",
                MustContain = ["string greeting", "+"],
                MustNotContain = ["\"Hail, Wren"],
                Hint = "Joined text is a value, so it can go in a variable: string greeting = \"Hail, \" + name + \"!\";",
                Solution = """
                    string name = "Wren";
                    string greeting = "Hail, " + name + "!";
                    Console.WriteLine(greeting);
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Add, then join",
                Prompt = "This program should print the total of two amounts of gold, `Total gold: 35`, but it prints `Total gold: 2015`. Fix it so the numbers are added before they're joined.",
                StarterCode = """
                    int questGold = 20;
                    int lootGold = 15;
                    Console.WriteLine("Total gold: " + questGold + lootGold);
                    """,
                ExpectedOutput = "Total gold: 35",
                MustNotContain = ["35"],
                Hint = "The chain is worked out from left to right, so the label turns everything after it into text. What goes first?",
                Solution = """
                    int questGold = 20;
                    int lootGold = 15;
                    Console.WriteLine("Total gold: " + (questGold + lootGold));
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a status line",
                Prompt = """
                    Without looking back, write a program with variables for a hero's name (`Ayla`), health (80) and max health (120), and print her status line with one WriteLine, joining the pieces with `+`:

                    ```text
                    Ayla | Health 80/120
                    ```
                    """,
                ExpectedOutput = "Ayla | Health 80/120",
                MustContain = ["+"],
                MustNotContain = ["80/", "\"Ayla |", "Console.Write("],
                Hint = "Five pieces: the name, \" | Health \", the health, \"/\", and the max health.",
                Solution = """
                    string heroName = "Ayla";
                    int health = 80;
                    int maxHealth = 120;
                    Console.WriteLine(heroName + " | Health " + health + "/" + maxHealth);
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Level up message",
                Prompt = """
                    Write a program with variables for a hero's name (`Cole`) and level (4). Print where he is, add 1 to his level with an assignment, and print a message, joining the pieces with `+` each time:

                    ```text
                    Cole is level 4.
                    Cole reached level 5!
                    ```
                    """,
                ExpectedOutput = "Cole is level 4.\nCole reached level 5!",
                MustContain = ["level = level + 1", "+"],
                MustNotContain = ["level 4", "level 5"],
                Hint = "level = level + 1; changes the level between the two WriteLines. Each line joins the name, some text, the level and a last piece of text.",
                Solution = """
                    string heroName = "Cole";
                    int level = 4;
                    Console.WriteLine(heroName + " is level " + level + ".");
                    level = level + 1;
                    Console.WriteLine(heroName + " reached level " + level + "!");
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The shop receipt",
                Prompt = """
                    At the market, Ayla buys 3 healing potions at 12 gold each and 20 arrows at 2 gold each. Write a program that keeps the prices and counts in int variables, works out the costs, and prints this receipt, building each line with `+`:

                    ```text
                    Healing potion x3 = 36 gold
                    Arrows x20 = 40 gold
                    Total: 76 gold
                    ```
                    """,
                ExpectedOutput = "Healing potion x3 = 36 gold\nArrows x20 = 40 gold\nTotal: 76 gold",
                MustContain = ["+", "*"],
                MustNotContain = ["36", "40", "76", "x3", "x20 "],
                Hint = "Work out each cost in its own variable first, such as int potionCost = potionPrice * potionCount;. For the total, add the costs inside brackets before joining.",
                Solution = """
                    int potionPrice = 12;
                    int potionCount = 3;
                    int arrowPrice = 2;
                    int arrowCount = 20;
                    int potionCost = potionPrice * potionCount;
                    int arrowCost = arrowPrice * arrowCount;
                    Console.WriteLine("Healing potion x" + potionCount + " = " + potionCost + " gold");
                    Console.WriteLine("Arrows x" + arrowCount + " = " + arrowCost + " gold");
                    Console.WriteLine("Total: " + (potionCost + arrowCost) + " gold");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.7.d1",
                Prompt = "This program should print `Gold left: 30`, but it won't run. The compiler shows **CS0019**: `Operator '-' cannot be applied to operands of type 'string' and 'int'`. Fix it.",
                BrokenCode = """
                    int gold = 50;
                    int price = 20;
                    Console.WriteLine("Gold left: " + gold - price);
                    """,
                ExpectedOutput = "Gold left: 30",
                Hint = "The chain goes left to right, so \"Gold left: \" + gold is already text by the time the - arrives. Make the sum happen first.",
                Solution = """
                    int gold = 50;
                    int price = 20;
                    Console.WriteLine("Gold left: " + (gold - price));
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.7.d2",
                Prompt = "This program should print `Bram is level 3`, but it prints `Bramis level3`. Fix it.",
                BrokenCode = """
                    string heroName = "Bram";
                    int level = 3;
                    Console.WriteLine(heroName + "is level" + level);
                    """,
                ExpectedOutput = "Bram is level 3",
                Hint = "Joining adds nothing between the pieces. Where are the missing spaces, and whose quotes do they belong inside?",
                Solution = """
                    string heroName = "Bram";
                    int level = 3;
                    Console.WriteLine(heroName + " is level " + level);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is concatenation?",
                null,
                ["Joining pieces of text end to end", "Adding two numbers together", "Splitting text into pieces", "Printing text on two lines"],
                0,
                "Concatenation joins text: \"Gold: \" + gold makes one string from the label and the value."),
            new QuizQuestion(
                "What does this print?",
                "int arrows = 8;\nConsole.WriteLine(\"Arrows: \" + arrows);",
                ["Arrows: 8", "Arrows: arrows", "Arrows:8", "An error: a number can't be joined to text"],
                0,
                "One side is a string, so + joins, and arrows' value, 8, is turned into text and added to the end."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(\"Score: \" + 4 + 1);",
                ["Score: 41", "Score: 5", "Score: 4 1", "An error"],
                0,
                "Left to right: \"Score: \" + 4 makes text, so the 1 is joined on too. Brackets around 4 + 1 would give Score: 5."),
            new QuizQuestion(
                "When does + join instead of add?",
                null,
                ["When either side of it is a string", "Only when both sides are strings", "When the numbers are too big to add", "Never: + always adds"],
                0,
                "If there's a string on either side, + joins. With numbers on both sides, it adds."),
            new QuizQuestion(
                "How do you fix \"Gold: \" + gold - 5, which is error CS0019?",
                null,
                ["Put the sum in brackets: \"Gold: \" + (gold - 5)", "Put gold in quotes", "Change the - to a +", "Take the space out of \"Gold: \""],
                0,
                "Brackets make the take-away happen first, while both sides are still numbers. Then the answer is joined onto the label."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.7.c1", "What is concatenation?", "Joining pieces of text end to end, such as \"Gold: \" + gold."),
            new RecapCard("1.2.7.c2", "What does \"Total: \" + 2 + 3 give?", "Total: 23, because it's worked out left to right. \"Total: \" + (2 + 3) gives Total: 5."),
            new RecapCard("1.2.7.c3", "Does + put spaces between the pieces it joins?", "No. Put any spaces you need inside the quotes."),
            new RecapCard("1.2.7.c4", "Why is \"Gold: \" + gold - 5 error CS0019?", "The join happens first and makes text, and a number can't be taken away from text. Bracket the sum."),
        ],
    };

    private static LessonContent PuttingValuesInText() => new()
    {
        LessonId = "1.2.8",
        Concept = """
            Joining with + works, but a long sentence soon becomes a tangle of quotes and plus signs. There's a neater way: write the whole sentence as one string, and put the values straight into it.

            That's **string interpolation**: a `$` just before the opening quote, and each value in curly brackets, `{ }`, at the place in the text where it belongs.

            Think of a form with blanks to fill in: "Dear ____, you owe ____ gold." The $ string is the form, and each `{ }` is a blank that C# fills in with a value.

            **The smallest example:**

            ```
            int gold = 75;
            Console.WriteLine($"Gold: {gold}");
            ```

            ```text
            Gold: 75
            ```

            Piece by piece:

            - `$` goes straight before the opening quote, with no space. It tells C# to look for curly brackets inside this string.
            - `Gold: ` is ordinary text, printed as it is, space included.
            - `{gold}` is a hole. C# works out what's inside it, here the variable gold, and puts the value there as text.

            **Several values, and sums.** A string can have as many holes as you need, and a hole can hold any expression, including a sum:

            ```
            string heroName = "Ayla";
            int health = 80;
            int maxHealth = 120;
            Console.WriteLine($"{heroName} has {health} of {maxHealth} health, {maxHealth - health} short of full.");
            ```

            ```text
            Ayla has 80 of 120 health, 40 short of full.
            ```

            Compare it with the + version, `heroName + " has " + health + " of " + maxHealth + ...`. The $ version reads like the sentence it prints, which is why most C# written today uses it.

            **The rules:**

            1. The $ comes right before the opening quote: `$"...`.
            2. Each value goes in `{ }`, written just as you'd write it anywhere else, without quotes.
            3. Everything outside the curly brackets is ordinary text, spaces included.
            4. The whole thing is still a string, so it can go in a string variable: `string status = $"{heroName}: {health}";`.

            **Common mistakes:**

            - Forgetting the $. `"Gold: {gold}"` is an ordinary string, so it prints `Gold: {gold}`, curly brackets and all. No error tells you: you only see it in the output.
            - A misspelt name inside the curly brackets: **CS0103**, as anywhere else.
            - A space between the $ and the quote. The $ has to touch the quote, or C# doesn't treat the string as interpolated, and the compiler stops with errors.
            """,
        UnderTheHood = """
            An interpolated string isn't fixed text: it's built afresh each time its line runs. The compiler turns it into code that takes the text parts as they are, turns each value into text, and joins everything in order. The result is the same string you'd get by joining with +, so use whichever reads better, which is nearly always $.

            Because the holes are worked out when the line runs, they use each variable's value at that moment:

            ```
            int gold = 10;
            string before = $"Gold: {gold}";
            gold = 99;
            Console.WriteLine(before);
            Console.WriteLine($"Gold: {gold}");
            ```

            ```text
            Gold: 10
            Gold: 99
            ```

            `before` was built while gold was 10. After that it's an ordinary string, so changing gold doesn't change it.

            The $ form arrived in C# 6, in 2015. Older code often builds text with +, which is why it's worth knowing both.
            """,
        Examples =
        [
            new WorkedExample(
                "A value in text",
                """
                int gold = 75;
                Console.WriteLine($"Gold: {gold}");
                """,
                """
                This prints `Gold: 75`.

                The $ before the quote makes this an interpolated string. The text `Gold: ` is printed as it is, and `{gold}` is replaced by gold's value.

                **Try this:** take the $ away and run it. The curly brackets and the name are printed as they are.
                """),
            new WorkedExample(
                "A sentence with several holes",
                """
                string heroName = "Ayla";
                string enemy = "wolf";
                int damage = 12;
                Console.WriteLine($"{heroName} hits the {enemy} for {damage} damage.");
                """,
                """
                This prints `Ayla hits the wolf for 12 damage.`

                It's the sentence from lesson 1.2.7, but as one string with three holes instead of six pieces joined with +. The spaces sit naturally in the text around the holes.

                **Try this:** add a fourth variable, weapon, holding "bow", and change the sentence to say `with her bow`.
                """),
            new WorkedExample(
                "Maths in a hole",
                """
                int potionPrice = 12;
                int potionCount = 4;
                Console.WriteLine($"{potionCount} potions cost {potionPrice * potionCount} gold.");
                """,
                """
                This prints `4 potions cost 48 gold.`

                The second hole holds a sum. C# works it out, 12 * 4 is 48, and puts the answer in the text. Any expression can go in a hole.

                **Try this:** add the words `That leaves you {100 - potionPrice * potionCount} gold.` to the end of the string, inside the quotes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 3;
                Console.WriteLine("Level {level}");
                """,
                "What does this print?",
                ["Level {level}", "Level 3", "Level level", "An error: level isn't used"],
                0,
                "There's no $ before the quote, so it's an ordinary string, printed exactly as it is, curly brackets and all."),
            new PredictQuestion(
                """
                int a = 4;
                int b = 5;
                Console.WriteLine($"{a} + {b} = {a + b}");
                """,
                "What does this print?",
                ["4 + 5 = 9", "{a} + {b} = {a + b}", "4 + 5 = 45", "9 = 9"],
                0,
                "The + signs outside the holes are just text. Each hole is worked out: a is 4, b is 5 and a + b is 9."),
            new PredictQuestion(
                """
                string hero = "Bram";
                Console.WriteLine($"Hero: {hero}!");
                """,
                "What does this print?",
                ["Hero: Bram!", "Hero: {hero}!", "Hero: hero!", "$Hero: Bram!"],
                0,
                "The $ isn't printed: it marks the string as interpolated. The hole is replaced by hero's value."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.8.e1",
                Tier = ExerciseTier.Core,
                Title = "From + to $",
                Prompt = "This program joins a label and a number with +. Rewrite the WriteLine to use an interpolated string instead, with no + at all, so it still prints `Gold: 75`.",
                StarterCode = """
                    int gold = 75;
                    Console.WriteLine("Gold: " + gold);
                    """,
                ExpectedOutput = "Gold: 75",
                MustContain = ["$\""],
                MustNotContain = ["+"],
                Hint = "Put a $ before the opening quote and the variable in curly brackets inside the string: $\"Gold: {gold}\".",
                Solution = """
                    int gold = 75;
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Name and level",
                Prompt = """
                    Write a program with a string variable `heroName` holding `Ayla` and an int variable `level` holding 4. Print this with one interpolated string:

                    ```text
                    Ayla is level 4.
                    ```
                    """,
                ExpectedOutput = "Ayla is level 4.",
                MustContain = ["$\""],
                MustNotContain = ["+", "\"Ayla is", "level 4"],
                Hint = "Two holes: one for heroName and one for level, with the rest of the sentence as text around them.",
                Solution = """
                    string heroName = "Ayla";
                    int level = 4;
                    Console.WriteLine($"{heroName} is level {level}.");
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Price in a hole",
                Prompt = """
                    Write a program with int variables `potionPrice` (12) and `potionCount` (4). Print this, working out the cost with a sum inside a hole:

                    ```text
                    4 potions cost 48 gold.
                    ```
                    """,
                ExpectedOutput = "4 potions cost 48 gold.",
                MustContain = ["$\"", "*"],
                MustNotContain = ["48", "+"],
                Hint = "A hole can hold any expression: {potionPrice * potionCount}.",
                Solution = """
                    int potionPrice = 12;
                    int potionCount = 4;
                    Console.WriteLine($"{potionCount} potions cost {potionPrice * potionCount} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Keep it in a variable",
                Prompt = """
                    Write a program with variables for a companion's name (`Wren`), health (64) and max health (80). Build a string variable called `status` with an interpolated string, then print status:

                    ```text
                    Wren: 64/80
                    ```
                    """,
                ExpectedOutput = "Wren: 64/80",
                MustContain = ["string status", "$\""],
                MustNotContain = ["\"Wren:", "64/", "+"],
                Hint = "An interpolated string is a string, so it can be stored: string status = $\"...\"; with three holes.",
                Solution = """
                    string companionName = "Wren";
                    int health = 64;
                    int maxHealth = 80;
                    string status = $"{companionName}: {health}/{maxHealth}";
                    Console.WriteLine(status);
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the axe bites",
                Prompt = """
                    Without looking back, write a program with variables for the weapon (`axe`), the enemy (`bandit`), the hero's Might (20) and the weapon's bonus (14). Print this with one interpolated string, working out the damage as Might plus the bonus inside a hole:

                    ```text
                    Your axe bites the bandit for 34 damage.
                    ```
                    """,
                ExpectedOutput = "Your axe bites the bandit for 34 damage.",
                MustContain = ["$\""],
                MustNotContain = ["34", "\" +", "+ \""],
                Hint = "Three holes: the weapon, the enemy, and {might + bonus}. A + inside a hole is ordinary maths.",
                Solution = """
                    string weapon = "axe";
                    string enemy = "bandit";
                    int might = 20;
                    int bonus = 14;
                    Console.WriteLine($"Your {weapon} bites the {enemy} for {might + bonus} damage.");
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Finish the card",
                Prompt = """
                    This program starts a character card with an interpolated string. Add two more lines in the same style, so it prints:

                    ```text
                    Name: Cole
                    Level: 5
                    Gold: 120
                    ```
                    """,
                StarterCode = """
                    string heroName = "Cole";
                    int level = 5;
                    int gold = 120;
                    Console.WriteLine($"Name: {heroName}");
                    """,
                ExpectedOutput = "Name: Cole\nLevel: 5\nGold: 120",
                MustContain = ["{level}", "{gold}"],
                MustNotContain = ["+"],
                Hint = "Copy the shape of the first WriteLine: a $, a label, and the variable in curly brackets.",
                Solution = """
                    string heroName = "Cole";
                    int level = 5;
                    int gold = 120;
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"Level: {level}");
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "XP to go",
                Prompt = """
                    Bram has 98 XP and needs 165 for the next level. Write a program with int variables `xp` and `xpNeeded`, and print this with one interpolated string, working out the last number in a hole:

                    ```text
                    XP: 98/165 (67 to go)
                    ```
                    """,
                ExpectedOutput = "XP: 98/165 (67 to go)",
                MustContain = ["$\"", "-"],
                MustNotContain = ["67", "+"],
                Hint = "The brackets around \"67 to go\" are just text. The hole inside them is {xpNeeded - xp}.",
                Solution = """
                    int xp = 98;
                    int xpNeeded = 165;
                    Console.WriteLine($"XP: {xp}/{xpNeeded} ({xpNeeded - xp} to go)");
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A combat round",
                Prompt = """
                    Write one round of a fight. Ayla has 120 of 120 health and 40 Focus; the wolf has 40 of 40 health. Her shot costs 10 Focus and does 26 damage, then the wolf bites back for 9. Keep every number in a variable, change them with assignments, and print each line with an interpolated string:

                    ```text
                    Ayla  HP 120/120  Focus 40
                    Ayla shoots the wolf for 26 damage.
                    Wolf  HP 14/40
                    The wolf bites back for 9 damage.
                    Ayla  HP 111/120  Focus 30
                    ```

                    There are two spaces before `HP` and before `Focus`.
                    """,
                ExpectedOutput = "Ayla  HP 120/120  Focus 40\nAyla shoots the wolf for 26 damage.\nWolf  HP 14/40\nThe wolf bites back for 9 damage.\nAyla  HP 111/120  Focus 30",
                MustContain = ["$\""],
                MustNotContain = ["111", "14/", "30", "+"],
                Hint = "Print the first line, then change focus and the wolf's health before the next two lines, and Ayla's health before the last two.",
                Solution = """
                    int health = 120;
                    int maxHealth = 120;
                    int focus = 40;
                    int wolfHealth = 40;
                    int wolfMaxHealth = 40;
                    int shotCost = 10;
                    int shotDamage = 26;
                    int bite = 9;
                    Console.WriteLine($"Ayla  HP {health}/{maxHealth}  Focus {focus}");
                    focus = focus - shotCost;
                    wolfHealth = wolfHealth - shotDamage;
                    Console.WriteLine($"Ayla shoots the wolf for {shotDamage} damage.");
                    Console.WriteLine($"Wolf  HP {wolfHealth}/{wolfMaxHealth}");
                    health = health - bite;
                    Console.WriteLine($"The wolf bites back for {bite} damage.");
                    Console.WriteLine($"Ayla  HP {health}/{maxHealth}  Focus {focus}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.8.d1",
                Prompt = "This program should print `Gold: 50`, but it prints `Gold: {gold}`. Fix it.",
                BrokenCode = """
                    int gold = 50;
                    Console.WriteLine("Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 50",
                Hint = "Curly brackets only become holes in an interpolated string. What marks a string as interpolated?",
                Solution = """
                    int gold = 50;
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.8.d2",
                Prompt = "This program should print `Health: 90`, but it won't run. The compiler shows **CS0103**: `The name 'helth' does not exist in the current context`. Fix it.",
                BrokenCode = """
                    int health = 90;
                    Console.WriteLine($"Health: {helth}");
                    """,
                ExpectedOutput = "Health: 90",
                Hint = "A hole uses a variable by its name, so the name has to match the declaration exactly.",
                Solution = """
                    int health = 90;
                    Console.WriteLine($"Health: {health}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is string interpolation?",
                null,
                ["Putting values inside text, with $ before the quotes and each value in { }", "Joining pieces of text with +", "Printing text across several lines", "Turning text into a number"],
                0,
                "An interpolated string like $\"Gold: {gold}\" has holes in curly brackets that C# fills with values."),
            new QuizQuestion(
                "What does this print?",
                "string pet = \"Ember\";\nConsole.WriteLine($\"Your fox is called {pet}.\");",
                ["Your fox is called Ember.", "Your fox is called {pet}.", "Your fox is called pet.", "$Your fox is called Ember."],
                0,
                "The $ marks the string as interpolated, and the hole {pet} is replaced with the variable's value."),
            new QuizQuestion(
                "What does this print?",
                "int arrows = 6;\nConsole.WriteLine($\"{arrows * 2} arrows\");",
                ["12 arrows", "{arrows * 2} arrows", "6 * 2 arrows", "62 arrows"],
                0,
                "A hole can hold any expression. arrows * 2 is worked out, and the answer, 12, goes in the text."),
            new QuizQuestion(
                "This prints Gold: {gold}. What's wrong?",
                "int gold = 5;\nConsole.WriteLine(\"Gold: {gold}\");",
                ["The $ is missing before the opening quote", "gold needs quotes inside the curly brackets", "The curly brackets should be round brackets", "WriteLine can't print variables"],
                0,
                "Without the $, it's an ordinary string, so the curly brackets are printed as they are."),
            new QuizQuestion(
                "Where does the $ go?",
                null,
                ["Straight before the opening quote, like $\"...\"", "After the closing quote", "Inside the curly brackets", "At the start of the line, before Console"],
                0,
                "The $ must touch the opening quote. It tells C# to treat the curly brackets in that string as holes."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.8.c1", "What is string interpolation?", "Putting values into text by writing $ before the quotes and each value in { }, like $\"Gold: {gold}\"."),
            new RecapCard("1.2.8.c2", "What happens if you forget the $?", "The string is ordinary text, so the curly brackets and the name inside them are printed as they are."),
            new RecapCard("1.2.8.c3", "Can a { } hole hold a sum?", "Yes. Any expression works, such as $\"Cost: {price * count}\"."),
        ],
    };

    private static LessonContent Shortcuts() => new()
    {
        LessonId = "1.2.9",
        Concept = """
            Changing a variable by an amount happens all the time in games: health down, gold up, one more wolf defeated. You can already write `gold = gold + 10;`, but because it's so common, C# has shortcuts for it.

            **Compound assignment** is a shortcut that changes a variable using its own value. It's an operator and an = written together:

            - `gold += 10;` is short for `gold = gold + 10;`
            - `health -= 15;` is short for `health = health - 15;`
            - `damage *= 2;` is short for `damage = damage * 2;`
            - `share /= 2;` is short for `share = share / 2;`

            Read `gold += 10;` as "add 10 to gold".

            **Even shorter for 1.** Adding 1 to a variable is called an **increment**, and the ++ operator does it: `level++;` adds 1 to level. Taking 1 away is a **decrement**, and the -- operator does that: `potions--;` takes 1 from potions. Think of the two buttons on a tally counter, one to count up and one to count down.

            **A program with both kinds:**

            ```
            int gold = 50;
            gold += 25;
            gold -= 10;
            Console.WriteLine($"Gold: {gold}");
            int level = 1;
            level++;
            Console.WriteLine($"Level: {level}");
            ```

            ```text
            Gold: 65
            Level: 2
            ```

            `gold += 25;` reads gold (50), adds 25 and stores 75. `gold -= 10;` takes 10 from that, leaving 65. `level++;` adds 1 to level, making 2.

            **The rules:**

            1. The variable must already have a value, because the shortcut reads it first.
            2. The operator comes before the =, with no space between them: `+=`, never `=+`.
            3. `+=` works on strings too, joining text onto the end: `loot += " and a map";`.
            4. Put ++ and -- on a line of their own, like `level++;`. They can go inside bigger expressions, but that's harder to read, as Under the hood shows.

            **Common mistakes:**

            - `gold =+ 10;`, with the two symbols swapped. It isn't an error: C# reads it as `gold = +10;`, "gold becomes plus 10", so gold is quietly set to 10. `=-` does the same with a negative number. Check the order: the operator first, then the =.
            - `level + 1;` on a line of its own works out a sum and throws the answer away, which is error **CS0201**. You meant `level++;` or `level += 1;`.
            - ++ on a string, such as `heroName++;`, is error **CS0023** (`Operator '++' cannot be applied to operand of type 'string'`). There's no "one more" of a name.
            """,
        UnderTheHood = """
            `gold += 10;` does exactly what `gold = gold + 10;` does. The shortcut isn't faster; it's just shorter, and it says what you mean: add to gold.

            ++ and -- have a twist when they're used inside a bigger expression. Written after the name, `level++` gives back the old value and then adds 1. Written before it, `++level` adds 1 first and gives back the new value:

            ```
            int level = 1;
            Console.WriteLine(level++);
            Console.WriteLine(level);
            Console.WriteLine(++level);
            ```

            ```text
            1
            2
            3
            ```

            On a line of their own, `level++;` and `++level;` do exactly the same thing. That's how most C# code uses them, and how this course will: one change per line, so nobody has to remember the twist.

            The language C++ takes its name from this operator: it was meant as the next step after a language called C.
            """,
        Examples =
        [
            new WorkedExample(
                "Add to it",
                """
                int gold = 50;
                gold += 25;
                Console.WriteLine($"Gold: {gold}");
                """,
                """
                This prints `Gold: 75`.

                `gold += 25;` is the same as `gold = gold + 25;`: read gold, add 25, store the answer back in gold. The shortcut names gold once instead of twice.

                **Try this:** change `+=` to `-=` and predict the output before you run it.
                """),
            new WorkedExample(
                "Counting up and down",
                """
                int wolvesDefeated = 0;
                wolvesDefeated++;
                wolvesDefeated++;
                Console.WriteLine($"Wolves defeated: {wolvesDefeated}");
                int potions = 3;
                potions--;
                Console.WriteLine($"Potions left: {potions}");
                """,
                """
                This prints `Wolves defeated: 2` and `Potions left: 2`.

                wolvesDefeated starts at 0, and each `++` adds 1. potions starts at 3, and `--` takes 1 away. Counting things that happen one at a time is what ++ and -- are for.

                **Try this:** add a third `wolvesDefeated++;` before the first WriteLine.
                """),
            new WorkedExample(
                "A trip to market",
                """
                int gold = 40;
                gold += 30;   // sold a wolf pelt
                gold -= 25;   // bought a shield
                Console.WriteLine($"Gold: {gold}");
                int damage = 9;
                damage *= 2;  // a critical hit
                Console.WriteLine($"Critical damage: {damage}");
                string loot = "You found a dagger";
                loot += " and a map.";
                Console.WriteLine(loot);
                """,
                """
                This prints `Gold: 45`, `Critical damage: 18` and `You found a dagger and a map.`

                Each shortcut changes its variable using the variable's own value: 40 + 30 - 25 is 45, and 9 * 2 is 18. The last one uses `+=` on a string, which joins text onto the end. The comments say why each change happens.

                **Try this:** after the shield, buy a 5-gold torch with one more `-=`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int a = 5;
                a += 3;
                a *= 2;
                Console.WriteLine(a);
                """,
                "What does this print?",
                ["16", "11", "13", "10"],
                0,
                "Each line uses a's current value: 5 + 3 is 8, then 8 * 2 is 16."),
            new PredictQuestion(
                """
                int potions = 3;
                potions--;
                potions--;
                Console.WriteLine(potions);
                """,
                "What does this print?",
                ["1", "3", "2", "5"],
                0,
                "Each -- takes 1 away: 3 becomes 2, then 1."),
            new PredictQuestion(
                """
                int gold = 50;
                gold =+ 5;
                Console.WriteLine(gold);
                """,
                "What does this print?",
                ["5", "55", "45", "Nothing: it's an error"],
                0,
                "=+ isn't a shortcut. It's = followed by +5, so gold is set to 5. To add, write +=."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Use the shortcut",
                Prompt = "This program adds 25 to gold the long way. Change the second line to use `+=`, so it still prints `Gold: 75`.",
                StarterCode = """
                    int gold = 50;
                    gold = gold + 25;
                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 75",
                MustContain = ["+="],
                MustNotContain = ["gold = gold"],
                Hint = "gold = gold + 25; and gold += 25; do the same thing.",
                Solution = """
                    int gold = 50;
                    gold += 25;
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Take a hit",
                Prompt = """
                    Write a program with an int variable `health` holding 100. Take 35 damage with `-=`, then print:

                    ```text
                    Health: 65
                    ```
                    """,
                ExpectedOutput = "Health: 65",
                MustContain = ["-="],
                MustNotContain = ["65"],
                Hint = "health -= 35; takes 35 away from health.",
                Solution = """
                    int health = 100;
                    health -= 35;
                    Console.WriteLine($"Health: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the wolves",
                Prompt = """
                    Write a program with an int variable `wolvesDefeated` that starts at 0. Add 1 to it three times with `++`, then print:

                    ```text
                    Wolves defeated: 3
                    ```
                    """,
                ExpectedOutput = "Wolves defeated: 3",
                MustContain = ["++"],
                MustNotContain = ["= 3", "+= 3", "{3}"],
                Hint = "wolvesDefeated++; on a line of its own adds 1. Write it three times.",
                Solution = """
                    int wolvesDefeated = 0;
                    wolvesDefeated++;
                    wolvesDefeated++;
                    wolvesDefeated++;
                    Console.WriteLine($"Wolves defeated: {wolvesDefeated}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Drink a potion",
                Prompt = """
                    Write a program with an int variable `potions` holding 5. Drink one, taking 1 away with `--`, then print:

                    ```text
                    Potions left: 4
                    ```
                    """,
                ExpectedOutput = "Potions left: 4",
                MustContain = ["--"],
                MustNotContain = ["= 4", "{4}"],
                Hint = "potions--; on a line of its own takes 1 away.",
                Solution = """
                    int potions = 5;
                    potions--;
                    Console.WriteLine($"Potions left: {potions}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a day of gold",
                Prompt = """
                    Without looking back, write a program where Ayla starts with 30 gold, earns 45 from a quest, buys a 25-gold sword, pays 1 gold for a night at the inn, and sells wolf pelts for 12. Change one gold variable with `+=` and `-=`, and print it after each step:

                    ```text
                    Gold: 30
                    After the quest: 75
                    After buying a sword: 50
                    After a night at the inn: 49
                    After selling pelts: 61
                    ```
                    """,
                ExpectedOutput = "Gold: 30\nAfter the quest: 75\nAfter buying a sword: 50\nAfter a night at the inn: 49\nAfter selling pelts: 61",
                MustContain = ["+=", "-="],
                MustNotContain = ["75", "50", "49", "61"],
                Hint = "One change, then one WriteLine, four times over. Money in is +=, money out is -=.",
                Solution = """
                    int gold = 30;
                    Console.WriteLine($"Gold: {gold}");
                    gold += 45;
                    Console.WriteLine($"After the quest: {gold}");
                    gold -= 25;
                    Console.WriteLine($"After buying a sword: {gold}");
                    gold -= 1;
                    Console.WriteLine($"After a night at the inn: {gold}");
                    gold += 12;
                    Console.WriteLine($"After selling pelts: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Double it",
                Prompt = "This program doubles a hit for a critical strike the long way. Change the second line to use `*=`, so it still prints `Critical hit! Damage: 28`.",
                StarterCode = """
                    int damage = 14;
                    damage = damage * 2;
                    Console.WriteLine($"Critical hit! Damage: {damage}");
                    """,
                ExpectedOutput = "Critical hit! Damage: 28",
                MustContain = ["*="],
                MustNotContain = ["damage = damage"],
                Hint = "*= works like += and -=, but multiplies.",
                Solution = """
                    int damage = 14;
                    damage *= 2;
                    Console.WriteLine($"Critical hit! Damage: {damage}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Build the loot list",
                Prompt = """
                    Write a program with a string variable `loot` that starts as `You found:`. Add three pieces to it, one at a time with `+=`: ` a dagger`, `, 12 gold` and ` and a map.`. Then print it:

                    ```text
                    You found: a dagger, 12 gold and a map.
                    ```
                    """,
                ExpectedOutput = "You found: a dagger, 12 gold and a map.",
                MustContain = ["loot +="],
                MustNotContain = ["\"You found: a", "\" +"],
                Hint = "On a string, += joins text onto the end. Each piece starts with its own space or comma.",
                Solution = """
                    string loot = "You found:";
                    loot += " a dagger";
                    loot += ", 12 gold";
                    loot += " and a map.";
                    Console.WriteLine(loot);
                    """,
            },
            new Exercise
            {
                Id = "1.2.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Level up",
                Prompt = """
                    A level-up gives one more level, 14 more health and 2 more Might, and uses up 165 XP. Write a program with int variables `level` (1), `health` (54), `might` (10) and `xp` (180). Print the hero's line, print `LEVEL UP!`, change all four variables with `++`, `+=` and `-=`, and print the line again:

                    ```text
                    Level 1 | Health 54 | Might 10 | XP 180
                    LEVEL UP!
                    Level 2 | Health 68 | Might 12 | XP 15
                    ```
                    """,
                ExpectedOutput = "Level 1 | Health 54 | Might 10 | XP 180\nLEVEL UP!\nLevel 2 | Health 68 | Might 12 | XP 15",
                MustContain = ["++", "+=", "-="],
                MustNotContain = ["68", "15", "Might 12"],
                Hint = "Four changes between the prints: level++; then health += 14; then might += 2; then xp -= 165;. Both hero lines are the same interpolated string.",
                Solution = """
                    int level = 1;
                    int health = 54;
                    int might = 10;
                    int xp = 180;
                    Console.WriteLine($"Level {level} | Health {health} | Might {might} | XP {xp}");
                    Console.WriteLine("LEVEL UP!");
                    level++;
                    health += 14;
                    might += 2;
                    xp -= 165;
                    Console.WriteLine($"Level {level} | Health {health} | Might {might} | XP {xp}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.9.d1",
                Prompt = "Ayla has 50 gold and finds 10 more. This program should print `Gold: 60`, but it prints `Gold: 10`. Fix it.",
                BrokenCode = """
                    int gold = 50;
                    gold =+ 10;
                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 60",
                Hint = "Look closely at the order of the two symbols on the second line. Which comes first in a compound assignment?",
                Solution = """
                    int gold = 50;
                    gold += 10;
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.9.d2",
                Prompt = "This program should print `Level: 5`, but it won't run. The compiler shows **CS0201**: `Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement`. Fix it.",
                BrokenCode = """
                    int level = 4;
                    level + 1;
                    Console.WriteLine($"Level: {level}");
                    """,
                ExpectedOutput = "Level: 5",
                Hint = "level + 1 works out a number but doesn't store it anywhere. Which operator adds 1 to the variable itself?",
                Solution = """
                    int level = 4;
                    level++;
                    Console.WriteLine($"Level: {level}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is gold += 10; short for?",
                null,
                ["gold = gold + 10;", "gold = 10;", "gold + 10;", "int gold = gold + 10;"],
                0,
                "+= adds the value on the right to the variable on the left and stores the answer back in it."),
            new QuizQuestion(
                "What does increment mean?",
                null,
                ["To add 1 to a variable", "To take 1 away from a variable", "To double a variable", "To print a variable"],
                0,
                "An increment adds 1, which is what ++ does. A decrement takes 1 away, with --."),
            new QuizQuestion(
                "What does this print?",
                "int arrows = 10;\narrows -= 3;\narrows--;\nConsole.WriteLine(arrows);",
                ["6", "7", "9", "13"],
                0,
                "10 - 3 is 7, and -- takes 1 more away, leaving 6."),
            new QuizQuestion(
                "What is a compound assignment?",
                null,
                ["A shortcut that changes a variable using its own value, such as gold += 10", "Declaring two variables at once", "Joining two strings with +", "Giving a variable its first value"],
                0,
                "+=, -=, *= and /= are compound assignments: an operator and an = together."),
            new QuizQuestion(
                "Why does this print 5 instead of 55?",
                "int gold = 50;\ngold =+ 5;\nConsole.WriteLine(gold);",
                ["=+ means = followed by +5, so gold is set to 5. To add, write +=", "=+ only works on strings", "The + joins 5 to gold as text", "50 + 5 is too big for an int"],
                0,
                "The symbols are the wrong way round. The operator comes first in a compound assignment: +=."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.9.c1", "What do +=, -=, *= and /= do?", "They change a variable using its own value: gold += 10 is short for gold = gold + 10."),
            new RecapCard("1.2.9.c2", "What do ++ and -- do?", "++ adds 1 to a variable, an increment. -- takes 1 away, a decrement."),
            new RecapCard("1.2.9.c3", "What's wrong with gold =+ 10;?", "The symbols are swapped. It means gold = +10, so gold becomes 10. Write gold += 10;."),
        ],
    };

    private static LessonContent ProjectCharacterSheet() => new()
    {
        LessonId = "1.2.10",
        Concept = """
            Time to put the whole unit to work. You'll build a character sheet: the page in a role-playing game that says who your hero is, what they're good at and what they own. Then you'll send the hero on a short adventure and show what changed.

            There's nothing new to learn here. Everything you need comes from this unit and the one before: text and numbers, maths, variables, changing them, good names, $ strings and the shortcuts.

            **What it prints when it's finished:**

            ```text
            ==== CHARACTER SHEET ====
            Name: Ayla
            Human Ranger, level 3
            -------------------------
            Might 12  Finesse 16  Lore 9
            Will 10  Vigour 11
            -------------------------
            Health: 192/192
            Attack: 28
            Gold: 45
            XP: 210/330 (120 to go)
            =========================
            Ayla clears the wolf den, taking 37 damage.
            Health: 155/192
            Reward: 30 gold and 120 XP.
            Gold: 75
            XP: 330/330 (0 to go)
            LEVEL UP! Ayla is now level 4.
            Health: 206/206
            XP: 0/363 (363 to go)
            Ayla rests at the inn for 1 gold.
            Ayla | Level 4 | HP 206/206 | Gold 74 | XP 0/363
            ```

            **The numbers, from Emberfall's design:**

            - Max health is 40, plus 14 for each level, plus 10 for each point of Vigour.
            - Attack is Might plus Finesse.
            - A level-up adds 1 level and 14 max health, heals the hero fully, uses up the XP that level needed, and makes the next level need 33 more XP than this one did.
            - A night at the inn costs 1 gold, at every level.

            **The plan:**

            1. Who the hero is: name, race, class and level, and the top of the sheet.
            2. The five stats: Might, Finesse, Lore, Will and Vigour.
            3. Health and attack, worked out from the stats.
            4. Gold and experience, with how much XP is left to the next level.
            5. The fight: the wolf den does 37 damage.
            6. The reward: 30 gold and 120 XP.
            7. The level-up.
            8. A night at the inn, and a one-line status strip to finish.

            Each step is one exercise below, and each starts from the code you finished in the step before. Keep every number in a variable with a clear name, and let C# do the maths.
            """,
        UnderTheHood = """
            Nobody writes a program like this from top to bottom in one go. Programmers build it in small steps, and run it after every one.

            1. Start with the smallest piece that prints something: here, the top of the sheet. Run it.
            2. Add one section at a time. After each one, run the program and compare its output with what you expect, line by line.
            3. Work out the numbers you expect by hand first. The sheet should show 192 health, because 40 + 3 × 14 + 11 × 10 is 40 + 42 + 110, which is 192. If the program disagrees, there's a mistake, and it's in the part you just added.
            4. Start each section with a comment saying what it is, and declare its variables at its top, so the program reads in the same order as the sheet.
            5. When something goes wrong, it's almost always in the last thing you changed. Small steps keep that last thing small.

            That's why the exercises below are the steps of the build, and why each one starts from the last one's finished code.
            """,
        Examples =
        [
            new WorkedExample(
                "A bestiary card",
                """
                // Who it is
                string monsterName = "Grey Fang";
                string family = "Beast";
                int level = 2;

                // Worked out from its level
                int maxHealth = 30 + level * 10;
                int bite = 4 + level * 2;

                Console.WriteLine("==== BESTIARY ====");
                Console.WriteLine($"{monsterName}, a level {level} {family}");
                Console.WriteLine($"Health: {maxHealth}");
                Console.WriteLine($"Bite: {bite}");
                """,
                """
                This prints a card for a monster: `==== BESTIARY ====`, `Grey Fang, a level 2 Beast`, `Health: 50` and `Bite: 8`.

                It has the same shape as the character sheet, but smaller. Sections start with a comment and declare their variables first. The numbers that depend on the level are worked out from it, so changing one line changes the whole card.

                **Try this:** make Grey Fang level 5, and check both numbers by hand before you run it.
                """),
            new WorkedExample(
                "A companion's day",
                """
                string companion = "Wren";
                int loyalty = 10;
                int gold = 20;
                Console.WriteLine($"{companion}: loyalty {loyalty}, gold {gold}");

                // You share your loot
                gold += 15;
                loyalty += 5;
                Console.WriteLine($"{companion}: loyalty {loyalty}, gold {gold}");

                // A long day on the road
                loyalty--;
                Console.WriteLine($"{companion}: loyalty {loyalty}, gold {gold}");
                """,
                """
                This prints Wren's loyalty and gold three times: `10` and `20`, then `15` and `35`, then `14` and `35`.

                Like the adventure part of the sheet, it prints a starting state, changes some variables with shortcuts, and prints again. The same WriteLine shows different numbers each time, because the variables have changed in between.

                **Try this:** add an event of your own, such as a gift that costs you 5 gold and earns 3 loyalty.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 3;
                int vigour = 11;
                int maxHealth = 40 + level * 14 + vigour * 10;
                Console.WriteLine(maxHealth);
                """,
                "What does this print?",
                ["192", "712", "6130", "40 + level * 14 + vigour * 10"],
                0,
                "The multiplies go first: 3 * 14 is 42 and 11 * 10 is 110. Then 40 + 42 + 110 is 192."),
            new PredictQuestion(
                """
                int level = 3;
                int xp = 330;
                int xpForNextLevel = 330;
                level++;
                xp -= xpForNextLevel;
                xpForNextLevel += 33;
                Console.WriteLine($"Level {level}, XP {xp}/{xpForNextLevel}");
                """,
                "What does this print?",
                ["Level 4, XP 0/363", "Level 3, XP 330/330", "Level 4, XP 0/330", "Level 4, XP 330/363"],
                0,
                "level goes up by 1, xp loses the 330 it needed, and the next level needs 33 more, so 363."),
            new PredictQuestion(
                """
                int health = 192;
                int maxHealth = 192;
                health -= 37;
                maxHealth += 14;
                Console.WriteLine($"Health: {health}/{maxHealth}");
                """,
                "What does this print?",
                ["Health: 155/206", "Health: 206/206", "Health: 155/192", "Health: 169/206"],
                0,
                "Each variable changes on its own: health loses 37, and maxHealth gains 14. Raising maxHealth doesn't heal the hero."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: who the hero is",
                Prompt = """
                    Without looking back at the lessons, start the project. Make variables for the hero's name (`Ayla`), race (`Human`), class (`Ranger`) and level (3). Call them `heroName`, `race`, `heroClass` and `level`, and print the top of the sheet with $ strings:

                    ```text
                    ==== CHARACTER SHEET ====
                    Name: Ayla
                    Human Ranger, level 3
                    ```

                    The top line has four equals signs on each side.
                    """,
                ExpectedOutput = "==== CHARACTER SHEET ====\nName: Ayla\nHuman Ranger, level 3",
                MustContain = ["string heroName", "string race", "string heroClass", "int level", "$\""],
                MustNotContain = ["\"Name: Ayla", "Human Ranger", "level 3"],
                Hint = "Three string variables and one int, then three WriteLines. The last one has three holes: race, class and level.",
                Solution = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the stats",
                Prompt = """
                    Add the five stats underneath, as int variables: Might 12, Finesse 16, Lore 9, Will 10 and Vigour 11. Name them `might`, `finesse`, `lore`, `will` and `vigour`, and add these lines to the end of the output. The dashed line is 25 dashes, and there are two spaces between stats.

                    ```text
                    -------------------------
                    Might 12  Finesse 16  Lore 9
                    Will 10  Vigour 11
                    ```
                    """,
                StarterCode = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");
                    """,
                ExpectedOutput = "==== CHARACTER SHEET ====\nName: Ayla\nHuman Ranger, level 3\n-------------------------\nMight 12  Finesse 16  Lore 9\nWill 10  Vigour 11",
                MustContain = ["int might", "int finesse", "int lore", "int will", "int vigour"],
                MustNotContain = ["Might 12", "Vigour 11"],
                Hint = "Start the section with a comment, declare the five variables, then print a line of dashes and two $ strings.",
                Solution = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: health and attack",
                Prompt = """
                    Work out the hero's numbers from the stats. Add int variables `maxHealth` (40, plus 14 for each level, plus 10 for each point of Vigour), `health` (starting full, at maxHealth) and `attack` (Might plus Finesse). Then add these lines to the output:

                    ```text
                    -------------------------
                    Health: 192/192
                    Attack: 28
                    ```
                    """,
                StarterCode = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");
                    """,
                ExpectedOutput = "==== CHARACTER SHEET ====\nName: Ayla\nHuman Ranger, level 3\n-------------------------\nMight 12  Finesse 16  Lore 9\nWill 10  Vigour 11\n-------------------------\nHealth: 192/192\nAttack: 28",
                MustContain = ["int maxHealth", "int health", "int attack"],
                MustNotContain = ["192", "28"],
                Hint = "maxHealth = 40 + level * 14 + vigour * 10, using the variables you already have. health starts as a copy of maxHealth.",
                Solution = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: gold and experience",
                Prompt = """
                    Add int variables `gold` (45), `xp` (210) and `xpForNextLevel` (330). Print them like this, working out the XP still to go in a hole, and close the sheet with a line of 25 equals signs:

                    ```text
                    Gold: 45
                    XP: 210/330 (120 to go)
                    =========================
                    ```
                    """,
                StarterCode = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");
                    """,
                ExpectedOutput = "==== CHARACTER SHEET ====\nName: Ayla\nHuman Ranger, level 3\n-------------------------\nMight 12  Finesse 16  Lore 9\nWill 10  Vigour 11\n-------------------------\nHealth: 192/192\nAttack: 28\nGold: 45\nXP: 210/330 (120 to go)\n=========================",
                MustContain = ["int gold", "int xp", "int xpForNextLevel"],
                MustNotContain = ["120", "210/"],
                Hint = "The XP left is a sum inside a hole: {xpForNextLevel - xp}.",
                Solution = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");

                    // Gold and experience
                    int gold = 45;
                    int xp = 210;
                    int xpForNextLevel = 330;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    Console.WriteLine("=========================");
                    """,
            },
            new Exercise
            {
                Id = "1.2.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the fight",
                Prompt = """
                    Now the adventure. Ayla clears a wolf den and takes 37 damage. Keep the damage in a variable called `wolfDamage`, take it from health with `-=`, and add these lines to the output:

                    ```text
                    Ayla clears the wolf den, taking 37 damage.
                    Health: 155/192
                    ```
                    """,
                StarterCode = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");

                    // Gold and experience
                    int gold = 45;
                    int xp = 210;
                    int xpForNextLevel = 330;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    Console.WriteLine("=========================");
                    """,
                ExpectedOutput = "==== CHARACTER SHEET ====\nName: Ayla\nHuman Ranger, level 3\n-------------------------\nMight 12  Finesse 16  Lore 9\nWill 10  Vigour 11\n-------------------------\nHealth: 192/192\nAttack: 28\nGold: 45\nXP: 210/330 (120 to go)\n=========================\nAyla clears the wolf den, taking 37 damage.\nHealth: 155/192",
                MustContain = ["-=", "int wolfDamage"],
                MustNotContain = ["155"],
                Hint = "health -= wolfDamage; changes the health variable you made in step 3. Print after the change.",
                Solution = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");

                    // Gold and experience
                    int gold = 45;
                    int xp = 210;
                    int xpForNextLevel = 330;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    Console.WriteLine("=========================");

                    // The wolf den
                    int wolfDamage = 37;
                    health -= wolfDamage;
                    Console.WriteLine($"{heroName} clears the wolf den, taking {wolfDamage} damage.");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    """,
            },
            new Exercise
            {
                Id = "1.2.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the reward",
                Prompt = """
                    The quest pays 30 gold and 120 XP. Keep them in `rewardGold` and `rewardXp`, add them to gold and xp with `+=`, and add these lines to the output:

                    ```text
                    Reward: 30 gold and 120 XP.
                    Gold: 75
                    XP: 330/330 (0 to go)
                    ```
                    """,
                StarterCode = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");

                    // Gold and experience
                    int gold = 45;
                    int xp = 210;
                    int xpForNextLevel = 330;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    Console.WriteLine("=========================");

                    // The wolf den
                    int wolfDamage = 37;
                    health -= wolfDamage;
                    Console.WriteLine($"{heroName} clears the wolf den, taking {wolfDamage} damage.");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    """,
                ExpectedOutput = "==== CHARACTER SHEET ====\nName: Ayla\nHuman Ranger, level 3\n-------------------------\nMight 12  Finesse 16  Lore 9\nWill 10  Vigour 11\n-------------------------\nHealth: 192/192\nAttack: 28\nGold: 45\nXP: 210/330 (120 to go)\n=========================\nAyla clears the wolf den, taking 37 damage.\nHealth: 155/192\nReward: 30 gold and 120 XP.\nGold: 75\nXP: 330/330 (0 to go)",
                MustContain = ["+=", "int rewardGold", "int rewardXp"],
                MustNotContain = ["75", "330/"],
                Hint = "Two += lines, then three WriteLines. The XP line is the same as the one in step 4.",
                Solution = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");

                    // Gold and experience
                    int gold = 45;
                    int xp = 210;
                    int xpForNextLevel = 330;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    Console.WriteLine("=========================");

                    // The wolf den
                    int wolfDamage = 37;
                    health -= wolfDamage;
                    Console.WriteLine($"{heroName} clears the wolf den, taking {wolfDamage} damage.");
                    Console.WriteLine($"Health: {health}/{maxHealth}");

                    // The reward
                    int rewardGold = 30;
                    int rewardXp = 120;
                    gold += rewardGold;
                    xp += rewardXp;
                    Console.WriteLine($"Reward: {rewardGold} gold and {rewardXp} XP.");
                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    """,
            },
            new Exercise
            {
                Id = "1.2.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: level up",
                Prompt = """
                    Ayla has enough XP for level 4. Add 1 to level with `++`, add 14 to maxHealth, fill health back up to maxHealth, take the XP she needed away from xp, and make the next level need 33 more XP. Then add these lines to the output:

                    ```text
                    LEVEL UP! Ayla is now level 4.
                    Health: 206/206
                    XP: 0/363 (363 to go)
                    ```
                    """,
                StarterCode = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");

                    // Gold and experience
                    int gold = 45;
                    int xp = 210;
                    int xpForNextLevel = 330;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    Console.WriteLine("=========================");

                    // The wolf den
                    int wolfDamage = 37;
                    health -= wolfDamage;
                    Console.WriteLine($"{heroName} clears the wolf den, taking {wolfDamage} damage.");
                    Console.WriteLine($"Health: {health}/{maxHealth}");

                    // The reward
                    int rewardGold = 30;
                    int rewardXp = 120;
                    gold += rewardGold;
                    xp += rewardXp;
                    Console.WriteLine($"Reward: {rewardGold} gold and {rewardXp} XP.");
                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    """,
                ExpectedOutput = "==== CHARACTER SHEET ====\nName: Ayla\nHuman Ranger, level 3\n-------------------------\nMight 12  Finesse 16  Lore 9\nWill 10  Vigour 11\n-------------------------\nHealth: 192/192\nAttack: 28\nGold: 45\nXP: 210/330 (120 to go)\n=========================\nAyla clears the wolf den, taking 37 damage.\nHealth: 155/192\nReward: 30 gold and 120 XP.\nGold: 75\nXP: 330/330 (0 to go)\nLEVEL UP! Ayla is now level 4.\nHealth: 206/206\nXP: 0/363 (363 to go)",
                MustContain = ["level++", "maxHealth +=", "xpForNextLevel +="],
                MustNotContain = ["206", "363", "level 4"],
                Hint = "Five changes before the prints: level++; maxHealth += 14; health = maxHealth; xp -= xpForNextLevel; and xpForNextLevel += 33;. The order matters for xp: take away the old amount before raising it.",
                Solution = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");

                    // Gold and experience
                    int gold = 45;
                    int xp = 210;
                    int xpForNextLevel = 330;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    Console.WriteLine("=========================");

                    // The wolf den
                    int wolfDamage = 37;
                    health -= wolfDamage;
                    Console.WriteLine($"{heroName} clears the wolf den, taking {wolfDamage} damage.");
                    Console.WriteLine($"Health: {health}/{maxHealth}");

                    // The reward
                    int rewardGold = 30;
                    int rewardXp = 120;
                    gold += rewardGold;
                    xp += rewardXp;
                    Console.WriteLine($"Reward: {rewardGold} gold and {rewardXp} XP.");
                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");

                    // Level up: one more level, 14 more max health, a full heal, and 33 more XP needed next time
                    level++;
                    maxHealth += 14;
                    health = maxHealth;
                    xp -= xpForNextLevel;
                    xpForNextLevel += 33;
                    Console.WriteLine($"LEVEL UP! {heroName} is now level {level}.");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    """,
            },
            new Exercise
            {
                Id = "1.2.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the finished sheet",
                Prompt = """
                    Finish the project. Ayla spends a night at the inn, which costs 1 gold: keep the price in a variable called `innPrice` and take it from gold. Then print the status strip, a one-line summary built from the variables, and compare your whole output with the sample run in the brief. These are the last two lines:

                    ```text
                    Ayla rests at the inn for 1 gold.
                    Ayla | Level 4 | HP 206/206 | Gold 74 | XP 0/363
                    ```
                    """,
                StarterCode = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");

                    // Gold and experience
                    int gold = 45;
                    int xp = 210;
                    int xpForNextLevel = 330;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    Console.WriteLine("=========================");

                    // The wolf den
                    int wolfDamage = 37;
                    health -= wolfDamage;
                    Console.WriteLine($"{heroName} clears the wolf den, taking {wolfDamage} damage.");
                    Console.WriteLine($"Health: {health}/{maxHealth}");

                    // The reward
                    int rewardGold = 30;
                    int rewardXp = 120;
                    gold += rewardGold;
                    xp += rewardXp;
                    Console.WriteLine($"Reward: {rewardGold} gold and {rewardXp} XP.");
                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");

                    // Level up: one more level, 14 more max health, a full heal, and 33 more XP needed next time
                    level++;
                    maxHealth += 14;
                    health = maxHealth;
                    xp -= xpForNextLevel;
                    xpForNextLevel += 33;
                    Console.WriteLine($"LEVEL UP! {heroName} is now level {level}.");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    """,
                ExpectedOutput = "==== CHARACTER SHEET ====\nName: Ayla\nHuman Ranger, level 3\n-------------------------\nMight 12  Finesse 16  Lore 9\nWill 10  Vigour 11\n-------------------------\nHealth: 192/192\nAttack: 28\nGold: 45\nXP: 210/330 (120 to go)\n=========================\nAyla clears the wolf den, taking 37 damage.\nHealth: 155/192\nReward: 30 gold and 120 XP.\nGold: 75\nXP: 330/330 (0 to go)\nLEVEL UP! Ayla is now level 4.\nHealth: 206/206\nXP: 0/363 (363 to go)\nAyla rests at the inn for 1 gold.\nAyla | Level 4 | HP 206/206 | Gold 74 | XP 0/363",
                MustContain = ["int innPrice", "gold -="],
                MustNotContain = ["74", "Level 4"],
                Hint = "One -= for the inn, then two $ strings. The status strip has five holes for the numbers, plus the name at the start.",
                Solution = """
                    // Who the hero is
                    string heroName = "Ayla";
                    string race = "Human";
                    string heroClass = "Ranger";
                    int level = 3;

                    Console.WriteLine("==== CHARACTER SHEET ====");
                    Console.WriteLine($"Name: {heroName}");
                    Console.WriteLine($"{race} {heroClass}, level {level}");

                    // Stats
                    int might = 12;
                    int finesse = 16;
                    int lore = 9;
                    int will = 10;
                    int vigour = 11;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Might {might}  Finesse {finesse}  Lore {lore}");
                    Console.WriteLine($"Will {will}  Vigour {vigour}");

                    // Worked out from the stats
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    int health = maxHealth;
                    int attack = might + finesse;

                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"Attack: {attack}");

                    // Gold and experience
                    int gold = 45;
                    int xp = 210;
                    int xpForNextLevel = 330;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");
                    Console.WriteLine("=========================");

                    // The wolf den
                    int wolfDamage = 37;
                    health -= wolfDamage;
                    Console.WriteLine($"{heroName} clears the wolf den, taking {wolfDamage} damage.");
                    Console.WriteLine($"Health: {health}/{maxHealth}");

                    // The reward
                    int rewardGold = 30;
                    int rewardXp = 120;
                    gold += rewardGold;
                    xp += rewardXp;
                    Console.WriteLine($"Reward: {rewardGold} gold and {rewardXp} XP.");
                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");

                    // Level up: one more level, 14 more max health, a full heal, and 33 more XP needed next time
                    level++;
                    maxHealth += 14;
                    health = maxHealth;
                    xp -= xpForNextLevel;
                    xpForNextLevel += 33;
                    Console.WriteLine($"LEVEL UP! {heroName} is now level {level}.");
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine($"XP: {xp}/{xpForNextLevel} ({xpForNextLevel - xp} to go)");

                    // A night at the inn
                    int innPrice = 1;
                    gold -= innPrice;
                    Console.WriteLine($"{heroName} rests at the inn for {innPrice} gold.");
                    Console.WriteLine($"{heroName} | Level {level} | HP {health}/{maxHealth} | Gold {gold} | XP {xp}/{xpForNextLevel}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.10.d1",
                Prompt = "This program should print `Level 4, max health 206`, but it prints `Level 4, max health 192`. Fix it.",
                BrokenCode = """
                    int level = 3;
                    int vigour = 11;
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    level++;
                    Console.WriteLine($"Level {level}, max health {maxHealth}");
                    """,
                ExpectedOutput = "Level 4, max health 206",
                Hint = "maxHealth was worked out while level was 3, and a variable keeps the value it was given. It doesn't redo its sum when level changes. Each new level is worth 14 more.",
                Solution = """
                    int level = 3;
                    int vigour = 11;
                    int maxHealth = 40 + level * 14 + vigour * 10;
                    level++;
                    maxHealth += 14;
                    Console.WriteLine($"Level {level}, max health {maxHealth}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why build a program one section at a time, running it after each?",
                null,
                ["So that when something's wrong, you know it's in the part you just added", "Because C# can only run short programs", "To make the finished program run faster", "Because each section needs its own file"],
                0,
                "Small steps keep mistakes easy to find: if the output was right before your change, the problem is in the change."),
            new QuizQuestion(
                "Which line levels the hero up by one?",
                null,
                ["level++;", "level + 1;", "level =+ 1;", "int level = level + 1;"],
                0,
                "++ adds 1 to the variable. level + 1; is error CS0201, =+ sets level to 1, and writing int again is error CS0128."),
            new QuizQuestion(
                "What does this print?",
                "int gold = 45;\ngold += 30;\ngold--;\nConsole.WriteLine($\"Gold: {gold}\");",
                ["Gold: 74", "Gold: 75", "Gold: 76", "Gold: {gold}"],
                0,
                "45 + 30 is 75, and -- takes 1 away, leaving 74."),
            new QuizQuestion(
                "maxHealth was worked out from level. Then level++ runs. What happens to maxHealth?",
                null,
                ["Nothing: it keeps its value until it's assigned again", "It works out its sum again with the new level", "It goes back to 0", "It's an error to change level after using it"],
                0,
                "A variable holds a value, not a sum. To update maxHealth, assign it again or add to it."),
            new QuizQuestion(
                "Which is the C# style for a variable holding the hero's class?",
                null,
                ["heroClass", "HeroClass", "hero_class", "class"],
                0,
                "Variables are written in camelCase. class on its own is a keyword, so it can't be a name."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.10.c1", "How do you build a bigger program without getting lost?", "A step at a time: add one small part, run it, and check the output before adding the next."),
            new RecapCard("1.2.10.c2", "Does a variable update itself when the variables in its sum change?", "No. It holds the value worked out when it was assigned. Assign it again to update it."),
            new RecapCard("1.2.10.c3", "Why work out the expected numbers by hand?", "So you can tell straight away whether the program's answer is right."),
        ],
    };
}
