namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.5, Conversions: moving values between types, and knowing what can be lost on the way.</summary>
internal static class Unit_1_5
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ImplicitConversions(),
        ExplicitCasts(),
        ParseAndTryParse(),
        TheConvertClass(),
        OverflowCheckedAndUnchecked(),
        FloatingPointTraps(),
        RoundingAndMidpointRounding(),
    ];

    private static LessonContent ImplicitConversions() => new()
    {
        LessonId = "1.5.1",
        Concept = """
            Every variable only accepts values of its own type (lesson 1.3.1). Yet you've already written `double weight = 3;`, and 3 is an int. That works because of a **conversion**: C# turned the int 3 into the double 3.0 for you.

            A conversion that C# does by itself, with no extra code, is an **implicit conversion**. C# only does it when it's safe: when the new type can hold every value of the old one, so nothing can be lost. Going from a smaller type to a bigger one like this is called **widening**.

            Think of pouring water from a cup into a bucket. The bucket is bigger, so it always fits and nobody needs to watch. Pouring a bucket into a cup is different: it might spill. That needs your say-so, and it's the next lesson.

            **The safe directions:**

            - Smaller whole numbers into bigger ones: `byte` → `short` → `int` → `long`.
            - Any whole number into `float`, `double` or `decimal`.
            - `char` into `int` and the bigger number types: `int code = 'A';` stores 65 (lesson 1.3.7).
            - `float` into `double`.

            **Never implicit:**

            - Bigger into smaller: `long` into `int`, `double` into `int`.
            - Anything into `char`.
            - Between `double` (or `float`) and `decimal`, either way. Each can hold values the other can't, so neither is the bigger one.
            - Between numbers and `string` or `bool`. Text isn't a number, even when it's made of digits.

            **Where it happens.** Anywhere a value meets a type. When you store it: `long savings = gold;`. When you pass it to a method: `Math.Sqrt` takes a double, so in `Math.Sqrt(16)` the 16 becomes 16.0. And inside calculations: when an operator gets two different number types, the narrower one is widened to match the wider one first. So `int + double` is a double, `int * decimal` is a decimal, and `int + long` is a long. This is called **numeric promotion**.

            **Constants get a little help.** `byte level = 60;` works even though `60` is an int, because the compiler can see that 60 fits in a byte. `byte level = 300;` is **CS0031** (lesson 1.3.3).

            **The trap: the conversion comes last.** In `double average = kills / battles;` with two ints, C# does the int division first (7 / 2 is 3) and only then widens the answer to 3.0. The fraction was gone before the conversion happened. `long total = a * b;` has the same problem: if the int multiplication overflows, widening the wrong answer doesn't fix it. Make one of the values the wider type *before* the maths.

            **Safe in size, not always in digits.** `int` into `float` and `long` into `double` are implicit, but a float only keeps about 7 significant digits, so `float far = 16777217;` stores 16777216. The size always fits. The last digits might not.

            **Common errors:**

            - **CS0266: Cannot implicitly convert type 'double' to 'int'. An explicit conversion exists (are you missing a cast?)** means a conversion exists, but it might lose data, so C# wants you to ask for it. Lesson 1.5.2 shows how.
            - **CS0029: Cannot implicitly convert type 'string' to 'int'** means there's no conversion at all between the two types. To get a number out of text, you parse it (lesson 1.5.3).
            - No error for the conversion-comes-last trap. That's what makes it a trap.
            """,
        UnderTheHood = """
            When the compiler checks an assignment, it compares the value's type with the variable's type. If they differ, it looks for a conversion in the list the C# language defines. The **implicit numeric conversions** are exactly the widening ones in this lesson, and when one applies, the compiler adds it to your code without a word.

            You can see it in the IL (lesson 1.1.2). `long savings = gold;` becomes: load `gold`, then `conv.i8`, which widens a 32-bit value to 64 bits, then store. Widening a signed number copies its sign bit into all the new bits, which is why -5 is still -5 as a long. `conv.r8` turns a whole number into a double. A byte, short or char needs no instruction at all to become an int, because the IL evaluation stack only works with 32-bit values and bigger (lesson 1.3.3).

            decimal has no processor instructions, so widening to decimal is a call to a conversion method that the `System.Decimal` type defines. Types can define their own conversions like this, and you'll write some in lesson 2.11.2.

            Why isn't every long exact as a double? A double keeps 53 significant binary digits (lesson 1.3.4), and a long has 64. Every int fits in a double exactly, but past 9,007,199,254,740,992 (2 to the power of 53) a double can't hold every whole number, so a long that big is rounded to the nearest one it can. A float keeps only 24 significant bits, so its run of exact whole numbers ends at 16,777,216. C# still calls these conversions implicit because the size always fits: you can lose the last digits, never the scale.

            Constants are converted while compiling. `double half = 1 / 2;` is worked out by the compiler: 1 / 2 is int division, so 0, and the compiler stores 0.0 straight into the program. No division is left to run.

            One thing that isn't a conversion: `"Gold: " + gold`. There's no implicit conversion from int to string, which is why `string text = gold;` is CS0029. The `+` for strings is special: when one side is a string, it turns the other side into text by calling its `ToString` method.
            """,
        Examples =
        [
            new WorkedExample(
                "Widening happens by itself",
                """
                int gold = 1500;
                long bankedGold = gold;
                double goldAsDouble = gold;
                decimal goldAsDecimal = gold;

                Console.WriteLine("Banked: " + bankedGold);
                Console.WriteLine("As a double: " + goldAsDouble);
                Console.WriteLine("As a decimal: " + goldAsDecimal);

                char rune = 'Z';
                int runeCode = rune;
                Console.WriteLine("Rune code: " + runeCode);
                """,
                """
                There isn't a single cast in this program, and it compiles, because every conversion is a widening one.

                - `gold` is an int. A long, a double and a decimal can each hold any int, so the three assignments just work. All three print `1500`: a double with no fraction prints without a point.
                - `rune` is a char, and every char is secretly a number. Stored in an int, it shows its code: `Rune code: 90`.

                Now try the other direction. Add `int back = bankedGold;` and read the CS0266 error: a long might not fit in an int, so C# won't do it by itself.
                """),
            new WorkedExample(
                "Mixing types in one calculation",
                """
                int baseDamage = 12;
                double critMultiplier = 1.5;
                double critDamage = baseDamage * critMultiplier;
                Console.WriteLine("Crit: " + critDamage);

                int potions = 3;
                decimal potionPrice = 2.75m;
                decimal bill = potions * potionPrice;
                Console.WriteLine("Bill: " + bill + " gold");

                long totalXp = 3000000000;
                int questXp = 450;
                long newTotal = totalXp + questXp;
                Console.WriteLine("XP: " + newTotal);
                """,
                """
                Each calculation mixes two types, and each time the narrower one is widened to match the wider one before the operator runs.

                1. int × double: 12 becomes 12.0, and the answer is the double 18.0. It prints `Crit: 18`.
                2. int × decimal: 3 becomes a decimal, and the answer is a decimal: `Bill: 8.25 gold`.
                3. long + int: 450 becomes a long, and the answer is `XP: 3000000450`.

                The variable on the left has to be able to hold the answer's type. Change `critDamage` to an int and you'll get CS0266, because the answer is a double.
                """),
            new WorkedExample(
                "The conversion comes last",
                """
                int kills = 7;
                int battles = 2;
                double average = kills / battles;
                Console.WriteLine("Average: " + average);

                double killsSoFar = kills;
                double betterAverage = killsSoFar / battles;
                Console.WriteLine("Better average: " + betterAverage);
                """,
                """
                The first average prints `Average: 3`, not 3.5.

                - `kills / battles` is int divided by int, so it's int division (lesson 1.4.2): 3, with the half thrown away.
                - Only then is the 3 widened to the double 3.0 and stored. The conversion was real, but it came too late.

                The fix is to widen *before* dividing. `killsSoFar` is a double holding 7.0, so `killsSoFar / battles` is a double division, and it prints `Better average: 3.5`.

                Lesson 1.5.2 shows a shorter way to do this, with a cast.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                long gold = 500;
                int purse = gold;
                Console.WriteLine(purse);
                """,
                "What happens?",
                ["Error CS0266: a long can't go into an int without a cast", "It prints 500", "It prints 500.0", "Error CS0029"],
                0,
                "500 would fit, but the compiler only looks at the types. A long might not fit in an int, so C# wants you to ask with a cast."),
            new PredictQuestion(
                """
                int arrows = 10;
                int archers = 4;
                double each = arrows / archers;
                Console.WriteLine(each);
                """,
                "What does this print?",
                ["2", "2.5", "3", "Error CS0266"],
                0,
                "10 / 4 is int division, which gives 2. Only then is 2 widened to the double 2.0, which prints as 2."),
            new PredictQuestion(
                """
                char grade = 'C';
                int next = grade + 1;
                Console.WriteLine(next);
                """,
                "What does this print?",
                ["68", "D", "C1", "Error CS0029"],
                0,
                "grade is widened to its code, 67, and 67 + 1 is 68. An int prints as digits, not as a letter."),
            new PredictQuestion(
                """
                int level = 4;
                Console.WriteLine(level * 2.5);
                """,
                "What does this print?",
                ["10", "8", "10.5", "Error CS0266"],
                0,
                "level is widened to the double 4.0, so the answer is the double 10.0, which prints as 10. Nothing is stored in an int, so there's no CS0266."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Into a bigger box",
                Prompt = "The lifetime gold total is too big for an `int`. Without any cast, store `gold` in a `long` called `lifetimeGold`, add `hoard` to it, and print `Lifetime gold: 3000002500`.",
                StarterCode = """
                    int gold = 2500;
                    long hoard = 3000000000;
                    // Store gold in a long called lifetimeGold, add hoard to it, and print it.
                    """,
                ExpectedOutput = "Lifetime gold: 3000002500",
                MustContain = ["long lifetimeGold"],
                MustNotContain = ["(long)", "3000002500"],
                Hint = "long lifetimeGold = gold; needs no cast, because every int fits in a long. Then add hoard with +=.",
                Solution = """
                    int gold = 2500;
                    long hoard = 3000000000;
                    long lifetimeGold = gold;
                    lifetimeGold += hoard;
                    Console.WriteLine("Lifetime gold: " + lifetimeGold);
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Keep the half",
                Prompt = "The average hit should be 7.5, but the program prints `Average hit: 7`. Fix it **without a cast**: change the type of one variable so the division is done in doubles, and it prints `Average hit: 7.5`.",
                StarterCode = """
                    int totalDamage = 45;
                    int hits = 6;
                    double average = totalDamage / hits;
                    Console.WriteLine("Average hit: " + average);
                    """,
                ExpectedOutput = "Average hit: 7.5",
                MustNotContain = ["(double)", "7.5"],
                Hint = "In a division, if either side is a double, the other side is widened before dividing. Which variable could be a double from the start?",
                Solution = """
                    double totalDamage = 45;
                    int hits = 6;
                    double average = totalDamage / hits;
                    Console.WriteLine("Average hit: " + average);
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The potion bill",
                Prompt = "The compiler says **CS0266: Cannot implicitly convert type 'decimal' to 'int'**. Three potions at 2.45 gold each don't cost a whole number of gold. Change the type of `bill` so it prints `Bill: 7.35 gold`.",
                StarterCode = """
                    int potions = 3;
                    decimal price = 2.45m;
                    int bill = potions * price;
                    Console.WriteLine("Bill: " + bill + " gold");
                    """,
                ExpectedOutput = "Bill: 7.35 gold",
                MustNotContain = ["(int)", "7.35"],
                Hint = "potions is widened to a decimal for the multiplication, so the answer is a decimal. Store it in one.",
                Solution = """
                    int potions = 3;
                    decimal price = 2.45m;
                    decimal bill = potions * price;
                    Console.WriteLine("Bill: " + bill + " gold");
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Health as a fraction",
                Prompt = "Print the hero's health as a fraction of the maximum: `Health: 0.75`. Without a cast, copy `health` into a `double` variable first, then divide that by `maxHealth`.",
                StarterCode = """
                    int health = 45;
                    int maxHealth = 60;
                    // Copy health into a double variable, divide it by maxHealth, and print the answer.
                    """,
                ExpectedOutput = "Health: 0.75",
                MustContain = ["double "],
                MustNotContain = ["(double)", "0.75"],
                Hint = "double healthNow = health; widens by itself. Dividing a double by an int gives a double.",
                Solution = """
                    int health = 45;
                    int maxHealth = 60;
                    double healthNow = health;
                    double fraction = healthNow / maxHealth;
                    Console.WriteLine("Health: " + fraction);
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A month of milliseconds",
                Prompt = "The world clock counts milliseconds, and a day has 86,400,000 of them. The program should print `30 days: 2592000000 ms`, but the int multiplication overflows before its answer is widened to a long, so it prints a negative number. Fix it without a cast, by changing the type of one variable.",
                StarterCode = """
                    int msPerDay = 86400000;
                    int days = 30;
                    long totalMs = msPerDay * days;
                    Console.WriteLine("30 days: " + totalMs + " ms");
                    """,
                ExpectedOutput = "30 days: 2592000000 ms",
                MustNotContain = ["(long)", "2592000000"],
                Hint = "int × int is worked out as an int, and only the wrong answer gets widened. If one side is already a long, the other side is widened to match before multiplying.",
                Solution = """
                    long msPerDay = 86400000;
                    int days = 30;
                    long totalMs = msPerDay * days;
                    Console.WriteLine("30 days: " + totalMs + " ms");
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Grades apart",
                Prompt = "Work out how many letters apart two grades are by subtracting one char from the other. Each char is widened to its int code first. Store the answer in an int and print `Grades apart: 3`.",
                StarterCode = """
                    char bestGrade = 'A';
                    char myGrade = 'D';
                    // Subtract bestGrade from myGrade, store the answer in an int, and print it.
                    """,
                ExpectedOutput = "Grades apart: 3",
                MustContain = ["myGrade - bestGrade"],
                MustNotContain = ["3", "(int)"],
                Hint = "'D' is 68 and 'A' is 65, but you don't need the codes in your code: subtracting the chars does it for you.",
                Solution = """
                    char bestGrade = 'A';
                    char myGrade = 'D';
                    int gap = myGrade - bestGrade;
                    Console.WriteLine("Grades apart: " + gap);
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Compiles or not?",
                Prompt = """
                    For each line below, print `yes` if it compiles without a cast, or `no` if it doesn't. One word per line, in order.

                    ```
                    long a = 5;
                    int b = 5L;
                    double c = 'A';
                    decimal d = 2.5;
                    float e = 10;
                    ```
                    """,
                StarterCode = "// Print yes or no for each line in the prompt, in order.\n",
                ExpectedOutput = "yes\nno\nyes\nno\nyes",
                Hint = "Ask whether every value of the right-hand type fits in the variable's type. And remember that a number with a point is a double, which never converts to decimal by itself.",
                Solution = """
                    Console.WriteLine("yes");
                    Console.WriteLine("no");
                    Console.WriteLine("yes");
                    Console.WriteLine("no");
                    Console.WriteLine("yes");
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fix the item report",
                Prompt = "The item report has three bugs: one the compiler finds and two it can't. Fix them all **without a single cast**, so it prints `Budget: 43.2`, `Gear score: 15.7` and `Hoard: 2700000000 copper`. A level 15 rare staff's budget is level × rarity multiplier × slot weight; the gear score is the total item level over the number of slots; and the hoard of 27,000,000 gold is counted in copper, 100 to a gold.",
                StarterCode = """
                    int level = 15;
                    double rareMultiplier = 1.8;
                    double staffWeight = 1.6;
                    int budget = level * rareMultiplier * staffWeight;
                    Console.WriteLine("Budget: " + budget);

                    int totalItemLevel = 157;
                    int slots = 10;
                    double gearScore = totalItemLevel / slots;
                    Console.WriteLine("Gear score: " + gearScore);

                    int hoardGold = 27000000;
                    int copperPerGold = 100;
                    long hoardCopper = hoardGold * copperPerGold;
                    Console.WriteLine("Hoard: " + hoardCopper + " copper");
                    """,
                ExpectedOutput = "Budget: 43.2\nGear score: 15.7\nHoard: 2700000000 copper",
                MustNotContain = ["(double)", "(long)", "(int)", "43.2", "15.7", "2700000000"],
                Hint = "Fix the CS0266 error first. Then look for the two silent bugs: in each, the maths is done in a narrower type and the answer is widened too late. Make one value in each calculation the wider type from the start.",
                Solution = """
                    int level = 15;
                    double rareMultiplier = 1.8;
                    double staffWeight = 1.6;
                    double budget = level * rareMultiplier * staffWeight;
                    Console.WriteLine("Budget: " + budget);

                    double totalItemLevel = 157;
                    int slots = 10;
                    double gearScore = totalItemLevel / slots;
                    Console.WriteLine("Gear score: " + gearScore);

                    long hoardGold = 27000000;
                    int copperPerGold = 100;
                    long hoardCopper = hoardGold * copperPerGold;
                    Console.WriteLine("Hoard: " + hoardCopper + " copper");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.1.d1",
                Prompt = "Should print `Potions per fight: 2.5`, but it prints `Potions per fight: 2`.",
                BrokenCode = """
                    int potionsUsed = 5;
                    int fights = 2;
                    double perFight = potionsUsed / fights;
                    Console.WriteLine("Potions per fight: " + perFight);
                    """,
                ExpectedOutput = "Potions per fight: 2.5",
                Hint = "Both sides of the / are ints, so the half is thrown away before the answer becomes a double. Widen one side before dividing.",
                Solution = """
                    double potionsUsed = 5;
                    int fights = 2;
                    double perFight = potionsUsed / fights;
                    Console.WriteLine("Potions per fight: " + perFight);
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.1.d2",
                Prompt = "Should print `Gold: 250`. The compiler says **CS0029: Cannot implicitly convert type 'string' to 'int'**.",
                BrokenCode = """
                    int gold = "250";
                    Console.WriteLine("Gold: " + gold);
                    """,
                ExpectedOutput = "Gold: 250",
                Hint = "The quotes make the value text, and text never turns into a number by itself. This number is written straight into the code, so it doesn't need to be text at all.",
                Solution = """
                    int gold = 250;
                    Console.WriteLine("Gold: " + gold);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which of these compiles without a cast?",
                null,
                ["long total = someInt;", "int count = someLong;", "decimal price = someDouble;", "char letter = someInt;"],
                0,
                "Every int fits in a long, so it widens by itself. The others could lose data, or have no implicit conversion at all."),
            new QuizQuestion(
                "What type is `3 * 2.5m`?",
                null,
                ["decimal", "int", "double", "It doesn't compile"],
                0,
                "The int 3 is widened to a decimal to match 2.5m, so the answer is a decimal."),
            new QuizQuestion(
                "Why does `double average = 7 / 2;` hold 3?",
                null,
                ["7 / 2 is int division, done before the answer is widened", "A double can't hold 3.5", "Implicit conversions always round down", "7 and 2 are widened first, then rounded"],
                0,
                "The int division throws the half away first. The conversion to double happens afterwards, too late to bring it back."),
            new QuizQuestion(
                "What's the difference between CS0266 and CS0029?",
                null,
                ["CS0266 means a cast would work; CS0029 means there's no conversion at all", "CS0029 is a warning and CS0266 is an error", "They mean the same thing", "CS0266 is about strings and CS0029 about numbers"],
                0,
                "CS0266 ends with \"An explicit conversion exists (are you missing a cast?)\". CS0029 has no such hint, because no cast would help."),
            new QuizQuestion(
                "Why is there no implicit conversion between double and decimal?",
                null,
                ["Each can hold values the other can't", "decimal is always bigger", "double is always bigger", "They're the same type"],
                0,
                "A double reaches about 10 to the power of 308 but keeps only 15 to 17 digits. A decimal keeps 28 to 29 digits but only reaches about 7.9 × 10 to the power of 28. Neither fits inside the other."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.1.c1", "What is an implicit conversion?", "A conversion C# does by itself because nothing can be lost, like int to long, int to double or char to int. It's also called widening."),
            new RecapCard("1.5.1.c2", "Which number conversions are never implicit?", "Bigger to smaller (long to int, double to int), anything to char, and between double and decimal."),
            new RecapCard("1.5.1.c3", "Why does double avg = a / b; lose the fraction when a and b are ints?", "The int division happens first and only its answer is widened. Make one side a double before dividing."),
            new RecapCard("1.5.1.c4", "CS0266 or CS0029?", "CS0266: a conversion exists but might lose data, so ask for it with a cast. CS0029: there's no conversion at all, such as string to int."),
        ],
    };

    private static LessonContent ExplicitCasts() => new()
    {
        LessonId = "1.5.2",
        Concept = """
            Sometimes you really do want to squeeze a value into a smaller type: a damage roll of 17.9 into a whole number of hit points, a code number into a letter. C# won't do that by itself, because something might be lost. You ask for it with a **cast**: the type you want, in brackets, in front of the value.

            ```
            double rawDamage = 17.9;
            int damage = (int)rawDamage;
            ```

            A cast is an **explicit conversion**. The brackets are you signing for the risk: "I know this might lose something. Do it anyway." That's why the CS0266 message ends with "are you missing a cast?".

            Back to the cup and the bucket. You can pour a bucket into a cup, as long as you accept that whatever doesn't fit spills on the floor. A cast never warns you about the spill, so you need to know what gets lost.

            **What a cast loses:**

            - **The fraction.** A double, float or decimal cast to a whole-number type loses everything after the point, **toward zero**: `(int)17.9` is 17 and `(int)-17.9` is -17. A cast never rounds. When you want rounding, round first (lesson 1.5.7) or use `Convert` (lesson 1.5.4).
            - **The top of the number.** A whole number that doesn't fit in a smaller whole-number type **wraps**: the cast keeps only the low bits. If `light` is an int holding 300, `(byte)light` is 44, because 300 is 256 + 44. No error, no warning.
            - **Digits.** A double cast to a float keeps about 7 significant digits instead of 15 to 17.

            **Other casts you'll use:**

            - Between int and char: `(char)65` is `'A'`, and `(char)('A' + 2)` is `'C'`.
            - Between double and decimal, either way: `(decimal)distance`, `(double)price`.
            - Widening on purpose, to make the maths happen in a bigger type: `(long)a * b` multiplies in long, and `(double)kills / battles` divides in double.

            **Brackets matter.** A cast applies to the value straight after it, before any `*` or `/`. In `(int)price * quantity`, only price is cast, and its fraction is lost before the multiplication. In `(double)(kills / battles)`, the int division has already thrown the fraction away. Put the cast where you want the conversion to happen.

            **What you can't cast:** text to numbers, and bools to numbers. `(int)"42"` is **CS0030: Cannot convert type 'string' to 'int'**, and `(int)true` is CS0030 too. Text needs parsing (lesson 1.5.3).

            **Common errors:**

            - **CS0266**: the compiler asking you for a cast.
            - **CS0030**: no conversion exists, even with a cast.
            - **CS0221: Constant value '300' cannot be converted to a 'byte' (use 'unchecked' syntax to override)**: a cast of a constant that can't fit. The compiler can see it would wrap, so it stops you. Lesson 1.5.5 explains `unchecked`.
            - No error at all when a variable's value wraps or loses its fraction. Watching for that is your job.
            """,
        UnderTheHood = """
            Each numeric cast compiles to an IL conversion instruction. `(int)rawDamage` is `conv.i4`: convert to a 4-byte signed integer. For a double, that instruction **truncates**: it cuts off the fraction, which is the same as rounding toward zero. `(byte)light` is `conv.u1`: keep the lowest 8 bits, as an unsigned value.

            Wrapping is just those bits being cut off. 300 in binary is 1 0010 1100, nine bits. A byte has room for eight, so the top 1, worth 256, is lost and 0010 1100 is left, which is 44. Casting an int holding -1 to a byte keeps eight 1s, which is 255. Casting the long 3,000,000,000 to an int keeps its low 32 bits, and in two's complement (lesson 1.3.3) those mean -1,294,967,296.

            A double too big for the type is a different story. Cast a double holding ten billion to an int, and the C# rules say that in unchecked code, the default, the result is unspecified: don't rely on any particular value. In a `checked` context it throws an `OverflowException` instead (lesson 1.5.5).

            decimal is stricter. It has no processor instructions, so its casts are method calls, and they always check: casting a decimal that's too big for an int, or a double that's too big for a decimal, throws an `OverflowException`, checked or not.

            A double cast to a float rounds to the nearest float, and a float widened to a double is exact, because every float is also a double. A decimal cast to a double gives the nearest double, which can be slightly off, so keep money as decimal for as long as you can.

            These are **numeric** casts: the bits are reworked into a new value. The same bracket syntax also casts between classes, where nothing is converted and the same object is just treated as a different type. That's lesson 2.7.5.
            """,
        Examples =
        [
            new WorkedExample(
                "Losing the fraction",
                """
                double rawDamage = 17.9;
                int damage = (int)rawDamage;
                Console.WriteLine("Damage: " + damage);

                double knockback = -2.7;
                int knockbackSquares = (int)knockback;
                Console.WriteLine("Knockback: " + knockbackSquares);

                decimal price = 4.99m;
                int wholeGold = (int)price;
                Console.WriteLine("Whole gold: " + wholeGold);
                """,
                """
                Every cast here goes from a type with a fraction to an int, and every one loses the fraction.

                - 17.9 becomes `Damage: 17`. Not 18: a cast never rounds.
                - -2.7 becomes `Knockback: -2`. The fraction is cut off **toward zero**, so negative numbers go up, not down.
                - The decimal 4.99 becomes `Whole gold: 4`.

                Take the `(int)` off the first cast and read the CS0266 error. The compiler won't lose your .9 unless you sign for it.
                """),
            new WorkedExample(
                "Where the brackets go",
                """
                int kills = 7;
                int battles = 2;
                Console.WriteLine((double)kills / battles);
                Console.WriteLine((double)(kills / battles));

                decimal price = 2.5m;
                int quantity = 3;
                Console.WriteLine((int)price * quantity);
                Console.WriteLine((int)(price * quantity));
                """,
                """
                The same two casts, in different places, give four different answers.

                1. `(double)kills / battles`: kills becomes 7.0 first, so the division is done in doubles: `3.5`.
                2. `(double)(kills / battles)`: the brackets make the int division happen first, giving 3, and the cast turns that into 3.0: `3`.
                3. `(int)price * quantity`: price becomes 2, then 2 × 3: `6`.
                4. `(int)(price * quantity)`: 2.5 × 3 is 7.5, then the cast: `7`.

                A cast grabs the value straight after it. If that's a bracket, it waits for everything inside.
                """),
            new WorkedExample(
                "Wrapping, and letters from numbers",
                """
                int torchLight = 300;
                byte stored = (byte)torchLight;
                Console.WriteLine("Stored: " + stored);

                int letterCode = 'A' + 4;
                char letter = (char)letterCode;
                Console.WriteLine("Letter: " + letter);
                Console.WriteLine("Next letter: " + (char)(letter + 1));
                """,
                """
                - A byte holds 0 to 255. Casting 300 keeps only the low 8 bits, and the 256 is lost: `Stored: 44`. The program carries on as if nothing happened.
                - `'A' + 4` is the int 69. Cast to a char, it's the letter with that code: `Letter: E`.
                - `letter + 1` is the int 70, so it needs a cast back to a char: `Next letter: F`.

                Try `Console.WriteLine("Next letter: " + (letter + 1));` without the cast. It prints 70, because the sum is an int.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine((int)9.99);
                """,
                "What does this print?",
                ["9", "10", "9.99", "Error CS0266"],
                0,
                "A cast to a whole-number type loses the fraction. It never rounds up, however close the value is to 10."),
            new PredictQuestion(
                """
                int a = 7;
                int b = 2;
                Console.WriteLine((double)(a / b));
                """,
                "What does this print?",
                ["3", "3.5", "4", "Error CS0030"],
                0,
                "a / b is int division, so 3. The cast only turns that 3 into 3.0, which prints as 3."),
            new PredictQuestion(
                """
                int big = 260;
                byte small = (byte)big;
                Console.WriteLine(small);
                """,
                "What does this print?",
                ["4", "255", "260", "It crashes with an OverflowException"],
                0,
                "260 is 256 + 4. The cast keeps the low 8 bits, so the 256 is lost and 4 is left."),
            new PredictQuestion(
                """
                double drift = -3.8;
                Console.WriteLine((int)drift);
                """,
                "What does this print?",
                ["-3", "-4", "-3.8", "3"],
                0,
                "A cast cuts the fraction off toward zero, so -3.8 becomes -3. Math.Floor would give -4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Whole damage",
                Prompt = "The compiler says **CS0266: Cannot implicitly convert type 'double' to 'int'. An explicit conversion exists (are you missing a cast?)**. Add a cast so the program prints `Damage: 23`.",
                StarterCode = """
                    double rawDamage = 23.8;
                    int damage = rawDamage;
                    Console.WriteLine("Damage: " + damage);
                    """,
                ExpectedOutput = "Damage: 23",
                MustContain = ["(int)"],
                MustNotContain = ["Damage: 23"],
                Hint = "Put the type you want, in brackets, in front of rawDamage.",
                Solution = """
                    double rawDamage = 23.8;
                    int damage = (int)rawDamage;
                    Console.WriteLine("Damage: " + damage);
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Hits per round",
                Prompt = "The program prints `Hits per round: 3`, but it should print `Hits per round: 3.5`. Cast one of the ints to a `double` **before** the division.",
                StarterCode = """
                    int totalHits = 7;
                    int rounds = 2;
                    double hitsPerRound = totalHits / rounds;
                    Console.WriteLine("Hits per round: " + hitsPerRound);
                    """,
                ExpectedOutput = "Hits per round: 3.5",
                MustContain = ["(double)"],
                MustNotContain = ["3.5"],
                Hint = "(double)totalHits is 7.0. Dividing a double by an int gives a double.",
                Solution = """
                    int totalHits = 7;
                    int rounds = 2;
                    double hitsPerRound = (double)totalHits / rounds;
                    Console.WriteLine("Hits per round: " + hitsPerRound);
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e3",
                Tier = ExerciseTier.Core,
                Title = "The pawnbroker",
                Prompt = "The pawnbroker only pays in whole gold and always rounds down. Cast the sword's price to an `int` and print `Pawn price: 12`.",
                StarterCode = """
                    decimal swordPrice = 12.75m;
                    // Cast swordPrice to an int and print it.
                    """,
                ExpectedOutput = "Pawn price: 12",
                MustContain = ["(int)"],
                MustNotContain = ["Pawn price: 12"],
                Hint = "int pawnPrice = (int)swordPrice; For a positive number, losing the fraction is the same as rounding down.",
                Solution = """
                    decimal swordPrice = 12.75m;
                    int pawnPrice = (int)swordPrice;
                    Console.WriteLine("Pawn price: " + pawnPrice);
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Rune from a code",
                Prompt = "Each rune on the vault door is stored as a number. Cast `code` to a `char` and print `Rune: K`.",
                StarterCode = """
                    int code = 75;
                    // Cast code to a char and print it.
                    """,
                ExpectedOutput = "Rune: K",
                MustContain = ["(char)"],
                MustNotContain = ["'K'", "\"K\"", "Rune: K"],
                Hint = "char rune = (char)code; A char joined onto a string prints as its letter.",
                Solution = """
                    int code = 75;
                    char rune = (char)code;
                    Console.WriteLine("Rune: " + rune);
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "One grade better",
                Prompt = "Print the grade one better than `grade`, which is the letter before it in the alphabet: `Better grade: A`. Subtract 1 from the char, then cast the answer back to a `char`. Watch where the brackets go.",
                StarterCode = """
                    char grade = 'B';
                    // Work out the letter before grade and print it.
                    """,
                ExpectedOutput = "Better grade: A",
                MustContain = ["(char)"],
                MustNotContain = ["'A'", "\"A\"", "Better grade: A"],
                Hint = "grade - 1 is an int. (char)grade - 1 casts first and subtracts after, which is an int again. Put the subtraction in brackets, then cast.",
                Solution = """
                    char grade = 'B';
                    char betterGrade = (char)(grade - 1);
                    Console.WriteLine("Better grade: " + betterGrade);
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Total first, then the fraction",
                Prompt = "The merchant adds up the whole order and only then drops the fraction. The program prints `Total: 8`, but it should be `Total: 10`. Move the brackets.",
                StarterCode = """
                    decimal price = 2.6m;
                    int quantity = 4;
                    int total = (int)price * quantity;
                    Console.WriteLine("Total: " + total);
                    """,
                ExpectedOutput = "Total: 10",
                MustContain = ["(int)"],
                MustNotContain = ["10"],
                Hint = "Right now the cast turns 2.6 into 2 before the multiplication. Wrap price * quantity in brackets so the cast waits for the whole total.",
                Solution = """
                    decimal price = 2.6m;
                    int quantity = 4;
                    int total = (int)(price * quantity);
                    Console.WriteLine("Total: " + total);
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Gold and copper",
                Prompt = "Split the purse into whole gold and the copper left over, at 100 copper to a gold. Cast the purse to an `int` for the gold. Then take the gold away from the purse, multiply what's left by 100 and cast that too. Print `14 gold, 37 copper`.",
                StarterCode = """
                    decimal purse = 14.37m;
                    // Work out the whole gold, then the copper, and print them.
                    """,
                ExpectedOutput = "14 gold, 37 copper",
                MustContain = ["(int)"],
                MustNotContain = ["14 gold", "37 copper"],
                Hint = "purse - gold is 0.37, a decimal, because the int gold is widened to match. Multiply that by 100 inside the brackets of the second cast.",
                Solution = """
                    decimal purse = 14.37m;
                    int gold = (int)purse;
                    int copper = (int)((purse - gold) * 100);
                    Console.WriteLine(gold + " gold, " + copper + " copper");
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Health bar",
                Prompt = "Sharpen draws health bars 20 characters wide, rounding down. Work out the hero's health as a percentage and as a number of filled characters, both rounded down, and print `Health: 30%` and `Bar: 6 of 20`. Cast once to get the health as a `double` fraction of the maximum, then cast each answer back to an `int`.",
                StarterCode = """
                    int health = 37;
                    int maxHealth = 120;
                    const int BarWidth = 20;
                    // Work out the fraction as a double, then the percentage and the filled characters.
                    """,
                ExpectedOutput = "Health: 30%\nBar: 6 of 20",
                MustContain = ["(double)", "(int)"],
                MustNotContain = ["30", "6 of"],
                Hint = "The fraction is (double)health / maxHealth, about 0.31. Multiply it by 100 or by BarWidth inside brackets, then cast the whole thing to an int.",
                Solution = """
                    int health = 37;
                    int maxHealth = 120;
                    const int BarWidth = 20;

                    double fraction = (double)health / maxHealth;
                    int percent = (int)(fraction * 100);
                    int filled = (int)(fraction * BarWidth);

                    Console.WriteLine("Health: " + percent + "%");
                    Console.WriteLine("Bar: " + filled + " of " + BarWidth);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.2.d1",
                Prompt = "Should print `Average: 3.5`, but it prints `Average: 3`. There's a cast, but it's in the wrong place.",
                BrokenCode = """
                    int damageDealt = 7;
                    int turns = 2;
                    double average = (double)(damageDealt / turns);
                    Console.WriteLine("Average: " + average);
                    """,
                ExpectedOutput = "Average: 3.5",
                Hint = "By the time the cast runs, the int division has already thrown the half away. Cast damageDealt on its own.",
                Solution = """
                    int damageDealt = 7;
                    int turns = 2;
                    double average = (double)damageDealt / turns;
                    Console.WriteLine("Average: " + average);
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.2.d2",
                Prompt = "Should print `Level: 300`. The compiler says **CS0221: Constant value '300' cannot be converted to a 'byte' (use 'unchecked' syntax to override)**.",
                BrokenCode = """
                    byte level = (byte)300;
                    Console.WriteLine("Level: " + level);
                    """,
                ExpectedOutput = "Level: 300",
                Hint = "A byte only goes up to 255, so no cast can fit 300 into it. Choose a type that can hold 300, and then you won't need a cast at all.",
                Solution = """
                    int level = 300;
                    Console.WriteLine("Level: " + level);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `(int)8.99`?",
                null,
                ["8", "9", "8.99", "It doesn't compile"],
                0,
                "A cast to a whole-number type loses the fraction. It never rounds."),
            new QuizQuestion(
                "Which line gives error CS0030?",
                null,
                ["int n = (int)\"5\";", "int n = (int)5.5;", "char c = (char)66;", "long n = (long)5;"],
                0,
                "There's no conversion between string and int, not even with a cast. Text has to be parsed."),
            new QuizQuestion(
                "What does `(double)7 / 2` give?",
                null,
                ["3.5", "3", "4", "It doesn't compile"],
                0,
                "The cast applies to 7 first, so the division is done in doubles."),
            new QuizQuestion(
                "An int variable holds 256. What does casting it to a byte give?",
                null,
                ["0", "255", "256", "It crashes with an OverflowException"],
                0,
                "256 needs nine bits: a 1 and eight 0s. The cast keeps the low eight, which are all 0."),
            new QuizQuestion(
                "What happens to the fraction when you cast -4.6 to an int?",
                null,
                ["It's cut off toward zero, giving -4", "It's rounded to the nearest, giving -5", "It's rounded down, giving -5", "It's kept, giving -4.6"],
                0,
                "Casts truncate: they cut the fraction off toward zero, whatever the sign."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.2.c1", "What does a cast do?", "Asks for an explicit conversion that might lose data. The type goes in brackets in front of the value: (int)17.9 is 17."),
            new RecapCard("1.5.2.c2", "Does (int) round?", "No. It cuts the fraction off toward zero: (int)7.9 is 7 and (int)-7.9 is -7."),
            new RecapCard("1.5.2.c3", "What happens when you cast a value over 255 to a byte?", "If it's a variable, the cast keeps the low 8 bits and wraps: 300 becomes 44. If it's a constant, the compiler stops you with CS0221."),
            new RecapCard("1.5.2.c4", "(double)a / b or (double)(a / b)?", "(double)a / b. In the other one, the int division has already lost the fraction before the cast."),
        ],
    };

    private static LessonContent ParseAndTryParse() => new()
    {
        LessonId = "1.5.3",
        Concept = """
            Text that looks like a number isn't a number. `"42"` is a string of two characters, a '4' and a '2', and adding to it just joins more text on: `"42" + 1` is `"421"`. Whenever numbers arrive as text, from the player typing, a save file or a settings screen, you have to **parse** them: read the characters and build the number they spell out.

            Every number type has a `Parse` method that does exactly that:

            ```
            int gold = int.Parse("250");
            double weight = double.Parse("3.5");
            decimal price = decimal.Parse("2.99");
            bool hardMode = bool.Parse("true");
            ```

            Think of a shopkeeper reading a handwritten price tag. The ink isn't money, but it can be read as an amount of money. If the tag says "twelve-ish", though, there's nothing sensible to read.

            **Parse is strict.** `int.Parse` accepts digits, with an optional `+` or `-` in front and spaces around them, and nothing else. `" 12 "` works; `"12 arrows"`, `"3.5"`, `"1,000"` and `""` don't. When it can't read the text, it crashes with **System.FormatException: The input string 'twelve' was not in a correct format.** When the number is too big for the type, it crashes with **System.OverflowException: Value was either too large or too small for an Int32.**

            **TryParse never crashes.** Instead of throwing, it tells you whether it worked:

            ```
            bool ok = int.TryParse(typed, out int arrows);
            ```

            It gives back `true` and puts the number in `arrows`, or gives back `false` and sets `arrows` to 0. The `out` keyword means "this method fills this variable in for me", and `out int arrows` declares the variable right there in the call. Lesson 1.9.11 covers `out` properly. TryParse also copes with `null`, which is what `Console.ReadLine()` gives you when there's no more input.

            **Which one?** Use `TryParse` for anything a person typed or a file could have got wrong: bad input is normal, not a bug. Use `Parse` when the text should always be valid, so a crash would point at a real bug. Once you've learned `if` (unit 1.7), you'll write this shape all the time:

            ```
            if (int.TryParse(typed, out int potions))
            {
                Console.WriteLine("Buying " + potions);
            }
            ```

            **bool.Parse** accepts `"true"` and `"false"` in any mix of capitals, and nothing else: not `"yes"`, not `"1"`.

            **The other way round**, number to text, is `ToString()`: `gold.ToString()` is `"250"`. Joining a number onto a string with `+` calls it for you.

            **Common errors:**

            - **CS0029: Cannot implicitly convert type 'string' to 'int'**: text stored in a number without parsing it first.
            - **CS0030: Cannot convert type 'string' to 'int'**: an attempt to cast text. A cast can't read text; Parse can.
            - **FormatException** and **OverflowException**: Parse was given text it can't read, or a number that won't fit.
            """,
        UnderTheHood = """
            `int.Parse` reads the text one character at a time. It skips spaces, reads an optional sign, then for each digit multiplies the total so far by 10 and adds the digit: `"472"` becomes 4, then 47, then 472. If the total would pass `int.MaxValue`, it stops with an OverflowException. Any other character means a FormatException.

            `double.Parse` and `decimal.Parse` also accept a decimal point and thousands separators, and which characters those are depends on the **culture**: a country's rules for writing numbers. Sharpen runs programs in the en-US culture, so `"1,250.5"` is one thousand two hundred and fifty and a half. On a phone set to French or German, the comma is the decimal point, and the same text means something else. The en-US rules even read `"3,5"` as 35, because a thousands separator is allowed anywhere among the digits. For save files and anything else a program writes for itself, parse with `CultureInfo.InvariantCulture`, a fixed culture made for computers, so the file reads the same everywhere. That needs `using System.Globalization;`, and lesson 1.12.7 covers cultures.

            Why two methods? An exception is the right reaction to a bug, but a typing mistake isn't a bug, and exceptions are slow and awkward for something that happens all the time. So .NET uses the **Try pattern** everywhere: a `TryX` method returns a bool for success, and hands back its result through an `out` parameter. You'll meet it again with dictionaries (`TryGetValue`, lesson 3.2.2).

            An `out` parameter is passed by reference: TryParse writes straight into your variable. The compiler makes sure a method always assigns its out parameters, which is why `arrows` is guaranteed to hold something, 0 on failure, even though you never gave it a value. A variable declared with `out int` stays in scope after the call, so you can use it on the next line.

            `int.Parse(null)` throws an `ArgumentNullException`. `Console.ReadLine()` returns `string?`, and the `?` means the string might be null (lesson 2.13.3), so the compiler warns you when you hand it straight to Parse. TryParse is declared to accept null, so there's no warning.
            """,
        Examples =
        [
            new WorkedExample(
                "Text in, numbers out",
                """
                string goldText = "250";
                string priceText = "3.75";

                int gold = int.Parse(goldText);
                decimal price = decimal.Parse(priceText);

                Console.WriteLine("Gold after the sale: " + (gold + 50));
                Console.WriteLine("Two potions: " + price * 2);
                Console.WriteLine("Text joined: " + (goldText + 50));
                """,
                """
                - `int.Parse` reads "250" as the number 250, so adding 50 is real maths: `Gold after the sale: 300`.
                - `decimal.Parse` reads "3.75" as a decimal, and two potions cost `7.50`. A decimal keeps the two places it was given, so you see the trailing 0.
                - `goldText + 50` never parses anything. With a string on one side, `+` joins text: `Text joined: 25050`.

                Change `"250"` to `"250 gold"` and run it. It compiles, but crashes with a FormatException, because Parse only accepts the number.
                """),
            new WorkedExample(
                "TryParse never crashes",
                """
                bool firstOk = int.TryParse("12", out int arrows);
                Console.WriteLine(firstOk + " " + arrows);

                bool secondOk = int.TryParse("a dozen", out int moreArrows);
                Console.WriteLine(secondOk + " " + moreArrows);

                bool thirdOk = int.TryParse("99999999999", out int tooMany);
                Console.WriteLine(thirdOk + " " + tooMany);
                """,
                """
                Three attempts, and the program survives all of them.

                1. "12" is a fine int: `True 12`.
                2. "a dozen" isn't digits. Parse would crash; TryParse gives back false and sets the variable to 0: `False 0`.
                3. "99999999999" is digits, but too big for an int. Parse would throw an OverflowException; TryParse just says no: `False 0`.

                Each `out int` declares a new variable inside the call, and it's ready to use on the next line.
                """),
            new WorkedExample(
                "Reading what the player types",
                """
                Console.WriteLine("How many potions?");
                string? typed = Console.ReadLine();

                bool valid = int.TryParse(typed, out int potions);
                Console.WriteLine("Valid: " + valid);
                Console.WriteLine("Cost: " + potions * 3 + " gold");
                """,
                """
                This is the shape of every program that asks the player for a number.

                - `Console.ReadLine()` gives back whatever was typed, as text, or null if there's nothing to read.
                - `int.TryParse` turns it into a number if it can.
                - `potions * 3` happens before the joining, because `*` comes before `+` (lesson 1.4.3).

                Run it and type `4`: you'll see `Valid: True` and `Cost: 12 gold`. Run it again and type `four`: `Valid: False`, and the cost is 0 gold, because a failed TryParse leaves 0. With `if` (unit 1.7), you'll be able to ask again instead.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(int.Parse("40") + 2);
                """,
                "What does this print?",
                ["42", "402", "40 2", "Error CS0029"],
                0,
                "int.Parse turns the text into the number 40 before the + happens, so it's real addition."),
            new PredictQuestion(
                """
                Console.WriteLine("40" + 2);
                """,
                "What does this print?",
                ["402", "42", "Error CS0019", "It crashes with a FormatException"],
                0,
                "With a string on one side, + joins text. Nothing is parsed."),
            new PredictQuestion(
                """
                bool ok = int.TryParse("7.5", out int n);
                Console.WriteLine(ok + " " + n);
                """,
                "What does this print?",
                ["False 0", "True 7", "True 7.5", "It crashes with a FormatException"],
                0,
                "An int can't hold 7.5, so int.TryParse rejects the text, gives back false and sets n to 0. TryParse never throws for bad text."),
            new PredictQuestion(
                """
                int lives = int.Parse("three");
                Console.WriteLine(lives);
                """,
                "What happens?",
                ["It crashes with a FormatException", "It prints 3", "It prints 0", "Error CS0029"],
                0,
                "It compiles, because the code is valid C#. But \"three\" isn't digits, so Parse throws when the program runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the price tag",
                Prompt = "The price tag is text. Parse it with `int.Parse`, add the 5-gold bridge toll, and print `Price: 50`.",
                StarterCode = """
                    string tag = "45";
                    // Parse tag into an int, add 5, and print it.
                    """,
                ExpectedOutput = "Price: 50",
                MustContain = ["int.Parse("],
                MustNotContain = ["50"],
                Hint = "int price = int.Parse(tag) + 5; Parse first, then the + is real addition.",
                Solution = """
                    string tag = "45";
                    int price = int.Parse(tag) + 5;
                    Console.WriteLine("Price: " + price);
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Two potions",
                Prompt = "Parse the potion's cost with `decimal.Parse`, and print the price of two: `Total: 4.80`.",
                StarterCode = """
                    string costText = "2.40";
                    // Parse costText into a decimal and print the cost of two potions.
                    """,
                ExpectedOutput = "Total: 4.80",
                MustContain = ["decimal.Parse("],
                MustNotContain = ["4.8"],
                Hint = "decimal cost = decimal.Parse(costText); A decimal keeps its two places, so 2.40 × 2 prints as 4.80.",
                Solution = """
                    string costText = "2.40";
                    decimal cost = decimal.Parse(costText);
                    Console.WriteLine("Total: " + cost * 2);
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Level from the player",
                Prompt = "Read the hero's level with `Console.ReadLine()` and turn it into an int with `int.TryParse`. Print whether it worked, then the hero's health: 100 + level × 14 + vigour × 10. The check types `12`, so it prints `Valid: True` and `Health: 318`.",
                StarterCode = """
                    const int BaseHealth = 100;
                    int vigour = 5;

                    Console.WriteLine("Level?");
                    string? typed = Console.ReadLine();
                    // Parse typed, print whether it worked, then work out and print the health.
                    """,
                Input = ["12"],
                ExpectedOutput = "Level?\nValid: True\nHealth: 318",
                MustContain = ["int.TryParse("],
                MustNotContain = ["318"],
                Hint = "bool valid = int.TryParse(typed, out int level); Then level is a real int you can use in the health formula.",
                Solution = """
                    const int BaseHealth = 100;
                    int vigour = 5;

                    Console.WriteLine("Level?");
                    string? typed = Console.ReadLine();
                    bool valid = int.TryParse(typed, out int level);
                    Console.WriteLine("Valid: " + valid);

                    int health = BaseHealth + level * 14 + vigour * 10;
                    Console.WriteLine("Health: " + health);
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Don't crash on bad input",
                Prompt = "The player typed `lots`, and the program crashes with **System.FormatException: The input string 'lots' was not in a correct format.** Use `int.TryParse` instead of `int.Parse`, and print `Valid: False` and `Potions: 0`.",
                StarterCode = """
                    Console.WriteLine("How many potions?");
                    string? typed = Console.ReadLine();
                    int potions = int.Parse(typed);
                    Console.WriteLine("Potions: " + potions);
                    """,
                Input = ["lots"],
                ExpectedOutput = "How many potions?\nValid: False\nPotions: 0",
                MustContain = ["int.TryParse("],
                MustNotContain = ["int.Parse("],
                Hint = "TryParse gives back a bool and fills in the number through out: bool valid = int.TryParse(typed, out int potions);",
                Solution = """
                    Console.WriteLine("How many potions?");
                    string? typed = Console.ReadLine();
                    bool valid = int.TryParse(typed, out int potions);
                    Console.WriteLine("Valid: " + valid);
                    Console.WriteLine("Potions: " + potions);
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Joined, not added",
                Prompt = "The two chests' gold is stored as text, so `+` joins it and the program prints `Total: 1230`. Parse both and print `Total: 42`.",
                StarterCode = """
                    string chestOne = "12";
                    string chestTwo = "30";
                    Console.WriteLine("Total: " + chestOne + chestTwo);
                    """,
                ExpectedOutput = "Total: 42",
                MustContain = ["int.Parse("],
                MustNotContain = ["42"],
                Hint = "Even once they're parsed, \"Total: \" + a + b joins them, because + works left to right and starts with a string. Add the two numbers first, in their own variable.",
                Solution = """
                    string chestOne = "12";
                    string chestTwo = "30";
                    int total = int.Parse(chestOne) + int.Parse(chestTwo);
                    Console.WriteLine("Total: " + total);
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Settings from a file",
                Prompt = "A settings file saved the hard-mode switch as `TRUE`. Parse it with `bool.Parse` and print `Hard mode: True`. Then, using `!`, print `Easy mode: False`.",
                StarterCode = """
                    string savedHardMode = "TRUE";
                    // Parse savedHardMode, then print both lines.
                    """,
                ExpectedOutput = "Hard mode: True\nEasy mode: False",
                MustContain = ["bool.Parse(", "!"],
                MustNotContain = ["Hard mode: True", "Easy mode: False", "= true", "= false"],
                Hint = "bool.Parse doesn't mind capitals. !hardMode is the opposite of hardMode.",
                Solution = """
                    string savedHardMode = "TRUE";
                    bool hardMode = bool.Parse(savedHardMode);
                    Console.WriteLine("Hard mode: " + hardMode);
                    Console.WriteLine("Easy mode: " + !hardMode);
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two answers",
                Prompt = "The player is asked for two numbers of arrows, and types `14` and then `many`. Use `int.TryParse` on each, then print `First valid: True`, `Second valid: False` and `Total: 14`. A failed TryParse leaves 0, so the total still works.",
                StarterCode = """
                    Console.WriteLine("Arrows in the quiver?");
                    string? quiverText = Console.ReadLine();
                    Console.WriteLine("Arrows in the bag?");
                    string? bagText = Console.ReadLine();
                    // Parse both, print whether each worked, then print the total.
                    """,
                Input = ["14", "many"],
                ExpectedOutput = "Arrows in the quiver?\nArrows in the bag?\nFirst valid: True\nSecond valid: False\nTotal: 14",
                MustContain = ["int.TryParse("],
                MustNotContain = ["14"],
                Hint = "Give each TryParse its own bool and its own out variable. Add the two out variables, in brackets, for the total.",
                Solution = """
                    Console.WriteLine("Arrows in the quiver?");
                    string? quiverText = Console.ReadLine();
                    Console.WriteLine("Arrows in the bag?");
                    string? bagText = Console.ReadLine();

                    bool quiverValid = int.TryParse(quiverText, out int quiverArrows);
                    bool bagValid = int.TryParse(bagText, out int bagArrows);

                    Console.WriteLine("First valid: " + quiverValid);
                    Console.WriteLine("Second valid: " + bagValid);
                    Console.WriteLine("Total: " + (quiverArrows + bagArrows));
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The shop counter",
                Prompt = "The shop asks for a quantity and a price per item, and the check types `3` and `2.50`. Parse the quantity with `int.TryParse` and the price with `decimal.TryParse`. Print `Order valid: True` only if both worked, by combining the two bools with `&&` (lesson 1.4.7). Then print the total, `Total: 7.50 gold`, and the change from a 10-gold coin, `Change: 2.50 gold`.",
                StarterCode = """
                    Console.WriteLine("Quantity?");
                    string? quantityText = Console.ReadLine();
                    Console.WriteLine("Price?");
                    string? priceText = Console.ReadLine();
                    // Parse both, then print whether the order is valid, the total and the change from 10 gold.
                    """,
                Input = ["3", "2.50"],
                ExpectedOutput = "Quantity?\nPrice?\nOrder valid: True\nTotal: 7.50 gold\nChange: 2.50 gold",
                MustContain = ["int.TryParse(", "decimal.TryParse(", "&&"],
                MustNotContain = ["7.5", "2.5"],
                Hint = "decimal.TryParse works like int.TryParse, with out decimal price. An int times a decimal is a decimal, and so is 10 minus a decimal.",
                Solution = """
                    Console.WriteLine("Quantity?");
                    string? quantityText = Console.ReadLine();
                    Console.WriteLine("Price?");
                    string? priceText = Console.ReadLine();

                    bool quantityValid = int.TryParse(quantityText, out int quantity);
                    bool priceValid = decimal.TryParse(priceText, out decimal price);
                    Console.WriteLine("Order valid: " + (quantityValid && priceValid));

                    decimal total = quantity * price;
                    Console.WriteLine("Total: " + total + " gold");
                    Console.WriteLine("Change: " + (10 - total) + " gold");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.3.d1",
                Prompt = "Should print `Next level: 6`. The compiler says **CS0029: Cannot implicitly convert type 'string' to 'int'**.",
                BrokenCode = """
                    string savedLevel = "5";
                    int level = savedLevel;
                    Console.WriteLine("Next level: " + (level + 1));
                    """,
                ExpectedOutput = "Next level: 6",
                Hint = "The save file holds text, and text never becomes a number by itself. Parse it.",
                Solution = """
                    string savedLevel = "5";
                    int level = int.Parse(savedLevel);
                    Console.WriteLine("Next level: " + (level + 1));
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.3.d2",
                Prompt = "Should print `Weight: 2.5 kg`. It compiles, but crashes with **System.FormatException: The input string '2.5' was not in a correct format.**",
                BrokenCode = """
                    string weightText = "2.5";
                    int weight = int.Parse(weightText);
                    Console.WriteLine("Weight: " + weight + " kg");
                    """,
                ExpectedOutput = "Weight: 2.5 kg",
                Hint = "int.Parse only reads whole numbers. Which type can hold 2.5, and which Parse goes with it?",
                Solution = """
                    string weightText = "2.5";
                    double weight = double.Parse(weightText);
                    Console.WriteLine("Weight: " + weight + " kg");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `int.Parse(\"ten\")` do?",
                null,
                ["Crashes with a FormatException when it runs", "Gives back 10", "Gives back 0", "Fails to compile"],
                0,
                "Parse can only read digits. The code compiles, because it's valid C#, but it throws when it runs."),
            new QuizQuestion(
                "After `bool ok = int.TryParse(\"ten\", out int n);`, what are ok and n?",
                null,
                ["ok is false and n is 0", "ok is true and n is 10", "ok is false and n has no value", "It throws a FormatException"],
                0,
                "TryParse reports failure with false, and always sets its out variable: to 0 when it fails."),
            new QuizQuestion(
                "What is `\"5\" + 5`?",
                null,
                ["\"55\"", "10", "Error CS0019", "Error CS0029"],
                0,
                "With a string on one side, + turns the other side into text and joins them. To add, parse first."),
            new QuizQuestion(
                "The player types a number of potions. Which should you use?",
                null,
                ["int.TryParse, because bad typing is normal", "int.Parse, because it's shorter", "A cast: (int)typed", "typed.ToString()"],
                0,
                "TryParse reports bad input as false instead of crashing. A cast from string doesn't compile (CS0030)."),
            new QuizQuestion(
                "Which text does `bool.Parse` accept?",
                null,
                ["\"true\" or \"false\", in any mix of capitals", "\"yes\" and \"no\" as well", "\"1\" and \"0\" as well", "Anything: text that isn't \"true\" counts as false"],
                0,
                "Only true and false. Anything else is a FormatException."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.3.c1", "Parse or TryParse?", "Parse when the text must be valid: it throws if not. TryParse for anything a person or a file could get wrong: it gives back false instead of crashing."),
            new RecapCard("1.5.3.c2", "Where does TryParse put the number?", "In its out variable: int.TryParse(text, out int n). If parsing fails, n is 0."),
            new RecapCard("1.5.3.c3", "Can you cast a string to an int?", "No. (int)\"42\" is CS0030. Parse it instead: int.Parse(\"42\")."),
            new RecapCard("1.5.3.c4", "What can int.Parse throw?", "FormatException for text that isn't a whole number, OverflowException for one too big for an int, and ArgumentNullException for null."),
        ],
    };

    private static LessonContent TheConvertClass() => new()
    {
        LessonId = "1.5.4",
        Concept = """
            You've met two ways to change a value's type: casts for numbers, and Parse for text. The **Convert** class is a third. It's a toolbox with one method for each target type, and each method accepts almost any starting type: numbers, text, bools and chars.

            ```
            int damage = Convert.ToInt32(17.6);
            ```

            Think of the money changer at a busy port. Whatever coins you bring, there's a posted rate for them, and the changer follows posted rules: amounts are rounded to the nearest coin, and a deal too big for the till is refused, never quietly short-changed.

            **The method names use .NET's type names**, not the C# keywords: `ToInt32` for int (a 32-bit integer), `ToInt64` for long, `ToInt16` for short, `ToByte`, `ToDouble`, `ToSingle` for float, `ToDecimal`, `ToBoolean`, `ToChar` and `ToString`.

            **How Convert differs from a cast:**

            1. **It rounds.** `Convert.ToInt32(17.6)` is 18, where `(int)17.6` is 17. A value exactly halfway goes to the even neighbour, like `Math.Round`: `Convert.ToInt32(2.5)` is 2 and `Convert.ToInt32(3.5)` is 4.
            2. **It checks the range.** `Convert.ToByte(300)` crashes with an **OverflowException** instead of wrapping round to 44.
            3. **It handles bools.** `Convert.ToInt32(true)` is 1 and `Convert.ToInt32(false)` is 0. `Convert.ToBoolean(0)` is false, and any other number is true. A cast can't do either.

            **How Convert differs from Parse:**

            - `Convert.ToInt32("42")` reads text just like `int.Parse`, with the same FormatException for bad text.
            - But given `null`, it gives back 0 instead of crashing, and `Convert.ToBoolean` gives back false.
            - There's no Try version. For text a person typed, TryParse is still the right tool.

            **Other bases.** Convert can write and read numbers in binary, octal and hex, which goes nicely with the bitwise operators (lesson 1.4.8): `Convert.ToString(13, 2)` is `"1101"`, and `Convert.ToInt32("ff", 16)` is 255. The bases it accepts are 2, 8, 10 and 16.

            **Which tool when?**

            - A number into a smaller number, losing the fraction or wrapping on purpose: a cast.
            - Text a person typed: TryParse.
            - Text that must be valid: Parse.
            - Rounding to the nearest whole number with a range check, bools to numbers, and other bases: Convert.

            **Common errors:**

            - **FormatException**: text Convert can't read, like `Convert.ToInt32("12.5")` or `Convert.ToBoolean("yes")`.
            - **OverflowException**: a value outside the target type's range.
            - **InvalidCastException**: a pair Convert has no rule for, like `Convert.ToChar(true)`.
            """,
        UnderTheHood = """
            `Convert` is a static class (lesson 2.5.2) in the `System` namespace, so it's always there. Each method has an **overload** (lesson 1.9.6) for every starting type: `Convert.ToInt32` alone has versions that take a double, a decimal, a string, a bool, a char, a long and more. The compiler picks the one that matches your argument.

            The double version of `ToInt32` shows how the rounding works. It checks the value is in range, then casts to cut off the fraction, then looks at what was cut off. More than half? It adds 1. Exactly half? It adds 1 only if that makes the answer even. Otherwise it keeps the cast value. Out of range, it throws an `OverflowException`.

            The string version is short: if the text is null, it gives back 0; otherwise it calls `int.Parse` with the current culture. That's why its errors are exactly Parse's errors.

            `Convert.ToBoolean` of a number just compares it with zero, and `Convert.ToInt32` of a bool picks 1 or 0. A cast refuses both, because C# treats bools and numbers as different kinds of thing, even though the runtime stores a bool as a byte holding 0 or 1 (lesson 1.3.6).

            Convert also has versions that take an `object`, a value whose type is only known while the program runs. They work through an interface called `IConvertible` (interfaces are unit 2.8), which all the basic types implement. Its relative, `Convert.ChangeType(value, type)`, converts to a type you choose while the program runs, which is handy for code that reads data from files.

            In the base methods, negative numbers are written in two's complement (lesson 1.3.3), so `Convert.ToString(-1, 2)` is thirty-two 1s.
            """,
        Examples =
        [
            new WorkedExample(
                "Rounding, not chopping",
                """
                double averageDamage = 17.6;
                Console.WriteLine("Cast: " + (int)averageDamage);
                Console.WriteLine("Convert: " + Convert.ToInt32(averageDamage));

                Console.WriteLine("2.5 becomes " + Convert.ToInt32(2.5));
                Console.WriteLine("3.5 becomes " + Convert.ToInt32(3.5));
                """,
                """
                - The cast cuts off the .6: `Cast: 17`.
                - Convert rounds to the nearest whole number: `Convert: 18`.
                - Exactly halfway, Convert goes to the even neighbour: `2.5 becomes 2` and `3.5 becomes 4`. That's the same rule `Math.Round` uses by default, and lesson 1.5.7 explains why.

                Try `Convert.ToInt32(-17.6)`. It gives -18, the nearest whole number, where the cast gives -17.
                """),
            new WorkedExample(
                "Bools and bases",
                """
                bool hasKey = true;
                int keyCount = Convert.ToInt32(hasKey);
                Console.WriteLine("Keys: " + keyCount);
                Console.WriteLine("Alive: " + Convert.ToBoolean(0));

                int doorFlags = 13;
                Console.WriteLine("Flags: " + Convert.ToString(doorFlags, 2));
                Console.WriteLine("From hex: " + Convert.ToInt32("ff", 16));
                """,
                """
                - true becomes 1: `Keys: 1`. Handy for counting how many of several bools are true.
                - 0 becomes false: `Alive: False`. Any other number would be true.
                - 13 is 8 + 4 + 1, so in binary it's `Flags: 1101`. Each digit is one flag, and you can read which bits are set.
                - "ff" in base 16 is 15 × 16 + 15: `From hex: 255`.

                Change `(doorFlags, 2)` to `(doorFlags, 16)` and you'll see `d`, 13 in hex.
                """),
            new WorkedExample(
                "Wrapped or checked",
                """
                int torchLight = 200;
                int boosted = torchLight + 100;

                byte wrapped = (byte)boosted;
                Console.WriteLine("Cast: " + wrapped);

                byte checkedLight = Convert.ToByte(torchLight);
                Console.WriteLine("Convert: " + checkedLight);

                string? missing = null;
                Console.WriteLine("Missing: " + Convert.ToInt32(missing));
                """,
                """
                - 300 doesn't fit in a byte, and the cast wraps it without a word: `Cast: 44`.
                - 200 does fit, so Convert hands it over: `Convert: 200`.
                - A null string becomes 0: `Missing: 0`. `int.Parse` would have thrown.

                Now change `Convert.ToByte(torchLight)` to `Convert.ToByte(boosted)` and run it. Convert refuses: it crashes with an OverflowException rather than give you a wrong number.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Convert.ToInt32(9.7));
                """,
                "What does this print?",
                ["10", "9", "9.7", "It crashes"],
                0,
                "Convert rounds to the nearest whole number. A cast would give 9."),
            new PredictQuestion(
                """
                Console.WriteLine(Convert.ToInt32(4.5));
                """,
                "What does this print?",
                ["4", "5", "4.5", "It crashes"],
                0,
                "Exactly halfway goes to the even neighbour, and 4 is even."),
            new PredictQuestion(
                """
                Console.WriteLine(Convert.ToInt32(true) + Convert.ToInt32(true));
                """,
                "What does this print?",
                ["2", "True", "1", "Error CS0019"],
                0,
                "Each true becomes the int 1, and 1 + 1 is 2."),
            new PredictQuestion(
                """
                Console.WriteLine(Convert.ToByte(256));
                """,
                "What happens?",
                ["It crashes with an OverflowException", "It prints 0", "It prints 255", "It prints 256"],
                0,
                "Convert checks the range. 256 doesn't fit in a byte, so it throws instead of wrapping to 0 like a cast would."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Round the average",
                Prompt = "Use `Convert.ToInt32` to round the average hit to the nearest whole number, and print `Average hit: 24`.",
                StarterCode = """
                    double averageHit = 23.7;
                    // Round averageHit to the nearest int with Convert, and print it.
                    """,
                ExpectedOutput = "Average hit: 24",
                MustContain = ["Convert.ToInt32("],
                MustNotContain = ["24", "Math.Round"],
                Hint = "int rounded = Convert.ToInt32(averageHit); Unlike a cast, Convert rounds.",
                Solution = """
                    double averageHit = 23.7;
                    int rounded = Convert.ToInt32(averageHit);
                    Console.WriteLine("Average hit: " + rounded);
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Count the keys",
                Prompt = "Count the keys the hero carries: turn each bool into 1 or 0 with `Convert.ToInt32`, add them up, and print `Keys: 2`.",
                StarterCode = """
                    bool hasRedKey = true;
                    bool hasBlueKey = false;
                    bool hasGreenKey = true;
                    // Convert each bool to an int, add them, and print the total.
                    """,
                ExpectedOutput = "Keys: 2",
                MustContain = ["Convert.ToInt32("],
                MustNotContain = ["Keys: 2", "= 2"],
                Hint = "Convert.ToInt32(hasRedKey) is 1. Add three of those calls together.",
                Solution = """
                    bool hasRedKey = true;
                    bool hasBlueKey = false;
                    bool hasGreenKey = true;

                    int keys = Convert.ToInt32(hasRedKey) + Convert.ToInt32(hasBlueKey) + Convert.ToInt32(hasGreenKey);
                    Console.WriteLine("Keys: " + keys);
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Gold from the save",
                Prompt = "The save file stores gold as text. Turn it into an int with `Convert.ToInt32`, add the 300-gold quest reward, and print `Gold: 1550`.",
                StarterCode = """
                    string savedGold = "1250";
                    // Convert savedGold to an int, add 300, and print it.
                    """,
                ExpectedOutput = "Gold: 1550",
                MustContain = ["Convert.ToInt32("],
                MustNotContain = ["1550", "int.Parse"],
                Hint = "Convert.ToInt32 reads text the same way int.Parse does.",
                Solution = """
                    string savedGold = "1250";
                    int gold = Convert.ToInt32(savedGold) + 300;
                    Console.WriteLine("Gold: " + gold);
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Locks in binary",
                Prompt = "Each bit of a door's number says whether one of its locks is open (lesson 1.4.8). Print both doors in binary with `Convert.ToString(number, 2)`: `Door A: 101` and `Door B: 1100`.",
                StarterCode = """
                    int doorA = 5;
                    int doorB = 12;
                    // Print each door's number in binary.
                    """,
                ExpectedOutput = "Door A: 101\nDoor B: 1100",
                MustContain = ["Convert.ToString("],
                MustNotContain = ["101", "1100"],
                Hint = "Convert.ToString(doorA, 2) gives back text, which you can join onto \"Door A: \".",
                Solution = """
                    int doorA = 5;
                    int doorB = 12;
                    Console.WriteLine("Door A: " + Convert.ToString(doorA, 2));
                    Console.WriteLine("Door B: " + Convert.ToString(doorB, 2));
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Ember orange",
                Prompt = "Colours are often written in hex, two digits each for red, green and blue. Read each pair with `Convert.ToInt32(text, 16)` and print `Red: 255`, `Green: 140` and `Blue: 0`.",
                StarterCode = """
                    string redHex = "ff";
                    string greenHex = "8c";
                    string blueHex = "00";
                    // Read each hex pair as a number from 0 to 255 and print it.
                    """,
                ExpectedOutput = "Red: 255\nGreen: 140\nBlue: 0",
                MustContain = ["Convert.ToInt32(", ", 16)"],
                MustNotContain = ["255", "140"],
                Hint = "The second argument is the base. In base 16, the digits go 0 to 9 and then a to f.",
                Solution = """
                    string redHex = "ff";
                    string greenHex = "8c";
                    string blueHex = "00";

                    Console.WriteLine("Red: " + Convert.ToInt32(redHex, 16));
                    Console.WriteLine("Green: " + Convert.ToInt32(greenHex, 16));
                    Console.WriteLine("Blue: " + Convert.ToInt32(blueHex, 16));
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A fair share of XP",
                Prompt = "A companion's share of the XP should be rounded to the nearest whole point, but the cast cuts it down and the program prints `XP: 133`. Replace the cast with `Convert`, so it prints `XP: 134`.",
                StarterCode = """
                    double xpShare = 133.6;
                    int xp = (int)xpShare;
                    Console.WriteLine("XP: " + xp);
                    """,
                ExpectedOutput = "XP: 134",
                MustContain = ["Convert.ToInt32("],
                MustNotContain = ["(int)", "134"],
                Hint = "Convert.ToInt32 takes the double and rounds it to the nearest int.",
                Solution = """
                    double xpShare = 133.6;
                    int xp = Convert.ToInt32(xpShare);
                    Console.WriteLine("XP: " + xp);
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Missing from the save",
                Prompt = "An old save has no arrow count, so the value is `null`, and `int.Parse` crashes with an **ArgumentNullException**. Use `Convert.ToInt32`, which gives 0 for null, so it prints `Arrows: 0`.",
                StarterCode = """
                    string? savedArrows = null;
                    int arrows = int.Parse(savedArrows);
                    Console.WriteLine("Arrows: " + arrows);
                    """,
                ExpectedOutput = "Arrows: 0",
                MustContain = ["Convert.ToInt32("],
                MustNotContain = ["int.Parse(", "Arrows: 0"],
                Hint = "Swap int.Parse for Convert.ToInt32. Everything else stays the same.",
                Solution = """
                    string? savedArrows = null;
                    int arrows = Convert.ToInt32(savedArrows);
                    Console.WriteLine("Arrows: " + arrows);
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The chest report",
                Prompt = "A chest's record holds its lock difficulty in hex, whether it's trapped, and a roll for the gold inside. Using Convert for every conversion, print `Lock: 31`, the lock in binary as `Lock bits: 11111`, the trap as a number, `Traps: 1`, and the gold rounded to the nearest coin the way Convert rounds: `Gold: 48`. Watch what happens to the half.",
                StarterCode = """
                    string lockHex = "1f";
                    bool trapped = true;
                    double goldRoll = 48.5;
                    // Convert each value and print the four lines.
                    """,
                ExpectedOutput = "Lock: 31\nLock bits: 11111\nTraps: 1\nGold: 48",
                MustContain = ["Convert.ToInt32(", "Convert.ToString("],
                MustNotContain = ["31", "11111", "Traps: 1", "Gold: 48"],
                Hint = "Read the hex with base 16 and keep the number in a variable, so you can write it in base 2 too. 48.5 is exactly halfway, so Convert goes to the even neighbour.",
                Solution = """
                    string lockHex = "1f";
                    bool trapped = true;
                    double goldRoll = 48.5;

                    int lockDifficulty = Convert.ToInt32(lockHex, 16);
                    Console.WriteLine("Lock: " + lockDifficulty);
                    Console.WriteLine("Lock bits: " + Convert.ToString(lockDifficulty, 2));
                    Console.WriteLine("Traps: " + Convert.ToInt32(trapped));
                    Console.WriteLine("Gold: " + Convert.ToInt32(goldRoll));
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.4.d1",
                Prompt = "Should print `Rounded: 8`, but it prints `Rounded: 7`. A cast cuts the fraction off instead of rounding.",
                BrokenCode = """
                    double averageRoll = 7.8;
                    int rounded = (int)averageRoll;
                    Console.WriteLine("Rounded: " + rounded);
                    """,
                ExpectedOutput = "Rounded: 8",
                Hint = "Which Convert method gives back an int, rounded to the nearest?",
                Solution = """
                    double averageRoll = 7.8;
                    int rounded = Convert.ToInt32(averageRoll);
                    Console.WriteLine("Rounded: " + rounded);
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.4.d2",
                Prompt = "A torch's brightness is a byte, so the brightest it can be is 255. Should print `Brightness: 255`, but it crashes with **System.OverflowException: Value was either too large or too small for an unsigned byte.**",
                BrokenCode = """
                    int brightness = 180;
                    int boosted = brightness + 120;
                    byte stored = Convert.ToByte(boosted);
                    Console.WriteLine("Brightness: " + stored);
                    """,
                ExpectedOutput = "Brightness: 255",
                Hint = "Convert won't squeeze 300 into a byte. Cap the value at byte.MaxValue with Math.Min (lesson 1.4.9) before converting it.",
                Solution = """
                    int brightness = 180;
                    int boosted = brightness + 120;
                    byte stored = Convert.ToByte(Math.Min(boosted, byte.MaxValue));
                    Console.WriteLine("Brightness: " + stored);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `Convert.ToInt32(6.5)`?",
                null,
                ["6", "7", "6.5", "It crashes"],
                0,
                "Exactly halfway goes to the even neighbour, and 6 is even."),
            new QuizQuestion(
                "What are `(int)9.9` and `Convert.ToInt32(9.9)`?",
                null,
                ["9 and 10", "10 and 10", "9 and 9", "10 and 9"],
                0,
                "A cast cuts the fraction off; Convert rounds to the nearest."),
            new QuizQuestion(
                "How can you turn true into 1?",
                null,
                ["Convert.ToInt32(true)", "(int)true", "int.Parse(true)", "It can't be done"],
                0,
                "A cast between bool and int is CS0030, and int.Parse only takes text. Convert has a rule for it."),
            new QuizQuestion(
                "What does `Convert.ToString(6, 2)` give?",
                null,
                ["\"110\"", "\"6\"", "\"62\"", "\"011\""],
                0,
                "6 is 4 + 2, which is 110 in binary."),
            new QuizQuestion(
                "What does `Convert.ToInt32` give back for a null string?",
                null,
                ["0", "It throws an ArgumentNullException", "-1", "null"],
                0,
                "Convert treats a missing value as 0. int.Parse would throw."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.4.c1", "How is Convert.ToInt32(double) different from (int)?", "Convert rounds to the nearest whole number, halves going to the even one, and throws if the value won't fit. The cast cuts the fraction off."),
            new RecapCard("1.5.4.c2", "What does Convert.ToInt32 do with a null string?", "Gives back 0, where int.Parse would throw. Bad text still throws a FormatException."),
            new RecapCard("1.5.4.c3", "How do you write a number in binary, or read hex?", "Convert.ToString(number, 2) and Convert.ToInt32(text, 16). Bases 2, 8, 10 and 16 work."),
            new RecapCard("1.5.4.c4", "Which tool for text the player typed?", "TryParse. Convert has no Try version, and it throws on bad text."),
        ],
    };

    private static LessonContent OverflowCheckedAndUnchecked() => new()
    {
        LessonId = "1.5.5",
        Concept = """
            **Overflow** is when an answer is too big, or too far below zero, for its type. You met it in lesson 1.3.3: by default, an int that goes past `int.MaxValue` silently wraps round to a huge negative number. The program carries on with a wrong answer, and you might not notice for hours. A hero with two billion gold who earns a little more is suddenly two billion in debt.

            Think of an old car's mileage counter. When it passes 99,999 it rolls over to 00,000, and the car looks brand new. `checked` is like fitting a warning light that stops the car instead, so you find out at the moment it happens.

            **checked** makes integer overflow throw an **OverflowException** (**System.OverflowException: Arithmetic operation resulted in an overflow.**) instead of wrapping. It comes in two forms:

            ```
            int total = checked(gold + reward);

            checked
            {
                level++;
                xp = xp * 2;
            }
            ```

            The first checks one expression. The second checks every statement in its block.

            **unchecked** is the opposite: it says wrapping is what you want. Some formulas rely on wrapping, like the ones that make hash codes and random numbers, and writing `unchecked` tells the reader it's deliberate.

            **What checked covers:** the integer operators `+`, `-`, `*` and `/`, `++` and `--`, compound assignments such as `+=`, and casts between number types, including a double cast to an int. It doesn't cover the bitwise and shift operators. And it only covers the code written inside its brackets, not the inside of methods you call from there.

            **What it doesn't change:**

            - double and float never throw, checked or not. Too big becomes infinity.
            - decimal always throws on overflow, checked or not.
            - Parse and Convert always check and throw. TryParse gives back false.

            **Constants are checked while compiling.** When every value in a calculation is a constant, the compiler works it out itself, and if it overflows you get **CS0220: The operation overflows at compile time in checked mode**, before the program ever runs. A cast of a constant that won't fit is **CS0221**. Wrap either in `unchecked(...)` if you really mean it to wrap.

            **The best fix is usually a bigger type.** If a value can pass two billion, make it a long (lesson 1.3.5). If it has a real limit, like a level cap or a full quiver, keep it inside the limit with `Math.Min` or `Math.Clamp` (lesson 1.4.9). Then use `checked` to catch the overflows you didn't expect, so a bug crashes loudly while you're testing instead of quietly ruining a save.

            **Common errors:**

            - **CS0220**: a calculation with only constants overflows.
            - **CS0221**: a cast of a constant doesn't fit.
            - **OverflowException** while the program runs, inside `checked`.
            - No error at all for overflow outside `checked`. That's the default.
            """,
        UnderTheHood = """
            The difference is a few letters in the IL. Normally `a + b` on ints compiles to `add`, which wraps. Inside `checked` it compiles to `add.ovf`, which checks whether the result overflowed and throws if it did. There are `sub.ovf` and `mul.ovf` too, `.un` versions for unsigned types, and instructions such as `conv.ovf.u1` for checked casts. Each check is one extra test after the operation: tiny, but not free, which is why wrapping is the default.

            `checked` and `unchecked` are about the code you can see, not about time. A method you call from inside a `checked` block runs however it was compiled, so a checked block around someone else's method doesn't protect you from overflow inside it.

            A whole project can be switched to checked by default with the `CheckForOverflowUnderflow` setting in its project file, and then `unchecked` marks the places that are meant to wrap. Some teams turn it on while developing to catch bugs early. Sharpen compiles your programs with the C# default: unchecked.

            Constants are different because the compiler does their maths while compiling, a step called **constant folding**. C# treats constant expressions as checked unless you say `unchecked`, so an overflow there is a compile error, not a crash. With `const int Seed = 12345;`, the expression `unchecked(Seed * 1103515245)` compiles and wraps; without `unchecked`, it's CS0220.

            Why don't doubles throw? The IEEE 754 standard (lesson 1.3.4) defines what happens when a floating-point result is too big: it becomes positive or negative infinity, and nothing is thrown. decimal, which .NET implements in software, throws instead.

            Your own types can have checked versions of their operators too, which lesson 2.11.5 covers.
            """,
        Examples =
        [
            new WorkedExample(
                "A silent wrap, and the fix",
                """
                int vaultGold = 2000000000;
                int reward = 500000000;

                int wrapped = vaultGold + reward;
                Console.WriteLine("Wrapped: " + wrapped);

                long total = (long)vaultGold + reward;
                Console.WriteLine("As a long: " + total);
                """,
                """
                Two and a half billion doesn't fit in an int, whose top is about 2.1 billion.

                - `vaultGold + reward` is int maths. It wraps round, and the program cheerfully prints `Wrapped: -1794967296`.
                - `(long)vaultGold + reward` widens before adding, so the maths is done in long: `As a long: 2500000000`.

                Now change the first sum to `checked(vaultGold + reward)` and run it. Instead of a wrong number, you get an OverflowException, pointing straight at the line with the problem.
                """),
            new WorkedExample(
                "checked as a warning light",
                """
                int lootGold = 1200000000;
                int questGold = 800000000;
                int total = checked(lootGold + questGold);
                Console.WriteLine("Total: " + total);

                checked
                {
                    byte arrows = 250;
                    arrows += 5;
                    Console.WriteLine("Arrows: " + arrows);
                }
                """,
                """
                Nothing overflows here, so `checked` stays quiet.

                - Two billion fits in an int: `Total: 2000000000`.
                - `arrows += 5` hides a cast: it means `arrows = (byte)(arrows + 5)`. Inside `checked`, that cast is checked too. 255 fits, so it prints `Arrows: 255`.

                Change `+= 5` to `+= 6`. The quiver can't hold 256, and instead of quietly wrapping to 0, the program stops with an OverflowException.
                """),
            new WorkedExample(
                "unchecked on purpose",
                """
                const int Seed = 12345;
                int nextSeed = unchecked(Seed * 1103515245 + 12345);
                Console.WriteLine("Next seed: " + nextSeed);

                byte lowBits = unchecked((byte)300);
                Console.WriteLine("Low bits: " + lowBits);
                """,
                """
                Some formulas are built to wrap. Old games made dice rolls with this one: multiply the seed by a big number, add a little, and let it wrap. Each answer is the seed for the next roll. Unit 5.6 uses .NET's `Random` instead.

                - `Seed` is a constant, so the compiler does the maths, and it overflows. Without `unchecked`, that's CS0220. With it, the answer wraps: `Next seed: -740551042`.
                - `(byte)300` with a constant is CS0221 on its own. `unchecked` lets it keep the low 8 bits: `Low bits: 44`.

                Delete `unchecked` from the first line and read the error.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int score = int.MaxValue;
                score++;
                Console.WriteLine(score);
                """,
                "What does this print?",
                ["-2147483648", "2147483648", "2147483647", "It crashes with an OverflowException"],
                0,
                "Outside checked, overflow wraps silently, round to int.MinValue."),
            new PredictQuestion(
                """
                int score = int.MaxValue;
                score = checked(score + 1);
                Console.WriteLine(score);
                """,
                "What happens?",
                ["It crashes with an OverflowException", "It prints -2147483648", "It prints 2147483648", "Error CS0220"],
                0,
                "Inside checked, the overflow throws. It isn't CS0220, because score is a variable, not a constant."),
            new PredictQuestion(
                """
                byte arrows = 250;
                int total = checked(arrows + 10);
                Console.WriteLine(total);
                """,
                "What does this print?",
                ["260", "It crashes with an OverflowException", "4", "255"],
                0,
                "arrows + 10 is int maths (lesson 1.3.3), and 260 fits easily in an int. Nothing overflows."),
            new PredictQuestion(
                """
                Console.WriteLine(unchecked((byte)260));
                """,
                "What does this print?",
                ["4", "260", "255", "Error CS0221"],
                0,
                "unchecked lets the constant cast wrap: 260 is 256 + 4, and the 256 is lost."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A hoard too big for an int",
                Prompt = "The ledger counts copper, at 100 to a gold. The dragon's hoard of 25,000,000 gold is 2,500,000,000 copper, which won't fit in an int, so the program prints a negative number. Make the multiplication happen in long, and print `Hoard: 2500000000 copper`.",
                StarterCode = """
                    int hoardGold = 25000000;
                    int copperPerGold = 100;
                    int hoardCopper = hoardGold * copperPerGold;
                    Console.WriteLine("Hoard: " + hoardCopper + " copper");
                    """,
                ExpectedOutput = "Hoard: 2500000000 copper",
                MustNotContain = ["2500000000"],
                Hint = "Making only hoardCopper a long isn't enough: int × int is still worked out as an int. Cast one side to long before multiplying.",
                Solution = """
                    int hoardGold = 25000000;
                    int copperPerGold = 100;
                    long hoardCopper = (long)hoardGold * copperPerGold;
                    Console.WriteLine("Hoard: " + hoardCopper + " copper");
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Fit the warning light",
                Prompt = "Wrap the sum in `checked(...)`, so that if the vaults ever held too much copper, the program would stop instead of printing a wrong total. These numbers fit, so it prints `Copper: 1700000000`.",
                StarterCode = """
                    int northVault = 1200000000;
                    int southVault = 500000000;
                    int copper = northVault + southVault;
                    Console.WriteLine("Copper: " + copper);
                    """,
                ExpectedOutput = "Copper: 1700000000",
                MustContain = ["checked("],
                MustNotContain = ["1700000000"],
                Hint = "checked( goes in front of the sum, and the closing bracket after it: checked(a + b).",
                Solution = """
                    int northVault = 1200000000;
                    int southVault = 500000000;
                    int copper = checked(northVault + southVault);
                    Console.WriteLine("Copper: " + copper);
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A checked level-up",
                Prompt = "Put the level-up maths and the three prints inside a `checked` block, so any overflow in them would throw. Nothing overflows here, so it prints `Level: 21`, `XP: 41000` and `Health: 454`.",
                StarterCode = """
                    const int BaseHealth = 100;
                    int level = 20;
                    int xp = 28000;
                    int vigour = 6;

                    level++;
                    xp += 13000;
                    int health = BaseHealth + level * 14 + vigour * 10;

                    Console.WriteLine("Level: " + level);
                    Console.WriteLine("XP: " + xp);
                    Console.WriteLine("Health: " + health);
                    """,
                ExpectedOutput = "Level: 21\nXP: 41000\nHealth: 454",
                MustContain = ["checked"],
                MustNotContain = ["454", "41000"],
                Hint = "Write checked on its own line, then { on the next, then the lines to check, indented, then }. health is declared inside the block, so the prints must be inside it too.",
                Solution = """
                    const int BaseHealth = 100;
                    int level = 20;
                    int xp = 28000;
                    int vigour = 6;

                    checked
                    {
                        level++;
                        xp += 13000;
                        int health = BaseHealth + level * 14 + vigour * 10;

                        Console.WriteLine("Level: " + level);
                        Console.WriteLine("XP: " + xp);
                        Console.WriteLine("Health: " + health);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Twice the cap",
                Prompt = "The compiler says **CS0220: The operation overflows at compile time in checked mode**: twice the gold cap is too big for an int. Store the answer in a `long`, and make the maths happen in long by putting an `L` on the 2, so it prints `Doubled cap: 4000000000`.",
                StarterCode = """
                    const int GoldCap = 2000000000;
                    int doubledCap = GoldCap * 2;
                    Console.WriteLine("Doubled cap: " + doubledCap);
                    """,
                ExpectedOutput = "Doubled cap: 4000000000",
                MustContain = ["2L"],
                MustNotContain = ["4000000000"],
                Hint = "Changing only the variable to long isn't enough: GoldCap * 2 is still int maths. 2L is a long, so GoldCap is widened to match.",
                Solution = """
                    const int GoldCap = 2000000000;
                    long doubledCap = GoldCap * 2L;
                    Console.WriteLine("Doubled cap: " + doubledCap);
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Throws or fine?",
                Prompt = """
                    Each line below runs inside a `checked` block. Print `throws` if it would throw an OverflowException, or `fine` if it wouldn't. One word per line, in order.

                    ```
                    int a = int.MaxValue; a = a + 1;
                    double b = double.MaxValue; b = b * 2;
                    long c = int.MaxValue; c = c + 1;
                    byte d = 255; int e = d + 1;
                    byte f = 255; f = (byte)(f + 1);
                    ```
                    """,
                StarterCode = "// Print throws or fine for each line in the prompt, in order.\n",
                ExpectedOutput = "throws\nfine\nfine\nfine\nthrows",
                Hint = "checked only affects whole-number maths and casts. Ask, for each line: what type is the answer, and does it fit?",
                Solution = """
                    Console.WriteLine("throws");
                    Console.WriteLine("fine");
                    Console.WriteLine("fine");
                    Console.WriteLine("fine");
                    Console.WriteLine("throws");
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Seeds that wrap on purpose",
                Prompt = "Old games made dice rolls from a formula that's meant to wrap: next seed = seed × 1103515245 + 12345. Work out the next seed inside `unchecked(...)` and print it, then do the same again from the new seed. It prints `Seed 1: -740551042` and `Seed 2: -1492899873`.",
                StarterCode = """
                    int seed = 12345;
                    // Work out the next seed, print it, then do it again from the new seed.
                    """,
                ExpectedOutput = "Seed 1: -740551042\nSeed 2: -1492899873",
                MustContain = ["unchecked("],
                MustNotContain = ["740551042", "1492899873"],
                Hint = "seed = unchecked(seed * 1103515245 + 12345); seed is a variable, so it would wrap anyway, but unchecked says it's meant to, and keeps working if checking is ever turned on.",
                Solution = """
                    int seed = 12345;

                    seed = unchecked(seed * 1103515245 + 12345);
                    Console.WriteLine("Seed 1: " + seed);

                    seed = unchecked(seed * 1103515245 + 12345);
                    Console.WriteLine("Seed 2: " + seed);
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Show the cap, not a wrap",
                Prompt = "An old counter on the character sheet can only show an int. Add the two vaults as a `long`, then show at most `int.MaxValue` on the counter, using `Math.Min` and a cast back to an int. Print `Total: 2700000000` and `Shown: 2147483647`.",
                StarterCode = """
                    int vaultGold = 1800000000;
                    int hoardGold = 900000000;
                    int shown = vaultGold + hoardGold;
                    Console.WriteLine("Shown: " + shown);
                    """,
                ExpectedOutput = "Total: 2700000000\nShown: 2147483647",
                MustContain = ["Math.Min("],
                MustNotContain = ["2147483647", "2700000000"],
                Hint = "Math.Min(total, int.MaxValue) is a long that's never bigger than int.MaxValue, so casting it to an int can't wrap.",
                Solution = """
                    int vaultGold = 1800000000;
                    int hoardGold = 900000000;

                    long total = (long)vaultGold + hoardGold;
                    int shown = (int)Math.Min(total, int.MaxValue);

                    Console.WriteLine("Total: " + total);
                    Console.WriteLine("Shown: " + shown);
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The overflow-proof ledger",
                Prompt = "This ledger runs inside a `checked` block, and it crashes with **System.OverflowException: Arithmetic operation resulted in an overflow.** Keep the `checked` block and fix both overflows. The copper needs a type that can hold 3,000,000,000, and a quiver holds at most 255 arrows, so cap the sum with `Math.Min` before the cast. Print `Copper: 3000000000`, `Arrows: 255` and `Minutes: 108000`.",
                StarterCode = """
                    int goldEarned = 30000000;
                    int copperPerGold = 100;
                    byte arrows = 200;
                    int arrowsFound = 60;
                    int daysPlayed = 75;

                    checked
                    {
                        int copper = goldEarned * copperPerGold;
                        arrows = (byte)(arrows + arrowsFound);
                        int minutes = daysPlayed * 24 * 60;

                        Console.WriteLine("Copper: " + copper);
                        Console.WriteLine("Arrows: " + arrows);
                        Console.WriteLine("Minutes: " + minutes);
                    }
                    """,
                ExpectedOutput = "Copper: 3000000000\nArrows: 255\nMinutes: 108000",
                MustContain = ["checked", "Math.Min("],
                MustNotContain = ["3000000000", "255"],
                Hint = "Fix them one at a time, from the top: the crash always points at the first overflow. For the copper, the multiplication itself must be done in long. For the arrows, byte.MaxValue is the cap.",
                Solution = """
                    int goldEarned = 30000000;
                    int copperPerGold = 100;
                    byte arrows = 200;
                    int arrowsFound = 60;
                    int daysPlayed = 75;

                    checked
                    {
                        long copper = (long)goldEarned * copperPerGold;
                        arrows = (byte)Math.Min(arrows + arrowsFound, byte.MaxValue);
                        int minutes = daysPlayed * 24 * 60;

                        Console.WriteLine("Copper: " + copper);
                        Console.WriteLine("Arrows: " + arrows);
                        Console.WriteLine("Minutes: " + minutes);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.5.d1",
                Prompt = "Should print `Total: 2700000000`. It crashes with **System.OverflowException: Arithmetic operation resulted in an overflow.**",
                BrokenCode = """
                    int goldPerChest = 900000000;
                    int chests = 3;
                    int total = checked(goldPerChest * chests);
                    Console.WriteLine("Total: " + total);
                    """,
                ExpectedOutput = "Total: 2700000000",
                Hint = "checked did its job: the answer doesn't fit in an int. Do the multiplication in long, and store the answer in a long.",
                Solution = """
                    int goldPerChest = 900000000;
                    int chests = 3;
                    long total = checked((long)goldPerChest * chests);
                    Console.WriteLine("Total: " + total);
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.5.d2",
                Prompt = "Should print `Damage this season: 3000000000`. It crashes with **System.OverflowException: Arithmetic operation resulted in an overflow.** on the cast.",
                BrokenCode = """
                    double seasonDamage = 3000000000;
                    int shown = checked((int)seasonDamage);
                    Console.WriteLine("Damage this season: " + shown);
                    """,
                ExpectedOutput = "Damage this season: 3000000000",
                Hint = "Inside checked, a cast that doesn't fit throws. Three billion doesn't fit in an int. Which whole-number type does it fit in?",
                Solution = """
                    double seasonDamage = 3000000000;
                    long shown = checked((long)seasonDamage);
                    Console.WriteLine("Damage this season: " + shown);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `checked` do?",
                null,
                ["Makes integer overflow throw an OverflowException instead of wrapping", "Stops overflow from ever happening", "Checks the code for errors before it runs", "Makes every number a long"],
                0,
                "checked doesn't make room for bigger numbers. It turns a silent wrong answer into a loud crash."),
            new QuizQuestion(
                "Inside `checked`, a double variable holding double.MaxValue is doubled. What happens?",
                null,
                ["It becomes infinity, and nothing is thrown", "It throws an OverflowException", "It stays at double.MaxValue", "It wraps to a negative number"],
                0,
                "checked only affects whole-number maths and casts to whole numbers. Doubles follow IEEE 754 and become infinity."),
            new QuizQuestion(
                "What does error CS0220 mean?",
                null,
                ["A calculation with only constants overflows, found while compiling", "A variable overflows while the program runs", "A cast to a smaller type is missing", "A number was divided by zero"],
                0,
                "The compiler works out constant expressions itself and treats them as checked, so their overflow is a compile error."),
            new QuizQuestion(
                "When is `unchecked` the right choice?",
                null,
                ["When wrapping is what you want, as in a hash or seed formula", "To make all code faster", "To get rid of CS0266 errors", "Whenever an OverflowException happens"],
                0,
                "unchecked documents that the wrapping is deliberate. For overflow that's a bug, use a bigger type instead."),
            new QuizQuestion(
                "By default, what happens when an int variable overflows?",
                null,
                ["It wraps round silently", "It throws an OverflowException", "It stops at int.MaxValue", "It becomes a long"],
                0,
                "C# code is unchecked unless you say otherwise, so int.MaxValue + 1 becomes int.MinValue with no warning."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.5.c1", "What does an int do on overflow by default?", "It wraps round silently: int.MaxValue + 1 becomes int.MinValue. No error, no warning."),
            new RecapCard("1.5.5.c2", "How do you turn overflow into an error?", "checked(expression) or a checked { } block. Whole-number overflow inside it throws an OverflowException."),
            new RecapCard("1.5.5.c3", "Which types ignore checked?", "double and float never throw: they become infinity. decimal always throws, checked or not."),
            new RecapCard("1.5.5.c4", "What is CS0220?", "A calculation with only constants overflows. The compiler works constants out while compiling and treats them as checked."),
        ],
    };

    private static LessonContent FloatingPointTraps() => new()
    {
        LessonId = "1.5.6",
        Concept = """
            You know that a double can't store 0.1 exactly, and that `0.1 + 0.2` prints `0.30000000000000004` (lesson 1.3.4). Each error is tiny, but there are a handful of ways it turns into a real bug. This lesson is a field guide to those **floating-point traps**, so you can spot them before a player does.

            Think of measuring a long road with a ruler that's a hair too short. One measurement is near enough. Lay it end to end a thousand times and you're well out. Doubles are like that ruler: every operation can be off by a hair, and the hairs add up.

            **Trap 1: comparing with ==.** After any arithmetic, two doubles that should be equal often aren't. Check that they're close instead, within a small **tolerance**: `Math.Abs(a - b) < 0.000001` (lesson 1.4.9).

            **Trap 2: errors add up.** Add 0.1 ten times and you get `0.9999999999999999`, not 1. Every addition is rounded, and the roundings don't cancel out. Even the order matters: `(0.1 + 0.2) + 0.3` is `0.6000000000000001`, but `0.1 + (0.2 + 0.3)` is `0.6`.

            **Trap 3: casting after maths.** `0.29 * 100` is `28.999999999999996`, so `(int)(0.29 * 100)` is 28, not 29. A cast cuts the fraction off (lesson 1.5.2), and here the fraction is .999... Round first, then cast: `(int)Math.Round(price * 100)`.

            **Trap 4: big swallows small.** A float keeps about 7 significant digits. At 16,777,216 it can't hold the next whole number, so adding 1 changes nothing. A double lasts much longer, to about 9 quadrillion, but it has the same kind of limit. A world clock or a lifetime XP total kept in a float will quietly stop counting.

            **Trap 5: widening doesn't add precision.** After `float speed = 0.1f; double precise = speed;`, `precise` is `0.10000000149011612`: the float's error, now shown in full. A conversion can't bring back digits that were never stored.

            **Not every fraction is a trap.** Halves, quarters, eighths and other fractions made from powers of two are exact in binary, so `0.5 + 0.25 == 0.75` is true. Whole numbers in a double are exact too, up to about 9 quadrillion.

            **How to stay safe:**

            - **Money:** use decimal, or count the smallest coin in an int or long. Store a game's gold as whole copper, and there's no fraction to go wrong.
            - **Measurements** like distances, speeds and chances: double, compared with a tolerance.
            - **Round once, at the end,** when you show or store a number, not partway through.
            - **Round before you cast** to a whole number.

            **decimal isn't magic either.** It's exact for decimal fractions like 0.1, but 1/3 has no exact decimal form, so `1m / 3 * 3` is `0.9999999999999999999999999999`.

            **Common errors:** none. The compiler can't warn you about any of these, because the code is perfectly valid. The maths is just slightly off, which is what makes them traps.
            """,
        UnderTheHood = """
            Every double operation follows one rule, set by the IEEE 754 standard: work out the exact answer, then round it to the nearest double. So each `+`, `-`, `*` and `/` can add an error of up to half the gap between neighbouring doubles. Near 1, that gap is about 2.2 × 10^-16. Near a million it's about 1.2 × 10^-10. The gaps grow with the size of the number, because a double always keeps 53 significant binary digits.

            That one rule explains every trap. 0.1 is stored as slightly more than 0.1, and when ten of them are added, the roundings along the way leave the total exactly one double short of 1. `0.1 * 10` rounds only once, and that single rounding lands exactly on 1. Different paths, different roundings.

            It's also why the order of additions matters. In maths, addition is **associative**: `(a + b) + c` always equals `a + (b + c)`. With a rounding after every step, it isn't. When you add up a long list of numbers, adding the small ones together first loses less.

            When you subtract two nearly equal doubles, their matching leading digits cancel out and only the noisy trailing digits are left. This is called **catastrophic cancellation**, and it's why a tolerance should suit the size of the numbers. For values far from 1, compare against a **relative tolerance**: `Math.Abs(a - b) <= 1e-9 * Math.Max(Math.Abs(a), Math.Abs(b))`.

            A trap inside the trap: `double.Epsilon` sounds like a tolerance, but it's the smallest positive double there is, about 4.9 × 10^-324. Using it as a tolerance is the same as using ==.

            Printing changed in .NET Core 3.0. Since then, a double prints as the shortest text that reads back as exactly the same double, which is why you see `0.30000000000000004`. The older .NET Framework printed only 15 significant digits, which showed `0.3` and hid the error, so older code and older answers online might not match what you see.

            The same double operations on the same values give the same answer every time, so these errors are repeatable, not random. That's why the checks in this lesson can expect `28` exactly.
            """,
        Examples =
        [
            new WorkedExample(
                "Errors add up",
                """
                double drop = 0.1;
                double added = drop + drop + drop + drop + drop + drop + drop + drop + drop + drop;
                double multiplied = drop * 10;

                Console.WriteLine("Added ten times: " + added);
                Console.WriteLine("Times ten: " + multiplied);
                Console.WriteLine("Equal: " + (added == multiplied));
                Console.WriteLine("Close: " + (Math.Abs(added - multiplied) < 0.000001));
                """,
                """
                Ten drops of 0.1 should make 1, two ways.

                - Adding them one at a time rounds after every step, and the roundings pile up: `Added ten times: 0.9999999999999999`.
                - Multiplying rounds once, and lands exactly on 1: `Times ten: 1`.
                - So `==` says `Equal: False`, even though both should be 1.
                - The tolerance check says `Close: True`, which is the answer you actually wanted.

                Change `drop` to `0.5` and run it again. Halves are exact in binary, so both ways give 5 and `==` agrees.
                """),
            new WorkedExample(
                "Round before you cast",
                """
                double price = 0.29;
                double inCopper = price * 100;
                int castCopper = (int)inCopper;
                int roundedCopper = (int)Math.Round(inCopper);

                Console.WriteLine("Really: " + inCopper);
                Console.WriteLine("Cast: " + castCopper);
                Console.WriteLine("Rounded, then cast: " + roundedCopper);
                """,
                """
                A price of 0.29 gold should be 29 copper.

                - The multiplication gives `Really: 28.999999999999996`. The stored 0.29 is a hair below 0.29, and multiplying makes the hair a hundred times bigger.
                - The cast cuts off the .999...: `Cast: 28`. One copper has vanished.
                - Rounding first gives 29.0, and the cast just changes the type: `Rounded, then cast: 29`.

                Try 0.57 as well. It's 56.99999999999999 in doubles, so the cast alone gives 56.
                """),
            new WorkedExample(
                "Big swallows small",
                """
                float floatClock = 16777216f;
                floatClock = floatClock + 1;
                Console.WriteLine("Float clock: " + floatClock);

                double doubleClock = 16777216;
                doubleClock = doubleClock + 1;
                Console.WriteLine("Double clock: " + doubleClock);

                float speed = 0.1f;
                double widenedSpeed = speed;
                Console.WriteLine("Widened: " + widenedSpeed);
                """,
                """
                - 16,777,216 is 2 to the power of 24, the last point where a float can hold every whole number. 16,777,217 rounds back down, so adding 1 does nothing: `Float clock: 16777216`.
                - A double has room to spare: `Double clock: 16777217`.
                - The float 0.1f is about 0.1000000015. Widening it to a double copies that value exactly, and a double prints enough digits to show it: `Widened: 0.10000000149011612`.

                A float is fine for things like a speed on screen. For anything that counts up for hours, use a double, or better, a whole-number type.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                double price = 0.57;
                Console.WriteLine((int)(price * 100));
                """,
                "What does this print?",
                ["56", "57", "57.0", "58"],
                0,
                "0.57 * 100 is 56.99999999999999 in doubles, and the cast cuts the fraction off. Round first to get 57."),
            new PredictQuestion(
                """
                double half = 0.5;
                Console.WriteLine(half + half + half + half == 2.0);
                """,
                "What does this print?",
                ["True", "False", "2", "Error CS0019"],
                0,
                "0.5 is exact in binary, so there's no rounding error to add up."),
            new PredictQuestion(
                """
                float f = 0.1f;
                double d = f;
                Console.WriteLine(d == 0.1);
                """,
                "What does this print?",
                ["False", "True", "0.1", "Error CS0266"],
                0,
                "d holds the float's value, 0.10000000149011612, which isn't the double closest to 0.1."),
            new PredictQuestion(
                """
                decimal third = 1m / 3;
                Console.WriteLine(third * 3 == 1);
                """,
                "What does this print?",
                ["False", "True", "Error CS0019", "It crashes"],
                0,
                "1/3 has no exact decimal form, so third is 0.333... to 28 places, and three of those make 0.999..., not 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Tips in decimal",
                Prompt = "The innkeeper adds up three tips of 0.1 gold, and the program prints `Tips: 0.30000000000000004`. Money should be exact. Change the types so it prints `Tips: 0.3`.",
                StarterCode = """
                    double tip = 0.1;
                    double tips = tip + tip + tip;
                    Console.WriteLine("Tips: " + tips);
                    """,
                ExpectedOutput = "Tips: 0.3",
                MustContain = ["decimal"],
                MustNotContain = ["double", "0.3"],
                Hint = "Both variables need to be decimal, and a decimal literal needs an m on the end.",
                Solution = """
                    decimal tip = 0.1m;
                    decimal tips = tip + tip + tip;
                    Console.WriteLine("Tips: " + tips);
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Round before you cast",
                Prompt = "A price of 0.57 gold should be 57 copper, but the program prints `Copper: 56`, because 0.57 × 100 is really 56.99999999999999. Round with `Math.Round` before the cast, so it prints `Copper: 57`.",
                StarterCode = """
                    double priceInGold = 0.57;
                    int copper = (int)(priceInGold * 100);
                    Console.WriteLine("Copper: " + copper);
                    """,
                ExpectedOutput = "Copper: 57",
                MustContain = ["Math.Round("],
                MustNotContain = ["Copper: 57", "+ 1"],
                Hint = "Math.Round(priceInGold * 100) is 57.0, still a double. The cast then only changes the type.",
                Solution = """
                    double priceInGold = 0.57;
                    int copper = (int)Math.Round(priceInGold * 100);
                    Console.WriteLine("Copper: " + copper);
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e3",
                Tier = ExerciseTier.Core,
                Title = "On the mark?",
                Prompt = "The hero paces out three steps of 1.1 metres towards a mark 3.3 metres away. Print whether the distance equals the mark exactly, with `==`, and then whether they're within `Tolerance` of each other, with `Math.Abs`: `Exact: False` and `Close enough: True`.",
                StarterCode = """
                    const double Tolerance = 0.000001;
                    double step = 1.1;
                    double distance = step * 3;
                    double mark = 3.3;
                    // Print whether distance == mark, then whether they're within Tolerance.
                    """,
                ExpectedOutput = "Exact: False\nClose enough: True",
                MustContain = ["Math.Abs(", "=="],
                MustNotContain = ["True", "False"],
                Hint = "Math.Abs(distance - mark) is the size of the difference, whichever is bigger. Compare it with Tolerance using <.",
                Solution = """
                    const double Tolerance = 0.000001;
                    double step = 1.1;
                    double distance = step * 3;
                    double mark = 3.3;

                    Console.WriteLine("Exact: " + (distance == mark));
                    Console.WriteLine("Close enough: " + (Math.Abs(distance - mark) < Tolerance));
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Gold as copper",
                Prompt = "The supplies cost 0.1, 0.2 and 0.3 gold, and as doubles they add up to `0.6000000000000001`. Store each price as whole copper in an `int` instead (100 copper to a gold), add them up, and print `Total: 60 copper`.",
                StarterCode = """
                    double ropePrice = 0.1;
                    double torchPrice = 0.2;
                    double mapPrice = 0.3;
                    double total = ropePrice + torchPrice + mapPrice;
                    Console.WriteLine("Total: " + total + " gold");
                    """,
                ExpectedOutput = "Total: 60 copper",
                MustContain = ["int "],
                MustNotContain = ["double", "60"],
                Hint = "0.1 gold is 10 copper. Whole numbers in an int add up exactly.",
                Solution = """
                    int ropePrice = 10;
                    int torchPrice = 20;
                    int mapPrice = 30;
                    int total = ropePrice + torchPrice + mapPrice;
                    Console.WriteLine("Total: " + total + " copper");
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Exact or not?",
                Prompt = "Some fractions are exact in binary and some aren't. Print the result of each comparison, one per line, and let C# work them out: `0.5 + 0.25 == 0.75`, then `0.1 + 0.2 == 0.3`, then `0.125 * 8 == 1.0`.",
                StarterCode = "// Print the three comparisons from the prompt, in order.\n",
                ExpectedOutput = "True\nFalse\nTrue",
                MustContain = ["=="],
                MustNotContain = ["True", "False", "true", "false"],
                Hint = "Console.WriteLine can print a comparison directly: Console.WriteLine(1 + 1 == 2); prints True.",
                Solution = """
                    Console.WriteLine(0.5 + 0.25 == 0.75);
                    Console.WriteLine(0.1 + 0.2 == 0.3);
                    Console.WriteLine(0.125 * 8 == 1.0);
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A clock that stops",
                Prompt = "The world clock counts seconds in a float, and at 16,777,216 it stops: adding a second changes nothing, and it prints `Clock: 16777216`. Change its type so it keeps counting and prints `Clock: 16777217`.",
                StarterCode = """
                    float worldClock = 16777216f;
                    worldClock = worldClock + 1;
                    Console.WriteLine("Clock: " + worldClock);
                    """,
                ExpectedOutput = "Clock: 16777217",
                MustNotContain = ["float", "16777217"],
                Hint = "A double keeps about 15 to 17 significant digits instead of 7.",
                Solution = """
                    double worldClock = 16777216;
                    worldClock = worldClock + 1;
                    Console.WriteLine("Clock: " + worldClock);
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Small ones first",
                Prompt = "A float can't hold 16,777,217, so adding one coin at a time to a pile that big loses each coin, and the program prints `Total: 16777216`. Keep the floats, but change the order of the additions so the two coins are added to each other first. Then it prints `Total: 16777218`.",
                StarterCode = """
                    float bigPile = 16777216f;
                    float coin = 1f;
                    float total = bigPile + coin + coin;
                    Console.WriteLine("Total: " + total);
                    """,
                ExpectedOutput = "Total: 16777218",
                MustContain = ["float total"],
                MustNotContain = ["double", "16777218", "2f", "+ 2"],
                Hint = "+ works left to right, so bigPile + coin happens first and rounds away the coin. Brackets, or a different order, can make coin + coin happen first.",
                Solution = """
                    float bigPile = 16777216f;
                    float coin = 1f;
                    float total = bigPile + (coin + coin);
                    Console.WriteLine("Total: " + total);
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The copper ledger",
                Prompt = "Prices from an old save file are doubles: 0.29, 0.57 and 1.15 gold. Turn each into whole copper (× 100, rounded, then cast to an int), add them up, and print `Total: 201 copper`. Then turn the purse of 2.01 gold into copper the same way, and compare the two ints with `==`, printing `Exact change: True`.",
                StarterCode = """
                    double ropePrice = 0.29;
                    double lanternPrice = 0.57;
                    double tentPrice = 1.15;
                    double purse = 2.01;
                    // Turn each into whole copper, add up the prices, and check the purse holds exactly enough.
                    """,
                ExpectedOutput = "Total: 201 copper\nExact change: True",
                MustContain = ["Math.Round(", "=="],
                MustNotContain = ["201", "True"],
                Hint = "Without rounding, every one of these comes out a copper short: 0.29 × 100 is 28.999... Round each product, cast it, and compare the whole numbers, never the doubles.",
                Solution = """
                    double ropePrice = 0.29;
                    double lanternPrice = 0.57;
                    double tentPrice = 1.15;
                    double purse = 2.01;

                    int ropeCopper = (int)Math.Round(ropePrice * 100);
                    int lanternCopper = (int)Math.Round(lanternPrice * 100);
                    int tentCopper = (int)Math.Round(tentPrice * 100);
                    int totalCopper = ropeCopper + lanternCopper + tentCopper;
                    int purseCopper = (int)Math.Round(purse * 100);

                    Console.WriteLine("Total: " + totalCopper + " copper");
                    Console.WriteLine("Exact change: " + (purseCopper == totalCopper));
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.6.d1",
                Prompt = "A lantern costs 4.35 gold. Should print `Copper: 435`, but it prints `Copper: 434`.",
                BrokenCode = """
                    double lanternPrice = 4.35;
                    int copper = (int)(lanternPrice * 100);
                    Console.WriteLine("Copper: " + copper);
                    """,
                ExpectedOutput = "Copper: 435",
                Hint = "4.35 × 100 is 434.99999999999994 in doubles, and the cast cuts off the .999... Round before you cast.",
                Solution = """
                    double lanternPrice = 4.35;
                    int copper = (int)Math.Round(lanternPrice * 100);
                    Console.WriteLine("Copper: " + copper);
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.6.d2",
                Prompt = "The alchemist's scale should print `Balanced: True`, but it prints `Balanced: False`. The two pans are within a hair of each other.",
                BrokenCode = """
                    double leftPan = 0.4 + 0.2;
                    double rightPan = 0.6;
                    Console.WriteLine("Balanced: " + (leftPan == rightPan));
                    """,
                ExpectedOutput = "Balanced: True",
                Hint = "== asks whether they're exactly equal, and 0.4 + 0.2 is 0.6000000000000001. Check that the difference is smaller than a tiny tolerance instead.",
                Solution = """
                    const double Tolerance = 0.000001;
                    double leftPan = 0.4 + 0.2;
                    double rightPan = 0.6;
                    Console.WriteLine("Balanced: " + (Math.Abs(leftPan - rightPan) < Tolerance));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is `(int)(0.29 * 100)` equal to 28?",
                null,
                ["0.29 * 100 is 28.999999999999996, and the cast cuts the fraction off", "Casts always subtract 1", "0.29 is stored as exactly 0.28", "An int can't hold 29"],
                0,
                "The stored 0.29 is a hair too small, and the cast never rounds. Round first: (int)Math.Round(0.29 * 100) is 29."),
            new QuizQuestion(
                "What's the safest way to store gold prices?",
                null,
                ["decimal, or whole copper in an int or long", "double", "float", "string"],
                0,
                "decimal is exact for decimal fractions, and whole numbers of the smallest coin have no fraction at all."),
            new QuizQuestion(
                "Which sum is exact in doubles?",
                null,
                ["0.5 + 0.25", "0.1 + 0.2", "0.1 + 0.7", "1.1 + 2.2"],
                0,
                "Halves and quarters are built from powers of two, which binary stores exactly."),
            new QuizQuestion(
                "Is `double.Epsilon` a good tolerance for comparing doubles?",
                null,
                ["No: it's the smallest positive double, so it's as strict as ==", "Yes, that's what it's for", "Only for numbers bigger than 1", "Only for floats"],
                0,
                "double.Epsilon is about 4.9 × 10^-324. Choose a tolerance that suits your numbers, like 0.000001."),
            new QuizQuestion(
                "A float holds 16,777,216. What happens when you add 1?",
                null,
                ["Nothing: the answer rounds back to 16,777,216", "It becomes 16,777,217", "It wraps to a negative number", "It throws an OverflowException"],
                0,
                "A float keeps 24 significant bits, and 16,777,217 needs 25. The nearest float is 16,777,216."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.6.c1", "Why do doubles go slightly wrong?", "Most decimal fractions can't be stored exactly in binary, and every operation rounds its answer, so tiny errors appear and add up."),
            new RecapCard("1.5.6.c2", "How do you turn 0.29 × 100 into a whole number safely?", "Round first, then cast: (int)Math.Round(price * 100). The cast alone gives 28."),
            new RecapCard("1.5.6.c3", "How should a game store money?", "As decimal, or as whole numbers of the smallest coin, such as copper, in an int or long."),
            new RecapCard("1.5.6.c4", "Why can't a float count past 16,777,216 one at a time?", "It only keeps about 7 significant digits (24 bits), so 16,777,217 rounds back down. A double goes much further."),
        ],
    };

    private static LessonContent RoundingAndMidpointRounding() => new()
    {
        LessonId = "1.5.7",
        Concept = """
            **Rounding** swaps a number for a simpler one nearby: 7.62 for 7.6, or 219.615 XP for 220. Every rounding answers two questions. How many digits do you keep? And when the part you drop is *exactly* half, which way do you go?

            You've met `Math.Round` (lesson 1.4.9). Here are all four ways to call it:

            ```
            Math.Round(value)
            Math.Round(value, digits)
            Math.Round(value, mode)
            Math.Round(value, digits, mode)
            ```

            `digits` is how many decimal places to keep, and `mode` is a **MidpointRounding** value that picks the rule. It works with double and decimal, and gives back the same type it was given.

            Think of three companions splitting 100 copper. They get 33 each, and one copper is left over. Somebody has to take it, and a rounding rule is the agreement about who. Whatever you choose, choose it on purpose.

            **The two rules for halves:**

            - `MidpointRounding.ToEven`, the default: halves go to the even neighbour, so 2.5 → 2 and 3.5 → 4. This is **banker's rounding**.
            - `MidpointRounding.AwayFromZero`: halves go away from zero, the way most people learn at school, so 2.5 → 3 and -2.5 → -3.

            **Three directed rules**, which despite the name aren't about halves at all. They push every value the same way:

            - `MidpointRounding.ToZero`: toward zero, like a cast. 7.8 → 7.
            - `MidpointRounding.ToNegativeInfinity`: always down, like `Math.Floor`. -7.2 → -8.
            - `MidpointRounding.ToPositiveInfinity`: always up, like `Math.Ceiling`. 7.2 → 8.

            **Choosing a rule:**

            - **Numbers you show the player:** AwayFromZero matches what people expect.
            - **Totals over many values:** ToEven, because it rounds half the halves up and half of them down, so totals don't drift.
            - **Game rules that say "rounded down" or "rounded up":** a directed rule, or Floor and Ceiling.
            - **Money:** decimal, with whichever rule the shop's rules name. If nobody names one, AwayFromZero is what customers expect.

            **Three habits:**

            1. **Round once, at the end.** Rounding partway through and again later can change the answer. 2.46 rounded to one place (away from zero) is 2.5, and 2.5 rounded again is 3. But 2.46 rounded straight to a whole number is 2.
            2. **Use decimal when halves matter.** As a double, 1.005 is really 1.00499999..., just below halfway, so `Math.Round(1.005, 2, MidpointRounding.AwayFromZero)` is 1, not 1.01. As a decimal, `1.005m` is exact, and the same call gives 1.01.
            3. **Round, then cast.** `Math.Round` of a double is still a double. To get an int, cast the rounded value: `(int)Math.Round(xp)`.

            **Common errors:**

            - **CS0103: The name 'AwayFromZero' does not exist in the current context**: the rule needs its type in front, `MidpointRounding.AwayFromZero`.
            - **CS0266**: storing `Math.Round` of a double in an int, without a cast.
            - **CS0121**: `Math.Round(7)` with an int. An int could go to the double version or the decimal version, and neither is a better fit, so the call is ambiguous.
            """,
        UnderTheHood = """
            `MidpointRounding` is an **enum**: a type with a fixed set of named values (lesson 1.14.1). It lives in the `System` namespace, so it's always available. The three directed values were added in .NET Core 3.0. Older code uses `Math.Truncate`, `Math.Floor` and `Math.Ceiling` for the same jobs.

            ToEven is the default for a reason. IEEE 754 hardware rounds the result of every double operation to the nearest value, with ties going to even, so .NET's default matches the processor's own. And it's fair. Round 0.5, 1.5, 2.5 and 3.5 to whole numbers and add them up. Their true total is 8. AwayFromZero gives 1 + 2 + 3 + 4 = 10, which is 2 too high. ToEven gives 0 + 2 + 2 + 4 = 8. Over thousands of values, always rounding halves up pushes totals up, and ToEven doesn't.

            Rounding a double to two places can't give exactly 2.35, because no double is exactly 2.35. You get the double closest to it, which prints as 2.35. For a decimal, rounding is exact: `2.345m` really is halfway, and `Math.Round(2.345m, 2)` is exactly 2.34. Rounding a decimal also sets how many places it keeps, so it prints with exactly that many digits after the point, unless it had fewer to begin with.

            `digits` must be from 0 to 15 for a double, and from 0 to 28 for a decimal, or `Math.Round` throws an `ArgumentOutOfRangeException`.

            Other places round too: `Convert.ToInt32` uses ToEven (lesson 1.5.4), a cast truncates (lesson 1.5.2), and format strings round numbers for display (lesson 1.6.4). When the rule matters, round with `Math.Round` yourself, so the rule is written down where everyone can see it.
            """,
        Examples =
        [
            new WorkedExample(
                "Halves, two ways",
                """
                Console.WriteLine("ToEven 2.5: " + Math.Round(2.5));
                Console.WriteLine("ToEven 3.5: " + Math.Round(3.5));
                Console.WriteLine("AwayFromZero 2.5: " + Math.Round(2.5, MidpointRounding.AwayFromZero));
                Console.WriteLine("AwayFromZero -2.5: " + Math.Round(-2.5, MidpointRounding.AwayFromZero));
                Console.WriteLine("Not a half: " + Math.Round(2.51));
                """,
                """
                - With no mode, halves go to the even neighbour: `ToEven 2.5: 2` and `ToEven 3.5: 4`.
                - AwayFromZero sends halves outwards, whatever the sign: `3` and `-3`.
                - The rules only differ for exact halves. 2.51 is past halfway, so every rule that rounds to the nearest agrees: `Not a half: 3`.

                Add a line for `Math.Round(-2.5)`. ToEven gives -2, because -2 is the even neighbour.
                """),
            new WorkedExample(
                "Money to the copper",
                """
                decimal price = 4.125m;
                Console.WriteLine("Banker's: " + Math.Round(price, 2));
                Console.WriteLine("Shop: " + Math.Round(price, 2, MidpointRounding.AwayFromZero));

                decimal exactHalf = 1.005m;
                double almostHalf = 1.005;
                Console.WriteLine("Decimal 1.005: " + Math.Round(exactHalf, 2, MidpointRounding.AwayFromZero));
                Console.WriteLine("Double 1.005: " + Math.Round(almostHalf, 2, MidpointRounding.AwayFromZero));
                """,
                """
                - 4.125 is exactly halfway between 4.12 and 4.13. ToEven picks the even last digit: `Banker's: 4.12`. AwayFromZero goes up: `Shop: 4.13`.
                - As a decimal, 1.005 is exactly halfway, so it rounds up: `Decimal 1.005: 1.01`.
                - As a double, 1.005 is stored as slightly less than 1.005, so it isn't halfway at all, and it rounds down to 1.00, which prints as `Double 1.005: 1`.

                Same code, same rule, different answer. That's why money belongs in decimal.
                """),
            new WorkedExample(
                "Directed rounding, and rounding to an int",
                """
                double swing = 7.8;
                Console.WriteLine("ToZero: " + Math.Round(swing, MidpointRounding.ToZero));
                Console.WriteLine("Down: " + Math.Round(-7.2, MidpointRounding.ToNegativeInfinity));
                Console.WriteLine("Up: " + Math.Round(7.2, MidpointRounding.ToPositiveInfinity));

                double rawXp = 219.615;
                int xp = (int)Math.Round(rawXp);
                Console.WriteLine("XP: " + xp);
                """,
                """
                - The directed rules ignore how close the value is to a half. 7.8 goes toward zero: `ToZero: 7`. -7.2 goes down: `Down: -8`. 7.2 goes up: `Up: 8`.
                - `Math.Round(rawXp)` gives the double 220.0, and the cast just changes its type: `XP: 220`.

                Swap the last calculation for `(int)rawXp` and you'll get 219: a cast on its own never rounds.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Math.Round(6.5));
                """,
                "What does this print?",
                ["6", "7", "6.5", "Error CS0121"],
                0,
                "ToEven is the default, and 6 is the even neighbour."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Round(6.5, MidpointRounding.AwayFromZero));
                """,
                "What does this print?",
                ["7", "6", "6.5", "Error CS0103"],
                0,
                "AwayFromZero sends halves away from zero, so 6.5 goes up to 7."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Round(-1.5));
                """,
                "What does this print?",
                ["-2", "-1", "-1.5", "2"],
                0,
                "-1.5 is halfway between -1 and -2, and -2 is the even one."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Round(2.9, MidpointRounding.ToZero));
                """,
                "What does this print?",
                ["2", "3", "2.9", "0"],
                0,
                "ToZero is a directed rule: every value goes toward zero, halfway or not."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.7.e1",
                Tier = ExerciseTier.Core,
                Title = "School rounding",
                Prompt = "The average dice roll is 4.5, and the game shows it rounded the way players expect, with halves going up. Use `MidpointRounding.AwayFromZero` so it prints `Rounded: 5`.",
                StarterCode = """
                    double averageRoll = 4.5;
                    Console.WriteLine("Rounded: " + Math.Round(averageRoll));
                    """,
                ExpectedOutput = "Rounded: 5",
                MustContain = ["MidpointRounding.AwayFromZero"],
                MustNotContain = ["Rounded: 5", "Math.Ceiling"],
                Hint = "The rule goes after the value, separated by a comma: Math.Round(value, MidpointRounding.AwayFromZero).",
                Solution = """
                    double averageRoll = 4.5;
                    Console.WriteLine("Rounded: " + Math.Round(averageRoll, MidpointRounding.AwayFromZero));
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Price to the copper",
                Prompt = "Round the price to two decimal places, with halves going away from zero, and print `Price: 2.67`.",
                StarterCode = """
                    decimal price = 2.665m;
                    // Round price to two places, halves away from zero, and print it.
                    """,
                ExpectedOutput = "Price: 2.67",
                MustContain = ["Math.Round(", "MidpointRounding.AwayFromZero"],
                MustNotContain = ["2.67"],
                Hint = "Math.Round(price, 2, MidpointRounding.AwayFromZero): the value, the number of places, then the rule.",
                Solution = """
                    decimal price = 2.665m;
                    decimal rounded = Math.Round(price, 2, MidpointRounding.AwayFromZero);
                    Console.WriteLine("Price: " + rounded);
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Whole XP",
                Prompt = "The cast cuts the XP down to `XP: 219`. Round it to the nearest whole number with `Math.Round` first, then cast, so it prints `XP: 220`.",
                StarterCode = """
                    double rawXp = 219.615;
                    int xp = (int)rawXp;
                    Console.WriteLine("XP: " + xp);
                    """,
                ExpectedOutput = "XP: 220",
                MustContain = ["Math.Round("],
                MustNotContain = ["220", "Convert"],
                Hint = "Math.Round(rawXp) is the double 220.0. Put the cast in front of the whole call.",
                Solution = """
                    double rawXp = 219.615;
                    int xp = (int)Math.Round(rawXp);
                    Console.WriteLine("XP: " + xp);
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Repairs and sales",
                Prompt = "Repairs always round up to the next whole gold, and the pawnbroker always rounds down. Use `Math.Round` with `MidpointRounding.ToPositiveInfinity` for the repair and `MidpointRounding.ToNegativeInfinity` for the sale, and print `Repair: 13 gold` and `Sale: 8 gold`.",
                StarterCode = """
                    decimal repairCost = 12.1m;
                    decimal salePrice = 8.9m;
                    // Round the repair up and the sale down, and print both.
                    """,
                ExpectedOutput = "Repair: 13 gold\nSale: 8 gold",
                MustContain = ["MidpointRounding.ToPositiveInfinity", "MidpointRounding.ToNegativeInfinity"],
                MustNotContain = ["13", "Sale: 8", "Math.Ceiling", "Math.Floor"],
                Hint = "With no digits, Math.Round(value, mode) rounds to a whole number. The directed rules push every value one way, not just halves.",
                Solution = """
                    decimal repairCost = 12.1m;
                    decimal salePrice = 8.9m;

                    decimal repair = Math.Round(repairCost, MidpointRounding.ToPositiveInfinity);
                    decimal sale = Math.Round(salePrice, MidpointRounding.ToNegativeInfinity);

                    Console.WriteLine("Repair: " + repair + " gold");
                    Console.WriteLine("Sale: " + sale + " gold");
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The bias test",
                Prompt = "Round four average rolls, 0.5, 1.5, 2.5 and 3.5, to whole numbers and add them up: first with the default rule, then with `MidpointRounding.AwayFromZero`. Print `ToEven total: 8` and `AwayFromZero total: 10`. The true total is 8.",
                StarterCode = """
                    double rollOne = 0.5;
                    double rollTwo = 1.5;
                    double rollThree = 2.5;
                    double rollFour = 3.5;
                    // Add up the four rolls rounded the default way, then rounded away from zero.
                    """,
                ExpectedOutput = "ToEven total: 8\nAwayFromZero total: 10",
                MustContain = ["MidpointRounding.AwayFromZero"],
                MustNotContain = ["total: 8", "total: 10"],
                Hint = "Round each roll on its own, then add the four rounded values. A long line can carry on onto the next one.",
                Solution = """
                    double rollOne = 0.5;
                    double rollTwo = 1.5;
                    double rollThree = 2.5;
                    double rollFour = 3.5;

                    double evenTotal = Math.Round(rollOne) + Math.Round(rollTwo) + Math.Round(rollThree) + Math.Round(rollFour);
                    double awayTotal = Math.Round(rollOne, MidpointRounding.AwayFromZero)
                        + Math.Round(rollTwo, MidpointRounding.AwayFromZero)
                        + Math.Round(rollThree, MidpointRounding.AwayFromZero)
                        + Math.Round(rollFour, MidpointRounding.AwayFromZero);

                    Console.WriteLine("ToEven total: " + evenTotal);
                    Console.WriteLine("AwayFromZero total: " + awayTotal);
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Round once, at the end",
                Prompt = "Three healing salves cost 1.115 gold each. The shop rounds the bill, not each salve, to two places with halves going away from zero. The program rounds each salve first and prints `Bill: 3.36`. Round the total instead, so it prints `Bill: 3.35`.",
                StarterCode = """
                    decimal salvePrice = 1.115m;
                    int salves = 3;
                    decimal roundedPrice = Math.Round(salvePrice, 2, MidpointRounding.AwayFromZero);
                    decimal bill = roundedPrice * salves;
                    Console.WriteLine("Bill: " + bill);
                    """,
                ExpectedOutput = "Bill: 3.35",
                MustContain = ["MidpointRounding.AwayFromZero"],
                MustNotContain = ["3.35"],
                Hint = "Multiply first: 1.115 × 3 is 3.345. Then round that once.",
                Solution = """
                    decimal salvePrice = 1.115m;
                    int salves = 3;
                    decimal bill = Math.Round(salvePrice * salves, 2, MidpointRounding.AwayFromZero);
                    Console.WriteLine("Bill: " + bill);
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Healing to the nearest point",
                Prompt = "A potion heals 25% of maximum health, rounded to the nearest whole point with halves going up, and stored as an int. With 90 maximum health that's 22.5, so it should print `Heal: 23`, but it prints `Heal: 22`. Round with the right rule, then cast.",
                StarterCode = """
                    int maxHealth = 90;
                    double healFraction = 0.25;
                    int heal = (int)Math.Round(maxHealth * healFraction);
                    Console.WriteLine("Heal: " + heal);
                    """,
                ExpectedOutput = "Heal: 23",
                MustContain = ["MidpointRounding.AwayFromZero"],
                MustNotContain = ["23", "Math.Ceiling"],
                Hint = "The default rule sends 22.5 to the even neighbour, 22. Pass the rule as the second argument to Math.Round.",
                Solution = """
                    int maxHealth = 90;
                    double healFraction = 0.25;
                    int heal = (int)Math.Round(maxHealth * healFraction, MidpointRounding.AwayFromZero);
                    Console.WriteLine("Heal: " + heal);
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Share the reward",
                Prompt = "The hero and two companions split a 50-gold reward three ways. Each share is rounded to the copper, two decimal places, and the treasurer must never pay out more than the reward, so shares round toward zero. Print `Each share: 16.66`, then `Paid out: 49.98` and `Left over: 0.02`. Try the default rule first, and see why it's wrong here.",
                StarterCode = """
                    decimal reward = 50m;
                    int shares = 3;
                    // Work out each share, rounded toward zero to two places, then what's paid out and what's left.
                    """,
                ExpectedOutput = "Each share: 16.66\nPaid out: 49.98\nLeft over: 0.02",
                MustContain = ["MidpointRounding.ToZero"],
                MustNotContain = ["16.66", "49.98", "0.02"],
                Hint = "reward / shares is 16.666... With the default rule each share is 16.67, and three of those are 50.01: more than the reward. Round toward zero, then multiply the rounded share back up.",
                Solution = """
                    decimal reward = 50m;
                    int shares = 3;

                    decimal share = Math.Round(reward / shares, 2, MidpointRounding.ToZero);
                    decimal paidOut = share * shares;
                    decimal leftOver = reward - paidOut;

                    Console.WriteLine("Each share: " + share);
                    Console.WriteLine("Paid out: " + paidOut);
                    Console.WriteLine("Left over: " + leftOver);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.7.d1",
                Prompt = "The rules say halves round up, so this should print `Rounded: 3`. It prints `Rounded: 2`.",
                BrokenCode = """
                    double averageDamage = 2.5;
                    Console.WriteLine("Rounded: " + Math.Round(averageDamage));
                    """,
                ExpectedOutput = "Rounded: 3",
                Hint = "Math.Round's default sends halves to the even neighbour. Which MidpointRounding value sends them away from zero?",
                Solution = """
                    double averageDamage = 2.5;
                    Console.WriteLine("Rounded: " + Math.Round(averageDamage, MidpointRounding.AwayFromZero));
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.7.d2",
                Prompt = "Should print `Price: 4.13`. The compiler says **CS0103: The name 'AwayFromZero' does not exist in the current context**.",
                BrokenCode = """
                    decimal price = 4.125m;
                    decimal rounded = Math.Round(price, 2, AwayFromZero);
                    Console.WriteLine("Price: " + rounded);
                    """,
                ExpectedOutput = "Price: 4.13",
                Hint = "AwayFromZero belongs to the MidpointRounding type, so it needs the type's name and a dot in front.",
                Solution = """
                    decimal price = 4.125m;
                    decimal rounded = Math.Round(price, 2, MidpointRounding.AwayFromZero);
                    Console.WriteLine("Price: " + rounded);
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.7.d3",
                Prompt = "Should print `Heal: 23`. The compiler says **CS0266: Cannot implicitly convert type 'double' to 'int'. An explicit conversion exists (are you missing a cast?)**.",
                BrokenCode = """
                    double healing = 22.5;
                    int heal = Math.Round(healing, MidpointRounding.AwayFromZero);
                    Console.WriteLine("Heal: " + heal);
                    """,
                ExpectedOutput = "Heal: 23",
                Hint = "Math.Round of a double gives back a double, even when it has no fraction left. Cast the rounded answer.",
                Solution = """
                    double healing = 22.5;
                    int heal = (int)Math.Round(healing, MidpointRounding.AwayFromZero);
                    Console.WriteLine("Heal: " + heal);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `Math.Round(0.5)`?",
                null,
                ["0", "1", "0.5", "-1"],
                0,
                "The default is ToEven, and 0 is the even neighbour."),
            new QuizQuestion(
                "Which rule rounds 2.5 to 3 and 2.4 to 2, the way most people learn at school?",
                null,
                ["MidpointRounding.AwayFromZero", "MidpointRounding.ToEven", "MidpointRounding.ToZero", "MidpointRounding.ToPositiveInfinity"],
                0,
                "AwayFromZero only changes what happens to halves. ToPositiveInfinity would round 2.4 up to 3 as well."),
            new QuizQuestion(
                "Why is ToEven the default?",
                null,
                ["It rounds half the halves up and half down, so totals don't drift", "It's the only rule decimals support", "It always rounds down", "It's faster than the others"],
                0,
                "Always rounding halves up adds a little to every total. Banker's rounding cancels that out."),
            new QuizQuestion(
                "What is `Math.Round(9.99, MidpointRounding.ToZero)`?",
                null,
                ["9", "10", "9.9", "9.99"],
                0,
                "ToZero is directed: every value goes toward zero, however close it is to the next whole number."),
            new QuizQuestion(
                "Why use decimal when the halfway case matters?",
                null,
                ["A decimal like 2.345m is stored exactly, so it really is halfway", "Decimals round faster", "Math.Round only works with decimals", "Doubles can't be rounded"],
                0,
                "A double that looks like a half is often stored a hair above or below it, so the rule for halves might not apply at all."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.7.c1", "What does Math.Round do with halves by default?", "ToEven, or banker's rounding: 2.5 → 2 and 3.5 → 4. Pass MidpointRounding.AwayFromZero for 2.5 → 3."),
            new RecapCard("1.5.7.c2", "What do ToZero, ToNegativeInfinity and ToPositiveInfinity do?", "They push every value one way, not just halves: toward zero, down, and up."),
            new RecapCard("1.5.7.c3", "How do you get an int from Math.Round?", "Cast the rounded value: (int)Math.Round(x). Math.Round of a double is still a double."),
            new RecapCard("1.5.7.c4", "When should you round?", "Once, at the end, when you show or store a number. Use decimal when the exact halfway case matters."),
        ],
    };
}
