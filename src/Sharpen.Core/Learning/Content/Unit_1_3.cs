namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.3, Talking to the player: reading what the player types, turning it into numbers, numbers with a decimal
/// point, showing them tidily, and what happens when the player types something unexpected. Ends with the potion shop.
/// </summary>
internal static class Unit_1_3
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        AskingAQuestion(),
        TurningTextIntoANumber(),
        NumbersWithADecimalPoint(),
        TidyNumbers(),
        WhenThePlayerTypesSomethingUnexpected(),
        ProjectThePotionShop(),
    ];

    private static LessonContent AskingAQuestion() => new()
    {
        LessonId = "1.3.1",
        Concept = """
            So far your programs have talked and never listened. A game has to listen: to the hero's name, to how many potions they want, to which way they'll go. **Input** is what the player types in for the program to use, and `Console.ReadLine()` is the method that reads it.

            **Here is a whole program that listens:**

            ```
            Console.WriteLine("What is your name, traveller?");
            string name = Console.ReadLine() ?? "";
            Console.WriteLine($"Welcome to Emberfall, {name}!");
            ```

            Type it in the editor and run it. The question appears, and then a box to type in. Type `Ayla`, press Enter, and the console shows:

            ```text
            What is your name, traveller?
            Ayla
            Welcome to Emberfall, Ayla!
            ```

            Think of an innkeeper with a ledger. They ask your name, then wait with the pen ready, and nothing else happens until you answer. Then they write down exactly what you said.

            **The program, piece by piece:**

            - The first line is the **prompt**: the question a program shows just before it waits, so the player knows what to type.
            - `Console.ReadLine()` waits until the player types a line and presses Enter. The brackets are empty because ReadLine needs nothing from you. Unlike WriteLine, it gives something back: the line that was typed, as a string, without the Enter.
            - `string name =` keeps that string in a variable, so the program can use it later.
            - `?? ""` makes sure there's always a string to keep. More on that below.
            - The last line uses `name` like any other variable.

            **Everything typed is text.** ReadLine always gives back a string, even when the player types digits. If they type `12`, you get the string `"12"`, and `"12" + 1` joins to make `"121"`. The next lesson shows how to turn it into a number.

            **Why `?? ""`?** Sometimes there's no input left to read: nobody is there to type, and nothing more is coming. Then ReadLine gives back **null**, which means no value at all. **`??`** is an operator for exactly this case. It gives the value on its left, unless that value is null; then it gives the value on its right instead. So `Console.ReadLine() ?? ""` is always a real string: whatever was typed, or empty text if there was nothing to read. Read every answer this way for now. Unit 2.13 covers null in depth.

            **null isn't empty text.** If the player presses Enter without typing anything, ReadLine gives back `""`: a string with nothing in it. That's still a string, so `??` keeps it.

            **Asking with Write.** Ask with `Console.Write` instead of WriteLine, ending the prompt with a space, and the answer is typed on the same line as the question: `Your name? Ayla`.

            **How the checks answer.** In the exercises, the check types the answers for you, one line for each ReadLine, in order. What it types isn't part of the output, because your program didn't print it. So with `Ayla` typed, the check expects the program above to print two lines: `What is your name, traveller?` and `Welcome to Emberfall, Ayla!`.

            **Common mistakes:**

            - Leaving out the brackets: `string name = Console.ReadLine;` gives error **CS0428**. A method needs its brackets to run.
            - Keeping the answer in an int: `int gold = Console.ReadLine() ?? "";` gives error **CS0029**, `Cannot implicitly convert type 'string' to 'int'`. The answer is text.
            - Leaving out `?? ""`: you get warning **CS8600**. The program still runs, but the compiler has noticed that the answer might be null.
            """,
        UnderTheHood = """
            When your program reaches ReadLine, it stops and waits. In Sharpen, a box appears that says Type input, press Enter. Nothing else in your program happens until you send a line. Then ReadLine gives that line back, and the program carries on from exactly where it stopped.

            The line you send is shown in the console, so you can see what you answered. But your program didn't print it: you typed it. That's why the checks leave typed answers out of the output.

            Input doesn't have to come from someone typing. A program's input can come from a file instead, one line for each ReadLine. Sharpen's checks work that way: they feed in a list of answers. When the list runs out, there's nothing left to give back, so ReadLine gives back null. The Run buttons on lesson examples have no list at all, so every ReadLine there gives back null straight away, and you can see what `??` does with it.

            The compiler knows ReadLine might give back null. That's why it warns you, with CS8600, when the answer goes straight into a string variable. Add `?? ""` and the warning goes away, because the result can never be null.
            """,
        Words =
        [
            new GlossaryWord("??", "An operator that gives the value on its left, unless that value is null; then it gives the value on its right."),
        ],
        Examples =
        [
            new WorkedExample(
                "Ask, wait, answer",
                """
                Console.WriteLine("What is your name, traveller?");
                string name = Console.ReadLine() ?? "";
                Console.WriteLine($"Welcome to Emberfall, {name}!");
                """,
                """
                1. WriteLine shows the prompt.
                2. ReadLine waits for the player's line, and `?? ""` makes sure the answer is a real string.
                3. The answer goes into `name`, and the last line puts it into the greeting.

                The Run button on this page has nobody to type, so ReadLine gives back null, `??` swaps in `""`, and you'll see `Welcome to Emberfall, !` with a gap where the name goes. Type the program in the editor and run it there to answer it yourself.

                **Try this:** in the editor, run it and press Enter without typing a name. The gap is back, because the answer is `""`: empty text.
                """),
            new WorkedExample(
                "Two questions, answered in order",
                """
                Console.Write("Name your hero: ");
                string name = Console.ReadLine() ?? "";
                Console.Write("Choose a class: ");
                string heroClass = Console.ReadLine() ?? "";
                Console.WriteLine($"{name} the {heroClass} sets out at dawn.");
                """,
                """
                Each ReadLine reads the next line typed, so the first answer goes into `name` and the second into `heroClass`. The variable isn't called `class`, because class is a keyword.

                The prompts use Write and end with a space, so each answer is typed next to its question. In the editor, answering `Ayla` and `ranger` looks like this:

                ```text
                Name your hero: Ayla
                Choose a class: ranger
                Ayla the ranger sets out at dawn.
                ```

                On this page nobody types, so both answers are empty text, and nothing breaks the line after each Write. The Run button shows it all on one line:

                ```text
                Name your hero: Choose a class:  the  sets out at dawn.
                ```

                **Try this:** add a third question, `Home town: `, and put the answer at the end of the last line.
                """),
            new WorkedExample(
                "A fallback of your own",
                """
                Console.WriteLine("What do the villagers call you?");
                string name = Console.ReadLine() ?? "stranger";
                Console.WriteLine($"Safe travels, {name}.");
                """,
                """
                The value on the right of `??` can be any string. Here, if there's no input to read, the name is `stranger`.

                Run it on this page, where nobody types, and you'll see `Safe travels, stranger.` Run it in the editor and press Enter without typing, and you'll see `Safe travels, .` instead. Pressing Enter gives back `""`, which is empty text, not null, so `??` keeps it.

                **Try this:** change the fallback to your own name and run it here.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Name your horse:");
                string horse = Console.ReadLine() ?? "";
                Console.WriteLine($"{horse} snorts happily.");
                """,
                "The player types Biscuit. Leaving out what was typed, what does the program print?",
                ["Name your horse: and then Biscuit snorts happily.", "Name your horse: and then horse snorts happily.", "Name your horse: and then {horse} snorts happily.", "Only Biscuit snorts happily."],
                0,
                "The prompt prints first. ReadLine gives back \"Biscuit\", which goes into horse, and the interpolation puts its value into the second line."),
            new PredictQuestion(
                """
                string answer = Console.ReadLine() ?? "";
                Console.WriteLine(answer + 5);
                """,
                "The player types 10. What does this print?",
                ["105", "15", "10 5", "Nothing: error CS0029"],
                0,
                "ReadLine gives back the string \"10\". A string + a number joins them as text, so the result is 105."),
            new PredictQuestion(
                """
                string name = Console.ReadLine() ?? "nobody";
                Console.WriteLine($"[{name}]");
                """,
                "The player presses Enter without typing anything. What does this print?",
                ["[]", "[nobody]", "[null]", "Nothing: it waits for a real answer"],
                0,
                "Pressing Enter gives back \"\", an empty string. That isn't null, so ?? keeps it, and nothing appears between the brackets."),
            new PredictQuestion(
                """
                string name = Console.ReadLine() ?? "nobody";
                Console.WriteLine($"[{name}]");
                """,
                "This time there's no input left at all, so ReadLine gives back null. What does it print?",
                ["[nobody]", "[]", "[null]", "Nothing: the program stops"],
                0,
                "When the left side of ?? is null, it gives the right side instead, so name is \"nobody\"."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the answer",
                Prompt = """
                    This program asks a question but never reads the answer. Add a line that reads it into a string variable called `name`, using `Console.ReadLine() ?? ""`. Then print `Hello, ` followed by the name and `!`.

                    The check types `Ayla`. What it types isn't part of the output, so the output should be:

                    ```text
                    What is your name?
                    Hello, Ayla!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("What is your name?");
                    // Read the answer here, then greet the player.
                    """,
                Input = ["Ayla"],
                ExpectedOutput = "What is your name?\nHello, Ayla!",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["Ayla"],
                Hint = "ReadLine gives back what was typed. Keep it in a string variable, then put that variable in the greeting with $ and { }.",
                Solution = """
                    Console.WriteLine("What is your name?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Hello, {name}!");
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Name your companion",
                Prompt = """
                    Write a program that asks for a companion's name and says they'll travel with you. The check types `Wren`, so the output should be:

                    ```text
                    Name your companion:
                    Wren will travel with you.
                    ```
                    """,
                Input = ["Wren"],
                ExpectedOutput = "Name your companion:\nWren will travel with you.",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["Wren"],
                Hint = "Three lines: print the prompt, read the answer into a string variable, then print a line with the variable in it.",
                Solution = """
                    Console.WriteLine("Name your companion:");
                    string companion = Console.ReadLine() ?? "";
                    Console.WriteLine($"{companion} will travel with you.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Answer on the same line",
                Prompt = """
                    Write a program that asks `Your name? ` with `Console.Write`, so the answer is typed on the same line, then prints `Welcome, ` followed by the name and `!`. In the editor, typing `Bram`, the console shows:

                    ```text
                    Your name? Bram
                    Welcome, Bram!
                    ```

                    The check types `Bram` too, but what it types isn't part of the output. So the check expects one line, with the welcome straight after the question:

                    ```text
                    Your name? Welcome, Bram!
                    ```
                    """,
                Input = ["Bram"],
                ExpectedOutput = "Your name? Welcome, Bram!",
                MustContain = ["Console.Write(\"Your name? \")"],
                MustNotContain = ["Bram"],
                Hint = "Use Console.Write for the prompt, with the space inside the quotes. Then read the answer and print the welcome with WriteLine.",
                Solution = """
                    Console.Write("Your name? ");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Two answers",
                Prompt = """
                    Write a program that asks `What is your name?` and then `Where are you from?`, and puts both answers on one line. The check types `Ayla` and then `Thornwick`, so the output should be:

                    ```text
                    What is your name?
                    Where are you from?
                    Ayla of Thornwick
                    ```
                    """,
                Input = ["Ayla", "Thornwick"],
                ExpectedOutput = "What is your name?\nWhere are you from?\nAyla of Thornwick",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["Ayla", "Thornwick"],
                Hint = "Ask, read, ask, read: each ReadLine takes the next answer. Keep each one in its own variable.",
                Solution = """
                    Console.WriteLine("What is your name?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Where are you from?");
                    string home = Console.ReadLine() ?? "";
                    Console.WriteLine($"{name} of {home}");
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the innkeeper",
                Prompt = """
                    Without looking back, write a program in which the innkeeper asks for a name for the ledger and then gives the guest a room. The check types `Cole`, so the output should be:

                    ```text
                    Innkeeper: Name for the ledger?
                    Room 3 is yours, Cole. That's 1 gold a night.
                    ```

                    If you get stuck, try the hint before looking.
                    """,
                Input = ["Cole"],
                ExpectedOutput = "Innkeeper: Name for the ledger?\nRoom 3 is yours, Cole. That's 1 gold a night.",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["Cole"],
                Hint = "Prompt, then string guest = Console.ReadLine() ?? \"\";, then a WriteLine with $ and {guest} in it.",
                Solution = """
                    Console.WriteLine("Innkeeper: Name for the ledger?");
                    string guest = Console.ReadLine() ?? "";
                    Console.WriteLine($"Room 3 is yours, {guest}. That's 1 gold a night.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "When nobody answers",
                Prompt = """
                    Write a program that asks `Name your horse:` and reads the answer with a fallback of `"Biscuit"` instead of `""`. Then print `Your horse is called `, the name and a full stop.

                    This check types nothing at all, so ReadLine gives back null and your fallback is used. The output should be:

                    ```text
                    Name your horse:
                    Your horse is called Biscuit.
                    ```
                    """,
                ExpectedOutput = "Name your horse:\nYour horse is called Biscuit.",
                MustContain = ["Console.ReadLine()", "??", "\"Biscuit\""],
                MustNotContain = ["called Biscuit"],
                Hint = "The fallback goes on the right of ??, in quotes. Print the variable, not the word Biscuit.",
                Solution = """
                    Console.WriteLine("Name your horse:");
                    string horse = Console.ReadLine() ?? "Biscuit";
                    Console.WriteLine($"Your horse is called {horse}.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Answers in the right boxes",
                Prompt = """
                    This program keeps each answer in the wrong variable, so it prints `ranger the Ayla`. The check types `Ayla` and then `ranger`. Fix it so the output is:

                    ```text
                    Name your hero:
                    Choose a class:
                    Ayla the ranger
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Name your hero:");
                    string heroClass = Console.ReadLine() ?? "";
                    Console.WriteLine("Choose a class:");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"{name} the {heroClass}");
                    """,
                Input = ["Ayla", "ranger"],
                ExpectedOutput = "Name your hero:\nChoose a class:\nAyla the ranger",
                MustNotContain = ["Ayla", "ranger"],
                Hint = "The first ReadLine reads the answer to the first question. Which variable should that answer go into?",
                Solution = """
                    Console.WriteLine("Name your hero:");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Choose a class:");
                    string heroClass = Console.ReadLine() ?? "";
                    Console.WriteLine($"{name} the {heroClass}");
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A wanted poster",
                Prompt = """
                    Write a program that asks three questions and prints a wanted poster from the answers. The reward is only printed, never used in a sum, so it can stay as text. The check types `the Grey Wolf`, `50` and `Thornwick`, so the output should be:

                    ```text
                    Which monster?
                    Reward in gold?
                    Which town?
                    +----------------------+
                    WANTED: the Grey Wolf
                    Reward: 50 gold
                    Report to Thornwick
                    +----------------------+
                    ```

                    Each edge of the poster is a + then 22 dashes and another +.
                    """,
                Input = ["the Grey Wolf", "50", "Thornwick"],
                ExpectedOutput = "Which monster?\nReward in gold?\nWhich town?\n+----------------------+\nWANTED: the Grey Wolf\nReward: 50 gold\nReport to Thornwick\n+----------------------+",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["Grey Wolf", "Thornwick", "50 gold"],
                Hint = "Ask and read all three answers first, each into its own string variable. Then print the poster, one WriteLine for each line.",
                Solution = """
                    Console.WriteLine("Which monster?");
                    string monster = Console.ReadLine() ?? "";
                    Console.WriteLine("Reward in gold?");
                    string reward = Console.ReadLine() ?? "";
                    Console.WriteLine("Which town?");
                    string town = Console.ReadLine() ?? "";

                    Console.WriteLine("+----------------------+");
                    Console.WriteLine($"WANTED: {monster}");
                    Console.WriteLine($"Reward: {reward} gold");
                    Console.WriteLine($"Report to {town}");
                    Console.WriteLine("+----------------------+");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.1.d1",
                Prompt = """
                    This program should print the amount of gold the player types. The check types `75`, and the output should be:

                    ```text
                    Gold to count?
                    You have 75 gold.
                    ```

                    Instead, the compiler reports `CS0029: Cannot implicitly convert type 'string' to 'int'`.
                    """,
                BrokenCode = """
                    Console.WriteLine("Gold to count?");
                    int gold = Console.ReadLine() ?? "";
                    Console.WriteLine($"You have {gold} gold.");
                    """,
                Input = ["75"],
                ExpectedOutput = "Gold to count?\nYou have 75 gold.",
                Hint = "ReadLine always gives back text. The program only prints the amount, so what type of variable can keep it as it is?",
                Solution = """
                    Console.WriteLine("Gold to count?");
                    string gold = Console.ReadLine() ?? "";
                    Console.WriteLine($"You have {gold} gold.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.1.d2",
                Prompt = """
                    This program should greet the player by the name they type, but it always says `Welcome, name!`. The check types `Wren`. Fix it so it prints:

                    ```text
                    Who goes there?
                    Welcome, Wren!
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Who goes there?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Welcome, name!");
                    """,
                Input = ["Wren"],
                ExpectedOutput = "Who goes there?\nWelcome, Wren!",
                Hint = "Inside quotes, name is just four letters. How do you put a variable's value into a string?",
                Solution = """
                    Console.WriteLine("Who goes there?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Console.ReadLine() do?",
                null,
                ["Waits for the player to type a line, then gives it back as a string", "Prints a line, then waits", "Reads the last line the program printed", "Gives back the number the player typed, as an int"],
                0,
                "ReadLine waits until the player presses Enter, then gives back what they typed, as a string."),
            new QuizQuestion(
                "The player types 42. What does ReadLine give back?",
                null,
                ["The string \"42\"", "The number 42", "null", "The string \"42\" with the Enter at the end"],
                0,
                "Everything typed is text, digits included. The Enter isn't part of it."),
            new QuizQuestion(
                "What does the ?? do here?",
                "string name = Console.ReadLine() ?? \"\";",
                ["Uses \"\" instead when ReadLine gives back null", "Joins the answer and \"\" together", "Checks that the player typed something", "Takes the spaces off the answer"],
                0,
                "?? gives the value on its left unless that's null; then it gives the value on its right. So name is always a real string."),
            new QuizQuestion(
                "What is a prompt?",
                null,
                ["The question a program shows just before it waits for input", "The line the player types", "The box where you type code", "A warning from the compiler"],
                0,
                "A prompt tells the player what the program is waiting for, so they know what to type."),
            new QuizQuestion(
                "The player presses Enter without typing anything. What does ReadLine give back?",
                null,
                ["\"\", a string with nothing in it", "null", "A single space", "The word Enter"],
                0,
                "An empty line is still a line, so ReadLine gives back empty text. null only comes when there's no input left at all."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.1.c1", "What does Console.ReadLine() give back?", "The line the player typed, as a string, without the Enter. If there's no input left at all, it gives back null."),
            new RecapCard("1.3.1.c2", "How do you read a line of input, for now?", "string answer = Console.ReadLine() ?? \"\"; so the answer is always a real string."),
            new RecapCard("1.3.1.c3", "What's the difference between null and \"\"?", "null is no value at all. \"\" is a string with nothing in it, which is what pressing Enter without typing gives you."),
            new RecapCard("1.3.1.c4", "What is a prompt?", "The question or message a program shows just before it waits for input, so the player knows what to type."),
        ],
    };

    private static LessonContent TurningTextIntoANumber() => new()
    {
        LessonId = "1.3.2",
        Concept = """
            ReadLine always gives back text, even when the player types a number. Text can't do maths: `"12" + 1` joins to make `"121"`, and `"12" * 2` is an error. To use a typed number as a number, you **parse** it: you read the text and turn it into a value of another type. For whole numbers, `int.Parse` does the job.

            **Here is a whole program:**

            ```
            string typed = "12";
            int potions = int.Parse(typed);
            Console.WriteLine(potions + 1);
            ```

            ```text
            13
            ```

            **Piece by piece:**

            - `typed` holds the string `"12"`: a 1 and a 2, just as ReadLine would give it to you.
            - `int.Parse` is the Parse method that belongs to the int type. The dot means "the one that belongs to", as in `Console.WriteLine`.
            - The brackets hold the text to read.
            - Parse gives back the whole number it read, 12, and `potions` keeps it.
            - `potions + 1` is now a sum, not a join: 13.

            Think of a merchant reading a price tag. The ink isn't money, but once they've read 12 on it, they can count out 12 coins.

            **With the player:** read the answer as text, then parse it.

            ```
            Console.WriteLine("How many potions?");
            string answer = Console.ReadLine() ?? "";
            int potions = int.Parse(answer);
            int cost = potions * 12;
            Console.WriteLine($"That will be {cost} gold.");
            ```

            When the player types `3`, it prints `That will be 36 gold.`

            **In one line.** You can put the reading straight inside Parse's brackets:

            ```
            int potions = int.Parse(Console.ReadLine() ?? "");
            ```

            It does the same thing: the answer, or `""`, goes straight to int.Parse. Use whichever you find easier to read.

            **The rules:**

            1. ReadLine gives text. Parse it when you need to do maths with it.
            2. If you only print an answer, leave it as text.
            3. int.Parse reads whole numbers, such as `12`, `0` or `-3`. Hand it anything else, like `twelve` or `2.5`, and the program stops with an error message. Lesson 1.3.5 explains what's happening, and what you can do about it.

            **Common mistakes:**

            - Maths on the text: `int cost = answer * 12;` gives error **CS0019**, `Operator '*' cannot be applied to operands of type 'string' and 'int'`. Parse it first.
            - Text in an int: `int potions = answer;` gives error **CS0029**, `Cannot implicitly convert type 'string' to 'int'`.
            - A join instead of a sum: `answer + 1` isn't an error, but with `3` typed it's `"31"`. When digits come out stuck together, something wasn't parsed.
            """,
        UnderTheHood = """
            To the computer, the string `"472"` and the number 472 are completely different things. The string is three characters, each stored as a code for its symbol: one for the 4, one for the 7, one for the 2. The number is a single value the computer can add and multiply directly.

            int.Parse reads the characters from left to right and builds the number as it goes. It starts at 0, and for each digit it multiplies what it has so far by 10 and adds the digit: 4, then 47, then 472. A minus sign at the start makes the result negative.

            The other direction is something you've done since unit 1.2. When you put a number into a string, with `+` or `$"..."`, C# turns it into text for you. Text never turns into a number by itself, though. Not all text is a number, and C# won't guess what you meant.
            """,
        Examples =
        [
            new WorkedExample(
                "Text or number?",
                """
                string typed = "12";
                Console.WriteLine(typed + 1);

                int potions = int.Parse(typed);
                Console.WriteLine(potions + 1);
                """,
                """
                This prints `121` and then `13`.

                - `typed + 1` joins: `typed` is a string, and a string + anything makes a longer string.
                - `int.Parse(typed)` reads the text and gives back the number 12, which goes into `potions`.
                - `potions + 1` is a real sum, because both sides are numbers.

                The text is written into the program here, so the Run button has something to parse. In a game, it would come from ReadLine, as it does in the exercises.

                **Try this:** change `"12"` to `"-12"` and predict both lines before you run it.
                """),
            new WorkedExample(
                "Two numbers from text",
                """
                string goldText = "250";
                string priceText = "75";

                int gold = int.Parse(goldText);
                int price = int.Parse(priceText);
                gold -= price;

                Console.WriteLine($"You buy the lantern. Gold left: {gold}");
                """,
                """
                This prints `You buy the lantern. Gold left: 175`.

                Each string is parsed into its own int. After that they're ordinary numbers, so `gold -= price` takes the price away from the gold, just as it would with numbers you'd written yourself.

                **Try this:** change `priceText` to `"300"`. The program still runs, and the gold goes below zero. Unit 1.4 shows how to check the player can afford something first.
                """),
            new WorkedExample(
                "Parse inside a sum",
                """
                int strength = 10;
                string curseText = "-3";
                strength += int.Parse(curseText);
                Console.WriteLine($"Cursed! Strength is now {strength}.");
                """,
                """
                This prints `Cursed! Strength is now 7.`

                `int.Parse(curseText)` gives back a number, so it can go anywhere a number can: here, straight after `+=`. The minus sign is part of the text, and Parse reads it, so the number is -3.

                **Try this:** change the curse to a blessing, `"+2"`. int.Parse reads a plus sign too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string a = "5";
                string b = "3";
                Console.WriteLine(a + b);
                """,
                "What does this print?",
                ["53", "8", "5 3", "Nothing: error CS0019"],
                0,
                "a and b are strings, so + joins them: 53."),
            new PredictQuestion(
                """
                int a = int.Parse("5");
                int b = int.Parse("3");
                Console.WriteLine(a + b);
                """,
                "What does this print?",
                ["8", "53", "5 3", "Nothing: error CS0029"],
                0,
                "int.Parse turns each string into a number, so + adds them: 8."),
            new PredictQuestion(
                """
                int level = int.Parse("4");
                Console.WriteLine($"Level {level + 1}");
                """,
                "What does this print?",
                ["Level 5", "Level 41", "Level 4 + 1", "Level {level + 1}"],
                0,
                "level is the number 4, so level + 1 is 5, and the interpolation puts 5 into the text."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Parse it first",
                Prompt = """
                    This program should add 10 to the gold the player types, but it joins instead: with `40` typed, it says `4010`. Parse the answer into an int called `gold` and add 10 to that. The check types `40`, so the output should be:

                    ```text
                    How much gold do you have?
                    After the quest you'll have 50 gold.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("How much gold do you have?");
                    string answer = Console.ReadLine() ?? "";
                    Console.WriteLine($"After the quest you'll have {answer + 10} gold.");
                    """,
                Input = ["40"],
                ExpectedOutput = "How much gold do you have?\nAfter the quest you'll have 50 gold.",
                MustContain = ["int.Parse("],
                MustNotContain = ["50"],
                Hint = "Add a line between the ReadLine and the last line: int gold = int.Parse(answer);. Then use gold + 10 in the braces.",
                Solution = """
                    Console.WriteLine("How much gold do you have?");
                    string answer = Console.ReadLine() ?? "";
                    int gold = int.Parse(answer);
                    Console.WriteLine($"After the quest you'll have {gold + 10} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Double it",
                Prompt = """
                    Write a program that asks `Pick a number:`, reads a whole number and prints twice that number. The check types `7`, so the output should be:

                    ```text
                    Pick a number:
                    Twice that is 14.
                    ```
                    """,
                Input = ["7"],
                ExpectedOutput = "Pick a number:\nTwice that is 14.",
                MustContain = ["int.Parse("],
                MustNotContain = ["14"],
                Hint = "Read the answer as text, parse it into an int, then put the int times 2 in the braces.",
                Solution = """
                    Console.WriteLine("Pick a number:");
                    string answer = Console.ReadLine() ?? "";
                    int number = int.Parse(answer);
                    Console.WriteLine($"Twice that is {number * 2}.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A potion order",
                Prompt = """
                    Healing potions cost 12 gold each. Write a program that asks how many the player wants and prints what they cost. The check types `3`, so the output should be:

                    ```text
                    How many potions?
                    3 potions cost 36 gold.
                    ```
                    """,
                Input = ["3"],
                ExpectedOutput = "How many potions?\n3 potions cost 36 gold.",
                MustContain = ["int.Parse("],
                MustNotContain = ["36"],
                Hint = "Parse the answer into potions, work out potions * 12 into another variable, and print both.",
                Solution = """
                    Console.WriteLine("How many potions?");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    int cost = potions * 12;
                    Console.WriteLine($"{potions} potions cost {cost} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e4",
                Tier = ExerciseTier.Core,
                Title = "The next level",
                Prompt = """
                    Write a program that asks for the hero's level and prints the next one. The check types `4`, so the output should be:

                    ```text
                    Current level?
                    Next level: 5
                    ```
                    """,
                Input = ["4"],
                ExpectedOutput = "Current level?\nNext level: 5",
                MustContain = ["int.Parse("],
                MustNotContain = ["Next level: 5"],
                Hint = "Parse the answer into an int called level. The next level is level + 1.",
                Solution = """
                    Console.WriteLine("Current level?");
                    int level = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine($"Next level: {level + 1}");
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: strength and sword",
                Prompt = """
                    Without looking back, write a program that reads two whole numbers, the hero's strength and the bonus from their sword, and prints their attack: the two added together. The check types `8` and then `5`, so the output should be:

                    ```text
                    Strength?
                    Sword bonus?
                    Attack: 13
                    ```
                    """,
                Input = ["8", "5"],
                ExpectedOutput = "Strength?\nSword bonus?\nAttack: 13",
                MustContain = ["int.Parse("],
                MustNotContain = ["13"],
                Hint = "Ask, read and parse twice, into two int variables. Then print their sum.",
                Solution = """
                    Console.WriteLine("Strength?");
                    int strength = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Sword bonus?");
                    int bonus = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine($"Attack: {strength + bonus}");
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "XP to go",
                Prompt = """
                    In Emberfall, reaching level 2 takes 165 XP. Write a program that asks how much XP the hero has and prints how much more they need. The check types `120`, so the output should be:

                    ```text
                    How much XP do you have?
                    You need 45 more XP to reach level 2.
                    ```
                    """,
                Input = ["120"],
                ExpectedOutput = "How much XP do you have?\nYou need 45 more XP to reach level 2.",
                MustContain = ["int.Parse("],
                MustNotContain = ["45"],
                Hint = "Parse the answer, then take it away from 165.",
                Solution = """
                    Console.WriteLine("How much XP do you have?");
                    int xp = int.Parse(Console.ReadLine() ?? "");
                    int needed = 165 - xp;
                    Console.WriteLine($"You need {needed} more XP to reach level 2.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Health after a hit",
                Prompt = """
                    This program reads the hero's health and the damage they took, as text. Finish it: parse both answers and print the health left. The check types `90` and then `14`, so the output should be:

                    ```text
                    Health?
                    Damage taken?
                    Health left: 76
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Health?");
                    string healthText = Console.ReadLine() ?? "";
                    Console.WriteLine("Damage taken?");
                    string damageText = Console.ReadLine() ?? "";
                    // Parse both answers, then print the health left.
                    """,
                Input = ["90", "14"],
                ExpectedOutput = "Health?\nDamage taken?\nHealth left: 76",
                MustContain = ["int.Parse("],
                MustNotContain = ["76"],
                Hint = "Parse each string into its own int. Then take the damage away from the health, with -= or a subtraction.",
                Solution = """
                    Console.WriteLine("Health?");
                    string healthText = Console.ReadLine() ?? "";
                    Console.WriteLine("Damage taken?");
                    string damageText = Console.ReadLine() ?? "";

                    int health = int.Parse(healthText);
                    int damage = int.Parse(damageText);
                    health -= damage;
                    Console.WriteLine($"Health left: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A hero from answers",
                Prompt = """
                    Emberfall works out a hero's health like this: start at 50, add 14 for each level, and add 10 for each point of Vigour. Write a program that asks for a name, a level and a Vigour score, and prints the hero's card. The check types `Ayla`, `3` and `6`, so the output should be:

                    ```text
                    Name?
                    Level?
                    Vigour?
                    Ayla, level 3
                    Health: 152
                    ```
                    """,
                Input = ["Ayla", "3", "6"],
                ExpectedOutput = "Name?\nLevel?\nVigour?\nAyla, level 3\nHealth: 152",
                MustContain = ["int.Parse("],
                MustNotContain = ["152", "Ayla"],
                Hint = "The name stays text; the level and Vigour need parsing. Start health at 50, then add level * 14 and vigour * 10 with +=.",
                Solution = """
                    Console.WriteLine("Name?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Level?");
                    int level = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Vigour?");
                    int vigour = int.Parse(Console.ReadLine() ?? "");

                    int health = 50;
                    health += level * 14;
                    health += vigour * 10;

                    Console.WriteLine($"{name}, level {level}");
                    Console.WriteLine($"Health: {health}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.2.d1",
                Prompt = """
                    This program should print what the arrows the player asks for will cost, at 2 gold each. The check types `20`, and the output should be:

                    ```text
                    How many arrows?
                    20 arrows cost 40 gold.
                    ```

                    Instead, the compiler reports `CS0019: Operator '*' cannot be applied to operands of type 'string' and 'int'`.
                    """,
                BrokenCode = """
                    Console.WriteLine("How many arrows?");
                    string answer = Console.ReadLine() ?? "";
                    int cost = answer * 2;
                    Console.WriteLine($"{answer} arrows cost {cost} gold.");
                    """,
                Input = ["20"],
                ExpectedOutput = "How many arrows?\n20 arrows cost 40 gold.",
                Hint = "answer is text, and text can't be multiplied. Parse it into an int first, and multiply that.",
                Solution = """
                    Console.WriteLine("How many arrows?");
                    string answer = Console.ReadLine() ?? "";
                    int arrows = int.Parse(answer);
                    int cost = arrows * 2;
                    Console.WriteLine($"{arrows} arrows cost {cost} gold.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.2.d2",
                Prompt = """
                    This program should add up the gold from two chests. The check types `30` and then `25`, so it should print:

                    ```text
                    Chest one?
                    Chest two?
                    Total: 55 gold
                    ```

                    Instead, the last line says `Total: 3025 gold`.
                    """,
                BrokenCode = """
                    Console.WriteLine("Chest one?");
                    string first = Console.ReadLine() ?? "";
                    Console.WriteLine("Chest two?");
                    string second = Console.ReadLine() ?? "";
                    Console.WriteLine($"Total: {first + second} gold");
                    """,
                Input = ["30", "25"],
                ExpectedOutput = "Chest one?\nChest two?\nTotal: 55 gold",
                Hint = "Digits stuck together mean + joined two strings. Parse both answers before adding them.",
                Solution = """
                    Console.WriteLine("Chest one?");
                    int first = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Chest two?");
                    int second = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine($"Total: {first + second} gold");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to parse text?",
                null,
                ["To read it and turn it into a value of another type, such as a number", "To print it in the console", "To join two pieces of text together", "To check its spelling"],
                0,
                "Parsing reads text, such as \"42\", and turns it into a value of another type, such as the number 42."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(\"4\" + 2);",
                ["42", "6", "4 2", "Nothing: error CS0019"],
                0,
                "\"4\" is a string, so + joins the 2 on as text."),
            new QuizQuestion(
                "Which line turns the text in answer into a whole number?",
                null,
                ["int number = int.Parse(answer);", "int number = answer;", "int number = Parse(answer);", "string number = int.Parse(answer);"],
                0,
                "Parse belongs to int, so it's int.Parse, and the number it gives back goes into an int variable."),
            new QuizQuestion(
                "Why does int cost = answer * 12; fail when answer is a string?",
                null,
                ["Text can't be multiplied; it has to be parsed into a number first", "12 needs quotes round it", "* only works on whole numbers inside brackets", "cost should be a string"],
                0,
                "Multiplying needs numbers. Error CS0019 says * can't be used on a string and an int."),
            new QuizQuestion(
                "What does int.Parse(\"-3\") give back?",
                null,
                ["The number -3", "The number 3", "The string \"-3\"", "Nothing: it stops with an error"],
                0,
                "int.Parse reads a minus sign at the start, so the number is negative."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.2.c1", "What does parse mean?", "To read text and turn it into a value of another type, such as \"42\" into the number 42."),
            new RecapCard("1.3.2.c2", "How do you read a whole number from the player?", "int number = int.Parse(Console.ReadLine() ?? \"\"); or read the text into a string first and parse that."),
            new RecapCard("1.3.2.c3", "Why is \"12\" + 1 equal to \"121\"?", "\"12\" is text, and + with text joins. Parse it first to add."),
        ],
    };

    private static LessonContent NumbersWithADecimalPoint() => new()
    {
        LessonId = "1.3.3",
        Concept = """
            Whole numbers aren't enough for everything. A potion weighs half a kilo, a critical hit does one and a half times the damage, and the next town is 7.5 miles away. An int can't hold any of those. For numbers with a decimal point, C# has **double**: its everyday type for numbers like 2.5 or -0.75.

            **Here is a whole program:**

            ```
            double weight = 0.5;
            Console.WriteLine($"The potion weighs {weight} kg.");
            ```

            ```text
            The potion weighs 0.5 kg.
            ```

            A double is declared like an int: the type, the name, `=` and a value. Write the value with a dot for the decimal point, never a comma, and keep the 0 in front: `0.5` is easier to read than `.5`.

            Think of a tally and a ruler. Tally marks count whole things; a ruler can stop anywhere between the marks.

            **Maths works the same way.** `+`, `-`, `*` and `/` work on doubles just as they do on ints. When either side is a double, the answer is a double:

            ```
            int damage = 12;
            double critical = damage * 1.5;
            Console.WriteLine(critical);
            ```

            ```text
            18
            ```

            A double that happens to be whole prints without a decimal point: `18`, not `18.0`.

            **Dividing.** When both sides are ints, `/` gives a whole number and throws away anything after the point: `7 / 2` is `3`. Make either side a double to keep it: `7.0 / 2` is `3.5`. Unit 1.10 looks at whole-number division properly.

            **Reading a double.** `double.Parse` works like int.Parse, and also reads a decimal point:

            ```
            Console.WriteLine("How far is the tower, in miles?");
            double miles = double.Parse(Console.ReadLine() ?? "");
            double hours = miles / 3;
            Console.WriteLine($"On foot, that's {hours} hours.");
            ```

            When the player types `7.5`, it prints `On foot, that's 2.5 hours.`

            **An int fits in a double, but not the other way round.** `double gold = 5;` is fine. `int gold = 2.5;` is error **CS0266**, `Cannot implicitly convert type 'double' to 'int'`, because the .5 would be lost. The message goes on to mention a cast, which unit 1.11 covers; for now, make the variable a double.

            **Not every decimal is exact.** Most decimals are stored a tiny bit off, and once in a while the output shows it:

            ```
            Console.WriteLine(0.1 + 0.2);
            ```

            ```text
            0.30000000000000004
            ```

            The next lesson shows how to tidy numbers like that for display. For money that must be exact to the penny, as in a bank, C# has another type, decimal, which unit 1.10 teaches. For game numbers like damage, weight and distance, double is the usual choice, and it's fine for this unit's prices too.
            """,
        UnderTheHood = """
            Why the name? double is short for "double precision". It uses twice as much memory as a smaller type called float, and keeps about twice as many digits: roughly 15 to 17. Unit 1.10 compares them.

            Inside, a double isn't kept as decimal digits. It's built from twos: halves, quarters, eighths and so on. Numbers made of those, like 2.5, 0.75 or 18, are stored exactly. Most others aren't. 0.1 can't be made exactly from halves and quarters, just as one third can't be written exactly in tens: 0.3333, on forever. So the computer stores the nearest value it can, a tiny bit off, and that's where 0.30000000000000004 comes from.

            When C# prints a double, it prints the shortest text that leads back to exactly the same double. That's why most doubles print neatly, and why the odd one shows its long tail.
            """,
        Examples =
        [
            new WorkedExample(
                "A number with a point",
                """
                double weight = 0.5;
                Console.WriteLine($"The potion weighs {weight} kg.");
                """,
                """
                This prints `The potion weighs 0.5 kg.`

                `double` is the type, `weight` is the name, and `0.5` is the value, with a dot for the decimal point. In the interpolation it's shown just as it is.

                **Try this:** change the type to `int` and run it. The compiler reports CS0266, because 0.5 doesn't fit in an int.
                """),
            new WorkedExample(
                "Mixing ints and doubles",
                """
                int damage = 12;
                double critical = damage * 1.5;
                Console.WriteLine($"Normal hit: {damage}");
                Console.WriteLine($"Critical hit: {critical}");

                Console.WriteLine(7 / 2);
                Console.WriteLine(7.0 / 2);
                """,
                """
                This prints four lines: `Normal hit: 12`, `Critical hit: 18`, `3` and `3.5`.

                - `damage * 1.5` mixes an int and a double, so the answer is a double. It's whole, so it prints as `18`.
                - `7 / 2` divides two ints, so the answer is a whole number and the half is thrown away.
                - `7.0 / 2` has a double on one side, so the half is kept.

                **Try this:** change the 1.5 to 1.25. The critical hit becomes 15.
                """),
            new WorkedExample(
                "Reading a double",
                """
                string typed = "7.5";
                double miles = double.Parse(typed);
                double hours = miles / 3;
                Console.WriteLine($"{miles} miles on foot takes {hours} hours.");
                """,
                """
                This prints `7.5 miles on foot takes 2.5 hours.`

                `double.Parse` reads text with a decimal point and gives back a double. The text is written into the program so the Run button has something to read; in the exercises, it comes from ReadLine.

                `miles / 3` divides a double by an int, so the answer is a double too.

                **Try this:** swap `double.Parse` for `int.Parse`, keeping `double miles`. Run it, and the program stops with an error message, because int.Parse can't read the .5. Lesson 1.3.5 explains that message.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                double damage = 10 * 1.5;
                Console.WriteLine(damage);
                """,
                "What does this print?",
                ["15", "15.0", "10", "Nothing: error, because 10 is an int"],
                0,
                "10 * 1.5 is 15, a double. A double that happens to be whole prints without a decimal point."),
            new PredictQuestion(
                """
                Console.WriteLine(7 / 2);
                Console.WriteLine(7.0 / 2);
                """,
                "What does this print?",
                ["3, then 3.5", "3.5, then 3.5", "3, then 3", "4, then 3.5"],
                0,
                "Dividing two ints gives a whole number, with the half thrown away. With a double on one side, the half is kept."),
            new PredictQuestion(
                """
                int gold = 2.5;
                Console.WriteLine(gold);
                """,
                "What happens?",
                ["Error CS0266: a double can't go into an int", "It prints 2", "It prints 2.5", "It prints 3"],
                0,
                "C# won't quietly drop the .5. A value with a decimal point needs a double variable."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Half a kilo",
                Prompt = "A potion really weighs half a kilo. Change this program so `potionWeight` holds 0.5, and it prints `A potion weighs 0.5 kg.`",
                StarterCode = """
                    int potionWeight = 1;
                    Console.WriteLine($"A potion weighs {potionWeight} kg.");
                    """,
                ExpectedOutput = "A potion weighs 0.5 kg.",
                MustContain = ["double"],
                Hint = "An int can't hold 0.5. Change the variable's type as well as its value.",
                Solution = """
                    double potionWeight = 0.5;
                    Console.WriteLine($"A potion weighs {potionWeight} kg.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A critical hit",
                Prompt = """
                    A critical hit does 1.5 times the normal damage. Write a program that keeps the normal damage, 12, in an int, works out the critical damage in a double, and prints both:

                    ```text
                    Normal hit: 12 damage
                    Critical hit: 18 damage
                    ```
                    """,
                ExpectedOutput = "Normal hit: 12 damage\nCritical hit: 18 damage",
                MustContain = ["double", "1.5"],
                MustNotContain = ["18"],
                Hint = "double critical = damage * 1.5; works it out. Then print both variables.",
                Solution = """
                    int damage = 12;
                    double critical = damage * 1.5;
                    Console.WriteLine($"Normal hit: {damage} damage");
                    Console.WriteLine($"Critical hit: {critical} damage");
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A heavier pack",
                Prompt = """
                    Write a program that asks how heavy the hero's pack is, reads the answer with `double.Parse`, and adds a lantern that weighs 2.25 kg. The check types `8.5`, so the output should be:

                    ```text
                    How heavy is your pack, in kg?
                    With the lantern, it weighs 10.75 kg.
                    ```
                    """,
                Input = ["8.5"],
                ExpectedOutput = "How heavy is your pack, in kg?\nWith the lantern, it weighs 10.75 kg.",
                MustContain = ["double.Parse("],
                MustNotContain = ["10.75"],
                Hint = "It's the same shape as int.Parse: double pack = double.Parse(Console.ReadLine() ?? \"\");. Then add 2.25.",
                Solution = """
                    Console.WriteLine("How heavy is your pack, in kg?");
                    double pack = double.Parse(Console.ReadLine() ?? "");
                    double total = pack + 2.25;
                    Console.WriteLine($"With the lantern, it weighs {total} kg.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Average damage",
                Prompt = """
                    Four hits did 12, 15, 10 and 8 damage. Write a program that adds them up in an int, then prints the average: the total divided by 4, keeping the part after the point.

                    ```text
                    Average damage: 11.25
                    ```
                    """,
                ExpectedOutput = "Average damage: 11.25",
                MustContain = ["double"],
                MustNotContain = ["11.25"],
                Hint = "An int divided by an int throws the .25 away. Divide by 4.0 instead, and keep the answer in a double.",
                Solution = """
                    int total = 12 + 15 + 10 + 8;
                    double average = total / 4.0;
                    Console.WriteLine($"Average damage: {average}");
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: on foot",
                Prompt = """
                    Without looking back, write a program that asks how many miles it is to the next town, reads a number that can have a decimal point, and prints how long the walk takes at 3 miles an hour. The check types `7.5`, so the output should be:

                    ```text
                    Miles to the next town?
                    The walk takes 2.5 hours.
                    ```
                    """,
                Input = ["7.5"],
                ExpectedOutput = "Miles to the next town?\nThe walk takes 2.5 hours.",
                MustContain = ["double.Parse("],
                MustNotContain = ["2.5 hours"],
                Hint = "Read and parse the miles into a double, then divide by 3.",
                Solution = """
                    Console.WriteLine("Miles to the next town?");
                    double miles = double.Parse(Console.ReadLine() ?? "");
                    double hours = miles / 3;
                    Console.WriteLine($"The walk takes {hours} hours.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Armour",
                Prompt = """
                    The hero's coat turns aside a quarter of every blow, so they take 0.75 of the damage. Write a program that reads how hard the blow is, as a whole number, and prints the damage that gets through. The check types `36`, so the output should be:

                    ```text
                    How hard is the blow?
                    Your coat turns part of it. You take 27 damage.
                    ```
                    """,
                Input = ["36"],
                ExpectedOutput = "How hard is the blow?\nYour coat turns part of it. You take 27 damage.",
                MustContain = ["int.Parse(", "0.75"],
                MustNotContain = ["27"],
                Hint = "The blow is a whole number, so int.Parse reads it. Multiplying it by 0.75 gives a double.",
                Solution = """
                    Console.WriteLine("How hard is the blow?");
                    int blow = int.Parse(Console.ReadLine() ?? "");
                    double taken = blow * 0.75;
                    Console.WriteLine($"Your coat turns part of it. You take {taken} damage.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Fair shares",
                Prompt = "Two travellers share 15 rations, but this program says each gets 7. Change it so it prints `Each traveller gets 7.5 rations.`",
                StarterCode = """
                    int rations = 15;
                    int travellers = 2;
                    Console.WriteLine($"Each traveller gets {rations / travellers} rations.");
                    """,
                ExpectedOutput = "Each traveller gets 7.5 rations.",
                MustNotContain = ["7.5"],
                Hint = "Dividing two ints throws the half away. Make the rations a double.",
                Solution = """
                    double rations = 15;
                    int travellers = 2;
                    Console.WriteLine($"Each traveller gets {rations / travellers} rations.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "On foot or on horseback",
                Prompt = """
                    Write a program that asks how far it is to the next town, then prints how long the journey takes on foot at 3 miles an hour, on horseback at 9 miles an hour, and how much time riding saves. The check types `13.5`, so the output should be:

                    ```text
                    How many miles to the next town?
                    On foot: 4.5 hours
                    On horseback: 1.5 hours
                    Riding saves 3 hours.
                    ```
                    """,
                Input = ["13.5"],
                ExpectedOutput = "How many miles to the next town?\nOn foot: 4.5 hours\nOn horseback: 1.5 hours\nRiding saves 3 hours.",
                MustContain = ["double.Parse("],
                MustNotContain = ["4.5", "1.5"],
                Hint = "Keep each answer in its own double: miles / 3 on foot, miles / 9 on horseback, and the first minus the second for the time saved.",
                Solution = """
                    Console.WriteLine("How many miles to the next town?");
                    double miles = double.Parse(Console.ReadLine() ?? "");

                    double onFoot = miles / 3;
                    double onHorseback = miles / 9;
                    double saved = onFoot - onHorseback;

                    Console.WriteLine($"On foot: {onFoot} hours");
                    Console.WriteLine($"On horseback: {onHorseback} hours");
                    Console.WriteLine($"Riding saves {saved} hours.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.3.d1",
                Prompt = """
                    A haste potion makes the hero 1.5 times as fast. This should print `Speed with haste: 6`, but the compiler reports `CS0266: Cannot implicitly convert type 'double' to 'int'. An explicit conversion exists (are you missing a cast?)`. Don't worry about the part about a cast; unit 1.11 covers it.
                    """,
                BrokenCode = """
                    int speed = 4;
                    int hasted = speed * 1.5;
                    Console.WriteLine($"Speed with haste: {hasted}");
                    """,
                ExpectedOutput = "Speed with haste: 6",
                Hint = "speed * 1.5 is a double. What type of variable can hold a double?",
                Solution = """
                    int speed = 4;
                    double hasted = speed * 1.5;
                    Console.WriteLine($"Speed with haste: {hasted}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.3.d2",
                Prompt = """
                    This program should read a distance with a decimal point. The check types `2.5`, so it should print:

                    ```text
                    How far is the well, in miles?
                    There and back: 5 miles
                    ```

                    Instead, it stops with an error message as soon as it reads the answer.
                    """,
                BrokenCode = """
                    Console.WriteLine("How far is the well, in miles?");
                    int miles = int.Parse(Console.ReadLine() ?? "");
                    int roundTrip = miles * 2;
                    Console.WriteLine($"There and back: {roundTrip} miles");
                    """,
                Input = ["2.5"],
                ExpectedOutput = "How far is the well, in miles?\nThere and back: 5 miles",
                Hint = "int.Parse only reads whole numbers. Which Parse reads a decimal point, and what type should the variables be?",
                Solution = """
                    Console.WriteLine("How far is the well, in miles?");
                    double miles = double.Parse(Console.ReadLine() ?? "");
                    double roundTrip = miles * 2;
                    Console.WriteLine($"There and back: {roundTrip} miles");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a double?",
                null,
                ["C#'s everyday type for numbers that can have a decimal point", "An int that can hold numbers twice as big", "Two numbers kept in one variable", "A number written twice"],
                0,
                "double holds numbers like 2.5 or -0.75, as well as whole numbers."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(7 / 2);",
                ["3", "3.5", "4", "7 / 2"],
                0,
                "Both sides are ints, so the answer is a whole number and the half is thrown away. 7.0 / 2 would give 3.5."),
            new QuizQuestion(
                "Which line is an error?",
                null,
                ["int gold = 2.5;", "double gold = 2.5;", "double gold = 2;", "int gold = 2;"],
                0,
                "A double can't go into an int, because the .5 would be lost: error CS0266. An int can go into a double."),
            new QuizQuestion(
                "What does this print?",
                "double distance = 4.0;\nConsole.WriteLine(distance);",
                ["4", "4.0", "4.00", "four"],
                0,
                "A double that happens to be whole prints without a decimal point."),
            new QuizQuestion(
                "The player types 2.5. Which line reads it?",
                null,
                ["double hours = double.Parse(Console.ReadLine() ?? \"\");", "int hours = int.Parse(Console.ReadLine() ?? \"\");", "double hours = Console.ReadLine() ?? \"\";", "double hours = int.Parse(Console.ReadLine() ?? \"\");"],
                0,
                "double.Parse reads a decimal point; int.Parse doesn't. And ReadLine on its own gives text, which can't go into a double."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.3.c1", "What is a double?", "C#'s everyday type for numbers that can have a decimal point, such as 2.5 or -0.75."),
            new RecapCard("1.3.3.c2", "What do 7 / 2 and 7.0 / 2 give?", "7 / 2 is 3, because two ints give a whole number. 7.0 / 2 is 3.5."),
            new RecapCard("1.3.3.c3", "How do you read a number with a decimal point from the player?", "double number = double.Parse(Console.ReadLine() ?? \"\");"),
            new RecapCard("1.3.3.c4", "Can a double go into an int variable?", "No: that's error CS0266, because the part after the point would be lost. An int can go into a double, though."),
        ],
    };

    private static LessonContent TidyNumbers() => new()
    {
        LessonId = "1.3.4",
        Concept = """
            Doubles can come out with a long tail of digits. Put prices up 15% on a 12-gold potion:

            ```
            double price = 12 * 1.15;
            Console.WriteLine($"Price: {price} gold");
            ```

            ```text
            Price: 13.799999999999999 gold
            ```

            The maths is fine: the value is just a hair under 13.8. But no shopkeeper talks like that. You want `13.80`.

            A **format specifier** says how to show a value. In string interpolation, it goes inside the braces, after the value and a colon:

            ```
            Console.WriteLine($"Price: {price:F2} gold");
            ```

            ```text
            Price: 13.80 gold
            ```

            **Piece by piece:**

            - `price` is the value to show, as before.
            - The colon says "a format specifier comes next".
            - `F` means a fixed number of decimal places, and `2` says how many.

            Think of a price tag. The shopkeeper rounds the price to write it on the tag, but the coins in the till are still exact.

            **Choose the number of places.** `F0` shows none, `F1` one, `F2` two, `F3` three, and so on. The last digit shown is rounded to the nearest: with F2, 2.346 shows as `2.35` and 2.344 as `2.34`.

            ```
            double miles = 10.0 / 3;
            Console.WriteLine($"{miles:F0} | {miles:F1} | {miles:F3}");
            ```

            ```text
            3 | 3.3 | 3.333
            ```

            **Only the text is rounded.** The variable keeps its full value. `{price:F2}` changes what's shown, not what's stored, so keep doing maths with the full value and round only when you show it. That's rounding for display.

            **It works on ints too.** With `int gold = 7;`, `{gold:F2}` shows `7.00`.

            **The rules:**

            1. The format specifier goes inside the braces of an interpolated string, after a colon: `{price:F2}`.
            2. No space between the colon and the F.
            3. A capital F, then the number of decimal places.

            **Common mistakes:**

            - Leaving out the `$`: `"Price: {price:F2}"` is ordinary text, so it prints `Price: {price:F2}`, braces and all.
            - Putting it outside the braces: `$"{price}:F2"` prints `13.799999999999999:F2`.

            There are other format specifiers too, such as one that puts commas in big numbers. Lesson 1.11.9 shows them.
            """,
        UnderTheHood = """
            When C# builds an interpolated string, it turns each value in braces into text. A double on its own becomes the shortest text that leads back to exactly the same double. For `price`, that's 13.799999999999999: 13.8 would be a slightly different double, so C# can't use it.

            With a format specifier, C# hands the F2 to the value as it turns it into text, and the text is rounded to 2 places on the way. The variable itself is never touched. The next line of code still sees 13.799999999999999.

            The decimal point in the text depends on the language a program runs in. Sharpen runs every program in US English, so it's always a dot. The same program on a computer set to German would show 13,80.
            """,
        Examples =
        [
            new WorkedExample(
                "Two decimal places",
                """
                double price = 12 * 1.15;
                Console.WriteLine($"Price: {price} gold");
                Console.WriteLine($"Price: {price:F2} gold");
                """,
                """
                This prints `Price: 13.799999999999999 gold` and then `Price: 13.80 gold`.

                Both lines show the same variable. The first shows it in full; the second has `:F2` after the name, so it's shown with exactly two decimal places, rounded to the nearest.

                **Try this:** change `F2` to `F4`, and see how many places come out.
                """),
            new WorkedExample(
                "As many places as you like",
                """
                double miles = 10.0 / 3;
                Console.WriteLine($"{miles:F0} miles");
                Console.WriteLine($"{miles:F1} miles");
                Console.WriteLine($"{miles:F3} miles");
                """,
                """
                This prints `3 miles`, `3.3 miles` and `3.333 miles`.

                `miles` holds 3.3333333333333335. F0 shows no decimal places, F1 one, and F3 three. The number in the specifier is the number of places.

                **Try this:** change `10.0` to `20.0`. F0 now shows `7`, because 6.666... rounds up.
                """),
            new WorkedExample(
                "Round only when you show it",
                """
                int gold = 7;
                double share = gold / 3.0;
                Console.WriteLine($"You found {gold:F2} gold.");
                Console.WriteLine($"Each of three shares is {share:F2} gold.");
                Console.WriteLine($"Three shares make {share * 3:F2} gold.");
                """,
                """
                This prints `You found 7.00 gold.`, `Each of three shares is 2.33 gold.` and `Three shares make 7.00 gold.`

                - F2 works on the int `gold` as well, showing `7.00`.
                - `share` holds 2.3333333333333335, and only the text shows 2.33.
                - `share * 3` uses the full value, so it comes back to 7. If the shares had really been rounded to 2.33, three of them would make 6.99, and a coin would have gone missing.

                A sum can go inside the braces too, with the format specifier after it.

                **Try this:** change the first line to `int gold = 10;` and predict all three lines.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                double hp = 2.0 / 3;
                Console.WriteLine($"{hp:F2}");
                """,
                "What does this print?",
                ["0.67", "0.66", "0.6666666666666666", "0.7"],
                0,
                "2.0 / 3 is 0.666..., and F2 shows two decimal places, rounded to the nearest: 0.67."),
            new PredictQuestion(
                """
                double weight = 4.567;
                Console.WriteLine($"{weight:F2}");
                Console.WriteLine(weight);
                """,
                "What does this print?",
                ["4.57, then 4.567", "4.57, then 4.57", "4.56, then 4.567", "4.567, then 4.57"],
                0,
                "F2 only changes the text shown. The variable still holds 4.567, so the second line shows it in full."),
            new PredictQuestion(
                """
                double price = 2.5;
                Console.WriteLine($"Price: {price:F2}");
                """,
                "What does this print?",
                ["Price: 2.50", "Price: 2.5", "Price: 3", "Price: 2.5:F2"],
                0,
                "F2 always shows exactly two decimal places, adding a 0 when it needs one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Tidy the lantern",
                Prompt = "Prices are up 10%, so a 7-gold lantern costs `7 * 1.1`. This program prints `A lantern costs 7.700000000000001 gold.` Add a format specifier so it prints `A lantern costs 7.70 gold.`",
                StarterCode = """
                    double price = 7 * 1.1;
                    Console.WriteLine($"A lantern costs {price} gold.");
                    """,
                ExpectedOutput = "A lantern costs 7.70 gold.",
                MustContain = [":F2}"],
                Hint = "Inside the braces, after price, add a colon and F2.",
                Solution = """
                    double price = 7 * 1.1;
                    Console.WriteLine($"A lantern costs {price:F2} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e2",
                Tier = ExerciseTier.Core,
                Title = "One decimal place",
                Prompt = """
                    Write a program that keeps `10.0 / 3` in a double called `miles`, then prints it with one decimal place:

                    ```text
                    The camp is 3.3 miles away.
                    ```
                    """,
                ExpectedOutput = "The camp is 3.3 miles away.",
                MustContain = [":F1}"],
                MustNotContain = ["3.3"],
                Hint = "F1 shows one decimal place: {miles:F1}.",
                Solution = """
                    double miles = 10.0 / 3;
                    Console.WriteLine($"The camp is {miles:F1} miles away.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e3",
                Tier = ExerciseTier.Core,
                Title = "No decimals at all",
                Prompt = """
                    A blessing adds 15% to a strength of 14. Write a program that works out `14 * 1.15` in a double and prints it with no decimal places:

                    ```text
                    Blessed strength: 16
                    ```
                    """,
                ExpectedOutput = "Blessed strength: 16",
                MustContain = [":F0}"],
                MustNotContain = ["16"],
                Hint = "F0 shows no decimal places, rounding to the nearest whole number.",
                Solution = """
                    double strength = 14 * 1.15;
                    Console.WriteLine($"Blessed strength: {strength:F0}");
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The storm price",
                Prompt = """
                    Write a program that reads a price with `double.Parse`, puts it up 15% for the storm by multiplying it by 1.15, and prints the new price with two decimal places. The check types `18`, so the output should be:

                    ```text
                    Price before the storm?
                    Price now: 20.70 gold
                    ```
                    """,
                Input = ["18"],
                ExpectedOutput = "Price before the storm?\nPrice now: 20.70 gold",
                MustContain = ["double.Parse(", ":F2}"],
                MustNotContain = ["20.7"],
                Hint = "Read and parse the price, multiply it by 1.15 into another double, and show that with :F2.",
                Solution = """
                    Console.WriteLine("Price before the storm?");
                    double price = double.Parse(Console.ReadLine() ?? "");
                    double stormPrice = price * 1.15;
                    Console.WriteLine($"Price now: {stormPrice:F2} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: how long a walk",
                Prompt = """
                    Without looking back, write a program that reads the miles to the next town as a whole number and prints how long the walk takes at 3 miles an hour, with one decimal place. The check types `20`, so the output should be:

                    ```text
                    Miles to the next town?
                    The walk takes 6.7 hours.
                    ```
                    """,
                Input = ["20"],
                ExpectedOutput = "Miles to the next town?\nThe walk takes 6.7 hours.",
                MustContain = ["int.Parse(", ":F1}"],
                MustNotContain = ["6.7"],
                Hint = "miles / 3 with two ints throws the decimals away. Divide by 3.0 to keep them, then show the answer with F1.",
                Solution = """
                    Console.WriteLine("Miles to the next town?");
                    int miles = int.Parse(Console.ReadLine() ?? "");
                    double hours = miles / 3.0;
                    Console.WriteLine($"The walk takes {hours:F1} hours.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Average of three hits",
                Prompt = """
                    Write a program that reads three hits as whole numbers and prints their average with one decimal place. The check types `14`, `9` and `11`, so the output should be:

                    ```text
                    First hit?
                    Second hit?
                    Third hit?
                    Average: 11.3 damage
                    ```
                    """,
                Input = ["14", "9", "11"],
                ExpectedOutput = "First hit?\nSecond hit?\nThird hit?\nAverage: 11.3 damage",
                MustContain = ["int.Parse(", ":F1}"],
                MustNotContain = ["11.3"],
                Hint = "Add the three hits into an int total, divide by 3.0 to get a double, and show it with F1.",
                Solution = """
                    Console.WriteLine("First hit?");
                    int first = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Second hit?");
                    int second = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Third hit?");
                    int third = int.Parse(Console.ReadLine() ?? "");

                    int total = first + second + third;
                    double average = total / 3.0;
                    Console.WriteLine($"Average: {average:F1} damage");
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Fix the formats",
                Prompt = """
                    Each of these lines has a format specifier mistake. Fix them so the program prints:

                    ```text
                    Gold: 0.67
                    Weight: 3.3 kg
                    ```
                    """,
                StarterCode = """
                    double gold = 2.0 / 3;
                    double weight = 10.0 / 3;
                    Console.WriteLine("Gold: {gold:F2}");
                    Console.WriteLine($"Weight: {weight}:F1 kg");
                    """,
                ExpectedOutput = "Gold: 0.67\nWeight: 3.3 kg",
                MustNotContain = ["0.67", "3.3 kg"],
                Hint = "A format specifier only works inside the braces of an interpolated string, and interpolation needs the $.",
                Solution = """
                    double gold = 2.0 / 3;
                    double weight = 10.0 / 3;
                    Console.WriteLine($"Gold: {gold:F2}");
                    Console.WriteLine($"Weight: {weight:F1} kg");
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Selling pelts",
                Prompt = """
                    A merchant pays 2.3 gold for each wolf pelt, and the hunters' guild takes 6% of the sale: the sale times 0.06. Write a program that reads how many pelts you're selling and prints the price of each, the sale, the fee and what you keep, all with two decimal places. The check types `7`, so the output should be:

                    ```text
                    How many wolf pelts are you selling?
                    7 pelts at 2.30 gold each: 16.10 gold
                    Guild fee: 0.97 gold
                    You keep 15.13 gold.
                    ```
                    """,
                Input = ["7"],
                ExpectedOutput = "How many wolf pelts are you selling?\n7 pelts at 2.30 gold each: 16.10 gold\nGuild fee: 0.97 gold\nYou keep 15.13 gold.",
                MustContain = ["int.Parse(", ":F2}"],
                MustNotContain = ["16.1", "0.97", "15.13"],
                Hint = "Keep the full values in doubles: the sale is pelts times the price, the fee is the sale times 0.06, and what you keep is the sale minus the fee. Use :F2 only when you print.",
                Solution = """
                    Console.WriteLine("How many wolf pelts are you selling?");
                    int pelts = int.Parse(Console.ReadLine() ?? "");

                    double pricePerPelt = 2.3;
                    double sale = pelts * pricePerPelt;
                    double fee = sale * 0.06;
                    double kept = sale - fee;

                    Console.WriteLine($"{pelts} pelts at {pricePerPelt:F2} gold each: {sale:F2} gold");
                    Console.WriteLine($"Guild fee: {fee:F2} gold");
                    Console.WriteLine($"You keep {kept:F2} gold.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.4.d1",
                Prompt = "This should print `Your share: 3.33 gold`, but it prints `Your share: {share:F2} gold`, braces and all.",
                BrokenCode = """
                    double share = 10.0 / 3;
                    Console.WriteLine("Your share: {share:F2} gold");
                    """,
                ExpectedOutput = "Your share: 3.33 gold",
                Hint = "Without one character in front of the quotes, the braces are just text.",
                Solution = """
                    double share = 10.0 / 3;
                    Console.WriteLine($"Your share: {share:F2} gold");
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.4.d2",
                Prompt = "This should print `Distance: 6.7 miles`, but it prints `Distance: 6.666666666666667:F1 miles`.",
                BrokenCode = """
                    double distance = 20.0 / 3;
                    Console.WriteLine($"Distance: {distance}:F1 miles");
                    """,
                ExpectedOutput = "Distance: 6.7 miles",
                Hint = "Anything after the closing brace is ordinary text. Where does the format specifier have to go?",
                Solution = """
                    double distance = 20.0 / 3;
                    Console.WriteLine($"Distance: {distance:F1} miles");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does {price:F2} do in an interpolated string?",
                null,
                ["Shows price with exactly 2 decimal places", "Changes price so it has 2 decimal places", "Multiplies price by 2", "Shows the first 2 digits of price"],
                0,
                "A format specifier changes how a value is shown, not the value itself. F2 means 2 decimal places."),
            new QuizQuestion(
                "What does this print?",
                "double damage = 9.876;\nConsole.WriteLine($\"{damage:F1}\");",
                ["9.9", "9.8", "9.87", "10"],
                0,
                "F1 shows one decimal place, rounded to the nearest: 9.876 is nearer 9.9 than 9.8."),
            new QuizQuestion(
                "price holds 4.567. After Console.WriteLine($\"{price:F2}\"); runs, what does price hold?",
                null,
                ["4.567, as before", "4.57", "4.56", "\"4.57\", as text"],
                0,
                "Only the text shown is rounded. The variable keeps its full value."),
            new QuizQuestion(
                "What does this print?",
                "int gold = 7;\nConsole.WriteLine($\"{gold:F2}\");",
                ["7.00", "7", "Nothing: F2 only works on doubles", "0.07"],
                0,
                "F works on ints too, adding the decimal places."),
            new QuizQuestion(
                "pi holds 3.14159. Which line prints 3.14?",
                null,
                ["Console.WriteLine($\"{pi:F2}\");", "Console.WriteLine(\"{pi:F2}\");", "Console.WriteLine($\"{pi}:F2\");", "Console.WriteLine($\"{pi:2}\");"],
                0,
                "The specifier goes inside the braces of an interpolated string, after a colon, as F and the number of places."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.4.c1", "What is a format specifier?", "The part after the colon in {price:F2} that says how to show a value."),
            new RecapCard("1.3.4.c2", "What does F2 do?", "Shows a number with exactly 2 decimal places, rounded to the nearest. F0, F1 and F3 show 0, 1 and 3."),
            new RecapCard("1.3.4.c3", "Does {price:F2} change price?", "No. Only the text shown is rounded; the variable keeps its full value, so keep doing maths with it."),
        ],
    };

    private static LessonContent WhenThePlayerTypesSomethingUnexpected() => new()
    {
        LessonId = "1.3.5",
        Concept = """
            Your program asks how many potions, and the player types `three`. The program compiled without errors and started fine. But int.Parse can't read `three` as a number, and it won't make one up. So the program stops, right there:

            ```text
            FormatException: The input string 'three' was not in a correct format.
            ```

            That's an **exception**: an error that happens while the program is running. The errors in lesson 1.1.4 come from the compiler, before the program starts, and nothing runs until you fix them. An exception comes later, partway through, and often only for some answers. Type `3` and everything works; type `three` and it stops.

            Think of a shopkeeper handed a button instead of a coin. The sale can't go on, and there's no sensible way to pretend it can.

            **When one happens:** unless something deals with it, the program stops on that line. Whatever it printed before stays in the console, and nothing after that line runs. Sharpen shows THE PROGRAM CRASHED, the exception's name and message, and what it means in plain English.

            **Reading one.** Take `FormatException: The input string 'three' was not in a correct format.`

            - The name before the colon says what kind of problem it is. A FormatException means some text wasn't in a form the method could read.
            - The message after it says what went wrong, here with the text that caused it: `three`.
            - To find the line, look for the Parse that read that answer.

            **What int.Parse accepts:** digits, with a `-` or `+` in front if you like, and spaces before or after. So ` 42 `, `-5`, `+7` and `007` all work; the last one becomes 7. Anything else is a FormatException: a word, extra text like `3 potions`, a decimal point like `2.5`, a comma like `1,000`, or an empty line. `double.Parse` accepts all that, and a decimal point too.

            **Too big for an int:** an int holds whole numbers up to 2,147,483,647. Type `3000000000`, and int.Parse stops with a different exception:

            ```text
            OverflowException: Value was either too large or too small for an Int32.
            ```

            Int32 is another name for int. Unit 1.10 has types for bigger numbers.

            **What you can do now.** Checking an answer before you parse it needs `if`, from unit 1.4, and lesson 1.4.8 shows TryParse, which checks the text instead of stopping. Until then, make the right answer the easy one:

            1. Say what to type: `How many potions? (a whole number, like 3)`.
            2. Match the type to the answer. If a decimal is a fair answer, use double.Parse.
            3. Only parse what you'll do maths with. A room key like `12B` or a code like `0042` stays text: parsing would stop at the B, or turn 0042 into 42.
            4. Read the answers in the order you ask for them.
            5. Try odd answers yourself: a word, a decimal, an empty line, a huge number. Know what your program does with each.
            """,
        UnderTheHood = """
            Why does int.Parse stop the whole program, rather than give back 0? Because 0 would hide the mistake. The player would get 0 potions, nobody would know why, and the problem would show up somewhere else, later, looking like something different. An exception is loud on purpose: it stops where the problem happened and says what it was.

            When int.Parse finds text it can't read, it doesn't give back a number at all. It stops, and sends a FormatException out to the code that used it. Your code has nothing there to deal with it, so the exception carries on out of your program, and the program ends. Unit 4.1 shows code that catches an exception and carries on.

            You'll meet other exceptions as you go. Dividing a whole number by zero is one: if the player types 0 and your program divides an int by it, it stops with a DivideByZeroException. Another is the reason for `?? ""`: without it, when the input runs out, int.Parse would be handed null and stop with an ArgumentNullException. With `?? ""`, it's handed empty text instead, and the FormatException shows the answer was empty: `''`.
            """,
        Examples =
        [
            new WorkedExample(
                "What int.Parse accepts",
                """
                int a = int.Parse(" 42 ");
                int b = int.Parse("-5");
                int c = int.Parse("+7");
                int d = int.Parse("007");
                Console.WriteLine($"{a} {b} {c} {d}");
                """,
                """
                This prints `42 -5 7 7`.

                - The spaces around 42 are ignored.
                - A minus sign makes the number negative, and a plus sign is allowed too.
                - `"007"` becomes the number 7: a number has no leading zeros.

                **Try this:** change `"-5"` to `"five"` and run it. The program stops with `FormatException: The input string 'five' was not in a correct format.`, and nothing is printed, because the exception happens before the WriteLine.
                """),
            new WorkedExample(
                "Text that stays text",
                """
                string roomKey = "12B";
                string vaultCode = "0042";
                int vaultNumber = int.Parse(vaultCode);

                Console.WriteLine($"Your room: {roomKey}");
                Console.WriteLine($"The code as text: {vaultCode}");
                Console.WriteLine($"The code as a number: {vaultNumber}");
                """,
                """
                This prints `Your room: 12B`, `The code as text: 0042` and `The code as a number: 42`.

                The room key is never parsed, so the B is no problem. The vault code shows why parsing isn't always right: as a number, 0042 is just 42, and the zeros that make it a code are gone. Codes, keys and names stay text; amounts get parsed.

                **Try this:** add `int room = int.Parse(roomKey);` at the end. The program prints its three lines and then stops with a FormatException about '12B'.
                """),
            new WorkedExample(
                "The right Parse for the answer",
                """
                string hoursText = "2.5";
                double hours = double.Parse(hoursText);
                Console.WriteLine($"You rest for {hours} hours and recover {hours * 20} health.");
                """,
                """
                This prints `You rest for 2.5 hours and recover 50 health.`

                Half an hour is a fair answer to "how long will you rest?", so this program reads it with double.Parse. The text is written into the program so the Run button has something to read; in a game, it would come from ReadLine.

                **Try this:** change `double` to `int` in both places. The program stops with a FormatException, because int.Parse can't read the decimal point.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int arrows = int.Parse("12 arrows");
                Console.WriteLine(arrows);
                """,
                "What happens?",
                ["It stops with a FormatException", "It prints 12", "It prints 12 arrows", "The compiler reports an error"],
                0,
                "int.Parse reads only digits, a sign and spaces round them. The word arrows means it can't read the text, so it stops. The compiler can't see that coming: the code itself is fine."),
            new PredictQuestion(
                """
                Console.WriteLine("Counting the gold...");
                int gold = int.Parse("ten");
                Console.WriteLine($"You have {gold} gold.");
                """,
                "What ends up in the console?",
                ["Counting the gold..., and then the FormatException", "Only the FormatException", "Counting the gold... and You have 0 gold.", "Nothing: the program never starts"],
                0,
                "Statements run in order. The first line prints, then int.Parse stops the program, so the last line never runs."),
            new PredictQuestion(
                """
                int gold = int.Parse(" 30 ");
                Console.WriteLine(gold + 5);
                """,
                "What does this print?",
                ["35", "It stops with a FormatException", " 30 5", "305"],
                0,
                "int.Parse ignores spaces before and after the digits, so gold is 30."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Not a number at all",
                Prompt = """
                    The check types `12B`, the number on a room key, and this program stops with `FormatException: The input string '12B' was not in a correct format.` The key is only printed, never used in a sum, so it doesn't need parsing. Fix the program so it prints:

                    ```text
                    Which room are you in? (the number on your key)
                    Room 12B is up the stairs on the left.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Which room are you in? (the number on your key)");
                    int room = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine($"Room {room} is up the stairs on the left.");
                    """,
                Input = ["12B"],
                ExpectedOutput = "Which room are you in? (the number on your key)\nRoom 12B is up the stairs on the left.",
                MustNotContain = ["int.Parse", "12B"],
                Hint = "Keep the answer just as ReadLine gives it: in a string variable, with no Parse at all.",
                Solution = """
                    Console.WriteLine("Which room are you in? (the number on your key)");
                    string room = Console.ReadLine() ?? "";
                    Console.WriteLine($"Room {room} is up the stairs on the left.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Say what to type",
                Prompt = """
                    You already have 10 arrows. Write a program whose prompt tells the player exactly what to type, then reads how many more they buy and prints the new total. The check types ` 20 `, with a space on each side, which int.Parse ignores. The output should be:

                    ```text
                    How many arrows will you buy? (a whole number, like 12)
                    You now have 30 arrows.
                    ```
                    """,
                Input = [" 20 "],
                ExpectedOutput = "How many arrows will you buy? (a whole number, like 12)\nYou now have 30 arrows.",
                MustContain = ["int.Parse("],
                MustNotContain = ["30"],
                Hint = "Print the whole prompt, hint and all, then parse the answer and add 10.",
                Solution = """
                    Console.WriteLine("How many arrows will you buy? (a whole number, like 12)");
                    int bought = int.Parse(Console.ReadLine() ?? "");
                    int arrows = bought + 10;
                    Console.WriteLine($"You now have {arrows} arrows.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Losses are negative",
                Prompt = """
                    Your reputation with the Ashford guards starts at 40. Write a program that asks for a change in reputation, which can be negative, adds it on and prints the new reputation. The check types `-15`, so the output should be:

                    ```text
                    Change in reputation? (a whole number, minus for a loss)
                    Reputation with the guards: 25
                    ```
                    """,
                Input = ["-15"],
                ExpectedOutput = "Change in reputation? (a whole number, minus for a loss)\nReputation with the guards: 25",
                MustContain = ["int.Parse("],
                MustNotContain = ["25"],
                Hint = "int.Parse reads the minus sign, so adding the change with += takes 15 away.",
                Solution = """
                    int reputation = 40;
                    Console.WriteLine("Change in reputation? (a whole number, minus for a loss)");
                    reputation += int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine($"Reputation with the guards: {reputation}");
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Hours of rest",
                Prompt = """
                    Resting brings back 20 health an hour, and the player can rest for part of an hour. Write a program that asks how long they'll rest, tells them to type a number like 1.5, reads it with the right Parse and prints the health they get back. The check types `1.5`, so the output should be:

                    ```text
                    How many hours will you rest? (a number, like 1.5)
                    You recover 30 health.
                    ```
                    """,
                Input = ["1.5"],
                ExpectedOutput = "How many hours will you rest? (a number, like 1.5)\nYou recover 30 health.",
                MustContain = ["double.Parse("],
                MustNotContain = ["30"],
                Hint = "A decimal is a fair answer here, so int.Parse would stop. Read it with double.Parse, then multiply by 20.",
                Solution = """
                    Console.WriteLine("How many hours will you rest? (a number, like 1.5)");
                    double hours = double.Parse(Console.ReadLine() ?? "");
                    double recovered = hours * 20;
                    Console.WriteLine($"You recover {recovered} health.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: name, then level",
                Prompt = """
                    Without looking back, write a program that asks for a hero's name and then their level, telling the player the level is a whole number, and prints the level the hero reaches next. The check types `Ayla` and then `3`, so the output should be:

                    ```text
                    Hero's name?
                    Level? (a whole number)
                    Ayla reaches level 4!
                    ```
                    """,
                Input = ["Ayla", "3"],
                ExpectedOutput = "Hero's name?\nLevel? (a whole number)\nAyla reaches level 4!",
                MustContain = ["int.Parse("],
                MustNotContain = ["Ayla", "level 4"],
                Hint = "Read the name as text and the level with int.Parse, in the order you ask for them. The next level is level + 1.",
                Solution = """
                    Console.WriteLine("Hero's name?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Level? (a whole number)");
                    int level = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine($"{name} reaches level {level + 1}!");
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Make it clear, make it work",
                Prompt = """
                    This program's question doesn't say what to type, and it reads the answer with int.Parse, so it stops with a FormatException when the check types `2.5`. Change the prompt to `How many hours will you ride? (a number, like 2.5)` and read the answer so a decimal works. Riding covers 9 miles an hour. The output should be:

                    ```text
                    How many hours will you ride? (a number, like 2.5)
                    You cover 22.5 miles.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Ride?");
                    int hours = int.Parse(Console.ReadLine() ?? "");
                    int miles = hours * 9;
                    Console.WriteLine($"You cover {miles} miles.");
                    """,
                Input = ["2.5"],
                ExpectedOutput = "How many hours will you ride? (a number, like 2.5)\nYou cover 22.5 miles.",
                MustContain = ["double.Parse("],
                MustNotContain = ["22.5"],
                Hint = "Three changes: the prompt's text, double.Parse instead of int.Parse, and double for both variables.",
                Solution = """
                    Console.WriteLine("How many hours will you ride? (a number, like 2.5)");
                    double hours = double.Parse(Console.ReadLine() ?? "");
                    double miles = hours * 9;
                    Console.WriteLine($"You cover {miles} miles.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A code, not an amount",
                Prompt = """
                    The vault door's code is four digits, and the zeros at the front matter. Write a program that asks for the code and repeats it back exactly as typed. Parsing would turn `0042` into 42, so keep it as text. The check types `0042`, so the output should be:

                    ```text
                    Vault code? (four digits)
                    You turn the dials to 0042. Click.
                    ```
                    """,
                Input = ["0042"],
                ExpectedOutput = "Vault code? (four digits)\nYou turn the dials to 0042. Click.",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["int.Parse", "0042"],
                Hint = "A code is never used in a sum, so it stays a string, just as ReadLine gives it.",
                Solution = """
                    Console.WriteLine("Vault code? (four digits)");
                    string code = Console.ReadLine() ?? "";
                    Console.WriteLine($"You turn the dials to {code}. Click.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The ferry",
                Prompt = """
                    The ferry to Gullhaven charges 2 gold for each passenger and 0.3 gold for each kilo of bags. Write a program that asks for a name, the size of the party and the weight of the bags, with prompts that say what to type. Then print a ticket with each amount to two decimal places. The check types `Cole`, `3` and `7.5`, so the output should be:

                    ```text
                    Ferry to Gullhaven
                    Your name?
                    How many in your party? (a whole number, like 2)
                    Weight of your bags in kg? (a number, like 4.5)
                    Ticket for Cole, party of 3
                    Passengers: 6.00 gold
                    Bags: 2.25 gold
                    Total: 8.25 gold
                    ```
                    """,
                Input = ["Cole", "3", "7.5"],
                ExpectedOutput = "Ferry to Gullhaven\nYour name?\nHow many in your party? (a whole number, like 2)\nWeight of your bags in kg? (a number, like 4.5)\nTicket for Cole, party of 3\nPassengers: 6.00 gold\nBags: 2.25 gold\nTotal: 8.25 gold",
                MustContain = ["int.Parse(", "double.Parse(", ":F2}"],
                MustNotContain = ["Cole", "6.00", "2.25", "8.25"],
                Hint = "Choose each answer's type: the name stays text, the party is a whole number, the bags can have a decimal. Work out each fare, add them up, and show each with :F2.",
                Solution = """
                    Console.WriteLine("Ferry to Gullhaven");
                    Console.WriteLine("Your name?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("How many in your party? (a whole number, like 2)");
                    int party = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Weight of your bags in kg? (a number, like 4.5)");
                    double bags = double.Parse(Console.ReadLine() ?? "");

                    int passengerFare = party * 2;
                    double bagFare = bags * 0.3;
                    double total = passengerFare + bagFare;

                    Console.WriteLine($"Ticket for {name}, party of {party}");
                    Console.WriteLine($"Passengers: {passengerFare:F2} gold");
                    Console.WriteLine($"Bags: {bagFare:F2} gold");
                    Console.WriteLine($"Total: {total:F2} gold");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.5.d1",
                Prompt = """
                    This program asks for a name and then an amount of gold. The check types `Ayla` and then `30`, but the program stops with `FormatException: The input string 'Ayla' was not in a correct format.` Fix it so it prints:

                    ```text
                    Your name?
                    Gold to deposit? (a whole number)
                    Ayla deposits 30 gold.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Your name?");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Gold to deposit? (a whole number)");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"{name} deposits {gold} gold.");
                    """,
                Input = ["Ayla", "30"],
                ExpectedOutput = "Your name?\nGold to deposit? (a whole number)\nAyla deposits 30 gold.",
                Hint = "The message says int.Parse was handed Ayla. Which question does the first ReadLine answer?",
                Solution = """
                    Console.WriteLine("Your name?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Gold to deposit? (a whole number)");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine($"{name} deposits {gold} gold.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.5.d2",
                Prompt = """
                    This program asks one question but reads two answers. The check types `3` and nothing more, so the second ReadLine finds no input, and the program stops with `FormatException: The input string '' was not in a correct format.` Fix it so it prints:

                    ```text
                    How many potions? (a whole number)
                    You buy 3 potions for 36 gold.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("How many potions? (a whole number)");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    int cost = int.Parse(Console.ReadLine() ?? "") * 12;
                    Console.WriteLine($"You buy {potions} potions for {cost} gold.");
                    """,
                Input = ["3"],
                ExpectedOutput = "How many potions? (a whole number)\nYou buy 3 potions for 36 gold.",
                Hint = "The '' in the message means Parse was handed empty text. In the editor, this program would sit waiting for a second answer nobody was asked for. The cost should use the number you already have.",
                Solution = """
                    Console.WriteLine("How many potions? (a whole number)");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    int cost = potions * 12;
                    Console.WriteLine($"You buy {potions} potions for {cost} gold.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an exception?",
                null,
                ["An error that happens while the program is running", "An error the compiler finds before the program runs", "A warning that doesn't stop anything", "A line the program skips"],
                0,
                "An exception happens partway through a run, often because of what was typed. Unless something deals with it, the program stops."),
            new QuizQuestion(
                "Which answer makes int.Parse stop with a FormatException?",
                null,
                ["2.5", " 25 ", "-25", "025"],
                0,
                "int.Parse reads digits, a sign and spaces round them. A decimal point isn't allowed, so 2.5 needs double.Parse."),
            new QuizQuestion(
                "A program prints two lines, then an exception happens on its third line. What's in the console?",
                null,
                ["The two lines, then the exception's message", "Only the exception's message", "Every line of the program, then the message", "Nothing: the program never started"],
                0,
                "Lines that ran before the exception have already printed. Nothing after the line that failed runs."),
            new QuizQuestion(
                "How is an exception different from a compiler error?",
                null,
                ["A compiler error stops the code before it runs; an exception stops it partway through", "They're two names for the same thing", "An exception is found by the compiler, before the program runs", "A compiler error only happens when the player types something"],
                0,
                "The compiler checks the code before anything runs. An exception happens while it's running, often only for some answers."),
            new QuizQuestion(
                "Before unit 1.4, what's the best way to stop a player typing three when you need 3?",
                null,
                ["Make the prompt say what to type, like (a whole number, like 3)", "Read the answer with int.Parse twice", "Leave out the ?? \"\"", "Use a double variable without parsing"],
                0,
                "You can't check the answer yet, so make the right answer the easy one. Lesson 1.4.8 shows how to check it."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.5.c1", "What is an exception?", "An error that happens while the program is running. Unless something deals with it, the program stops on that line."),
            new RecapCard("1.3.5.c2", "What does int.Parse accept?", "Digits, with a + or - in front if needed and spaces around them. Anything else, like a word, 2.5 or an empty line, is a FormatException."),
            new RecapCard("1.3.5.c3", "What does FormatException: The input string 'ten' was not in a correct format. mean?", "A Parse method was handed text it couldn't read as a number: here, ten."),
            new RecapCard("1.3.5.c4", "How do you make the right answer easy, before you can check input?", "Say what to type in the prompt, use double.Parse when a decimal is fair, and keep codes and names as text."),
        ],
    };

    private static LessonContent ProjectThePotionShop() => new()
    {
        LessonId = "1.3.6",
        Concept = """
            **What you'll build:** the Bubbling Flask, a potion shop in Emberfall's market. The shopkeeper greets the player by name, explains today's price, sells as many healing potions as they ask for, and tells them how much gold they'll have left and how much heavier their pack is.

            **A sample run.** In the editor, with `Ayla`, `3` and `50` typed, the console shows:

            ```text
            === The Bubbling Flask ===
            What's your name, traveller?
            Ayla
            Welcome, Ayla!
            The north road is closed, so prices are up 15%.
            A healing potion costs 13.80 gold.
            How many would you like? (a whole number)
            3
            3 potions cost 41.40 gold.
            How much gold do you have? (a whole number)
            50
            You'll have 8.60 gold left.
            Your pack is 1.2 kg heavier.
            Safe travels, Ayla!
            ```

            **The numbers:**

            - A healing potion normally costs 12 gold. The closed road puts prices up 15%, so today's price is `12 * 1.15`.
            - Each potion weighs 0.4 kg.
            - The gold left is the player's gold minus the cost. Assume they can afford it: unit 1.4 shows how to check.

            **The plan:**

            1. Print the shop's sign, ask the player's name and welcome them.
            2. Work out today's price and show it with two decimal places.
            3. Ask how many potions, parse the answer and show what they cost.
            4. Ask how much gold the player has and show what will be left.
            5. Show how much heavier their pack is, with one decimal place.
            6. Say goodbye by name.
            7. Try odd answers, then make the questions say what to type.

            Each step is one exercise below, and each starts from the answer to the one before. The last exercise asks you to build the whole shop again, from an empty file.
            """,
        UnderTheHood = """
            A program like this is built a step at a time, and run after every step. Write the sign and the welcome, run it, and check the output. Then add the price and run it again. When something goes wrong, you know it's in the few lines you just added.

            Before writing any code, sort the values into three kinds. Some are fixed, written into the program: 12 gold, the 15% rise, 0.4 kg. Some the player types: the name, how many potions, their gold. And some are worked out from the others: the price, the cost, the gold left, the weight. Each worked-out value gets its own variable with a clear name.

            Keep full values in the variables and round only when you show them. The cost is worked out from the full price, 13.799999999999999, not from the 13.80 on the screen.

            Testing means trying answers a real player might give, not just the ones you expect. Type `three`, `2.5` or nothing at all, and watch what happens. You can't stop those exceptions yet, but you can make the questions say exactly what to type, and you'll know what to fix when TryParse arrives in lesson 1.4.8.
            """,
        Examples =
        [
            new WorkedExample(
                "Step one of a different shop",
                """
                Console.WriteLine("=== The Patient Mare Stables ===");
                Console.WriteLine("Whose horse is this?");
                string rider = Console.ReadLine() ?? "";
                Console.WriteLine($"Welcome, {rider}. The hay is fresh today.");
                """,
                """
                This is the first step of another program: a stables. It's small on purpose. A sign, one question and a reply is enough to run and check before anything else is added.

                On this page nobody types, so the name comes out empty: `Welcome, . The hay is fresh today.` Type it in the editor to answer it yourself.

                **Try this:** add the next step yourself: a line saying a night's stabling costs 2 gold.
                """),
            new WorkedExample(
                "The blacksmith's prices",
                """
                double sharpenPrice = 4 * 1.15;
                int blades = 2;
                double cost = blades * sharpenPrice;

                Console.WriteLine("=== Hammer and Tongs ===");
                Console.WriteLine("Coal is scarce, so prices are up 15%.");
                Console.WriteLine($"Sharpening a blade: {sharpenPrice:F2} gold");
                Console.WriteLine($"{blades} blades: {cost:F2} gold");
                """,
                """
                This prints:

                ```text
                === Hammer and Tongs ===
                Coal is scarce, so prices are up 15%.
                Sharpening a blade: 4.60 gold
                2 blades: 9.20 gold
                ```

                The fixed values and the worked-out ones each have a named variable, and the sums come before the printing. The cost is worked out from the full price, and F2 is used only when it's shown.

                In a finished program the number of blades would come from the player, through ReadLine and int.Parse. Here it's written in, so the example runs on its own.

                **Try this:** make the blacksmith's rise 25%, and predict the two prices before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                double price = 12 * 1.15;
                Console.WriteLine($"{price:F2}");
                Console.WriteLine(price * 3);
                """,
                "What does this print?",
                ["13.80, then 41.4", "13.80, then 41.40", "13.8, then 41.4", "13.80, then 41.39"],
                0,
                "F2 shows the price with two places. The second line has no format specifier, so price * 3 is shown in full, which here is 41.4."),
            new PredictQuestion(
                """
                int potions = int.Parse("4");
                double weight = potions * 0.4;
                Console.WriteLine($"Your pack is {weight:F1} kg heavier.");
                """,
                "What does this print?",
                ["Your pack is 1.6 kg heavier.", "Your pack is 1.60 kg heavier.", "Your pack is 2 kg heavier.", "Your pack is 0.4 kg heavier."],
                0,
                "4 times 0.4 is 1.6, and F1 shows one decimal place."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the sign and the welcome",
                Prompt = """
                    Start from an empty file. Print the shop's sign, ask the player's name and welcome them. The check types `Ayla`, so the output should be:

                    ```text
                    === The Bubbling Flask ===
                    What's your name, traveller?
                    Welcome, Ayla!
                    ```
                    """,
                Input = ["Ayla"],
                ExpectedOutput = "=== The Bubbling Flask ===\nWhat's your name, traveller?\nWelcome, Ayla!",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["Ayla"],
                Hint = "Two WriteLines, a ReadLine into a string variable called name, and a welcome with {name} in it.",
                Solution = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: today's price",
                Prompt = """
                    Add today's price. Keep `12 * 1.15` in a double called `price`, say why prices are up, and show the price with two decimal places. The check types `Ayla`, so the output should be:

                    ```text
                    === The Bubbling Flask ===
                    What's your name, traveller?
                    Welcome, Ayla!
                    The north road is closed, so prices are up 15%.
                    A healing potion costs 13.80 gold.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");
                    """,
                Input = ["Ayla"],
                ExpectedOutput = "=== The Bubbling Flask ===\nWhat's your name, traveller?\nWelcome, Ayla!\nThe north road is closed, so prices are up 15%.\nA healing potion costs 13.80 gold.",
                MustContain = ["1.15", ":F2}"],
                MustNotContain = ["13.8"],
                Hint = "double price = 12 * 1.15; then two WriteLines, the second showing {price:F2}.",
                Solution = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: how many?",
                Prompt = """
                    Ask how many potions the player would like, parse the answer, and show what they cost, worked out from the full price. The check types `Ayla` and then `3`, so the output should be:

                    ```text
                    === The Bubbling Flask ===
                    What's your name, traveller?
                    Welcome, Ayla!
                    The north road is closed, so prices are up 15%.
                    A healing potion costs 13.80 gold.
                    How many would you like?
                    3 potions cost 41.40 gold.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");
                    """,
                Input = ["Ayla", "3"],
                ExpectedOutput = "=== The Bubbling Flask ===\nWhat's your name, traveller?\nWelcome, Ayla!\nThe north road is closed, so prices are up 15%.\nA healing potion costs 13.80 gold.\nHow many would you like?\n3 potions cost 41.40 gold.",
                MustContain = ["int.Parse("],
                MustNotContain = ["41.4"],
                Hint = "Parse the answer into an int called potions. The cost is potions * price, a double, shown with :F2.",
                Solution = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");

                    Console.WriteLine("How many would you like?");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine($"{potions} potions cost {cost:F2} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the purse",
                Prompt = """
                    Ask how much gold the player has, as a whole number, and show what they'll have left after paying. The check types `Ayla`, `3` and `50`, so the output should be:

                    ```text
                    === The Bubbling Flask ===
                    What's your name, traveller?
                    Welcome, Ayla!
                    The north road is closed, so prices are up 15%.
                    A healing potion costs 13.80 gold.
                    How many would you like?
                    3 potions cost 41.40 gold.
                    How much gold do you have?
                    You'll have 8.60 gold left.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");

                    Console.WriteLine("How many would you like?");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine($"{potions} potions cost {cost:F2} gold.");
                    """,
                Input = ["Ayla", "3", "50"],
                ExpectedOutput = "=== The Bubbling Flask ===\nWhat's your name, traveller?\nWelcome, Ayla!\nThe north road is closed, so prices are up 15%.\nA healing potion costs 13.80 gold.\nHow many would you like?\n3 potions cost 41.40 gold.\nHow much gold do you have?\nYou'll have 8.60 gold left.",
                MustContain = ["int.Parse("],
                MustNotContain = ["8.6"],
                Hint = "Parse the gold into an int. What's left is the gold minus the cost, which is a double, so show it with :F2.",
                Solution = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");

                    Console.WriteLine("How many would you like?");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine($"{potions} potions cost {cost:F2} gold.");

                    Console.WriteLine("How much gold do you have?");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    double left = gold - cost;
                    Console.WriteLine($"You'll have {left:F2} gold left.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: a heavier pack",
                Prompt = """
                    Each potion weighs 0.4 kg. Add a line that shows how much heavier the pack is, with one decimal place. The check types `Ayla`, `3` and `50`, so the output should end:

                    ```text
                    How much gold do you have?
                    You'll have 8.60 gold left.
                    Your pack is 1.2 kg heavier.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");

                    Console.WriteLine("How many would you like?");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine($"{potions} potions cost {cost:F2} gold.");

                    Console.WriteLine("How much gold do you have?");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    double left = gold - cost;
                    Console.WriteLine($"You'll have {left:F2} gold left.");
                    """,
                Input = ["Ayla", "3", "50"],
                ExpectedOutput = "=== The Bubbling Flask ===\nWhat's your name, traveller?\nWelcome, Ayla!\nThe north road is closed, so prices are up 15%.\nA healing potion costs 13.80 gold.\nHow many would you like?\n3 potions cost 41.40 gold.\nHow much gold do you have?\nYou'll have 8.60 gold left.\nYour pack is 1.2 kg heavier.",
                MustContain = ["0.4", ":F1}"],
                MustNotContain = ["1.2 kg"],
                Hint = "The weight is potions * 0.4, a double. 3 times 0.4 comes out a hair over 1.2, so show it with :F1.",
                Solution = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");

                    Console.WriteLine("How many would you like?");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine($"{potions} potions cost {cost:F2} gold.");

                    Console.WriteLine("How much gold do you have?");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    double left = gold - cost;
                    Console.WriteLine($"You'll have {left:F2} gold left.");

                    double weight = potions * 0.4;
                    Console.WriteLine($"Your pack is {weight:F1} kg heavier.");
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: safe travels",
                Prompt = """
                    End with a goodbye that uses the player's name. The check types `Ayla`, `3` and `50`, so the output should end:

                    ```text
                    Your pack is 1.2 kg heavier.
                    Safe travels, Ayla!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");

                    Console.WriteLine("How many would you like?");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine($"{potions} potions cost {cost:F2} gold.");

                    Console.WriteLine("How much gold do you have?");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    double left = gold - cost;
                    Console.WriteLine($"You'll have {left:F2} gold left.");

                    double weight = potions * 0.4;
                    Console.WriteLine($"Your pack is {weight:F1} kg heavier.");
                    """,
                Input = ["Ayla", "3", "50"],
                ExpectedOutput = "=== The Bubbling Flask ===\nWhat's your name, traveller?\nWelcome, Ayla!\nThe north road is closed, so prices are up 15%.\nA healing potion costs 13.80 gold.\nHow many would you like?\n3 potions cost 41.40 gold.\nHow much gold do you have?\nYou'll have 8.60 gold left.\nYour pack is 1.2 kg heavier.\nSafe travels, Ayla!",
                MustNotContain = ["Ayla"],
                Hint = "The name has been in a variable since step 1. Use it again in the last line.",
                Solution = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");

                    Console.WriteLine("How many would you like?");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine($"{potions} potions cost {cost:F2} gold.");

                    Console.WriteLine("How much gold do you have?");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    double left = gold - cost;
                    Console.WriteLine($"You'll have {left:F2} gold left.");

                    double weight = potions * 0.4;
                    Console.WriteLine($"Your pack is {weight:F1} kg heavier.");
                    Console.WriteLine($"Safe travels, {name}!");
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: say what to type",
                Prompt = """
                    Run your shop in the editor and answer `three` when it asks how many. It stops with a FormatException. You can't check answers until unit 1.4, but you can tell the player what to type. Add ` (a whole number)` to the end of both questions that need a number. The check types `Ayla`, `3` and `50`, so the finished shop prints:

                    ```text
                    === The Bubbling Flask ===
                    What's your name, traveller?
                    Welcome, Ayla!
                    The north road is closed, so prices are up 15%.
                    A healing potion costs 13.80 gold.
                    How many would you like? (a whole number)
                    3 potions cost 41.40 gold.
                    How much gold do you have? (a whole number)
                    You'll have 8.60 gold left.
                    Your pack is 1.2 kg heavier.
                    Safe travels, Ayla!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");

                    Console.WriteLine("How many would you like?");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine($"{potions} potions cost {cost:F2} gold.");

                    Console.WriteLine("How much gold do you have?");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    double left = gold - cost;
                    Console.WriteLine($"You'll have {left:F2} gold left.");

                    double weight = potions * 0.4;
                    Console.WriteLine($"Your pack is {weight:F1} kg heavier.");
                    Console.WriteLine($"Safe travels, {name}!");
                    """,
                Input = ["Ayla", "3", "50"],
                ExpectedOutput = "=== The Bubbling Flask ===\nWhat's your name, traveller?\nWelcome, Ayla!\nThe north road is closed, so prices are up 15%.\nA healing potion costs 13.80 gold.\nHow many would you like? (a whole number)\n3 potions cost 41.40 gold.\nHow much gold do you have? (a whole number)\nYou'll have 8.60 gold left.\nYour pack is 1.2 kg heavier.\nSafe travels, Ayla!",
                MustContain = ["(a whole number)"],
                Hint = "Only the text of two prompts changes. The space goes before the opening bracket, inside the quotes.",
                Solution = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");

                    Console.WriteLine("How many would you like? (a whole number)");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine($"{potions} potions cost {cost:F2} gold.");

                    Console.WriteLine("How much gold do you have? (a whole number)");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    double left = gold - cost;
                    Console.WriteLine($"You'll have {left:F2} gold left.");

                    double weight = potions * 0.4;
                    Console.WriteLine($"Your pack is {weight:F1} kg heavier.");
                    Console.WriteLine($"Safe travels, {name}!");
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "From memory: the whole shop",
                Prompt = """
                    Without looking back at your steps, build the whole Bubbling Flask again, from an empty file. A potion normally costs 12 gold, prices are up 15%, and each potion weighs 0.4 kg. The check types `Ayla`, `3` and `50`, so the output should be:

                    ```text
                    === The Bubbling Flask ===
                    What's your name, traveller?
                    Welcome, Ayla!
                    The north road is closed, so prices are up 15%.
                    A healing potion costs 13.80 gold.
                    How many would you like? (a whole number)
                    3 potions cost 41.40 gold.
                    How much gold do you have? (a whole number)
                    You'll have 8.60 gold left.
                    Your pack is 1.2 kg heavier.
                    Safe travels, Ayla!
                    ```

                    If you get stuck, go back to the plan in the brief, not to your code.
                    """,
                Input = ["Ayla", "3", "50"],
                ExpectedOutput = "=== The Bubbling Flask ===\nWhat's your name, traveller?\nWelcome, Ayla!\nThe north road is closed, so prices are up 15%.\nA healing potion costs 13.80 gold.\nHow many would you like? (a whole number)\n3 potions cost 41.40 gold.\nHow much gold do you have? (a whole number)\nYou'll have 8.60 gold left.\nYour pack is 1.2 kg heavier.\nSafe travels, Ayla!",
                MustContain = ["int.Parse(", ":F2}", ":F1}"],
                MustNotContain = ["Ayla", "13.8", "41.4", "8.6", "1.2 kg"],
                Hint = "Follow the plan: the sign and name, the price, how many, the purse, the weight, the goodbye. Fixed values first, then answers, then sums, and format only when you print.",
                Solution = """
                    Console.WriteLine("=== The Bubbling Flask ===");
                    Console.WriteLine("What's your name, traveller?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}!");

                    double price = 12 * 1.15;
                    Console.WriteLine("The north road is closed, so prices are up 15%.");
                    Console.WriteLine($"A healing potion costs {price:F2} gold.");

                    Console.WriteLine("How many would you like? (a whole number)");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine($"{potions} potions cost {cost:F2} gold.");

                    Console.WriteLine("How much gold do you have? (a whole number)");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    double left = gold - cost;
                    Console.WriteLine($"You'll have {left:F2} gold left.");

                    double weight = potions * 0.4;
                    Console.WriteLine($"Your pack is {weight:F1} kg heavier.");
                    Console.WriteLine($"Safe travels, {name}!");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.6.d1",
                Prompt = """
                    This part of the shop tells the player they'll have `-8.60` gold left. The check types `3` and then `50`. Fix it so it prints:

                    ```text
                    How many would you like? (a whole number)
                    How much gold do you have? (a whole number)
                    You'll have 8.60 gold left.
                    ```
                    """,
                BrokenCode = """
                    double price = 12 * 1.15;
                    Console.WriteLine("How many would you like? (a whole number)");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine("How much gold do you have? (a whole number)");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    double left = cost - gold;
                    Console.WriteLine($"You'll have {left:F2} gold left.");
                    """,
                Input = ["3", "50"],
                ExpectedOutput = "How many would you like? (a whole number)\nHow much gold do you have? (a whole number)\nYou'll have 8.60 gold left.",
                Hint = "Say the sum out loud: what's left is the gold you have, take away what you spend. Which way round is the code?",
                Solution = """
                    double price = 12 * 1.15;
                    Console.WriteLine("How many would you like? (a whole number)");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double cost = potions * price;
                    Console.WriteLine("How much gold do you have? (a whole number)");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    double left = gold - cost;
                    Console.WriteLine($"You'll have {left:F2} gold left.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.6.d2",
                Prompt = """
                    The check types `3`, and this should print:

                    ```text
                    How many would you like? (a whole number)
                    Your pack is 1.2 kg heavier.
                    ```

                    Instead, the last line says `Your pack is 1.2000000000000002 kg heavier.`
                    """,
                BrokenCode = """
                    Console.WriteLine("How many would you like? (a whole number)");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double weight = potions * 0.4;
                    Console.WriteLine($"Your pack is {weight} kg heavier.");
                    """,
                Input = ["3"],
                ExpectedOutput = "How many would you like? (a whole number)\nYour pack is 1.2 kg heavier.",
                Hint = "The value is right, just not tidy. How do you show a double with one decimal place?",
                Solution = """
                    Console.WriteLine("How many would you like? (a whole number)");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    double weight = potions * 0.4;
                    Console.WriteLine($"Your pack is {weight:F1} kg heavier.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In the potion shop, which values does the player type?",
                null,
                ["The name, how many potions and how much gold", "The price and the weight", "The 15% rise", "Every number in the program"],
                0,
                "The name and two whole numbers come from ReadLine. The price, the rise and the weight are fixed, or worked out."),
            new QuizQuestion(
                "Why does the shop keep 13.799999999999999 in price, but show 13.80?",
                null,
                ["So every sum uses the full value, and only the text is rounded", "Because F2 changes the variable to 13.80", "Because the player typed 13.80", "To make the program start faster"],
                0,
                "Round only when you show a value. The cost and the gold left are worked out from the full price."),
            new QuizQuestion(
                "Why build the shop one step at a time, running it after each step?",
                null,
                ["When something goes wrong, it's in the few lines you just added", "The compiler can only read a few lines at a time", "Each step has to go in its own file", "It makes the finished program run faster"],
                0,
                "Small steps, each checked, keep any mistake close to where you're looking."),
            new QuizQuestion(
                "For now, what happens if the player answers three when asked how many potions?",
                null,
                ["The program stops with a FormatException", "The shop sells 3 potions", "The shop sells 0 potions", "The compiler reports an error"],
                0,
                "int.Parse can't read three, so it stops the program. TryParse, in lesson 1.4.8, lets the shop check first."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.6.c1", "How do you build a program like the potion shop?", "One small step at a time, running it after each step and checking the output."),
            new RecapCard("1.3.6.c2", "When should you round a price?", "Only when you show it, with a format specifier like {price:F2}. Keep the full value for sums."),
            new RecapCard("1.3.6.c3", "What three kinds of value does a program like the shop use?", "Fixed values written in the code, answers the player types, and values worked out from both."),
        ],
    };
}
