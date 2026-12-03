namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.6, Console input and output: printing, reading answers, and shaping text exactly the way the player should see it.</summary>
internal static class Unit_1_6
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WriteAndWriteLine(),
        ReadingInputWithReadLine(),
        StringInterpolation(),
        FormatStrings(),
        AlignmentAndCompositeFormatting(),
        EscapeSequencesAndVerbatimStrings(),
        RawStringLiterals(),
    ];

    private static LessonContent WriteAndWriteLine() => new()
    {
        LessonId = "1.6.1",
        Concept = """
            Your program talks to the player through the **console**: a window of text that fills up line by line. Two methods do almost all the talking, and you've used both since lesson 1.1.4. This lesson looks at them properly.

            - `Console.Write(value)` prints the value and stays where it stopped, so the next output carries on along the same line.
            - `Console.WriteLine(value)` prints the value, then ends the line, so the next output starts on a fresh one.
            - `Console.WriteLine()`, with nothing in the brackets, just ends the line. On a line of its own, that prints an empty line.

            Think of an old typewriter. `Write` types and leaves the paper where it is. `WriteLine` types, then pulls the paper up and back to the start of the next line. Pulling the lever without typing anything gives you a blank line.

            **Building a line in pieces.** Because `Write` stays on the same line, you can build one line from several calls and finish it with `WriteLine`. A combat screen's **state line** is built this way: your health, a separator, your resource, then what the enemy is about to do.

            **Any type prints.** `Write` and `WriteLine` accept numbers, bools, chars and more, not only strings. Each type prints in its own way:

            - An int prints its digits: `120`.
            - A double prints as few digits as it needs: `2.5`, and `10.0` prints as `10`.
            - A decimal keeps the digits you gave it: `3.50m` prints `3.50`.
            - A bool prints `True` or `False`, with a capital letter.
            - A char prints the character, not its code.

            **One value per call.** To print a label and a value together, join them into one string first: `Console.WriteLine("Gold: " + gold);`. Lesson 1.6.3 shows a neater way. Don't separate them with a comma. `Console.WriteLine("Gold: ", gold);` compiles, runs and prints `Gold: ` with no number. The comma turns the text into a **format string**, a pattern with numbered slots for values (lesson 1.6.5). This pattern has no slots, so `gold` is quietly ignored.

            **Line breaks inside text.** The two characters `\n` inside a string start a new line, so `Console.WriteLine("Day 1\nDay 2");` prints two lines. Lesson 1.6.6 covers all the backslash codes.

            **Common errors:**

            - **CS1501: No overload for method 'Write' takes 0 arguments**: `Console.Write();` has nothing to write. To end a line, use `Console.WriteLine();`.
            - **CS0117**: a misspelt name, such as `Console.Writeline`.
            - The comma trap, which compiles and silently drops the value.
            """,
        UnderTheHood = """
            `Console` doesn't draw anything itself. It hands text to a **TextWriter**, an object whose job is writing characters somewhere. `Console.Out` is that writer, and `Console.WriteLine(x)` is a shortcut for `Console.Out.WriteLine(x)`. In a terminal, the text goes to the terminal window. Sharpen swaps in its own writer when your program starts, so the text goes to the app's console instead. That's how an exercise check can read exactly what you printed.

            `WriteLine` comes in many versions, called **overloads** (lesson 1.9.6): one for string, one for int, one for double, one for bool, one for char, one for object and more. The compiler picks one when it compiles your code, by looking at the type of what's in the brackets. That's why `Console.WriteLine('A')` prints `A` but `Console.WriteLine('A' + 1)` prints `66`: the second is an int (lesson 1.3.7), so the int version runs.

            Each version turns its value into text with the value's `ToString` method. Numbers use the program's **culture**, the regional settings that decide things like whether a decimal point is a point or a comma. Sharpen runs programs in the US English culture, so `2.5` prints with a point on every phone.

            The line break `WriteLine` adds is `Environment.NewLine`. On Android and Linux, that's the single character `\n`. On Windows, it's two characters, `\r\n`. Sharpen's checks treat both the same.

            There's a second writer, `Console.Error`, meant for error messages: `Console.Error.WriteLine("Save file missing.");`. Keeping errors apart from normal output lets other tools tell them apart. Sharpen shows both in its console, but an exercise check only reads the normal output.

            Why is `Console.Write()` an error rather than doing nothing? Because none of Write's overloads takes zero arguments. `WriteLine` has one that does, because "end the line" is useful on its own.
            """,
        Examples =
        [
            new WorkedExample(
                "Building a state line",
                """
                Console.Write("HP 34/40");
                Console.Write(" | ");
                Console.Write("Focus 12");
                Console.WriteLine();
                Console.WriteLine("The wolf lowers its head, ready to lunge.");
                """,
                """
                The first three calls use `Write`, so they all land on the same line. The empty `WriteLine()` ends that line, and the last call prints a whole line of its own.

                ```
                HP 34/40 | Focus 12
                The wolf lowers its head, ready to lunge.
                ```

                The spaces around `|` are inside the quotes. `Write` adds nothing between pieces, so every space is up to you.

                Try it: change `Console.Write("Focus 12");` to `Console.WriteLine("Focus 12");` and delete the empty `WriteLine()`. The output is the same, with one statement fewer.
                """),
            new WorkedExample(
                "Every type prints its own way",
                """
                int gold = 120;
                double weight = 2.5;
                double fullFlask = 10.0;
                decimal price = 3.50m;
                bool isRested = true;
                char rank = 'B';

                Console.WriteLine(gold);
                Console.WriteLine(weight);
                Console.WriteLine(fullFlask);
                Console.WriteLine(price);
                Console.WriteLine(isRested);
                Console.WriteLine(rank);
                """,
                """
                Six values, six types, and no strings in sight. `WriteLine` has a version for each type, and each one turns its value into text its own way:

                - `120`: an int prints its digits.
                - `2.5` and `10`: a double prints as few digits as it needs, so `10.0` loses its `.0`.
                - `3.50`: a decimal remembers how many decimal places you wrote.
                - `True`: a bool prints with a capital letter, even though you write `true` in code.
                - `B`: a char prints as the character.

                Try changing `price` to `3.5m` and then to `3.500m`, and watch the printed digits follow.
                """),
            new WorkedExample(
                "The comma trap",
                """
                int potions = 3;

                Console.WriteLine("Potions: ", potions);
                Console.WriteLine("Potions: " + potions);
                """,
                """
                Both lines compile, but only the second does what it looks like.

                1. With a comma, `WriteLine` treats `"Potions: "` as a format string: a pattern with numbered slots like `{0}` where values go (lesson 1.6.5). This pattern has no slots, so `potions` has nowhere to go and is dropped. It prints `Potions: ` and nothing else.
                2. With `+`, the number is joined onto the text first, so `WriteLine` gets one string: `Potions: 3`.

                No error, no warning, just a missing number. When a value doesn't appear, look for a comma where a `+` should be. Then try `Console.WriteLine("Potions: {0}", potions);` to see the slot version work.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.Write("Sword");
                Console.WriteLine();
                Console.WriteLine();
                Console.Write("Shield");
                """,
                "What does this print?",
                ["Sword, then an empty line, then Shield", "Sword and Shield on one line", "Sword and Shield on two lines with no gap", "An error, because WriteLine needs something to print"],
                0,
                "The first WriteLine() ends the line Sword is on. The second one, on a line of its own, prints an empty line. Then Shield starts a third line."),
            new PredictQuestion(
                """
                bool isPoisoned = true;
                Console.WriteLine(isPoisoned);
                """,
                "What does this print?",
                ["True", "true", "1", "isPoisoned"],
                0,
                "A bool prints as True or False, with a capital letter."),
            new PredictQuestion(
                """
                int gold = 50;
                Console.WriteLine("Gold: ", gold);
                """,
                "What does this print?",
                ["Gold: with no number", "Gold: 50", "Gold: , 50", "An error, because WriteLine takes one value"],
                0,
                "The comma makes \"Gold: \" a format string with no slots, so gold is ignored. Join with + to print it."),
            new PredictQuestion(
                """
                Console.WriteLine(4.0 / 2);
                """,
                "What does this print?",
                ["2", "2.0", "2.00", "2,0"],
                0,
                "The answer is the double 2.0, and a double prints as few digits as it needs: 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Build the state line",
                Prompt = "Change the first two calls to `Console.Write`, so the first three build one line. The program should print `HP 52/60 | Mana 18/30`, then `Your move.` on the next line.",
                StarterCode = """
                    Console.WriteLine("HP 52/60");
                    Console.WriteLine(" | ");
                    Console.WriteLine("Mana 18/30");
                    Console.WriteLine("Your move.");
                    """,
                ExpectedOutput = "HP 52/60 | Mana 18/30\nYour move.",
                MustContain = ["Console.Write(\"HP 52/60\");", "Console.Write(\" | \");"],
                Hint = "Write stays on the line, so the next piece carries on after it. The third call is still WriteLine, because it finishes the line.",
                Solution = """
                    Console.Write("HP 52/60");
                    Console.Write(" | ");
                    Console.WriteLine("Mana 18/30");
                    Console.WriteLine("Your move.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Room to breathe",
                Prompt = "Put an empty line between the two lines with `Console.WriteLine();`, so the chapter title stands apart: `Chapter One`, an empty line, then `The road to Ashford`.",
                StarterCode = """
                    Console.WriteLine("Chapter One");
                    Console.WriteLine("The road to Ashford");
                    """,
                ExpectedOutput = "Chapter One\n\nThe road to Ashford",
                MustContain = ["Console.WriteLine();"],
                Hint = "Add a line between the two statements that calls WriteLine with nothing in the brackets.",
                Solution = """
                    Console.WriteLine("Chapter One");
                    Console.WriteLine();
                    Console.WriteLine("The road to Ashford");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Label every value",
                Prompt = "Print the four values with labels, one per line, by joining each label and value with `+`: `Hero: Corwen`, `Level: 7`, `Carrying: 41.5 kg` and `Poisoned: False`. Don't type the values themselves.",
                StarterCode = """
                    string hero = "Corwen";
                    int level = 7;
                    double carryWeight = 41.5;
                    bool isPoisoned = false;
                    // Print each value with its label.
                    """,
                ExpectedOutput = "Hero: Corwen\nLevel: 7\nCarrying: 41.5 kg\nPoisoned: False",
                MustNotContain = ["Hero: Corwen", "Level: 7", "41.5 kg", "False"],
                Hint = "Each line is a label, +, and the variable. The weight also needs \" kg\" joined on the end. The bool turns itself into text with a capital letter.",
                Solution = """
                    string hero = "Corwen";
                    int level = 7;
                    double carryWeight = 41.5;
                    bool isPoisoned = false;

                    Console.WriteLine("Hero: " + hero);
                    Console.WriteLine("Level: " + level);
                    Console.WriteLine("Carrying: " + carryWeight + " kg");
                    Console.WriteLine("Poisoned: " + isPoisoned);
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Where did the number go?",
                Prompt = "This prints `Arrows left: ` with no number, and there's no error. Fix it so it prints `Arrows left: 14`, using `+`.",
                StarterCode = """
                    int arrows = 14;
                    Console.WriteLine("Arrows left: ", arrows);
                    """,
                ExpectedOutput = "Arrows left: 14",
                MustContain = ["+ arrows"],
                MustNotContain = ["Arrows left: 14"],
                Hint = "With a comma, the text becomes a pattern with no slot for the number. Join the number onto the text instead.",
                Solution = """
                    int arrows = 14;
                    Console.WriteLine("Arrows left: " + arrows);
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "One piece at a time",
                Prompt = "Print `Your axe bites under the shield - 34 damage - his stance breaks.` without using `+`. Print each piece with its own `Console.Write`, passing `weapon` and `damage` on their own, and finish the line with `Console.WriteLine`.",
                StarterCode = """
                    string weapon = "axe";
                    int damage = 34;
                    // Print the line one piece at a time.
                    """,
                ExpectedOutput = "Your axe bites under the shield - 34 damage - his stance breaks.",
                MustContain = ["Console.Write(weapon);", "Console.Write(damage);"],
                MustNotContain = ["+", "34 damage", "axe bites"],
                Hint = "Count the pieces: the text before the weapon, the weapon, the text up to the damage, the damage, and the rest. Only the last piece ends the line. Spaces belong inside the text pieces.",
                Solution = """
                    string weapon = "axe";
                    int damage = 34;

                    Console.Write("Your ");
                    Console.Write(weapon);
                    Console.Write(" bites under the shield - ");
                    Console.Write(damage);
                    Console.WriteLine(" damage - his stance breaks.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The next rank",
                Prompt = "This should print the rank after `B`, which is `C`, but it prints `67`: `rank + 1` is an int, so the int version of `WriteLine` runs. Cast the answer back to a char with `(char)` (lesson 1.5.2), so the char version runs instead.",
                StarterCode = """
                    char rank = 'B';
                    Console.WriteLine(rank + 1);
                    """,
                ExpectedOutput = "C",
                MustContain = ["(char)"],
                MustNotContain = ["'C'", "\"C\""],
                Hint = "Put brackets around rank + 1 so the addition happens first, then put (char) in front of them.",
                Solution = """
                    char rank = 'B';
                    Console.WriteLine((char)(rank + 1));
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two lines, one call",
                Prompt = "Print the same two lines with a single `Console.WriteLine`, using `\\n` inside the text to start the second line: `Round 1`, then `The cave bat screeches.`",
                StarterCode = """
                    Console.WriteLine("Round 1");
                    Console.WriteLine("The cave bat screeches.");
                    """,
                ExpectedOutput = "Round 1\nThe cave bat screeches.",
                MustContain = ["Round 1\\nThe cave bat"],
                Hint = "\\n goes straight after Round 1, with no space, inside one pair of quotes.",
                Solution = "Console.WriteLine(\"Round 1\\nThe cave bat screeches.\");",
            },
            new Exercise
            {
                Id = "1.6.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A character sheet",
                Prompt = """
                    Print this sheet for Maelis, working the numbers out in code:

                    ```
                    Maelis, level 6
                    Health: 174
                    Vigour bonus: +40

                    Ready to travel.
                    ```

                    The vigour bonus is `vigour × HealthPerVigour`. Health is `BaseHealth + level × HealthPerLevel` plus the vigour bonus. Don't type any of the numbers or the name.
                    """,
                StarterCode = """
                    const int BaseHealth = 50;
                    const int HealthPerLevel = 14;
                    const int HealthPerVigour = 10;

                    string name = "Maelis";
                    int level = 6;
                    int vigour = 4;
                    // Work out the vigour bonus and the health, then print the sheet.
                    """,
                ExpectedOutput = "Maelis, level 6\nHealth: 174\nVigour bonus: +40\n\nReady to travel.",
                MustNotContain = ["174", "40", "84", "Maelis,"],
                Hint = "Work the numbers out into variables first. If you put the maths straight after \"Health: \" without brackets, + joins each number on as text and you get Health: 508440. The + before 40 is just a character inside the label's quotes.",
                Solution = """
                    const int BaseHealth = 50;
                    const int HealthPerLevel = 14;
                    const int HealthPerVigour = 10;

                    string name = "Maelis";
                    int level = 6;
                    int vigour = 4;

                    int vigourBonus = vigour * HealthPerVigour;
                    int health = BaseHealth + level * HealthPerLevel + vigourBonus;

                    Console.WriteLine(name + ", level " + level);
                    Console.WriteLine("Health: " + health);
                    Console.WriteLine("Vigour bonus: +" + vigourBonus);
                    Console.WriteLine();
                    Console.WriteLine("Ready to travel.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.1.d1",
                Prompt = "Should print `Torches: 3` and `Rope: 1` on separate lines. The compiler says **CS1501: No overload for method 'Write' takes 0 arguments**.",
                BrokenCode = """
                    Console.Write("Torches: 3");
                    Console.Write();
                    Console.Write("Rope: 1");
                    Console.Write();
                    """,
                ExpectedOutput = "Torches: 3\nRope: 1",
                Hint = "Write always needs something to write. The method that can end a line on its own is WriteLine. Or let each line end itself by using WriteLine for the text.",
                Solution = """
                    Console.WriteLine("Torches: 3");
                    Console.WriteLine("Rope: 1");
                    """,
            },
            new DebugDrill
            {
                Id = "1.6.1.d2",
                Prompt = "Should print three lines: `You rest at the inn.`, `Health restored.` and `1 gold spent.` Instead it prints them all squashed together on one line.",
                BrokenCode = """
                    Console.Write("You rest at the inn.");
                    Console.Write("Health restored.");
                    Console.Write("1 gold spent.");
                    """,
                ExpectedOutput = "You rest at the inn.\nHealth restored.\n1 gold spent.",
                Hint = "Write never ends the line. Which method does?",
                Solution = """
                    Console.WriteLine("You rest at the inn.");
                    Console.WriteLine("Health restored.");
                    Console.WriteLine("1 gold spent.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `Console.WriteLine();` do on a line of its own, after a finished line?",
                null,
                ["Prints an empty line", "Nothing at all", "Clears the console", "Error CS1501"],
                0,
                "WriteLine() ends the current line. When that line is already empty, the result is a blank line."),
            new QuizQuestion(
                "Which statement prints `Gold: 40` when `gold` is 40?",
                null,
                ["Console.WriteLine(\"Gold: \" + gold);", "Console.WriteLine(\"Gold: \", gold);", "Console.WriteLine(\"Gold: gold\");", "Console.Write(\"Gold: \" gold);"],
                0,
                "+ joins the number onto the text. The comma version drops gold, the third prints the word gold, and the last doesn't compile."),
            new QuizQuestion(
                "What does `Console.WriteLine(false);` print?",
                null,
                ["False", "false", "0", "Nothing"],
                0,
                "A bool prints as True or False, with a capital letter."),
            new QuizQuestion(
                "Why does `Console.Write();` fail with CS1501?",
                null,
                ["None of Write's versions takes zero arguments, so there's nothing to write", "Write must always be followed by WriteLine", "The brackets must hold a string variable", "Write only works inside a block"],
                0,
                "Write needs a value. To end a line without printing anything, use Console.WriteLine()."),
            new QuizQuestion(
                "With `double distance = 12.0;`, what does `Console.WriteLine(distance);` print?",
                null,
                ["12", "12.0", "12.00", "12,0"],
                0,
                "A double prints as few digits as it needs, so the .0 disappears. A decimal would keep its digits."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.1.c1", "Write, WriteLine and WriteLine()?", "Write prints and stays on the line. WriteLine prints, then ends the line. WriteLine() just ends the line, which gives an empty line on its own."),
            new RecapCard("1.6.1.c2", "Why does Console.WriteLine(\"Gold: \", gold) print no number?", "The comma makes \"Gold: \" a format string with no slots, so gold is ignored. Join with + instead: \"Gold: \" + gold."),
            new RecapCard("1.6.1.c3", "How do a bool, a double and a decimal print?", "A bool prints True or False. A double prints as few digits as it needs (10.0 prints 10). A decimal keeps its digits (3.50m prints 3.50)."),
            new RecapCard("1.6.1.c4", "What does CS1501 mean for Console.Write()?", "No version of Write takes 0 arguments: it needs something to write. Use Console.WriteLine() to end a line."),
        ],
    };

    private static LessonContent ReadingInputWithReadLine() => new()
    {
        LessonId = "1.6.2",
        Concept = """
            Most programs need answers from the person using them: a hero's name, how much gold to spend, which way to go. `Console.ReadLine()` gets them. It pauses the program, waits for the user to type a line and press Enter, then gives back what they typed.

            ```
            Console.Write("Name your hero: ");
            string name = Console.ReadLine() ?? "";
            Console.WriteLine("Welcome, " + name + ".");
            ```

            Think of a shopkeeper who asks a question, then waits at the counter. Nothing else happens until you answer. And whatever you say, they hear words: "12" still has to be understood as a number before they can count it out.

            **What comes back.** `ReadLine` gives back a `string?`. The `?` means it can be **null**, which means "no value at all" (unit 2.13 covers null in depth). There are three cases:

            - The user types `Ayla` and presses Enter: you get `"Ayla"`. The Enter itself isn't included.
            - The user presses Enter without typing: you get the empty string, `""`. That's not null. It's a real string with nothing in it.
            - There's no more input to read at all: you get null. That happens when input comes from a file that has run out, and in Sharpen's checks after the last line they type.

            **The safe pattern.** Write `Console.ReadLine() ?? ""`. The **`??` operator** means "use the left side, unless it's null; then use the right side instead" (lesson 2.13.5). The result is a plain `string` that's never null, so the rest of your code can use it without worrying. Any fallback works on the right: `?? "stranger"`.

            **Prompts.** Ask with `Console.Write`, ending with a space, so the answer appears right after the question: `Name your hero: Ayla`. With `WriteLine`, the answer goes on the line below, which works too.

            **Everything is text.** Even when the user types `12`, you get the string `"12"`, and `"12" + 5` is `"125"`. To do maths, convert it first (lesson 1.5.3):

            - `int.Parse(text)` turns `"12"` into 12, but crashes with a **FormatException** for text like `"twelve"` or `""`.
            - `int.TryParse(text, out int gold)` never crashes. It gives back `true` and the number, or `false` and 0. Unit 1.7 shows how to ask again when it's false.
            - `double.Parse` and `decimal.Parse` read numbers with a decimal point, such as `2.5`.

            **How Sharpen checks input.** An exercise lists the lines its check types, one for each `ReadLine`. What's typed isn't part of your program's output. So after a `Write` prompt, the check sees your next output straight after the prompt, on the same line: `Gold to spend? You spend 40 gold.` Each exercise says exactly what it expects.

            **Common errors:**

            - **CS0029: Cannot implicitly convert type 'string' to 'int'**: `int age = Console.ReadLine() ?? "";`. Convert the text first.
            - **CS0428: Cannot convert method group 'ReadLine' to non-delegate type 'string'**: the brackets are missing from `Console.ReadLine`.
            - Warning **CS8600** for `string name = Console.ReadLine();`: a value that might be null is going into a variable that promises it never is. Add `?? ""`.
            - A **FormatException** while the program runs: `int.Parse` was given text that isn't a number.
            """,
        UnderTheHood = """
            `Console.ReadLine()` is a shortcut for `Console.In.ReadLine()`. `Console.In` is a **TextReader**, the reading partner of the TextWriter behind `Console.Out`. It reads characters until it reaches a line break, then gives you everything before it. The line break itself is dropped, whether it was `\n` or `\r\n`.

            In a terminal, your program doesn't see each key press. The terminal collects the line, lets you fix typos with Backspace, and only hands it over when you press Enter. Sharpen works the same way: when your program calls `ReadLine`, an input box appears, and your program carries on once you send the line.

            Input doesn't have to come from a keyboard. On a computer, `dotnet run < answers.txt` feeds a file into a program, one line for each `ReadLine`. When the file runs out, there's nothing left to give back, so `ReadLine` returns null. That's the real reason its type is `string?` rather than `string`. Sharpen's checks behave like that file: each line of an exercise's input answers one `ReadLine`, and after the last one, `ReadLine` returns null.

            The `?` on `string?` is part of **nullable reference types** (lesson 2.13.3). The compiler follows each value through your code, and when something that might be null flows into a `string` variable, it warns you with CS8600. It's a warning, not an error, so the program still runs. But it's pointing at a real crash waiting to happen: asking null for its `.Length` throws a **NullReferenceException**.

            `??` costs almost nothing. `Console.ReadLine() ?? ""` calls ReadLine once, keeps the result, and only uses `""` if that result is null. The empty string is a constant, so no new string is made.

            Parsing uses the culture too. In US English, `double.Parse("2.5")` is two and a half. In a culture that writes decimals with a comma, the same text means something else. Sharpen runs programs in US English, so your exercises behave the same everywhere.

            Two relatives you'll meet later: `Console.ReadKey()` reads a single key press without waiting for Enter, which games use in their game loop (unit 5.1), and `Console.Read()` reads one character and gives back its code as an int.
            """,
        Examples =
        [
            new WorkedExample(
                "Ask, wait, answer",
                """
                Console.Write("What is your name, traveller? ");
                string name = Console.ReadLine() ?? "";

                Console.WriteLine("Welcome to the Gilded Flagon, " + name + ".");
                Console.WriteLine("Your name has " + name.Length + " letters.");
                """,
                """
                Run it, then type a name in the input box and send it.

                1. `Console.Write` asks the question and leaves the cursor at the end of it, after the space.
                2. `Console.ReadLine()` waits. Nothing else happens until you send a line.
                3. `?? ""` makes sure `name` is a real string even if nothing came back, so `name.Length` is always safe.
                4. The last two lines use the answer like any other string.

                Type `Ayla`, and the console shows `What is your name, traveller? Ayla`, then `Welcome to the Gilded Flagon, Ayla.` and `Your name has 4 letters.` Now run it again and just send an empty line: the name is `""`, with 0 letters.
                """),
            new WorkedExample(
                "Text first, numbers second",
                """
                Console.Write("Gold to deposit: ");
                string answer = Console.ReadLine() ?? "";

                Console.WriteLine("As text, plus 5: " + answer + 5);

                bool isNumber = int.TryParse(answer, out int deposit);
                Console.WriteLine("Is it a number? " + isNumber);
                Console.WriteLine("As a number, plus 5: " + (deposit + 5));
                """,
                """
                Run it and type `20`.

                - `answer` is the string `"20"`. Joining `5` onto it gives `As text, plus 5: 205`, because + with text joins.
                - `int.TryParse` reads the text as a whole number. It gives back `true`, and puts 20 into `deposit`.
                - Now the maths works: `As a number, plus 5: 25`.

                Run it again and type `a fortune`. The first line becomes `a fortune5`, TryParse gives back `False`, and `deposit` is 0, so the last line says 5. Nothing crashes. Swap TryParse for `int deposit = int.Parse(answer);` and type a word to see the FormatException it saves you from.
                """),
            new WorkedExample(
                "A short character creator",
                """
                Console.WriteLine("Name your hero:");
                string name = Console.ReadLine() ?? "";

                Console.WriteLine("Choose a class: guardian, ranger or cleric");
                string heroClass = Console.ReadLine() ?? "";

                Console.WriteLine("Vigour, from 1 to 10:");
                bool vigourIsNumber = int.TryParse(Console.ReadLine(), out int vigour);

                int level = 1;
                int health = 50 + level * 14 + vigour * 10;

                Console.WriteLine(name + " the " + heroClass + ", health " + health);
                Console.WriteLine("Vigour was a number: " + vigourIsNumber);
                """,
                """
                Three questions, three `ReadLine` calls, answered in order.

                - The name and class are kept as text, with `?? ""` in case nothing comes back.
                - The vigour is read straight into TryParse. TryParse accepts null and simply gives back false, so it needs no `??`.
                - Health follows a simple rule: 50, plus 14 for each level, plus 10 for each point of vigour.

                Answer `Edda`, `cleric` and `6`, and it prints `Edda the cleric, health 124` and `Vigour was a number: True`. These prompts use `WriteLine`, so each answer is typed on the line below its question. Change them to `Write` with a space at the end to keep each answer next to its question.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string text = Console.ReadLine() ?? "";
                Console.WriteLine(text + 3);
                """,
                "The user types 7. What does this print?",
                ["73", "10", "7 3", "An error, because text and 3 are different types"],
                0,
                "ReadLine gives back the string \"7\", and + with a string joins, so you get 73."),
            new PredictQuestion(
                """
                string name = Console.ReadLine() ?? "nobody";
                Console.WriteLine("[" + name + "]");
                """,
                "The user presses Enter without typing anything. What does this print?",
                ["[]", "[nobody]", "[null]", "Nothing at all"],
                0,
                "An empty line gives back \"\", which isn't null, so ?? keeps it. The fallback is only used when there's no input at all."),
            new PredictQuestion(
                """
                int count = Console.ReadLine() ?? "";
                Console.WriteLine(count);
                """,
                "What happens?",
                ["Error CS0029: a string can't go into an int", "It prints whatever number was typed", "It prints 0", "It crashes with a FormatException"],
                0,
                "ReadLine always gives back text, and C# never turns text into a number by itself. Use int.Parse or int.TryParse."),
            new PredictQuestion(
                """
                bool isNumber = int.TryParse("ten", out int number);
                Console.WriteLine(isNumber + " " + number);
                """,
                "What does this print?",
                ["False 0", "True 10", "False ten", "It crashes with a FormatException"],
                0,
                "TryParse can't read \"ten\" as a number, so it gives back false and sets number to 0. It never crashes."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Hail the hero",
                Prompt = "Read the hero's name with `Console.ReadLine() ?? \"\"`, then print `Hail, ` followed by the name and `!`. The check types `Edda`, so it expects `Name your hero:` and then `Hail, Edda!`.",
                StarterCode = """
                    Console.WriteLine("Name your hero:");
                    // Read the name, then greet the hero.
                    """,
                Input = ["Edda"],
                ExpectedOutput = "Name your hero:\nHail, Edda!",
                MustContain = ["Console.ReadLine() ??"],
                MustNotContain = ["Edda"],
                Hint = "Store what ReadLine gives back in a string variable, with ?? \"\" straight after the call. Then join the greeting around it with +.",
                Solution = """
                    Console.WriteLine("Name your hero:");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Hail, " + name + "!");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Answer on the same line",
                Prompt = "Ask `Gold to spend? ` with `Console.Write`, so the answer is typed next to the question. Then print `You spend ` followed by the answer and ` gold.`. The check types `40`. What's typed isn't output, so the check expects one line: `Gold to spend? You spend 40 gold.`",
                StarterCode = """
                    Console.WriteLine("Gold to spend? ");
                    string answer = Console.ReadLine() ?? "";
                    // Print "You spend ", the answer and " gold."
                    """,
                Input = ["40"],
                ExpectedOutput = "Gold to spend? You spend 40 gold.",
                MustContain = ["Console.Write(\"Gold to spend? \");"],
                MustNotContain = ["40"],
                Hint = "Change the prompt's WriteLine to Write, keeping the space at the end. Then print the sentence with WriteLine.",
                Solution = """
                    Console.Write("Gold to spend? ");
                    string answer = Console.ReadLine() ?? "";
                    Console.WriteLine("You spend " + answer + " gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Text isn't a number",
                Prompt = "The hero has 20 arrows and buys some more. The check types `15`, so this should print `Quiver: 35`, but it prints `Quiver: 2015`. Turn the answer into an int with `int.Parse` before adding.",
                StarterCode = """
                    Console.WriteLine("How many arrows do you buy?");
                    string answer = Console.ReadLine() ?? "";
                    int arrows = 20;
                    Console.WriteLine("Quiver: " + (arrows + answer));
                    """,
                Input = ["15"],
                ExpectedOutput = "How many arrows do you buy?\nQuiver: 35",
                MustContain = ["int.Parse("],
                MustNotContain = ["35"],
                Hint = "Parse answer into a new int variable, then add that number instead of the text.",
                Solution = """
                    Console.WriteLine("How many arrows do you buy?");
                    string answer = Console.ReadLine() ?? "";
                    int bought = int.Parse(answer);
                    int arrows = 20;
                    Console.WriteLine("Quiver: " + (arrows + bought));
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Two questions",
                Prompt = "Ask `Name?` and read the answer, then ask `Class?` and read that. Then print the name, ` the `, the class and ` steps into the Hollow Fen.`. The check types `Fenwick`, then `ranger`.",
                StarterCode = """
                    Console.WriteLine("Name?");
                    // Read the name, ask for the class, read it, then print the sentence.
                    """,
                Input = ["Fenwick", "ranger"],
                ExpectedOutput = "Name?\nClass?\nFenwick the ranger steps into the Hollow Fen.",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["Fenwick", "ranger"],
                Hint = "Each ReadLine takes the next typed line, in order. You need two variables, one for each answer.",
                Solution = """
                    Console.WriteLine("Name?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Class?");
                    string heroClass = Console.ReadLine() ?? "";
                    Console.WriteLine(name + " the " + heroClass + " steps into the Hollow Fen.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Never crash at the bank",
                Prompt = "This crashes with a **FormatException** when someone types words instead of a number. The check types `a lot`. Use `int.TryParse` instead, then print whether it worked and what was deposited: `Valid: False` and `Deposited: 0`.",
                StarterCode = """
                    Console.WriteLine("Gold to deposit?");
                    string answer = Console.ReadLine() ?? "";
                    int gold = int.Parse(answer);
                    Console.WriteLine("Deposited: " + gold);
                    """,
                Input = ["a lot"],
                ExpectedOutput = "Gold to deposit?\nValid: False\nDeposited: 0",
                MustContain = ["int.TryParse("],
                MustNotContain = ["Valid: False", "Deposited: 0"],
                Hint = "TryParse gives back a bool you can store and print, and it fills in the number through its out variable.",
                Solution = """
                    Console.WriteLine("Gold to deposit?");
                    string answer = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(answer, out int gold);
                    Console.WriteLine("Valid: " + isNumber);
                    Console.WriteLine("Deposited: " + gold);
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Nobody answered",
                Prompt = "This check types nothing at all, so `ReadLine` returns null, and the program prints `Welcome, .`. Use `??` so a missing name becomes `stranger`, and it prints `Who goes there?` and then `Welcome, stranger.`",
                StarterCode = """
                    Console.WriteLine("Who goes there?");
                    string? name = Console.ReadLine();
                    Console.WriteLine("Welcome, " + name + ".");
                    """,
                ExpectedOutput = "Who goes there?\nWelcome, stranger.",
                MustContain = ["?? \"stranger\""],
                MustNotContain = ["Welcome, stranger"],
                Hint = "Put ?? \"stranger\" straight after Console.ReadLine(). The result is never null, so name can be a plain string.",
                Solution = """
                    Console.WriteLine("Who goes there?");
                    string name = Console.ReadLine() ?? "stranger";
                    Console.WriteLine("Welcome, " + name + ".");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Weigh the bundles",
                Prompt = "Ask `Weight of one bundle (kg)?` and read it with `double.Parse`. Then ask `How many bundles?` and read a whole number. Print `Total weight: ` followed by the total and ` kg`. The check types `1.25`, then `6`, so it expects `Total weight: 7.5 kg`.",
                StarterCode = """
                    Console.WriteLine("Weight of one bundle (kg)?");
                    // Read the weight as a double, ask how many, read that, then print the total.
                    """,
                Input = ["1.25", "6"],
                ExpectedOutput = "Weight of one bundle (kg)?\nHow many bundles?\nTotal weight: 7.5 kg",
                MustContain = ["double.Parse("],
                MustNotContain = ["7.5"],
                Hint = "Parse each answer as it arrives: double.Parse for the weight and int.Parse for the count. The multiplication happens before the joining, because * comes before +.",
                Solution = """
                    Console.WriteLine("Weight of one bundle (kg)?");
                    double bundleWeight = double.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("How many bundles?");
                    int bundles = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Total weight: " + bundleWeight * bundles + " kg");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Character creation",
                Prompt = """
                    Ask three questions with `WriteLine`, `Name?`, `Class?` and `Vigour (1 to 10)?`, reading an answer after each. Then print a banner with the name and class in capitals, and the hero's health. The check types `Isolde`, `guardian` and `6`, so it expects:

                    ```
                    Name?
                    Class?
                    Vigour (1 to 10)?
                    == ISOLDE THE GUARDIAN ==
                    Health: 124
                    ```

                    Health is `BaseHealth + level × HealthPerLevel + vigour × HealthPerVigour`.
                    """,
                StarterCode = """
                    const int BaseHealth = 50;
                    const int HealthPerLevel = 14;
                    const int HealthPerVigour = 10;
                    int level = 1;
                    // Ask the three questions, then print the banner and the health.
                    """,
                Input = ["Isolde", "guardian", "6"],
                ExpectedOutput = "Name?\nClass?\nVigour (1 to 10)?\n== ISOLDE THE GUARDIAN ==\nHealth: 124",
                MustContain = ["ToUpper()"],
                MustNotContain = ["Isolde", "ISOLDE", "GUARDIAN", "124"],
                Hint = "Read the vigour with int.Parse. For the banner, join the name, \" the \" and the class in brackets, then call ToUpper() on the whole thing.",
                Solution = """
                    const int BaseHealth = 50;
                    const int HealthPerLevel = 14;
                    const int HealthPerVigour = 10;
                    int level = 1;

                    Console.WriteLine("Name?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Class?");
                    string heroClass = Console.ReadLine() ?? "";
                    Console.WriteLine("Vigour (1 to 10)?");
                    int vigour = int.Parse(Console.ReadLine() ?? "");

                    int health = BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    Console.WriteLine("== " + (name + " the " + heroClass).ToUpper() + " ==");
                    Console.WriteLine("Health: " + health);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.2.d1",
                Prompt = "The check types `3`. Should print `Torches: 3` and `After the cave: 2`. The compiler says **CS0029: Cannot implicitly convert type 'string' to 'int'**.",
                BrokenCode = """
                    Console.WriteLine("How many torches?");
                    int torches = Console.ReadLine() ?? "";
                    Console.WriteLine("Torches: " + torches);
                    Console.WriteLine("After the cave: " + (torches - 1));
                    """,
                Input = ["3"],
                ExpectedOutput = "How many torches?\nTorches: 3\nAfter the cave: 2",
                Hint = "ReadLine always gives back text. Parse the text into an int before storing it.",
                Solution = """
                    Console.WriteLine("How many torches?");
                    int torches = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Torches: " + torches);
                    Console.WriteLine("After the cave: " + (torches - 1));
                    """,
            },
            new DebugDrill
            {
                Id = "1.6.2.d2",
                Prompt = "The check types `Thistle`. Should print `Your horse is called Thistle.` The compiler says **CS0428: Cannot convert method group 'ReadLine' to non-delegate type 'string'. Did you intend to invoke the method?**",
                BrokenCode = """
                    Console.WriteLine("Name your horse:");
                    string horse = Console.ReadLine;
                    Console.WriteLine("Your horse is called " + horse + ".");
                    """,
                Input = ["Thistle"],
                ExpectedOutput = "Name your horse:\nYour horse is called Thistle.",
                Hint = "Without brackets, Console.ReadLine names the method instead of calling it. Call it, and keep the result safe from null.",
                Solution = """
                    Console.WriteLine("Name your horse:");
                    string horse = Console.ReadLine() ?? "";
                    Console.WriteLine("Your horse is called " + horse + ".");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `Console.ReadLine()` give back when the user presses Enter without typing anything?",
                null,
                ["An empty string, \"\"", "null", "The text \"Enter\"", "A single space"],
                0,
                "An empty line is still a line: you get \"\". Null only comes back when there's no input left at all."),
            new QuizQuestion(
                "What does `Console.ReadLine() ?? \"\"` give you?",
                null,
                ["What was typed, or \"\" if ReadLine returned null", "Always an empty string", "What was typed, with spaces removed", "null whenever nothing was typed"],
                0,
                "?? uses the right side only when the left side is null, so the result is never null."),
            new QuizQuestion(
                "The user types `8`. What is `(Console.ReadLine() ?? \"\") + 2`?",
                null,
                ["The string \"82\"", "The int 10", "The string \"10\"", "Error CS0019"],
                0,
                "ReadLine gives text, and + with text joins. Parse first to add."),
            new QuizQuestion(
                "Which reads a whole number without crashing when the text isn't one?",
                null,
                ["int.TryParse(text, out int number)", "int.Parse(text)", "Convert.ToInt32(text)", "(int)text"],
                0,
                "TryParse gives back false and 0 for bad text. Parse and Convert.ToInt32 throw a FormatException, and a cast from string doesn't compile."),
            new QuizQuestion(
                "Why ask with `Console.Write(\"Name: \")` rather than WriteLine?",
                null,
                ["So the answer is typed on the same line as the question", "WriteLine can't come before ReadLine", "Write is faster", "So the answer isn't shown on screen"],
                0,
                "Write leaves the cursor after the question, so the answer appears right next to it."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.2.c1", "Three things Console.ReadLine() can give back?", "The typed line, without the Enter; \"\" if Enter was pressed with nothing typed; or null when there's no more input at all."),
            new RecapCard("1.6.2.c2", "How do you read a line so it's never null?", "string name = Console.ReadLine() ?? \"\"; The ?? operator uses the right side when the left side is null."),
            new RecapCard("1.6.2.c3", "How do you turn typed text into a number?", "int.Parse(text), which crashes on bad text, or int.TryParse(text, out int n), which gives back false and 0 instead."),
            new RecapCard("1.6.2.c4", "Why is \"12\" + 5 equal to \"125\"?", "ReadLine always gives text, and + with text joins. Convert the text to a number before doing maths."),
        ],
    };

    private static LessonContent StringInterpolation() => new()
    {
        LessonId = "1.6.3",
        Concept = """
            Building text with `+` works, but it gets messy fast: quotes open and close, pluses pile up, and spaces hide at the edges of the pieces. **String interpolation** lets you write the text the way it will look, with the values dropped straight in:

            ```
            Console.WriteLine($"Hero: {hero}, level {level}, {gold} gold");
            ```

            Put a `$` right before the opening quote, and every pair of braces `{ }` inside becomes a **hole**. C# works out what's in each hole, turns it into text and slots it in. The result is an ordinary string.

            Think of a quest notice with blanks: "Wanted: ____. Reward: ____ gold." The notice is the template, and whoever pins it up fills in the blanks. An interpolated string is the notice, and the holes are the blanks.

            **Anything with a value can go in a hole:**

            - A variable: `{hero}`.
            - Maths: `{hit - armour}`. There's no left-to-right trap here: the hole is worked out first, then turned into text.
            - A method call or a property: `{hero.ToUpper()}`, `{hero.Length}`.
            - An index: `{hero[0]}`.
            - A comparison: `{health <= 0}` gives `True` or `False`.

            **Holes are filled once.** The string is built when that line runs. If a variable changes afterwards, a string you've already built keeps the old value. Build the text when you're about to show it.

            **Literal braces.** To show a real brace, double it: `{{` gives `{`, and `}}` gives `}`. So `$"Type {{name}}"` prints `Type {name}`.

            **More inside the braces.** A hole can also say how its value should look: `{price:F2}` gives two decimal places (lesson 1.6.4), and `{name,-10}` lines it up in a column (lesson 1.6.5).

            **Prefer interpolation.** It's how most modern C# builds text, because the template reads like the result. `+` is still fine for joining two or three plain pieces, like `firstName + " " + lastName`.

            **Common errors:**

            - Forgetting the `$`. There's no error: the text prints with its braces, as `Hero: {hero}`.
            - **CS0103** inside a hole: the name doesn't exist, usually because of a typo.
            - **CS8086: A '}' character must be escaped (by doubling) in an interpolated string**: a `}` with no `{` before it.
            """,
        UnderTheHood = """
            An interpolated string looks like one value, but the compiler turns it into a series of steps. Since C# 10, `$"Hero: {hero}, level {level}"` becomes roughly this:

            ```
            var builder = new DefaultInterpolatedStringHandler(14, 2);
            builder.AppendLiteral("Hero: ");
            builder.AppendFormatted(hero);
            builder.AppendLiteral(", level ");
            builder.AppendFormatted(level);
            string result = builder.ToStringAndClear();
            ```

            `DefaultInterpolatedStringHandler` is a **handler**: a type built to collect the pieces into a buffer of characters and make one string at the end. The 14 is how many literal characters there are, and the 2 is how many holes, so it can pick a good buffer size up front. `AppendFormatted` writes each value's digits straight into the buffer, so an int never has to become a separate little string first. When every hole is already a string, the compiler can skip the handler and call `string.Concat` instead.

            Each hole is formatted with the current culture, the same as `ToString()`. Sharpen uses US English, so a double in a hole always prints with a decimal point.

            Holes are ordinary code, so the compiler checks them like any other expression: a misspelt name is CS0103, and the types must make sense. The braces, though, belong to the string's own grammar. That's why a lone `}` is a compile error (CS8086), and why a `:` inside a hole starts the format part.

            Two more facts worth knowing:

            - Since C# 10, a `const string` can be interpolated, as long as every hole is itself a constant string: `const string Title = $"{GameName}: The Ashen Road";`.
            - Since C# 11, a hole can spread over several lines, which helps when the expression inside is long.
            """,
        Examples =
        [
            new WorkedExample(
                "Plus versus interpolation",
                """
                string hero = "Brannoc";
                int level = 4;
                int gold = 37;

                Console.WriteLine("Hero: " + hero + ", level " + level + ", " + gold + " gold");
                Console.WriteLine($"Hero: {hero}, level {level}, {gold} gold");
                """,
                """
                Both lines print `Hero: Brannoc, level 4, 37 gold`.

                - The first needs seven pieces joined by six `+` signs, and every space has to be tucked inside one of the quoted pieces.
                - The second is the sentence itself, with three holes. You can see the commas and spaces exactly where they'll be.

                Try adding the hero's class to both lines, as in `Hero: Brannoc the guardian`. The interpolated line just needs `the {heroClass}` typed after `{hero}`; the other needs two more `+` signs and another quoted piece.
                """),
            new WorkedExample(
                "Expressions in the holes",
                """
                string monster = "Ember drake";
                int health = 96;
                int hit = 23;
                int armour = 9;

                Console.WriteLine($"You strike the {monster.ToLower()}.");
                Console.WriteLine($"It takes {hit - armour} damage.");
                Console.WriteLine($"Health left: {health - (hit - armour)}");
                Console.WriteLine($"Letters in its name: {monster.Length}");
                Console.WriteLine($"Defeated? {health - (hit - armour) <= 0}");
                """,
                """
                Each hole holds a different kind of expression.

                - `{monster.ToLower()}` calls a method: `You strike the ember drake.`
                - `{hit - armour}` does maths: 23 − 9, so `It takes 14 damage.` No brackets needed to stop the numbers joining as text.
                - `{health - (hit - armour)}` is 96 − 14: `Health left: 82`.
                - `{monster.Length}` reads a property: `Letters in its name: 11`, counting the space.
                - The last hole is a comparison, so it prints `Defeated? False`.

                Change `hit` to 120 and run it again: the last line flips to `True`.
                """),
            new WorkedExample(
                "Filled once, and real braces",
                """
                int torches = 3;
                string status = $"Torches: {torches}";
                torches = 2;

                Console.WriteLine(status);
                Console.WriteLine($"Torches now: {torches}");
                Console.WriteLine($"Use {{ and }} to show braces: {{torches}}");
                """,
                """
                - `status` is built on line 2, while `torches` is 3. Changing `torches` on line 3 doesn't touch the finished string, so the first line prints `Torches: 3`.
                - The second line builds a new string now, so it prints `Torches now: 2`.
                - Doubled braces are just braces. `{{torches}}` isn't a hole; it's the text `{torches}`. The line prints `Use { and } to show braces: {torches}`.

                Move `torches = 2;` above the line that builds `status`, and the first line prints 2 as well.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int potions = 2;
                int elixirs = 3;
                Console.WriteLine($"Flasks: {potions + elixirs}");
                """,
                "What does this print?",
                ["Flasks: 5", "Flasks: 23", "Flasks: {potions + elixirs}", "Flasks: potions + elixirs"],
                0,
                "The hole is worked out first, so the two ints are added before anything becomes text."),
            new PredictQuestion(
                """
                string name = "Edda";
                Console.WriteLine("Hello, {name}!");
                """,
                "What does this print?",
                ["Hello, {name}!", "Hello, Edda!", "Hello, !", "Error CS0103"],
                0,
                "Without the $, it's an ordinary string, and braces are just characters."),
            new PredictQuestion(
                """
                int health = 40;
                string status = $"Health: {health}";
                health = 25;
                Console.WriteLine(status);
                """,
                "What does this print?",
                ["Health: 40", "Health: 25", "Health: {health}", "Health: 4025"],
                0,
                "The hole was filled when status was built, while health was still 40. The string doesn't watch the variable."),
            new PredictQuestion(
                """
                int first = 1;
                int second = 2;
                Console.WriteLine($"{first}{second}");
                """,
                "What does this print?",
                ["12", "3", "1 2", "{first}{second}"],
                0,
                "Each hole becomes text on its own, and the texts sit side by side. Nothing adds them. Write {first + second} to add."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Swap the pluses",
                Prompt = "Rewrite the greeting with string interpolation and no `+`. It should still print `Welcome, Ayla of Greywater!`.",
                StarterCode = """
                    string hero = "Ayla";
                    string home = "Greywater";
                    Console.WriteLine("Welcome, " + hero + " of " + home + "!");
                    """,
                ExpectedOutput = "Welcome, Ayla of Greywater!",
                MustContain = ["$\"", "{hero}", "{home}"],
                MustNotContain = ["+"],
                Hint = "Start the text with $\" and write the sentence as it should look, with {hero} and {home} where the names go.",
                Solution = """
                    string hero = "Ayla";
                    string home = "Greywater";
                    Console.WriteLine($"Welcome, {hero} of {home}!");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Maths in a hole",
                Prompt = "A night at the inn costs 1 gold. Print `Gold after the inn: 41`, working out `gold - innCost` inside a hole.",
                StarterCode = """
                    int gold = 42;
                    int innCost = 1;
                    // Print the gold left after paying for the inn.
                    """,
                ExpectedOutput = "Gold after the inn: 41",
                MustContain = ["$\"", "{gold - innCost}"],
                MustNotContain = ["41"],
                Hint = "A hole can hold a whole calculation, not just a name. Write the subtraction between the braces.",
                Solution = """
                    int gold = 42;
                    int innCost = 1;
                    Console.WriteLine($"Gold after the inn: {gold - innCost}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Holes that don't fill",
                Prompt = "This prints `Quest: {quest} ({stage} of 3)` instead of `Quest: The Drowned Bell (2 of 3)`. Fix it.",
                StarterCode = """
                    string quest = "The Drowned Bell";
                    int stage = 2;
                    Console.WriteLine("Quest: {quest} ({stage} of 3)");
                    """,
                ExpectedOutput = "Quest: The Drowned Bell (2 of 3)",
                MustContain = ["$\""],
                Hint = "Braces only become holes in an interpolated string. What marks a string as interpolated?",
                Solution = """
                    string quest = "The Drowned Bell";
                    int stage = 2;
                    Console.WriteLine($"Quest: {quest} ({stage} of 3)");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Shout it",
                Prompt = "Print the battle cry in capitals, followed by `!`: `FOR EMBERWATCH!`. Call `ToUpper()` inside the hole.",
                StarterCode = """
                    string cry = "For Emberwatch";
                    Console.WriteLine($"{cry}!");
                    """,
                ExpectedOutput = "FOR EMBERWATCH!",
                MustContain = [".ToUpper()}"],
                MustNotContain = ["FOR EMBERWATCH"],
                Hint = "A hole can hold a method call, not just a name. ToUpper gives back the text in capitals.",
                Solution = """
                    string cry = "For Emberwatch";
                    Console.WriteLine($"{cry.ToUpper()}!");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Braces you can see",
                Prompt = "The help text shows a placeholder in braces. With one interpolated string, print `Say {name} to call your companion. Your companion is Tamsin.`, where `{name}` appears exactly like that and `Tamsin` comes from `companion`.",
                StarterCode = """
                    string companion = "Tamsin";
                    // Print the help text.
                    """,
                ExpectedOutput = "Say {name} to call your companion. Your companion is Tamsin.",
                MustContain = ["{{name}}", "{companion}"],
                MustNotContain = ["is Tamsin"],
                Hint = "Doubled braces print as single braces, and a single pair is a hole.",
                Solution = """
                    string companion = "Tamsin";
                    Console.WriteLine($"Say {{name}} to call your companion. Your companion is {companion}.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Built too early",
                Prompt = "The wolf bites for 35, so this should print `Health: 85`, but it prints `Health: 120`. Fix the order so the status line is built after the bite.",
                StarterCode = """
                    int health = 120;
                    string statusLine = $"Health: {health}";
                    health -= 35;
                    Console.WriteLine(statusLine);
                    """,
                ExpectedOutput = "Health: 85",
                MustContain = ["$\""],
                MustNotContain = ["85"],
                Hint = "The hole is filled when the string is built. Move the line that builds statusLine below the bite.",
                Solution = """
                    int health = 120;
                    health -= 35;
                    string statusLine = $"Health: {health}";
                    Console.WriteLine(statusLine);
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "All about the name",
                Prompt = "With one interpolated string, print `Maelis has 6 letters, starting with M.` Use `{name.Length}` for the count and `{name[0]}` for the first letter.",
                StarterCode = """
                    string name = "Maelis";
                    // Print how many letters the name has and its first letter.
                    """,
                ExpectedOutput = "Maelis has 6 letters, starting with M.",
                MustContain = ["{name.Length}", "{name[0]}"],
                MustNotContain = ["Maelis has", "6 letters"],
                Hint = "Three holes: {name}, {name.Length} and {name[0]}.",
                Solution = """
                    string name = "Maelis";
                    Console.WriteLine($"{name} has {name.Length} letters, starting with {name[0]}.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The blow lands",
                Prompt = """
                    The bandit's blow does `blow - armour` damage, which comes off the hero's health. Print these two lines with interpolation, with no `+` and no typed numbers. The percentage is health × 100 / maxHealth, in whole numbers.

                    ```
                    The bandit's club lands - 26 damage. Your coat turns 14 of the blow.
                    Health: 124/150 (82%)
                    ```
                    """,
                StarterCode = """
                    string enemy = "bandit";
                    string weapon = "club";
                    int blow = 40;
                    int armour = 14;
                    int health = 150;
                    int maxHealth = 150;
                    // Take the damage off health, then print the two lines.
                    """,
                ExpectedOutput = "The bandit's club lands - 26 damage. Your coat turns 14 of the blow.\nHealth: 124/150 (82%)",
                MustContain = ["$\""],
                MustNotContain = ["+", "26", "124", "82", "bandit's"],
                Hint = "Work out the damage into a variable and take it off health with -= before building either line. Integer division drops the fraction, so 12400 / 150 is 82.",
                Solution = """
                    string enemy = "bandit";
                    string weapon = "club";
                    int blow = 40;
                    int armour = 14;
                    int health = 150;
                    int maxHealth = 150;

                    int damage = blow - armour;
                    health -= damage;

                    Console.WriteLine($"The {enemy}'s {weapon} lands - {damage} damage. Your coat turns {armour} of the blow.");
                    Console.WriteLine($"Health: {health}/{maxHealth} ({health * 100 / maxHealth}%)");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.3.d1",
                Prompt = "Should print `Gold: 50`. The compiler says **CS8086: A '}' character must be escaped (by doubling) in an interpolated string**.",
                BrokenCode = """
                    int gold = 50;
                    Console.WriteLine($"Gold: gold}");
                    """,
                ExpectedOutput = "Gold: 50",
                Hint = "A hole needs braces on both sides. Which one is missing?",
                Solution = """
                    int gold = 50;
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.6.3.d2",
                Prompt = "Should print `Potions: 4`. The compiler says **CS0103: The name 'potion' does not exist in the current context**.",
                BrokenCode = """
                    int potions = 4;
                    Console.WriteLine($"Potions: {potion}");
                    """,
                ExpectedOutput = "Potions: 4",
                Hint = "A hole is ordinary code, so the name inside it must match the variable exactly.",
                Solution = """
                    int potions = 4;
                    Console.WriteLine($"Potions: {potions}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the `$` before a string do?",
                null,
                ["Turns each { } into a hole that's filled with a value", "Marks the string as an amount of money", "Makes the string a constant", "Lets the string span several lines"],
                0,
                "Without the $, braces are just characters. With it, they're holes."),
            new QuizQuestion(
                "With `int a = 1;` and `int b = 2;`, what is `$\"{a}{b}\"`?",
                null,
                ["\"12\"", "\"3\"", "\"1 2\"", "\"{a}{b}\""],
                0,
                "Each hole becomes text, and the texts sit side by side. {a + b} would add them."),
            new QuizQuestion(
                "How do you show a real `{` in an interpolated string?",
                null,
                ["Double it: {{", "Put a backslash before it: \\{", "Put it in single quotes: '{'", "You can't"],
                0,
                "{{ prints {, and }} prints }."),
            new QuizQuestion(
                "A string is built with `$\"HP {hp}\"`, then `hp` changes. What does the string hold?",
                null,
                ["The old value: the hole was filled when the string was built", "The new value", "The text {hp}", "Nothing: it becomes null"],
                0,
                "An interpolated string is built once, when its line runs. Build it again to see the new value."),
            new QuizQuestion(
                "Which of these can go inside a hole?",
                null,
                ["Any expression with a value, such as gold - cost or name.ToUpper()", "Only a variable's name", "Only strings", "Only numbers"],
                0,
                "Variables, maths, method calls, properties, indexes and comparisons all work."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.3.c1", "What is string interpolation?", "A string that starts with $, whose {holes} are filled with values: $\"Gold: {gold}\". It reads like the finished text."),
            new RecapCard("1.6.3.c2", "What can go in a hole?", "Any expression with a value: a variable, maths like {hit - armour}, or a call like {name.ToUpper()}."),
            new RecapCard("1.6.3.c3", "How do you print a literal brace in $\"...\"?", "Double it: {{ prints { and }} prints }."),
            new RecapCard("1.6.3.c4", "What happens if you forget the $?", "No error: the braces print as they are, like Hero: {hero}."),
        ],
    };

    private static LessonContent FormatStrings() => new()
    {
        LessonId = "1.6.4",
        Concept = """
            A number can be shown many ways. 1234.5 might need to appear as `1,234.50`, `1234.5` or `1,235`. A room number might need to be `007`. A **format string** is a short code that tells a value exactly how to turn itself into text.

            It goes after a colon inside a hole, or into `ToString`:

            ```
            Console.WriteLine($"Vault: {gold:N0} gold");
            Console.WriteLine(averageHit.ToString("F1"));
            ```

            Think of a scribe copying numbers into a ledger. You don't hand them a number and hope. You say "two decimal places", "commas between the thousands" or "three digits, with zeros in front". The format string is that instruction.

            **Standard formats** are a letter, usually followed by a number called the **precision**:

            - `F2`: fixed decimal places. 3.14159 becomes `3.14`. `F0` shows none.
            - `N0`, `N2`: like F, plus separators between thousands. 1234567 with `N0` is `1,234,567`.
            - `D3`: whole numbers only, padded with zeros to at least 3 digits. 7 becomes `007`.
            - `X` and `B`: hex and binary (lesson 1.4.8).
            - `C` and `P`: currency and percent, laid out the way the culture does it. `C` shows dollars in Sharpen's US English, which is wrong for gold, so games rarely use it.

            **Custom formats** are built from symbols when no standard one fits:

            - `0` means "a digit here, or a 0 if there isn't one": `000` turns 7 into `007`, and `0.00` turns 2.5 into `2.50`.
            - `#` means "a digit here, if there is one": `0.##` shows up to two decimal places, so 2.5 is `2.5` and 3 is `3`.
            - `,` between digit symbols adds thousand separators: `#,##0`.
            - `%` multiplies by 100 and adds a percent sign: `0%` turns 0.75 into `75%`.
            - `;` splits the format into sections for positive, negative and zero values: `+0;-0;0` shows `+3`, `-2` and `0`, which is perfect for stat changes.
            - Other characters, such as spaces and most letters, are copied as they are.

            **Rounding.** When a format drops digits, it rounds to the nearest. The variable itself doesn't change: only the text does.

            **Dates.** A date and time is a `DateTime` (unit 1.13). `new DateTime(2026, 10, 31, 21, 5, 0)` makes 9:05 pm on 31 October 2026. Its custom formats are letters: `yyyy` the year, `MM` the month's number, `MMM` and `MMMM` its name, `dd` the day, `ddd` and `dddd` the day's name, `HH` the hour from 0 to 23, `h` the hour from 1 to 12, `mm` minutes, `ss` seconds and `tt` AM or PM. **Case matters:** `MM` is months and `mm` is minutes.

            **Common errors:**

            - A **FormatException** while the program runs: the format doesn't fit the value, such as `D2` for a double. A format string is only text to the compiler, so it can't check it for you.
            - **CS8088: A format specifier may not contain trailing whitespace**: a space before the closing brace, as in `{gold:N0 }`.
            - Wrong output with no error at all: `mm` where you meant `MM`, or `hh` where you meant `HH`.
            """,
        UnderTheHood = """
            Numbers and dates know how to format themselves. They have a `ToString(format, provider)` method from the **IFormattable** interface (lesson 2.8.8): the format is your string, like `"N2"`, and the provider supplies the culture's rules. A hole like `{gold:N0}` and a call like `gold.ToString("N0")` follow exactly the same rules, with the current culture.

            The culture is a `CultureInfo` (lesson 1.12.7), and it's where all the local details live: the decimal point, the thousands separator, the currency symbol, the names of the months and days, and whether a percent sign has a space before it. That's why the standard formats `C` and `P`, and standard date formats like `d`, look different from country to country. Sharpen runs programs in US English, so every check sees the same text. When output must be identical everywhere, as in a save file, format with `CultureInfo.InvariantCulture`, a fixed culture that belongs to no country. It needs `using System.Globalization;`.

            A format string is plain text that's only read while the program runs. The compiler can't know that `"D2"` makes no sense for a double, so you find out from a **FormatException**. In a hole, the compiler does work out where the format starts and ends, which is how it can report CS8088 for a stray space, but it never checks what the format means.

            Details that catch people out:

            - A date format of a single letter is always a standard format. `{date:d}` is the culture's short date, not the day's number. For the day on its own, write `{date:%d}`.
            - In date formats, `/` and `:` stand for the culture's date and time separators. In US English, they're `/` and `:` anyway.
            - Rounding works on the value the variable really holds. A double holds a binary approximation (lesson 1.5.6), so a value that looks like it ends in exactly 5 may round either way. When every digit matters, as with prices, use decimal.
            - Padding never cuts. 12345 with `D3` is still `12345`.
            """,
        Examples =
        [
            new WorkedExample(
                "Numbers, dressed for the player",
                """
                double averageHit = 17.4567;
                int goldInVault = 1234567;
                int roomNumber = 7;
                double restedBonus = 0.75;

                Console.WriteLine($"Average hit: {averageHit:F1}");
                Console.WriteLine($"Average hit: {averageHit:F2}");
                Console.WriteLine($"Vault: {goldInVault:N0} gold");
                Console.WriteLine($"Room {roomNumber:D3}");
                Console.WriteLine($"Rested bonus: {restedBonus:0%}");
                Console.WriteLine(averageHit.ToString("F0"));
                """,
                """
                The same kinds of value, each shown the way a player wants to read it.

                - `F1` keeps one decimal place and rounds: `17.5`. `F2` keeps two: `17.46`.
                - `N0` adds separators and drops decimals: `Vault: 1,234,567 gold`.
                - `D3` pads with zeros: `Room 007`.
                - The custom format `0%` multiplies by 100: `Rested bonus: 75%`.
                - `ToString("F0")` does the same job outside a hole: `17`.

                `averageHit` still holds 17.4567 at the end. Formatting only changes the text. Try `N2` on `goldInVault` to see `1,234,567.00`.
                """),
            new WorkedExample(
                "Custom patterns",
                """
                int zone = 4;
                int quest = 12;
                int mightChange = 3;
                int finesseChange = -2;
                int loreChange = 0;
                double weight = 2.5;

                Console.WriteLine($"Quest Z{zone:00}-Q{quest:000}");
                Console.WriteLine($"Might {mightChange:+0;-0;0}");
                Console.WriteLine($"Finesse {finesseChange:+0;-0;0}");
                Console.WriteLine($"Lore {loreChange:+0;-0;0}");
                Console.WriteLine($"Weight: {weight:0.##} kg");
                Console.WriteLine($"Weight: {weight:0.00} kg");
                """,
                """
                - Quest IDs tell the truth: zone 4, quest 12 is `Quest Z04-Q012`. `00` and `000` pad with zeros, just like `D2` and `D3`.
                - `+0;-0;0` has three sections. A positive value uses the first, so 3 prints `+3`. A negative value uses the second, which shows the number without its own sign, so the `-` in the pattern supplies it: `-2`. Zero uses the third: `0`.
                - `0.##` shows decimals only when they're there: `Weight: 2.5 kg`. `0.00` always shows two: `Weight: 2.50 kg`.

                Try changing `weight` to 3 and see which line changes.
                """),
            new WorkedExample(
                "Dates and times",
                """
                DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);

                Console.WriteLine($"{festival:yyyy-MM-dd}");
                Console.WriteLine($"{festival:dddd d MMMM yyyy}");
                Console.WriteLine($"{festival:ddd dd MMM}");
                Console.WriteLine($"{festival:HH:mm}");
                Console.WriteLine($"{festival:h:mm tt}");
                """,
                """
                `new DateTime(2026, 10, 31, 21, 5, 0)` makes a date and time: the year, month, day, hour, minute and second. Lesson 2.1.3 explains `new`, and unit 1.13 covers dates in depth.

                - `yyyy-MM-dd` gives `2026-10-31`, a layout that sorts properly as text.
                - `dddd d MMMM yyyy` spells it out: `Saturday 31 October 2026`.
                - `ddd dd MMM` shortens the names: `Sat 31 Oct`.
                - `HH:mm` is the 24-hour clock: `21:05`. Everything after the first colon in a hole is the format, so the colon in the middle is fine.
                - `h:mm tt` is the 12-hour clock: `9:05 PM`.

                Change `MM` to `mm` in the first line and run it: you get the minutes, `2026-05-31`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                double ratio = 3.14159;
                Console.WriteLine($"{ratio:F2}");
                """,
                "What does this print?",
                ["3.14", "3.14159", "3.1", "3"],
                0,
                "F2 keeps exactly two decimal places, rounding the rest away."),
            new PredictQuestion(
                """
                int room = 5;
                Console.WriteLine($"Room {room:D3}");
                """,
                "What does this print?",
                ["Room 005", "Room 5.000", "Room 500", "Room 5"],
                0,
                "D3 pads a whole number with zeros at the front until it has at least 3 digits."),
            new PredictQuestion(
                """
                DateTime dawn = new DateTime(2026, 6, 21, 5, 30, 0);
                Console.WriteLine($"{dawn:yyyy-mm-dd}");
                """,
                "What does this print?",
                ["2026-30-21", "2026-06-21", "2026-6-21", "An error"],
                0,
                "Lower-case mm is minutes, and the time is 5:30. Months are MM."),
            new PredictQuestion(
                """
                double stamina = 2.5;
                Console.WriteLine(stamina.ToString("D2"));
                """,
                "What happens?",
                ["It crashes with a FormatException", "It prints 02.5", "It prints 2.50", "It doesn't compile"],
                0,
                "D only works for whole numbers. The compiler doesn't read format strings, so the problem only shows up when the program runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Two decimal places",
                Prompt = "This prints `Average damage: 18.666666666666668`. Add a format to the hole so it prints `Average damage: 18.67`.",
                StarterCode = """
                    double totalDamage = 56;
                    int hits = 3;
                    Console.WriteLine($"Average damage: {totalDamage / hits}");
                    """,
                ExpectedOutput = "Average damage: 18.67",
                MustContain = ["F2"],
                MustNotContain = ["18.67"],
                Hint = "Inside the braces, put a colon after the expression, then the format for two decimal places.",
                Solution = """
                    double totalDamage = 56;
                    int hits = 3;
                    Console.WriteLine($"Average damage: {totalDamage / hits:F2}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Commas for the thousands",
                Prompt = "Big numbers are hard to read. Format the gold with separators and no decimals, so it prints `Gold earned: 1,250,400`.",
                StarterCode = """
                    int goldEarned = 1250400;
                    Console.WriteLine($"Gold earned: {goldEarned}");
                    """,
                ExpectedOutput = "Gold earned: 1,250,400",
                MustContain = ["N0"],
                MustNotContain = ["1,250,400"],
                Hint = "N adds separators, and the precision after it is the number of decimal places.",
                Solution = """
                    int goldEarned = 1250400;
                    Console.WriteLine($"Gold earned: {goldEarned:N0}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Room numbers",
                Prompt = "The inn's room numbers always have three digits. Use `D3` so the program prints `Room 007` and `Room 042`.",
                StarterCode = """
                    int firstRoom = 7;
                    int secondRoom = 42;
                    Console.WriteLine($"Room {firstRoom}");
                    Console.WriteLine($"Room {secondRoom}");
                    """,
                ExpectedOutput = "Room 007\nRoom 042",
                MustContain = [":D3}"],
                MustNotContain = ["007", "042"],
                Hint = "The D format pads a whole number with zeros at the front. The number after the D is how many digits to show.",
                Solution = """
                    int firstRoom = 7;
                    int secondRoom = 42;
                    Console.WriteLine($"Room {firstRoom:D3}");
                    Console.WriteLine($"Room {secondRoom:D3}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Format with ToString",
                Prompt = "Format `restedXp` with `ToString(\"F1\")` before joining it to the label, so the program prints `Rested XP: 412.9`.",
                StarterCode = """
                    double restedXp = 412.875;
                    string shown = restedXp.ToString();
                    Console.WriteLine("Rested XP: " + shown);
                    """,
                ExpectedOutput = "Rested XP: 412.9",
                MustContain = [".ToString(\"F1\")"],
                MustNotContain = ["412.9"],
                Hint = "ToString takes the same format strings as a hole. Put \"F1\" in its brackets.",
                Solution = """
                    double restedXp = 412.875;
                    string shown = restedXp.ToString("F1");
                    Console.WriteLine("Rested XP: " + shown);
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Quest IDs",
                Prompt = "A quest ID has a two-digit zone and a three-digit quest number. Pad both with zeros using formats, so the program prints `Z04-Q012` and `Z11-Q105`.",
                StarterCode = """
                    int zone = 4;
                    int quest = 12;
                    Console.WriteLine($"Z{zone}-Q{quest}");

                    zone = 11;
                    quest = 105;
                    Console.WriteLine($"Z{zone}-Q{quest}");
                    """,
                ExpectedOutput = "Z04-Q012\nZ11-Q105",
                MustNotContain = ["Z04", "Q012", "\"0"],
                Hint = "D2 pads to two digits and D3 to three. A number that's already long enough is left alone.",
                Solution = """
                    int zone = 4;
                    int quest = 12;
                    Console.WriteLine($"Z{zone:D2}-Q{quest:D3}");

                    zone = 11;
                    quest = 105;
                    Console.WriteLine($"Z{zone:D2}-Q{quest:D3}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Signed stat changes",
                Prompt = "An item's tooltip shows each stat change with its sign. Use the custom format `+0;-0;0` so the program prints `+3 Might`, `-2 Finesse` and `0 Lore`.",
                StarterCode = """
                    int mightChange = 3;
                    int finesseChange = -2;
                    int loreChange = 0;
                    Console.WriteLine($"{mightChange} Might");
                    Console.WriteLine($"{finesseChange} Finesse");
                    Console.WriteLine($"{loreChange} Lore");
                    """,
                ExpectedOutput = "+3 Might\n-2 Finesse\n0 Lore",
                MustContain = ["+0;-0;0"],
                Hint = "The format goes after a colon in each hole. Its three sections are for positive, negative and zero values, and the negative section shows the number without its sign, so the - in the pattern supplies it.",
                Solution = """
                    int mightChange = 3;
                    int finesseChange = -2;
                    int loreChange = 0;
                    Console.WriteLine($"{mightChange:+0;-0;0} Might");
                    Console.WriteLine($"{finesseChange:+0;-0;0} Finesse");
                    Console.WriteLine($"{loreChange:+0;-0;0} Lore");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The festival",
                Prompt = "Format the festival's date and time so the program prints `Festival: Saturday 31 October 2026` and `Lanterns lit at 21:05`.",
                StarterCode = """
                    DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);
                    // Print the date with the day's and month's names, then the time on the 24-hour clock.
                    """,
                ExpectedOutput = "Festival: Saturday 31 October 2026\nLanterns lit at 21:05",
                MustContain = ["dddd", "MMMM", "HH:mm"],
                MustNotContain = ["Saturday", "October", "21:05"],
                Hint = "dddd is the day's name, d the day's number, MMMM the month's name and yyyy the year. HH:mm is hours and minutes on the 24-hour clock.",
                Solution = """
                    DateTime festival = new DateTime(2026, 10, 31, 21, 5, 0);
                    Console.WriteLine($"Festival: {festival:dddd d MMMM yyyy}");
                    Console.WriteLine($"Lanterns lit at {festival:HH:mm}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The shop ledger",
                Prompt = """
                    Print the shop's ledger entry exactly like this, using a format for every value and typing none of the values:

                    ```
                    Item #009
                    Weight: 3.46 kg
                    Price: 12,480 gold
                    Guild discount: 15%
                    Restocked: Thu 24 Dec, 08:00
                    ```
                    """,
                StarterCode = """
                    int itemNumber = 9;
                    double weight = 3.456;
                    int price = 12480;
                    double guildDiscount = 0.15;
                    DateTime restocked = new DateTime(2026, 12, 24, 8, 0, 0);
                    // Print the five lines.
                    """,
                ExpectedOutput = "Item #009\nWeight: 3.46 kg\nPrice: 12,480 gold\nGuild discount: 15%\nRestocked: Thu 24 Dec, 08:00",
                MustNotContain = ["009", "3.46", "12,480", "15%", "Thu", "Dec", "08:00"],
                Hint = "You need five different formats: three digits, two decimals, separators, a percentage that multiplies by 100, and a date pattern with short names. In a date format, a comma and a space are copied as they are.",
                Solution = """
                    int itemNumber = 9;
                    double weight = 3.456;
                    int price = 12480;
                    double guildDiscount = 0.15;
                    DateTime restocked = new DateTime(2026, 12, 24, 8, 0, 0);

                    Console.WriteLine($"Item #{itemNumber:D3}");
                    Console.WriteLine($"Weight: {weight:F2} kg");
                    Console.WriteLine($"Price: {price:N0} gold");
                    Console.WriteLine($"Guild discount: {guildDiscount:0%}");
                    Console.WriteLine($"Restocked: {restocked:ddd dd MMM, HH:mm}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.4.d1",
                Prompt = "Should print `Arrived: 18/04/2026`, but it prints `Arrived: 18/45/2026`. There's no error.",
                BrokenCode = """
                    DateTime arrival = new DateTime(2026, 4, 18, 14, 45, 0);
                    Console.WriteLine($"Arrived: {arrival:dd/mm/yyyy}");
                    """,
                ExpectedOutput = "Arrived: 18/04/2026",
                Hint = "45 is the number of minutes. Which letter case means months?",
                Solution = """
                    DateTime arrival = new DateTime(2026, 4, 18, 14, 45, 0);
                    Console.WriteLine($"Arrived: {arrival:dd/MM/yyyy}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.6.4.d2",
                Prompt = "Should print `Stamina: 07.5`. It crashes with a **FormatException**, because `D` only works for whole numbers. Use a custom format instead.",
                BrokenCode = """
                    double stamina = 7.5;
                    Console.WriteLine($"Stamina: {stamina:D2}");
                    """,
                ExpectedOutput = "Stamina: 07.5",
                Hint = "In a custom format, each 0 is a digit that's always shown. You need two before the point and one after.",
                Solution = """
                    double stamina = 7.5;
                    Console.WriteLine($"Stamina: {stamina:00.0}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.6.4.d3",
                Prompt = "Should print `Gold: 4,500`. The compiler says **CS8088: A format specifier may not contain trailing whitespace**.",
                BrokenCode = """
                    int gold = 4500;
                    Console.WriteLine($"Gold: {gold:N0 }");
                    """,
                ExpectedOutput = "Gold: 4,500",
                Hint = "Everything between the colon and the closing brace is the format, spaces included.",
                Solution = """
                    int gold = 4500;
                    Console.WriteLine($"Gold: {gold:N0}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which format prints 1234.5 as `1,234.50`?",
                null,
                ["N2", "F2", "D2", "0.00"],
                0,
                "N adds thousand separators and 2 sets two decimal places. F2 gives 1234.50, and D2 throws for a double."),
            new QuizQuestion(
                "In a date format, what's the difference between `MM` and `mm`?",
                null,
                ["MM is the month and mm is the minutes", "There's no difference", "MM is the minutes and mm is the month", "MM is the month's name and mm its number"],
                0,
                "Case matters in date formats. Mixing them up gives the wrong number with no error."),
            new QuizQuestion(
                "What does `{7:D3}` put in an interpolated string?",
                null,
                ["007", "7.000", "700", "7"],
                0,
                "D3 pads a whole number with zeros at the front to at least 3 digits."),
            new QuizQuestion(
                "When do you find out that a format doesn't fit its value, like `D2` for a double?",
                null,
                ["When the program runs: it throws a FormatException", "When it compiles: error CS0029", "Never: the number prints unformatted", "When the file is saved"],
                0,
                "The compiler treats a format string as plain text, so it can't check it. The value finds out when it tries to use it."),
            new QuizQuestion(
                "What does the custom format `0.##` show for 2.5?",
                null,
                ["2.5", "2.50", "02.5", "3"],
                0,
                "# shows a digit only when there's one to show, so there's no trailing zero."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.4.c1", "F2, N0 and D3?", "F2: two decimal places. N0: no decimals, with thousand separators. D3: a whole number padded with zeros to 3 digits."),
            new RecapCard("1.6.4.c2", "Where does a format string go?", "After a colon in a hole, {price:F2}, or into ToString: price.ToString(\"F2\")."),
            new RecapCard("1.6.4.c3", "0 vs # in a custom format?", "0 always shows a digit, padding with zeros. # shows a digit only if there is one. 0.## gives up to two decimal places."),
            new RecapCard("1.6.4.c4", "MM, mm, HH and hh in a date format?", "MM is the month and mm the minutes. HH is the hour from 00 to 23, and hh the hour from 01 to 12."),
        ],
    };

    private static LessonContent AlignmentAndCompositeFormatting() => new()
    {
        LessonId = "1.6.5",
        Concept = """
            Interpolation puts values where they belong in a sentence. Two more tools finish the job: **composite formatting**, which keeps the pattern and the values apart, and **alignment**, which lines text up in columns.

            **Composite formatting.** A **composite format string** has numbered **placeholders** instead of holes: `{0}` for the first value after it, `{1}` for the second, and so on. `string.Format` fills them in and gives back the string, and `Console.WriteLine` and `Console.Write` accept the same pattern directly:

            ```
            string line = string.Format("{0} strikes the {1} for {2} damage.", hero, monster, damage);
            Console.WriteLine("{0} strikes the {1} for {2} damage.", hero, monster, damage);
            ```

            The rules for placeholders:

            - The numbers start at 0, like indexes.
            - A placeholder can be used more than once, and in any order: `"{1} before {0}"`.
            - Every placeholder needs a value. `{2}` with only two values is a **FormatException** when the program runs.
            - A format goes after a colon, just as in a hole: `{0:N0}`.
            - `{{` and `}}` are literal braces, as in interpolation.

            This explains the comma trap from lesson 1.6.1: `Console.WriteLine("Gold: ", gold)` is composite formatting with no `{0}`, so `gold` has nowhere to go.

            **Which to use.** Use interpolation for almost everything: the values sit where they're used, and the compiler checks them. Composite formatting earns its place when the pattern is data rather than code: one `const` pattern shared by every row of a table, a message read from a file, or a log message template (lesson 4.9.6).

            **Alignment.** A number after a comma sets a minimum **width**, and the value is padded with spaces to fill it:

            - `{0,8}` or `{gold,8}`: at least 8 characters, **right-aligned**, so the spaces go on the left.
            - `{0,-8}` or `{name,-8}`: at least 8 characters, **left-aligned**, so the spaces go on the right.
            - With a format too, the width comes first: `{gold,8:N0}`.

            Think of a ledger with ruled columns. Names start at the left edge of their column. Numbers end at the right edge of theirs, so units sit under units and hundreds under hundreds, and you can compare them at a glance. That's the usual rule for tables: **text left, numbers right**.

            **A width is a minimum, not a limit.** Text longer than the width is printed in full, and it pushes the rest of the line along. Choose widths that fit your longest value.

            **Common errors:**

            - A **FormatException** while the program runs: a placeholder number with no value, or a stray `{` or `}` in a composite format string.
            - `Console.WriteLine("{0}")` with no values after it isn't treated as a pattern at all, so it prints `{0}` as it is.
            - In an interpolated string, the width must be a constant, such as `8` or a `const int`. A variable there won't compile.
            """,
        UnderTheHood = """
            `string.Format` reads its pattern every time it runs. It walks along the text copying characters, and at each `{` it reads a placeholder: the number, an optional comma and width, then an optional colon and format, up to the `}`. It formats the value just as a hole would (lesson 1.6.4), pads it to the width, and carries on. A mistake in the pattern is only found when this reading reaches it, which is why it's an exception rather than a compiler error.

            The values are passed as `object`, the type every other type can be stored as (lesson 2.6.9). Storing an int as an object wraps it in a small box on the heap, which is called **boxing** (lesson 2.9.10). It's cheap but not free, and it's one reason interpolation, which the compiler turns into direct calls, is usually faster. When the same pattern is used many times, .NET 8 and later can read it once with `CompositeFormat.Parse`, from `System.Text`, and reuse the result.

            Alignment is just padding. A width of 8 with a 5-character value adds 3 spaces: on the left for a positive width, on the right for a negative one. Strings can do the same by themselves with `PadLeft` and `PadRight` (lesson 1.12.5).

            Columns only line up when every character is the same width, in a **monospaced** font like the one in Sharpen's console. Widths also count chars, not the symbols you see: an emoji is 2 chars (lesson 1.3.7), so a column with emoji in it can drift.

            Unit 5.4 builds on all of this for game screens: columns, tables, boxes and the state line.
            """,
        Examples =
        [
            new WorkedExample(
                "Numbered placeholders",
                """
                string hero = "Edda";
                string monster = "cave bat";
                int damage = 12;

                string line = string.Format("{0} strikes the {1} for {2} damage.", hero, monster, damage);
                Console.WriteLine(line);

                Console.WriteLine("The {1} takes {2} damage. {0} grins.", hero, monster, damage);
                Console.WriteLine("{0}! {0}! {0}!", "Charge");
                """,
                """
                - `string.Format` fills `{0}`, `{1}` and `{2}` with the three values in order, and gives back the string: `Edda strikes the cave bat for 12 damage.`
                - `Console.WriteLine` takes the same kind of pattern directly. The placeholders can come in any order, because each number points at a value: `The cave bat takes 12 damage. Edda grins.`
                - One value can fill several placeholders: `Charge! Charge! Charge!`

                Change `{2}` in the first pattern to `{3}` and run it: there's no fourth value, so it crashes with a FormatException.
                """),
            new WorkedExample(
                "Lining up an inventory",
                """
                const string Row = "{0,-12}{1,5}{2,8}";

                Console.WriteLine(Row, "Item", "Qty", "Gold");
                Console.WriteLine(Row, "Torch", 4, 8);
                Console.WriteLine(Row, "Rope", 1, 15);
                Console.WriteLine(Row, "Iron sword", 1, 1250);
                """,
                """
                One pattern, stored once as a `const`, shapes every row. That's composite formatting at its best: the pattern is data, shared by four calls.

                - `{0,-12}`: the name, left-aligned in 12 characters.
                - `{1,5}`: the quantity, right-aligned in 5.
                - `{2,8}`: the gold, right-aligned in 8.

                ```
                Item          Qty    Gold
                Torch           4       8
                Rope            1      15
                Iron sword      1    1250
                ```

                The headers follow the same widths, so they sit over their columns. Try `{2,8:N0}` to get `1,250`, and `{0,12}` to see the names jammed against the right.
                """),
            new WorkedExample(
                "Alignment in a hole",
                """
                string hero = "Corwen";
                string title = "Corwen the Unbowed";
                int might = 14;
                int lore = 9;
                int gold = 2350;

                Console.WriteLine($"[{hero,10}]");
                Console.WriteLine($"[{hero,-10}]");
                Console.WriteLine($"[{title,10}]");
                Console.WriteLine($"Might {might,4}");
                Console.WriteLine($"Lore  {lore,4}");
                Console.WriteLine($"Gold  {gold,6:N0}");
                """,
                """
                Interpolation takes the same width after a comma. The brackets show where the padding goes.

                - `[    Corwen]`: 10 wide, right-aligned, so 4 spaces go in front.
                - `[Corwen    ]`: left-aligned, so the spaces go after.
                - `[Corwen the Unbowed]`: 18 characters don't fit in 10, so nothing is cut. The width is only a minimum.
                - `Might   14` and `Lore     9`: the labels are padded by hand to the same length, and the numbers line up on the right.
                - `Gold   2,350`: width first, then format, so `2,350` is padded to 6.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("{1} and {0}", "salt", "iron");
                """,
                "What does this print?",
                ["iron and salt", "salt and iron", "{1} and {0}", "A FormatException"],
                0,
                "{1} is the second value and {0} the first, whatever order the placeholders are written in."),
            new PredictQuestion(
                """
                int gold = 42;
                Console.WriteLine($"[{gold,5}]");
                """,
                "What does this print?",
                ["[   42]", "[42   ]", "[00042]", "[42]"],
                0,
                "A positive width right-aligns: 42 is padded with 3 spaces on the left to fill 5 characters."),
            new PredictQuestion(
                """
                Console.WriteLine("{0} and {1}", "bread");
                """,
                "What happens?",
                ["It crashes with a FormatException", "It prints bread and", "It prints bread and {1}", "It doesn't compile"],
                0,
                "{1} asks for a second value that isn't there. The pattern is only read when the program runs, so the compiler can't catch it."),
            new PredictQuestion(
                """
                string monster = "Basilisk";
                Console.WriteLine($"[{monster,4}]");
                """,
                "What does this print?",
                ["[Basilisk]", "[Basi]", "[lisk]", "An error, because the name is too long"],
                0,
                "A width is a minimum. Longer text is printed in full."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Fill the placeholders",
                Prompt = "Rewrite this with composite formatting: one pattern with `{0}`, `{1}` and `{2}`, and the three values after it, with no `+` and no `$`. It should still print `Fenwick pays 1 gold for a night at the Gilded Flagon.`",
                StarterCode = """
                    string hero = "Fenwick";
                    int cost = 1;
                    string inn = "Gilded Flagon";
                    Console.WriteLine(hero + " pays " + cost + " gold for a night at the " + inn + ".");
                    """,
                ExpectedOutput = "Fenwick pays 1 gold for a night at the Gilded Flagon.",
                MustContain = ["{0}", "{1}", "{2}"],
                MustNotContain = ["+", "$"],
                Hint = "Console.WriteLine can take the pattern first, then hero, cost and inn, separated by commas.",
                Solution = """
                    string hero = "Fenwick";
                    int cost = 1;
                    string inn = "Gilded Flagon";
                    Console.WriteLine("{0} pays {1} gold for a night at the {2}.", hero, cost, inn);
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Say it twice",
                Prompt = "The gate guard repeats the password. Rewrite the line as a composite format string that uses `{0}` twice, and pass `password` only once. It should print `Password: Thornwick. I said, Thornwick!`",
                StarterCode = """
                    string password = "Thornwick";
                    Console.WriteLine("Password: " + password + ". I said, " + password + "!");
                    """,
                ExpectedOutput = "Password: Thornwick. I said, Thornwick!",
                MustContain = ["{0}"],
                MustNotContain = ["+", "$", "{1}"],
                Hint = "Both places where the password appears can point at the same value: {0}.",
                Solution = """
                    string password = "Thornwick";
                    Console.WriteLine("Password: {0}. I said, {0}!", password);
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Right-align the hits",
                Prompt = """
                    Give each number a width of 5 in its hole, so the digits line up on the right:

                    ```
                    Hit     7
                    Hit    23
                    Hit   105
                    ```
                    """,
                StarterCode = """
                    int first = 7;
                    int second = 23;
                    int third = 105;
                    Console.WriteLine($"Hit {first}");
                    Console.WriteLine($"Hit {second}");
                    Console.WriteLine($"Hit {third}");
                    """,
                ExpectedOutput = "Hit     7\nHit    23\nHit   105",
                MustContain = [",5}"],
                MustNotContain = ["Hit  "],
                Hint = "A width goes after a comma inside the braces: {first,5}. A positive width right-aligns.",
                Solution = """
                    int first = 7;
                    int second = 23;
                    int third = 105;
                    Console.WriteLine($"Hit {first,5}");
                    Console.WriteLine($"Hit {second,5}");
                    Console.WriteLine($"Hit {third,5}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Line up the party",
                Prompt = """
                    Left-align each companion's name in a width of 10, so their roles line up in a column:

                    ```
                    Tamsin    guardian
                    Edda      cleric
                    Fenwick   ranger
                    ```
                    """,
                StarterCode = """
                    string first = "Tamsin";
                    string second = "Edda";
                    string third = "Fenwick";
                    Console.WriteLine($"{first} guardian");
                    Console.WriteLine($"{second} cleric");
                    Console.WriteLine($"{third} ranger");
                    """,
                ExpectedOutput = "Tamsin    guardian\nEdda      cleric\nFenwick   ranger",
                MustContain = [",-10}"],
                Hint = "A negative width left-aligns: {first,-10}. The padding replaces the space before the role, so remove that space.",
                Solution = """
                    string first = "Tamsin";
                    string second = "Edda";
                    string third = "Fenwick";
                    Console.WriteLine($"{first,-10}guardian");
                    Console.WriteLine($"{second,-10}cleric");
                    Console.WriteLine($"{third,-10}ranger");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Finish the inventory",
                Prompt = """
                    Finish the table: give the gold column in `Row` the format `N0`, and print a line of 24 dashes under the header. It should print:

                    ```
                    Item          Qty   Gold
                    ------------------------
                    Torch           4      8
                    Rope            1     15
                    Iron sword      1  1,250
                    ```
                    """,
                StarterCode = """
                    const string Header = "{0,-12}{1,5}{2,7}";
                    const string Row = "{0,-12}{1,5}{2,7}";

                    Console.WriteLine(Header, "Item", "Qty", "Gold");
                    Console.WriteLine(Row, "Torch", 4, 8);
                    Console.WriteLine(Row, "Rope", 1, 15);
                    Console.WriteLine(Row, "Iron sword", 1, 1250);
                    """,
                ExpectedOutput = "Item          Qty   Gold\n------------------------\nTorch           4      8\nRope            1     15\nIron sword      1  1,250",
                MustContain = ["{2,7:N0}"],
                MustNotContain = ["1,250"],
                Hint = "In a placeholder, the width comes first and the format goes after a colon. The table is 12 + 5 + 7 = 24 characters wide.",
                Solution = """
                    const string Header = "{0,-12}{1,5}{2,7}";
                    const string Row = "{0,-12}{1,5}{2,7:N0}";

                    Console.WriteLine(Header, "Item", "Qty", "Gold");
                    Console.WriteLine("------------------------");
                    Console.WriteLine(Row, "Torch", 4, 8);
                    Console.WriteLine(Row, "Rope", 1, 15);
                    Console.WriteLine(Row, "Iron sword", 1, 1250);
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The comma trap, explained",
                Prompt = "In lesson 1.6.1 you fixed this with `+`. Now you know why it happens: it's a composite format string with no placeholder. Keep the comma and add the placeholder, so it prints `Arrows left: 14`.",
                StarterCode = """
                    int arrows = 14;
                    Console.WriteLine("Arrows left: ", arrows);
                    """,
                ExpectedOutput = "Arrows left: 14",
                MustContain = ["{0}\", arrows"],
                MustNotContain = ["+", "$"],
                Hint = "The first value after the pattern fills {0}.",
                Solution = """
                    int arrows = 14;
                    Console.WriteLine("Arrows left: {0}", arrows);
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The gold ledger",
                Prompt = """
                    Print the session's gold ledger with one composite pattern stored in a `const`: each label left-aligned in 10, and each amount right-aligned in 8 with the format `N0`. Work out the total in code.

                    ```
                    Quests       4,500
                    Loot         3,000
                    Repairs       -350
                    Total        7,150
                    ```
                    """,
                StarterCode = """
                    int quests = 4500;
                    int loot = 3000;
                    int repairs = -350;
                    // Store the pattern in a const, then print the four lines.
                    """,
                ExpectedOutput = "Quests       4,500\nLoot         3,000\nRepairs       -350\nTotal        7,150",
                MustContain = ["const string", "{1,8:N0}"],
                MustNotContain = ["7,150", "7150", "4,500"],
                Hint = "Declare the pattern once with const string, with a width in each placeholder and N0 on the amount. Work out the total before printing, and pass each label and amount after the pattern.",
                Solution = """
                    const string Line = "{0,-10}{1,8:N0}";

                    int quests = 4500;
                    int loot = 3000;
                    int repairs = -350;
                    int total = quests + loot + repairs;

                    Console.WriteLine(Line, "Quests", quests);
                    Console.WriteLine(Line, "Loot", loot);
                    Console.WriteLine(Line, "Repairs", repairs);
                    Console.WriteLine(Line, "Total", total);
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The damage meter",
                Prompt = """
                    After the fight, show how the party did. Name is left-aligned in 10, Hits right-aligned in 5, Damage in 8, and Avg in 7 with one decimal place. The average is damage divided by hits, as a double. The dashed lines are 30 long. The Total row has no average.

                    ```
                    Name       Hits  Damage    Avg
                    ------------------------------
                    Corwen        6     142   23.7
                    Tamsin        4      88   22.0
                    Edda          9     105   11.7
                    ------------------------------
                    Total        19     335
                    ```
                    """,
                StarterCode = """
                    int corwenHits = 6;
                    int corwenDamage = 142;
                    int tamsinHits = 4;
                    int tamsinDamage = 88;
                    int eddaHits = 9;
                    int eddaDamage = 105;
                    // Print the table.
                    """,
                ExpectedOutput = "Name       Hits  Damage    Avg\n------------------------------\nCorwen        6     142   23.7\nTamsin        4      88   22.0\nEdda          9     105   11.7\n------------------------------\nTotal        19     335",
                MustContain = [":F1}"],
                MustNotContain = ["23.7", "22.0", "11.7", "19", "335"],
                Hint = "Make three patterns: one for the header, one for the rows with :F1 on the average, and one for the total with three columns. Cast the damage to double before dividing, as in lesson 1.5.2, or the fraction is lost.",
                Solution = """
                    const string Header = "{0,-10}{1,5}{2,8}{3,7}";
                    const string Row = "{0,-10}{1,5}{2,8}{3,7:F1}";
                    const string TotalRow = "{0,-10}{1,5}{2,8}";
                    const string Divider = "------------------------------";

                    int corwenHits = 6;
                    int corwenDamage = 142;
                    int tamsinHits = 4;
                    int tamsinDamage = 88;
                    int eddaHits = 9;
                    int eddaDamage = 105;

                    Console.WriteLine(Header, "Name", "Hits", "Damage", "Avg");
                    Console.WriteLine(Divider);
                    Console.WriteLine(Row, "Corwen", corwenHits, corwenDamage, (double)corwenDamage / corwenHits);
                    Console.WriteLine(Row, "Tamsin", tamsinHits, tamsinDamage, (double)tamsinDamage / tamsinHits);
                    Console.WriteLine(Row, "Edda", eddaHits, eddaDamage, (double)eddaDamage / eddaHits);
                    Console.WriteLine(Divider);
                    Console.WriteLine(TotalRow, "Total", corwenHits + tamsinHits + eddaHits, corwenDamage + tamsinDamage + eddaDamage);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.5.d1",
                Prompt = "Should print `Tamsin trusts you. Loyalty: 8`. It crashes with a **FormatException**.",
                BrokenCode = """
                    string companion = "Tamsin";
                    int loyalty = 8;
                    Console.WriteLine("{0} trusts you. Loyalty: {2}", companion, loyalty);
                    """,
                ExpectedOutput = "Tamsin trusts you. Loyalty: 8",
                Hint = "There are two values, so the placeholders can only be {0} and {1}.",
                Solution = """
                    string companion = "Tamsin";
                    int loyalty = 8;
                    Console.WriteLine("{0} trusts you. Loyalty: {1}", companion, loyalty);
                    """,
            },
            new DebugDrill
            {
                Id = "1.6.5.d2",
                Prompt = """
                    The enemy names should start at the left edge, with their health lined up on the right. Instead, the names are pushed to the right. It should print:

                    ```
                    Wolf          40
                    Cave bat      25
                    Bog wraith   110
                    ```
                    """,
                BrokenCode = """
                    const string Row = "{0,10}{1,6}";
                    Console.WriteLine(Row, "Wolf", 40);
                    Console.WriteLine(Row, "Cave bat", 25);
                    Console.WriteLine(Row, "Bog wraith", 110);
                    """,
                ExpectedOutput = "Wolf          40\nCave bat      25\nBog wraith   110",
                Hint = "A positive width right-aligns. Which sign left-aligns?",
                Solution = """
                    const string Row = "{0,-10}{1,6}";
                    Console.WriteLine(Row, "Wolf", 40);
                    Console.WriteLine(Row, "Cave bat", 25);
                    Console.WriteLine(Row, "Bog wraith", 110);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `string.Format(\"{1} {0}\", \"Ayla\", \"Vey\")` give back?",
                null,
                ["\"Vey Ayla\"", "\"Ayla Vey\"", "\"{1} {0}\"", "A FormatException"],
                0,
                "{1} is the second value and {0} the first."),
            new QuizQuestion(
                "What does `{0,-8}` do?",
                null,
                ["Left-aligns the value in at least 8 characters", "Right-aligns it in 8 characters", "Cuts it to 8 characters", "Shows 8 decimal places"],
                0,
                "A negative width left-aligns, putting the padding on the right."),
            new QuizQuestion(
                "Why are numbers in a table usually right-aligned?",
                null,
                ["So units, tens and hundreds line up and are easy to compare", "Numbers can't be left-aligned", "It takes less space", "C# requires it"],
                0,
                "Right-aligned, 7, 23 and 105 end in the same column, so their sizes are clear at a glance."),
            new QuizQuestion(
                "A value is longer than its column's width. What happens?",
                null,
                ["It's printed in full and pushes the rest of the line along", "It's cut to fit", "A FormatException", "It wraps onto the next line"],
                0,
                "A width is only a minimum. Pick widths that fit your longest value."),
            new QuizQuestion(
                "When is composite formatting a better fit than interpolation?",
                null,
                ["When the pattern is data, such as one row pattern shared by a whole table", "Always, because it's faster", "Only for numbers", "Whenever there's just one value"],
                0,
                "Interpolation is the everyday choice. A composite pattern can be stored, shared and even loaded from a file."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.5.c1", "What is a composite format string?", "A pattern with numbered placeholders, {0}, {1} and so on, filled from the values after it: string.Format(\"{0} hits {1}\", hero, foe)."),
            new RecapCard("1.6.5.c2", "{0,8} vs {0,-8}?", "Both pad to at least 8 characters. 8 right-aligns, with spaces on the left. -8 left-aligns, with spaces on the right."),
            new RecapCard("1.6.5.c3", "Alignment and a format together?", "Width first, then format: {gold,8:N0} in a hole, or {0,8:N0} in a pattern."),
            new RecapCard("1.6.5.c4", "What makes string.Format throw a FormatException?", "A placeholder with no value, such as {2} with only two values, or a stray brace in the pattern."),
        ],
    };

    private static LessonContent EscapeSequencesAndVerbatimStrings() => new()
    {
        LessonId = "1.6.6",
        Concept = """"
            Some characters can't be typed between quotes as they are. A `"` would end the string, and you can't press Enter in the middle of an ordinary string. **Escape sequences** solve this: a backslash `\` followed by a code, which together stand for one character.

            Think of the backslash as a scribe's mark that says "the next letter is an instruction, not a letter". `\n` doesn't mean a backslash and an n. It means "start a new line here".

            **The ones you'll use:**

            - `\n`: a new line.
            - `\t`: a tab, which jumps to the next tab stop. In Sharpen's console, tab stops are every 8 characters.
            - `\"`: a double quote inside a string.
            - `\'`: a single quote inside a char, as in `'\''`.
            - `\\`: one backslash.
            - `\u00E9`: the character with that Unicode code point, here é. Always exactly 4 hex digits.
            - `\U0001F409`: a code point above U+FFFF, with exactly 8 hex digits.

            Rarer ones exist too: `\0` (the character with code 0), `\r` (carriage return), `\a` (alert), `\b` (backspace), `\f`, `\v` and, since C# 13, `\e` (the escape character).

            **Three traps.** A backslash before a letter that isn't a code is an error: `"C:\Saves"` is **CS1009: Unrecognized escape sequence**, because there's no `\S`. Worse, when the letter *is* a code, there's no error at all: `"C:\new"` puts a new line where you wanted a folder name. And `\x` reads 1 to 4 hex digits, as many as it can find: `"\x41"` is "A", but `"\x41BC"` is one unexpected character, not "ABC". Prefer `\u`.

            **Verbatim strings.** Put `@` before the opening quote, and backslashes are just backslashes:

            ```
            string folder = @"C:\Games\Emberfall\saves";
            ```

            In a **verbatim string**, the only special character is the double quote, which you write twice: `@"The sign reads ""Closed."""`. A verbatim string can also span several lines, and every line break and space inside it is kept.

            **Interpolated and verbatim.** Combine the two with `$@"..."`, or `@$"..."`: `$@"C:\Saves\{hero}\slot{slot}.json"`.

            **Line endings.** `\n` is one character. `Console.WriteLine` ends its lines with `Environment.NewLine` instead, which suits the system: `\n` on Android and Linux, `\r\n` on Windows. Sharpen's checks treat them the same.

            **Common errors:**

            - **CS1009: Unrecognized escape sequence**: a backslash before a letter that isn't a code, usually in a folder path.
            - **CS1010: Newline in constant**: an ordinary string can't carry on to the next line. Use `\n`, or a verbatim or raw string (lesson 1.6.7).
            - A quote that ends the string too early, which causes a pile of confusing errors. Escape it: `\"`, or `""` in a verbatim string.
            """",
        UnderTheHood = """
            Escape sequences only exist in your source code. The compiler reads `"A\tB"` and stores three characters: A, a tab and B. At run time there's no backslash anywhere, so `"\n".Length` is 1, and so is `"\\".Length`.

            Each escape is just a way to write a character code:

            - `\n` is code 10, called **line feed**, and `\r` is code 13, **carriage return**. The names come from typewriters and teleprinters: return the print head to the start, then feed the paper up a line. Windows still ends lines with both, `\r\n`. Android, Linux and macOS use `\n` alone.
            - `\t` is code 9. How far a tab jumps is up to whatever shows the text, which is why tabbed columns go ragged once a value gets long. Alignment (lesson 1.6.5) is more reliable.
            - `\u00E9` is code point U+00E9. `\U0001F409` is above U+FFFF, so it becomes two chars, a surrogate pair (lesson 1.3.7).

            A verbatim string's line breaks are whatever your file uses, so the same code can give `\n` in one file and `\r\n` in another.

            `@` has a second job: it lets you use a keyword as a name. `int @class = 3;` declares a variable called `class`. You'll see this now and then in generated code.

            Folder paths are the classic reason for verbatim strings, but in .NET you rarely need backslashes at all. Forward slashes work as folder separators on Windows too, and `Path.Combine` (lesson 4.7.3) joins the parts of a path with the right separator for the system.
            """,
        Examples =
        [
            new WorkedExample(
                "The everyday escapes",
                """
                Console.WriteLine("Day 1\nDay 2");
                Console.WriteLine("The innkeeper says, \"Rooms are 1 gold.\"");
                Console.WriteLine("Might\t14");
                Console.WriteLine("Lore\t9");
                Console.WriteLine("Saves live in saves\\slot1");
                """,
                """
                Five lines of code, six lines of output:

                ```
                Day 1
                Day 2
                The innkeeper says, "Rooms are 1 gold."
                Might   14
                Lore    9
                Saves live in saves\slot1
                ```

                - `\n` splits the first string over two lines.
                - `\"` puts quotes inside the string without ending it.
                - `\t` jumps to the next tab stop, column 8, so 14 and 9 line up even though Might and Lore are different lengths.
                - `\\` is one backslash.

                Try adding `Console.WriteLine("Vigour bonus\t40");`. The label is 12 characters long, past the first stop, so its tab jumps to the next stop at 16, and the column stops lining up.
                """),
            new WorkedExample(
                "Verbatim strings",
                """"
                string folder = @"C:\Games\Emberfall\saves";
                string warning = @"The wizard said, ""Mind the stairs.""";
                string sign = @"THE GILDED FLAGON
                Rooms: 1 gold";

                Console.WriteLine(folder);
                Console.WriteLine(warning);
                Console.WriteLine(sign);
                """",
                """
                Each `@` string is taken almost exactly as written.

                - In `folder`, every backslash is a plain backslash: `C:\Games\Emberfall\saves`.
                - In `warning`, each `""` is one quote: `The wizard said, "Mind the stairs."`.
                - `sign` runs over two lines of code, and the line break is part of the string. It prints `THE GILDED FLAGON`, then `Rooms: 1 gold`.

                Notice that `Rooms` starts at the very left of its line. Indent it, and the spaces become part of the sign. Lesson 1.6.7 shows a string that can be indented without that problem.
                """),
            new WorkedExample(
                "Unicode, and two traps",
                """
                Console.WriteLine("Welcome to Mirev\u00E2l");
                Console.WriteLine("Crossed swords: \u2694");
                Console.WriteLine("\x41" + "BC");
                Console.WriteLine("\x41BC".Length);
                Console.WriteLine("Pitch your tents at C:\new tents");
                """,
                """
                - `\u00E2` is â, so the first line prints `Welcome to Mirevâl`.
                - `\u2694` is the crossed swords symbol, ⚔, if the font has it.
                - `"\x41"` ends at its closing quote, so it's just "A", and joining "BC" gives `ABC`.
                - In `"\x41BC"`, `\x` keeps reading hex digits, so 41BC is one character's code. The string's length is `1`.
                - The last line has a real `\n` in the middle of the path, so it prints `Pitch your tents at C:` and then `ew tents` on the next line. No error, just wrong output.

                Put an `@` in front of the last string and run it again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(@"C:\new\tents");
                """,
                "What does this print?",
                ["C:\\new\\tents", "C: on one line, then ew, a tab and ents on the next", "Error CS1009", "C:newtents"],
                0,
                "In a verbatim string, backslashes are ordinary characters, so \\n and \\t are just text."),
            new PredictQuestion(
                """
                Console.WriteLine("Saved to C:\new");
                """,
                "What does this print?",
                ["Saved to C:, then ew on the next line", "Saved to C:\\new", "Error CS1009", "Saved to C:new"],
                0,
                "\\n is a real escape sequence, so the compiler quietly turns it into a new line."),
            new PredictQuestion(
                """
                Console.WriteLine("\\".Length);
                """,
                "What does this print?",
                ["1", "2", "0", "An error"],
                0,
                "\\\\ is how you write one backslash. The string holds a single character."),
            new PredictQuestion(
                """"
                Console.WriteLine(@"Say ""hi""");
                """",
                "What does this print?",
                ["Say \"hi\"", "Say \"\"hi\"\"", "Say hi", "An error"],
                0,
                "In a verbatim string, two quotes in a row stand for one quote."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Quotes in the dialogue",
                Prompt = "Put double quotes around the smith's words using `\\\"`, so the program prints `The smith says, \"Bring me ore.\"`",
                StarterCode = """
                    Console.WriteLine("The smith says, Bring me ore.");
                    """,
                ExpectedOutput = "The smith says, \"Bring me ore.\"",
                MustContain = ["\\\""],
                Hint = "Each quote that's part of the text needs a backslash in front of it, so it doesn't end the string.",
                Solution = """
                    Console.WriteLine("The smith says, \"Bring me ore.\"");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e2",
                Tier = ExerciseTier.Core,
                Title = "One string, three exits",
                Prompt = "Print the same three exits with a single `Console.WriteLine`, using `\\n` to start each new line.",
                StarterCode = """
                    Console.WriteLine("North: the Hollow Fen");
                    Console.WriteLine("East: Ashford Crossing");
                    Console.WriteLine("West: the old mill");
                    """,
                ExpectedOutput = "North: the Hollow Fen\nEast: Ashford Crossing\nWest: the old mill",
                MustContain = ["\\nEast", "\\nWest"],
                Hint = "Put the three lines in one string, with \\n straight before East and West, and no spaces around it.",
                Solution = """
                    Console.WriteLine("North: the Hollow Fen\nEast: Ashford Crossing\nWest: the old mill");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Tab stops",
                Prompt = "Put a tab, `\\t`, between each stat and its value instead of the space, so the values line up at the next tab stop.",
                StarterCode = """
                    Console.WriteLine("Might 14");
                    Console.WriteLine("Lore 9");
                    """,
                ExpectedOutput = "Might\t14\nLore\t9",
                MustContain = ["\\t"],
                Hint = "Replace each space with \\t, inside the quotes.",
                Solution = """
                    Console.WriteLine("Might\t14");
                    Console.WriteLine("Lore\t9");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Backslashes in a path",
                Prompt = "The compiler says **CS1009: Unrecognized escape sequence**. Double each backslash so the program prints `Saved to saves\\hero1\\slot2.json`.",
                StarterCode = """
                    Console.WriteLine("Saved to saves\hero1\slot2.json");
                    """,
                ExpectedOutput = "Saved to saves\\hero1\\slot2.json",
                MustContain = ["\\\\"],
                Hint = "\\h and \\s aren't escape sequences. Two backslashes in a row stand for one.",
                Solution = """
                    Console.WriteLine("Saved to saves\\hero1\\slot2.json");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Go verbatim",
                Prompt = "Rewrite the path as a verbatim string with single backslashes, so it still prints `C:\\Games\\Emberfall\\saves\\slot1.json`.",
                StarterCode = """
                    Console.WriteLine("C:\\Games\\Emberfall\\saves\\slot1.json");
                    """,
                ExpectedOutput = "C:\\Games\\Emberfall\\saves\\slot1.json",
                MustContain = ["@\""],
                MustNotContain = ["\\\\"],
                Hint = "Put @ straight before the opening quote, then halve every pair of backslashes.",
                Solution = """
                    Console.WriteLine(@"C:\Games\Emberfall\saves\slot1.json");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Quotes, verbatim style",
                Prompt = "Rewrite this as a verbatim string. Inside one, a quote is written twice: `\"\"`. It should still print `The sign reads \"No dragons past this point.\"`",
                StarterCode = """
                    Console.WriteLine("The sign reads \"No dragons past this point.\"");
                    """,
                ExpectedOutput = "The sign reads \"No dragons past this point.\"",
                MustContain = ["@\"", "\"\"No"],
                MustNotContain = ["\\\""],
                Hint = "Start with @\", and replace each \\\" with two quotes. The string's own closing quote comes straight after the last pair.",
                Solution = """"
                    Console.WriteLine(@"The sign reads ""No dragons past this point.""");
                    """",
            },
            new Exercise
            {
                Id = "1.6.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Verbatim and interpolated",
                Prompt = "Rewrite the path as one string that's both interpolated and verbatim, `$@\"...\"`, with holes for `hero` and `slot` and single backslashes. It should print `C:\\Saves\\Edda\\slot2.json`.",
                StarterCode = """
                    string hero = "Edda";
                    int slot = 2;
                    Console.WriteLine("C:\\Saves\\" + hero + "\\slot" + slot + ".json");
                    """,
                ExpectedOutput = "C:\\Saves\\Edda\\slot2.json",
                MustContain = ["@", "{hero}", "{slot}"],
                MustNotContain = ["\\\\", "+"],
                Hint = "Start with $@\" and write the path as it should look, with {hero} and {slot} where the values go.",
                Solution = """
                    string hero = "Edda";
                    int slot = 2;
                    Console.WriteLine($@"C:\Saves\{hero}\slot{slot}.json");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The notice board",
                Prompt = """
                    Print this notice with a single `Console.WriteLine` and a single interpolated string that isn't verbatim. Use escapes for the line breaks, the quotes and the backslash, take the reward from `reward`, and put a tab, `\t`, after `Wanted:` and after `Reward:`.

                    ```
                    NOTICE
                    Wanted: Bog wraith
                    Reward: 250 gold
                    Say "Ember" at the gate.
                    Leave reports in box\3.
                    ```

                    Both labels are 7 characters long and the next tab stop is at 8, so on screen each tab looks like a single space. It must still be a tab.
                    """,
                StarterCode = """
                    int reward = 250;
                    // Print the whole notice with one Console.WriteLine.
                    """,
                ExpectedOutput = "NOTICE\nWanted:\tBog wraith\nReward:\t250 gold\nSay \"Ember\" at the gate.\nLeave reports in box\\3.",
                MustContain = ["\\t", "\\\"", "\\\\", "{reward}"],
                MustNotContain = ["250 gold", "@"],
                Hint = "Build it one line at a time inside one string: \\n between lines, \\t after each label, \\\" for each quote, \\\\ for the backslash, and {reward} for the number.",
                Solution = """
                    int reward = 250;
                    Console.WriteLine($"NOTICE\nWanted:\tBog wraith\nReward:\t{reward} gold\nSay \"Ember\" at the gate.\nLeave reports in box\\3.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.6.d1",
                Prompt = "Should print `C:\\Saves\\Emberfall`. The compiler says **CS1009: Unrecognized escape sequence**.",
                BrokenCode = """
                    string folder = "C:\Saves\Emberfall";
                    Console.WriteLine(folder);
                    """,
                ExpectedOutput = "C:\\Saves\\Emberfall",
                Hint = "\\S and \\E aren't escape sequences. Either double each backslash, or make the string verbatim.",
                Solution = """
                    string folder = @"C:\Saves\Emberfall";
                    Console.WriteLine(folder);
                    """,
            },
            new DebugDrill
            {
                Id = "1.6.6.d2",
                Prompt = "Should print `Map file: maps\\north\\tower.txt`. It compiles, but the output is split over two lines, and two letters have vanished.",
                BrokenCode = """
                    Console.WriteLine("Map file: maps\north\tower.txt");
                    """,
                ExpectedOutput = "Map file: maps\\north\\tower.txt",
                Hint = "Look at the letters straight after each backslash. \\n and \\t are real escape sequences.",
                Solution = """
                    Console.WriteLine(@"Map file: maps\north\tower.txt");
                    """,
            },
            new DebugDrill
            {
                Id = "1.6.6.d3",
                Prompt = "Should print `Edda whispers, \"Behind you.\"` The compiler reports several errors, because the quote before Behind ends the string early.",
                BrokenCode = """
                    Console.WriteLine("Edda whispers, "Behind you."");
                    """,
                ExpectedOutput = "Edda whispers, \"Behind you.\"",
                Hint = "A quote that belongs to the text needs a backslash in front of it.",
                Solution = """
                    Console.WriteLine("Edda whispers, \"Behind you.\"");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `\\t` put in a string?",
                null,
                ["A tab", "A backslash and a t", "A new line", "A space"],
                0,
                "\\t is code 9, a tab, which jumps to the next tab stop."),
            new QuizQuestion(
                "What does `Console.WriteLine(@\"C:\\new\");` print?",
                null,
                ["C:\\new", "C:, then ew on the next line", "Error CS1009", "C:new"],
                0,
                "In a verbatim string, a backslash is just a backslash."),
            new QuizQuestion(
                "How do you write a double quote inside a verbatim string?",
                null,
                ["Twice: \"\"", "With a backslash: \\\"", "With a single quote", "You can't"],
                0,
                "Backslash escapes don't work in verbatim strings, so a quote is doubled instead."),
            new QuizQuestion(
                "Why is `\"\\x41BC\"` one character rather than \"ABC\"?",
                null,
                ["\\x reads up to 4 hex digits, so 41BC is one character's code", "\\x always reads exactly 2 digits", "B and C aren't allowed after \\x", "It isn't: it's error CS1009"],
                0,
                "\\x takes as many hex digits as it can, up to 4. \\u always takes exactly 4, which is safer."),
            new QuizQuestion(
                "Why does `\"C:\\Saves\"` fail with CS1009?",
                null,
                ["\\S isn't an escape sequence", "Paths can't contain a colon", "Strings can't hold backslashes", "Saves is a keyword"],
                0,
                "A backslash must be followed by a real code. Double it, or use a verbatim string."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.6.c1", "Five everyday escape sequences?", "\\n new line, \\t tab, \\\" double quote, \\\\ one backslash, and \\u00E9 a character by its code."),
            new RecapCard("1.6.6.c2", "What is a verbatim string?", "A string starting with @: backslashes are plain characters, a quote is written \"\", and it can span lines. Handy for paths."),
            new RecapCard("1.6.6.c3", "What does CS1009 mean?", "Unrecognized escape sequence: a backslash before a letter that isn't a code, like \\S in \"C:\\Saves\"."),
            new RecapCard("1.6.6.c4", "Why is \"C:\\new\" a trap?", "\\n is a real escape, so it compiles and puts a new line in the path. Double the backslash or use @."),
        ],
    };

    private static LessonContent RawStringLiterals() => new()
    {
        LessonId = "1.6.7",
        Concept = """""
            Escapes and doubled quotes work, but text full of quotes, backslashes or braces quickly becomes hard to read. **Raw string literals**, added in C# 11, take text exactly as it is. Start and end the string with three double quotes, and nothing inside is special:

            ```
            string speech = """The ferryman says, "One coin." Then he waits.""";
            string folder = """C:\Games\Emberfall\saves""";
            ```

            No `\"`, no `\\` and no `""`. A backslash is a backslash, and a quote is a quote.

            Think of a glass display case. Whatever you put inside is shown just as it is, and the frame isn't part of the exhibit.

            **Multi-line raw strings** are where they really shine. Put the opening quotes at the end of a line, and the closing quotes on a line of their own:

            ```
            string map = """
                #######
                #@..>.#
                #######
                """;
            ```

            The rules:

            1. The text starts on the line after the opening `"""` and ends on the line before the closing `"""`. Neither of those line breaks is part of the string.
            2. **The closing quotes set the margin.** Whatever whitespace is in front of them is removed from the start of every line. So you can indent the text to match your code, and the string itself has no indent at all.
            3. Every line of text must start with at least that much whitespace, or it's an error. Empty lines are fine.
            4. A line indented further than the closing quotes keeps its extra spaces.

            **More quotes when you need them.** The text can't contain a run of quotes as long as the delimiter. If it has `"""` in it, start and end with four quotes: `""""`.

            **Interpolation.** Put `$` in front and use holes as usual: `$"""Level {level} cleric"""`. If the text also needs real braces, as in save data, use two dollar signs. Then a hole takes two braces, `{{level}}`, and single braces are plain text:

            ```
            string save = $$"""{"level": {{level}}, "hero": "{{hero}}"}""";
            ```

            **Where they help:** ASCII maps and banners, dialogue full of quotes, data such as JSON (lesson 4.8.2), and any long block of text. Every lesson in Sharpen, including this one, is stored in raw string literals.

            **Common errors:**

            - **CS8999: Line does not start with the same whitespace as the closing line of the raw string literal**: a line of text is indented less than the closing quotes.
            - In a multi-line raw string, the opening quotes must be the last thing on their line, and the closing quotes the first thing on theirs. Text on either of those lines won't compile.
            - A single-line raw string can't start or end with a quote character. Use the multi-line form for that.
            """"",
        UnderTheHood = """"
            Raw strings are purely a compile-time convenience. The compiler reads the text between the delimiters, removes the margin from each line, drops the first and last line breaks, and stores the result as an ordinary string constant. When the program runs, a raw string is exactly the same as that text written with escapes.

            The delimiter can be as long as you like: three quotes or more, matched at both ends. The only rule is that the text can't contain a run of quotes as long as the delimiter, so the compiler always knows where the string ends. Braces in interpolated raw strings follow the same idea: with two dollar signs, a hole opens with two braces, and a single brace is plain text.

            Indentation is matched character by character, so a tab doesn't match four spaces, even when they look the same. If tabs and spaces get mixed, the margin can fail to line up even when it looks right. Sharpen's editor indents with spaces, so this only bites when you paste code from somewhere else.

            The line breaks inside a multi-line raw string are the ones in your file, just as with a verbatim string.

            Raw strings are newer than most C# code you'll read, so you'll still see verbatim strings and `\n` everywhere. In new code, reach for a raw string whenever the text has quotes, backslashes or several lines.
            """",
        Examples =
        [
            new WorkedExample(
                "Quotes and backslashes as they are",
                """"
                string speech = """The ferryman says, "One coin." Then he waits.""";
                string folder = """C:\Games\Emberfall\saves""";

                Console.WriteLine(speech);
                Console.WriteLine(folder);
                """",
                """
                Both strings are written exactly as they print:

                ```
                The ferryman says, "One coin." Then he waits.
                C:\Games\Emberfall\saves
                ```

                Compare the escaped versions: `"The ferryman says, \"One coin.\" Then he waits."` and `"C:\\Games\\Emberfall\\saves"`. The raw ones have nothing to decode. Try adding a `\n` to `speech`: in a raw string it's just a backslash and an n.
                """),
            new WorkedExample(
                "A map in a raw string",
                """"
                string map = """
                    #########
                    #@..#...#
                    #...+...#
                    #####...#
                        #..>#
                        #####
                    """;

                Console.WriteLine(map);
                Console.WriteLine("@ is you. > is the way down.");
                """",
                """"
                The closing `"""` sits 4 spaces in, so 4 spaces are removed from every line. The first four rows start at the left edge, and the last two keep their extra 4 spaces:

                ```
                #########
                #@..#...#
                #...+...#
                #####...#
                    #..>#
                    #####
                @ is you. > is the way down.
                ```

                The line break before the closing quotes isn't part of the string, so the legend follows straight on. Move the closing quotes 2 spaces to the left and run it: every row gains 2 spaces.
                """"),
            new WorkedExample(
                "Holes, and braces with $$",
                """"
                string hero = "Ysolde";
                int level = 12;

                string banner = $"""
                    *** {hero.ToUpper()} ***
                    Level {level} cleric
                    """;
                Console.WriteLine(banner);

                string save = $$"""{"level": {{level}}, "hero": "{{hero}}"}""";
                Console.WriteLine(save);
                """",
                """"
                - `$"""` is a raw string with holes. It prints `*** YSOLDE ***` and `Level 12 cleric`.
                - `save` needs real braces and quotes, the way save data is written. With `$$`, a hole takes two braces, so `{{level}}` and `{{hero}}` are holes and the single braces are text: `{"level": 12, "hero": "Ysolde"}`.

                Written with escapes and doubled braces, the save line would be `$"{{\"level\": {level}, \"hero\": \"{hero}\"}}"`. The raw version reads like the result.
                """"),
        ],
        Predictions =
        [
            new PredictQuestion(
                """"
                string text = """
                        Hello
                          World
                        """;
                Console.WriteLine(text);
                """",
                "What does this print?",
                ["Hello, then World indented by 2 spaces", "Both lines indented by 8 spaces", "Hello and World, neither indented", "An error, because the lines are indented differently"],
                0,
                "The closing quotes remove 8 spaces from every line. World had 10, so it keeps 2."),
            new PredictQuestion(
                """"
                Console.WriteLine("""C:\new""");
                """",
                "What does this print?",
                ["C:\\new", "C:, then ew on the next line", "Error CS1009", "C:new"],
                0,
                "Nothing in a raw string is an escape, so \\n is a backslash and an n."),
            new PredictQuestion(
                """"
                int gold = 5;
                Console.WriteLine($$"""{gold} is {{gold}}""");
                """",
                "What does this print?",
                ["{gold} is 5", "5 is 5", "{gold} is {{gold}}", "5 is {5}"],
                0,
                "With $$, only double braces make a hole. Single braces are plain text."),
            new PredictQuestion(
                """"
                string note = """
                    Closed.
                  Back soon.
                    """;
                Console.WriteLine(note);
                """",
                "What happens?",
                ["Error CS8999: a line starts with less whitespace than the closing quotes", "It prints both lines with no indent", "It prints Back soon. with 2 spaces removed", "It prints both lines as they're indented"],
                0,
                "The closing quotes ask for 4 spaces of margin, and the second line only has 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.7.e1",
                Tier = ExerciseTier.Core,
                Title = "No escapes needed",
                Prompt = "Rewrite the text as a single-line raw string literal, with no backslashes. It should still print `The sign says \"Keep out\" in red letters.`",
                StarterCode = """
                    Console.WriteLine("The sign says \"Keep out\" in red letters.");
                    """,
                ExpectedOutput = "The sign says \"Keep out\" in red letters.",
                MustContain = ["\"\"\""],
                MustNotContain = ["\\"],
                Hint = "Three quotes at each end, and the inner quotes stay just as they are.",
                Solution = """"
                    Console.WriteLine("""The sign says "Keep out" in red letters.""");
                    """",
            },
            new Exercise
            {
                Id = "1.6.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A banner",
                Prompt = "Store the same banner in a variable called `banner` as one multi-line raw string, and print it with a single `Console.WriteLine`.",
                StarterCode = """
                    Console.WriteLine("+--------------+");
                    Console.WriteLine("|  EMBERFALL   |");
                    Console.WriteLine("+--------------+");
                    """,
                ExpectedOutput = "+--------------+\n|  EMBERFALL   |\n+--------------+",
                MustContain = ["\"\"\"", "banner"],
                Hint = "Opening quotes at the end of the first line, the three banner lines, then the closing quotes on their own line, lined up with the text.",
                Solution = """"
                    string banner = """
                        +--------------+
                        |  EMBERFALL   |
                        +--------------+
                        """;
                    Console.WriteLine(banner);
                    """",
            },
            new Exercise
            {
                Id = "1.6.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Fix the margin",
                Prompt = "The compiler says **CS8999: Line does not start with the same whitespace as the closing line of the raw string literal**. Fix the indentation so the program prints `The ember sleeps,` and `the ash remembers.` with no spaces in front.",
                StarterCode = """"
                    string verse = """
                        The ember sleeps,
                      the ash remembers.
                        """;
                    Console.WriteLine(verse);
                    """",
                ExpectedOutput = "The ember sleeps,\nthe ash remembers.",
                MustContain = ["\"\"\""],
                Hint = "Every line of text needs at least as much indentation as the closing quotes. Line the second line up with the first.",
                Solution = """"
                    string verse = """
                        The ember sleeps,
                        the ash remembers.
                        """;
                    Console.WriteLine(verse);
                    """",
            },
            new Exercise
            {
                Id = "1.6.7.e4",
                Tier = ExerciseTier.Core,
                Title = "A path, as it is",
                Prompt = "Rewrite the path as a raw string literal, without a single doubled backslash. It should print `C:\\Games\\Emberfall\\maps\\north.txt`.",
                StarterCode = """
                    Console.WriteLine("C:\\Games\\Emberfall\\maps\\north.txt");
                    """,
                ExpectedOutput = "C:\\Games\\Emberfall\\maps\\north.txt",
                MustContain = ["\"\"\""],
                MustNotContain = ["\\\\", "@"],
                Hint = "Three quotes at each end, and one backslash wherever the path has one.",
                Solution = """"
                    Console.WriteLine("""C:\Games\Emberfall\maps\north.txt""");
                    """",
            },
            new Exercise
            {
                Id = "1.6.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The quest card",
                Prompt = """"
                    Build this card with one multi-line interpolated raw string, `$"""`, then print it. Pad the zone to 2 digits and the quest to 3, as in lesson 1.6.4.

                    ```
                    Quest Z04-Q012: "The Drowned Bell"
                    Reward: 120 gold
                    ```
                    """",
                StarterCode = """
                    string title = "The Drowned Bell";
                    int zone = 4;
                    int quest = 12;
                    int reward = 120;
                    // Build the card with one interpolated raw string, then print it.
                    """,
                ExpectedOutput = "Quest Z04-Q012: \"The Drowned Bell\"\nReward: 120 gold",
                MustContain = ["$\"\"\""],
                MustNotContain = ["\\\"", "Z04", "120 gold"],
                Hint = "Holes work as usual in $\"\"\": {zone:D2}, {quest:D3}, {title} and {reward}. The quotes around the title are just text.",
                Solution = """"
                    string title = "The Drowned Bell";
                    int zone = 4;
                    int quest = 12;
                    int reward = 120;

                    string card = $"""
                        Quest Z{zone:D2}-Q{quest:D3}: "{title}"
                        Reward: {reward} gold
                        """;
                    Console.WriteLine(card);
                    """",
            },
            new Exercise
            {
                Id = "1.6.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Four quotes",
                Prompt = "This text contains three quotes in a row. Rewrite it as a raw string literal, which needs a longer delimiter: four quotes at each end. It should still print `Edda writes \"\"\" to start a raw string.`",
                StarterCode = """
                    Console.WriteLine("Edda writes \"\"\" to start a raw string.");
                    """,
                ExpectedOutput = "Edda writes \"\"\" to start a raw string.",
                MustContain = ["\"\"\"\""],
                MustNotContain = ["\\"],
                Hint = "The text can't contain a run of quotes as long as the delimiter. Three in the text, so four at each end.",
                Solution = """""
                    Console.WriteLine(""""Edda writes """ to start a raw string."""");
                    """"",
            },
            new Exercise
            {
                Id = "1.6.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A line of save data",
                Prompt = "This builds a line of save data with escaped quotes and doubled braces. Rewrite it as a single-line raw string with two dollar signs, `$$\"\"\"`, so the quotes and braces are written as they are and the holes are `{{gold}}` and `{{hero}}`. It should still print `{\"gold\": 85, \"hero\": \"Fenwick\"}`.",
                StarterCode = """
                    string hero = "Fenwick";
                    int gold = 85;
                    Console.WriteLine($"{{\"gold\": {gold}, \"hero\": \"{hero}\"}}");
                    """,
                ExpectedOutput = "{\"gold\": 85, \"hero\": \"Fenwick\"}",
                MustContain = ["$$\"\"\"", "{{gold}}", "{{hero}}"],
                MustNotContain = ["\\"],
                Hint = "Write the save line exactly as it should print, then turn 85 and Fenwick into {{gold}} and {{hero}}.",
                Solution = """"
                    string hero = "Fenwick";
                    int gold = 85;
                    Console.WriteLine($$"""{"gold": {{gold}}, "hero": "{{hero}}"}""");
                    """",
            },
            new Exercise
            {
                Id = "1.6.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The chapel screen",
                Prompt = """
                    Build the whole screen with one multi-line interpolated raw string, then print it. The map is indented by 2 spaces, and the legend has real braces in it, so think about how many dollar signs you need.

                    ```
                    == The Sunken Chapel ==
                      #####
                      #@ >#
                      #####
                    Legend: {@} you, {>} stairs down
                    HP 143/160 | Exits: north, down
                    ```
                    """,
                StarterCode = """
                    string room = "The Sunken Chapel";
                    int health = 143;
                    int maxHealth = 160;
                    string exits = "north, down";
                    // Build the screen with one interpolated raw string, then print it.
                    """,
                ExpectedOutput = "== The Sunken Chapel ==\n  #####\n  #@ >#\n  #####\nLegend: {@} you, {>} stairs down\nHP 143/160 | Exits: north, down",
                MustContain = ["$$\"\"\""],
                MustNotContain = ["== The", "HP 143", "\\n"],
                Hint = "With $$, the holes are {{room}}, {{health}}, {{maxHealth}} and {{exits}}, and {@} stays as text. Put the closing quotes in line with the == line, and indent the map 2 spaces further.",
                Solution = """"
                    string room = "The Sunken Chapel";
                    int health = 143;
                    int maxHealth = 160;
                    string exits = "north, down";

                    string screen = $$"""
                        == {{room}} ==
                          #####
                          #@ >#
                          #####
                        Legend: {@} you, {>} stairs down
                        HP {{health}}/{{maxHealth}} | Exits: {{exits}}
                        """;
                    Console.WriteLine(screen);
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.7.d1",
                Prompt = "Should print `Closed for the festival.` and `Back on Monday.` with no spaces in front. The compiler says **CS8999: Line does not start with the same whitespace as the closing line of the raw string literal**.",
                BrokenCode = """"
                    string notice = """
                          Closed for the festival.
                        Back on Monday.
                          """;
                    Console.WriteLine(notice);
                    """",
                ExpectedOutput = "Closed for the festival.\nBack on Monday.",
                Hint = "The closing quotes are 2 spaces further in than Back on Monday. Line up both lines of text and the closing quotes.",
                Solution = """"
                    string notice = """
                        Closed for the festival.
                        Back on Monday.
                        """;
                    Console.WriteLine(notice);
                    """",
            },
            new DebugDrill
            {
                Id = "1.6.7.d2",
                Prompt = "Should print `The Ashen Road` and `Chapter 2` on two lines. It doesn't compile: in a multi-line raw string, the opening quotes must be the last thing on their line.",
                BrokenCode = """"
                    string title = """The Ashen Road
                        Chapter 2
                        """;
                    Console.WriteLine(title);
                    """",
                ExpectedOutput = "The Ashen Road\nChapter 2",
                Hint = "Move The Ashen Road down onto its own line, lined up with Chapter 2.",
                Solution = """"
                    string title = """
                        The Ashen Road
                        Chapter 2
                        """;
                    Console.WriteLine(title);
                    """",
            },
            new DebugDrill
            {
                Id = "1.6.7.d3",
                Prompt = "Should print `Welcome back, Edda.` Instead it prints `Welcome back, {hero}.`",
                BrokenCode = """"
                    string hero = "Edda";
                    string greeting = """
                        Welcome back, {hero}.
                        """;
                    Console.WriteLine(greeting);
                    """",
                ExpectedOutput = "Welcome back, Edda.",
                Hint = "A raw string only has holes when it's interpolated.",
                Solution = """"
                    string hero = "Edda";
                    string greeting = $"""
                        Welcome back, {hero}.
                        """;
                    Console.WriteLine(greeting);
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In a multi-line raw string, what decides how much indentation is removed?",
                null,
                ["The whitespace in front of the closing quotes", "The first line of text", "The opening quotes", "It's always 4 spaces"],
                0,
                "Whatever is in front of the closing quotes is removed from every line."),
            new QuizQuestion(
                "The text itself contains `\"\"\"`. How do you write it as a raw string?",
                null,
                ["Start and end with four quotes", "Put a backslash before each quote", "Double each quote", "You can't"],
                0,
                "The delimiter just has to be longer than any run of quotes in the text."),
            new QuizQuestion(
                "In `$$\"\"\"...\"\"\"`, how is a hole written?",
                null,
                ["With two braces: {{name}}", "With one brace: {name}", "With a dollar sign: $name", "With three braces: {{{name}}}"],
                0,
                "The number of dollar signs is the number of braces a hole needs. Fewer braces are plain text."),
            new QuizQuestion(
                "What does `\\n` inside a raw string produce?",
                null,
                ["A backslash and an n, exactly as written", "A new line", "Error CS1009", "Nothing at all"],
                0,
                "Raw strings have no escape sequences. For a new line, put a real line break in a multi-line raw string."),
            new QuizQuestion(
                "Is the line break before the closing `\"\"\"` part of the string?",
                null,
                ["No: the string ends at the end of the last line of text", "Yes, always", "Only on Windows", "Only when the text is indented"],
                0,
                "Neither the line break after the opening quotes nor the one before the closing quotes is included."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.7.c1", "What is a raw string literal?", "Text between three or more double quotes, taken exactly as written: no escapes, so quotes and backslashes need no special treatment."),
            new RecapCard("1.6.7.c2", "How is a multi-line raw string's indentation handled?", "The whitespace in front of the closing quotes is removed from every line. A line with less of it is error CS8999."),
            new RecapCard("1.6.7.c3", "What if the text contains three quotes in a row?", "Use a longer delimiter: four quotes at each end."),
            new RecapCard("1.6.7.c4", "$\"\"\" vs $$\"\"\"?", "$\"\"\" has holes in single braces. $$\"\"\" has holes in double braces, {{x}}, so single braces are plain text, which suits data like JSON."),
        ],
    };
}
