namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.11, Types and conversions: what a value's type decides, letting the compiler work types out with var, the
/// conversions C# makes by itself and the casts you ask for, reading every type from text with Parse, TryParse and
/// Convert, how characters are numbered and stored as bytes, and showing numbers with format strings and cultures. It
/// ends with a stat importer that reads a character's exported stats into the right types.
/// </summary>
internal static class Unit_1_11
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        EveryValueHasAType(),
        LettingCSharpWorkOutTheType(),
        ImplicitConversions(),
        CastsAndLosingData(),
        ParseAndTryParseForEveryType(),
        TheConvertClass(),
        CharAndUnicode(),
        TextEncodingAndUtf8(),
        FormatStringsForNumbers(),
        CultureAroundTheWorld(),
        ProjectTheStatImporter(),
    ];

    private static LessonContent EveryValueHasAType() => new()
    {
        LessonId = "1.11.1",
        Concept = """
            Every value in C# has a type, and you've met lots of them: int, long, double, decimal, string, char and bool. A type isn't just a label. It decides what a value is and what you can do with it: `10 + 5` is 15, but `"10" + 5` is 105, because the first 10 is a number and the second is text.

            Why care? In a game, the hero's gold must be a number you can add to, and her name must be text you can print. Mix them up and a shop could charge `"50" + 10` gold, which is 5010. Types let the compiler catch mix-ups like that before the game ever runs.

            Think of the jars on an apothecary's shelf. Each has a label: healing salve, lamp oil, dried sage. The label decides what you may do with what's inside. You rub salve on a wound and pour oil in a lamp, and nobody pours salve in a lamp. A type is the label on a value, and C# reads every label before it lets the program run.

            **Same plus, different types:**

            ```
            int gold = 10;
            string typed = "10";
            Console.WriteLine(gold + 5);
            Console.WriteLine(typed + 5);
            ```

            ```text
            15
            105
            ```

            gold is an int, so `+` adds. typed is a string, so `+` joins the 5 on as text, as in lesson 1.2.7. Same symbol, different job, because the types are different.

            **Every expression has a type too.** The compiler works out the type of every piece of code that gives a value, from the types of its parts:

            - `7 + 2` is an int: two ints give an int.
            - `7 / 2` is an int too, so it's 3 (lesson 1.10.1).
            - `7 / 2.0` is a double: when a double joins in, the answer is a double.
            - `"Gold: " + 7` is a string: when one side of `+` is a string, the answer is a string.
            - `gold > 5` is a bool: a comparison always gives true or false.

            **Seeing a type.** Every value has a method called GetType that tells you its type while the program runs:

            ```
            int level = 7;
            double speed = 1.5;
            Console.WriteLine(level.GetType());
            Console.WriteLine(speed.GetType());
            Console.WriteLine((level / 2).GetType());
            Console.WriteLine((level / 2.0).GetType());
            ```

            ```text
            System.Int32
            System.Double
            System.Int32
            System.Double
            ```

            - `level.GetType()` asks level for its type.
            - The brackets in `(level / 2).GetType()` make it ask about the answer of the sum, not just the 2.
            - GetType prints each type's full name. `int` is C#'s short name for System.Int32, a whole number stored in 32 bits. Other full names you'll see: long is System.Int64, double is System.Double, decimal is System.Decimal, string is System.String, char is System.Char and bool is System.Boolean.

            **Type checking.** Before your program runs, the compiler checks that every value is used the way its type allows. That's **type checking**, and it's why a mix-up shows up as an error you can fix, not as a wrong number in the middle of a game.

            **The rules:**

            1. Every value has exactly one type.
            2. A variable's type is set when you declare it, and never changes. It only ever holds values of that type.
            3. An expression's type comes from its parts: two ints give an int, a double makes it a double, a string with `+` makes it a string, and a comparison gives a bool.
            4. The type decides what you can do: `+` adds numbers but joins strings, and `.Length` works on a string but not on an int.

            **Common mistakes:**

            - Text in a number variable: `int gold = "50";` is **CS0029**, `Cannot implicitly convert type 'string' to 'int'`. Write the number without quotes, or parse text the player typed with int.Parse. Lesson 1.11.3 explains the word convert.
            - A number in a string variable: `string name = 5;` is **CS0029** too, `Cannot implicitly convert type 'int' to 'string'`.
            - An operator the type doesn't have: `"5" * 2` is **CS0019**, `Operator '*' cannot be applied to operands of type 'string' and 'int'`.
            - Something the type doesn't have: with gold an int, `gold.Length` is **CS1061**, which begins `'int' does not contain a definition for 'Length'`.
            """,
        UnderTheHood = """
            Inside the computer, every value is a row of bits (lesson 1.10.10). The same 32 bits could be read as a whole number, as a number with a decimal point, or as two characters: nothing in the memory says which. The type is what tells the program how to read the bits, and which operations make sense on them.

            C# fixes every variable's type when you write the code, and the compiler records the type of every expression. That's why so many mistakes show up as errors before the program runs. Some languages, such as Python and JavaScript, only find out a value's type while the program is running, so the same mistake turns up later, when the line runs.

            The short names are keywords that stand for the full ones. `System.Int32 gold = 10;` is exactly the same as `int gold = 10;`, but nobody writes it that way. A few more full names: float is System.Single, short is System.Int16 and byte is System.Byte.

            GetType works while the program runs. For every value in this unit, it shows the same type the compiler worked out. Part 2 shows values where the two can differ.
            """,
        Words =
        [
            new GlossaryWord("type checking", "The compiler making sure every value is used the way its type allows, before the program runs."),
        ],
        Examples =
        [
            new WorkedExample(
                "Same plus, different types",
                """
                int gold = 50;
                string typed = "50";
                Console.WriteLine(gold + 10);
                Console.WriteLine(typed + 10);
                Console.WriteLine(gold + typed);
                """,
                """
                This prints `60`, `5010` and `5050`.

                - `gold + 10` adds two ints, so it's the int 60.
                - `typed + 10` has a string on one side, so `+` joins the 10 on as text: 5010.
                - `gold + typed` has a string on one side too, so the int 50 is written as text and joined to "50": 5050.

                The values look alike, but their types decide what `+` does.

                **Try this:** change `typed + 10` to `typed * 10`. The compiler reports CS0019: a string has no `*`.
                """),
            new WorkedExample(
                "Asking for the type",
                """
                int level = 12;
                long totalXp = 41000;
                double speed = 1.25;
                decimal price = 2.99m;
                string name = "Bram";
                char rank = 'S';
                bool alive = true;

                Console.WriteLine(level.GetType());
                Console.WriteLine(totalXp.GetType());
                Console.WriteLine(speed.GetType());
                Console.WriteLine(price.GetType());
                Console.WriteLine(name.GetType());
                Console.WriteLine(rank.GetType());
                Console.WriteLine(alive.GetType());
                """,
                """
                This prints the full name of each variable's type:

                ```text
                System.Int32
                System.Int64
                System.Double
                System.Decimal
                System.String
                System.Char
                System.Boolean
                ```

                Each type you've learned has a full name starting with System. The numbers in Int32 and Int64 are bits: an int takes 32 bits, which is 4 bytes, and a long takes 64, which is 8.

                **Try this:** add a float, `float jump = 1.5f;`, and print its type. Its full name is System.Single.
                """),
            new WorkedExample(
                "The type of a sum",
                """
                int damage = 7;
                int hits = 2;
                Console.WriteLine(damage / hits);
                Console.WriteLine((damage / hits).GetType());
                Console.WriteLine(damage / 2.0);
                Console.WriteLine((damage / 2.0).GetType());
                Console.WriteLine(damage > hits);
                Console.WriteLine((damage > hits).GetType());
                """,
                """
                This prints each answer, then its type:

                ```text
                3
                System.Int32
                3.5
                System.Double
                True
                System.Boolean
                ```

                Two ints divided give an int, so the .5 is thrown away. With 2.0, a double joins in, and the answer is a double. A comparison always gives a bool.

                **Try this:** print the type of `"Hits: " + hits`. One side is a string, so it's System.String.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string arrows = "12";
                Console.WriteLine(arrows + 3);
                """,
                "What does this print?",
                ["123", "15", "12 3", "Nothing: it's an error to add a number to a string"],
                0,
                "arrows is a string, so + joins the 3 on as text. It's 123, not 15."),
            new PredictQuestion(
                """
                int gold = 9;
                Console.WriteLine((gold / 2).GetType());
                """,
                "What does this print?",
                ["System.Int32", "System.Double", "4", "4.5"],
                0,
                "Two ints divided give an int, 4, and GetType reports its type: System.Int32."),
            new PredictQuestion(
                """
                double weight = 3.5;
                int count = 2;
                Console.WriteLine((weight * count).GetType());
                """,
                "What does this print?",
                ["System.Double", "System.Int32", "7", "System.Decimal"],
                0,
                "When a double joins a sum, the answer is a double, even though this one, 7, happens to be whole."),
            new PredictQuestion(
                """
                int gold = 40;
                gold = "lots";
                Console.WriteLine(gold);
                """,
                "What happens when you run this?",
                ["Error CS0029: a string can't go in an int variable", "It prints lots", "It prints 40", "It prints 0"],
                0,
                "gold's type was set to int when it was declared, and it never changes. The compiler stops the program before it runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Ask for the type",
                Prompt = """
                    Write a program with an int variable called level holding 5. Print its type with GetType:

                    ```text
                    System.Int32
                    ```
                    """,
                ExpectedOutput = "System.Int32",
                MustContain = ["GetType()"],
                MustNotContain = ["Int32"],
                Hint = "Declare the variable, then Console.WriteLine(level.GetType());.",
                Solution = """
                    int level = 5;
                    Console.WriteLine(level.GetType());
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Three types",
                Prompt = """
                    Write a program with a double called speed holding 1.5, a string called name holding `Wren`, and a bool called ready holding true. Print each one's type, in that order:

                    ```text
                    System.Double
                    System.String
                    System.Boolean
                    ```
                    """,
                ExpectedOutput = "System.Double\nSystem.String\nSystem.Boolean",
                MustContain = ["GetType()"],
                MustNotContain = ["System."],
                Hint = "Three declarations, then three WriteLines, each printing one variable's GetType().",
                Solution = """
                    double speed = 1.5;
                    string name = "Wren";
                    bool ready = true;
                    Console.WriteLine(speed.GetType());
                    Console.WriteLine(name.GetType());
                    Console.WriteLine(ready.GetType());
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Number, not text",
                Prompt = """
                    This program won't run: the compiler reports **CS0029**, `Cannot implicitly convert type 'string' to 'int'`, on line 1. Fix it so it prints:

                    ```text
                    Gold: 120
                    Gold after the quest: 170
                    ```
                    """,
                StarterCode = """
                    int gold = "120";
                    int reward = 50;
                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Gold after the quest: {gold + reward}");
                    """,
                ExpectedOutput = "Gold: 120\nGold after the quest: 170",
                Hint = "\"120\" in quotes is a string. An int variable needs the number itself, with no quotes.",
                Solution = """
                    int gold = 120;
                    int reward = 50;
                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Gold after the quest: {gold + reward}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Added or joined?",
                Prompt = """
                    The player typed 10, and a potion adds 5 more. Write a program with a string called typed holding `"10"` and an int called bonus holding 5. Print `typed + bonus`, then `int.Parse(typed) + bonus`, to see the difference the type makes:

                    ```text
                    105
                    15
                    ```
                    """,
                ExpectedOutput = "105\n15",
                MustContain = ["int.Parse("],
                MustNotContain = ["105", "15"],
                Hint = "The first sum has a string on one side, so it joins. After int.Parse, both sides are ints, so it adds.",
                Solution = """
                    string typed = "10";
                    int bonus = 5;
                    Console.WriteLine(typed + bonus);
                    Console.WriteLine(int.Parse(typed) + bonus);
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "What type is the answer?",
                Prompt = """
                    Write a program with two ints, damage holding 9 and hits holding 2. Print the type of `damage / hits`, then of `damage / 2.0`, then of `damage > hits`:

                    ```text
                    System.Int32
                    System.Double
                    System.Boolean
                    ```

                    Work out each answer before you run it.
                    """,
                ExpectedOutput = "System.Int32\nSystem.Double\nSystem.Boolean",
                MustContain = ["GetType()"],
                MustNotContain = ["System."],
                Hint = "Put each expression in brackets before .GetType(), such as (damage / hits).GetType().",
                Solution = """
                    int damage = 9;
                    int hits = 2;
                    Console.WriteLine((damage / hits).GetType());
                    Console.WriteLine((damage / 2.0).GetType());
                    Console.WriteLine((damage > hits).GetType());
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a shop's types",
                Prompt = """
                    Without looking back, write a program that declares a decimal called price holding 4.50, a char called grade holding `A`, and a long called hoard holding 75000000000. Print each value, then its type:

                    ```text
                    4.50 is a System.Decimal
                    A is a System.Char
                    75000000000 is a System.Int64
                    ```
                    """,
                ExpectedOutput = "4.50 is a System.Decimal\nA is a System.Char\n75000000000 is a System.Int64",
                MustContain = ["GetType()"],
                MustNotContain = ["System."],
                Hint = "A decimal needs its m: 4.50m. A char goes in single quotes. Put the value and its GetType() in one $\"...\" string.",
                Solution = """
                    decimal price = 4.50m;
                    char grade = 'A';
                    long hoard = 75000000000;
                    Console.WriteLine($"{price} is a {price.GetType()}");
                    Console.WriteLine($"{grade} is a {grade.GetType()}");
                    Console.WriteLine($"{hoard} is a {hoard.GetType()}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count the digits",
                Prompt = """
                    The bank shows how many digits the hero's gold has. This program won't run: the compiler reports **CS1061**, which begins `'int' does not contain a definition for 'Length'`. An int has no Length, but its text does: `gold.ToString()` gives the string `"1500"`. Fix it so it prints:

                    ```text
                    Digits: 4
                    ```
                    """,
                StarterCode = """
                    int gold = 1500;
                    Console.WriteLine($"Digits: {gold.Length}");
                    """,
                ExpectedOutput = "Digits: 4",
                MustContain = ["ToString()"],
                Hint = "Turn gold into text first, then ask the text for its Length: gold.ToString().Length.",
                Solution = """
                    int gold = 1500;
                    Console.WriteLine($"Digits: {gold.ToString().Length}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The merchant's ledger",
                Prompt = """
                    A merchant's ledger records a sale, and checks each figure's type. Write a program with a string item holding `Iron sword`, an int count holding 2, a decimal price holding 12.50 and a double weight holding 3.5. Work out the total price and the total weight, then print each value with its type in brackets:

                    ```text
                    Iron sword (System.String)
                    Count: 2 (System.Int32)
                    Price each: 12.50 (System.Decimal)
                    Total price: 25.00 (System.Decimal)
                    Total weight: 7 (System.Double)
                    ```

                    Before you run it, decide what type each total will be.
                    """,
                ExpectedOutput = "Iron sword (System.String)\nCount: 2 (System.Int32)\nPrice each: 12.50 (System.Decimal)\nTotal price: 25.00 (System.Decimal)\nTotal weight: 7 (System.Double)",
                MustContain = ["GetType()"],
                MustNotContain = ["System.", "25.00"],
                Hint = "price * count has a decimal in it, so it's a decimal, and keeps the 2 decimal places. weight * count has a double in it, so it's a double.",
                Solution = """
                    string item = "Iron sword";
                    int count = 2;
                    decimal price = 12.50m;
                    double weight = 3.5;

                    decimal totalPrice = price * count;
                    double totalWeight = weight * count;

                    Console.WriteLine($"{item} ({item.GetType()})");
                    Console.WriteLine($"Count: {count} ({count.GetType()})");
                    Console.WriteLine($"Price each: {price} ({price.GetType()})");
                    Console.WriteLine($"Total price: {totalPrice} ({totalPrice.GetType()})");
                    Console.WriteLine($"Total weight: {totalWeight} ({totalWeight.GetType()})");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.1.d1",
                Prompt = "This program won't run: the compiler reports **CS0019**, `Operator '-' cannot be applied to operands of type 'string' and 'int'`. There are only ints and a piece of text here, so work out the type of each part. Fix it so it prints `Gold left: 35`.",
                BrokenCode = """
                    int gold = 50;
                    int spent = 15;
                    Console.WriteLine("Gold left: " + gold - spent);
                    """,
                ExpectedOutput = "Gold left: 35",
                Hint = "+ and - are worked out from left to right, so \"Gold left: \" + gold happens first, and that's a string. Put brackets round gold - spent so it's worked out first.",
                Solution = """
                    int gold = 50;
                    int spent = 15;
                    Console.WriteLine("Gold left: " + (gold - spent));
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.1.d2",
                Prompt = "This program won't run: the compiler reports **CS0266**, `Cannot implicitly convert type 'double' to 'int'`, on line 2. Work out the type of `level * 1.5`, and fix the program so it prints `Power: 9`.",
                BrokenCode = """
                    int level = 6;
                    int power = level * 1.5;
                    Console.WriteLine($"Power: {power}");
                    """,
                ExpectedOutput = "Power: 9",
                Hint = "An int times a double is a double, so the answer needs a double variable to go in.",
                Solution = """
                    int level = 6;
                    double power = level * 1.5;
                    Console.WriteLine($"Power: {power}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a value's type decide?",
                null,
                ["What kind of value it is, and what you can do with it", "How large it's printed", "The name of the variable it's in", "Nothing: types are only notes for the compiler"],
                0,
                "The type decides what a value is and what works on it: + adds two ints but joins two strings."),
            new QuizQuestion(
                "What type is 7 / 2.0?",
                null,
                ["double", "int", "decimal", "string"],
                0,
                "When a double joins a sum, the answer is a double: 3.5."),
            new QuizQuestion(
                "What type is this expression?",
                "\"Score: \" + 10",
                ["string", "int", "It's an error", "double"],
                0,
                "When one side of + is a string, the other side is joined on as text, and the answer is a string."),
            new QuizQuestion(
                "What does GetType() tell you?",
                null,
                ["A value's type, while the program runs", "Which line the value was made on", "How many characters the value has", "Whether the value has changed"],
                0,
                "Every value has GetType. It gives the type's full name, such as System.Int32 for an int."),
            new QuizQuestion(
                "The compiler reports CS0029: Cannot implicitly convert type 'string' to 'int'. What's wrong?",
                null,
                ["A string was put where an int belongs", "The int is too big", "A semicolon is missing", "The string is empty"],
                0,
                "An int variable only holds ints. Text has to be parsed first, with int.Parse."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.1.c1", "What decides what you can do with a value?", "Its type. + adds two ints but joins two strings, and .Length works on a string but not on an int."),
            new RecapCard("1.11.1.c2", "How do you see a value's type while the program runs?", "Call GetType() on it. For an int, it prints System.Int32."),
            new RecapCard("1.11.1.c3", "What type is a sum of an int and a double, such as 7 / 2.0?", "A double. When a double joins a sum, the answer is a double."),
            new RecapCard("1.11.1.c4", "Can a variable's type change?", "No. It's set when you declare the variable, and the variable only ever holds values of that type."),
        ],
    };

    private static LessonContent LettingCSharpWorkOutTheType() => new()
    {
        LessonId = "1.11.2",
        Concept = """
            Look at `int gold = 120;`. The type is there twice, in a way: `int` on the left, and `120` on the right, which is obviously an int. When the value already shows the type, you can let the compiler fill it in: write **var** in place of the type.

            Short declarations are quicker to read, above all when a type's name is long. `System.Text.StringBuilder log = new System.Text.StringBuilder();` names its type twice. `var log = new System.Text.StringBuilder();` says it once, and nothing is lost: the type is right there on the line.

            Think of a cloakroom attendant. You hand over a coat, and they hang it on the coat rail without you saying "this is a coat". But once it's on the coat rail, it stays a coat for the evening: nobody hangs a hat on it later.

            **A program with var:**

            ```
            var gold = 120;
            var name = "Ayla";
            var speed = 1.25;
            Console.WriteLine($"{name}: {gold} gold, speed {speed}");
            Console.WriteLine(gold.GetType());
            ```

            ```text
            Ayla: 120 gold, speed 1.25
            System.Int32
            ```

            **Piece by piece:**

            - `var` takes the place of the type in a declaration.
            - The compiler looks at the value on the right, works out its type, and gives the variable that type. That's **type inference**: the compiler working out a type for you from the code around it.
            - gold is an int, exactly as if you'd written `int gold = 120;`. name is a string and speed is a double.

            **var doesn't mean "any type".** After `var gold = 120;`, gold is an int for good. `gold = "lots";` is CS0029, just as it would be if you'd written int.

            **The value decides, so check the value:**

            - `var health = 30;` makes an int, so a later `health = 27.5;` is CS0266. If you need a double, write `var health = 30.0;`.
            - `var price = 2.99;` makes a double, not a decimal. Money needs its m: `var price = 2.99m;`.
            - `var average = total / count;` with two ints makes an int, and the fraction is gone.

            **In loops and TryParse.** `foreach (var hero in party)` gives hero the type of the array's elements. `int.TryParse(text, out var arrows)` makes arrows an int, because that's what int.TryParse fills in.

            **When to use it.** Use var when the type is plain from the line itself: a value like `120` or `"Ayla"`, or `new` followed by the type's name. Write the type out when it isn't plain. In `var damage = Roll();`, a reader has to go and find Roll to learn damage's type. Teams differ on how much var they use, and you'll see both styles. This course uses var where the type is plain, and writes it out where seeing it helps.

            **The rules:**

            1. var needs a value straight away: it's what the type is worked out from.
            2. One variable per var declaration.
            3. var is for variables inside methods and top-level statements. A method's parameters and return type always name their type.
            4. The variable still gets one type, fixed for good.

            **Common mistakes:**

            - No value: `var gold;` is **CS0818**, `Implicitly-typed variables must be initialized`.
            - Two at once: `var gold = 5, gems = 2;` is **CS0819**, `Implicitly-typed variables cannot have multiple declarators`.
            - Starting with null: `var target = null;` is **CS0815**, `Cannot assign <null> to an implicitly-typed variable`. null has no type to work out.
            - An array from a collection expression: `var party = ["Ayla", "Bram"];` is **CS9176**, `There is no target type for the collection expression`. A collection expression takes its type from the variable, and var takes the variable's type from the value, so neither can decide. Write `string[] party = ["Ayla", "Bram"];`.
            """,
        UnderTheHood = """
            var is worked out entirely by the compiler. When it reads `var gold = 120;`, it works out the type of 120 first, then declares gold with exactly that type. The program it builds is the same as the one for `int gold = 120;`: no extra work while it runs, and no extra flexibility either.

            Because the value decides, the rules for values written in the code matter. A whole number is an int if it fits. If it doesn't, it's the first of uint, long and ulong that can hold it. So `var crowd = 3000000000;` makes a uint, the unsigned int from lesson 1.10.4, and `var hoard = 5000000000;` makes a long. A number with a point and no suffix is always a double.

            var only means "work out the type" where a type would go, so very old code could still have a variable called var. In some other languages, such as JavaScript, var means something quite different: a variable that can hold anything at all. In C# it never does.
            """,
        Examples =
        [
            new WorkedExample(
                "var fills in the type",
                """
                var name = "Wren";
                var level = 4;
                var speed = 1.5;
                var price = 2.99m;
                var ready = true;

                Console.WriteLine(name.GetType());
                Console.WriteLine(level.GetType());
                Console.WriteLine(speed.GetType());
                Console.WriteLine(price.GetType());
                Console.WriteLine(ready.GetType());
                """,
                """
                This prints:

                ```text
                System.String
                System.Int32
                System.Double
                System.Decimal
                System.Boolean
                ```

                Every declaration says var, but every variable gets a real type, worked out from its value: text in quotes is a string, a whole number an int, a number with a point a double, a number with an m a decimal, and true a bool.

                **Try this:** take the m off 2.99m and run it again. price becomes a System.Double.
                """),
            new WorkedExample(
                "Saying a long type once",
                """
                var log = new System.Text.StringBuilder();
                string[] party = ["Ayla", "Bram", "Cole"];
                foreach (var hero in party)
                {
                    log.Append(hero);
                    log.Append(' ');
                }
                Console.WriteLine(log.ToString().Trim());
                """,
                """
                This prints `Ayla Bram Cole`.

                - `var log = new System.Text.StringBuilder();` names the type once, after new, and var takes it from there.
                - party keeps its type written out, `string[]`, because a collection expression needs a type to fill.
                - `foreach (var hero in party)` makes hero a string, the type of party's elements.
                - Trim takes off the space after the last name.

                **Try this:** change `var hero` to `int hero`. The compiler reports an error, because the elements are strings, and that's the type var picked for you.
                """),
            new WorkedExample(
                "The value decides",
                """
                var health = 30;
                var maxHealth = 45;
                var share = health / maxHealth;
                var exactShare = health / 45.0;
                Console.WriteLine($"{share} ({share.GetType()})");
                Console.WriteLine($"{exactShare:F2} ({exactShare.GetType()})");
                """,
                """
                This prints `0 (System.Int32)` and then `0.67 (System.Double)`.

                health and maxHealth are ints, so health / maxHealth is int division: 30 / 45 is 0. var gives share the type of that answer: int. With 45.0, a double joins in, so exactShare is a double, and the format specifier shows it to two places.

                **Try this:** change the first line to `var health = 30.0;`. Now share is a double too, about 0.67, because the value on the right decides.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var gold = 50;
                gold = gold / 4;
                Console.WriteLine(gold);
                """,
                "What does this print?",
                ["12", "12.5", "Nothing: a var variable can't be changed", "13"],
                0,
                "var made gold an int, from the 50. Dividing an int by 4 is int division, so the answer is 12."),
            new PredictQuestion(
                """
                var price = 2.99;
                Console.WriteLine(price.GetType());
                """,
                "What does this print?",
                ["System.Double", "System.Decimal", "System.Single", "var"],
                0,
                "A number with a point and no suffix is a double, so that's what var picks. For a decimal, write 2.99m."),
            new PredictQuestion(
                """
                var level = 3;
                level = 3.5;
                """,
                "What happens?",
                ["Error CS0266: level is an int, and 3.5 is a double", "level becomes 3.5", "level becomes 3", "var turns level into a double"],
                0,
                "var gave level the type int, from the 3, and its type never changes. A double won't go in an int by itself."),
            new PredictQuestion(
                """
                var crowd = 3000000000;
                Console.WriteLine(crowd.GetType());
                """,
                "What does this print?",
                ["System.UInt32", "System.Int32", "System.Int64", "Nothing: it's too big for an int"],
                0,
                "3 billion is too big for an int, so the number written in the code is the next type that fits: uint, the unsigned int. var takes that type."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Swap in var",
                Prompt = """
                    Change each of the three declarations to use var instead of its type. The output stays the same:

                    ```text
                    Bram, level 3, speed 1.5
                    ```
                    """,
                StarterCode = """
                    string name = "Bram";
                    int level = 3;
                    double speed = 1.5;
                    Console.WriteLine($"{name}, level {level}, speed {speed}");
                    """,
                ExpectedOutput = "Bram, level 3, speed 1.5",
                MustContain = ["var name", "var level", "var speed"],
                Hint = "Replace string, int and double with var. Keep the names and the values exactly as they are.",
                Solution = """
                    var name = "Bram";
                    var level = 3;
                    var speed = 1.5;
                    Console.WriteLine($"{name}, level {level}, speed {speed}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A hero in three lines",
                Prompt = """
                    Write a program that uses var to declare a hero's name, `Ayla`, her gold, 250, and her weight limit, 40.5. Print:

                    ```text
                    Ayla carries 250 gold.
                    Weight limit: 40.5
                    ```
                    """,
                ExpectedOutput = "Ayla carries 250 gold.\nWeight limit: 40.5",
                MustContain = ["var "],
                MustNotContain = ["string ", "int ", "double "],
                Hint = "var name = \"Ayla\"; and the same shape for the other two. Then two WriteLines with $\"...\".",
                Solution = """
                    var name = "Ayla";
                    var gold = 250;
                    var weightLimit = 40.5;
                    Console.WriteLine($"{name} carries {gold} gold.");
                    Console.WriteLine($"Weight limit: {weightLimit}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e3",
                Tier = ExerciseTier.Core,
                Title = "What did var choose?",
                Prompt = """
                    Write a program that declares `var hoard = 5000000000;` and `var coins = 500;`, then prints each one's type:

                    ```text
                    System.Int64
                    System.Int32
                    ```

                    Work out what var will choose before you run it.
                    """,
                ExpectedOutput = "System.Int64\nSystem.Int32",
                MustContain = ["var hoard", "var coins", "GetType()"],
                MustNotContain = ["System."],
                Hint = "5 billion is too big for an int, so it's a long. 500 fits in an int.",
                Solution = """
                    var hoard = 5000000000;
                    var coins = 500;
                    Console.WriteLine(hoard.GetType());
                    Console.WriteLine(coins.GetType());
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e4",
                Tier = ExerciseTier.Core,
                Title = "foreach with var",
                Prompt = """
                    Write a program with a string array holding `Ayla`, `Bram` and `Cole`, and a foreach loop that uses var for each name. Print:

                    ```text
                    Ayla is ready.
                    Bram is ready.
                    Cole is ready.
                    ```
                    """,
                ExpectedOutput = "Ayla is ready.\nBram is ready.\nCole is ready.",
                MustContain = ["foreach (var "],
                MustNotContain = ["Ayla is ready"],
                Hint = "The array keeps its type: string[] party = [...]. The loop is foreach (var name in party).",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    foreach (var name in party)
                    {
                        Console.WriteLine($"{name} is ready.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Nothing to go on",
                Prompt = """
                    This program won't run: the compiler reports **CS0818**, `Implicitly-typed variables must be initialized`. Fix it so it prints:

                    ```text
                    Gold: 75
                    ```
                    """,
                StarterCode = """
                    var gold;
                    gold = 75;
                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 75",
                MustContain = ["var gold = 75;"],
                Hint = "var works the type out from the value, so the value has to be there in the declaration. Join the first two lines into one.",
                Solution = """
                    var gold = 75;
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the bill",
                Prompt = """
                    Without looking back, write a program that uses var for a price of 4.75 gold, as a decimal, and a count of 3. Work out the bill with var too, then print the bill and its type:

                    ```text
                    Bill: 14.25 gold
                    System.Decimal
                    ```
                    """,
                ExpectedOutput = "Bill: 14.25 gold\nSystem.Decimal",
                MustContain = ["var ", "GetType()"],
                MustNotContain = ["14.25", "System."],
                Hint = "The price needs its m, or var makes it a double. A decimal times an int is a decimal.",
                Solution = """
                    var price = 4.75m;
                    var count = 3;
                    var bill = price * count;
                    Console.WriteLine($"Bill: {bill} gold");
                    Console.WriteLine(bill.GetType());
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The lost fraction",
                Prompt = """
                    This program prints `Average damage: 3`, but 7 damage over 2 fights is 3.5. Change only the first line, so var picks a type that keeps the fraction, and it prints:

                    ```text
                    Average damage: 3.5
                    ```
                    """,
                StarterCode = """
                    var total = 7;
                    var fights = 2;
                    var average = total / fights;
                    Console.WriteLine($"Average damage: {average}");
                    """,
                ExpectedOutput = "Average damage: 3.5",
                MustContain = ["var total = 7.0;", "var average = total / fights;"],
                Hint = "var gives total the type of its value. Which value would make total a double?",
                Solution = """
                    var total = 7.0;
                    var fights = 2;
                    var average = total / fights;
                    Console.WriteLine($"Average damage: {average}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The pack scale",
                Prompt = """
                    A hero's pack holds loot weighing 2.5, 1.25, 4.25 and 1.5 kilos, in a double array. Write a program that uses var for every variable except the array, and a foreach loop with var, to find the total and the heaviest item:

                    ```text
                    Items: 4
                    Total weight: 9.5
                    Heaviest: 4.25
                    ```

                    Watch the starting values: var takes its type from them.
                    """,
                ExpectedOutput = "Items: 4\nTotal weight: 9.5\nHeaviest: 4.25",
                MustContain = ["foreach (var ", "var total"],
                MustNotContain = ["9.5"],
                Hint = "var total = 0; would make an int, and adding a double to it is an error. Start the total and the heaviest at 0.0.",
                Solution = """
                    double[] weights = [2.5, 1.25, 4.25, 1.5];
                    var total = 0.0;
                    var heaviest = 0.0;
                    foreach (var weight in weights)
                    {
                        total += weight;
                        if (weight > heaviest)
                        {
                            heaviest = weight;
                        }
                    }
                    Console.WriteLine($"Items: {weights.Length}");
                    Console.WriteLine($"Total weight: {total}");
                    Console.WriteLine($"Heaviest: {heaviest}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.2.d1",
                Prompt = "This program won't run: the compiler reports **CS0266**, `Cannot implicitly convert type 'double' to 'int'`, on the line with `+=`. Fix it so it prints `Total reward: 30 gold`.",
                BrokenCode = """
                    double[] rewards = [12.5, 7.5, 10];
                    var total = 0;
                    foreach (var reward in rewards)
                    {
                        total += reward;
                    }
                    Console.WriteLine($"Total reward: {total} gold");
                    """,
                ExpectedOutput = "Total reward: 30 gold",
                Hint = "var gave total the type of 0, which is int, so a double can't be added to it. Which starting value makes it a double?",
                Solution = """
                    double[] rewards = [12.5, 7.5, 10];
                    var total = 0.0;
                    foreach (var reward in rewards)
                    {
                        total += reward;
                    }
                    Console.WriteLine($"Total reward: {total} gold");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.2.d2",
                Prompt = "This program won't run: the compiler reports **CS9176**, `There is no target type for the collection expression`. Fix it so it prints `Party size: 2`.",
                BrokenCode = """
                    var party = ["Ayla", "Bram"];
                    Console.WriteLine($"Party size: {party.Length}");
                    """,
                ExpectedOutput = "Party size: 2",
                Hint = "A collection expression takes its type from the variable, so the variable needs a written type. What type is an array of names?",
                Solution = """
                    string[] party = ["Ayla", "Bram"];
                    Console.WriteLine($"Party size: {party.Length}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does var do?",
                null,
                ["Lets the compiler work out a variable's type from its value", "Makes a variable that can hold any type", "Makes a constant", "Lets a variable change its type later"],
                0,
                "var is type inference: the compiler fills in the type from the value, and the variable keeps that one type."),
            new QuizQuestion(
                "What is total?",
                "var total = 10 / 4;",
                ["An int holding 2", "A double holding 2.5", "A var", "A decimal holding 2.5"],
                0,
                "10 / 4 divides two ints, so the answer is the int 2, and var gives total that type."),
            new QuizQuestion(
                "Why is var gold; an error?",
                null,
                ["There's no value to work the type out from", "gold is a keyword", "var needs a capital V", "Variables can't be called gold"],
                0,
                "var takes its type from the value, so it needs one straight away. That's CS0818."),
            new QuizQuestion(
                "Which is the best use of var?",
                null,
                ["var log = new System.Text.StringBuilder();", "var damage = Roll(); when you'd have to find Roll to know the type", "var target = null;", "var gold;"],
                0,
                "The type is plain from the line, and var saves writing a long name twice. The others either hide the type or don't compile."),
            new QuizQuestion(
                "What is type inference?",
                null,
                ["The compiler working out a type from the code around it", "Turning a value into another type", "Checking a type with GetType", "Picking the biggest type there is"],
                0,
                "It's what var asks for: the compiler infers, or works out, the type for you."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.2.c1", "What does var gold = 120; make?", "An int variable called gold, exactly like int gold = 120;. The compiler works the type out from the value."),
            new RecapCard("1.11.2.c2", "Can a var variable hold another type later?", "No. var picks one type when the variable is declared, and it never changes."),
            new RecapCard("1.11.2.c3", "When does var give a type you might not expect?", "When the value says so: var price = 2.99; is a double, not a decimal, and var total = 0; is an int."),
            new RecapCard("1.11.2.c4", "When is var a good choice?", "When the type is plain from the line, such as var log = new System.Text.StringBuilder();. Write the type when it isn't."),
        ],
    };

    private static LessonContent ImplicitConversions() => new()
    {
        LessonId = "1.11.3",
        Concept = """
            You've written `double weight = 3;` and `long total = gold;` without a second thought (lessons 1.3.3 and 1.10.4). But 3 is an int, and weight is a double, and a variable only holds values of its own type. Something happened on the way in: a **conversion**, which turns a value of one type into the same value as another type. The int 3 became the double 3.0.

            C# did it by itself because nothing could be lost: every int has a double that means exactly the same number. A conversion that C# does for you like that is an **implicit conversion**.

            Games mix types all the time: whole-number damage times a 1.5 critical multiplier, or a count of potions times a decimal price. Implicit conversions are what let those sums just work.

            Think of pouring water from a cup into a bucket. The bucket holds everything the cup can, so it always fits and nobody needs to watch. Pouring the bucket into the cup is different: some might spill. C# only pours without asking when nothing can spill.

            **A program full of conversions:**

            ```
            int gold = 1500;
            long banked = gold;
            double exact = gold;
            decimal price = gold;
            Console.WriteLine($"{banked} {exact} {price}");
            ```

            ```text
            1500 1500 1500
            ```

            - gold is an int, and a long, a double and a decimal can each hold any int.
            - So each assignment converts gold's value into the variable's type, with no extra code.
            - All three print 1500: a double with no fraction prints without a point.

            **The safe directions, which C# takes by itself:**

            - A smaller whole-number type into a bigger one: byte into short, int or long, short into int or long, and int into long.
            - Any whole number into double, float or decimal.
            - float into double.
            - char into int: `int code = 'A';` stores 65, the number lesson 1.9.1 said is stored for A.

            **Never by itself:**

            - A bigger type into a smaller one: long into int, or double into int. Something might not fit.
            - double or float into decimal, or decimal into double. Each can hold values the other can't, so neither is the bigger one.
            - Between numbers and strings, or numbers and bools. There's no conversion between those at all.

            **Where conversions happen:**

            1. Storing a value: `double weight = 3;`.
            2. Passing an argument: `Math.Sqrt` takes a double, so in `Math.Sqrt(16)` the 16 becomes 16.0. Your own methods work the same way: a double parameter accepts an int.
            3. Inside a sum: when an operator gets two different number types, the smaller one is converted to match the bigger one first. An int times a double is a double, an int times a decimal is a decimal, and an int plus a long is a long.

            **The trap: the conversion comes last.** In `double average = kills / fights;` with two ints, the int division happens first: 7 / 2 is 3. Only then is the answer converted, to 3.0. The fraction was gone before the conversion happened. Make one of the values a double before the maths: keep kills in a double variable, or divide by 2.0. The next lesson shows a neater way.

            **Values written in the code get a little help.** `byte level = 60;` works even though 60 is an int, because the compiler can see 60 fits in a byte. A variable doesn't get that help: with `int level = 60;`, `byte small = level;` is an error, because the compiler can't know what level will hold.

            **Common mistakes:**

            - A conversion that might lose something: `int coins = 2.5;` is **CS0266**, `Cannot implicitly convert type 'double' to 'int'. An explicit conversion exists (are you missing a cast?)`. The conversion exists, but C# won't do it without being asked. The next lesson shows how to ask.
            - No conversion at all: `int gold = "50";` is **CS0029**, `Cannot implicitly convert type 'string' to 'int'`. Text needs parsing (lesson 1.3.2). `int flag = true;` is CS0029 too.
            - No error at all for the trap above. That's what makes it a trap.
            """,
        UnderTheHood = """
            When the compiler checks `double weight = 3;`, it sees an int value and a double variable. It looks for a conversion between the two in the list C# defines, finds a safe one, and adds it to your program without a word. If it finds one that might lose something, you get CS0266; if it finds none at all, CS0029.

            A whole-number conversion just copies the value into a bigger space: a long has room for every int, and a negative number stays negative.

            int into double is exact too, because a double keeps about 15 to 17 digits, more than any int has. But two of the implicit conversions can lose the last digits: long into double, and int or long into float. A float keeps only about 7 digits, so a big int stored in a float can come out slightly different. C# still treats them as safe because the size always fits; it's only the last digits that might not. Keep counts in whole-number types and money in decimals, and this never bites.

            The `+` that joins text isn't a conversion. `"Gold: " + gold` asks gold for its text, with the ToString method every value has. That's why `string text = gold;` is still CS0029: there's no conversion from int to string, only a method that writes an int as text.
            """,
        Examples =
        [
            new WorkedExample(
                "Into a bigger box",
                """
                int gold = 1500;
                long banked = gold;
                double asDouble = gold;
                decimal asDecimal = gold;
                Console.WriteLine($"Banked: {banked}");
                Console.WriteLine($"As a double: {asDouble}");
                Console.WriteLine($"As a decimal: {asDecimal}");

                char rune = 'Z';
                int runeCode = rune;
                Console.WriteLine($"Rune code: {runeCode}");
                """,
                """
                This prints `Banked: 1500`, `As a double: 1500`, `As a decimal: 1500` and `Rune code: 90`.

                Every assignment here goes in a safe direction, so C# converts the value by itself. A long, a double and a decimal can all hold any int. A char is stored as a number, so it converts to an int too, and the int shows the number: 90 for Z.

                **Try this:** add `int back = banked;` at the end. The compiler reports CS0266: a long might not fit in an int, so it won't convert one by itself.
                """),
            new WorkedExample(
                "Mixed sums",
                """
                int baseDamage = 12;
                double critMultiplier = 1.5;
                Console.WriteLine($"Critical hit: {baseDamage * critMultiplier}");

                int potions = 3;
                decimal potionPrice = 2.75m;
                Console.WriteLine($"Bill: {potions * potionPrice} gold");

                long totalXp = 3000000000;
                int questXp = 450;
                Console.WriteLine($"XP: {totalXp + questXp}");

                Console.WriteLine($"Square root of 49: {Math.Sqrt(49)}");
                """,
                """
                This prints:

                ```text
                Critical hit: 18
                Bill: 8.25 gold
                XP: 3000000450
                Square root of 49: 7
                ```

                - In `baseDamage * critMultiplier`, the int 12 is converted to a double first, then multiplied: 18, a double.
                - In `potions * potionPrice`, the 3 becomes a decimal, so the bill is a decimal: 8.25.
                - In `totalXp + questXp`, the int 450 becomes a long, and the answer is a long.
                - Math.Sqrt takes a double, so the 49 is converted on its way in.

                **Try this:** change potionPrice to `2.75` without the m, and make it a double. Now `potions * potionPrice` is a double. Then try `decimal bill = potions * potionPrice;` and read the CS0266.
                """),
            new WorkedExample(
                "The conversion comes last",
                """
                int kills = 7;
                int fights = 2;
                double tooLate = kills / fights;
                Console.WriteLine($"Too late: {tooLate}");

                double killsAsDouble = kills;
                double inTime = killsAsDouble / fights;
                Console.WriteLine($"In time: {inTime}");
                """,
                """
                This prints `Too late: 3` and `In time: 3.5`.

                In the first sum, both values are ints, so it's int division: 7 / 2 is 3. The 3 is then converted to a double, 3.0, but the half was already gone.

                In the second, kills is converted to a double first, by storing it in killsAsDouble. Now the division has a double in it, so it keeps its fraction.

                **Try this:** change the third line to `double tooLate = kills / 2.0;`. 2.0 is a double, so the division keeps its fraction too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 4;
                double scaled = level;
                Console.WriteLine(scaled / 8);
                """,
                "What does this print?",
                ["0.5", "0", "Nothing: level is an int, so it can't go in a double", "0.50"],
                0,
                "scaled holds 4 as a double, so scaled / 8 is a double division: 0.5."),
            new PredictQuestion(
                """
                int arrows = 9;
                int quivers = 2;
                double each = arrows / quivers;
                Console.WriteLine(each);
                """,
                "What does this print?",
                ["4", "4.5", "Nothing: it's an error", "4.0"],
                0,
                "arrows / quivers is int division, 4, and only then is the 4 converted to a double. A whole double prints without a point."),
            new PredictQuestion(
                """
                double gold = 2.5;
                int coins = gold;
                """,
                "What happens?",
                ["Error CS0266: a double might not fit in an int, so C# won't convert it by itself", "coins holds 2", "coins holds 3", "coins holds 2.5"],
                0,
                "double into int could lose the fraction, so it isn't an implicit conversion. C# asks you to request it."),
            new PredictQuestion(
                """
                decimal price = 3.5m;
                double weight = 1.2;
                Console.WriteLine(price * weight);
                """,
                "What happens?",
                ["An error: there's no implicit conversion between decimal and double", "It prints 4.2", "It prints 4.20", "It prints 4"],
                0,
                "Neither type is bigger than the other, so C# won't convert either one by itself. The compiler reports CS0019."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Into a bigger box",
                Prompt = """
                    Write a program with an int called gold holding 2500. Store it in a long called banked and in a double called exact, with no conversion written out, and print:

                    ```text
                    Banked: 2500
                    Exact: 2500
                    ```
                    """,
                ExpectedOutput = "Banked: 2500\nExact: 2500",
                MustContain = ["long banked = gold;", "double exact = gold;"],
                Hint = "A long and a double can both hold any int, so long banked = gold; just works.",
                Solution = """
                    int gold = 2500;
                    long banked = gold;
                    double exact = gold;
                    Console.WriteLine($"Banked: {banked}");
                    Console.WriteLine($"Exact: {exact}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A critical hit",
                Prompt = """
                    Write a program with an int called damage holding 14 and a double called multiplier holding 1.5. Print the critical hit, damage times multiplier:

                    ```text
                    Critical hit: 21
                    ```
                    """,
                ExpectedOutput = "Critical hit: 21",
                MustContain = ["double multiplier"],
                MustNotContain = ["21"],
                Hint = "The int is converted to a double by itself, so damage * multiplier just works, and gives a double.",
                Solution = """
                    int damage = 14;
                    double multiplier = 1.5;
                    Console.WriteLine($"Critical hit: {damage * multiplier}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Potions on the bill",
                Prompt = """
                    A hero buys 3 potions at 4.25 gold each. Write a program with the count as an int and the price as a decimal, and print:

                    ```text
                    Bill: 12.75 gold
                    ```
                    """,
                ExpectedOutput = "Bill: 12.75 gold",
                MustContain = ["decimal "],
                MustNotContain = ["12.75"],
                Hint = "The int count is converted to a decimal by itself, so count * price is a decimal. Don't forget the m on 4.25m.",
                Solution = """
                    int count = 3;
                    decimal price = 4.25m;
                    Console.WriteLine($"Bill: {count * price} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Fix the average",
                Prompt = """
                    This program prints `Average per round: 6`, but 25 damage over 4 rounds is 6.25. Store totalDamage in a double variable first, then divide that, so it prints:

                    ```text
                    Average per round: 6.25
                    ```
                    """,
                StarterCode = """
                    int totalDamage = 25;
                    int rounds = 4;
                    double average = totalDamage / rounds;
                    Console.WriteLine($"Average per round: {average}");
                    """,
                ExpectedOutput = "Average per round: 6.25",
                MustContain = ["int totalDamage = 25;"],
                Hint = "double damage = totalDamage; converts it by itself. Then damage / rounds has a double in it, so it keeps its fraction.",
                Solution = """
                    int totalDamage = 25;
                    int rounds = 4;
                    double damage = totalDamage;
                    double average = damage / rounds;
                    Console.WriteLine($"Average per round: {average}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "CS0266 or CS0029?",
                Prompt = """
                    This program has two errors: **CS0266** on line 3 and **CS0029** on line 4. CS0266 means a conversion exists, but it might lose something. CS0029 means there's no conversion at all. Fix both, without losing any of the distance, so it prints:

                    ```text
                    Distance: 18
                    ```
                    """,
                StarterCode = """
                    double speed = 1.5;
                    int steps = 12;
                    int distance = speed * steps;
                    string label = distance;
                    Console.WriteLine(label);
                    """,
                ExpectedOutput = "Distance: 18",
                Hint = "speed * steps is a double, so store it in a double. A number never becomes a string by itself: build the text with $\"Distance: {distance}\".",
                Solution = """
                    double speed = 1.5;
                    int steps = 12;
                    double distance = speed * steps;
                    string label = $"Distance: {distance}";
                    Console.WriteLine(label);
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: safe pours",
                Prompt = """
                    Without looking back, write a program that stores the char `K` in an int, the int 7 in a decimal, and a long holding 9000000000 in a double, each with no conversion written out. Print the int, the decimal and the double:

                    ```text
                    75
                    7
                    9000000000
                    ```
                    """,
                ExpectedOutput = "75\n7\n9000000000",
                MustNotContain = ["75"],
                Hint = "Each one goes from a smaller type into a bigger one, so a plain assignment converts it: int code = letter;.",
                Solution = """
                    char letter = 'K';
                    int code = letter;
                    int days = 7;
                    decimal exactDays = days;
                    long hoard = 9000000000;
                    double roughHoard = hoard;
                    Console.WriteLine(code);
                    Console.WriteLine(exactDays);
                    Console.WriteLine(roughHoard);
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Journey times",
                Prompt = """
                    Write a method called TravelTime with two double parameters, miles and milesPerHour, that returns how many hours a journey takes. Call it first with two int variables, 12 miles at 3 miles an hour, then with 7.5 and 2.5, so it prints:

                    ```text
                    12 miles: 4 hours
                    7.5 miles: 3 hours
                    ```
                    """,
                ExpectedOutput = "12 miles: 4 hours\n7.5 miles: 3 hours",
                MustContain = ["TravelTime(", "int "],
                MustNotContain = ["4 hours", "3 hours"],
                Hint = "The method returns miles / milesPerHour. An int argument is converted to a double by itself on its way into a double parameter.",
                Solution = """
                    int distance = 12;
                    int speed = 3;
                    Console.WriteLine($"{distance} miles: {TravelTime(distance, speed)} hours");
                    Console.WriteLine($"7.5 miles: {TravelTime(7.5, 2.5)} hours");

                    double TravelTime(double miles, double milesPerHour)
                    {
                        return miles / milesPerHour;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The merchant's cart",
                Prompt = """
                    A merchant's cart holds at most 100 kilos. It's loaded with 12 sacks of flour at 4.5 kilos each, 3 crates of iron at 15.25 kilos each, and 20 bundles of herbs at 0.25 kilos each. Write a method called Load that takes a count, as an int, and the weight of one, as a double, and returns their total weight. Keep the 100 in a const int. Print each load, the total, and how far over or under the limit the cart is:

                    ```text
                    Flour: 54 kg
                    Iron: 45.75 kg
                    Herbs: 5 kg
                    Total: 104.75 kg
                    Over by 4.75 kg
                    ```

                    If the cart weren't over the limit, it would print `Room for ... kg more` instead.
                    """,
                ExpectedOutput = "Flour: 54 kg\nIron: 45.75 kg\nHerbs: 5 kg\nTotal: 104.75 kg\nOver by 4.75 kg",
                MustContain = ["Load(", "const int"],
                MustNotContain = ["104.75", "4.75 kg"],
                Hint = "Load returns count * weightEach: the int count is converted to a double, so the answer is a double. Comparing the double total with the int limit converts the limit too.",
                Solution = """
                    const int Capacity = 100;
                    double flour = Load(12, 4.5);
                    double iron = Load(3, 15.25);
                    double herbs = Load(20, 0.25);
                    double total = flour + iron + herbs;

                    Console.WriteLine($"Flour: {flour} kg");
                    Console.WriteLine($"Iron: {iron} kg");
                    Console.WriteLine($"Herbs: {herbs} kg");
                    Console.WriteLine($"Total: {total} kg");
                    if (total > Capacity)
                    {
                        Console.WriteLine($"Over by {total - Capacity} kg");
                    }
                    else
                    {
                        Console.WriteLine($"Room for {Capacity - total} kg more");
                    }

                    double Load(int count, double weightEach)
                    {
                        return count * weightEach;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.3.d1",
                Prompt = "This program won't run: the compiler reports **CS0266**, `Cannot implicitly convert type 'long' to 'int'`. Nothing should be lost, so fix it by choosing the right type, and make it print `XP: 3000000000`.",
                BrokenCode = """
                    long totalXp = 3000000000;
                    int shown = totalXp;
                    Console.WriteLine($"XP: {shown}");
                    """,
                ExpectedOutput = "XP: 3000000000",
                Hint = "3 billion doesn't fit in an int at all. Which type can hold everything a long can?",
                Solution = """
                    long totalXp = 3000000000;
                    long shown = totalXp;
                    Console.WriteLine($"XP: {shown}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.3.d2",
                Prompt = "Two companions share 7 gold, so each should get 3.5. This program runs, but prints `Each companion gets 3 gold`. Fix it so it prints `Each companion gets 3.5 gold`.",
                BrokenCode = """
                    int gold = 7;
                    int companions = 2;
                    double share = gold / companions;
                    Console.WriteLine($"Each companion gets {share} gold");
                    """,
                ExpectedOutput = "Each companion gets 3.5 gold",
                Hint = "The conversion to double comes after the int division, too late. Make gold a double before you divide.",
                Solution = """
                    int gold = 7;
                    int companions = 2;
                    double goldAsDouble = gold;
                    double share = goldAsDouble / companions;
                    Console.WriteLine($"Each companion gets {share} gold");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an implicit conversion?",
                null,
                ["A conversion C# does by itself, because nothing can be lost", "A conversion you have to ask for", "Turning text into a number", "A conversion that always rounds"],
                0,
                "C# converts a value by itself only in a safe direction, such as int into double or long."),
            new QuizQuestion(
                "Which of these compiles?",
                null,
                ["double weight = 3;", "int gold = 2.5;", "decimal price = 2.5;", "string name = 7;"],
                0,
                "int into double is safe. A double won't go into an int or a decimal by itself, and a number never becomes a string by itself."),
            new QuizQuestion(
                "What does CS0266 tell you?",
                null,
                ["A conversion exists, but it might lose something, so you have to ask for it", "There's no conversion between the two types at all", "A semicolon is missing", "The number is too big to write"],
                0,
                "Its message ends 'are you missing a cast?'. CS0029 is the one that means there's no conversion at all."),
            new QuizQuestion(
                "What is average?",
                "int kills = 7;\nint fights = 2;\ndouble average = kills / fights;",
                ["3", "3.5", "4", "Nothing: it's an error"],
                0,
                "kills / fights divides two ints, giving 3, and only then is 3 converted to a double. The conversion comes too late."),
            new QuizQuestion(
                "Why doesn't C# convert between double and decimal by itself?",
                null,
                ["Each can hold values the other can't, so either way something might be lost", "decimal is a newer type", "A double can't hold whole numbers", "It does; it's just slow"],
                0,
                "A double can hold huge numbers a decimal can't, and a decimal can hold exact tenths a double can't. Neither is the bigger box."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.3.c1", "What is a conversion?", "Turning a value of one type into the same value as another type, such as the int 5 into the double 5.0."),
            new RecapCard("1.11.3.c2", "When does C# convert a value by itself?", "When nothing can be lost: a smaller whole-number type into a bigger one, a whole number into double or decimal, or a char into an int."),
            new RecapCard("1.11.3.c3", "Why is double avg = 7 / 2; only 3?", "The int division happens first, and only its answer, 3, is converted. Make one value a double before you divide."),
            new RecapCard("1.11.3.c4", "CS0266 or CS0029: which means there's no conversion at all?", "CS0029. CS0266 means a conversion exists, but you have to ask for it."),
        ],
    };

    private static LessonContent CastsAndLosingData() => new()
    {
        LessonId = "1.11.4",
        Concept = """
            Sometimes you really do want to pour the bucket into the cup: a damage roll of 17.9 into a whole number of hit points, or a big long total into an int. C# won't do that by itself, because something might be lost. You ask for it with a **cast**: the type you want, in brackets, in front of the value.

            A cast is an **explicit conversion**: one you must ask for in your code, because data might be lost. It's what the CS0266 message means by "are you missing a cast?". Writing the cast is you saying: I know something might be lost; do it anyway.

            Back to the cup and the bucket. You can pour a bucket into a cup, as long as you accept that whatever doesn't fit spills on the floor. A cast never warns you about the spill, so you need to know what it loses.

            **A cast in a program:**

            ```
            double roll = 17.9;
            int damage = (int)roll;
            Console.WriteLine(damage);
            Console.WriteLine(roll);
            ```

            ```text
            17
            17.9
            ```

            **Piece by piece:**

            - `(int)` is the cast: the type you want, in brackets.
            - It goes straight before the value it converts, here roll.
            - The fraction is cut off, not rounded: 17.9 becomes 17.
            - roll still holds 17.9. A cast makes a new value and leaves the old one alone.

            **What a cast loses:**

            - The fraction. A double, float or decimal cast to a whole-number type loses everything after the point, towards zero: `(int)17.9` is 17 and `(int)-17.9` is -17. A cast never rounds.
            - The top of a number. A whole number too big for a smaller whole-number type wraps round, like the overflow in lesson 1.10.7. If light is an int holding 300, `(byte)light` is 44: a byte only has 256 values, and 300 is 256 + 44.
            - Digits. A double cast to a float keeps only about 7 of them.

            **Round, then cast.** For the nearest whole number, round first, then cast: `(int)Math.Round(17.6)` is 18. Math.Round gives back a double (lesson 1.10.8), and the cast turns that whole double into an int, losing nothing. The same goes for `(int)Math.Pow(2, 3)`, which is 8: Math.Pow gives a double too.

            **Casting to get the maths right.** A cast to a bigger type loses nothing, and it's the neat fix for the trap in the last lesson. `(double)kills / fights` converts kills before dividing, so the answer keeps its fraction. The cast applies to the value straight after it, before any `*` or `/`. In `(double)(kills / fights)`, the brackets make the int division happen first, and the fraction is already gone.

            **Between decimal and double.** C# won't convert these by itself, but you can ask: `(decimal)distance` and `(double)price`.

            **The rules:**

            1. Write the type in brackets, right before the value: `(int)roll`.
            2. A cast to a whole number cuts off the fraction, towards zero. Round first when you want the nearest.
            3. A whole number that doesn't fit wraps round, with no error. Put it inside checked (lesson 1.10.7) to stop the program with an OverflowException instead: `checked((byte)light)`.
            4. A cast applies to the value straight after it. Put brackets round a sum to cast its answer.

            **Common mistakes:**

            - Casting text: `(int)"42"` is **CS0030**, `Cannot convert type 'string' to 'int'`. A cast can't read text; parse it with int.Parse.
            - Casting a bool: `(int)true` is **CS0030** too, `Cannot convert type 'bool' to 'int'`.
            - A value written in the code that can't fit: `(byte)300` is **CS0221**, `Constant value '300' cannot be converted to a 'byte' (use 'unchecked' syntax to override)`. The compiler can see it would wrap, so it stops you.
            - Expecting rounding: `(int)2.9` is 2, not 3.
            - The cast in the wrong place: `(double)(kills / fights)` gives no error, just the wrong answer.
            """,
        UnderTheHood = """
            Each number cast becomes one small instruction in the finished program. A double cast to an int cuts the fraction off, which is the same as rounding towards zero.

            A whole-number cast to a smaller type keeps only the lowest bits (lesson 1.10.10). 300 in binary is 1 0010 1100: nine bits. A byte has room for eight, so the top 1, worth 256, is dropped, and 0010 1100 is left, which is 44. An int holding -1 is all 1s in binary, so cast to a byte it keeps eight 1s: 255.

            A double too big for the type is different. Cast a double holding ten billion to an int, and C#'s rules don't promise any particular answer, so never rely on one. Inside checked, it throws an OverflowException instead.

            decimal is stricter still: casting a decimal that's too big for an int always throws an OverflowException, checked or not.

            A cast to a bigger type, such as `(long)gold` or `(double)kills`, loses nothing. It's the same conversion C# would make by itself; the cast just makes it happen at the spot you choose.
            """,
        Examples =
        [
            new WorkedExample(
                "Cutting off the fraction",
                """
                double[] rolls = [17.9, 17.1, -17.9];
                foreach (double roll in rolls)
                {
                    Console.WriteLine($"{roll} becomes {(int)roll}");
                }
                """,
                """
                This prints:

                ```text
                17.9 becomes 17
                17.1 becomes 17
                -17.9 becomes -17
                ```

                The cast cuts the fraction off whatever it is, so 17.9 and 17.1 both become 17. For a negative number, cutting towards zero goes up: -17.9 becomes -17, not -18.

                **Try this:** add 0.99 to the array. It becomes 0.
                """),
            new WorkedExample(
                "Round, then cast",
                """
                double roll = 17.6;
                int cut = (int)roll;
                int rounded = (int)Math.Round(roll);
                int bonus = (int)Math.Pow(2, 3);
                Console.WriteLine($"Cut: {cut}");
                Console.WriteLine($"Rounded: {rounded}");
                Console.WriteLine($"Bonus: {bonus}");
                """,
                """
                This prints `Cut: 17`, `Rounded: 18` and `Bonus: 8`.

                - `(int)roll` cuts off the .6.
                - `Math.Round(roll)` gives the double 18, and `(int)` turns it into the int 18. Nothing is lost, because 18 has no fraction to cut.
                - Math.Pow gives back a double, even for 2 to the power 3, so it needs a cast to go in an int.

                **Try this:** change roll to 17.5. Math.Round uses banker's rounding (lesson 1.10.8), so rounded becomes 18; try 16.5 and it becomes 16.
                """),
            new WorkedExample(
                "Where the cast goes",
                """
                int kills = 7;
                int fights = 2;
                double tooLate = (double)(kills / fights);
                double inTime = (double)kills / fights;
                Console.WriteLine($"Too late: {tooLate}");
                Console.WriteLine($"In time: {inTime}");
                """,
                """
                This prints `Too late: 3` and `In time: 3.5`.

                In the first line, the brackets make `kills / fights` happen first, as int division: 3. Casting 3 to a double is too late to bring the half back.

                In the second, the cast applies to kills alone, straight after it. kills becomes 7.0 before the division, so the division keeps its fraction.

                **Try this:** move the cast to fights instead: `kills / (double)fights`. One double is enough, so that works too.
                """),
            new WorkedExample(
                "Wrapping round",
                """
                int light = 300;
                byte small = (byte)light;
                Console.WriteLine(small);

                int below = -1;
                Console.WriteLine((byte)below);
                """,
                """
                This prints `44` and `255`, with no error and no warning.

                A byte holds 0 to 255. 300 is too big, so the cast keeps only what fits: 300 - 256 is 44. -1 is too small, and it wraps round to the top: 255.

                **Try this:** change the second line to `byte small = checked((byte)light);`. Now the program stops with an OverflowException instead of quietly giving 44.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine((int)9.99);
                """,
                "What does this print?",
                ["9", "10", "9.99", "Nothing: a double can't be cast"],
                0,
                "A cast to int cuts the fraction off. It never rounds, however close the value is to 10."),
            new PredictQuestion(
                """
                Console.WriteLine((int)-3.7);
                """,
                "What does this print?",
                ["-3", "-4", "3", "-3.7"],
                0,
                "Casts cut towards zero, so for a negative number the answer goes up: -3."),
            new PredictQuestion(
                """
                int gold = 7;
                int heroes = 2;
                Console.WriteLine((double)gold / heroes);
                """,
                "What does this print?",
                ["3.5", "3", "4", "3.0"],
                0,
                "The cast turns gold into 7.0 before the division, so it's a double division and keeps its half."),
            new PredictQuestion(
                """
                int value = 260;
                Console.WriteLine((byte)value);
                """,
                "What does this print?",
                ["4", "260", "255", "Nothing: 260 doesn't fit in a byte, so it's an error"],
                0,
                "A byte has 256 values, so 260 wraps round: 260 - 256 is 4. It's a variable, so the compiler can't see the problem."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Whole hit points",
                Prompt = """
                    This program won't run: the compiler reports **CS0266**, `Cannot implicitly convert type 'double' to 'int'`. Hit points are whole, so cut the fraction off with a cast, and make it print:

                    ```text
                    Damage: 23
                    ```
                    """,
                StarterCode = """
                    double roll = 23.8;
                    int damage = roll;
                    Console.WriteLine($"Damage: {damage}");
                    """,
                ExpectedOutput = "Damage: 23",
                MustContain = ["(int)"],
                Hint = "Put (int) straight before roll on line 2.",
                Solution = """
                    double roll = 23.8;
                    int damage = (int)roll;
                    Console.WriteLine($"Damage: {damage}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Whole miles",
                Prompt = """
                    Write a program with a double called distance holding 9.75. Cast it to an int for the whole miles walked so far, and print:

                    ```text
                    Distance: 9.75 miles
                    Whole miles: 9
                    ```
                    """,
                ExpectedOutput = "Distance: 9.75 miles\nWhole miles: 9",
                MustContain = ["(int)"],
                MustNotContain = ["Whole miles: 9"],
                Hint = "{(int)distance} inside the braces gives the whole miles.",
                Solution = """
                    double distance = 9.75;
                    Console.WriteLine($"Distance: {distance} miles");
                    Console.WriteLine($"Whole miles: {(int)distance}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Round, then cast",
                Prompt = """
                    A healing spell restores 18.6 hit points, as a double. Hit points are whole, and the spell rounds to the nearest. Write a program that rounds with Math.Round, casts to an int, keeps it in an int called healed, and prints:

                    ```text
                    Healed: 19
                    ```
                    """,
                ExpectedOutput = "Healed: 19",
                MustContain = ["(int)Math.Round("],
                MustNotContain = ["19"],
                Hint = "Math.Round gives back a double, so cast its answer: int healed = (int)Math.Round(restore);.",
                Solution = """
                    double restore = 18.6;
                    int healed = (int)Math.Round(restore);
                    Console.WriteLine($"Healed: {healed}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Fair shares",
                Prompt = """
                    Five heroes share 12 gold. Write a program with both numbers as ints, and use a cast so the division keeps its fraction:

                    ```text
                    Each gets 2.4 gold
                    ```
                    """,
                ExpectedOutput = "Each gets 2.4 gold",
                MustContain = ["(double)"],
                MustNotContain = ["2.4"],
                Hint = "Cast the gold, straight before it: (double)gold / heroes.",
                Solution = """
                    int gold = 12;
                    int heroes = 5;
                    Console.WriteLine($"Each gets {(double)gold / heroes} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The cast in the wrong place",
                Prompt = """
                    A hero landed 7 hits in 4 swings. This program prints `Accuracy: 1`. Move the cast so it converts hits before the division, and it prints:

                    ```text
                    Accuracy: 1.75
                    ```
                    """,
                StarterCode = """
                    int hits = 7;
                    int swings = 4;
                    double accuracy = (double)(hits / swings);
                    Console.WriteLine($"Accuracy: {accuracy}");
                    """,
                ExpectedOutput = "Accuracy: 1.75",
                MustContain = ["(double)hits / swings"],
                Hint = "The brackets round hits / swings make the int division happen first. Cast hits on its own.",
                Solution = """
                    int hits = 7;
                    int swings = 4;
                    double accuracy = (double)hits / swings;
                    Console.WriteLine($"Accuracy: {accuracy}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: four casts",
                Prompt = """
                    Without looking back, write a program with four variables: a double holding 7.9, a double holding -7.9, an int holding 65 and an int holding 513. Cast the doubles to ints, the 65 to a char and the 513 to a byte, printing each on its own line:

                    ```text
                    7
                    -7
                    A
                    1
                    ```
                    """,
                ExpectedOutput = "7\n-7\nA\n1",
                MustContain = ["(int)", "(char)", "(byte)"],
                Hint = "A cast to int cuts towards zero. A char is stored as a number, and 65 is A. A byte keeps what's left after taking away 256s: 513 is 2 × 256 + 1.",
                Solution = """
                    double up = 7.9;
                    double down = -7.9;
                    int letter = 65;
                    int big = 513;
                    Console.WriteLine((int)up);
                    Console.WriteLine((int)down);
                    Console.WriteLine((char)letter);
                    Console.WriteLine((byte)big);
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Gold and copper",
                Prompt = """
                    In Emberfall, 100 copper make a gold. A price of 7.85 gold, as a decimal, is 785 copper. Write a program that casts the price times 100 to an int, then splits it into whole gold and copper with / and %:

                    ```text
                    Price: 7.85 gold
                    That's 7 gold and 85 copper
                    ```
                    """,
                ExpectedOutput = "Price: 7.85 gold\nThat's 7 gold and 85 copper",
                MustContain = ["(int)"],
                MustNotContain = ["7 gold and 85"],
                Hint = "int totalCopper = (int)(price * 100); then totalCopper / 100 is the gold and totalCopper % 100 the copper.",
                Solution = """
                    decimal price = 7.85m;
                    int totalCopper = (int)(price * 100);
                    int gold = totalCopper / 100;
                    int copper = totalCopper % 100;
                    Console.WriteLine($"Price: {price} gold");
                    Console.WriteLine($"That's {gold} gold and {copper} copper");
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The health bar",
                Prompt = """
                    Write a method called Bar that takes a hero's health and maximum health, both ints, and returns a health bar 20 characters wide. The number of # signs is health ÷ maximum × 20, cut down to a whole number with a cast; the rest are dashes. Use a cast so the division keeps its fraction. Print the bars for 37 of 50, 50 of 50 and 3 of 50:

                    ```text
                    [##############------] 37/50
                    [####################] 50/50
                    [#-------------------] 3/50
                    ```
                    """,
                ExpectedOutput = "[##############------] 37/50\n[####################] 50/50\n[#-------------------] 3/50",
                MustContain = ["(int)", "(double)"],
                MustNotContain = ["##########"],
                Hint = "int filled = (int)((double)health / max * 20); then a for loop of 20 steps adds # while i < filled, and - after that.",
                Solution = """
                    Console.WriteLine(Bar(37, 50));
                    Console.WriteLine(Bar(50, 50));
                    Console.WriteLine(Bar(3, 50));

                    string Bar(int health, int max)
                    {
                        int filled = (int)((double)health / max * 20);
                        string bar = "";
                        for (int i = 0; i < 20; i++)
                        {
                            if (i < filled)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"[{bar}] {health}/{max}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.4.d1",
                Prompt = "This program won't run: the compiler reports **CS0030**, `Cannot convert type 'string' to 'int'`. Fix it so it prints `Arrows: 12`.",
                BrokenCode = """
                    string typed = "12";
                    int arrows = (int)typed;
                    Console.WriteLine($"Arrows: {arrows}");
                    """,
                ExpectedOutput = "Arrows: 12",
                Hint = "A cast can't read the digits in text. Which method turns text into an int?",
                Solution = """
                    string typed = "12";
                    int arrows = int.Parse(typed);
                    Console.WriteLine($"Arrows: {arrows}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.4.d2",
                Prompt = "The hero has 99.7 XP, and the screen should show the nearest whole number, `XP: 100`. This program runs, but prints `XP: 99`. Fix it.",
                BrokenCode = """
                    double xp = 99.7;
                    int shown = (int)xp;
                    Console.WriteLine($"XP: {shown}");
                    """,
                ExpectedOutput = "XP: 100",
                Hint = "A cast cuts the fraction off; it never rounds. Round first with Math.Round, then cast.",
                Solution = """
                    double xp = 99.7;
                    int shown = (int)Math.Round(xp);
                    Console.WriteLine($"XP: {shown}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does (int)8.9 give?",
                null,
                ["8", "9", "8.9", "Nothing: it's an error"],
                0,
                "A cast to int cuts off the fraction, towards zero. It never rounds."),
            new QuizQuestion(
                "What is a cast?",
                null,
                ["Asking for a conversion by writing the type in brackets before a value", "A conversion C# does by itself", "Turning text into a number", "A way to round a number"],
                0,
                "(int)roll asks for roll's value as an int. It's an explicit conversion: one you have to write."),
            new QuizQuestion(
                "kills and fights are ints. Which line divides with doubles?",
                null,
                ["(double)kills / fights", "(double)(kills / fights)", "double(kills / fights)", "kills / fights.ToDouble()"],
                0,
                "The cast applies to kills, straight after it, so the division has a double in it. With brackets round the sum, the int division happens first."),
            new QuizQuestion(
                "Why won't (int)\"42\" compile?",
                null,
                ["A cast can't read text; int.Parse can", "42 is too big for an int", "The quotes should be single quotes", "Casts only work on bools"],
                0,
                "It's CS0030: there's no conversion from string to int. Parsing reads the digits."),
            new QuizQuestion(
                "light is an int holding 300. What is (byte)light?",
                null,
                ["44", "255", "300", "0"],
                0,
                "A byte holds 0 to 255, so the value wraps round: 300 - 256 is 44. No error, no warning."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.4.c1", "How do you turn the double 17.9 into an int?", "With a cast: (int)17.9. It cuts the fraction off, giving 17."),
            new RecapCard("1.11.4.c2", "Does a cast round?", "No. It cuts towards zero: (int)2.9 is 2 and (int)-2.9 is -2. Round with Math.Round first, then cast."),
            new RecapCard("1.11.4.c3", "What's the difference between (double)a / b and (double)(a / b)?", "The first converts a before dividing, so the fraction is kept. The second divides two ints first, so it's already gone."),
            new RecapCard("1.11.4.c4", "What happens when an int too big for a byte is cast to a byte?", "It wraps round with no error: 300 becomes 44. Inside checked, it stops with an OverflowException instead."),
        ],
    };

    private static LessonContent ParseAndTryParseForEveryType() => new()
    {
        LessonId = "1.11.5",
        Concept = """
            You've parsed text with int.Parse and int.TryParse (lessons 1.3.2 and 1.4.8), and with double.Parse. Every simple type has the same pair: long, decimal, bool and char each have a Parse and a TryParse, and so does double. They all work the same way: the type's name, a dot, then Parse or TryParse.

            Games read values from more than the keyboard: a settings screen, a save file, a command the player types. Gold might arrive as text and need to be a decimal, a hard-mode switch a bool, and the first letter of a command a char.

            Think of the guards at a city's gates. Each one checks one kind of paper. The whole-number guard only lets digits through; the bool guard only lets true and false through. Hand a guard the wrong paper and Parse raises the alarm, while TryParse just shakes its head and hands it back.

            **One Parse for each type:**

            ```
            decimal price = decimal.Parse("2.99");
            long hoard = long.Parse("75000000000");
            bool hardMode = bool.Parse("True");
            char grade = char.Parse("A");
            Console.WriteLine($"{price} {hoard} {hardMode} {grade}");
            ```

            ```text
            2.99 75000000000 True A
            ```

            Each one reads its text and gives back a value of its own type: a decimal, a long, a bool and a char.

            **What each one accepts.** Sharpen runs programs in US English, and lesson 1.11.10 shows how other languages differ:

            - int, long, short and byte: digits, with a + or - in front if you like, and spaces round them. No point and no commas: `"12"` works; `"12.0"`, `"1,000"` and `"12 arrows"` don't.
            - double and decimal: a decimal point too, and commas between the thousands: `"1,250.5"` works.
            - bool: True or False, in any mix of capitals: `"true"` and `"FALSE"` work, but `"yes"` and `"1"` don't.
            - char: exactly one character.

            **When Parse can't read the text.** The program stops with an exception (lesson 1.3.5):

            - `FormatException` for text it can't read. `int.Parse("12.5")` stops with `The input string '12.5' was not in a correct format.`
            - `OverflowException` for a number too big or too small for the type. `int.Parse("3000000000")` stops with `Value was either too large or too small for an Int32.`

            **TryParse never stops the program.** It has the same shape as int.TryParse:

            ```
            string typed = "2.5";
            if (double.TryParse(typed, out double speed))
            {
                Console.WriteLine($"Speed: {speed}");
            }
            else
            {
                Console.WriteLine("That isn't a number.");
            }
            ```

            This prints `Speed: 2.5`. TryParse gives back false for text it can't read and for numbers too big for the type, and then its out variable holds 0, or false for a bool.

            **Back to text.** The opposite of Parse is ToString, which every value has: `gold.ToString()` is `"250"`. Lesson 1.11.9 shows how to choose how it looks.

            **The rules:**

            1. `TypeName.Parse(text)` gives a value of that type, or stops the program.
            2. `TypeName.TryParse(text, out TypeName variable)` gives back true or false, and fills in the variable.
            3. The out variable's type must match: double.TryParse fills a double, bool.TryParse a bool.
            4. Use Parse when the text must be right, so a crash points at a real bug. Use TryParse for anything a person typed, or a file someone could have edited.

            **Common mistakes:**

            - Casting text: `(decimal)"2.99"` is **CS0030**, `Cannot convert type 'string' to 'decimal'`. Parse it.
            - Parsing with a type that's too strict: `int.Parse("2.5")` stops with a FormatException. Use double.Parse or decimal.Parse.
            - Expecting bool.Parse to understand yes: `bool.Parse("yes")` stops with a FormatException. Compare the text instead: `answer == "yes"`.
            - Using the value when TryParse said false. It's only a stand-in: 0 or false.
            """,
        UnderTheHood = """
            Every Parse reads the text from left to right. int.Parse skips spaces, reads a sign if there is one, then builds the number a digit at a time: for "472" it has 4, then 4 × 10 + 7 = 47, then 47 × 10 + 2 = 472. If the number passes the type's MaxValue, it stops with an OverflowException; any character it doesn't expect means a FormatException.

            double.Parse and decimal.Parse also read a decimal point, and skip the commas between thousands. Which characters those are depends on the language the program runs in. Sharpen runs every program in US English, so the point is a dot. Lesson 1.11.10 shows what changes elsewhere, and how to make text read the same everywhere.

            Why have both methods? An exception is the right answer to a bug: it stops the program on the line that went wrong. A typing mistake isn't a bug, though, and it happens all the time, so stopping the program for it would be unkind. That's why so many of C#'s methods come in this pair: one that throws, and a Try version that answers true or false. You'll meet the Try shape again, such as for finding a value by its name in unit 3.2.

            TryParse fills in its out variable even when it fails, which is why a variable declared with `out double speed` can be used straight away, on the next line, without an error.
            """,
        Examples =
        [
            new WorkedExample(
                "A Parse for each type",
                """
                decimal price = decimal.Parse("12.50");
                long totalXp = long.Parse("41000");
                bool hardMode = bool.Parse("false");
                char key = char.Parse("n");
                Console.WriteLine($"Price: {price}");
                Console.WriteLine($"Total XP: {totalXp}");
                Console.WriteLine($"Hard mode: {hardMode}");
                Console.WriteLine($"Key: {key}");
                """,
                """
                This prints `Price: 12.50`, `Total XP: 41000`, `Hard mode: False` and `Key: n`.

                Each Parse gives back its own type. decimal.Parse keeps the 0 at the end of 12.50, because a decimal remembers its places (lesson 1.10.5). bool.Parse reads false in any capitals, and a bool prints as False.

                **Try this:** change `"n"` to `"north"`. char.Parse needs exactly one character, so the program stops with a FormatException.
                """),
            new WorkedExample(
                "TryParse on a player's answers",
                """
                string[] answers = ["1.75", "fast", "2"];
                foreach (string answer in answers)
                {
                    if (double.TryParse(answer, out double speed))
                    {
                        Console.WriteLine($"{answer}: speed {speed}");
                    }
                    else
                    {
                        Console.WriteLine($"{answer}: not a number");
                    }
                }
                """,
                """
                This prints:

                ```text
                1.75: speed 1.75
                fast: not a number
                2: speed 2
                ```

                Each answer goes through double.TryParse. 1.75 and 2 can be read, so it gives back true and fills in speed. fast can't, so it gives back false, and the else part runs. The program never stops.

                **Try this:** add `"1,000.5"` to the array. double.TryParse skips the comma between the thousands, and reads 1000.5.
                """),
            new WorkedExample(
                "Reading a setting",
                """
                string[] settings = ["true", "Yes", "FALSE"];
                foreach (string setting in settings)
                {
                    if (bool.TryParse(setting, out bool value))
                    {
                        Console.WriteLine($"{setting} reads as {value}");
                    }
                    else
                    {
                        Console.WriteLine($"{setting} isn't true or false");
                    }
                }
                """,
                """
                This prints:

                ```text
                true reads as True
                Yes isn't true or false
                FALSE reads as False
                ```

                bool.TryParse doesn't mind capitals, but it only knows the words true and false. Yes means nothing to it.

                **Try this:** add `" true "`, with a space each side. bool.TryParse ignores spaces round the word, so it reads as True.
                """),
            new WorkedExample(
                "Too big for the type",
                """
                string typed = "300";
                if (byte.TryParse(typed, out byte level))
                {
                    Console.WriteLine($"Level {level}");
                }
                else
                {
                    Console.WriteLine($"{typed} doesn't fit in a byte");
                }
                Console.WriteLine($"As an int: {int.Parse(typed)}");
                """,
                """
                This prints `300 doesn't fit in a byte` and then `As an int: 300`.

                300 is a perfectly good number, but a byte only goes up to 255, so byte.TryParse gives back false. byte.Parse would have stopped the program with an OverflowException. An int has room, so int.Parse reads it.

                **Try this:** change typed to `"200"`. It fits, so it prints `Level 200`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(bool.Parse("TRUE"));
                """,
                "What does this print?",
                ["True", "TRUE", "Nothing: bool.Parse needs small letters, so it stops with an exception", "1"],
                0,
                "bool.Parse accepts true in any mix of capitals, and a bool always prints as True or False."),
            new PredictQuestion(
                """
                bool ok = int.TryParse("3.5", out int arrows);
                Console.WriteLine($"{ok} {arrows}");
                """,
                "What does this print?",
                ["False 0", "True 3", "True 3.5", "Nothing: it stops with a FormatException"],
                0,
                "An int has no point, so the text can't be read. TryParse gives back false and puts 0 in arrows, without stopping."),
            new PredictQuestion(
                """
                decimal gold = decimal.Parse("1,250.75");
                Console.WriteLine(gold + 1);
                """,
                "What does this print?",
                ["1251.75", "1,251.75", "Nothing: the comma stops it with a FormatException", "1,250.751"],
                0,
                "decimal.Parse skips the comma between thousands and reads 1250.75. Printing a decimal doesn't put commas back in."),
            new PredictQuestion(
                """
                char first = char.Parse("Ayla");
                Console.WriteLine(first);
                """,
                "What happens when it runs?",
                ["It stops with a FormatException: a char is exactly one character", "It prints A", "It prints a", "Error CS0029"],
                0,
                "char.Parse doesn't take the first letter: the text must be exactly one character. To get the first letter, use \"Ayla\"[0]."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Read a price",
                Prompt = """
                    A shop's price list holds the text `4.75`. Write a program that parses it as a decimal with decimal.Parse, and prints the price of two potions:

                    ```text
                    Two potions: 9.50 gold
                    ```
                    """,
                ExpectedOutput = "Two potions: 9.50 gold",
                MustContain = ["decimal.Parse("],
                MustNotContain = ["9.5"],
                Hint = "decimal price = decimal.Parse(\"4.75\"); then print price * 2. A decimal keeps its 2 places.",
                Solution = """
                    decimal price = decimal.Parse("4.75");
                    Console.WriteLine($"Two potions: {price * 2} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Hard mode?",
                Prompt = """
                    Write a program that asks `Hard mode? (true or false)`, reads the answer, parses it with bool.Parse, and prints `Hard mode is on.` or `Hard mode is off.`. When the player types `true`, it prints:

                    ```text
                    Hard mode? (true or false)
                    Hard mode is on.
                    ```
                    """,
                Input = ["true"],
                ExpectedOutput = "Hard mode? (true or false)\nHard mode is on.",
                MustContain = ["bool.Parse("],
                Hint = "bool hardMode = bool.Parse(Console.ReadLine() ?? \"\"); then an if statement on hardMode.",
                Solution = """
                    Console.WriteLine("Hard mode? (true or false)");
                    bool hardMode = bool.Parse(Console.ReadLine() ?? "");
                    if (hardMode)
                    {
                        Console.WriteLine("Hard mode is on.");
                    }
                    else
                    {
                        Console.WriteLine("Hard mode is off.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A dragon's hoard",
                Prompt = """
                    A save file records a dragon's hoard as the text `75000000000`, which is too big for an int. Read it with long.Parse, add a quest reward of 500, and print:

                    ```text
                    Hoard: 75000000500
                    ```
                    """,
                ExpectedOutput = "Hoard: 75000000500",
                MustContain = ["long.Parse("],
                MustNotContain = ["75000000500"],
                Hint = "long hoard = long.Parse(\"75000000000\"); then print hoard + 500.",
                Solution = """
                    long hoard = long.Parse("75000000000");
                    Console.WriteLine($"Hoard: {hoard + 500}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Walking speed",
                Prompt = """
                    Write a program that asks `Walking speed?`, reads the answer with double.TryParse, and prints `Speed: ` and the number when it worked, or `That isn't a number.` when it didn't. When the player types `1.5`, it prints:

                    ```text
                    Walking speed?
                    Speed: 1.5
                    ```
                    """,
                Input = ["1.5"],
                ExpectedOutput = "Walking speed?\nSpeed: 1.5",
                MustContain = ["double.TryParse("],
                Hint = "The same shape as int.TryParse: if (double.TryParse(typed, out double speed)) { ... } else { ... }.",
                Solution = """
                    Console.WriteLine("Walking speed?");
                    string typed = Console.ReadLine() ?? "";
                    if (double.TryParse(typed, out double speed))
                    {
                        Console.WriteLine($"Speed: {speed}");
                    }
                    else
                    {
                        Console.WriteLine("That isn't a number.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The wrong guard",
                Prompt = """
                    This program stops with a FormatException: `The input string '2.5' was not in a correct format.` A potion weighs two and a half kilos. Fix it so it prints:

                    ```text
                    Weight: 2.5 kg
                    ```
                    """,
                StarterCode = """
                    string typed = "2.5";
                    int weight = int.Parse(typed);
                    Console.WriteLine($"Weight: {weight} kg");
                    """,
                ExpectedOutput = "Weight: 2.5 kg",
                MustContain = ["double.Parse("],
                Hint = "int.Parse only reads whole numbers. Which type, and which Parse, can hold 2.5?",
                Solution = """
                    string typed = "2.5";
                    double weight = double.Parse(typed);
                    Console.WriteLine($"Weight: {weight} kg");
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: one of each",
                Prompt = """
                    Without looking back, write a program that parses `12` as an int, `0.75` as a double, `19.99` as a decimal, `false` as a bool and `K` as a char, then prints them all on one line with spaces between:

                    ```text
                    12 0.75 19.99 False K
                    ```
                    """,
                ExpectedOutput = "12 0.75 19.99 False K",
                MustContain = ["int.Parse(", "double.Parse(", "decimal.Parse(", "bool.Parse(", "char.Parse("],
                Hint = "Five declarations, each with its own type's Parse, then one $\"...\" with all five values.",
                Solution = """
                    int level = int.Parse("12");
                    double speed = double.Parse("0.75");
                    decimal price = decimal.Parse("19.99");
                    bool hardMode = bool.Parse("false");
                    char grade = char.Parse("K");
                    Console.WriteLine($"{level} {speed} {price} {hardMode} {grade}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Counting the chests",
                Prompt = """
                    The hero opens five chests, and the player types what each one held. Write a program that reads five lines with a loop, checks each with decimal.TryParse, and adds up the good ones. When the player types `12.50`, `a lot`, `7`, `-` and `0.25`, it prints:

                    ```text
                    Gold found: 12.50
                    Not a number: a lot
                    Gold found: 7
                    Not a number: -
                    Gold found: 0.25
                    Total: 19.75 gold
                    ```
                    """,
                Input = ["12.50", "a lot", "7", "-", "0.25"],
                ExpectedOutput = "Gold found: 12.50\nNot a number: a lot\nGold found: 7\nNot a number: -\nGold found: 0.25\nTotal: 19.75 gold",
                MustContain = ["decimal.TryParse("],
                MustNotContain = ["19.75"],
                Hint = "Start a decimal total at 0 before a for loop of 5. Inside, read a line, and if decimal.TryParse gives true, print it and add it to the total.",
                Solution = """
                    decimal total = 0;
                    for (int i = 0; i < 5; i++)
                    {
                        string typed = Console.ReadLine() ?? "";
                        if (decimal.TryParse(typed, out decimal gold))
                        {
                            Console.WriteLine($"Gold found: {gold}");
                            total += gold;
                        }
                        else
                        {
                            Console.WriteLine($"Not a number: {typed}");
                        }
                    }
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Character creation",
                Prompt = """
                    Write the questions for a new character. Ask for a name, a starting level from 1 to 10 (read with byte.TryParse), hard mode (bool.TryParse) and a class letter (char.TryParse). When an answer can't be used, say so and use a default instead: level 1, hard mode off, and class W. Then print the new character. When the player types `Wren`, `12`, `yes` and `M`, it prints:

                    ```text
                    Name?
                    Starting level? (1 to 10)
                    Level must be 1 to 10, so it's 1.
                    Hard mode? (true or false)
                    Hard mode must be true or false, so it's off.
                    Class letter? (W, M or R)
                    Wren: level 1, class M, hard mode False
                    ```
                    """,
                Input = ["Wren", "12", "yes", "M"],
                ExpectedOutput = "Name?\nStarting level? (1 to 10)\nLevel must be 1 to 10, so it's 1.\nHard mode? (true or false)\nHard mode must be true or false, so it's off.\nClass letter? (W, M or R)\nWren: level 1, class M, hard mode False",
                MustContain = ["byte.TryParse(", "bool.TryParse(", "char.TryParse("],
                Hint = "Keep each TryParse's answer in a bool, such as bool levelOk = byte.TryParse(..., out byte level);. Then if (!levelOk || level < 1 || level > 10), print the message and set level = 1. When bool.TryParse fails, hardMode is already false.",
                Solution = """
                    Console.WriteLine("Name?");
                    string name = Console.ReadLine() ?? "";

                    Console.WriteLine("Starting level? (1 to 10)");
                    bool levelOk = byte.TryParse(Console.ReadLine() ?? "", out byte level);
                    if (!levelOk || level < 1 || level > 10)
                    {
                        Console.WriteLine("Level must be 1 to 10, so it's 1.");
                        level = 1;
                    }

                    Console.WriteLine("Hard mode? (true or false)");
                    bool hardModeOk = bool.TryParse(Console.ReadLine() ?? "", out bool hardMode);
                    if (!hardModeOk)
                    {
                        Console.WriteLine("Hard mode must be true or false, so it's off.");
                    }

                    Console.WriteLine("Class letter? (W, M or R)");
                    bool classOk = char.TryParse(Console.ReadLine() ?? "", out char classLetter);
                    if (!classOk)
                    {
                        Console.WriteLine("Class must be one letter, so it's W.");
                        classLetter = 'W';
                    }

                    Console.WriteLine($"{name}: level {level}, class {classLetter}, hard mode {hardMode}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.5.d1",
                Prompt = """
                    The party is asked if it's ready, and the player types `yes`. The program stops with a FormatException, because bool.Parse only reads true and false. Fix it so a `yes` counts as ready, and it prints:

                    ```text
                    Ready? (yes or no)
                    Ready: True
                    ```
                    """,
                Input = ["yes"],
                BrokenCode = """
                    Console.WriteLine("Ready? (yes or no)");
                    string answer = Console.ReadLine() ?? "";
                    bool ready = bool.Parse(answer);
                    Console.WriteLine($"Ready: {ready}");
                    """,
                ExpectedOutput = "Ready? (yes or no)\nReady: True",
                Hint = "There's nothing to parse here: compare the text instead. answer == \"yes\" is already a bool.",
                Solution = """
                    Console.WriteLine("Ready? (yes or no)");
                    string answer = Console.ReadLine() ?? "";
                    bool ready = answer == "yes";
                    Console.WriteLine($"Ready: {ready}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.5.d2",
                Prompt = "The bank's ledger writes gold with a comma between the thousands. This program stops with a FormatException: `The input string '1,500' was not in a correct format.` Fix it so it prints `Gold: 1500`.",
                BrokenCode = """
                    string ledger = "1,500";
                    int gold = int.Parse(ledger);
                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 1500",
                Hint = "int.Parse only reads digits. decimal.Parse also skips the commas between thousands, and a decimal is the right type for money.",
                Solution = """
                    string ledger = "1,500";
                    decimal gold = decimal.Parse(ledger);
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which reads the text 19.99 as a decimal?",
                null,
                ["decimal.Parse(\"19.99\")", "(decimal)\"19.99\"", "int.Parse(\"19.99\")", "\"19.99\".Decimal()"],
                0,
                "Every simple type has its own Parse. A cast can't read text, and int.Parse can't read a point."),
            new QuizQuestion(
                "What does bool.Parse accept?",
                null,
                ["True or false, in any mix of capitals", "Yes and no", "1 and 0", "Any text: empty text is false"],
                0,
                "Anything else, such as yes or 1, stops the program with a FormatException."),
            new QuizQuestion(
                "What happens when int.Parse is given \"12.5\"?",
                null,
                ["The program stops with a FormatException", "It gives 12", "It gives 13", "It gives 0"],
                0,
                "int.Parse only reads whole numbers. double.Parse or decimal.Parse can read 12.5."),
            new QuizQuestion(
                "What does double.TryParse(\"fast\", out double speed) give back?",
                null,
                ["false, and speed holds 0", "true, and speed holds 0", "Nothing: it stops with a FormatException", "false, and speed holds fast"],
                0,
                "TryParse never stops the program. It answers false, and fills its out variable with 0."),
            new QuizQuestion(
                "When should you use TryParse rather than Parse?",
                null,
                ["When the text comes from a person, or a file someone could edit", "Always: Parse is out of date", "Only for whole numbers", "When the text is sure to be right"],
                0,
                "Bad input from people is normal, not a bug. Parse is for text that must be right, so a crash points at a real mistake."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.5.c1", "How do you parse the text 2.99 as a decimal?", "decimal.Parse(\"2.99\"). Every simple type has a Parse: long.Parse, bool.Parse, char.Parse and the rest."),
            new RecapCard("1.11.5.c2", "What does bool.Parse accept?", "True or False, in any mix of capitals. Anything else, such as yes, stops the program with a FormatException."),
            new RecapCard("1.11.5.c3", "What does TryParse do with text it can't read?", "Gives back false and puts 0, or false for a bool, in its out variable, instead of stopping the program."),
            new RecapCard("1.11.5.c4", "FormatException or OverflowException: which means the number was too big?", "OverflowException. FormatException means the text couldn't be read as that type at all."),
        ],
    };

    private static LessonContent TheConvertClass() => new()
    {
        LessonId = "1.11.6",
        Concept = """
            You now have two ways to change a value's type: casts for numbers (lesson 1.11.4) and Parse for text (lesson 1.11.5). Convert is a third. It's a toolbox of methods, one for each type you might want, and each one accepts almost anything: numbers, text, bools and chars.

            Convert suits the jobs the other two do badly. A damage roll of 17.6 should usually show as 18, not the 17 a cast gives. A save line that stores hard mode as 1 or 0 needs a bool turned into a number, which a cast can't do at all.

            Think of a money changer at a busy port. Whatever coins you bring, there's a posted rate. The changer rounds to the nearest coin, and refuses a deal too big for the till rather than quietly short-changing you.

            **Convert in a program:**

            ```
            int damage = Convert.ToInt32(17.6);
            int fromText = Convert.ToInt32("42");
            int flag = Convert.ToInt32(true);
            Console.WriteLine($"{damage} {fromText} {flag}");
            ```

            ```text
            18 42 1
            ```

            **Piece by piece:**

            - `Convert.` comes first, the way `Math.` does: the methods belong to Convert.
            - `ToInt32` means "to an int". The methods use the types' full names from lesson 1.11.1, not C#'s short ones.
            - In the brackets goes the value to convert: here a double, a string and a bool, each into an int.

            **The names:** ToInt32 for int, ToInt64 for long, ToInt16 for short, ToByte for byte, ToDouble for double, ToSingle for float, ToDecimal for decimal, ToBoolean for bool and ToChar for char.

            **How Convert differs from a cast:**

            1. It rounds to the nearest whole number. A value exactly halfway goes to the even neighbour, the same banker's rounding as Math.Round (lesson 1.10.8): `Convert.ToInt32(2.5)` is 2, and `Convert.ToInt32(3.5)` is 4.
            2. It checks the range. `Convert.ToByte(300)` stops the program with an OverflowException, instead of wrapping round to 44.
            3. It handles bools. `Convert.ToInt32(true)` is 1 and `Convert.ToInt32(false)` is 0. `Convert.ToBoolean(0)` is false, and any other number is true.

            **How Convert differs from Parse.** `Convert.ToInt32("42")` reads text the same way int.Parse does, and stops with the same FormatException for text it can't read. There's no TryConvert, so for text a person typed, TryParse is still the tool.

            **Other bases.** Convert reads whole numbers written in binary, in hexadecimal (lesson 1.10.9), or in octal, which counts in eights. Give the base as a second argument, 2, 8, 10 or 16: `Convert.ToInt32("ff", 16)` is 255 and `Convert.ToInt32("1101", 2)` is 13.

            **Which tool when:**

            - A number into a smaller number type, cutting off the fraction or wrapping on purpose: a cast.
            - Text a person typed: TryParse.
            - Text that must be right: Parse.
            - The nearest whole number with a range check, bools to and from numbers, and other bases: Convert.

            **Common mistakes:**

            - Expecting a cast's answer: `Convert.ToInt32(9.7)` is 10, not 9.
            - Expecting halves to go up: `Convert.ToInt32(0.5)` is 0. When halves must go up, round with MidpointRounding.AwayFromZero first, then cast.
            - Text with a point: `Convert.ToInt32("12.5")` stops with a FormatException, as int.Parse would. `Convert.ToDouble("12.5")` reads it.
            - Text that isn't true or false: `Convert.ToBoolean("yes")` and even `Convert.ToBoolean("1")` stop with a FormatException. Convert text to an int first, then the int to a bool.
            - A pair Convert has no rule for, such as `Convert.ToChar(true)`, stops with an InvalidCastException.
            """,
        UnderTheHood = """
            Convert works like Math: a named group of methods that you use through its name. Each method comes in a version for every starting type. Convert.ToInt32 alone has versions that take a double, a decimal, a string, a bool, a char, a long and more, and the compiler picks the one that matches your argument. Lesson 1.13.2 shows how to write several methods with one name yourself.

            The double version of ToInt32 checks the value is in range, rounds it to the nearest whole number with banker's rounding, and gives back the int. Out of range, it throws an OverflowException.

            The string version calls int.Parse, which is why its errors are exactly Parse's errors. The one difference is null: Convert.ToInt32 gives back 0 for null, where int.Parse stops the program.

            Convert.ToBoolean of a number just checks whether it's 0, and Convert.ToInt32 of a bool picks 1 or 0. C# keeps bools and numbers apart on purpose, which is why `(int)true` is an error: Convert is the deliberate way across.

            Writing a number in another base is the opposite job, and lesson 1.11.9 shows it, along with other ways of turning numbers into text.
            """,
        Examples =
        [
            new WorkedExample(
                "Cast or Convert?",
                """
                double[] rolls = [17.6, 17.4, 2.5, 3.5];
                foreach (double roll in rolls)
                {
                    Console.WriteLine($"{roll}: cast {(int)roll}, Convert {Convert.ToInt32(roll)}");
                }
                """,
                """
                This prints:

                ```text
                17.6: cast 17, Convert 18
                17.4: cast 17, Convert 17
                2.5: cast 2, Convert 2
                3.5: cast 3, Convert 4
                ```

                The cast always cuts the fraction off. Convert rounds to the nearest, and sends a value exactly halfway to the even neighbour: 2.5 goes down to 2, and 3.5 goes up to 4.

                **Try this:** add 4.5 to the array. Which even neighbour does Convert pick?
                """),
            new WorkedExample(
                "Bools and numbers",
                """
                bool hardMode = true;
                bool ironMode = false;
                int hardFlag = Convert.ToInt32(hardMode);
                int ironFlag = Convert.ToInt32(ironMode);
                Console.WriteLine($"Save line: hard={hardFlag} iron={ironFlag}");
                Console.WriteLine(Convert.ToBoolean(hardFlag));
                Console.WriteLine(Convert.ToBoolean(0));
                """,
                """
                This prints `Save line: hard=1 iron=0`, then `True` and `False`.

                Convert.ToInt32 turns true into 1 and false into 0, which is how many save files store switches. Convert.ToBoolean goes back the other way: 0 is false, and anything else is true.

                **Try this:** print `Convert.ToBoolean(-5)`. It isn't 0, so it's True.
                """),
            new WorkedExample(
                "Reading other bases",
                """
                int fromHex = Convert.ToInt32("ff", 16);
                int fromBinary = Convert.ToInt32("1101", 2);
                int fromTen = Convert.ToInt32("42", 10);
                Console.WriteLine($"{fromHex} {fromBinary} {fromTen}");
                """,
                """
                This prints `255 13 42`.

                The second argument is the base: how many digits the text counts with. ff in sixteens is 15 × 16 + 15, which is 255. 1101 in twos is 8 + 4 + 0 + 1, which is 13. Base 10 is the ordinary way, the same as int.Parse.

                **Try this:** read `"777"` in base 8. It's 7 × 64 + 7 × 8 + 7, which is 511.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Convert.ToInt32(6.5));
                """,
                "What does this print?",
                ["6", "7", "6.5", "Nothing: it's an error"],
                0,
                "6.5 is exactly halfway, and Convert sends halves to the even neighbour, like Math.Round: 6."),
            new PredictQuestion(
                """
                Console.WriteLine(Convert.ToInt32(6.7) + (int)6.7);
                """,
                "What does this print?",
                ["13", "12", "14", "13.4"],
                0,
                "Convert rounds 6.7 to 7, and the cast cuts it to 6. 7 + 6 is 13."),
            new PredictQuestion(
                """
                Console.WriteLine(Convert.ToBoolean(5));
                """,
                "What does this print?",
                ["True", "False", "5", "Nothing: a number can't become a bool"],
                0,
                "Convert.ToBoolean of a number is false only for 0. Anything else is true."),
            new PredictQuestion(
                """
                byte level = Convert.ToByte(300);
                Console.WriteLine(level);
                """,
                "What happens when it runs?",
                ["It stops with an OverflowException", "It prints 44", "It prints 255", "Error CS0221"],
                0,
                "Convert checks the range. 300 doesn't fit in a byte, so it refuses, where a cast would wrap round to 44."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Round the heal",
                Prompt = """
                    A potion heals 12.7 hit points, as a double. Write a program that uses Convert.ToInt32 to round it to whole hit points, and prints:

                    ```text
                    Healed: 13
                    ```
                    """,
                ExpectedOutput = "Healed: 13",
                MustContain = ["Convert.ToInt32("],
                MustNotContain = ["13"],
                Hint = "int healed = Convert.ToInt32(heal); rounds to the nearest whole number.",
                Solution = """
                    double heal = 12.7;
                    int healed = Convert.ToInt32(heal);
                    Console.WriteLine($"Healed: {healed}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Switches for a save line",
                Prompt = """
                    Write a program with two bools, tutorialDone holding true and ironMode holding false. Turn each into 1 or 0 with Convert.ToInt32, and print them as a save line:

                    ```text
                    tutorial=1;iron=0
                    ```
                    """,
                ExpectedOutput = "tutorial=1;iron=0",
                MustContain = ["Convert.ToInt32("],
                MustNotContain = ["=1", "=0"],
                Hint = "int tutorial = Convert.ToInt32(tutorialDone); and the same for ironMode. Then put both in one $\"...\".",
                Solution = """
                    bool tutorialDone = true;
                    bool ironMode = false;
                    int tutorial = Convert.ToInt32(tutorialDone);
                    int iron = Convert.ToInt32(ironMode);
                    Console.WriteLine($"tutorial={tutorial};iron={iron}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e3",
                Tier = ExerciseTier.Core,
                Title = "The treasure room",
                Prompt = """
                    An old map marks the treasure room with the hex code `1F`. Read it with Convert.ToInt32 and base 16, and print:

                    ```text
                    Room 31
                    ```
                    """,
                ExpectedOutput = "Room 31",
                MustContain = ["Convert.ToInt32(", "16)"],
                MustNotContain = ["31"],
                Hint = "Convert.ToInt32(\"1F\", 16): the second argument is the base.",
                Solution = """
                    int room = Convert.ToInt32("1F", 16);
                    Console.WriteLine($"Room {room}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Nearest, not cut",
                Prompt = """
                    The hero has 89.6 XP, and the screen should show the nearest whole number. This program prints `XP: 89`, because a cast cuts the fraction off. Use Convert instead of the cast, so it prints:

                    ```text
                    XP: 90
                    ```
                    """,
                StarterCode = """
                    double xp = 89.6;
                    int shown = (int)xp;
                    Console.WriteLine($"XP: {shown}");
                    """,
                ExpectedOutput = "XP: 90",
                MustContain = ["Convert.ToInt32("],
                MustNotContain = ["(int)"],
                Hint = "Replace (int)xp with Convert.ToInt32(xp).",
                Solution = """
                    double xp = 89.6;
                    int shown = Convert.ToInt32(xp);
                    Console.WriteLine($"XP: {shown}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three conversions",
                Prompt = """
                    Without looking back, write a program that uses Convert to turn the double 4.5 into an int, the text `250` into an int, and the int 0 into a bool, printing each on its own line:

                    ```text
                    4
                    250
                    False
                    ```

                    Work out the first one before you run it.
                    """,
                ExpectedOutput = "4\n250\nFalse",
                MustContain = ["Convert.ToInt32(", "Convert.ToBoolean("],
                MustNotContain = ["(int)", "int.Parse("],
                Hint = "4.5 is exactly halfway, so Convert picks the even neighbour.",
                Solution = """
                    double half = 4.5;
                    string typed = "250";
                    int none = 0;
                    Console.WriteLine(Convert.ToInt32(half));
                    Console.WriteLine(Convert.ToInt32(typed));
                    Console.WriteLine(Convert.ToBoolean(none));
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Too bright",
                Prompt = """
                    A light spell made a colour's red part 300, but a byte only goes up to 255, so this program stops with an OverflowException. Keep the Convert.ToByte, but cap the brightness at 255 with Math.Min first, so it prints:

                    ```text
                    Red: 255
                    ```
                    """,
                StarterCode = """
                    int brightness = 300;
                    byte red = Convert.ToByte(brightness);
                    Console.WriteLine($"Red: {red}");
                    """,
                ExpectedOutput = "Red: 255",
                MustContain = ["Convert.ToByte(", "Math.Min("],
                Hint = "Math.Min(brightness, 255) gives the smaller of the two, which always fits in a byte.",
                Solution = """
                    int brightness = 300;
                    byte red = Convert.ToByte(Math.Min(brightness, 255));
                    Console.WriteLine($"Red: {red}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Binary runes",
                Prompt = """
                    A rune door shows its codes in binary. Put the codes `101`, `1110` and `11111` in a string array, read each with Convert.ToInt32 and base 2, and print:

                    ```text
                    101 is 5
                    1110 is 14
                    11111 is 31
                    ```
                    """,
                ExpectedOutput = "101 is 5\n1110 is 14\n11111 is 31",
                MustContain = ["Convert.ToInt32(", ", 2)"],
                MustNotContain = ["is 5", "is 14", "is 31"],
                Hint = "A foreach over the codes, printing each code and Convert.ToInt32(code, 2).",
                Solution = """
                    string[] codes = ["101", "1110", "11111"];
                    foreach (string code in codes)
                    {
                        Console.WriteLine($"{code} is {Convert.ToInt32(code, 2)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A save line, there and back",
                Prompt = """
                    Write a hero's state as a save line, then load it back. The hero has hard mode on (a bool), is level 12 (an int) and has 250.75 gold (a double). Save hard mode as 1 or 0 and the gold rounded to the nearest whole coin, both with Convert, joined with semicolons. Then split the line and load each part back with Convert:

                    ```text
                    Saved: 1;12;251
                    Loaded: hard mode True, level 12, gold 251
                    ```
                    """,
                ExpectedOutput = "Saved: 1;12;251\nLoaded: hard mode True, level 12, gold 251",
                MustContain = ["Convert.ToBoolean(", "Split("],
                MustNotContain = ["251", "1;12"],
                Hint = "Convert.ToBoolean(\"1\") stops with a FormatException: it only reads true and false. Convert the text to an int first, then the int to a bool.",
                Solution = """
                    bool hardMode = true;
                    int level = 12;
                    double gold = 250.75;

                    string saveLine = $"{Convert.ToInt32(hardMode)};{level};{Convert.ToInt32(gold)}";
                    Console.WriteLine($"Saved: {saveLine}");

                    string[] parts = saveLine.Split(';');
                    bool loadedHardMode = Convert.ToBoolean(Convert.ToInt32(parts[0]));
                    int loadedLevel = Convert.ToInt32(parts[1]);
                    int loadedGold = Convert.ToInt32(parts[2]);
                    Console.WriteLine($"Loaded: hard mode {loadedHardMode}, level {loadedLevel}, gold {loadedGold}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.6.d1",
                Prompt = "A save file stores a switch as `1`. This program stops with a FormatException, because Convert.ToBoolean only reads the words true and false from text. Fix it so it prints `Tutorial done: True`.",
                BrokenCode = """
                    string saved = "1";
                    bool tutorialDone = Convert.ToBoolean(saved);
                    Console.WriteLine($"Tutorial done: {tutorialDone}");
                    """,
                ExpectedOutput = "Tutorial done: True",
                Hint = "Convert.ToBoolean of a number works: 0 is false and anything else true. Turn the text into an int first.",
                Solution = """
                    string saved = "1";
                    bool tutorialDone = Convert.ToBoolean(Convert.ToInt32(saved));
                    Console.WriteLine($"Tutorial done: {tutorialDone}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.6.d2",
                Prompt = "The shopkeeper rounds halves up, the way people expect, so a share of 2.5 coins should be 3. This program runs, but prints `Coins: 2`. Fix it so it prints `Coins: 3`.",
                BrokenCode = """
                    double share = 2.5;
                    int coins = Convert.ToInt32(share);
                    Console.WriteLine($"Coins: {coins}");
                    """,
                ExpectedOutput = "Coins: 3",
                Hint = "Convert sends halves to the even neighbour. Round with Math.Round and MidpointRounding.AwayFromZero, then cast the answer to an int.",
                Solution = """
                    double share = 2.5;
                    int coins = (int)Math.Round(share, MidpointRounding.AwayFromZero);
                    Console.WriteLine($"Coins: {coins}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Convert.ToInt32(9.7) give?",
                null,
                ["10", "9", "9.7", "Nothing: it's an error"],
                0,
                "Convert rounds to the nearest whole number. A cast would cut it to 9."),
            new QuizQuestion(
                "What does Convert.ToByte(300) do?",
                null,
                ["Stops the program with an OverflowException", "Gives 44", "Gives 255", "Gives 300"],
                0,
                "Convert checks the range and refuses a value that doesn't fit. A cast would wrap round to 44."),
            new QuizQuestion(
                "Convert.ToInt64 turns a value into which C# type?",
                null,
                ["long", "int", "short", "double"],
                0,
                "Convert uses the full names: Int64 is a 64-bit whole number, which C# calls long."),
            new QuizQuestion(
                "What is Convert.ToInt32(true)?",
                null,
                ["1", "0", "True", "Nothing: a bool isn't a number, so it's an error"],
                0,
                "Convert turns true into 1 and false into 0. A cast can't do that."),
            new QuizQuestion(
                "The player types a number of arrows. Which is the best tool to read it?",
                null,
                ["int.TryParse", "Convert.ToInt32", "A cast", "int.Parse"],
                0,
                "People mistype, and Convert and Parse would stop the program. TryParse answers false instead."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.6.c1", "How does Convert.ToInt32(17.6) differ from (int)17.6?", "Convert rounds to the nearest whole number, giving 18. The cast cuts the fraction off, giving 17."),
            new RecapCard("1.11.6.c2", "What does Convert do with a number too big for the type?", "Stops the program with an OverflowException, instead of wrapping round like a cast."),
            new RecapCard("1.11.6.c3", "How do you turn a bool into 1 or 0?", "Convert.ToInt32(flag). Convert.ToBoolean(number) goes back: 0 is false, anything else true."),
            new RecapCard("1.11.6.c4", "How do you read the hex text ff as a number?", "Convert.ToInt32(\"ff\", 16), which gives 255. The second argument is the base: 2, 8, 10 or 16."),
        ],
    };

    private static LessonContent CharAndUnicode() => new()
    {
        LessonId = "1.11.7",
        Concept = """
            Lesson 1.9.1 said the computer stores every character as a number: A is 65, a is 97, and a space is 32. Those numbers aren't made up by C#. They come from **Unicode**: the standard that gives every character, in every language, its own number. A is 65 on every phone and every computer, in every program.

            That shared numbering is why a hero called Zoë, or a rune like ᚱ, shows up the same on every device. It also lets you do sums with characters: move a letter along the alphabet for a cipher, or turn a digit the player typed into its value.

            Think of an enormous library catalogue, with a numbered card for every character ever written: Latin letters, Greek, Arabic, Chinese, runes, even emoji. A piece of text doesn't keep the shapes of its letters, only their card numbers, and the screen looks the shapes up when it shows them.

            **Seeing the numbers:**

            ```
            char letter = 'A';
            int code = letter;
            Console.WriteLine(code);
            Console.WriteLine((char)66);
            ```

            ```text
            65
            B
            ```

            - A char converts to an int by itself (lesson 1.11.3), and the int is the character's Unicode number.
            - An int doesn't convert to a char by itself, so `(char)66` is a cast (lesson 1.11.4). It gives the character with that number: B.

            A character's Unicode number is its **code point**. It's usually written as U+ and four or more hex digits: A is U+0041, which is 65, and ë is U+00EB, which is 235.

            **Writing a character by its number.** In a string or a char, `\u` and four hex digits stand for the character with that code point: `'\u00EB'` is ë, and `"Zo\u00EB"` is Zoë. It's another escape sequence, like `\n` (lesson 1.9.9), and it's handy for characters that are hard to type.

            **Characters come in order.** a to z are 97 to 122, A to Z are 65 to 90, and the digits 0 to 9 are 48 to 57, each in order. So sums work:

            - `'c' - 'a'` is 2. Subtracting chars subtracts their numbers, and the answer is an int.
            - `'7' - '0'` is 7. A digit's distance from '0' is its value.
            - `(char)('a' + 3)` is d. Add to the number, then cast back to a char.

            **ASCII.** The first 128 code points, 0 to 127, are the same as an older standard called **ASCII**: the English letters, the digits, common punctuation, and a few invisible characters such as the line break. A character with a code point above 127, such as ë or Ω, is one ASCII never had.

            **Beyond one char.** A char holds a number from 0 to 65,535. Unicode has room for more than a million code points, and the ones past 65,535, including most emoji, don't fit in one char. C# stores each of them as two chars: a **surrogate pair**. So `"🐉".Length` is 2, even though you see one dragon. Length counts chars, not the characters you see.

            **The rules:**

            1. Every char is a Unicode number from 0 to 65,535. Store a char in an int to see its number.
            2. `(char)number` gives the character with that number.
            3. a to z, A to Z and 0 to 9 each come in order, so you can do sums with them.
            4. A sum with a char in it gives an int. Cast it back when you want a char.
            5. `\u` and four hex digits write a character by its code point.

            **Common mistakes:**

            - A sum stored in a char: `char next = letter + 1;` is **CS0266**, `Cannot implicitly convert type 'int' to 'char'`. Write `char next = (char)(letter + 1);`.
            - A digit char used as its value: `'7' + 1` is 56, because '7' is stored as 55. `'7' - '0' + 1` is 8.
            - The cast in the wrong place: `(char)letter + 1` casts letter, then adds 1, so the answer is an int again. Bracket the sum: `(char)(letter + 1)`.
            - Cutting a string between the two chars of a surrogate pair, such as with Substring, leaves half a character that can't be shown properly.
            """,
        UnderTheHood = """
            Unicode began in 1991 with room for 65,536 characters, and big systems of the time, such as Windows and Java, were built on 16-bit characters. C# followed them: a char is 16 bits. Unicode later grew to more than a million code points, but by then 16-bit characters were everywhere.

            So a C# string keeps its text in UTF-16: one char for each code point up to 65,535, and two for the rest. The first of a pair is a high surrogate, from U+D800 to U+DBFF, and the second a low surrogate, from U+DC00 to U+DFFF. Those code points are set aside for nothing else, so a pair can never be mistaken for two real characters. The dragon, U+1F409, is stored as U+D83D followed by U+DC09.

            Some things you see as one character are several code points. A letter with an accent can be typed as the plain letter followed by a separate accent mark, and some emoji are built from several. For text you write in your own code this rarely matters, but text typed by players can surprise you.

            Inside a program, text is chars. Lesson 1.11.8 shows how it's stored outside one, in a file or on its way to another device, where each character becomes bytes.
            """,
        Words =
        [
            new GlossaryWord("code point", "A character's number in Unicode, often written with U+ in hex, such as U+0041 for A."),
            new GlossaryWord("ASCII", "An older standard that numbers 128 characters: English letters, digits and punctuation. Unicode's first 128 code points match it."),
            new GlossaryWord("surrogate pair", "Two chars that together store one character whose code point is too big for a single char, such as most emoji."),
        ],
        Examples =
        [
            new WorkedExample(
                "Codes and characters",
                """
                string name = "Zoë";
                foreach (char c in name)
                {
                    int code = c;
                    Console.WriteLine($"{c} is {code}");
                }
                """,
                """
                This prints:

                ```text
                Z is 90
                o is 111
                ë is 235
                ```

                Each char is stored in an int, which shows its code point. Z and o are under 128, so they're ASCII characters. ë is 235, past the end of ASCII, but it's in Unicode like every other character.

                **Try this:** change the name to your own, or to one in another alphabet, such as Ωmega.
                """),
            new WorkedExample(
                "Moving along the alphabet",
                """
                char letter = 'a';
                for (int i = 0; i < 5; i++)
                {
                    Console.Write((char)(letter + i));
                }
                Console.WriteLine();
                Console.WriteLine('e' - 'a');
                Console.WriteLine('7' - '0');
                """,
                """
                This prints `abcde`, then `4`, then `7`.

                - `letter + i` is an int: 97, then 98, and so on. The cast turns each back into a char, so Write prints a letter, not a number.
                - `'e' - 'a'` is 101 - 97: 4 places along the alphabet.
                - `'7' - '0'` is 55 - 48: the digit's value, 7.

                **Try this:** start letter at `'A'`, and loop 26 times for the whole alphabet in capitals.
                """),
            new WorkedExample(
                "Characters by number",
                """
                char swords = '\u2694';
                string name = "Zo\u00EB";
                Console.WriteLine(swords);
                Console.WriteLine(name);
                Console.WriteLine(name.Length);
                Console.WriteLine("🐉".Length);
                """,
                """
                This prints ⚔, then `Zoë`, `3` and `2`.

                - `'\u2694'` is the character at code point U+2694: crossed swords.
                - `"Zo\u00EB"` writes the ë by its code point. The escape is six characters in the code but one char in the string, so the name's Length is 3.
                - The dragon's code point, U+1F409, is past 65,535, so it's stored as a surrogate pair: two chars.

                **Try this:** print `'\u03A9'`, the Greek capital omega.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int code = 'B';
                Console.WriteLine(code + 1);
                """,
                "What does this print?",
                ["67", "C", "B1", "Nothing: it's an error"],
                0,
                "B is 66, and code is an int, so code + 1 is the int 67. A cast would be needed to get a letter."),
            new PredictQuestion(
                """
                Console.WriteLine((char)('A' + 2));
                """,
                "What does this print?",
                ["C", "67", "A2", "B"],
                0,
                "'A' + 2 is 67, and the cast turns 67 back into a char: C."),
            new PredictQuestion(
                """
                Console.WriteLine('9' - '0');
                """,
                "What does this print?",
                ["9", "57", "'9'", "Nothing: chars can't be subtracted"],
                0,
                "'9' is 57 and '0' is 48. The digits are in order, so the difference is the digit's value: 9."),
            new PredictQuestion(
                """
                Console.WriteLine("🐉".Length);
                """,
                "What does this print?",
                ["2", "1", "4", "0"],
                0,
                "The dragon's code point is past 65,535, so it takes two chars, a surrogate pair. Length counts chars."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A rune's number",
                Prompt = """
                    Write a program that stores the char `R` in an int, and prints the char and its code point:

                    ```text
                    R is 82
                    ```
                    """,
                ExpectedOutput = "R is 82",
                MustContain = ["'R'"],
                MustNotContain = ["82"],
                Hint = "char rune = 'R'; int code = rune; then print both in one $\"...\".",
                Solution = """
                    char rune = 'R';
                    int code = rune;
                    Console.WriteLine($"{rune} is {code}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Numbers on the cave wall",
                Prompt = """
                    The cave wall shows the numbers 69, 77 and 66. Put them in an int array, cast each to a char, and print them together on one line:

                    ```text
                    EMB
                    ```
                    """,
                ExpectedOutput = "EMB",
                MustContain = ["(char)"],
                MustNotContain = ["EMB", "'E'"],
                Hint = "A foreach over the array, with Console.Write((char)code) inside. A WriteLine after the loop ends the line.",
                Solution = """
                    int[] codes = [69, 77, 66];
                    foreach (int code in codes)
                    {
                        Console.Write((char)code);
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.11.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A key to a number",
                Prompt = """
                    The player pressed the key `7`, and you have it as a char. Turn it into the number 7 with a sum, add 3 potions from the hero's bag, and print:

                    ```text
                    Potions: 10
                    ```
                    """,
                ExpectedOutput = "Potions: 10",
                MustContain = ["- '0'"],
                MustNotContain = ["int.Parse", "10"],
                Hint = "char key = '7'; then key - '0' is the digit's value, 7.",
                Solution = """
                    char key = '7';
                    int count = key - '0';
                    Console.WriteLine($"Potions: {count + 3}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.7.e4",
                Tier = ExerciseTier.Core,
                Title = "One grade up",
                Prompt = """
                    This program won't run: the compiler reports **CS0266**, `Cannot implicitly convert type 'int' to 'char'`. A grade one better than B is A, one place back in the alphabet. Fix it so it prints:

                    ```text
                    Next grade up: A
                    ```
                    """,
                StarterCode = """
                    char grade = 'B';
                    char better = grade - 1;
                    Console.WriteLine($"Next grade up: {better}");
                    """,
                ExpectedOutput = "Next grade up: A",
                MustContain = ["(char)("],
                Hint = "grade - 1 is an int. Bracket the sum and cast it: (char)(grade - 1).",
                Solution = """
                    char grade = 'B';
                    char better = (char)(grade - 1);
                    Console.WriteLine($"Next grade up: {better}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: A to J",
                Prompt = """
                    Without looking back, write a for loop that prints the letters A to J on one line, by adding the counter to `'A'` and casting the answer to a char:

                    ```text
                    ABCDEFGHIJ
                    ```
                    """,
                ExpectedOutput = "ABCDEFGHIJ",
                MustContain = ["(char)"],
                MustNotContain = ["ABC", "'B'"],
                Hint = "Loop i from 0 to 9, and Console.Write((char)('A' + i)). End with a WriteLine.",
                Solution = """
                    for (int i = 0; i < 10; i++)
                    {
                        Console.Write((char)('A' + i));
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.11.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The puzzle door",
                Prompt = """
                    A puzzle door asks for the place of each letter of `DOOR` in the alphabet, where A is 1. Work each one out with a sum, and print them on one line with spaces between:

                    ```text
                    4 15 15 18
                    ```
                    """,
                ExpectedOutput = "4 15 15 18",
                MustContain = ["- 'A'"],
                MustNotContain = ["15"],
                Hint = "For each char in the word, letter - 'A' is 0 for A, so add 1. Write each with a space after it; a space at the end of the line doesn't count.",
                Solution = """
                    string word = "DOOR";
                    foreach (char letter in word)
                    {
                        int place = letter - 'A' + 1;
                        Console.Write($"{place} ");
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.11.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A name by its numbers",
                Prompt = """
                    Write the name Zoë in a string, using a `\u` escape for the ë, whose code point is U+00EB. Print the name, then its Length:

                    ```text
                    Zoë
                    3
                    ```
                    """,
                ExpectedOutput = "Zoë\n3",
                MustContain = ["\\u00"],
                MustNotContain = ["ë"],
                Hint = "\\u and the four hex digits go inside the quotes, in place of the letter: \"Zo\\u00EB\".",
                Solution = """
                    string name = "Zo\u00EB";
                    Console.WriteLine(name);
                    Console.WriteLine(name.Length);
                    """,
            },
            new Exercise
            {
                Id = "1.11.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The scouts' cipher",
                Prompt = """
                    Scouts send messages in a shift cipher: every capital letter moves 3 places along the alphabet, wrapping round from Z back to A, and everything else stays as it is. Write a method called Encode, with a message and a shift as parameters, that returns the coded message. Print the codes for `ATTACK AT DAWN` and `XYZ`:

                    ```text
                    DWWDFN DW GDZQ
                    ABC
                    ```
                    """,
                ExpectedOutput = "DWWDFN DW GDZQ\nABC",
                MustContain = ["(char)", "% 26"],
                MustNotContain = ["DWWDFN"],
                Hint = "For a capital letter, letter - 'A' is its place from 0 to 25. Add the shift, take % 26 to wrap round, then add it back on to 'A' and cast to a char.",
                Solution = """
                    Console.WriteLine(Encode("ATTACK AT DAWN", 3));
                    Console.WriteLine(Encode("XYZ", 3));

                    string Encode(string message, int shift)
                    {
                        string coded = "";
                        foreach (char letter in message)
                        {
                            if (char.IsUpper(letter))
                            {
                                int place = letter - 'A';
                                int moved = (place + shift) % 26;
                                coded += (char)('A' + moved);
                            }
                            else
                            {
                                coded += letter;
                            }
                        }
                        return coded;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.7.d1",
                Prompt = "The player pressed `4` for the number of arrows, and gets 2 more. This program prints `Arrows: 54`. Fix it so it prints `Arrows: 6`.",
                BrokenCode = """
                    char key = '4';
                    int arrows = key + 2;
                    Console.WriteLine($"Arrows: {arrows}");
                    """,
                ExpectedOutput = "Arrows: 6",
                Hint = "'4' is stored as 52, its code point, not as 4. Subtract '0' to get the digit's value.",
                Solution = """
                    char key = '4';
                    int arrows = key - '0' + 2;
                    Console.WriteLine($"Arrows: {arrows}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.7.d2",
                Prompt = "This program should print the letter after m, which is `n`. It prints `110`. Fix it.",
                BrokenCode = """
                    char letter = 'm';
                    Console.WriteLine((char)letter + 1);
                    """,
                ExpectedOutput = "n",
                Hint = "The cast applies to letter alone, and then the + 1 makes an int again. Bracket the sum, and cast that.",
                Solution = """
                    char letter = 'm';
                    Console.WriteLine((char)(letter + 1));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is Unicode?",
                null,
                ["The standard that gives every character, in every language, its own number", "A C# type for text", "A way of making text bold", "The font a phone uses"],
                0,
                "A is 65 and ë is 235 everywhere, because they're Unicode code points."),
            new QuizQuestion(
                "What does (char)65 give?",
                null,
                ["'A'", "65", "'6'", "Nothing: it's an error"],
                0,
                "The cast gives the character whose code point is 65: A."),
            new QuizQuestion(
                "Why is \"🐉\".Length 2?",
                null,
                ["Its code point is past 65,535, so it's stored as two chars, a surrogate pair", "Emoji always count double", "Length counts bytes", "The quotes are counted"],
                0,
                "A char only holds numbers up to 65,535. Bigger code points take two chars, and Length counts chars."),
            new QuizQuestion(
                "What is 'd' - 'a'?",
                null,
                ["3", "'c'", "100", "Nothing: it's an error"],
                0,
                "The letters are in order, so subtracting gives how many places apart they are, as an int: 3."),
            new QuizQuestion(
                "Why is char next = letter + 1; an error?",
                null,
                ["letter + 1 is an int, and an int needs a cast to become a char", "You can't add to a char", "char needs a capital C", "letter must be a string"],
                0,
                "It's CS0266. Write (char)(letter + 1)."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.7.c1", "What number is a char?", "Its Unicode code point: 'A' is 65 and 'a' is 97. Store a char in an int to see it."),
            new RecapCard("1.11.7.c2", "How do you turn a number into a char?", "Cast it: (char)66 is 'B'. For a sum, bracket it first: (char)(letter + 1)."),
            new RecapCard("1.11.7.c3", "How do you turn the digit char '7' into the number 7?", "Subtract '0': '7' - '0' is 7, because the digits are in order."),
            new RecapCard("1.11.7.c4", "Why can a string's Length be more than the characters you see?", "Code points past 65,535, such as most emoji, are stored as two chars, a surrogate pair, and Length counts chars."),
        ],
    };

    private static LessonContent TextEncodingAndUtf8() => new()
    {
        LessonId = "1.11.8",
        Concept = """
            Inside a program, text is chars: 16-bit numbers. But a save file, or anything sent from one device to another, is stored as bytes: numbers from 0 to 255. An **encoding** is a way of storing characters as bytes, so text can be saved and read back. The one to use is **UTF-8**, the most common encoding: it uses 1 to 4 bytes per character, and can store every Unicode character.

            When Emberfall saves the name a player chose for their hero, the save file holds bytes. Read them back with the right encoding and the name comes back exactly. Read them with the wrong one and it comes back garbled, even though not a single byte changed.

            Think of a scout and her captain sharing a cipher book. She writes her report in code, and he reads it with his copy of the book. If he picks up the wrong book, the report comes out as nonsense, though not a mark was lost. The bytes are the coded report, and the encoding is the book.

            **Text to bytes and back:**

            ```
            var utf8 = System.Text.Encoding.UTF8;
            byte[] bytes = utf8.GetBytes("Zoë");
            Console.WriteLine(bytes.Length);
            Console.WriteLine(utf8.GetString(bytes));
            ```

            ```text
            4
            Zoë
            ```

            **Piece by piece:**

            - `System.Text.Encoding.UTF8` is the UTF-8 encoding. Encoding belongs to the same group as StringBuilder, System.Text, so it needs that name in front of it, and var saves writing it twice.
            - `GetBytes` turns a string into an array of bytes. Z and o take one byte each, and ë takes two: 4 bytes in all.
            - `GetString` turns bytes back into a string.

            **How many bytes each character takes in UTF-8:**

            - 1 byte for the 128 ASCII characters (lesson 1.11.7): English letters, digits and common punctuation.
            - 2 bytes for most other European letters, and for Greek and Cyrillic: é, ë, Ω, Ж.
            - 3 bytes for most other characters in use, such as Chinese characters and the euro sign, €.
            - 4 bytes for code points past 65,535, such as most emoji.

            **Three different lengths.** "Zoë" is 3 chars but 4 bytes in UTF-8. "🐉" is 2 chars and 4 bytes, but one picture on the screen. `utf8.GetByteCount(text)` counts the bytes without making them. When something has a limit in bytes, such as a slot in a save file, count bytes, not chars.

            **Other encodings.** `System.Text.Encoding.ASCII` only knows the 128 ASCII characters, and stores a ? for anything else. `System.Text.Encoding.Latin1` uses exactly one byte per character, but only has 256 characters. `System.Text.Encoding.Unicode` is UTF-16, the way strings are kept inside a program, with 2 bytes for each char.

            **The wrong book.** Bytes written as UTF-8 and read back as Latin1 turn Zoë into ZoÃ«. That's **mojibake**: garbled text from reading bytes with a different encoding from the one that wrote them. There's no error, just the wrong letters.

            **The rules:**

            1. Text outside a program is bytes. An encoding turns chars into bytes and back.
            2. Use UTF-8 unless something asks for another encoding.
            3. Read bytes back with the same encoding that wrote them.
            4. Length counts chars. GetByteCount counts bytes.

            **Common mistakes:**

            - Leaving off `System.Text.`: `Encoding.UTF8` is **CS0103**, `The name 'Encoding' does not exist in the current context`. Lesson 1.18.5 shows how to write just Encoding.
            - Mojibake, from reading bytes with a different encoding from the one that wrote them.
            - Question marks in place of letters, from writing text with ASCII, which has no ë.
            - Checking a limit in bytes with Length, which counts chars.
            """,
        UnderTheHood = """
            How UTF-8 packs a character: a one-byte character is a 0 followed by 7 bits, which covers code points 0 to 127, exactly ASCII. A longer character starts with a byte that says how many bytes are coming: 110 for two, 1110 for three and 11110 for four. Every byte after it starts with 10, and the bits of the code point are shared out among the rest. ë is U+00EB, 1110 1011 in binary, so it needs two bytes: 110 00011 and 10 101011, which are C3 and AB in hex, or 195 and 171.

            That's cleverer than it looks. A byte starting with 10 is never the start of a character, so a program can jump into the middle of UTF-8 and find where the next character begins. And every byte of a longer character is 128 or more, so it can never be mistaken for an ASCII one: searching UTF-8 for a comma or a line break is always safe.

            Plain English text takes exactly the same bytes in UTF-8 as in ASCII, which is a big part of why UTF-8 won: nearly every web page uses it.

            When reading meets bytes that aren't valid UTF-8, such as a file cut off in the middle of a character, it doesn't stop. It puts the replacement character, �, U+FFFD, in their place and carries on.

            Saving files is unit 4.7. The methods there write UTF-8 unless you ask for another encoding, so text your own program saves comes back exactly as it was.
            """,
        Words =
        [
            new GlossaryWord("mojibake", "Garbled text that appears when bytes are read back with a different encoding from the one that wrote them."),
        ],
        Examples =
        [
            new WorkedExample(
                "Text to bytes and back",
                """
                var utf8 = System.Text.Encoding.UTF8;
                byte[] bytes = utf8.GetBytes("Zoë");
                Console.WriteLine($"{bytes.Length} bytes");
                foreach (byte b in bytes)
                {
                    Console.Write($"{b} ");
                }
                Console.WriteLine();
                Console.WriteLine(utf8.GetString(bytes));
                """,
                """
                This prints:

                ```text
                4 bytes
                90 111 195 171
                Zoë
                ```

                Z is 90 and o is 111: ASCII characters take one byte, and the byte is their code point. ë takes two bytes, 195 and 171, which together are UTF-8's way of storing code point 235. GetString reads all four bytes and puts the three characters back together.

                **Try this:** change the name to `"Ayla"`. Every letter is ASCII, so it's 4 bytes for 4 chars.
                """),
            new WorkedExample(
                "Chars and bytes",
                """
                var utf8 = System.Text.Encoding.UTF8;
                string[] words = ["sword", "épée", "Ω", "€", "🐉"];
                foreach (string word in words)
                {
                    Console.WriteLine($"{word}: {word.Length} chars, {utf8.GetByteCount(word)} bytes");
                }
                """,
                """
                This prints:

                ```text
                sword: 5 chars, 5 bytes
                épée: 4 chars, 6 bytes
                Ω: 1 chars, 2 bytes
                €: 1 chars, 3 bytes
                🐉: 2 chars, 4 bytes
                ```

                sword is all ASCII. épée, a thin duelling sword, has two é's, at 2 bytes each. Ω is Greek, at 2 bytes, and € takes 3. The dragon is a surrogate pair inside the program, but in UTF-8 it's one code point, stored in 4 bytes.

                **Try this:** add your own name, and see how many bytes it takes.
                """),
            new WorkedExample(
                "The wrong book",
                """
                var utf8 = System.Text.Encoding.UTF8;
                var latin1 = System.Text.Encoding.Latin1;
                var ascii = System.Text.Encoding.ASCII;
                byte[] saved = utf8.GetBytes("Zoë");
                Console.WriteLine(utf8.GetString(saved));
                Console.WriteLine(latin1.GetString(saved));
                Console.WriteLine(ascii.GetString(ascii.GetBytes("Zoë")));
                """,
                """
                This prints `Zoë`, then `ZoÃ«`, then `Zo?`.

                - Read with UTF-8, the encoding that wrote them, the bytes come back as Zoë.
                - Latin1 reads one byte per character, so the two bytes of ë become two characters, Ã and «. That's mojibake, and nothing warns you.
                - ASCII has no ë at all, so writing with ASCII stores a ? in its place, and the ë is lost for good.

                **Try this:** read the saved bytes with `System.Text.Encoding.Unicode` instead. UTF-16 takes two bytes per char, so the four bytes come back as two characters that make no sense.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(System.Text.Encoding.UTF8.GetByteCount("Ayla"));
                """,
                "What does this print?",
                ["4", "8", "1", "16"],
                0,
                "Every letter of Ayla is ASCII, and UTF-8 stores each ASCII character in 1 byte."),
            new PredictQuestion(
                """
                Console.WriteLine(System.Text.Encoding.UTF8.GetByteCount("é"));
                """,
                "What does this print?",
                ["2", "1", "4", "0"],
                0,
                "é isn't ASCII. Most European letters take 2 bytes in UTF-8."),
            new PredictQuestion(
                """
                var ascii = System.Text.Encoding.ASCII;
                byte[] bytes = ascii.GetBytes("Zoë");
                Console.WriteLine(ascii.GetString(bytes));
                """,
                "What does this print?",
                ["Zo?", "Zoë", "Zoe", "Nothing: it stops with an exception"],
                0,
                "ASCII has no ë, so it stores a question mark in its place. The ë is gone before it's read back."),
            new PredictQuestion(
                """
                string dragon = "🐉";
                Console.WriteLine($"{dragon.Length} {System.Text.Encoding.UTF8.GetByteCount(dragon)}");
                """,
                "What does this print?",
                ["2 4", "1 4", "1 1", "2 2"],
                0,
                "Inside the program the dragon is two chars, a surrogate pair. In UTF-8 it's one code point past 65,535, which takes 4 bytes."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the bytes",
                Prompt = """
                    Write a program that prints how many bytes the name `Ayla` takes in UTF-8, using GetByteCount:

                    ```text
                    Ayla: 4 bytes
                    ```
                    """,
                ExpectedOutput = "Ayla: 4 bytes",
                MustContain = ["GetByteCount(", "UTF8"],
                MustNotContain = ["4 bytes"],
                Hint = "var utf8 = System.Text.Encoding.UTF8; then utf8.GetByteCount(name).",
                Solution = """
                    var utf8 = System.Text.Encoding.UTF8;
                    string name = "Ayla";
                    Console.WriteLine($"{name}: {utf8.GetByteCount(name)} bytes");
                    """,
            },
            new Exercise
            {
                Id = "1.11.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Chars or bytes?",
                Prompt = """
                    Write a program with the name `Zoë` in a string. Print its Length and the number of bytes it takes in UTF-8:

                    ```text
                    3 chars, 4 bytes
                    ```
                    """,
                ExpectedOutput = "3 chars, 4 bytes",
                MustContain = ["GetByteCount("],
                MustNotContain = ["3 chars", "4 bytes"],
                Hint = "name.Length counts chars. System.Text.Encoding.UTF8.GetByteCount(name) counts bytes.",
                Solution = """
                    var utf8 = System.Text.Encoding.UTF8;
                    string name = "Zoë";
                    Console.WriteLine($"{name.Length} chars, {utf8.GetByteCount(name)} bytes");
                    """,
            },
            new Exercise
            {
                Id = "1.11.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Bytes and back",
                Prompt = """
                    Turn the word `Ember` into UTF-8 bytes with GetBytes. Print the bytes on one line with spaces between, then turn them back into a string with GetString and print that:

                    ```text
                    69 109 98 101 114
                    Ember
                    ```

                    A space at the end of the first line doesn't count.
                    """,
                ExpectedOutput = "69 109 98 101 114\nEmber",
                MustContain = ["GetBytes(", "GetString("],
                MustNotContain = ["109"],
                Hint = "byte[] bytes = utf8.GetBytes(\"Ember\"); then a foreach that writes each byte and a space, a WriteLine, and utf8.GetString(bytes).",
                Solution = """
                    var utf8 = System.Text.Encoding.UTF8;
                    byte[] bytes = utf8.GetBytes("Ember");
                    foreach (byte b in bytes)
                    {
                        Console.Write($"{b} ");
                    }
                    Console.WriteLine();
                    Console.WriteLine(utf8.GetString(bytes));
                    """,
            },
            new Exercise
            {
                Id = "1.11.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Bytes in hex",
                Prompt = """
                    Save files are often checked by looking at their bytes in hex. Print the UTF-8 bytes of `Zoë` as hex with Convert.ToHexString, which writes two hex digits for each byte:

                    ```text
                    5A6FC3AB
                    ```
                    """,
                ExpectedOutput = "5A6FC3AB",
                MustContain = ["Convert.ToHexString(", "GetBytes("],
                MustNotContain = ["5A6F"],
                Hint = "Convert.ToHexString(bytes) takes the whole byte array.",
                Solution = """
                    byte[] bytes = System.Text.Encoding.UTF8.GetBytes("Zoë");
                    Console.WriteLine(Convert.ToHexString(bytes));
                    """,
            },
            new Exercise
            {
                Id = "1.11.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The missing name",
                Prompt = """
                    This program won't run: the compiler reports **CS0103**, `The name 'Encoding' does not exist in the current context`. Fix it so it prints:

                    ```text
                    Bytes: 4
                    ```
                    """,
                StarterCode = """
                    byte[] bytes = Encoding.UTF8.GetBytes("Wren");
                    Console.WriteLine($"Bytes: {bytes.Length}");
                    """,
                ExpectedOutput = "Bytes: 4",
                MustContain = ["System.Text.Encoding"],
                Hint = "Encoding belongs to System.Text, like StringBuilder, so it needs that name in front.",
                Solution = """
                    byte[] bytes = System.Text.Encoding.UTF8.GetBytes("Wren");
                    Console.WriteLine($"Bytes: {bytes.Length}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the wrong book",
                Prompt = """
                    Without looking back, write a program that turns the name `Inès` into UTF-8 bytes, then reads the bytes back twice: once with UTF-8 and once with Latin1, to see mojibake:

                    ```text
                    Inès
                    InÃ¨s
                    ```
                    """,
                ExpectedOutput = "Inès\nInÃ¨s",
                MustContain = ["GetBytes(", "Latin1"],
                MustNotContain = ["Ã"],
                Hint = "Make the bytes with System.Text.Encoding.UTF8.GetBytes, then call GetString on UTF8 and on System.Text.Encoding.Latin1.",
                Solution = """
                    var utf8 = System.Text.Encoding.UTF8;
                    var latin1 = System.Text.Encoding.Latin1;
                    byte[] saved = utf8.GetBytes("Inès");
                    Console.WriteLine(utf8.GetString(saved));
                    Console.WriteLine(latin1.GetString(saved));
                    """,
            },
            new Exercise
            {
                Id = "1.11.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The name limit",
                Prompt = """
                    A save slot holds names of at most 8 bytes in UTF-8. Keep the 8 in a const, and for each name in `Ayla`, `Ástríður` and `Bram`, print its byte count and whether it fits:

                    ```text
                    Ayla: 4 bytes, fits
                    Ástríður: 11 bytes, too long
                    Bram: 4 bytes, fits
                    ```

                    Ástríður is 8 chars, so checking Length would wrongly say it fits.
                    """,
                ExpectedOutput = "Ayla: 4 bytes, fits\nÁstríður: 11 bytes, too long\nBram: 4 bytes, fits",
                MustContain = ["GetByteCount(", "const int"],
                MustNotContain = ["11"],
                Hint = "In a foreach, keep utf8.GetByteCount(name) in an int, then an if on whether it's at most the limit.",
                Solution = """
                    const int MaxBytes = 8;
                    var utf8 = System.Text.Encoding.UTF8;
                    string[] names = ["Ayla", "Ástríður", "Bram"];
                    foreach (string name in names)
                    {
                        int bytes = utf8.GetByteCount(name);
                        if (bytes <= MaxBytes)
                        {
                            Console.WriteLine($"{name}: {bytes} bytes, fits");
                        }
                        else
                        {
                            Console.WriteLine($"{name}: {bytes} bytes, too long");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The name inspector",
                Prompt = """
                    Build a tool for checking how a hero's name will be saved. For each char of `Inès`, print the char, its code point as a number, and its UTF-8 bytes in hex. Then print the name's totals:

                    ```text
                    I: 73, bytes 49
                    n: 110, bytes 6E
                    è: 232, bytes C3A8
                    s: 115, bytes 73
                    Inès: 4 chars, 5 bytes
                    ```
                    """,
                ExpectedOutput = "I: 73, bytes 49\nn: 110, bytes 6E\nè: 232, bytes C3A8\ns: 115, bytes 73\nInès: 4 chars, 5 bytes",
                MustContain = ["Convert.ToHexString(", "GetBytes("],
                MustNotContain = ["C3A8"],
                Hint = "In a foreach over the name, store the char in an int for its code point. letter.ToString() turns the char into a string, so GetBytes can take it.",
                Solution = """
                    var utf8 = System.Text.Encoding.UTF8;
                    string name = "Inès";
                    foreach (char letter in name)
                    {
                        int code = letter;
                        byte[] bytes = utf8.GetBytes(letter.ToString());
                        Console.WriteLine($"{letter}: {code}, bytes {Convert.ToHexString(bytes)}");
                    }
                    Console.WriteLine($"{name}: {name.Length} chars, {utf8.GetByteCount(name)} bytes");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.8.d1",
                Prompt = "The game saved a hero's name as UTF-8 bytes. Loading it greets her as `Welcome back, InÃ¨s!`. Fix it so it prints `Welcome back, Inès!`.",
                BrokenCode = """
                    var utf8 = System.Text.Encoding.UTF8;
                    var latin1 = System.Text.Encoding.Latin1;
                    byte[] saved = utf8.GetBytes("Inès");
                    string loaded = latin1.GetString(saved);
                    Console.WriteLine($"Welcome back, {loaded}!");
                    """,
                ExpectedOutput = "Welcome back, Inès!",
                Hint = "Mojibake means the bytes were read with a different encoding from the one that wrote them. Which one wrote them?",
                Solution = """
                    var utf8 = System.Text.Encoding.UTF8;
                    byte[] saved = utf8.GetBytes("Inès");
                    string loaded = utf8.GetString(saved);
                    Console.WriteLine($"Welcome back, {loaded}!");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.8.d2",
                Prompt = "A save slot holds at most 8 bytes of UTF-8. Ástríður takes 11, so this program should print `Name too long for the save slot.`, but it prints `Name saved.`. Fix it.",
                BrokenCode = """
                    const int MaxBytes = 8;
                    string name = "Ástríður";
                    if (name.Length <= MaxBytes)
                    {
                        Console.WriteLine("Name saved.");
                    }
                    else
                    {
                        Console.WriteLine("Name too long for the save slot.");
                    }
                    """,
                ExpectedOutput = "Name too long for the save slot.",
                Hint = "Length counts chars, and Ástríður has 8. The limit is in bytes, so count bytes with System.Text.Encoding.UTF8.GetByteCount.",
                Solution = """
                    const int MaxBytes = 8;
                    string name = "Ástríður";
                    if (System.Text.Encoding.UTF8.GetByteCount(name) <= MaxBytes)
                    {
                        Console.WriteLine("Name saved.");
                    }
                    else
                    {
                        Console.WriteLine("Name too long for the save slot.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an encoding?",
                null,
                ["A way of storing characters as bytes, and reading them back", "A secret code for passwords", "The font that text is shown in", "A type for single characters"],
                0,
                "Files and other devices only hold bytes. The encoding decides which bytes stand for which characters."),
            new QuizQuestion(
                "How many bytes does UTF-8 use for the letter A?",
                null,
                ["1", "2", "4", "8"],
                0,
                "A is ASCII, and UTF-8 stores every ASCII character in a single byte."),
            new QuizQuestion(
                "Text saved as UTF-8 is read back as Latin1. What happens?",
                null,
                ["Letters outside ASCII come back garbled, with no error", "The program stops with an exception", "Everything comes back exactly", "The text comes back empty"],
                0,
                "That's mojibake. ASCII letters take the same byte in both, so only the others go wrong."),
            new QuizQuestion(
                "Why can a name of 8 chars take more than 8 bytes in UTF-8?",
                null,
                ["Characters outside ASCII take 2 to 4 bytes each", "UTF-8 adds a byte at the end", "Every char takes 2 bytes", "It can't: chars and bytes are the same"],
                0,
                "Ástríður is 8 chars, but its á, í and ð take 2 bytes each: 11 bytes in all."),
            new QuizQuestion(
                "What does writing é with System.Text.Encoding.ASCII do?",
                null,
                ["Stores a question mark instead", "Stores 2 bytes", "Stops with an exception", "Stores e"],
                0,
                "ASCII only has 128 characters, and é isn't one of them, so it's replaced by ?."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.8.c1", "What is UTF-8?", "The most common encoding: 1 byte for each ASCII character, and 2 to 4 bytes for every other Unicode character."),
            new RecapCard("1.11.8.c2", "How do you turn a string into UTF-8 bytes and back?", "System.Text.Encoding.UTF8.GetBytes(text) gives a byte array, and GetString(bytes) turns it back into text."),
            new RecapCard("1.11.8.c3", "What causes mojibake?", "Reading bytes with a different encoding from the one that wrote them, such as UTF-8 bytes read as Latin1."),
            new RecapCard("1.11.8.c4", "Length or GetByteCount: which counts bytes?", "GetByteCount. Length counts chars, and a character outside ASCII takes more than one byte in UTF-8."),
        ],
    };

    private static LessonContent FormatStringsForNumbers() => new()
    {
        LessonId = "1.11.9",
        Concept = """
            Lesson 1.3.4 gave you F2, for two decimal places. F2 is a **format string**: text that says how to show a value. C# has a whole set of them, for commas in big numbers, percentages, leading zeros and hexadecimal.

            A treasury holding 1500000 gold is hard to read; 1,500,000 reads at a glance. A crit chance of 0.15 means more to a player as 15%. And a quest's ID reads best with a fixed number of digits, like Z04-Q012.

            Think of the stamps on a clerk's desk. Ink the same number with a different stamp and it comes out as a price, a percentage or a padded code. The number in the ledger never changes; only how it's written does.

            **Two places to use one:**

            ```
            int gold = 1500000;
            Console.WriteLine($"Gold: {gold:N0}");
            string shown = gold.ToString("N0");
            Console.WriteLine(shown.Length);
            ```

            ```text
            Gold: 1,500,000
            9
            ```

            - In `$"..."`, the format string goes after a colon, as in lesson 1.3.4.
            - Every number's ToString takes a format string too, in quotes. `gold.ToString("N0")` gives the formatted text as a string, to keep, measure or pass on. Here it's 9 characters, commas included.

            **The standard format strings.** Each is a letter, usually followed by how many decimal places or digits you want:

            - `N`: a number, with commas between the thousands. `{1234.5:N2}` is 1,234.50.
            - `F`: a fixed number of decimal places, from lesson 1.3.4. `{1234.5:F1}` is 1234.5, with no commas.
            - `P`: a percentage. It multiplies by 100 first: `{0.15:P0}` is 15%.
            - `D`: whole numbers only, padded with zeros to that many digits: `{7:D3}` is 007.
            - `X`: hexadecimal (lesson 1.10.9), whole numbers only: `{255:X}` is FF, and `{255:X4}` is 00FF.
            - `C`: money, with the currency sign of the language the program runs in. Sharpen runs programs in US English, so `{12.5:C}` is $12.50. For a game's gold, N2 and the word gold suit better.

            **Custom format strings.** For any other shape, build one from these pieces:

            - `0` is a digit that's always shown: a 0 if there's nothing there. `"000"` shows 7 as 007, and `"0.00"` shows 2.5 as 2.50.
            - `#` is a digit shown only when it means something: `"0.##"` shows 2.5 as 2.5, and 2.456 as 2.46.
            - `.` is the decimal point, and a `,` among the digits turns on thousands commas: `"#,##0"` shows 1234567 as 1,234,567.

            **With alignment.** A width from lesson 1.9.11 comes first, then the colon and the format string: `{price,9:N2}` shows the price with 2 places, right-aligned in 9 characters.

            **The rules:**

            1. A format string goes after a colon inside the braces of `$"..."`, or in quotes in ToString's brackets.
            2. N for commas, F for fixed places, P for percentages, D for leading zeros, X for hex.
            3. P multiplies by 100, so give it a fraction: 0.15, not 15.
            4. D and X are for whole numbers only.
            5. A format string only changes the text. The value is untouched.

            **Common mistakes:**

            - P on a whole percentage: `{15:P0}` is 1,500%. Keep chances as fractions, like 0.15.
            - D on a double: `{2.5:D2}` stops the program with a FormatException. D is for whole numbers.
            - Forgetting the quotes: `gold.ToString(N0)` is **CS0103**, `The name 'N0' does not exist in the current context`. A format string is text.
            - Forgetting the $: `"{gold:N0}"` prints the braces and all.
            """,
        UnderTheHood = """
            Every number type has a ToString that takes a format string. When C# builds an interpolated string, it hands the text after the colon to that same ToString, so `{gold:N0}` and `gold.ToString("N0")` always give the same text.

            The standard letters follow the language the program runs in: which character is the decimal point, which one separates thousands, which currency sign C uses, and where the % goes. In Sharpen that's always US English. The next lesson shows how N2 looks in Germany, and how to choose.

            A format string rounds the digits it shows to the nearest, and leaves the value alone, as in lesson 1.3.4. When a value might be exactly halfway, round it first with the rule you want (lesson 1.10.8), so you decide which way it goes.

            Lesson 1.11.6 read numbers in other bases with Convert. Writing them is Convert.ToString with a base: `Convert.ToString(13, 2)` is "1101", and `Convert.ToString(255, 16)` is "ff".

            Older C# code often uses `string.Format("{0:N2}", price)`, where `{0}` stands for the first value after the text. It takes the same format strings.
            """,
        Examples =
        [
            new WorkedExample(
                "The same gold, four ways",
                """
                double gold = 1234567.891;
                Console.WriteLine(gold);
                Console.WriteLine($"{gold:N2}");
                Console.WriteLine($"{gold:N0}");
                Console.WriteLine($"{gold:F1}");
                """,
                """
                This prints:

                ```text
                1234567.891
                1,234,567.89
                1,234,568
                1234567.9
                ```

                With no format string, the double shows all its digits and no commas. N2 adds commas and rounds to 2 places. N0 rounds to a whole number. F1 rounds to 1 place, without commas.

                **Try this:** add `Console.WriteLine($"{gold:#,##0.0}");`. The custom format gives the same as N1.
                """),
            new WorkedExample(
                "Percentages and padded numbers",
                """
                double critChance = 0.125;
                double dodgeChance = 0.3;
                int zone = 4;
                int quest = 12;
                Console.WriteLine($"Crit: {critChance:P1}");
                Console.WriteLine($"Dodge: {dodgeChance:P0}");
                Console.WriteLine($"Quest ID: Z{zone:D2}-Q{quest:D3}");
                """,
                """
                This prints `Crit: 12.5%`, `Dodge: 30%` and `Quest ID: Z04-Q012`.

                P multiplies by 100, so 0.125 shows as 12.5%, with the 1 decimal place P1 asks for. D2 pads 4 to two digits, 04, and D3 pads 12 to three, 012. Emberfall's quest IDs tell the truth this way: zone 4, quest 12.

                **Try this:** change quest to 7, and the ID becomes Z04-Q007.
                """),
            new WorkedExample(
                "A price list",
                """
                string[] items = ["Potion", "Iron sword", "Ember ring"];
                decimal[] prices = [4.5m, 120m, 1250.75m];
                for (int i = 0; i < items.Length; i++)
                {
                    string price = prices[i].ToString("N2");
                    Console.WriteLine($"{items[i],-12}{price,10} gold");
                }
                """,
                """
                This prints:

                ```text
                Potion            4.50 gold
                Iron sword      120.00 gold
                Ember ring    1,250.75 gold
                ```

                ToString("N2") turns each price into text with two places and commas. Then `,-12` pads the item's name to 12 characters on the left, and `,10` lines the price up on the right, so the decimal points sit in one column.

                **Try this:** skip the price variable, and write `{prices[i],10:N2}` instead. The width and the format string go together in one pair of braces.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 2500000;
                Console.WriteLine($"{gold:N0}");
                """,
                "What does this print?",
                ["2,500,000", "2500000", "2,500,000.00", "2.500.000"],
                0,
                "N adds commas between the thousands, and 0 asks for no decimal places."),
            new PredictQuestion(
                """
                double chance = 0.4;
                Console.WriteLine($"{chance:P0}");
                """,
                "What does this print?",
                ["40%", "0.4%", "0%", "4%"],
                0,
                "P multiplies by 100 before it adds the % sign."),
            new PredictQuestion(
                """
                int id = 42;
                Console.WriteLine(id.ToString("D5"));
                """,
                "What does this print?",
                ["00042", "42.00000", "42000", "42"],
                0,
                "D5 pads a whole number with zeros in front, to 5 digits."),
            new PredictQuestion(
                """
                double pi = 3.14159;
                Console.WriteLine($"{pi:0.00}");
                """,
                "What does this print?",
                ["3.14", "3.15", "3.14159", "0.00"],
                0,
                "Each 0 is a digit that's always shown, so 0.00 keeps two places. 3.14159 rounds to 3.14."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Commas in the treasury",
                Prompt = """
                    The kingdom's treasury holds 7500000 gold, as an int. Print it with commas and no decimal places:

                    ```text
                    Treasury: 7,500,000 gold
                    ```
                    """,
                ExpectedOutput = "Treasury: 7,500,000 gold",
                MustContain = ["N0"],
                MustNotContain = ["7,500,000"],
                Hint = "{treasury:N0} inside a $\"...\" string.",
                Solution = """
                    int treasury = 7500000;
                    Console.WriteLine($"Treasury: {treasury:N0} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.11.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Crit chance",
                Prompt = """
                    A hero's crit chance is 0.18, as a double. Print it as a percentage with no decimal places:

                    ```text
                    Crit chance: 18%
                    ```
                    """,
                ExpectedOutput = "Crit chance: 18%",
                MustContain = ["P0"],
                MustNotContain = ["18%"],
                Hint = "{crit:P0}. P multiplies by 100 for you.",
                Solution = """
                    double crit = 0.18;
                    Console.WriteLine($"Crit chance: {crit:P0}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Quest IDs",
                Prompt = """
                    Emberfall's quest IDs say where a quest is: Z04-Q012 is zone 4, quest 12. Write a program with an int zone holding 7 and an int quest holding 5, and print its ID with D formats:

                    ```text
                    Z07-Q005
                    ```
                    """,
                ExpectedOutput = "Z07-Q005",
                MustContain = ["D2", "D3"],
                MustNotContain = ["07", "005"],
                Hint = "The zone has two digits and the quest three: $\"Z{zone:D2}-Q{quest:D3}\".",
                Solution = """
                    int zone = 7;
                    int quest = 5;
                    Console.WriteLine($"Z{zone:D2}-Q{quest:D3}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Keep it for later",
                Prompt = """
                    Format the price 1234.5, as a decimal, with ToString and N2, and keep the text in a string variable. Print the text, then its Length:

                    ```text
                    1,234.50
                    8
                    ```
                    """,
                ExpectedOutput = "1,234.50\n8",
                MustContain = [".ToString(\"N2\")"],
                MustNotContain = ["1,234.50"],
                Hint = "string shown = price.ToString(\"N2\"); then print shown and shown.Length.",
                Solution = """
                    decimal price = 1234.5m;
                    string shown = price.ToString("N2");
                    Console.WriteLine(shown);
                    Console.WriteLine(shown.Length);
                    """,
            },
            new Exercise
            {
                Id = "1.11.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: four formats",
                Prompt = """
                    Without looking back, write a program that prints the int 255 in hex, the double 0.75 as a percentage with no decimal places, the int 9 with three digits, and the double 9876.5 with commas and two places:

                    ```text
                    FF
                    75%
                    009
                    9,876.50
                    ```
                    """,
                ExpectedOutput = "FF\n75%\n009\n9,876.50",
                MustContain = ["X", "P0", "D3", "N2"],
                MustNotContain = ["FF", "75%", "009", "9,876"],
                Hint = "X for hex, P0 for the percentage, D3 for three digits and N2 for commas and two places.",
                Solution = """
                    int colour = 255;
                    double chance = 0.75;
                    int slot = 9;
                    double gold = 9876.5;
                    Console.WriteLine($"{colour:X}");
                    Console.WriteLine($"{chance:P0}");
                    Console.WriteLine($"{slot:D3}");
                    Console.WriteLine($"{gold:N2}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Fix the percentage",
                Prompt = """
                    A hero landed 3 hits in 4 swings. This program prints `Accuracy: 7,500%`. Fix it so it prints:

                    ```text
                    Accuracy: 75%
                    ```
                    """,
                StarterCode = """
                    int hits = 3;
                    int swings = 4;
                    double accuracy = (double)hits / swings * 100;
                    Console.WriteLine($"Accuracy: {accuracy:P0}");
                    """,
                ExpectedOutput = "Accuracy: 75%",
                MustContain = ["P0"],
                MustNotContain = ["* 100"],
                Hint = "P multiplies by 100 itself, so the program does it twice. Keep accuracy as a fraction.",
                Solution = """
                    int hits = 3;
                    int swings = 4;
                    double accuracy = (double)hits / swings;
                    Console.WriteLine($"Accuracy: {accuracy:P0}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The price board",
                Prompt = """
                    Write a program with the items `Potion`, `Iron sword` and `Ember ring` in one array, and their prices, 4.5, 120 and 1250.75, as decimals in another. Print a price board with each name left-aligned in 12 characters and each price right-aligned in 9, with commas and two places:

                    ```text
                    Potion           4.50
                    Iron sword     120.00
                    Ember ring   1,250.75
                    ```
                    """,
                ExpectedOutput = "Potion           4.50\nIron sword     120.00\nEmber ring   1,250.75",
                MustContain = [":N2}"],
                MustNotContain = ["1,250.75"],
                Hint = "One pair of braces can hold a width and a format string: {prices[i],9:N2}. The name is {items[i],-12}.",
                Solution = """
                    string[] items = ["Potion", "Iron sword", "Ember ring"];
                    decimal[] prices = [4.5m, 120m, 1250.75m];
                    for (int i = 0; i < items.Length; i++)
                    {
                        Console.WriteLine($"{items[i],-12}{prices[i],9:N2}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The character sheet",
                Prompt = """
                    Print Ayla's character sheet, with a format string for every number. She's level 12, has 15250.5 gold (a decimal), 9000 of the 12000 XP she needs for the next level, a crit chance of 0.125, and her game is in save slot 3. Work out how far she is through the level with a cast, so the division keeps its fraction:

                    ```text
                    == Ayla, level 12 ==
                    Gold:      15,250.50
                    XP:        9,000 / 12,000 (75.0%)
                    Crit:      12.5%
                    Save slot: 003
                    ```
                    """,
                ExpectedOutput = "== Ayla, level 12 ==\nGold:      15,250.50\nXP:        9,000 / 12,000 (75.0%)\nCrit:      12.5%\nSave slot: 003",
                MustContain = ["N2", "N0", "P1", "D3", "(double)"],
                MustNotContain = ["15,250", "75.0%", "003"],
                Hint = "progress = (double)xp / xpToLevel is 0.75, which P1 shows as 75.0%. The XP numbers use N0, the gold N2 and the slot D3.",
                Solution = """
                    string name = "Ayla";
                    int level = 12;
                    decimal gold = 15250.5m;
                    int xp = 9000;
                    int xpToLevel = 12000;
                    double crit = 0.125;
                    int slot = 3;

                    double progress = (double)xp / xpToLevel;
                    Console.WriteLine($"== {name}, level {level} ==");
                    Console.WriteLine($"Gold:      {gold:N2}");
                    Console.WriteLine($"XP:        {xp:N0} / {xpToLevel:N0} ({progress:P1})");
                    Console.WriteLine($"Crit:      {crit:P1}");
                    Console.WriteLine($"Save slot: {slot:D3}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.9.d1",
                Prompt = "This program should print `Level 07`, but it stops with a FormatException. Fix it.",
                BrokenCode = """
                    double level = 7;
                    Console.WriteLine($"Level {level:D2}");
                    """,
                ExpectedOutput = "Level 07",
                Hint = "D is for whole numbers only. A level is a whole number, so which type should it be?",
                Solution = """
                    int level = 7;
                    Console.WriteLine($"Level {level:D2}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.9.d2",
                Prompt = "This program won't run: the compiler reports **CS0103**, `The name 'N0' does not exist in the current context`. Fix it so it prints `Gold: 2,500`.",
                BrokenCode = """
                    int gold = 2500;
                    string shown = gold.ToString(N0);
                    Console.WriteLine($"Gold: {shown}");
                    """,
                ExpectedOutput = "Gold: 2,500",
                Hint = "Without quotes, N0 looks like the name of a variable. A format string is text.",
                Solution = """
                    int gold = 2500;
                    string shown = gold.ToString("N0");
                    Console.WriteLine($"Gold: {shown}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a format string?",
                null,
                ["Text that says how to show a value, such as N2", "A string that can't be changed", "A method that rounds a number", "The text of an error message"],
                0,
                "It goes after a colon in $\"...\", or in quotes in ToString's brackets."),
            new QuizQuestion(
                "What does {0.25:P0} show?",
                null,
                ["25%", "0.25%", "2,500%", "0%"],
                0,
                "P multiplies by 100, then adds the % sign."),
            new QuizQuestion(
                "Which shows 1234567 as 1,234,567?",
                null,
                ["{gold:N0}", "{gold:F0}", "{gold:D7}", "{gold:X}"],
                0,
                "N adds the commas. F and D don't, and X shows hexadecimal."),
            new QuizQuestion(
                "How is gold.ToString(\"N0\") different from {gold:N0}?",
                null,
                ["The text is the same; ToString gives it back as a string you can keep", "ToString rounds and {gold:N0} doesn't", "N0 only works in ToString", "ToString changes gold's value"],
                0,
                "Both use the same format string and give the same text. ToString is handy when you want the text in a variable."),
            new QuizQuestion(
                "Which format string shows 7 as 007?",
                null,
                ["D3", "N3", "F3", "P3"],
                0,
                "D pads a whole number with zeros, to that many digits. N3 and F3 would give 7.000."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.9.c1", "What does N2 do?", "Shows a number with commas between the thousands and 2 decimal places: 1234.5 becomes 1,234.50."),
            new RecapCard("1.11.9.c2", "What does P do, and what should you give it?", "Shows a percentage. It multiplies by 100, so give it a fraction: 0.15 with P0 is 15%."),
            new RecapCard("1.11.9.c3", "How do you pad a whole number with zeros?", "With D and the number of digits: {7:D3} is 007."),
            new RecapCard("1.11.9.c4", "How do you keep formatted text in a variable?", "Call ToString with the format string: string shown = gold.ToString(\"N0\");"),
        ],
    };

    private static LessonContent CultureAroundTheWorld() => new()
    {
        LessonId = "1.11.10",
        Concept = """
            One thousand two hundred and thirty-four and a half is written 1,234.5 in the US and in Britain, but 1.234,5 in Germany: the comma and the point swap jobs. A **culture** is a region's way of showing numbers and dates, and C# knows the rules for hundreds of them, so your program can follow whichever one it needs.

            A player in Germany expects to see their gold written the German way. But when your game saves the hero's speed in a file and loads it again, the file must read the same on every phone, whatever language the phone is set to.

            It's like driving on the left or the right. Neither is wrong, but everyone on one road has to agree. When you show a number to a person, follow their road. When you write a number for a program to read back, use one fixed road that never changes.

            **One number, three cultures:**

            ```
            var german = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
            var invariant = System.Globalization.CultureInfo.InvariantCulture;
            double gold = 1234.5;
            Console.WriteLine(gold.ToString("N2"));
            Console.WriteLine(gold.ToString("N2", german));
            Console.WriteLine(gold.ToString("N2", invariant));
            ```

            ```text
            1,234.50
            1.234,50
            1,234.50
            ```

            **Piece by piece:**

            - `System.Globalization.CultureInfo` is the type that holds a culture's rules. Like StringBuilder, it belongs to a group with a long name, so var saves writing it twice. Lesson 1.18.5 shows how to write just CultureInfo.
            - `GetCultureInfo("de-DE")` gives the culture with that name: a language, a dash, then a region. de-DE is German in Germany, en-US is English in the US, en-GB is English in Britain, and fr-FR is French in France.
            - ToString takes a culture after the format string. Without one, it uses the current culture: the one the program is running in.
            - The **invariant culture** is a fixed culture that's the same on every device, made for text that programs read rather than people. It writes numbers like the US does: a point for decimals, and commas between thousands.

            **The current culture.** `System.Globalization.CultureInfo.CurrentCulture` is the culture a program runs in. On a phone, it comes from the language settings. Sharpen runs every program in en-US, so every check sees the same text.

            **Reading numbers.** Parse and TryParse use the current culture too, unless you hand them another, and here a mix-up quietly gives the wrong number:

            ```
            var german = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
            Console.WriteLine(double.Parse("1,5", german));
            Console.WriteLine(double.Parse("1,5"));
            ```

            ```text
            1.5
            15
            ```

            A German player who types 1,5 means one and a half. Read the US way, the comma is a thousands separator, which Parse skips, so the same text becomes 15. TryParse takes a culture in the same place: `double.TryParse(text, invariant, out double speed)`.

            **The rules:**

            1. Numbers you show to a person: the current culture. That's what `$"..."` and ToString do anyway.
            2. Numbers a program saves and reads back, such as in a save file: the invariant culture, both when writing and when reading.
            3. Never mix them. Text written with one culture and read with another can give the wrong number with no error at all.

            **Common mistakes:**

            - Leaving off `System.Globalization.`: `CultureInfo.InvariantCulture` is **CS0103**, `The name 'CultureInfo' does not exist in the current context`.
            - Saving with the current culture. It works on your phone, then a player in Germany saves 1,5 and a player in the US loads 15.
            - Showing numbers to people with the invariant culture, so a German player sees 1,234.50 instead of 1.234,50.
            """,
        UnderTheHood = """
            A culture holds several sets of rules: the decimal point, the thousands separator, the currency sign and where it goes, how negative numbers look, the names of the months and days, and how to sort text. `german.NumberFormat.NumberDecimalSeparator` is a comma.

            Every running program has a current culture, and every method that turns numbers into text or back uses it unless you hand it another: ToString, `$"..."`, Parse, TryParse and Convert. That's why the same code can print 1,234.50 on one phone and 1.234,50 on another.

            Some cultures group digits differently. India writes one million two hundred and thirty-four thousand five hundred and sixty-seven as 12,34,567, grouping by twos after the first three digits, and France puts a space between the thousands. Your code doesn't need to know any of this: name the culture, and it does the work.

            The invariant culture's Name is empty text. It's based on English, but it belongs to no country and its rules never change, which is exactly what a save file needs.

            Dates follow cultures too: 03/04 is the 4th of March in the US, but the 3rd of April in Britain. Unit 1.17 is all about dates.
            """,
        Examples =
        [
            new WorkedExample(
                "A price around the world",
                """
                var german = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
                var british = System.Globalization.CultureInfo.GetCultureInfo("en-GB");
                var invariant = System.Globalization.CultureInfo.InvariantCulture;
                decimal price = 2499.5m;
                Console.WriteLine($"Here: {price.ToString("N2")}");
                Console.WriteLine($"Germany: {price.ToString("N2", german)}");
                Console.WriteLine($"Britain: {price.ToString("N2", british)}");
                Console.WriteLine($"Invariant: {price.ToString("N2", invariant)}");
                """,
                """
                This prints:

                ```text
                Here: 2,499.50
                Germany: 2.499,50
                Britain: 2,499.50
                Invariant: 2,499.50
                ```

                Here is Sharpen's current culture, en-US. Germany swaps the comma and the point. Britain writes numbers the same way as the US, and so does the invariant culture.

                **Try this:** add the Swiss German culture, `"de-CH"`, and see how it separates the thousands.
                """),
            new WorkedExample(
                "The current culture",
                """
                var current = System.Globalization.CultureInfo.CurrentCulture;
                Console.WriteLine($"This program runs in {current.Name}");
                Console.WriteLine($"Its decimal point: {current.NumberFormat.NumberDecimalSeparator}");

                var german = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
                Console.WriteLine($"In {german.Name}: {german.NumberFormat.NumberDecimalSeparator}");
                """,
                """
                This prints `This program runs in en-US`, `Its decimal point: .` and `In de-DE: ,`.

                Name is the culture's name. NumberFormat holds its rules for numbers, and NumberDecimalSeparator is the character it uses for the decimal point. Outside Sharpen, the first line would show whatever the device is set to.

                **Try this:** print `current.NumberFormat.CurrencySymbol`. In en-US it's $.
                """),
            new WorkedExample(
                "Saving and loading the safe way",
                """
                var invariant = System.Globalization.CultureInfo.InvariantCulture;
                double speed = 1.25;
                string saveLine = "speed=" + speed.ToString(invariant);
                Console.WriteLine(saveLine);

                string text = saveLine.Split('=')[1];
                double loaded = double.Parse(text, invariant);
                Console.WriteLine($"Loaded speed: {loaded}");
                """,
                """
                This prints `speed=1.25` and then `Loaded speed: 1.25`.

                ToString with just a culture writes the number in that culture's way, with no format string. The save line is written with the invariant culture and read back with it, so it gives 1.25 on every phone in the world, whatever its language.

                **Try this:** write the line with the German culture instead, and read it with double.Parse and no culture. The comma turns 1,25 into 125.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var german = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
                double distance = 9876.5;
                Console.WriteLine(distance.ToString("N1", german));
                """,
                "What does this print?",
                ["9.876,5", "9,876.5", "9876,5", "9.876.5"],
                0,
                "The German culture uses a point between thousands and a comma for decimals."),
            new PredictQuestion(
                """
                Console.WriteLine(double.Parse("2,5"));
                """,
                "Sharpen runs programs in en-US. What does this print?",
                ["25", "2.5", "Nothing: it stops with a FormatException", "2"],
                0,
                "In en-US, the comma separates thousands, so Parse skips it and reads 25."),
            new PredictQuestion(
                """
                var invariant = System.Globalization.CultureInfo.InvariantCulture;
                double share = 0.75;
                Console.WriteLine(share.ToString(invariant));
                """,
                "What does this print?",
                ["0.75", "0,75", "75%", ".75"],
                0,
                "The invariant culture always uses a point for decimals, on every device."),
            new PredictQuestion(
                """
                Console.WriteLine(System.Globalization.CultureInfo.CurrentCulture.Name);
                """,
                "What does this print in Sharpen?",
                ["en-US", "en-GB", "An empty line", "Invariant"],
                0,
                "Sharpen runs every program in US English, so the checks always see the same text. The invariant culture is the one whose name is empty."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Gold for a German player",
                Prompt = """
                    Print 15250.75 gold, as a decimal, with N2 for a player in Germany:

                    ```text
                    Gold: 15.250,75
                    ```
                    """,
                ExpectedOutput = "Gold: 15.250,75",
                MustContain = ["GetCultureInfo(\"de-DE\")", "N2"],
                MustNotContain = ["15.250,75"],
                Hint = "var german = System.Globalization.CultureInfo.GetCultureInfo(\"de-DE\"); then gold.ToString(\"N2\", german).",
                Solution = """
                    var german = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
                    decimal gold = 15250.75m;
                    Console.WriteLine($"Gold: {gold.ToString("N2", german)}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Where am I?",
                Prompt = """
                    Print the name of the current culture and its decimal point:

                    ```text
                    Culture: en-US
                    Decimal point: .
                    ```
                    """,
                ExpectedOutput = "Culture: en-US\nDecimal point: .",
                MustContain = ["CurrentCulture"],
                MustNotContain = ["en-US"],
                Hint = "var current = System.Globalization.CultureInfo.CurrentCulture; then current.Name and current.NumberFormat.NumberDecimalSeparator.",
                Solution = """
                    var current = System.Globalization.CultureInfo.CurrentCulture;
                    Console.WriteLine($"Culture: {current.Name}");
                    Console.WriteLine($"Decimal point: {current.NumberFormat.NumberDecimalSeparator}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.10.e3",
                Tier = ExerciseTier.Core,
                Title = "A save line",
                Prompt = """
                    Write a hero's speed, 1.75 as a double, and gold, 320.5 as a decimal, into a save line with the invariant culture, joined by a semicolon. Print it:

                    ```text
                    1.75;320.5
                    ```
                    """,
                ExpectedOutput = "1.75;320.5",
                MustContain = ["InvariantCulture"],
                MustNotContain = ["1.75;320.5"],
                Hint = "speed.ToString(invariant) + \";\" + gold.ToString(invariant).",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    double speed = 1.75;
                    decimal gold = 320.5m;
                    string saveLine = speed.ToString(invariant) + ";" + gold.ToString(invariant);
                    Console.WriteLine(saveLine);
                    """,
            },
            new Exercise
            {
                Id = "1.11.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Read it back",
                Prompt = """
                    A save file holds the hero's speed as the text `2.5`, written with the invariant culture. Read it with double.Parse and the invariant culture, double it for a haste spell, and print:

                    ```text
                    Speed: 5
                    ```
                    """,
                ExpectedOutput = "Speed: 5",
                MustContain = ["double.Parse(", "InvariantCulture"],
                MustNotContain = ["Speed: 5"],
                Hint = "double speed = double.Parse(\"2.5\", invariant); then print speed * 2.",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    double speed = double.Parse("2.5", invariant);
                    Console.WriteLine($"Speed: {speed * 2}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the comma trap",
                Prompt = """
                    Without looking back, read the text `3,5` twice with double.Parse: once with the German culture, and once with the current one. Print:

                    ```text
                    German: 3.5
                    Here: 35
                    ```
                    """,
                ExpectedOutput = "German: 3.5\nHere: 35",
                MustContain = ["de-DE", "double.Parse("],
                MustNotContain = ["German: 3.5", "Here: 35"],
                Hint = "double.Parse(typed, german) for the first, and double.Parse(typed) with no culture for the second.",
                Solution = """
                    var german = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
                    string typed = "3,5";
                    Console.WriteLine($"German: {double.Parse(typed, german)}");
                    Console.WriteLine($"Here: {double.Parse(typed)}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The broken load",
                Prompt = """
                    This program saves 1234.5 gold with the German culture, then loads it with the current one, and prints `Loaded: 12345`. Fix it the professional way, by saving and loading with the invariant culture, so it prints:

                    ```text
                    Loaded: 1234.5
                    ```
                    """,
                StarterCode = """
                    var german = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
                    double gold = 1234.5;
                    string saved = gold.ToString(german);
                    double loaded = double.Parse(saved);
                    Console.WriteLine($"Loaded: {loaded}");
                    """,
                ExpectedOutput = "Loaded: 1234.5",
                MustContain = ["InvariantCulture"],
                MustNotContain = ["de-DE"],
                Hint = "Use one culture, the invariant one, for both: gold.ToString(invariant) and double.Parse(saved, invariant).",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    double gold = 1234.5;
                    string saved = gold.ToString(invariant);
                    double loaded = double.Parse(saved, invariant);
                    Console.WriteLine($"Loaded: {loaded}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Prices around the world",
                Prompt = """
                    Print a price of 1999.99, as a decimal, with N2 in three cultures, by looping over their names, `en-US`, `de-DE` and `en-GB`:

                    ```text
                    en-US: 1,999.99
                    de-DE: 1.999,99
                    en-GB: 1,999.99
                    ```
                    """,
                ExpectedOutput = "en-US: 1,999.99\nde-DE: 1.999,99\nen-GB: 1,999.99",
                MustContain = ["GetCultureInfo(", "foreach"],
                MustNotContain = ["1.999,99"],
                Hint = "In a foreach over the names, var culture = System.Globalization.CultureInfo.GetCultureInfo(name); then price.ToString(\"N2\", culture).",
                Solution = """
                    decimal price = 1999.99m;
                    string[] names = ["en-US", "de-DE", "en-GB"];
                    foreach (string name in names)
                    {
                        var culture = System.Globalization.CultureInfo.GetCultureInfo(name);
                        Console.WriteLine($"{name}: {price.ToString("N2", culture)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The settings file",
                Prompt = """
                    Emberfall's settings file holds lines like `volume=0.75`, written with the invariant culture. Write a program that reads lines until an empty one (or the end of the input), splits each at the `=`, and reads the value with double.TryParse and the invariant culture. Show each setting to the player as a percentage with no decimal places, or say it isn't a number. When the lines are `volume=0.75`, `textSpeed=1.5` and `brightness=high`, it prints:

                    ```text
                    volume: 75%
                    textSpeed: 150%
                    brightness: not a number
                    ```
                    """,
                Input = ["volume=0.75", "textSpeed=1.5", "brightness=high"],
                ExpectedOutput = "volume: 75%\ntextSpeed: 150%\nbrightness: not a number",
                MustContain = ["InvariantCulture", "TryParse(", "P0"],
                MustNotContain = ["75%"],
                Hint = "Read the first line before a while loop that runs while the line isn't empty, and read the next line at the end of the loop. Inside, double.TryParse(parts[1], invariant, out double value).",
                Solution = """
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;
                    string line = Console.ReadLine() ?? "";
                    while (line != "")
                    {
                        string[] parts = line.Split('=');
                        if (double.TryParse(parts[1], invariant, out double value))
                        {
                            Console.WriteLine($"{parts[0]}: {value:P0}");
                        }
                        else
                        {
                            Console.WriteLine($"{parts[0]}: not a number");
                        }
                        line = Console.ReadLine() ?? "";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.10.d1",
                Prompt = "This program won't run: the compiler reports **CS0103**, `The name 'CultureInfo' does not exist in the current context`. Fix it so it prints `1.25`.",
                BrokenCode = """
                    double speed = 1.25;
                    Console.WriteLine(speed.ToString(CultureInfo.InvariantCulture));
                    """,
                ExpectedOutput = "1.25",
                Hint = "CultureInfo belongs to System.Globalization, so it needs that name in front of it.",
                Solution = """
                    double speed = 1.25;
                    Console.WriteLine(speed.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.10.d2",
                Prompt = "A shop for German players should show `Preis: 12,50`, but this program shows `Preis: 12.50`. Fix it.",
                BrokenCode = """
                    var german = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
                    decimal price = 12.5m;
                    Console.WriteLine($"Preis: {price.ToString("N2")}");
                    """,
                ExpectedOutput = "Preis: 12,50",
                Hint = "Without a culture, ToString uses the current one, en-US. Hand it the German culture after the format string.",
                Solution = """
                    var german = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
                    decimal price = 12.5m;
                    Console.WriteLine($"Preis: {price.ToString("N2", german)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a culture?",
                null,
                ["A region's way of showing numbers and dates", "A setting that changes C#'s keywords", "The language a program is written in", "A type for text"],
                0,
                "In Germany 1.234,5 and in the US 1,234.5: same number, different cultures."),
            new QuizQuestion(
                "What does double.Parse(\"1,5\") give in Sharpen, which runs in en-US?",
                null,
                ["15", "1.5", "Nothing: it stops with a FormatException", "1"],
                0,
                "In en-US the comma separates thousands, so Parse skips it. Read text with the culture it was written in."),
            new QuizQuestion(
                "Which culture should a save file use?",
                null,
                ["The invariant culture, for writing and for reading", "The player's current culture", "Whichever culture the player picks", "de-DE"],
                0,
                "The invariant culture is the same on every device, so the file reads back the same everywhere."),
            new QuizQuestion(
                "german is the de-DE culture. What does 1234.5.ToString(\"N1\", german) give?",
                null,
                ["1.234,5", "1,234.5", "1234,5", "1 234,5"],
                0,
                "Germany uses a point between thousands and a comma for decimals."),
            new QuizQuestion(
                "When should you use the current culture?",
                null,
                ["For numbers shown to the player", "For numbers saved in files", "For reading save files", "Never: always use the invariant culture"],
                0,
                "People expect numbers written their own way. Files for programs use the invariant culture."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.10.c1", "What is the invariant culture?", "A fixed culture, the same on every device, for text that programs write and read back, such as save files."),
            new RecapCard("1.11.10.c2", "How do you show a number the German way?", "Pass the culture to ToString after the format string: price.ToString(\"N2\", german), where german is CultureInfo.GetCultureInfo(\"de-DE\")."),
            new RecapCard("1.11.10.c3", "Why can the text 1,5 become 15?", "In en-US the comma separates thousands, so Parse skips it. Read text with the culture it was written in."),
            new RecapCard("1.11.10.c4", "Which culture for what?", "The current culture for numbers people read, and the invariant culture for numbers programs save and load."),
        ],
    };

    private static LessonContent ProjectTheStatImporter() => new()
    {
        LessonId = "1.11.11",
        Concept = """
            **What you'll build:** Emberfall's stat importer. When a character is exported from the game, each stat is written on a line of its own, as a key, an = and a value, using the invariant culture, and the list ends with `end`. Players sometimes edit these files by hand, so the importer reads each line, turns its value into the right type, skips anything it can't use with a message saying why, works out the hero's health, and prints a tidy character sheet.

            **A sample run.** The export, typed in line by line:

            ```text
            name=Ayla
            level=12
            vigour=8
            gold=1520.75
            crit=0.155
            hardcore=TRUE
            colour=red
            level=sixty
            just some words
            end
            ```

            What the importer prints:

            ```text
            Skipped colour: unknown stat
            Skipped level: sixty is not a level from 1 to 60
            Skipped line: just some words
            == Ayla ==
            Level:    12
            Health:   298
            Gold:     1,520.75
            Crit:     15.5%
            Hardcore: yes
            ```

            **The plan:**

            1. Read the lines until `end`, split each one at the =, and print its key and value.
            2. Keep the name as a string and the level as an int, with a switch on the key, and print the top of the sheet.
            3. Add vigour, and work out health with Emberfall's formula: 50 + level × 14 + vigour × 10.
            4. Add the gold, a decimal read with the invariant culture and shown with N2. Read the other numbers with the invariant culture too.
            5. Add the crit chance, a double, shown as a percentage with P1.
            6. Add hardcore, a bool, shown as yes or no.
            7. Change every Parse to TryParse, keep the old value when a new one is bad or out of range, and skip unknown stats, each with a message.
            8. Skip lines that aren't a key, an = and a value.

            Each step is one exercise, and each starts from your code from the step before. Run it after every step. It puts this unit's ideas to work together: a type for each stat, var, Parse and TryParse for each type, the invariant culture, and format strings.
            """,
        UnderTheHood = """
            An importer reads data it didn't make, so a programmer treats every line as a suspect until it's been checked. The checks follow the data in: first the shape of the line (one key, one =, one value), then the key (is it a stat the game knows?), then the value (does it parse as the right type, and is it in range?). Only a value that passes all three replaces the default.

            They build it the way this project does. First, just read the lines and print them back, to see the data arrive. Then add one stat at a time, running after each. Good data comes first, so the normal path works; then bad data, one kind at a time: a word where a number goes, a number out of range, a key nobody knows, a line with no = at all. Each bad case gets its own test line and its own message, so whoever edited the file can find their mistake.

            Two habits from this unit matter most here. Read saved numbers with the invariant culture, because that's how they were written. And never let TryParse write straight into a stat: when it fails it puts 0 there, so parse into a new variable and copy it across only when it's good.
            """,
        Examples =
        [
            new WorkedExample(
                "A settings reader",
                """
                var invariant = System.Globalization.CultureInfo.InvariantCulture;
                string[] lines = ["volume=0.8", "music=false", "textSpeed=fast"];
                double volume = 1.0;
                bool music = true;

                foreach (string line in lines)
                {
                    string[] parts = line.Split('=');
                    switch (parts[0])
                    {
                        case "volume":
                            if (double.TryParse(parts[1], invariant, out double newVolume))
                            {
                                volume = newVolume;
                            }
                            break;
                        case "music":
                            if (bool.TryParse(parts[1], out bool newMusic))
                            {
                                music = newMusic;
                            }
                            break;
                        default:
                            Console.WriteLine($"Unknown setting: {parts[0]}");
                            break;
                    }
                }

                Console.WriteLine($"Volume: {volume:P0}");
                Console.WriteLine($"Music: {music}");
                """,
                """
                This prints `Unknown setting: textSpeed`, then `Volume: 80%` and `Music: False`.

                The same shape as the importer, smaller. Each line is split at the =. A switch on the key picks how to read the value, and each value is parsed into a new variable, copied across only when TryParse says it's good. The volume is read with the invariant culture, because that's how settings files are written. A key nobody knows reaches the default.

                **Try this:** change `"volume=0.8"` to `"volume=loud"`. TryParse fails, so volume keeps its default, 1.0, and shows as 100%.
                """),
            new WorkedExample(
                "Writing an export",
                """
                var invariant = System.Globalization.CultureInfo.InvariantCulture;
                string name = "Bram";
                int level = 7;
                double speed = 1.25;
                decimal gold = 88.5m;

                Console.WriteLine($"name={name}");
                Console.WriteLine($"level={level.ToString(invariant)}");
                Console.WriteLine($"speed={speed.ToString(invariant)}");
                Console.WriteLine($"gold={gold.ToString(invariant)}");
                Console.WriteLine("end");
                """,
                """
                This prints the lines an importer would read:

                ```text
                name=Bram
                level=7
                speed=1.25
                gold=88.5
                end
                ```

                This is the other half of the job: writing stats out. Every number is written with the invariant culture, so the importer can read it back the same way on any phone, whatever its language.

                **Try this:** write the speed with the German culture instead. It comes out as 1,25, which an importer reading with the invariant culture would get wrong.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] parts = "gold=12.5".Split('=');
                Console.WriteLine(parts.Length);
                Console.WriteLine(parts[1]);
                """,
                "What does this print?",
                ["2, then 12.5", "1, then gold=12.5", "2, then gold", "3, then 12"],
                0,
                "Split cuts the line at the =, giving the key and the value: two elements. Index 1 is the value, still as text."),
            new PredictQuestion(
                """
                string[] parts = "just some words".Split('=');
                Console.WriteLine(parts.Length);
                """,
                "What does this print?",
                ["1", "0", "3", "Nothing: it stops with an exception"],
                0,
                "With no = to cut at, Split gives back the whole line as the only element. Reading parts[1] would then stop the program."),
            new PredictQuestion(
                """
                int level = 12;
                if (!int.TryParse("sixty", out level))
                {
                    Console.WriteLine("Skipped");
                }
                Console.WriteLine(level);
                """,
                "What does this print?",
                ["Skipped, then 0", "Skipped, then 12", "Just 12", "Nothing: it stops with a FormatException"],
                0,
                "TryParse fills in its out variable even when it fails, with 0. Writing straight into level wiped out the 12."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: read the lines",
                Prompt = """
                    Without looking back, write a program that starts with a comment naming it, such as `// Emberfall: the stat importer`. It reads lines until it reads `end`, splits each one at the =, and prints its key and value. Use `?? "end"` when you read, so the loop also stops if the input runs out. When the lines are `name=Ayla`, `level=12` and `end`, it prints:

                    ```text
                    name -> Ayla
                    level -> 12
                    ```
                    """,
                Input = ["name=Ayla", "level=12", "end"],
                ExpectedOutput = "name -> Ayla\nlevel -> 12",
                MustContain = ["Split('=')", "while ("],
                Hint = "Read the first line before a while loop that runs while the line isn't end. Inside, split it and print parts[0] and parts[1], then read the next line at the bottom of the loop.",
                Solution = """
                    // Emberfall: the stat importer
                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        Console.WriteLine($"{parts[0]} -> {parts[1]}");
                        line = Console.ReadLine() ?? "end";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: a type for each stat",
                Prompt = """
                    Before the loop, make a string called name holding `Unknown` and an int called level holding 1. In the loop, instead of printing each line, keep its key and value in variables and use a switch on the key: `name` sets name, and `level` sets level with int.Parse. After the loop, print the top of the sheet. With the same lines as step 1, it prints:

                    ```text
                    == Ayla ==
                    Level:    12
                    ```

                    `Level:` has 4 spaces after it, so the values will line up when more stats arrive.
                    """,
                Input = ["name=Ayla", "level=12", "end"],
                StarterCode = """
                    // Emberfall: the stat importer
                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        Console.WriteLine($"{parts[0]} -> {parts[1]}");
                        line = Console.ReadLine() ?? "end";
                    }
                    """,
                ExpectedOutput = "== Ayla ==\nLevel:    12",
                MustContain = ["switch (", "int.Parse("],
                Hint = "string key = parts[0]; and string value = parts[1]; then switch (key) with a case for \"name\" and a case for \"level\", each ending in break.",
                Solution = """
                    // Emberfall: the stat importer
                    string name = "Unknown";
                    int level = 1;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                level = int.Parse(value);
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: vigour and health",
                Prompt = """
                    Add a vigour stat, an int starting at 0, read the same way as level. Keep 50 in a const int called HealthBase, and after the loop work out health with Emberfall's formula: HealthBase + level × 14 + vigour × 10. When the export also has `vigour=8`, it prints:

                    ```text
                    == Ayla ==
                    Level:    12
                    Health:   298
                    ```
                    """,
                Input = ["name=Ayla", "level=12", "vigour=8", "end"],
                StarterCode = """
                    // Emberfall: the stat importer
                    string name = "Unknown";
                    int level = 1;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                level = int.Parse(value);
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    """,
                ExpectedOutput = "== Ayla ==\nLevel:    12\nHealth:   298",
                MustContain = ["const int HealthBase = 50;"],
                MustNotContain = ["298"],
                Hint = "A new case for \"vigour\" in the switch. After the loop, int health = HealthBase + level * 14 + vigour * 10; and print it with 3 spaces after Health:.",
                Solution = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                level = int.Parse(value);
                                break;
                            case "vigour":
                                vigour = int.Parse(value);
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.11.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: gold, read the invariant way",
                Prompt = """
                    The export was written with the invariant culture, so read it that way. Keep the invariant culture in a variable with var, pass it to both int.Parse calls, and add gold: a decimal starting at 0, read with decimal.Parse and the invariant culture, and shown with N2. When the export also has `gold=1520.75`, it prints:

                    ```text
                    == Ayla ==
                    Level:    12
                    Health:   298
                    Gold:     1,520.75
                    ```
                    """,
                Input = ["name=Ayla", "level=12", "vigour=8", "gold=1520.75", "end"],
                StarterCode = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                level = int.Parse(value);
                                break;
                            case "vigour":
                                vigour = int.Parse(value);
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    """,
                ExpectedOutput = "== Ayla ==\nLevel:    12\nHealth:   298\nGold:     1,520.75",
                MustContain = ["InvariantCulture", "int.Parse(value, invariant)", "decimal.Parse(value, invariant)", ":N2}"],
                MustNotContain = ["1,520.75"],
                Hint = "var invariant = System.Globalization.CultureInfo.InvariantCulture; near the top. A Parse takes the culture after the text: decimal.Parse(value, invariant).",
                Solution = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;
                    decimal gold = 0;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                level = int.Parse(value, invariant);
                                break;
                            case "vigour":
                                vigour = int.Parse(value, invariant);
                                break;
                            case "gold":
                                gold = decimal.Parse(value, invariant);
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    Console.WriteLine($"Gold:     {gold:N2}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the crit chance",
                Prompt = """
                    Add crit, a double starting at 0, read with double.Parse and the invariant culture, and shown as a percentage with one decimal place. When the export also has `crit=0.155`, it prints:

                    ```text
                    == Ayla ==
                    Level:    12
                    Health:   298
                    Gold:     1,520.75
                    Crit:     15.5%
                    ```
                    """,
                Input = ["name=Ayla", "level=12", "vigour=8", "gold=1520.75", "crit=0.155", "end"],
                StarterCode = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;
                    decimal gold = 0;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                level = int.Parse(value, invariant);
                                break;
                            case "vigour":
                                vigour = int.Parse(value, invariant);
                                break;
                            case "gold":
                                gold = decimal.Parse(value, invariant);
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    Console.WriteLine($"Gold:     {gold:N2}");
                    """,
                ExpectedOutput = "== Ayla ==\nLevel:    12\nHealth:   298\nGold:     1,520.75\nCrit:     15.5%",
                MustContain = ["double.Parse(value, invariant)", ":P1}"],
                MustNotContain = ["15.5%"],
                Hint = "A case for \"crit\" with double.Parse(value, invariant), and {crit:P1} in the last line. P multiplies by 100 for you.",
                Solution = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;
                    decimal gold = 0;
                    double crit = 0;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                level = int.Parse(value, invariant);
                                break;
                            case "vigour":
                                vigour = int.Parse(value, invariant);
                                break;
                            case "gold":
                                gold = decimal.Parse(value, invariant);
                                break;
                            case "crit":
                                crit = double.Parse(value, invariant);
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    Console.WriteLine($"Gold:     {gold:N2}");
                    Console.WriteLine($"Crit:     {crit:P1}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: hardcore",
                Prompt = """
                    Add hardcore, a bool starting at false, read with bool.Parse. Show it as `yes` or `no` on the last line of the sheet. When the export also has `hardcore=TRUE`, it prints:

                    ```text
                    == Ayla ==
                    Level:    12
                    Health:   298
                    Gold:     1,520.75
                    Crit:     15.5%
                    Hardcore: yes
                    ```
                    """,
                Input = ["name=Ayla", "level=12", "vigour=8", "gold=1520.75", "crit=0.155", "hardcore=TRUE", "end"],
                StarterCode = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;
                    decimal gold = 0;
                    double crit = 0;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                level = int.Parse(value, invariant);
                                break;
                            case "vigour":
                                vigour = int.Parse(value, invariant);
                                break;
                            case "gold":
                                gold = decimal.Parse(value, invariant);
                                break;
                            case "crit":
                                crit = double.Parse(value, invariant);
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    Console.WriteLine($"Gold:     {gold:N2}");
                    Console.WriteLine($"Crit:     {crit:P1}");
                    """,
                ExpectedOutput = "== Ayla ==\nLevel:    12\nHealth:   298\nGold:     1,520.75\nCrit:     15.5%\nHardcore: yes",
                MustContain = ["bool.Parse("],
                Hint = "bool.Parse reads TRUE in any capitals. At the end, an if statement on hardcore prints Hardcore: yes, and its else prints Hardcore: no.",
                Solution = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;
                    decimal gold = 0;
                    double crit = 0;
                    bool hardcore = false;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                level = int.Parse(value, invariant);
                                break;
                            case "vigour":
                                vigour = int.Parse(value, invariant);
                                break;
                            case "gold":
                                gold = decimal.Parse(value, invariant);
                                break;
                            case "crit":
                                crit = double.Parse(value, invariant);
                                break;
                            case "hardcore":
                                hardcore = bool.Parse(value);
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    Console.WriteLine($"Gold:     {gold:N2}");
                    Console.WriteLine($"Crit:     {crit:P1}");
                    if (hardcore)
                    {
                        Console.WriteLine("Hardcore: yes");
                    }
                    else
                    {
                        Console.WriteLine("Hardcore: no");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.11.e7",
                Tier = ExerciseTier.Challenge,
                Title = "Step 7: values that don't fit",
                Prompt = """
                    Players edit their exports by hand, and a bad value crashes the importer. Change every Parse to TryParse, parsing into a new variable such as newLevel and copying it into the stat only when it's good. A level must be from 1 to 60 (keep 60 in a const int called MaxLevel), and a crit chance from 0 to 1. When a value can't be used, keep the old one and print why. Give the switch a default that skips a stat it doesn't know. When the export also has `colour=red` and `level=sixty`, it prints:

                    ```text
                    Skipped colour: unknown stat
                    Skipped level: sixty is not a level from 1 to 60
                    == Ayla ==
                    Level:    12
                    Health:   298
                    Gold:     1,520.75
                    Crit:     15.5%
                    Hardcore: yes
                    ```

                    For the other stats, use these messages: `Skipped vigour: ... is not a whole number`, `Skipped gold: ... is not an amount`, `Skipped crit: ... is not a chance from 0 to 1` and `Skipped hardcore: ... is not true or false`.
                    """,
                Input = ["name=Ayla", "level=12", "vigour=8", "gold=1520.75", "crit=0.155", "hardcore=TRUE", "colour=red", "level=sixty", "end"],
                StarterCode = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;
                    decimal gold = 0;
                    double crit = 0;
                    bool hardcore = false;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                level = int.Parse(value, invariant);
                                break;
                            case "vigour":
                                vigour = int.Parse(value, invariant);
                                break;
                            case "gold":
                                gold = decimal.Parse(value, invariant);
                                break;
                            case "crit":
                                crit = double.Parse(value, invariant);
                                break;
                            case "hardcore":
                                hardcore = bool.Parse(value);
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    Console.WriteLine($"Gold:     {gold:N2}");
                    Console.WriteLine($"Crit:     {crit:P1}");
                    if (hardcore)
                    {
                        Console.WriteLine("Hardcore: yes");
                    }
                    else
                    {
                        Console.WriteLine("Hardcore: no");
                    }
                    """,
                ExpectedOutput = "Skipped colour: unknown stat\nSkipped level: sixty is not a level from 1 to 60\n== Ayla ==\nLevel:    12\nHealth:   298\nGold:     1,520.75\nCrit:     15.5%\nHardcore: yes",
                MustContain = ["TryParse(", "const int MaxLevel = 60;", "default:"],
                MustNotContain = [".Parse("],
                Hint = "Each out variable in the switch needs its own name, such as newLevel and newVigour. For level: if (int.TryParse(value, invariant, out int newLevel) && newLevel >= 1 && newLevel <= MaxLevel), copy it across; else print the message with {value} and {MaxLevel}.",
                Solution = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;
                    const int MaxLevel = 60;
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;
                    decimal gold = 0;
                    double crit = 0;
                    bool hardcore = false;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                if (int.TryParse(value, invariant, out int newLevel) && newLevel >= 1 && newLevel <= MaxLevel)
                                {
                                    level = newLevel;
                                }
                                else
                                {
                                    Console.WriteLine($"Skipped level: {value} is not a level from 1 to {MaxLevel}");
                                }
                                break;
                            case "vigour":
                                if (int.TryParse(value, invariant, out int newVigour))
                                {
                                    vigour = newVigour;
                                }
                                else
                                {
                                    Console.WriteLine($"Skipped vigour: {value} is not a whole number");
                                }
                                break;
                            case "gold":
                                if (decimal.TryParse(value, invariant, out decimal newGold))
                                {
                                    gold = newGold;
                                }
                                else
                                {
                                    Console.WriteLine($"Skipped gold: {value} is not an amount");
                                }
                                break;
                            case "crit":
                                if (double.TryParse(value, invariant, out double newCrit) && newCrit >= 0 && newCrit <= 1)
                                {
                                    crit = newCrit;
                                }
                                else
                                {
                                    Console.WriteLine($"Skipped crit: {value} is not a chance from 0 to 1");
                                }
                                break;
                            case "hardcore":
                                if (bool.TryParse(value, out bool newHardcore))
                                {
                                    hardcore = newHardcore;
                                }
                                else
                                {
                                    Console.WriteLine($"Skipped hardcore: {value} is not true or false");
                                }
                                break;
                            default:
                                Console.WriteLine($"Skipped {key}: unknown stat");
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    Console.WriteLine($"Gold:     {gold:N2}");
                    Console.WriteLine($"Crit:     {crit:P1}");
                    if (hardcore)
                    {
                        Console.WriteLine("Hardcore: yes");
                    }
                    else
                    {
                        Console.WriteLine("Hardcore: no");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: lines that aren't stats",
                Prompt = """
                    A line with no = in it splits into just one part, and reading parts[1] stops the program. Check the line's shape first: when splitting it doesn't give exactly 2 parts, print `Skipped line: ` and the line, and leave the switch out. This is the finished importer. When the export also has the line `just some words`, it prints:

                    ```text
                    Skipped colour: unknown stat
                    Skipped level: sixty is not a level from 1 to 60
                    Skipped line: just some words
                    == Ayla ==
                    Level:    12
                    Health:   298
                    Gold:     1,520.75
                    Crit:     15.5%
                    Hardcore: yes
                    ```
                    """,
                Input = ["name=Ayla", "level=12", "vigour=8", "gold=1520.75", "crit=0.155", "hardcore=TRUE", "colour=red", "level=sixty", "just some words", "end"],
                StarterCode = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;
                    const int MaxLevel = 60;
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;
                    decimal gold = 0;
                    double crit = 0;
                    bool hardcore = false;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        string key = parts[0];
                        string value = parts[1];
                        switch (key)
                        {
                            case "name":
                                name = value;
                                break;
                            case "level":
                                if (int.TryParse(value, invariant, out int newLevel) && newLevel >= 1 && newLevel <= MaxLevel)
                                {
                                    level = newLevel;
                                }
                                else
                                {
                                    Console.WriteLine($"Skipped level: {value} is not a level from 1 to {MaxLevel}");
                                }
                                break;
                            case "vigour":
                                if (int.TryParse(value, invariant, out int newVigour))
                                {
                                    vigour = newVigour;
                                }
                                else
                                {
                                    Console.WriteLine($"Skipped vigour: {value} is not a whole number");
                                }
                                break;
                            case "gold":
                                if (decimal.TryParse(value, invariant, out decimal newGold))
                                {
                                    gold = newGold;
                                }
                                else
                                {
                                    Console.WriteLine($"Skipped gold: {value} is not an amount");
                                }
                                break;
                            case "crit":
                                if (double.TryParse(value, invariant, out double newCrit) && newCrit >= 0 && newCrit <= 1)
                                {
                                    crit = newCrit;
                                }
                                else
                                {
                                    Console.WriteLine($"Skipped crit: {value} is not a chance from 0 to 1");
                                }
                                break;
                            case "hardcore":
                                if (bool.TryParse(value, out bool newHardcore))
                                {
                                    hardcore = newHardcore;
                                }
                                else
                                {
                                    Console.WriteLine($"Skipped hardcore: {value} is not true or false");
                                }
                                break;
                            default:
                                Console.WriteLine($"Skipped {key}: unknown stat");
                                break;
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    Console.WriteLine($"Gold:     {gold:N2}");
                    Console.WriteLine($"Crit:     {crit:P1}");
                    if (hardcore)
                    {
                        Console.WriteLine("Hardcore: yes");
                    }
                    else
                    {
                        Console.WriteLine("Hardcore: no");
                    }
                    """,
                ExpectedOutput = "Skipped colour: unknown stat\nSkipped level: sixty is not a level from 1 to 60\nSkipped line: just some words\n== Ayla ==\nLevel:    12\nHealth:   298\nGold:     1,520.75\nCrit:     15.5%\nHardcore: yes",
                MustContain = ["parts.Length"],
                Hint = "Straight after the Split: if (parts.Length != 2), print the message; else, do everything the loop did before, from string key = parts[0]; to the end of the switch. Keep the line that reads the next line outside the if, so it always runs.",
                Solution = """
                    // Emberfall: the stat importer
                    const int HealthBase = 50;
                    const int MaxLevel = 60;
                    var invariant = System.Globalization.CultureInfo.InvariantCulture;

                    string name = "Unknown";
                    int level = 1;
                    int vigour = 0;
                    decimal gold = 0;
                    double crit = 0;
                    bool hardcore = false;

                    string line = Console.ReadLine() ?? "end";
                    while (line != "end")
                    {
                        string[] parts = line.Split('=');
                        if (parts.Length != 2)
                        {
                            Console.WriteLine($"Skipped line: {line}");
                        }
                        else
                        {
                            string key = parts[0];
                            string value = parts[1];
                            switch (key)
                            {
                                case "name":
                                    name = value;
                                    break;
                                case "level":
                                    if (int.TryParse(value, invariant, out int newLevel) && newLevel >= 1 && newLevel <= MaxLevel)
                                    {
                                        level = newLevel;
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Skipped level: {value} is not a level from 1 to {MaxLevel}");
                                    }
                                    break;
                                case "vigour":
                                    if (int.TryParse(value, invariant, out int newVigour))
                                    {
                                        vigour = newVigour;
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Skipped vigour: {value} is not a whole number");
                                    }
                                    break;
                                case "gold":
                                    if (decimal.TryParse(value, invariant, out decimal newGold))
                                    {
                                        gold = newGold;
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Skipped gold: {value} is not an amount");
                                    }
                                    break;
                                case "crit":
                                    if (double.TryParse(value, invariant, out double newCrit) && newCrit >= 0 && newCrit <= 1)
                                    {
                                        crit = newCrit;
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Skipped crit: {value} is not a chance from 0 to 1");
                                    }
                                    break;
                                case "hardcore":
                                    if (bool.TryParse(value, out bool newHardcore))
                                    {
                                        hardcore = newHardcore;
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Skipped hardcore: {value} is not true or false");
                                    }
                                    break;
                                default:
                                    Console.WriteLine($"Skipped {key}: unknown stat");
                                    break;
                            }
                        }
                        line = Console.ReadLine() ?? "end";
                    }

                    int health = HealthBase + level * 14 + vigour * 10;
                    Console.WriteLine($"== {name} ==");
                    Console.WriteLine($"Level:    {level}");
                    Console.WriteLine($"Health:   {health}");
                    Console.WriteLine($"Gold:     {gold:N2}");
                    Console.WriteLine($"Crit:     {crit:P1}");
                    if (hardcore)
                    {
                        Console.WriteLine("Hardcore: yes");
                    }
                    else
                    {
                        Console.WriteLine("Hardcore: no");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.11.d1",
                Prompt = """
                    The importer should keep a good level when a bad one comes along. Here the level was 12, but after the bad value it prints `Level: 0`. Fix it so it prints:

                    ```text
                    Skipped level: sixty
                    Level: 12
                    ```
                    """,
                BrokenCode = """
                    int level = 12;
                    string value = "sixty";
                    if (!int.TryParse(value, out level))
                    {
                        Console.WriteLine($"Skipped level: {value}");
                    }
                    Console.WriteLine($"Level: {level}");
                    """,
                ExpectedOutput = "Skipped level: sixty\nLevel: 12",
                Hint = "When TryParse fails, it puts 0 in its out variable, and here that's level itself. Parse into a new variable, and copy it into level only when TryParse says true.",
                Solution = """
                    int level = 12;
                    string value = "sixty";
                    if (int.TryParse(value, out int newLevel))
                    {
                        level = newLevel;
                    }
                    else
                    {
                        Console.WriteLine($"Skipped level: {value}");
                    }
                    Console.WriteLine($"Level: {level}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.11.d2",
                Prompt = """
                    This program stops with `Index was outside the bounds of the array.` on its second line of data, which has no = in it. Fix it so it skips that line and prints:

                    ```text
                    level: 12
                    Skipped line: oops
                    ```
                    """,
                BrokenCode = """
                    string[] lines = ["level=12", "oops"];
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split('=');
                        Console.WriteLine($"{parts[0]}: {parts[1]}");
                    }
                    """,
                ExpectedOutput = "level: 12\nSkipped line: oops",
                Hint = "With no = to cut at, Split gives one part, so there's no parts[1]. Check parts.Length before you use it.",
                Solution = """
                    string[] lines = ["level=12", "oops"];
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split('=');
                        if (parts.Length != 2)
                        {
                            Console.WriteLine($"Skipped line: {line}");
                        }
                        else
                        {
                            Console.WriteLine($"{parts[0]}: {parts[1]}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the importer read numbers with the invariant culture?",
                null,
                ["The export was written with it, so it reads the same on every device", "It's faster", "TryParse won't work without it", "It rounds the numbers"],
                0,
                "Read text with the culture it was written in. For saved data, that's the invariant culture."),
            new QuizQuestion(
                "Why parse into newLevel, not straight into level?",
                null,
                ["When TryParse fails it puts 0 in its out variable, which would wipe out the good value", "newLevel is a long", "An out variable must always be new", "To make the switch shorter"],
                0,
                "Parse into a new variable, and copy it across only when it's good."),
            new QuizQuestion(
                "What does Split('=') give for a line with no = in it?",
                null,
                ["An array with one element: the whole line", "An empty array", "null", "Nothing: it stops with an exception"],
                0,
                "There's nowhere to cut, so the whole line comes back as the only element. It's reading parts[1] that would stop the program."),
            new QuizQuestion(
                "Why add one stat at a time, running after each step?",
                null,
                ["When something breaks, the mistake is almost always in the step just added", "The compiler can only check one stat at a time", "It makes the program run faster", "So each stat can use a different culture"],
                0,
                "Small steps keep mistakes small, and you always know where to look."),
            new QuizQuestion(
                "Which lines should an importer skip with a message, rather than crash on?",
                null,
                ["All of them: bad values, unknown keys and lines with no =", "Only unknown keys", "None: a crash is clearer", "Only empty lines"],
                0,
                "Data from outside the program is never trusted. Each kind of bad line gets its own message, so the file can be fixed."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.11.c1", "How do you check a line has the shape key=value?", "Split it at '=' and check that the array's Length is 2."),
            new RecapCard("1.11.11.c2", "How do you keep a stat's old value when the new one is bad?", "TryParse into a new variable, and copy it into the stat only when TryParse gives true and the value is in range."),
            new RecapCard("1.11.11.c3", "Which culture should an importer read numbers with?", "The one the file was written with, which for saved data is the invariant culture."),
        ],
    };
}
