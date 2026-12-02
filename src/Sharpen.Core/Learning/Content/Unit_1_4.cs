namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.4, Operators and expressions: doing arithmetic, comparing and combining values, and the order it all happens in.</summary>
internal static class Unit_1_4
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ArithmeticOperators(),
        IntegerDivisionAndRemainder(),
        OperatorPrecedence(),
    ];

    private static LessonContent ArithmeticOperators() => new()
    {
        LessonId = "1.4.1",
        Concept = """
            An **operator** is a symbol that does something with values, like `+` or `*`. The values it works on are its **operands**. Put them together and you get an **expression**: anything that works out to a single value. `attack - armour` is an expression, and so are `42`, `health > 0` and `"Gold: " + gold`.

            C# has five **arithmetic operators**:

            - `+` adds: `12 + 5` is 17.
            - `-` subtracts: `12 - 5` is 7.
            - `*` multiplies: `12 * 5` is 60.
            - `/` divides: `12.0 / 5` is 2.4.
            - `%` gives the remainder after dividing: `12 % 5` is 2.

            Division and remainder hold some surprises with whole numbers, so lesson 1.4.2 is all about them.

            `-` and `+` also have **unary** forms, which take a single operand. `-damage` is the negative of damage, and it doesn't change `damage` itself. `+damage` is just damage, and you'll rarely see it.

            Think of a calculator that's strict about its buttons. Put two whole numbers in, and you get a whole number out. Put a whole number and a decimal in, and you get a decimal. It never guesses what you meant.

            **Every expression has a type.** C# works it out from the operands, never from where the answer is going:

            1. **int with int gives int.** `7 * 3` is the int 21.
            2. **Small types become int first.** byte, short and char are widened to int before any arithmetic (lessons 1.3.3 and 1.3.7).
            3. **The wider type wins.** int with long gives long. int with double gives double: `10 * 1.5` is 15.0, which prints as `15`. int with float gives float, and float with double gives double.
            4. **decimal mixes with whole numbers, but not with double or float.** `price * 2` is a decimal, but `price * 0.4` is **CS0019: Operator '*' cannot be applied to operands of type 'decimal' and 'double'**. Write `0.4m`.

            **Storing the answer.** The variable has to be able to hold the result's type. `int damage = attack * 1.5;` is **CS0266: Cannot implicitly convert type 'double' to 'int'**, because the answer is a double and might have a fraction. Make `damage` a double, or convert the answer to an int (unit 1.5 shows how, and what happens to the fraction).

            **Text isn't a number.** `"10" + 5` is "105", because `+` joins when one side is a string (lesson 1.3.8). And `"10" - 5` is **CS0019** again: there's no subtracting from text. A number that arrives as text, like something the player typed, has to be converted first (lesson 1.5.3).

            **Too big.** Integer results that are too big wrap round silently (lesson 1.3.3), and double results that are too big become infinity. Choosing a big enough type is the fix.

            **Common errors:**

            - **CS0266**: the result's type doesn't fit the variable.
            - **CS0019**: an operator that doesn't work on those types, like decimal with double, or `-` on a string.
            """,
        UnderTheHood = """
            Each arithmetic operator compiles to one IL instruction: `add`, `sub`, `mul`, `div` and `rem`, plus `neg` for unary minus. The same `add` instruction serves ints, longs and doubles. When the JIT compiler turns the IL into machine code, it looks at what's on the evaluation stack and picks the right processor instruction: integer addition for ints, floating-point addition for doubles.

            When the operands have different types, the C# compiler inserts a conversion first. For `level * 1.5`, with `level` an int, the IL loads level, converts it with `conv.r8` ("convert to an 8-byte real number", a double), loads 1.5 and multiplies two doubles. That hidden widening is rule 3 at work.

            `decimal` has no IL instruction, because processors have no decimal hardware. `price * 2` compiles to a call to a method, `decimal.op_Multiply`, which does the work in software. That's why decimal maths is slower (lesson 1.3.5).

            When every operand is a constant, the compiler does the sum itself: `60 * 60 * 24` appears in the program as 86400 (lesson 1.3.10).

            What happens when things go wrong depends on the type. Integer `add`, `sub` and `mul` wrap round on overflow. Floating-point operations never throw: they give infinity or NaN instead. Integer `div` and `rem` throw a `DivideByZeroException` when the divisor is zero. And decimal throws on overflow as well as on dividing by zero.
            """,
        Examples =
        [
            new WorkedExample(
                "A round of combat in numbers",
                """
                int attack = 18;
                int armour = 6;
                int health = 50;

                int damage = attack - armour;
                health = health - damage;
                int criticalDamage = damage * 2;

                Console.WriteLine("Damage: " + damage);
                Console.WriteLine("Health left: " + health);
                Console.WriteLine("A critical hit would deal: " + criticalDamage);
                """,
                """
                Three expressions, each using values worked out before it.

                - `attack - armour` is 18 - 6, so `damage` is 12.
                - `health - damage` is 50 - 12, stored back in `health`: 38.
                - `damage * 2` is 24.

                It prints `Damage: 12`, `Health left: 38` and `A critical hit would deal: 24`. Every operand is an int, so every answer is an int. Make `armour` 20 and predict what happens to the damage.
                """),
            new WorkedExample(
                "The type of the answer",
                """
                int level = 15;
                double rarityMultiplier = 1.8;
                double slotWeight = 1.6;
                double budget = level * rarityMultiplier * slotWeight;
                Console.WriteLine("Stat budget: " + budget);

                int potions = 7;
                int heroes = 2;
                int potionsEach = potions / heroes;
                double fairShare = potions / 2.0;
                Console.WriteLine("Potions each: " + potionsEach);
                Console.WriteLine("A fair share: " + fairShare);
                """,
                """
                An item's stat budget is its level × a rarity multiplier × a weight for its slot. A level 15 rare weapon gets 15 × 1.8 × 1.6.

                - `level * rarityMultiplier` is an int times a double, so level is widened and the answer is the double 27.0. Times 1.6, that's 43.2. It prints `Stat budget: 43.2`.
                - `potions / heroes` is an int divided by an int, so the answer is an int: 3, with the leftover potion thrown away.
                - `potions / 2.0` has a double on one side, so it's a double: 3.5.

                It prints `Potions each: 3` and `A fair share: 3.5`. Lesson 1.4.2 explains the 3.
                """),
            new WorkedExample(
                "Numbers in text aren't numbers",
                """
                string goldText = "10";
                int gold = 10;

                Console.WriteLine(goldText + 5);
                Console.WriteLine(gold + 5);
                Console.WriteLine(-gold);
                Console.WriteLine(gold);
                """,
                """
                - `goldText` holds the characters 1 and 0, not the number ten. With a string on the left, `+` joins, so it prints `105`.
                - `gold + 5` adds two ints and prints `15`.
                - `-gold` is unary minus. It prints `-10`, but it doesn't change `gold`, which still prints `10` on the last line.

                Try `goldText - 5` and read the CS0019 error.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(10 * 2.5);
                """,
                "What does this print?",
                ["25", "25.0", "20", "An error, because an int can't be multiplied by a double"],
                0,
                "The int 10 is widened to a double, and the answer is the double 25.0. A double with nothing after the point prints without it."),
            new PredictQuestion(
                """
                int damage = 12 * 1.5;
                Console.WriteLine(damage);
                """,
                "What happens?",
                ["Error CS0266: the answer is a double, which won't go into an int", "It prints 18", "It prints 18.0", "It prints 12"],
                0,
                "The type of 12 * 1.5 is double, whatever its value. A double can't be stored in an int without a conversion."),
            new PredictQuestion(
                """
                Console.WriteLine("7" + 3);
                """,
                "What does this print?",
                ["73", "10", "7 3", "Error CS0019"],
                0,
                "\"7\" is text, so + joins the 3 on as text."),
            new PredictQuestion(
                """
                decimal price = 10m;
                Console.WriteLine(price * 2);
                """,
                "What does this print?",
                ["20", "20.0", "Error CS0019", "20m"],
                0,
                "decimal mixes happily with whole numbers. It's double and float that it refuses."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Damage after armour",
                Prompt = "Declare `int damage = attack - armour;`, then print `Damage: ` followed by it.",
                StarterCode = """
                    int attack = 22;
                    int armour = 9;
                    // Work out the damage, then print it.
                    """,
                ExpectedOutput = "Damage: 13",
                MustContain = ["attack - armour"],
                MustNotContain = ["13"],
                Hint = "One line for the subtraction, one for Console.WriteLine(\"Damage: \" + damage);",
                Solution = """
                    int attack = 22;
                    int armour = 9;
                    int damage = attack - armour;
                    Console.WriteLine("Damage: " + damage);
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Double it",
                Prompt = "A critical hit does double damage. Work out `damage * 2` in a variable called `criticalDamage`, then print `Critical hit: 34`.",
                StarterCode = """
                    int damage = 17;
                    // Work out criticalDamage, then print it.
                    """,
                ExpectedOutput = "Critical hit: 34",
                MustContain = ["damage * 2"],
                MustNotContain = ["34"],
                Hint = "int criticalDamage = damage * 2; then join it onto \"Critical hit: \".",
                Solution = """
                    int damage = 17;
                    int criticalDamage = damage * 2;
                    Console.WriteLine("Critical hit: " + criticalDamage);
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Split the loot",
                Prompt = "Three heroes share 90 gold equally. Work out each share with `gold / heroes`, then print `Each hero gets 30 gold`.",
                StarterCode = """
                    int gold = 90;
                    int heroes = 3;
                    // Work out each hero's share, then print it.
                    """,
                ExpectedOutput = "Each hero gets 30 gold",
                MustContain = ["gold / heroes"],
                MustNotContain = ["30"],
                Hint = "int share = gold / heroes; The message is three parts joined with +.",
                Solution = """
                    int gold = 90;
                    int heroes = 3;
                    int share = gold / heroes;
                    Console.WriteLine("Each hero gets " + share + " gold");
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Make room for the answer",
                Prompt = "The compiler says **CS0266: Cannot implicitly convert type 'double' to 'int'**. `baseDamage * 1.5` is a double. Change the type of `damage` so it can hold the answer, and the program prints `Damage: 18`.",
                StarterCode = """
                    int baseDamage = 12;
                    int damage = baseDamage * 1.5;
                    Console.WriteLine("Damage: " + damage);
                    """,
                ExpectedOutput = "Damage: 18",
                MustContain = ["double damage"],
                Hint = "Only the second line's type needs to change. baseDamage can stay an int.",
                Solution = """
                    int baseDamage = 12;
                    double damage = baseDamage * 1.5;
                    Console.WriteLine("Damage: " + damage);
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The health formula",
                Prompt = "A hero's maximum health is base health + level × 14 + vigour × 10. Work it out in steps: `int levelHealth = level * 14;`, then `vigourHealth` (vigour times 10), then add all three into `maxHealth`. Print `Max health: 214`.",
                StarterCode = """
                    int baseHealth = 40;
                    int level = 6;
                    int vigour = 9;
                    // Work out levelHealth, vigourHealth and maxHealth, then print maxHealth.
                    """,
                ExpectedOutput = "Max health: 214",
                MustContain = ["level * 14", "vigour * 10"],
                MustNotContain = ["214", "84", "90"],
                Hint = "Three new variables, each built from values you already have. The last one adds baseHealth, levelHealth and vigourHealth.",
                Solution = """
                    int baseHealth = 40;
                    int level = 6;
                    int vigour = 9;

                    int levelHealth = level * 14;
                    int vigourHealth = vigour * 10;
                    int maxHealth = baseHealth + levelHealth + vigourHealth;

                    Console.WriteLine("Max health: " + maxHealth);
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Potions and change",
                Prompt = "The hero buys 3 potions at 4.25 each and pays with 20.00. Work out the total and the change, using decimal for the money, and print `Total: 12.75` and `Change: 7.25`.",
                StarterCode = """
                    decimal potionPrice = 4.25m;
                    int potions = 3;
                    decimal paid = 20.00m;
                    // Work out the total and the change, then print both.
                    """,
                ExpectedOutput = "Total: 12.75\nChange: 7.25",
                MustContain = ["potionPrice * potions"],
                MustNotContain = ["12.75", "7.25", "double"],
                Hint = "A decimal times an int is a decimal, so no suffix is needed on the 3. The change is what was paid minus the total.",
                Solution = """
                    decimal potionPrice = 4.25m;
                    int potions = 3;
                    decimal paid = 20.00m;

                    decimal total = potionPrice * potions;
                    decimal change = paid - total;

                    Console.WriteLine("Total: " + total);
                    Console.WriteLine("Change: " + change);
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Text isn't a number",
                Prompt = "This prints `Arrows: 128`, because `arrowsText` holds text and `+` joins. Replace its declaration with `int arrows = 12;` and use `arrows` in the sum, so it prints `Arrows: 20`.",
                StarterCode = """
                    string arrowsText = "12";
                    int moreArrows = 8;
                    Console.WriteLine("Arrows: " + (arrowsText + moreArrows));
                    """,
                ExpectedOutput = "Arrows: 20",
                MustContain = ["int arrows = 12;", "arrows + moreArrows"],
                MustNotContain = ["\"12\"", "20"],
                Hint = "With two ints inside the brackets, + adds instead of joining.",
                Solution = """
                    int arrows = 12;
                    int moreArrows = 8;
                    Console.WriteLine("Arrows: " + (arrows + moreArrows));
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fix the types, not the numbers",
                Prompt = "This won't compile: there's **CS0266** on one line and **CS0019** on another. Fix the types without changing any numbers, so it prints `Critical damage: 54` and `Gold earned: 22.00`. Critical damage can have a fraction, and gold is money. (The 1.1 is a 10% bonus.)",
                StarterCode = """
                    int level = 12;
                    double critMultiplier = 1.5;
                    decimal goldPerKill = 2.5m;
                    int kills = 8;

                    int critDamage = level * 3 * critMultiplier;
                    decimal goldEarned = goldPerKill * kills * 1.1;

                    Console.WriteLine("Critical damage: " + critDamage);
                    Console.WriteLine("Gold earned: " + goldEarned);
                    """,
                ExpectedOutput = "Critical damage: 54\nGold earned: 22.00",
                MustContain = ["double critDamage", "1.1m"],
                MustNotContain = ["54", "22"],
                Hint = "Work out the type of each right-hand side. An int times a double is a double, so the variable must be one. A decimal can't be multiplied by a double, so the 1.1 needs to become a decimal literal.",
                Solution = """
                    int level = 12;
                    double critMultiplier = 1.5;
                    decimal goldPerKill = 2.5m;
                    int kills = 8;

                    double critDamage = level * 3 * critMultiplier;
                    decimal goldEarned = goldPerKill * kills * 1.1m;

                    Console.WriteLine("Critical damage: " + critDamage);
                    Console.WriteLine("Gold earned: " + goldEarned);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.1.d1",
                Prompt = "The merchant buys the sword back for 40% of its price. Should print `The merchant offers 12.0 gold`. The compiler says **CS0019: Operator '*' cannot be applied to operands of type 'decimal' and 'double'**.",
                BrokenCode = """
                    decimal swordPrice = 30m;
                    decimal offer = swordPrice * 0.4;
                    Console.WriteLine("The merchant offers " + offer + " gold");
                    """,
                ExpectedOutput = "The merchant offers 12.0 gold",
                Hint = "0.4 on its own is a double. Give it the decimal suffix.",
                Solution = """
                    decimal swordPrice = 30m;
                    decimal offer = swordPrice * 0.4m;
                    Console.WriteLine("The merchant offers " + offer + " gold");
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.1.d2",
                Prompt = "Should print `Health: 25`. The compiler says **CS0019: Operator '-' cannot be applied to operands of type 'string' and 'int'**.",
                BrokenCode = """
                    string health = "40";
                    int damage = 15;
                    int remaining = health - damage;
                    Console.WriteLine("Health: " + remaining);
                    """,
                ExpectedOutput = "Health: 25",
                Hint = "Health is a number, so store it as one: no quotes.",
                Solution = """
                    int health = 40;
                    int damage = 15;
                    int remaining = health - damage;
                    Console.WriteLine("Health: " + remaining);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is the type of `5 * 2.0`?",
                null,
                ["double", "int", "decimal", "float"],
                0,
                "The int is widened to match the double, so the answer is a double."),
            new QuizQuestion(
                "When `health` is 30, what does `-health` do?",
                null,
                ["Produces -30, leaving health unchanged", "Sets health to -30", "Subtracts 1 from health", "Causes an error, because minus needs two operands"],
                0,
                "Unary minus produces a new value. To change health, you'd assign: health = -health;"),
            new QuizQuestion(
                "Why does `int total = 4 * 2.5;` fail?",
                null,
                ["4 * 2.5 is a double, and a double can't go into an int without a conversion", "An int can't be multiplied by a double", "The answer, 10, is too big for an int", "* only works on variables"],
                0,
                "It's CS0266. The type of the answer is double, even though its value happens to be whole."),
            new QuizQuestion(
                "With `decimal price = 3m;`, what is `price * 0.5`?",
                null,
                ["Error CS0019, because decimal and double don't mix", "1.5", "1.50", "1"],
                0,
                "0.5 is a double literal. Write 0.5m to keep everything decimal."),
            new QuizQuestion(
                "What does `\"5\" + 5` produce?",
                null,
                ["The string \"55\"", "The int 10", "Error CS0019", "The string \"5 5\""],
                0,
                "With a string on one side, + joins text."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.1.c1", "The arithmetic operators", "+ add, - subtract, * multiply, / divide, % remainder. A minus in front of one value, like -damage, gives its negative."),
            new RecapCard("1.4.1.c2", "What type does int * double give?", "double. The narrower operand is widened first: int with long gives long, and anything with double gives double."),
            new RecapCard("1.4.1.c3", "Can decimal and double be mixed?", "No: that's CS0019. Write decimal literals with m, like price * 0.4m. decimal with an int is fine."),
            new RecapCard("1.4.1.c4", "Why is \"7\" + 3 equal to \"73\"?", "If either side of + is a string, + joins text. A number stored as text has to be converted before you can do maths with it."),
        ],
    };

    private static LessonContent IntegerDivisionAndRemainder() => new()
    {
        LessonId = "1.4.2",
        Concept = """
            Division is the one arithmetic operator that behaves differently depending on its types. When both operands are whole numbers, `/` does **integer division**: it works out how many whole times one number goes into the other, and throws the rest away.

            ```
            Console.WriteLine(17 / 5);    // 3
            Console.WriteLine(17 % 5);    // 2
            ```

            The `%` operator gives you the part that `/` threw away: the **remainder**. You'll also hear it called **modulo**, or **mod**.

            Picture sharing 17 gold coins between 5 heroes. Each hero gets 3 coins, which is `17 / 5`, and 2 coins are left in the pot, which is `17 % 5`. Nobody gets 3.4 coins: you can't cut a coin.

            **The rules:**

            - **It truncates, it doesn't round.** `19 / 10` is 1, not 2. The fraction is simply dropped.
            - **Toward zero.** `-7 / 2` is -3, not -4. Dropping the fraction always moves the answer toward zero.
            - **The remainder takes the sign of the left side.** `-7 % 2` is -1, and `7 % -2` is 1. With positive numbers, which is nearly always, you don't need to think about this.
            - **Want the fraction? Use a double.** If either operand is a double, `/` divides properly: `7 / 2.0` is 3.5. Storing the answer in a double isn't enough. In `double half = 7 / 2;`, the division happens first, between two ints, and gives 3.
            - **% works on doubles too.** `7.5 % 2` is 1.5.

            **What % is good for:**

            1. **Every nth.** `level % 5 == 0` is true at levels 5, 10, 15 and so on: a talent row every five levels.
            2. **Even or odd.** `n % 2` is 0 for even numbers.
            3. **Wrapping round.** `(hour + 5) % 24` keeps a clock between 0 and 23, so five hours after 22:00 is 3:00, not 27:00.
            4. **Splitting units.** 135 minutes is `135 / 60` = 2 hours and `135 % 60` = 15 minutes. Turning copper into silver and gold works the same way.

            **Rounding up.** To carry 23 potions in bags of 5, you need 5 bags, but `23 / 5` is 4. The trick is `(23 + 5 - 1) / 5`. Adding one less than the divisor pushes any leftover over into the next whole number, and leaves exact multiples alone.

            **Dividing by zero.** There's no sensible answer, so:

            - With ints, dividing by a constant zero, like `gold / 0`, is **CS0020: Division by constant zero**.
            - Dividing by a variable that holds zero compiles, but crashes when it runs: **System.DivideByZeroException: Attempted to divide by zero.** The same goes for `%`, and for decimal.
            - With doubles, nothing crashes: you get infinity, or NaN for 0.0 / 0 (lesson 1.3.4).

            When a divisor could be zero, make sure it can't be before you divide. Unit 1.7 shows how to check.
            """,
        UnderTheHood = """
            Integer division compiles to the IL instruction `div`, and the remainder to `rem` (`div.un` and `rem.un` for unsigned types). The divide instructions in x64 and ARM64 processors truncate toward zero too, so C#'s rule costs nothing extra.

            The two operators are tied together by one identity, true for any ints `a` and `b` as long as `b` isn't zero: `(a / b) * b + a % b` equals `a`. Truncating toward zero is what forces the remainder to take the left side's sign. For -7 and 2: -7 / 2 is -3, and -3 × 2 is -6, so the remainder must be -1 to get back to -7.

            Not every language agrees. Python's `//` rounds down instead of toward zero, so in Python `-7 // 2` is -4 and `-7 % 2` is 1. A formula copied from one language to another can quietly change what it does with negative numbers.

            Division is one of the slowest basic operations a processor does, often many times slower than addition. When the divisor is a constant, the JIT usually avoids dividing at all. Dividing by a power of two becomes a bit shift (lesson 1.4.8), and dividing by other constants becomes a multiplication by a carefully chosen "magic" number, followed by a shift. You never see this, and the answers are identical.

            Working out a division gives the quotient and the remainder together, and `Math.DivRem` (lesson 1.4.9) hands you both at once when you need them.
            """,
        Examples =
        [
            new WorkedExample(
                "Sharing the loot",
                """
                int gold = 17;
                int heroes = 5;

                int share = gold / heroes;
                int leftOver = gold % heroes;

                Console.WriteLine("Each hero gets " + share + " gold.");
                Console.WriteLine(leftOver + " gold stays in the pot.");
                """,
                """
                - `gold / heroes` is 17 / 5. Five goes into 17 three whole times, so `share` is 3.
                - `gold % heroes` is what's left after taking out 3 × 5 = 15, so `leftOver` is 2.

                It prints `Each hero gets 3 gold.` and `2 gold stays in the pot.` Check: 3 × 5 + 2 is 17, so no coin went missing. Try 20 gold, and then 4 gold, and predict both lines first.
                """),
            new WorkedExample(
                "Splitting time",
                """
                int minutesPlayed = 135;

                int hours = minutesPlayed / 60;
                int minutes = minutesPlayed % 60;
                Console.WriteLine("Played: " + hours + " h " + minutes + " min");

                double exactHours = minutesPlayed / 60.0;
                Console.WriteLine("Exactly " + exactHours + " hours");
                """,
                """
                The same number, divided two ways.

                - `/ 60` gives the whole hours: 2. `% 60` gives the minutes left over: 15. It prints `Played: 2 h 15 min`.
                - `/ 60.0` divides by a double, so the fraction stays: 2.25. It prints `Exactly 2.25 hours`.

                Pick whichever answer the player needs to see. The same pattern turns seconds into minutes, and copper into silver.
                """),
            new WorkedExample(
                "Every fifth level, and around the clock",
                """
                int level = 15;
                bool getsTalentRow = level % 5 == 0;
                Console.WriteLine("Talent row at level " + level + ": " + getsTalentRow);

                level = 17;
                getsTalentRow = level % 5 == 0;
                Console.WriteLine("Talent row at level " + level + ": " + getsTalentRow);

                int hour = 22;
                int hoursAsleep = 5;
                int wakingHour = (hour + hoursAsleep) % 24;
                Console.WriteLine("The hero wakes at hour " + wakingHour);
                """,
                """
                - 15 % 5 is 0, because 5 goes into 15 exactly, so the comparison is true. 17 % 5 is 2, so it's false. It prints `Talent row at level 15: True` and `Talent row at level 17: False`.
                - 22 + 5 is 27, which isn't an hour on a clock. 27 % 24 is 3, so it prints `The hero wakes at hour 3`.

                Wrapping with % works for anything that goes round in a circle: hours, days of the week, whose turn it is.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(17 / 4);
                """,
                "What does this print?",
                ["4", "4.25", "5", "1"],
                0,
                "Both are ints, so the fraction is dropped: 4 goes into 17 four whole times."),
            new PredictQuestion(
                """
                Console.WriteLine(17 % 4);
                """,
                "What does this print?",
                ["1", "4", "4.25", "0"],
                0,
                "4 × 4 is 16, and 1 is left over."),
            new PredictQuestion(
                """
                double average = 9 / 2;
                Console.WriteLine(average);
                """,
                "What does this print?",
                ["4", "4.5", "4.0", "5"],
                0,
                "9 / 2 is worked out first, between two ints, giving 4. Only then is it stored in the double, as 4.0, which prints as 4."),
            new PredictQuestion(
                """
                Console.WriteLine(-7 / 2);
                """,
                "What does this print?",
                ["-3", "-4", "-3.5", "3"],
                0,
                "Integer division truncates toward zero, so -3.5 becomes -3."),
            new PredictQuestion(
                """
                int monsters = 0;
                Console.WriteLine(100 / monsters);
                """,
                "What happens?",
                ["It crashes with a DivideByZeroException", "It prints 0", "It prints infinity", "Error CS0020"],
                0,
                "monsters is a variable, so the compiler can't know it's zero. The program crashes when it runs. CS0020 is only for a constant zero."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Full quivers",
                Prompt = "A quiver holds 12 arrows. Work out how many full quivers 50 arrows make with `arrows / perQuiver`, and how many arrows are left over with `arrows % perQuiver`. Print `Full quivers: 4` and `Loose arrows: 2`.",
                StarterCode = """
                    int arrows = 50;
                    int perQuiver = 12;
                    // Work out the full quivers and the loose arrows, then print both.
                    """,
                ExpectedOutput = "Full quivers: 4\nLoose arrows: 2",
                MustContain = ["arrows / perQuiver", "arrows % perQuiver"],
                MustNotContain = ["Full quivers: 4", "Loose arrows: 2"],
                Hint = "Store each answer in its own int, then print each one after its label.",
                Solution = """
                    int arrows = 50;
                    int perQuiver = 12;

                    int fullQuivers = arrows / perQuiver;
                    int looseArrows = arrows % perQuiver;

                    Console.WriteLine("Full quivers: " + fullQuivers);
                    Console.WriteLine("Loose arrows: " + looseArrows);
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Hours and minutes",
                Prompt = "Turn 200 minutes of play into hours and minutes, using `/ 60` and `% 60`, and print `3 h 20 min`.",
                StarterCode = """
                    int minutesPlayed = 200;
                    // Split minutesPlayed into hours and minutes, then print them.
                    """,
                ExpectedOutput = "3 h 20 min",
                MustContain = ["/ 60", "% 60"],
                MustNotContain = ["3 h", "20 min"],
                Hint = "hours is minutesPlayed / 60, and minutes is what's left: minutesPlayed % 60. Then join hours, \" h \", minutes and \" min\".",
                Solution = """
                    int minutesPlayed = 200;

                    int hours = minutesPlayed / 60;
                    int minutes = minutesPlayed % 60;

                    Console.WriteLine(hours + " h " + minutes + " min");
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Keep the fraction",
                Prompt = "This prints `Average hit: 11`, because `totalDamage / 4` divides two ints. Divide by `4.0` instead, so the fraction is kept and it prints `Average hit: 11.75`.",
                StarterCode = """
                    int totalDamage = 47;
                    double average = totalDamage / 4;
                    Console.WriteLine("Average hit: " + average);
                    """,
                ExpectedOutput = "Average hit: 11.75",
                MustContain = ["/ 4.0"],
                Hint = "With a double on either side of /, the division keeps its fraction.",
                Solution = """
                    int totalDamage = 47;
                    double average = totalDamage / 4.0;
                    Console.WriteLine("Average hit: " + average);
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Even floors",
                Prompt = "In the tower, even-numbered floors have their stairs on the left. Store `bool isEven = floor % 2 == 0;` and print `Even floor: ` followed by it.",
                StarterCode = """
                    int floor = 7;
                    // Store whether floor is even, then print it.
                    """,
                ExpectedOutput = "Even floor: False",
                MustContain = ["floor % 2 == 0"],
                MustNotContain = ["false", "False"],
                Hint = "An even number divides by 2 with nothing left over, so its remainder is 0.",
                Solution = """
                    int floor = 7;
                    bool isEven = floor % 2 == 0;
                    Console.WriteLine("Even floor: " + isEven);
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Round up",
                Prompt = "Bags hold 5 potions each, and a half-full bag still counts as a bag. Using integer maths only, print the bags needed for 23, 25 and 26 potions: `Bags for 23: 5`, `Bags for 25: 5` and `Bags for 26: 6`.",
                StarterCode = """
                    int perBag = 5;
                    // Print the bags needed for 23, 25 and 26 potions, rounding up.
                    """,
                ExpectedOutput = "Bags for 23: 5\nBags for 25: 5\nBags for 26: 6",
                MustContain = ["/ perBag"],
                MustNotContain = ["Bags for 23: 5", "double", "Math"],
                Hint = "Adding perBag - 1 before dividing pushes any leftover over into the next bag, without changing exact multiples: (potions + perBag - 1) / perBag.",
                Solution = """
                    int perBag = 5;

                    int potions = 23;
                    int bags = (potions + perBag - 1) / perBag;
                    Console.WriteLine("Bags for " + potions + ": " + bags);

                    potions = 25;
                    bags = (potions + perBag - 1) / perBag;
                    Console.WriteLine("Bags for " + potions + ": " + bags);

                    potions = 26;
                    bags = (potions + perBag - 1) / perBag;
                    Console.WriteLine("Bags for " + potions + ": " + bags);
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Gold, silver and copper",
                Prompt = "The hero's purse holds 34506 copper. Split it into gold, silver and copper using the constants, `/` and `%`, and print `3 gold, 45 silver, 6 copper`.",
                StarterCode = """
                    const int CopperPerSilver = 100;
                    const int CopperPerGold = 10_000;

                    int purse = 34506;
                    // Split purse into gold, silver and copper, then print them.
                    """,
                ExpectedOutput = "3 gold, 45 silver, 6 copper",
                MustContain = ["% CopperPerGold", "/ CopperPerSilver", "% CopperPerSilver"],
                MustNotContain = ["3 gold", "45 silver", "6 copper"],
                Hint = "Gold first: purse / CopperPerGold. What's left is purse % CopperPerGold, and that splits into silver and copper the same way.",
                Solution = """
                    const int CopperPerSilver = 100;
                    const int CopperPerGold = 10_000;

                    int purse = 34506;

                    int gold = purse / CopperPerGold;
                    int rest = purse % CopperPerGold;
                    int silver = rest / CopperPerSilver;
                    int copper = rest % CopperPerSilver;

                    Console.WriteLine(gold + " gold, " + silver + " silver, " + copper + " copper");
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Around the clock",
                Prompt = "The hero falls asleep at hour 21 and sleeps for 8 hours. Using `% 24` and `/ 24`, print the hour they wake and how many days have passed: `Wake at hour 5` and `Days passed: 1`.",
                StarterCode = """
                    int hour = 21;
                    int hoursAsleep = 8;
                    // Print the hour the hero wakes, then how many days have passed.
                    """,
                ExpectedOutput = "Wake at hour 5\nDays passed: 1",
                MustContain = ["% 24", "/ 24"],
                MustNotContain = ["hour 5", "passed: 1"],
                Hint = "Add the hours first, in brackets. The remainder after dividing by 24 is the hour on the clock, and the whole number of 24s is the days.",
                Solution = """
                    int hour = 21;
                    int hoursAsleep = 8;

                    int wakingHour = (hour + hoursAsleep) % 24;
                    int daysPassed = (hour + hoursAsleep) / 24;

                    Console.WriteLine("Wake at hour " + wakingHour);
                    Console.WriteLine("Days passed: " + daysPassed);
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The vault's riddle",
                Prompt = "A vault in the ruins has a three-digit lock. Its code is stored in `code`, and the builders' riddle asks for each digit and their sum. Using only `/` and `%` on `code`, print `Hundreds: 7`, `Tens: 4`, `Ones: 2` and `Sum: 13`.",
                StarterCode = """
                    int code = 742;
                    // Pull out each digit with / and %, then print the digits and their sum.
                    """,
                ExpectedOutput = "Hundreds: 7\nTens: 4\nOnes: 2\nSum: 13",
                MustContain = ["% 10", "/ 100"],
                MustNotContain = ["13", "Hundreds: 7", "Tens: 4", "Ones: 2"],
                Hint = "code % 10 is the last digit. code / 100 drops the last two digits. For the middle digit, drop the last digit with / 10, then take the last digit of what's left.",
                Solution = """
                    int code = 742;

                    int hundreds = code / 100;
                    int tens = (code / 10) % 10;
                    int ones = code % 10;
                    int sum = hundreds + tens + ones;

                    Console.WriteLine("Hundreds: " + hundreds);
                    Console.WriteLine("Tens: " + tens);
                    Console.WriteLine("Ones: " + ones);
                    Console.WriteLine("Sum: " + sum);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.2.d1",
                Prompt = "Loot is shared between the hero and their companions. Should print `Each share: 120 gold`, but it crashes with **System.DivideByZeroException: Attempted to divide by zero.** The hero is travelling alone, and the hero gets a share too.",
                BrokenCode = """
                    int loot = 120;
                    int companions = 0;
                    int share = loot / companions;
                    Console.WriteLine("Each share: " + share + " gold");
                    """,
                ExpectedOutput = "Each share: 120 gold",
                Hint = "How many people are sharing? The companions, plus one more.",
                Solution = """
                    int loot = 120;
                    int companions = 0;
                    int share = loot / (companions + 1);
                    Console.WriteLine("Each share: " + share + " gold");
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.2.d2",
                Prompt = "Should print `1 h 35 min`, but it prints `35 h 1 min`.",
                BrokenCode = """
                    int minutesPlayed = 95;
                    int hours = minutesPlayed % 60;
                    int minutes = minutesPlayed / 60;
                    Console.WriteLine(hours + " h " + minutes + " min");
                    """,
                ExpectedOutput = "1 h 35 min",
                Hint = "Which operator gives the whole hours, and which gives what's left over?",
                Solution = """
                    int minutesPlayed = 95;
                    int hours = minutesPlayed / 60;
                    int minutes = minutesPlayed % 60;
                    Console.WriteLine(hours + " h " + minutes + " min");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `29 / 10` in C#?",
                null,
                ["2", "2.9", "3", "9"],
                0,
                "Two ints, so the fraction is dropped. It truncates; it doesn't round to 3."),
            new QuizQuestion(
                "What is `29 % 10`?",
                null,
                ["9", "2", "2.9", "0"],
                0,
                "10 goes into 29 twice, making 20, and 9 is left over."),
            new QuizQuestion(
                "Which of these gives 3.5?",
                null,
                ["7 / 2.0", "7 / 2", "7 % 2", "double half = 7 / 2;"],
                0,
                "Only a double operand keeps the fraction. In the last one, 7 / 2 is already 3 before it's stored."),
            new QuizQuestion(
                "What happens with `int x = 0; Console.WriteLine(10 / x);`?",
                null,
                ["It crashes with a DivideByZeroException", "It prints 0", "It prints infinity", "It won't compile: CS0020"],
                0,
                "The zero is in a variable, so it compiles, and the division fails when it runs."),
            new QuizQuestion(
                "Which expression is true exactly when level is a multiple of 5?",
                null,
                ["level % 5 == 0", "level / 5 == 0", "level % 5 == 5", "level / 5 == 1"],
                0,
                "A multiple of 5 leaves no remainder when divided by 5."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.2.c1", "What does / do with two ints?", "Integer division: the whole-number part, with the rest thrown away, truncating toward zero. 7 / 2 is 3, and -7 / 2 is -3."),
            new RecapCard("1.4.2.c2", "What does % do?", "Gives the remainder: 17 % 5 is 2. Use it for even or odd, every nth, wrapping round and splitting units."),
            new RecapCard("1.4.2.c3", "How do you keep the fraction?", "Make one operand a double: 7 / 2.0 is 3.5. Storing the result in a double isn't enough."),
            new RecapCard("1.4.2.c4", "What happens when you divide by zero?", "With int or decimal, a DivideByZeroException when it runs (CS0020 if the zero is a constant). With double, infinity or NaN, and no crash."),
        ],
    };

    private static LessonContent OperatorPrecedence() => new()
    {
        LessonId = "1.4.3",
        Concept = """
            When an expression has more than one operator, C# needs to know which to do first. `2 + 3 * 4` could be 20 or 14. In C#, as in maths, it's 14: multiplication happens before addition. Two sets of rules decide this: **precedence** and **associativity**.

            Think of a combat round. The order is fixed: the state line, then your choice, then the result, then the enemy's turn. Nobody argues about it, because the rules say so. Precedence does the same job for operators.

            **Precedence: who goes first.** Operators with higher precedence are applied first. From highest to lowest, the ones you know so far are:

            1. **Primary**: `name.Length`, `name[0]`, method calls, and anything in brackets.
            2. **Unary**: `-x`, `+x` and `!x`.
            3. **Multiplicative**: `*`, `/` and `%`.
            4. **Additive**: `+` and `-`.
            5. **Comparison**: `<`, `>`, `<=` and `>=`, with `==` and `!=` just below them.
            6. **Logical**: `&&`, then `||` (lesson 1.4.7).
            7. **Assignment**: `=` and its relatives, last of all.

            So in `health - damage > 0`, the subtraction happens before the comparison, and in `bool isDead = health <= 0;`, the comparison happens before the store.

            **Associativity: left or right.** When operators have the same precedence, most of them go **left to right**:

            - `20 - 5 - 3` is (20 - 5) - 3, which is 12, not 18.
            - `100 / 10 / 2` is (100 / 10) / 2, which is 5.
            - `7 / 2 * 2` is (7 / 2) * 2. With ints, that's 3 * 2, which is 6, not 7.

            Assignment is the exception: it goes right to left, which is why `a = b = 0;` stores 0 in b first (lesson 1.3.2).

            **Brackets win.** Anything in brackets is worked out first: `(2 + 3) * 4` is 20. Brackets cost nothing when the program runs, so add them whenever they make your meaning clearer, even where they aren't strictly needed.

            **The classic traps:**

            - **Averages.** `a + b + c / 3` divides only c. Write `(a + b + c) / 3.0`.
            - **Text.** `"Total: " + 2 + 3` is "Total: 23", because `+` goes left to right and the left side is already text. But `"Total: " + 2 * 3` is "Total: 6", because `*` goes first. Bracket the maths: `"Total: " + (2 + 3)`.
            - **Subtracting from text.** `"Health: " + health - damage` does the `+` first, making text, then tries to subtract from it: **CS0019: Operator '-' cannot be applied to operands of type 'string' and 'int'**.
            - **Percentages with ints.** `done / total * 100` divides first, and the division truncates to 0. Multiply first: `done * 100 / total`.

            **Common errors:** CS0019 from the text trap, and **CS1026: ) expected** when an opening bracket is missing its partner.
            """,
        UnderTheHood = """
            Precedence is settled when your code is **parsed**, long before it runs. The parser reads `a + b * c` and builds a **syntax tree**: a `+` node whose left child is `a` and whose right child is a `*` node holding `b` and `c`. The C# grammar is written so that `*` always ends up deeper in the tree than `+`, and deeper means sooner.

            IL is stack-based, so the compiler walks the tree operands first. With a, b and c in slots 0, 1 and 2:

            ```
            ldloc.0    // a
            ldloc.1    // b
            ldloc.2    // c
            mul        // b * c
            add        // a + (b * c)
            ```

            Brackets only shape the tree. They produce no instructions at all, which is why they're free.

            **Precedence isn't evaluation order.** C# promises that operands are evaluated from left to right, whatever the precedence. In `First() + Second() * Third()` (methods are unit 1.9), `First()` runs first, then `Second()`, then `Third()`, and only then are the multiplication and the addition done. The IL above shows the same thing: a, b and c are all loaded before any maths happens. C and C++ don't make this promise, so the same expression there can run its parts in a different order on a different compiler. In C#, it's guaranteed.

            When every operand is a constant, the compiler applies the same rules and puts the answer into the program: `2 + 3 * 4` becomes the number 14.

            The full precedence table has more levels, for operators you'll meet later: the shifts `<<` and `>>`, which sit between additive and comparison (lesson 1.4.8), `&`, `^` and `|`, `??`, the conditional operator `?:` (lesson 1.7.4) and the lambda `=>`. When you're unsure where one fits, brackets settle it.
            """,
        Examples =
        [
            new WorkedExample(
                "Multiplication first",
                """
                int baseHealth = 50;
                int level = 5;
                int vigour = 8;

                int maxHealth = baseHealth + level * 14 + vigour * 10;
                Console.WriteLine("Max health: " + maxHealth);

                int wrongHealth = (baseHealth + level) * 14 + vigour * 10;
                Console.WriteLine("With misplaced brackets: " + wrongHealth);
                """,
                """
                The health formula, base + level × 14 + vigour × 10, needs no brackets, because the multiplications happen first anyway.

                - `level * 14` is 70 and `vigour * 10` is 80. Then the additions go left to right: 50 + 70 + 80 is 200. It prints `Max health: 200`.
                - In the second version, the brackets force 50 + 5 first, then 55 × 14 is 770, plus 80. It prints `With misplaced brackets: 850`.

                Brackets change meaning. Use them where you mean them, not by habit.
                """),
            new WorkedExample(
                "Averages need brackets",
                """
                int firstHit = 12;
                int secondHit = 15;
                int thirdHit = 18;

                double wrong = firstHit + secondHit + thirdHit / 3.0;
                double right = (firstHit + secondHit + thirdHit) / 3.0;

                Console.WriteLine("Without brackets: " + wrong);
                Console.WriteLine("With brackets: " + right);
                """,
                """
                - Without brackets, `/` goes first, so only the third hit is divided: 12 + 15 + 6.0 is 33. It prints `Without brackets: 33`.
                - With brackets, the total, 45, is worked out first and then divided: 15. It prints `With brackets: 15`.

                The first answer is more than double the biggest hit, which is a good sign something's wrong. Checking whether an answer is even possible catches a lot of precedence bugs.
                """),
            new WorkedExample(
                "Text and numbers",
                """
                int gold = 40;
                int price = 15;

                Console.WriteLine("Gold after buying: " + (gold - price));
                Console.WriteLine("Two potions cost: " + price * 2);
                Console.WriteLine("Gold and price: " + gold + price);
                """,
                """
                - The brackets make the subtraction happen before the join, so it prints `Gold after buying: 25`.
                - `*` beats `+`, so `price * 2` is worked out before any joining: `Two potions cost: 30`.
                - Both `+` signs have the same precedence, so they go left to right, and the first makes text. It prints `Gold and price: 4015`.

                Remove the brackets from the first line and read the error: it's CS0019, because the program would be subtracting from text.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(10 + 4 * 2);
                """,
                "What does this print?",
                ["18", "28", "16", "24"],
                0,
                "4 * 2 goes first, giving 8, and 10 + 8 is 18."),
            new PredictQuestion(
                """
                Console.WriteLine(20 - 8 - 2);
                """,
                "What does this print?",
                ["10", "14", "12", "-10"],
                0,
                "Left to right: 20 - 8 is 12, and 12 - 2 is 10. 14 would need brackets around 8 - 2."),
            new PredictQuestion(
                """
                Console.WriteLine(8 / 2 * 4);
                """,
                "What does this print?",
                ["16", "1", "4", "32"],
                0,
                "/ and * have the same precedence, so left to right: 8 / 2 is 4, and 4 * 4 is 16."),
            new PredictQuestion(
                """
                int health = 30;
                int damage = 12;
                Console.WriteLine("Health: " + health - damage);
                """,
                "What happens?",
                ["Error CS0019: the + makes text first, and text can't be subtracted from", "It prints Health: 18", "It prints Health: 3012", "It prints Health: 30-12"],
                0,
                "+ and - have the same precedence and go left to right, so \"Health: \" + health happens first. Bracket the maths."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Bracket the average",
                Prompt = "This prints `Average stat: 27`, because only `will` is divided by 3. Add brackets so the whole total is divided, and it prints `Average stat: 11`.",
                StarterCode = """
                    int might = 14;
                    int finesse = 10;
                    int will = 9;
                    double average = might + finesse + will / 3.0;
                    Console.WriteLine("Average stat: " + average);
                    """,
                ExpectedOutput = "Average stat: 11",
                MustContain = ["(might + finesse + will) / 3.0"],
                Hint = "Everything inside brackets is worked out before the division.",
                Solution = """
                    int might = 14;
                    int finesse = 10;
                    int will = 9;
                    double average = (might + finesse + will) / 3.0;
                    Console.WriteLine("Average stat: " + average);
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e2",
                Tier = ExerciseTier.Core,
                Title = "One line, no brackets",
                Prompt = "Work out the hero's maximum health in a single expression, `baseHealth + level * 14 + vigour * 10`, with no brackets, and print `Max health: 292`.",
                StarterCode = """
                    int baseHealth = 60;
                    int level = 8;
                    int vigour = 12;
                    // Work out maxHealth in one expression, then print it.
                    """,
                ExpectedOutput = "Max health: 292",
                MustContain = ["baseHealth + level * 14 + vigour * 10"],
                MustNotContain = ["292"],
                Hint = "The multiplications happen first without any help: 8 × 14 and 12 × 10, then the additions, left to right.",
                Solution = """
                    int baseHealth = 60;
                    int level = 8;
                    int vigour = 12;
                    int maxHealth = baseHealth + level * 14 + vigour * 10;
                    Console.WriteLine("Max health: " + maxHealth);
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Fire bolt",
                Prompt = "A fire bolt deals its base damage plus a Lore bonus, and the target's weakness to fire triples the total. This prints `Fire bolt: 18`, because only the bonus is tripled. Add brackets so it prints `Fire bolt: 30`.",
                StarterCode = """
                    int baseDamage = 6;
                    int loreBonus = 4;
                    int weakness = 3;
                    int damage = baseDamage + loreBonus * weakness;
                    Console.WriteLine("Fire bolt: " + damage);
                    """,
                ExpectedOutput = "Fire bolt: 30",
                MustContain = ["(baseDamage + loreBonus) * weakness"],
                Hint = "Which part should be worked out before the multiplying?",
                Solution = """
                    int baseDamage = 6;
                    int loreBonus = 4;
                    int weakness = 3;
                    int damage = (baseDamage + loreBonus) * weakness;
                    Console.WriteLine("Fire bolt: " + damage);
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Subtracting from text",
                Prompt = "The compiler says **CS0019: Operator '-' cannot be applied to operands of type 'string' and 'int'**. Add brackets so the subtraction happens before the join, and it prints `Health left: 28`.",
                StarterCode = """
                    int health = 45;
                    int damage = 17;
                    Console.WriteLine("Health left: " + health - damage);
                    """,
                ExpectedOutput = "Health left: 28",
                MustContain = ["(health - damage)"],
                Hint = "+ and - go left to right, so \"Health left: \" + health happens first and makes text.",
                Solution = """
                    int health = 45;
                    int damage = 17;
                    Console.WriteLine("Health left: " + (health - damage));
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Multiply before you divide",
                Prompt = "The quest has 8 steps, and 6 are done. This prints `Progress: 0%`, because `done / steps` is worked out first and truncates to 0. Reorder the maths so it multiplies first, and prints `Progress: 75%`. Use ints only.",
                StarterCode = """
                    int steps = 8;
                    int done = 6;
                    int percent = done / steps * 100;
                    Console.WriteLine("Progress: " + percent + "%");
                    """,
                ExpectedOutput = "Progress: 75%",
                MustContain = ["done * 100 / steps"],
                MustNotContain = ["75", "double", "100.0"],
                Hint = "Left to right, done * 100 is 600 first, and 600 / 8 divides exactly.",
                Solution = """
                    int steps = 8;
                    int done = 6;
                    int percent = done * 100 / steps;
                    Console.WriteLine("Progress: " + percent + "%");
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The market toll",
                Prompt = "The capital adds a 5% toll to everything sold in its market. This prints `Total: 36.05`, because the multiplications happen first and the toll rate is just added on the end. Add brackets so the whole price is multiplied by 1 plus the rate, and it prints `Total: 37.80`.",
                StarterCode = """
                    decimal price = 12m;
                    int quantity = 3;
                    decimal tollRate = 0.05m;
                    decimal total = price * quantity * 1 + tollRate;
                    Console.WriteLine("Total: " + total);
                    """,
                ExpectedOutput = "Total: 37.80",
                MustContain = ["(1 + tollRate)"],
                MustNotContain = ["37.8", "1.05"],
                Hint = "1 + tollRate is 1.05: the whole price plus 5% of it. It has to be worked out before it's used in the multiplication.",
                Solution = """
                    decimal price = 12m;
                    int quantity = 3;
                    decimal tollRate = 0.05m;
                    decimal total = price * quantity * (1 + tollRate);
                    Console.WriteLine("Total: " + total);
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The XP curve",
                Prompt = "Each level needs 10% more XP than the one before, and level 2 needs 165 XP. Using ints only, grow `xp` by `growthPercent` with one statement and no brackets, print `Level 3 needs 181 XP`, then do the same again for `Level 4 needs 199 XP`.",
                StarterCode = """
                    int growthPercent = 10;
                    int xp = 165;
                    // Grow xp by growthPercent and print the XP for level 3. Then do the same for level 4.
                    """,
                ExpectedOutput = "Level 3 needs 181 XP\nLevel 4 needs 199 XP",
                MustContain = ["xp * growthPercent / 100"],
                MustNotContain = ["181", "199", "double"],
                Hint = "xp = xp + xp * growthPercent / 100; The * and / go first, left to right, so 165 × 10 is 1650 before it's divided by 100. Dividing first would give 10 / 100, which is 0.",
                Solution = """
                    int growthPercent = 10;
                    int xp = 165;

                    xp = xp + xp * growthPercent / 100;
                    Console.WriteLine("Level 3 needs " + xp + " XP");

                    xp = xp + xp * growthPercent / 100;
                    Console.WriteLine("Level 4 needs " + xp + " XP");
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Item budgets in whole numbers",
                Prompt = "An item's stat budget is its level × a rarity multiplier × a slot weight. With ints, the multipliers become percentages: a rare is 180 and a weapon is 160. Work out each budget with ints only, dividing by `10_000` once, at the very end, so nothing is lost along the way. Print `Rare weapon: 43` (level 15, rarity 180, slot 160) and `Epic chest: 63` (level 22, rarity 240, slot 120).",
                StarterCode = """
                    int level = 15;
                    int rarityPercent = 180;
                    int slotPercent = 160;
                    // Rare weapon: level × rarity × slot weight, with the percentages divided out once at the end.

                    level = 22;
                    rarityPercent = 240;
                    slotPercent = 120;
                    // Epic chest: the same formula.
                    """,
                ExpectedOutput = "Rare weapon: 43\nEpic chest: 63",
                MustContain = ["/ 10_000"],
                MustNotContain = ["43", "63", "1.8", "2.4", "double"],
                Hint = "Multiply all three first, then divide by 10_000. Dividing by 100 twice along the way truncates in the middle, which gives 62 for the chest instead of 63.",
                Solution = """
                    int level = 15;
                    int rarityPercent = 180;
                    int slotPercent = 160;
                    int budget = level * rarityPercent * slotPercent / 10_000;
                    Console.WriteLine("Rare weapon: " + budget);

                    level = 22;
                    rarityPercent = 240;
                    slotPercent = 120;
                    budget = level * rarityPercent * slotPercent / 10_000;
                    Console.WriteLine("Epic chest: " + budget);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.3.d1",
                Prompt = "Should print `Damage: 30`: might plus the bonus, doubled. The compiler says **CS1026: ) expected**.",
                BrokenCode = """
                    int might = 12;
                    int bonus = 3;
                    int damage = (might + bonus * 2;
                    Console.WriteLine("Damage: " + damage);
                    """,
                ExpectedOutput = "Damage: 30",
                Hint = "Every ( needs a ). Put the closing one where the part to be doubled ends.",
                Solution = """
                    int might = 12;
                    int bonus = 3;
                    int damage = (might + bonus) * 2;
                    Console.WriteLine("Damage: " + damage);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.3.d2",
                Prompt = "The merchant takes 25% off. Should print `To pay: 60`, but it prints `To pay: 80`. The brackets make the percentage happen first, and with ints, 25 / 100 is 0.",
                BrokenCode = """
                    int price = 80;
                    int discountPercent = 25;
                    int toPay = price - price * (discountPercent / 100);
                    Console.WriteLine("To pay: " + toPay);
                    """,
                ExpectedOutput = "To pay: 60",
                Hint = "Without the brackets, * and / go left to right: price * discountPercent first, then / 100.",
                Solution = """
                    int price = 80;
                    int discountPercent = 25;
                    int toPay = price - price * discountPercent / 100;
                    Console.WriteLine("To pay: " + toPay);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In `a + b * c`, which operation happens first?",
                null,
                ["b * c", "a + b", "Whichever is written first", "Both at the same time"],
                0,
                "* has higher precedence than +, just as in maths."),
            new QuizQuestion(
                "What is `12 - 4 - 2`?",
                null,
                ["6", "10", "8", "-6"],
                0,
                "Same precedence, so left to right: 12 - 4 is 8, then 8 - 2 is 6."),
            new QuizQuestion(
                "What does `\"Gold: \" + 5 + 5` produce, and why?",
                null,
                ["\"Gold: 55\", because + goes left to right and the left side is already text", "\"Gold: 10\", because numbers are always added first", "\"Gold: 5 5\"", "An error"],
                0,
                "Bracket the maths, \"Gold: \" + (5 + 5), to get \"Gold: 10\"."),
            new QuizQuestion(
                "Why does `\"HP: \" + health - 5` fail?",
                null,
                ["The + happens first and makes text, and you can't subtract from text (CS0019)", "health must be in brackets to be read", "- has higher precedence than +", "Strings can't contain colons"],
                0,
                "+ and - share a precedence level and go left to right."),
            new QuizQuestion(
                "Do brackets slow a program down?",
                null,
                ["No: they only decide the order, and the compiled code has no trace of them", "Yes, each pair adds an instruction", "Only inside loops", "Yes, unless they're needed"],
                0,
                "Brackets shape the syntax tree when the code is parsed. Add them freely for clarity."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.3.c1", "What is precedence?", "Which operator goes first: * / % before + -, so 2 + 3 * 4 is 14. Brackets override it."),
            new RecapCard("1.4.3.c2", "What is associativity?", "The order for operators with the same precedence. Most go left to right, so 20 - 5 - 3 is 12. Assignment goes right to left."),
            new RecapCard("1.4.3.c3", "Why is \"Total: \" + 2 + 3 equal to \"Total: 23\"?", "+ goes left to right, and once the left side is text, each + joins. Write \"Total: \" + (2 + 3)."),
            new RecapCard("1.4.3.c4", "Percentages with ints", "Multiply before you divide: done * 100 / total keeps the answer, but done / total * 100 truncates to 0 first."),
        ],
    };
}
