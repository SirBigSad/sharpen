namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.4, Operators and expressions: doing arithmetic, comparing and combining values, and the order it all happens in.</summary>
internal static class Unit_1_4
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ArithmeticOperators(),
        IntegerDivisionAndRemainder(),
        OperatorPrecedence(),
        CompoundAssignment(),
        IncrementAndDecrement(),
        ComparisonOperators(),
        LogicalOperatorsAndShortCircuiting(),
        BitwiseAndShiftOperators(),
        TheMathClass(),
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

    private static LessonContent CompoundAssignment() => new()
    {
        LessonId = "1.4.4",
        Concept = """
            Most of the time, a game changes a value by working from the value it already has. The hero loses 12 health, earns 30 gold, gains 45 XP. So far you've written that as `health = health - 12;`. **Compound assignment** says the same thing in fewer words:

            ```
            health -= 12;   // health = health - 12;
            gold += 30;     // gold = gold + 30;
            ```

            Read `gold += 30` as "add 30 to gold". There's one for each arithmetic operator: `+=`, `-=`, `*=`, `/=` and `%=`.

            Think of the chalk board in an inn where the darts scores are kept. Nobody rubs out the score and works it out again from scratch. They call out "add 20", and the scorekeeper updates the total. You name the change, and the variable keeps the running total.

            **The rules:**

            1. **The variable needs a value first.** `+=` reads the old value, so `int gold; gold += 30;` is **CS0165: Use of unassigned local variable 'gold'**. Start counters at 0.
            2. **The whole right-hand side is worked out first.** `damage *= 2 + 1;` means `damage = damage * (2 + 1)`, which triples the damage. It doesn't double it and then add 1. Compound assignment has the lowest precedence of all, just like `=`.
            3. **The usual rules for each operator apply.** With ints, `gold /= 3` truncates, just like `/` (lesson 1.4.2). On a string, `+=` joins: `log += " The wolf flees.";` adds the text to the end.
            4. **The answer is converted back to the variable's type.** With a byte, `potions = potions + 2;` is **CS0266**, because byte + int gives an int (lesson 1.4.1). But `potions += 2;` compiles: compound assignment converts the answer back to a byte for you. That conversion can wrap round: a byte holding 250, plus 10, becomes 4.
            5. **What's on the right must still suit the variable.** `int damage = 18; damage *= 1.5;` is **CS0266: Cannot implicitly convert type 'double' to 'int'**. An int can't hold 1.5, so the compiler refuses rather than quietly throwing away the fraction. Make `damage` a double.

            **Watch out for `=+`.** `gold =+ 30;` compiles, but it's `=` followed by `+30`, so it sets gold to 30. In every compound operator, the operator comes first and the `=` second.

            **Where you'll use it.** Running totals like kills, gold and XP, damage and healing, and building up text a piece at a time. Loops (unit 1.8) use it constantly. There are compound forms of the bit operators too, like `|=` (lesson 1.4.8), and `??=` comes in lesson 2.13.5.

            **Common errors:**

            - **CS0165**: the variable was never given a starting value.
            - **CS0266**: a double on the right of `*=` or `+=` when the variable is an int.
            - `=+` instead of `+=`, which compiles and is wrong.
            """,
        UnderTheHood = """
            There's no IL instruction for `+=`. The compiler rewrites `gold += 30;` as `gold = gold + 30;` and compiles that: load gold, load 30, `add`, store the answer in gold. Both spellings produce identical programs, so choose the one that reads best, which is nearly always the compound one.

            The rewrite is a little smarter than copying text, though. When the answer's type isn't the variable's type, the C# specification says `x op= y` is worked out as `x = (T)(x op y)`, where T is x's type, but with x evaluated only once. Two things follow from that.

            - **The hidden conversion.** For a byte, `potions += 2;` compiles to load, add, then `conv.u1`, which keeps only the lowest 8 bits, then store. That's where the wrap in rule 4 comes from. 260 in binary is `1_0000_0100`, and its lowest 8 bits are `0000_0100`, which is 4. The conversion is only allowed when the right-hand side could be stored in x without one, which is why `damage *= 1.5` is still an error. (The shift operators of lesson 1.4.8 are the one exception.)
            - **Evaluated once.** When the left side is something more complicated than a variable, like an array element picked by a method (units 1.9 and 1.11), `+=` works out which element only once. Written out longhand, it would be worked out twice.

            An assignment is also an expression, and its value is the new value. So `Console.WriteLine(gold += 30);` adds 30 and prints the new gold. It's legal, but a line that both changes something and prints it is easy to misread, so keep compound assignments as statements of their own.

            `+=` on strings compiles to a call to `string.Concat`. Strings never change once they're made (lesson 1.12.1), so each `+=` builds a whole new string and copies both parts into it. For a few lines of combat log, that costs nothing worth noticing. For thousands of pieces, `StringBuilder` (lesson 1.12.8) is much faster.
            """,
        Examples =
        [
            new WorkedExample(
                "A fight, one line at a time",
                """
                int health = 120;
                int gold = 15;
                int xp = 0;

                health -= 18;
                health -= 23;
                health += 30;
                gold += 12;
                xp += 45;

                Console.WriteLine("Health: " + health);
                Console.WriteLine("Gold: " + gold);
                Console.WriteLine("XP: " + xp);
                """,
                """
                Each line names a change, and the variable keeps the running total.

                - Two hits: 120 - 18 is 102, and 102 - 23 is 79. A potion: 79 + 30 is 109.
                - The wolf's purse adds 12 gold to 15, making 27.
                - `xp` starts at 0, so `+= 45` leaves 45.

                It prints `Health: 109`, `Gold: 27` and `XP: 45`. Try removing the `= 0` from `xp`'s declaration and read the CS0165 error.
                """),
            new WorkedExample(
                "The right-hand side goes first",
                """
                int damage = 10;
                damage *= 2 + 1;
                Console.WriteLine("Tripled: " + damage);

                int gold = 100;
                gold /= 3;
                Console.WriteLine("A third of the gold: " + gold);

                int turn = 7;
                turn %= 3;
                Console.WriteLine("Whose turn: " + turn);
                """,
                """
                - `damage *= 2 + 1` works out `2 + 1` first, then multiplies: 10 × 3 is 30. It prints `Tripled: 30`, not 21.
                - `gold /= 3` is integer division, so 100 / 3 is 33, and the leftover gold is lost. It prints `A third of the gold: 33`.
                - `turn %= 3` keeps the remainder: 7 % 3 is 1. It prints `Whose turn: 1`.

                Change the first line's `*=` to `+=` and predict the answer before you run it.
                """),
            new WorkedExample(
                "Building a combat log",
                """
                string log = "The wolf lunges.";
                log += " You raise your shield.";
                log += " It turns 14 of the blow.";
                Console.WriteLine(log);

                int round = 3;
                string header = "Round ";
                header += round;
                Console.WriteLine(header);
                """,
                """
                On a string, `+=` joins.

                - Each `+=` adds a sentence to the end of `log`. Notice the space at the start of each new piece. It prints `The wolf lunges. You raise your shield. It turns 14 of the blow.`
                - `header += round` joins a number onto text, just as `+` would. It prints `Round 3`.

                Change `header += round;` to `header += round + 1;` and predict whether it prints `Round 4` or `Round 31`. Rule 2 decides.
                """),
            new WorkedExample(
                "The hidden conversion",
                """
                byte arrows = 250;

                arrows += 3;
                Console.WriteLine("Arrows: " + arrows);

                arrows += 10;
                Console.WriteLine("Arrows: " + arrows);
                """,
                """
                A byte holds 0 to 255.

                - `arrows += 3` adds as ints, giving 253, and converts the answer back to a byte. It fits, so it prints `Arrows: 253`.
                - `arrows += 10` gives 263, which doesn't fit. The conversion keeps the lowest 8 bits, and 263 - 256 is 7. It prints `Arrows: 7`, with no error and no warning.

                Now write `arrows = arrows + 3;` and read the CS0266 error. Only the compound form converts for you, and that's exactly why it can wrap.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 50;
                gold -= 15;
                gold += 5;
                Console.WriteLine(gold);
                """,
                "What does this print?",
                ["40", "30", "50", "5"],
                0,
                "50 - 15 is 35, and 35 + 5 is 40. Each line starts from the value the line before left behind."),
            new PredictQuestion(
                """
                int damage = 4;
                damage *= 3 + 2;
                Console.WriteLine(damage);
                """,
                "What does this print?",
                ["20", "14", "12", "9"],
                0,
                "The whole right-hand side is worked out first: 3 + 2 is 5, and 4 × 5 is 20."),
            new PredictQuestion(
                """
                int gold = 20;
                gold =+ 5;
                Console.WriteLine(gold);
                """,
                "What does this print?",
                ["5", "25", "15", "Nothing: it doesn't compile"],
                0,
                "=+ isn't an operator. It's = followed by +5, so gold is set to 5. The compiler can't tell that you meant +=."),
            new PredictQuestion(
                """
                string title = "Level ";
                title += 4 + 1;
                Console.WriteLine(title);
                """,
                "What does this print?",
                ["Level 5", "Level 41", "Level 4 1", "Error CS0019"],
                0,
                "The right-hand side, 4 + 1, is worked out first, as numbers. Then the 5 is joined onto the text."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Take the hit",
                Prompt = "Take the damage off the hero's health with `health -= damage;`, then print `Health: 66`.",
                StarterCode = """
                    int health = 90;
                    int damage = 24;
                    // Take damage off health with -=, then print it.
                    """,
                ExpectedOutput = "Health: 66",
                MustContain = ["health -= damage"],
                MustNotContain = ["66", "health = health"],
                Hint = "One line changes health, and one line prints it: Console.WriteLine(\"Health: \" + health);",
                Solution = """
                    int health = 90;
                    int damage = 24;
                    health -= damage;
                    Console.WriteLine("Health: " + health);
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Loot the chest",
                Prompt = "Add the chest's gold to the hero's purse with `+=`, then print `Gold: 53`.",
                StarterCode = """
                    int gold = 35;
                    int chestGold = 18;
                    // Add chestGold to gold with +=, then print gold.
                    """,
                ExpectedOutput = "Gold: 53",
                MustContain = ["gold += chestGold"],
                MustNotContain = ["53"],
                Hint = "gold += chestGold; adds the chest's gold to whatever gold already holds.",
                Solution = """
                    int gold = 35;
                    int chestGold = 18;
                    gold += chestGold;
                    Console.WriteLine("Gold: " + gold);
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Say it shorter",
                Prompt = "This works, but it spells everything out. Rewrite the two middle lines with `+=` and `-=`, so it still prints `XP: 420` and `Arrows: 7`.",
                StarterCode = """
                    int xp = 300;
                    int arrows = 12;
                    xp = xp + 120;
                    arrows = arrows - 5;
                    Console.WriteLine("XP: " + xp);
                    Console.WriteLine("Arrows: " + arrows);
                    """,
                ExpectedOutput = "XP: 420\nArrows: 7",
                MustContain = ["xp += 120", "arrows -= 5"],
                MustNotContain = ["xp = xp", "arrows = arrows"],
                Hint = "x = x + n becomes x += n. The variable's name only appears once.",
                Solution = """
                    int xp = 300;
                    int arrows = 12;
                    xp += 120;
                    arrows -= 5;
                    Console.WriteLine("XP: " + xp);
                    Console.WriteLine("Arrows: " + arrows);
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The bounty doubles",
                Prompt = "Each time the bandit escapes, the bounty on the wanted poster doubles. Double it with `bounty *= 2;` and print `Bounty: 50`, then double it again and print `Bounty: 100`.",
                StarterCode = """
                    int bounty = 25;
                    // Double the bounty and print it. Then do the same again.
                    """,
                ExpectedOutput = "Bounty: 50\nBounty: 100",
                MustContain = ["bounty *= 2"],
                MustNotContain = ["50", "100"],
                Hint = "Two pairs of lines: bounty *= 2; then Console.WriteLine(\"Bounty: \" + bounty);",
                Solution = """
                    int bounty = 25;

                    bounty *= 2;
                    Console.WriteLine("Bounty: " + bounty);

                    bounty *= 2;
                    Console.WriteLine("Bounty: " + bounty);
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Build the log",
                Prompt = "Add two events to the combat log with `log +=`, then print it once: `Round 1: The wolf bites for 9. You strike back for 14.`",
                StarterCode = """
                    int bite = 9;
                    int strike = 14;
                    string log = "Round 1:";
                    // Add both events to log with +=, then print it.
                    """,
                ExpectedOutput = "Round 1: The wolf bites for 9. You strike back for 14.",
                MustContain = ["log +="],
                MustNotContain = ["bites for 9", "back for 14"],
                Hint = "Each piece starts with a space. The right-hand side can join several parts: log += \" The wolf bites for \" + bite + \".\";",
                Solution = """
                    int bite = 9;
                    int strike = 14;
                    string log = "Round 1:";
                    log += " The wolf bites for " + bite + ".";
                    log += " You strike back for " + strike + ".";
                    Console.WriteLine(log);
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One blow after another",
                Prompt = "Using a compound operator for each step, take off the ogre's hit and print `After the ogre: 110`, add the potion and print `After the potion: 135`, then halve health with `health /= 2` and print `After the curse: 67`.",
                StarterCode = """
                    int health = 150;
                    int ogreHit = 40;
                    int potionHeal = 25;
                    // Three steps: the ogre's hit, the potion, then the curse that halves health. Print health after each.
                    """,
                ExpectedOutput = "After the ogre: 110\nAfter the potion: 135\nAfter the curse: 67",
                MustContain = ["health -= ogreHit", "health += potionHeal", "health /= 2"],
                MustNotContain = ["110", "135", "67"],
                Hint = "135 / 2 is 67 with ints: the half point is lost, just as with /.",
                Solution = """
                    int health = 150;
                    int ogreHit = 40;
                    int potionHeal = 25;

                    health -= ogreHit;
                    Console.WriteLine("After the ogre: " + health);

                    health += potionHeal;
                    Console.WriteLine("After the potion: " + health);

                    health /= 2;
                    Console.WriteLine("After the curse: " + health);
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rested XP",
                Prompt = "A rested hero earns half as much again from every kill. Grow `killXp` by half of itself with `killXp += killXp / 2;`, add it to `xp` with `+=`, and print `Kill XP with rest: 55` and `XP: 175`.",
                StarterCode = """
                    int xp = 120;
                    int killXp = 37;
                    // Add half of killXp to killXp, then add killXp to xp. Print both.
                    """,
                ExpectedOutput = "Kill XP with rest: 55\nXP: 175",
                MustContain = ["killXp += killXp / 2", "xp += killXp"],
                MustNotContain = ["55", "175"],
                Hint = "The right-hand side goes first: killXp / 2 is 18, so killXp becomes 37 + 18.",
                Solution = """
                    int xp = 120;
                    int killXp = 37;

                    killXp += killXp / 2;
                    xp += killXp;

                    Console.WriteLine("Kill XP with rest: " + killXp);
                    Console.WriteLine("XP: " + xp);
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Around the clock",
                Prompt = "The world clock counts minutes since midnight. The hero sets out at 21:40, travels for 95 minutes, then camps for 8 hours. Using `+=` to add time and `%=` to keep the clock within one day, print `Arrive at 23:15` and `Wake at 7:15`.",
                StarterCode = """
                    int minutes = 21 * 60 + 40;
                    int travel = 95;
                    int restHours = 8;
                    // Add the travel, keep minutes within one day with %=, and print the arrival time as hours:minutes.
                    // Then add the rest, wrap again, and print the waking time.
                    """,
                ExpectedOutput = "Arrive at 23:15\nWake at 7:15",
                MustContain = ["+= travel", "%="],
                MustNotContain = ["23:15", "7:15", "1395", "435"],
                Hint = "A day has 24 * 60 minutes. Keep that in a constant. To print, the hours are minutes / 60 and the minutes are minutes % 60, and * / % go before the + that joins text.",
                Solution = """
                    const int MinutesPerDay = 24 * 60;

                    int minutes = 21 * 60 + 40;
                    int travel = 95;
                    int restHours = 8;

                    minutes += travel;
                    minutes %= MinutesPerDay;
                    Console.WriteLine("Arrive at " + minutes / 60 + ":" + minutes % 60);

                    minutes += restHours * 60;
                    minutes %= MinutesPerDay;
                    Console.WriteLine("Wake at " + minutes / 60 + ":" + minutes % 60);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.4.d1",
                Prompt = "The hero hands in a quest. Should print `Gold: 65`, but it prints `Gold: 25`.",
                BrokenCode = """
                    int gold = 40;
                    int reward = 25;
                    gold =+ reward;
                    Console.WriteLine("Gold: " + gold);
                    """,
                ExpectedOutput = "Gold: 65",
                Hint = "Look closely at the order of the two symbols on the third line.",
                Solution = """
                    int gold = 40;
                    int reward = 25;
                    gold += reward;
                    Console.WriteLine("Gold: " + gold);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.4.d2",
                Prompt = "A rage talent makes the hit 50% stronger. Should print `Damage: 27`. The compiler says **CS0266: Cannot implicitly convert type 'double' to 'int'**.",
                BrokenCode = """
                    int damage = 18;
                    damage *= 1.5;
                    Console.WriteLine("Damage: " + damage);
                    """,
                ExpectedOutput = "Damage: 27",
                Hint = "18 × 1.5 could have a fraction, and an int can't hold one. Which type can?",
                Solution = """
                    double damage = 18;
                    damage *= 1.5;
                    Console.WriteLine("Damage: " + damage);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.4.d3",
                Prompt = "A critical hit doubles the damage, then adds 5. Should print `Damage: 29`, but it prints `Damage: 84`.",
                BrokenCode = """
                    int damage = 12;
                    damage *= 2 + 5;
                    Console.WriteLine("Damage: " + damage);
                    """,
                ExpectedOutput = "Damage: 29",
                Hint = "The whole right-hand side is worked out before the multiplying, so this multiplies by 7. Do the two changes as two statements.",
                Solution = """
                    int damage = 12;
                    damage *= 2;
                    damage += 5;
                    Console.WriteLine("Damage: " + damage);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `gold -= cost;` mean?",
                null,
                ["gold = gold - cost;", "gold = cost - gold;", "gold = -cost;", "It checks whether gold is less than cost"],
                0,
                "Take cost away from gold's current value and store the answer back in gold."),
            new QuizQuestion(
                "With `int x = 5;`, what is x after `x *= 2 + 3;`?",
                null,
                ["25", "13", "10", "15"],
                0,
                "The right-hand side, 2 + 3, is worked out first. Then 5 × 5 is 25."),
            new QuizQuestion(
                "Why does `byte potions = 3; potions += 2;` compile, when `potions = potions + 2;` is CS0266?",
                null,
                ["Compound assignment converts the answer back to the variable's type for you", "+= adds bytes, but + always adds ints", "The compiler can't see the type through +=", "It doesn't: both lines are CS0266"],
                0,
                "Both add as ints. Only the compound form converts the int answer back to a byte, which is also why it can wrap round."),
            new QuizQuestion(
                "What does `int gold = 10; gold =+ 5;` leave in gold?",
                null,
                ["5", "15", "10", "Nothing: it's a compile error"],
                0,
                "=+ is = followed by +5. It compiles, and it's a classic bug."),
            new QuizQuestion(
                "Which of these is a compile error?",
                null,
                ["int damage = 10; damage *= 1.5;", "double damage = 10; damage *= 1.5;", "string log = \"Hit\"; log += 3;", "int gold = 9; gold /= 2;"],
                0,
                "1.5 can't be stored in an int, so the compound form isn't allowed: CS0266. The others are fine, though gold /= 2 truncates to 4."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.4.c1", "What does x += y mean?", "x = x + y: take x's value, add y, store it back in x. -=, *=, /= and %= work the same way."),
            new RecapCard("1.4.4.c2", "In x *= a + b, what gets multiplied?", "x, by the whole of a + b. The right-hand side is always worked out first."),
            new RecapCard("1.4.4.c3", "What's wrong with gold =+ 5;?", "It's = followed by +5, so it sets gold to 5. The operator is +=, with the = second."),
            new RecapCard("1.4.4.c4", "Why does byte b = 250; b += 10; leave 4?", "Compound assignment converts the answer back to a byte, and 260 doesn't fit, so it wraps round to 260 - 256."),
        ],
    };

    private static LessonContent IncrementAndDecrement() => new()
    {
        LessonId = "1.4.5",
        Concept = """
            Adding or taking away exactly one happens so often that C# gives it operators of its own. `++` is the **increment** operator, and `--` is the **decrement** operator:

            ```
            kills++;     // kills += 1;
            potions--;   // potions -= 1;
            ```

            Picture the tally counter a gate guard clicks as each traveller passes. One click, one more. Nobody types in a number: the button only ever adds one. `++` is that button.

            **The rules:**

            - **They need a variable.** `++` changes something, so there has to be something to change. `5++` and `(gold + 1)++` are **CS1059: The operand of an increment or decrement operator must be a variable, property or indexer**.
            - **Numbers and chars only.** They work on every number type: on a double, `torchHours++` adds 1.0. On a char, they move to the next code (lesson 1.3.7), so `'A'` becomes `'B'`. A bool or a string has no "next", so `isAlive++` is **CS0023: Operator '++' cannot be applied to operand of type 'bool'**.
            - **The variable needs a value first,** as with `+=`, or it's CS0165.
            - **They convert back, like `+=`.** `charges++` works on a byte, and a byte holding 255 wraps round to 0.

            **Before or after.** Each operator has two forms. **Postfix** goes after the variable, `x++`, and **prefix** goes before it, `++x`. On a line of their own, they do exactly the same thing. They differ only when the value is used in a bigger expression:

            - `x++` adds one, but its value is the **old** value.
            - `++x` adds one, and its value is the **new** value.

            ```
            int arrows = 5;
            int fired = arrows--;    // fired is 5, arrows is 4
            int left = --arrows;     // arrows is 3, left is 3
            ```

            One way to remember: read left to right. In `arrows--`, you meet the variable first, so you get its value first, and the change comes after. In `--arrows`, you meet the change first.

            **The `x = x++` trap.** `stamina = stamina++;` leaves stamina where it was. `stamina++` gives the old value and adds one, and then the assignment stores the old value back over the top. Write just `stamina++;`.

            **Style.** Put `++` and `--` on lines of their own, as statements. Most C# code uses the postfix form, `kills++;`. Hidden inside a bigger expression, like `total = count++ + ++count;`, they make code that's hard to read, even when it's correct. You'll see them most in loops: `for (int i = 0; i < 10; i++)` in unit 1.8.

            **Common errors:**

            - **CS1059**: `++` on something that isn't a variable.
            - **CS0023**: `++` on a bool or a string.
            - **CS0165**: a variable with no starting value.
            - `x = x++`, which compiles and changes nothing.
            """,
        UnderTheHood = """
            For a local int on a line by itself, `kills++;` compiles to exactly the same IL as `kills += 1;` and `kills = kills + 1;`: load kills, load 1, `add`, store. `++kills;` on its own compiles to the same instructions too. So in C# there's no speed difference between `i++` and `++i` as statements. You may read advice that prefix is faster: that comes from C++, where `++` on an object can be an expensive custom operator.

            The difference appears when the value is used. IL is stack-based, and the compiler uses an instruction called `dup`, which copies whatever is on top of the stack. For `int fired = arrows--;`, with arrows in slot 0 and fired in slot 1:

            ```
            ldloc.0    // load arrows: 5
            dup        // copy it; the copy waits for fired
            ldc.i4.1   // load 1
            sub        // 5 - 1
            stloc.0    // store 4 in arrows
            stloc.1    // store the waiting copy, 5, in fired
            ```

            For `--arrows`, the `dup` comes after the `sub`, so the copy is the new value. The position of that one instruction is the whole difference between prefix and postfix.

            It also explains `x = x++`. After x has been increased, the copy of the old value is still waiting on the stack, and the assignment stores it over the top.

            The lexer reads the longest symbol it can, so `a+++b` is read as `a++ + b`, not `a + ++b`. And because C# always evaluates operands from left to right (lesson 1.4.3), even `count++ + ++count` has one defined answer. It's still not code anyone should have to read.

            Finally, `count++` is three steps: read, add, write. If two threads (unit 8.1) increase the same variable at the same moment, one of the increases can be lost. `Interlocked.Increment` (lesson 8.6.3) does it as one step that can't be interrupted.
            """,
        Examples =
        [
            new WorkedExample(
                "Counting kills and potions",
                """
                int kills = 0;
                int potions = 3;

                kills++;
                kills++;
                potions--;

                Console.WriteLine("Kills: " + kills);
                Console.WriteLine("Potions: " + potions);
                """,
                """
                Two wolves fall and one potion is drunk.

                - Each `kills++` adds one: 0, then 1, then 2.
                - `potions--` takes one away: 3 becomes 2.

                It prints `Kills: 2` and `Potions: 2`. Each line on its own is a statement, so it makes no difference whether you write `kills++` or `++kills`. Try both.
                """),
            new WorkedExample(
                "Before or after",
                """
                int arrows = 5;

                int firedPostfix = arrows--;
                Console.WriteLine("Postfix gave " + firedPostfix + ", arrows now " + arrows);

                int firedPrefix = --arrows;
                Console.WriteLine("Prefix gave " + firedPrefix + ", arrows now " + arrows);
                """,
                """
                This time the value is used, so the two forms differ.

                - `arrows--` gives the old value, 5, to `firedPostfix`, and then arrows becomes 4. It prints `Postfix gave 5, arrows now 4`.
                - `--arrows` makes arrows 3 first, and then gives the new value, 3, to `firedPrefix`. It prints `Prefix gave 3, arrows now 3`.

                Swap the two forms over and predict both lines before you run it.
                """),
            new WorkedExample(
                "Chars, bytes and doubles",
                """
                char wing = 'A';
                wing++;
                Console.WriteLine("Next wing: " + wing);

                byte charges = 255;
                charges++;
                Console.WriteLine("Charges: " + charges);

                double torchHours = 2.5;
                torchHours++;
                Console.WriteLine("Torch hours: " + torchHours);
                """,
                """
                `++` works on more than ints.

                - A char moves to the next code: 'A' is 65, and 66 is 'B'. It prints `Next wing: B`.
                - A byte can't go past 255, so it wraps round to 0, silently. It prints `Charges: 0`.
                - On a double, `++` adds 1.0: it prints `Torch hours: 3.5`.

                Try `bool isLit = false; isLit++;` and read the CS0023 error.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int x = 5;
                int y = x++;
                Console.WriteLine(x + " " + y);
                """,
                "What does this print?",
                ["6 5", "6 6", "5 5", "5 6"],
                0,
                "Postfix gives the old value, 5, to y, and then x becomes 6."),
            new PredictQuestion(
                """
                int x = 5;
                int y = ++x;
                Console.WriteLine(x + " " + y);
                """,
                "What does this print?",
                ["6 6", "6 5", "5 6", "5 5"],
                0,
                "Prefix adds one first, then gives the new value, 6, to y."),
            new PredictQuestion(
                """
                int gold = 10;
                gold = gold++;
                Console.WriteLine(gold);
                """,
                "What does this print?",
                ["10", "11", "12", "Nothing: it's a compile error"],
                0,
                "gold++ gives the old value, 10, and makes gold 11. Then the assignment stores the 10 back over the 11."),
            new PredictQuestion(
                """
                char rune = 'y';
                rune++;
                Console.WriteLine(rune);
                """,
                "What does this print?",
                ["z", "y1", "122", "Error CS0023"],
                0,
                "++ moves a char to the next code, and the next code after 'y' is 'z'. It's still a char, so it prints as a letter."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Two more wolves",
                Prompt = "The hero defeats two more wolves. Use `kills++;` once for each, then print `Kills: 6`.",
                StarterCode = """
                    int kills = 4;
                    // Add one kill for each wolf, then print kills.
                    """,
                ExpectedOutput = "Kills: 6",
                MustContain = ["kills++"],
                MustNotContain = ["6", "+= 2", "+ 2"],
                Hint = "kills++; on two lines, then Console.WriteLine(\"Kills: \" + kills);",
                Solution = """
                    int kills = 4;
                    kills++;
                    kills++;
                    Console.WriteLine("Kills: " + kills);
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Drink a potion",
                Prompt = "The hero drinks a potion. Take one away with `potions--;`, then print `Potions left: 2`.",
                StarterCode = """
                    int potions = 3;
                    // Take one potion away, then print what's left.
                    """,
                ExpectedOutput = "Potions left: 2",
                MustContain = ["potions--"],
                MustNotContain = ["2", "-= 1"],
                Hint = "-- goes straight after the variable's name.",
                Solution = """
                    int potions = 3;
                    potions--;
                    Console.WriteLine("Potions left: " + potions);
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Another day on the road",
                Prompt = "This works, but adding or taking away one has its own operators. Rewrite the two middle lines with `++` and `--`, so it still prints `Day: 8` and `Rations: 2`.",
                StarterCode = """
                    int day = 7;
                    int rations = 3;
                    day = day + 1;
                    rations = rations - 1;
                    Console.WriteLine("Day: " + day);
                    Console.WriteLine("Rations: " + rations);
                    """,
                ExpectedOutput = "Day: 8\nRations: 2",
                MustContain = ["day++", "rations--"],
                MustNotContain = ["day = day", "rations = rations", "+= 1", "-= 1"],
                Hint = "day = day + 1; becomes day++;",
                Solution = """
                    int day = 7;
                    int rations = 3;
                    day++;
                    rations--;
                    Console.WriteLine("Day: " + day);
                    Console.WriteLine("Rations: " + rations);
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The next wing",
                Prompt = "The dungeon's wings are lettered in order. Move `wing` on to the next letter with `wing++;`, then print `Next wing: D`.",
                StarterCode = """
                    char wing = 'C';
                    // Move wing to the next letter, then print it.
                    """,
                ExpectedOutput = "Next wing: D",
                MustContain = ["wing++"],
                MustNotContain = ["'D'", "Next wing: D"],
                Hint = "++ on a char moves it to the next code, and the letters are in order.",
                Solution = """
                    char wing = 'C';
                    wing++;
                    Console.WriteLine("Next wing: " + wing);
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Take a ticket",
                Prompt = "At the healer's tent, each hero takes the current ticket number and the counter moves on. Give Ayla her ticket and move the counter on in one statement, `int aylaTicket = nextTicket++;`, then do the same for Bram. Print `Ayla: 12`, `Bram: 13` and `Next ticket: 14`.",
                StarterCode = """
                    int nextTicket = 12;
                    // Give Ayla a ticket, then Bram, moving the counter on each time. Print all three numbers.
                    """,
                ExpectedOutput = "Ayla: 12\nBram: 13\nNext ticket: 14",
                MustContain = ["nextTicket++"],
                MustNotContain = ["13", "14", "++nextTicket"],
                Hint = "Postfix gives the value before it adds one, which is exactly what a ticket machine does.",
                Solution = """
                    int nextTicket = 12;

                    int aylaTicket = nextTicket++;
                    int bramTicket = nextTicket++;

                    Console.WriteLine("Ayla: " + aylaTicket);
                    Console.WriteLine("Bram: " + bramTicket);
                    Console.WriteLine("Next ticket: " + nextTicket);
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Level up",
                Prompt = "The hero levels up, and the message needs the new level. Store it with prefix increment, `int reached = ++level;`, then print `Reached level 10` and `Level is now 10`.",
                StarterCode = """
                    int level = 9;
                    // Increase level and store the new value in reached, in one statement. Then print both.
                    """,
                ExpectedOutput = "Reached level 10\nLevel is now 10",
                MustContain = ["++level"],
                MustNotContain = ["10", "level++", "level + 1"],
                Hint = "With ++ in front, the change happens first and you get the new value.",
                Solution = """
                    int level = 9;
                    int reached = ++level;
                    Console.WriteLine("Reached level " + reached);
                    Console.WriteLine("Level is now " + level);
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Keep count of the fight",
                Prompt = "Three rounds against a pack of wolves. In each round, use `round++` and either `wolves--` or `potions--`, then print the round. Print exactly `Round 1: a wolf falls. Wolves left: 2`, `Round 2: you drink a potion. Potions left: 1` and `Round 3: a wolf falls. Wolves left: 1`.",
                StarterCode = """
                    int round = 0;
                    int wolves = 3;
                    int potions = 2;
                    // Round 1: a wolf falls. Round 2: you drink a potion. Round 3: a wolf falls.
                    """,
                ExpectedOutput = "Round 1: a wolf falls. Wolves left: 2\nRound 2: you drink a potion. Potions left: 1\nRound 3: a wolf falls. Wolves left: 1",
                MustContain = ["round++", "wolves--", "potions--"],
                MustNotContain = ["Round 1", "Round 2", "Round 3", "left: 2", "left: 1"],
                Hint = "Each round is three lines: round++; then the wolf or potion change, then a WriteLine that joins \"Round \", round and the rest.",
                Solution = """
                    int round = 0;
                    int wolves = 3;
                    int potions = 2;

                    round++;
                    wolves--;
                    Console.WriteLine("Round " + round + ": a wolf falls. Wolves left: " + wolves);

                    round++;
                    potions--;
                    Console.WriteLine("Round " + round + ": you drink a potion. Potions left: " + potions);

                    round++;
                    wolves--;
                    Console.WriteLine("Round " + round + ": a wolf falls. Wolves left: " + wolves);
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The vault cipher",
                Prompt = "The builders of a ruined vault wrote its password with every letter moved one place on: A became B, and so on. Decode `TXPSE` by copying each letter into its own char variable and moving each one back with `--`. Then print `Word: SWORD`.",
                StarterCode = """
                    string cipher = "TXPSE";
                    // Copy each char of cipher into its own variable, move each one back a letter, then print the word.
                    """,
                ExpectedOutput = "Word: SWORD",
                MustContain = ["cipher[0]", "cipher[4]", "--"],
                MustNotContain = ["SWORD", "'S'", "- 1"],
                Hint = "char first = cipher[0]; then first--; and the same for the others. When you print, start with the text \"Word: \": if two chars meet + first, they're added as numbers (lesson 1.4.1).",
                Solution = """
                    string cipher = "TXPSE";

                    char first = cipher[0];
                    char second = cipher[1];
                    char third = cipher[2];
                    char fourth = cipher[3];
                    char fifth = cipher[4];

                    first--;
                    second--;
                    third--;
                    fourth--;
                    fifth--;

                    Console.WriteLine("Word: " + first + second + third + fourth + fifth);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.5.d1",
                Prompt = "The hero catches their breath. Should print `Stamina: 41`, but it prints `Stamina: 40`.",
                BrokenCode = """
                    int stamina = 40;
                    stamina = stamina++;
                    Console.WriteLine("Stamina: " + stamina);
                    """,
                ExpectedOutput = "Stamina: 41",
                Hint = "stamina++ already changes stamina. What does the assignment then store over it?",
                Solution = """
                    int stamina = 40;
                    stamina++;
                    Console.WriteLine("Stamina: " + stamina);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.5.d2",
                Prompt = "Should print `Potions: 2`. The compiler says **CS0201: Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement**.",
                BrokenCode = """
                    int potions = 3;
                    potions - 1;
                    Console.WriteLine("Potions: " + potions);
                    """,
                ExpectedOutput = "Potions: 2",
                Hint = "potions - 1 works out 2 and throws it away. Which operator takes one away from the variable itself?",
                Solution = """
                    int potions = 3;
                    potions--;
                    Console.WriteLine("Potions: " + potions);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.5.d3",
                Prompt = "Should print `Floor: 5`. The compiler says **CS0023: Operator '++' cannot be applied to operand of type 'string'**.",
                BrokenCode = """
                    string floor = "4";
                    floor++;
                    Console.WriteLine("Floor: " + floor);
                    """,
                ExpectedOutput = "Floor: 5",
                Hint = "A floor number is a number. Store it as one.",
                Solution = """
                    int floor = 4;
                    floor++;
                    Console.WriteLine("Floor: " + floor);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between `x++` and `++x`?",
                null,
                ["Both add 1, but x++ gives the old value and ++x gives the new one", "x++ adds 1 and ++x adds 2", "++x is faster", "There's no difference at all"],
                0,
                "The difference only shows when the value is used. As statements on their own lines, they're identical."),
            new QuizQuestion(
                "After `int a = 3; int b = a--;`, what are a and b?",
                null,
                ["a is 2 and b is 3", "a is 2 and b is 2", "a is 3 and b is 2", "a is 3 and b is 3"],
                0,
                "Postfix gives b the old value, 3, and then a goes down to 2."),
            new QuizQuestion(
                "What does `int n = 8; n = n++;` leave in n?",
                null,
                ["8", "9", "10", "Nothing: it's a compile error"],
                0,
                "n++ gives 8 and makes n 9, then the assignment stores the 8 back. Write n++; on its own."),
            new QuizQuestion(
                "Which of these is a compile error?",
                null,
                ["isAlive++; when isAlive is a bool", "letter++; when letter is a char", "torch++; when torch is a double", "count--; when count is a long"],
                0,
                "A bool has no next value, so ++ doesn't apply to it: CS0023."),
            new QuizQuestion(
                "As a statement on its own line, which is faster in C#: `i++` or `++i`?",
                null,
                ["Neither: they compile to the same code", "++i", "i++", "It depends on the value of i"],
                0,
                "When the value isn't used, the compiler produces identical IL for both."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.5.c1", "What do ++ and -- do?", "Add 1 to or take 1 from a variable: kills++ is kills += 1. They work on every number type and on char."),
            new RecapCard("1.4.5.c2", "x++ or ++x?", "Both add 1. Postfix x++ gives the old value; prefix ++x gives the new one. On a line of their own, there's no difference."),
            new RecapCard("1.4.5.c3", "What does x = x++; do?", "Nothing useful. x++ gives the old value, and the assignment stores it back over the increased one."),
            new RecapCard("1.4.5.c4", "Where should ++ and -- go?", "On lines of their own, as statements. Buried inside a bigger expression, they're easy to misread."),
        ],
    };

    private static LessonContent ComparisonOperators() => new()
    {
        LessonId = "1.4.6",
        Concept = """
            You've used `>`, `<` and `==` to make bools since lesson 1.3.6. Here's the full set of **comparison operators**. Each one asks a yes-or-no question about two values, and answers with a bool:

            - `==` equal to: `level == 60`
            - `!=` not equal to: `health != maxHealth`
            - `<` less than: `health < 20`
            - `>` greater than: `gold > price`
            - `<=` less than or equal to: `health <= 0`
            - `>=` greater than or equal to: `level >= 10`

            Think of the stone marker at a dungeon gate: "Only heroes of level 10 or more may pass." The guard doesn't care how far above 10 you are. They ask one question, and the answer is yes or no. That's `level >= 10`.

            **The rules:**

            1. **Two equals signs to compare.** `=` stores and `==` compares. `bool isMaxLevel = level = 60;` stores 60 in level, then tries to put that int into a bool: **CS0029: Cannot implicitly convert type 'int' to 'bool'**.
            2. **The `=` comes second.** It's `<=` and `>=`, never `=<`. `arrows =< 5` is read as `arrows = < 5`, which is **CS1525: Invalid expression term '<'**.
            3. **Mixed number types are widened,** as in lesson 1.4.1: `distance <= range`, with a double and an int, compares two doubles. But decimal and double still don't mix: **CS0019**.
            4. **Arithmetic goes first.** Comparisons have lower precedence than `+` and `-`, so `health - damage <= 0` subtracts first, which is what you want. But it also means `"Fallen: " + health <= 0` joins first, then compares text with a number: **CS0019: Operator '<=' cannot be applied to operands of type 'string' and 'int'**. Bracket the comparison: `"Fallen: " + (health <= 0)`.
            5. **One comparison at a time.** `1 <= level <= 9` looks like maths, but C# works out `1 <= level` first, then compares that bool with 9: **CS0019** again. Lesson 1.4.7 shows how to join two comparisons with `&&`.

            **Text and chars.** `==` and `!=` compare strings letter by letter, and case counts: `"Ember" == "ember"` is false. `<` and `>` don't work on strings at all (CS0019); lesson 1.12.6 shows how to put text in order. Chars compare by their codes (lesson 1.3.7). So `'a' < 'b'` is true, but so is `'Z' < 'a'`, because every capital from A to Z comes before every small letter.

            **Doubles.** `0.1 + 0.2 == 0.3` is false, because both sides are rounded in binary (lesson 1.3.4). Don't test doubles for exact equality after arithmetic. Check that they're close instead: that the difference between them is smaller than a tiny **tolerance**, such as 0.000001. Lesson 1.4.9 adds `Math.Abs`, which makes that easy. And NaN equals nothing, not even itself: every comparison with NaN is false, except `!=`, which is true.

            **Common errors:**

            - **CS0029**: `=` where you meant `==`.
            - **CS1525**: `=<` instead of `<=`.
            - **CS0019**: comparing text with `<`, chaining comparisons, a missing bracket after text, or decimal with double.
            """,
        UnderTheHood = """
            Comparisons are some of the cheapest things a processor does. For ints, IL has three comparison instructions: `ceq` (equal), `cgt` (greater than) and `clt` (less than). Each takes two values and leaves 1 or 0 behind, which is exactly how a bool is stored (lesson 1.3.6).

            There's no instruction for `<=`, `>=` or `!=`. The compiler builds them from the other three. `a <= b` means "not `a > b`", so it compiles to `cgt` and then a comparison of the answer with 0. `a != b` is `ceq` followed by the same flip.

            Doubles need more care, because of NaN. "Not greater than" isn't the same as "less than or equal to" when one side is NaN, since NaN is neither. So for doubles, the compiler uses `cgt.un`, a version that's also true when the two values are **unordered**, meaning one of them is NaN, and flips that. The result is that `a <= b` is false whenever either side is NaN, just as the rules say.

            When a comparison decides an `if` or a loop (units 1.7 and 1.8), the compiler usually doesn't make a bool at all. It uses a branch instruction, such as `bge` ("jump if greater or equal"), which compares and jumps in one go.

            `==` on two strings compiles to a call to a method, `string.op_Equality`. It checks the lengths first, because strings of different lengths can't be equal, and then compares the chars one by one, by their codes. That's called an **ordinal** comparison: no rules about language or case, just the numbers. Comparing decimals calls methods too, because processors have no decimal instructions.

            `=` and `==` look alike, but the compiler protects you: an assignment gives an int, and an int is never a bool, so the mix-up in rule 1 is caught at compile time. In C, the same slip compiles and quietly does the wrong thing.
            """,
        Examples =
        [
            new WorkedExample(
                "Questions about the hero",
                """
                int health = 35;
                int maxHealth = 120;
                int level = 12;
                const int CryptLevel = 10;

                Console.WriteLine("Hurt: " + (health < maxHealth));
                Console.WriteLine("Full health: " + (health == maxHealth));
                Console.WriteLine("Can enter the crypt: " + (level >= CryptLevel));
                Console.WriteLine("Below the level cap: " + (level != 60));
                """,
                """
                Four questions, four bools.

                - 35 is less than 120, so `Hurt: True`.
                - 35 isn't equal to 120, so `Full health: False`.
                - 12 is at least 10, so `Can enter the crypt: True`.
                - 12 isn't 60, so `Below the level cap: True`.

                Every comparison is in brackets, so it's worked out before it's joined to the text. Remove the brackets from the first line and read the CS0019 error.
                """),
            new WorkedExample(
                "Numbers, chars and text",
                """
                int bowRange = 10;
                double distance = 9.5;
                Console.WriteLine("In range: " + (distance <= bowRange));

                char first = 'Z';
                char second = 'a';
                Console.WriteLine("Z before a: " + (first < second));

                string password = "Ember";
                Console.WriteLine(password == "Ember");
                Console.WriteLine(password == "ember");
                """,
                """
                - The int 10 is widened to a double, and 9.5 is less than 10.0, so it prints `In range: True`.
                - 'Z' is code 90 and 'a' is code 97, so 'Z' comes first: `Z before a: True`.
                - Strings compare letter by letter, and case counts, so it prints `True` and then `False`.

                Try `password < "Fire"` and read the CS0019 error: strings have no `<`.
                """),
            new WorkedExample(
                "Close isn't equal",
                """
                double herbs = 0.1 + 0.2;
                double weight = 0.3;

                Console.WriteLine(herbs);
                Console.WriteLine("Equal: " + (herbs == weight));

                double gap = herbs - weight;
                Console.WriteLine("Close enough: " + (gap < 0.000001));
                """,
                """
                An alchemist weighs 0.1 kg of herbs plus 0.2 kg against a 0.3 kg weight.

                - The herbs come to 0.30000000000000004, because 0.1 and 0.2 can't be stored exactly in binary.
                - So `herbs == weight` is false: `Equal: False`.
                - The gap is tiny, so `Close enough: True`.

                Here the gap happens to be positive. If it were negative, `gap < 0.000001` would be true however big the difference was, which is why lesson 1.4.9 adds `Math.Abs`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int arrows = 7;
                Console.WriteLine(arrows >= 7);
                """,
                "What does this print?",
                ["True", "False", "7", "Error CS0019"],
                0,
                ">= means greater than or equal to, and 7 is equal to 7."),
            new PredictQuestion(
                """
                string enemy = "Mage";
                Console.WriteLine(enemy == "mage");
                """,
                "What does this print?",
                ["False", "True", "Error CS0019", "mage"],
                0,
                "== compares strings exactly, and an upper-case M isn't a lower-case m."),
            new PredictQuestion(
                """
                int level = 5;
                Console.WriteLine(1 <= level <= 10);
                """,
                "What happens?",
                ["Error CS0019: 1 <= level makes a bool, and a bool can't be compared with 10", "It prints True", "It prints False", "It prints 5"],
                0,
                "Comparisons go left to right, one at a time. Join two comparisons with && instead (lesson 1.4.7)."),
            new PredictQuestion(
                """
                char capital = 'Z';
                char small = 'a';
                Console.WriteLine(capital < small);
                """,
                "What does this print?",
                ["True", "False", "Error CS0019", "Z"],
                0,
                "Chars compare by code. 'Z' is 90 and 'a' is 97, so every capital letter comes before every small one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Still standing",
                Prompt = "Print `Alive: True`, using the comparison `health > 0` rather than typing the answer.",
                StarterCode = """
                    int health = 14;
                    // Print whether the hero is alive.
                    """,
                ExpectedOutput = "Alive: True",
                MustContain = ["health > 0"],
                MustNotContain = ["True"],
                Hint = "Put the comparison in brackets, so it's worked out before it's joined to the text.",
                Solution = """
                    int health = 14;
                    Console.WriteLine("Alive: " + (health > 0));
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The crypt gate",
                Prompt = "The crypt admits heroes of level `CryptLevel` or more. Store `bool canEnter = level >= CryptLevel;` and print `Can enter: False`.",
                StarterCode = """
                    const int CryptLevel = 10;
                    int level = 9;
                    // Store whether the hero can enter, then print it.
                    """,
                ExpectedOutput = "Can enter: False",
                MustContain = ["level >= CryptLevel"],
                MustNotContain = ["False"],
                Hint = "\"Or more\" includes the level itself, so it's >=, not >.",
                Solution = """
                    const int CryptLevel = 10;
                    int level = 9;
                    bool canEnter = level >= CryptLevel;
                    Console.WriteLine("Can enter: " + canEnter);
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Is it the boss?",
                Prompt = "Compare `enemy` with `BossName` using `==`, and print `Boss fight: False`.",
                StarterCode = """
                    const string BossName = "Ashen Warden";
                    string enemy = "Ashen Wolf";
                    // Print whether enemy is the boss.
                    """,
                ExpectedOutput = "Boss fight: False",
                MustContain = ["enemy == BossName"],
                MustNotContain = ["False"],
                Hint = "== compares two strings letter by letter.",
                Solution = """
                    const string BossName = "Ashen Warden";
                    string enemy = "Ashen Wolf";
                    Console.WriteLine("Boss fight: " + (enemy == BossName));
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Needs healing",
                Prompt = "The hero needs healing whenever health isn't at its maximum. Use `!=` to print `Needs healing: True`.",
                StarterCode = """
                    int health = 70;
                    int maxHealth = 110;
                    // Print whether health is not equal to maxHealth.
                    """,
                ExpectedOutput = "Needs healing: True",
                MustContain = ["health != maxHealth"],
                MustNotContain = ["True"],
                Hint = "!= is true when the two values are different.",
                Solution = """
                    int health = 70;
                    int maxHealth = 110;
                    Console.WriteLine("Needs healing: " + (health != maxHealth));
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Survive the blow",
                Prompt = "The ogre is about to hit for 31. Print whether the hero survives, using `health - hit > 0`, and then the health that would be left: `Survives: True` and `Health after: 1`.",
                StarterCode = """
                    int health = 32;
                    int hit = 31;
                    // Print whether the hero survives the hit, then the health that would be left.
                    """,
                ExpectedOutput = "Survives: True\nHealth after: 1",
                MustContain = ["health - hit > 0"],
                MustNotContain = ["True", "Health after: 1"],
                Hint = "Inside the brackets, - goes before >, so health - hit > 0 needs no extra brackets of its own.",
                Solution = """
                    int health = 32;
                    int hit = 31;
                    Console.WriteLine("Survives: " + (health - hit > 0));
                    Console.WriteLine("Health after: " + (health - hit));
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Money is decimal",
                Prompt = "This won't compile: **CS0019: Operator '>=' cannot be applied to operands of type 'decimal' and 'double'**. Prices are money. Fix the type of `price`, so it prints `Can afford: False`.",
                StarterCode = """
                    decimal gold = 12.50m;
                    double price = 12.75;
                    Console.WriteLine("Can afford: " + (gold >= price));
                    """,
                ExpectedOutput = "Can afford: False",
                MustContain = ["decimal price", "gold >= price"],
                Hint = "Money is decimal, and a decimal literal ends in m.",
                Solution = """
                    decimal gold = 12.50m;
                    decimal price = 12.75m;
                    Console.WriteLine("Can afford: " + (gold >= price));
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rank letters",
                Prompt = "Dungeon ranks run from A, the best, down to E. A party may enter if its rank is as good as the required rank or better, which means the same letter or an earlier one. Compare the chars and print `Rank is good enough: False`.",
                StarterCode = """
                    char partyRank = 'C';
                    char requiredRank = 'B';
                    // Print whether partyRank is the same as requiredRank or earlier in the alphabet.
                    """,
                ExpectedOutput = "Rank is good enough: False",
                MustContain = ["partyRank <= requiredRank"],
                MustNotContain = ["False"],
                Hint = "Earlier letters have smaller codes. \"The same or earlier\" is <=.",
                Solution = """
                    char partyRank = 'C';
                    char requiredRank = 'B';
                    Console.WriteLine("Rank is good enough: " + (partyRank <= requiredRank));
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Who wins the duel?",
                Prompt = "Each side's damage per hit is its attack minus the other's armour. Work out how many hits each side needs to win, rounding up (lesson 1.4.2). The hero strikes first, so the hero wins when they need no more hits than the enemy. Print `Hero needs 4 hits`, `Enemy needs 5 hits` and `Hero wins: True`.",
                StarterCode = """
                    int heroAttack = 24;
                    int heroArmour = 5;
                    int heroHealth = 90;

                    int enemyAttack = 25;
                    int enemyArmour = 6;
                    int enemyHealth = 70;

                    // 1. Each side's damage per hit.
                    // 2. The hits each side needs: the other's health divided by its damage, rounded up.
                    // 3. Print both, then whether the hero wins.
                    """,
                ExpectedOutput = "Hero needs 4 hits\nEnemy needs 5 hits\nHero wins: True",
                MustContain = ["<="],
                MustNotContain = ["True", "needs 4", "needs 5"],
                Hint = "Rounding up with ints is (health + damage - 1) / damage. \"No more than\" is <=, and the comparison needs brackets when you join it to text.",
                Solution = """
                    int heroAttack = 24;
                    int heroArmour = 5;
                    int heroHealth = 90;

                    int enemyAttack = 25;
                    int enemyArmour = 6;
                    int enemyHealth = 70;

                    int heroDamage = heroAttack - enemyArmour;
                    int enemyDamage = enemyAttack - heroArmour;

                    int heroHits = (enemyHealth + heroDamage - 1) / heroDamage;
                    int enemyHits = (heroHealth + enemyDamage - 1) / enemyDamage;

                    Console.WriteLine("Hero needs " + heroHits + " hits");
                    Console.WriteLine("Enemy needs " + enemyHits + " hits");
                    Console.WriteLine("Hero wins: " + (heroHits <= enemyHits));
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.6.d1",
                Prompt = "Should print `Fallen: False`. The compiler says **CS0019: Operator '<=' cannot be applied to operands of type 'string' and 'int'**.",
                BrokenCode = """
                    int health = 12;
                    Console.WriteLine("Fallen: " + health <= 0);
                    """,
                ExpectedOutput = "Fallen: False",
                Hint = "+ goes before <=, so the text is joined first. Make the comparison happen first.",
                Solution = """
                    int health = 12;
                    Console.WriteLine("Fallen: " + (health <= 0));
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.6.d2",
                Prompt = "Should print `Max level: False`. The compiler says **CS0029: Cannot implicitly convert type 'int' to 'bool'**.",
                BrokenCode = """
                    int level = 42;
                    bool isMaxLevel = level = 60;
                    Console.WriteLine("Max level: " + isMaxLevel);
                    """,
                ExpectedOutput = "Max level: False",
                Hint = "One equals sign stores a value. How many does a comparison need?",
                Solution = """
                    int level = 42;
                    bool isMaxLevel = level == 60;
                    Console.WriteLine("Max level: " + isMaxLevel);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.6.d3",
                Prompt = "Should print `Low on arrows: True`. The compiler says **CS1525: Invalid expression term '<'**.",
                BrokenCode = """
                    int arrows = 4;
                    bool isLow = arrows =< 5;
                    Console.WriteLine("Low on arrows: " + isLow);
                    """,
                ExpectedOutput = "Low on arrows: True",
                Hint = "In \"less than or equal to\", the less-than sign comes first.",
                Solution = """
                    int arrows = 4;
                    bool isLow = arrows <= 5;
                    Console.WriteLine("Low on arrows: " + isLow);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What type of value does `health > 0` produce?",
                null,
                ["bool", "int", "string", "It depends on health"],
                0,
                "Every comparison answers yes or no, so it gives a bool."),
            new QuizQuestion(
                "What does `\"Wolf\" == \"wolf\"` give?",
                null,
                ["false, because == on strings is case-sensitive", "true, because they're the same word", "Error CS0019", "Error CS0029"],
                0,
                "== compares the chars by their codes, and 'W' and 'w' have different codes."),
            new QuizQuestion(
                "Why is `1 <= level <= 10` an error?",
                null,
                ["1 <= level gives a bool, and a bool can't be compared with 10 (CS0019)", "<= can't be used twice in one program", "level must come first", "It isn't: it's true when level is between 1 and 10"],
                0,
                "C# does one comparison at a time. Join two comparisons with && (lesson 1.4.7)."),
            new QuizQuestion(
                "Why can `0.1 + 0.2 == 0.3` be false?",
                null,
                ["Doubles store most fractions approximately, so the two sides differ very slightly", "== doesn't work on doubles", "The sum is worked out as an int", "0.3 is rounded down to 0"],
                0,
                "As doubles, 0.1 + 0.2 is 0.30000000000000004. Compare doubles by checking that the difference is tiny."),
            new QuizQuestion(
                "Why does `Console.WriteLine(\"HP: \" + hp > 0);` fail to compile?",
                null,
                ["+ goes before >, so it compares text with a number (CS0019)", "> can't be used inside WriteLine", "hp must be a bool", "The text needs a space after the colon"],
                0,
                "Bracket the comparison: \"HP: \" + (hp > 0)."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.6.c1", "The six comparison operators", "== equal, != not equal, < less, > greater, <= less or equal, >= greater or equal. Each gives a bool."),
            new RecapCard("1.4.6.c2", "= or ==?", "= stores a value; == asks whether two values are equal. bool b = x = 5; is CS0029."),
            new RecapCard("1.4.6.c3", "How do strings compare?", "== and != compare the text exactly, case included. < and > don't work on strings: that's CS0019."),
            new RecapCard("1.4.6.c4", "How do you compare doubles?", "Not with == after arithmetic: rounding makes tiny differences. Check that the difference is smaller than a tiny tolerance."),
            new RecapCard("1.4.6.c5", "Why does \"HP: \" + hp > 0 fail?", "+ goes before >, so it compares text with a number (CS0019). Bracket the comparison: \"HP: \" + (hp > 0)."),
        ],
    };

    private static LessonContent LogicalOperatorsAndShortCircuiting() => new()
    {
        LessonId = "1.4.7",
        Concept = """
            One comparison answers one question. Real rules usually need more: the city gate opens if you have a pass **and** you aren't wanted; a chest opens if you have the key **or** a lockpick. The **logical operators** combine bools into a single answer:

            - `&&` (and) is true when both sides are true.
            - `||` (or) is true when at least one side is true.
            - `!` (not) flips one bool. You met it in lesson 1.3.6.

            ```
            bool canEnterCity = hasPass && !isWanted;
            bool canOpenChest = hasKey || hasLockpick;
            bool inStarterBand = level >= 1 && level <= 9;
            ```

            The last line fixes the chain from lesson 1.4.6: two comparisons, joined by `&&`.

            **Short-circuiting.** Picture the guard at the city gate with his checklist. If you have no pass, he waves you away. He doesn't bother searching your bags, because the answer is already no. C# does the same:

            - `&&` stops if its left side is false. The answer must be false, so the right side is never evaluated.
            - `||` stops if its left side is true. The answer must be true.

            That isn't just a time-saver. It makes checks safe. In `companions > 0 && loot / companions >= 50`, the division only happens when there's someone to divide by. Swap the two sides, and it crashes with a DivideByZeroException whenever companions is 0. **Put the safety check first.**

            **`&` and `|` don't short-circuit.** On bools they mean "and" and "or" too, but they always evaluate both sides. You'll rarely want that for logic: they're mainly the bit operators of lesson 1.4.8. And `^` on bools is **exclusive or**: true when exactly one side is true.

            **Precedence.** `!` comes first, then comparisons, then `&&`, then `||`. So `hasKey || isRogue && !isBarred` means `hasKey || (isRogue && !isBarred)`, which may not be what you meant. When you mix `&&` and `||`, add brackets to say exactly what you mean.

            **Flipping a whole condition.** `!` binds tightly, so `!health > 0` applies `!` to health, an int: **CS0023: Operator '!' cannot be applied to operand of type 'int'**. Write `!(health > 0)`, or better, `health <= 0`. To flip a condition with `&&` or `||` in it, use **De Morgan's laws**: `!(a && b)` is `!a || !b`, and `!(a || b)` is `!a && !b`. "Not (poisoned or burning)" is "not poisoned and not burning".

            **Only bools.** `health && mana` is **CS0019**: in C#, numbers are never true or false. Write the question you mean: `health > 0 && mana > 0`.

            **Logic errors compile.** `level >= 10 || level <= 19` is true for every level there is. When a condition lets everything through, check whether you meant `&&`. Lesson 1.7.9 works through truth tables.

            Later you'll meet `and`, `or` and `not` as words, in patterns (lesson 2.15.3). They belong to pattern matching and don't replace `&&`, `||` and `!`.

            **Common errors:**

            - **CS0019**: `&&` or `||` on something that isn't a bool.
            - **CS0023**: `!` on a number, usually because of a missing bracket.
            - Conditions that compile but are always true, or always false.
            """,
        UnderTheHood = """
            Short-circuiting is built from jumps. The compiler turns `bool ok = a && b;` into something like: evaluate a; if it's false, jump straight to "the answer is false"; otherwise, evaluate b, and b's value is the answer. `||` is the mirror image: if the left side is true, jump to "the answer is true". The right side's instructions are in the program, but the jump goes round them.

            `&` and `|` on bools compile to the IL instructions `and` and `or`, which work on the 1s and 0s that bools are stored as (lesson 1.3.6). An instruction needs both of its values on the stack, so both sides are always evaluated first. `^` compiles to `xor`, and on two bools, `a ^ b` gives the same answer as `a != b`.

            Short-circuiting is a promise in the C# language specification, not an optimisation the compiler might or might not make. Together with left-to-right evaluation (lesson 1.4.3), it means you can rely on `x != 0 && 10 / x > 1` never dividing by zero, on every machine, every time. C, C++, Java and JavaScript make the same promise, so the habit of putting the safety check first carries over to them.

            Inside an `if` (unit 1.7), the compiler usually doesn't produce a bool at all. `&&` and `||` become a chain of conditional jumps that lead straight to the right block of code.

            There's an old way to remember the precedence, from the algebra of true and false. Write true as 1 and false as 0. Then `a && b` is a × b, and `a || b` is "a + b is more than 0". "And" behaves like multiplying and "or" like adding, so `&&` binds tighter than `||`, just as `*` binds tighter than `+`.
            """,
        Examples =
        [
            new WorkedExample(
                "Rules with and, or and not",
                """
                int level = 12;
                bool hasPass = true;
                bool isWanted = false;
                bool hasKey = false;
                bool hasLockpick = true;

                bool canEnterCity = hasPass && !isWanted;
                bool canOpenChest = hasKey || hasLockpick;
                bool inStarterBand = level >= 1 && level <= 9;

                Console.WriteLine("Enter the city: " + canEnterCity);
                Console.WriteLine("Open the chest: " + canOpenChest);
                Console.WriteLine("In the starter band: " + inStarterBand);
                """,
                """
                - `hasPass && !isWanted`: true and (not false), so true and true. It prints `Enter the city: True`.
                - `hasKey || hasLockpick`: false or true. One is enough, so it prints `Open the chest: True`.
                - `level >= 1 && level <= 9`: 12 is at least 1, but it isn't at most 9, so it prints `In the starter band: False`.

                Make `isWanted` true and predict the first line. Then make `hasLockpick` false too and predict the second.
                """),
            new WorkedExample(
                "Short-circuiting keeps you safe",
                """
                int loot = 120;
                int companions = 0;
                bool richShare = companions > 0 && loot / companions >= 50;
                Console.WriteLine("Rich share: " + richShare);

                int checks = 0;
                bool isNight = false;

                bool ambush = isNight && ++checks > 0;
                Console.WriteLine("Ambush: " + ambush + ", checks made: " + checks);

                ambush = isNight & ++checks > 0;
                Console.WriteLine("Ambush: " + ambush + ", checks made: " + checks);
                """,
                """
                - `companions > 0` is false, so `&&` never evaluates the division. No crash: it prints `Rich share: False`.
                - The `++checks` on the right of `&&` never runs either, because `isNight` is false. It prints `Ambush: False, checks made: 0`.
                - `&` doesn't short-circuit, so this time `++checks` runs, even though the answer was already false. It prints `Ambush: False, checks made: 1`.

                Swap the two sides of the first `&&` and run it: the division runs first and crashes. Increments inside conditions are only here to show what runs. In real code, keep them on lines of their own.
                """),
            new WorkedExample(
                "Brackets say what you mean",
                """
                bool hasKey = true;
                bool isRogue = false;
                bool isBarred = true;

                bool withoutBrackets = hasKey || isRogue && !isBarred;
                bool withBrackets = (hasKey || isRogue) && !isBarred;
                Console.WriteLine("Without brackets: " + withoutBrackets);
                Console.WriteLine("With brackets: " + withBrackets);

                bool isPoisoned = false;
                bool isBurning = true;
                Console.WriteLine(!(isPoisoned || isBurning));
                Console.WriteLine(!isPoisoned && !isBurning);
                """,
                """
                The rule: the door opens for someone with the key or a rogue, but never while it's barred.

                - Without brackets, `&&` goes first, so it's `hasKey || (isRogue && !isBarred)`. hasKey is true, so the whole thing is true, barred or not. It prints `Without brackets: True`, which breaks the rule.
                - With brackets, the "or" is settled first, then the bar is checked. It prints `With brackets: False`.
                - The last two lines are De Morgan's laws at work: "not (poisoned or burning)" and "not poisoned and not burning" always agree. Both print `False`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                bool hasSword = true;
                bool hasShield = false;
                Console.WriteLine(hasSword && hasShield);
                Console.WriteLine(hasSword || hasShield);
                """,
                "What does this print?",
                ["False, then True", "True, then False", "False, then False", "True, then True"],
                0,
                "&& needs both to be true, and || needs at least one."),
            new PredictQuestion(
                """
                int x = 0;
                bool result = x != 0 && 10 / x > 1;
                Console.WriteLine(result);
                """,
                "What happens?",
                ["It prints False", "It crashes with a DivideByZeroException", "It prints True", "Error CS0020"],
                0,
                "x != 0 is false, so && never evaluates the division."),
            new PredictQuestion(
                """
                bool a = true;
                bool b = false;
                bool c = false;
                Console.WriteLine(a || b && c);
                """,
                "What does this print?",
                ["True", "False", "Error CS0019", "a"],
                0,
                "&& goes before ||, so it's a || (b && c), which is true || false. Working left to right would give (true || false) && false, which is false."),
            new PredictQuestion(
                """
                int n = 0;
                bool isOpen = false;
                bool result = isOpen & ++n > 0;
                Console.WriteLine(n);
                """,
                "What does this print?",
                ["1", "0", "2", "False"],
                0,
                "& doesn't short-circuit, so the right side runs and n goes up, even though the answer is already false."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Ready to fight",
                Prompt = "The hero can fight only when alive and armed. Store `bool canFight = isAlive && hasWeapon;` and print `Can fight: False`.",
                StarterCode = """
                    bool isAlive = true;
                    bool hasWeapon = false;
                    // Store whether the hero can fight, then print it.
                    """,
                ExpectedOutput = "Can fight: False",
                MustContain = ["isAlive && hasWeapon"],
                MustNotContain = ["False"],
                Hint = "&& is true only when both sides are.",
                Solution = """
                    bool isAlive = true;
                    bool hasWeapon = false;
                    bool canFight = isAlive && hasWeapon;
                    Console.WriteLine("Can fight: " + canFight);
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Key or lockpick",
                Prompt = "The chest opens with either the key or a lockpick. Use `||` to print `Can open the chest: True`.",
                StarterCode = """
                    bool hasKey = false;
                    bool hasLockpick = true;
                    // Print whether the chest can be opened.
                    """,
                ExpectedOutput = "Can open the chest: True",
                MustContain = ["hasKey || hasLockpick"],
                MustNotContain = ["True"],
                Hint = "|| needs only one side to be true. Bracket it when you join it to the text.",
                Solution = """
                    bool hasKey = false;
                    bool hasLockpick = true;
                    Console.WriteLine("Can open the chest: " + (hasKey || hasLockpick));
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Inside the band",
                Prompt = "The starter zone is for levels `BandLow` to `BandHigh`, inclusive. Join two comparisons with `&&` to print `In band: True`.",
                StarterCode = """
                    const int BandLow = 1;
                    const int BandHigh = 9;
                    int level = 7;
                    // Print whether level is between BandLow and BandHigh, inclusive.
                    """,
                ExpectedOutput = "In band: True",
                MustContain = ["level >= BandLow && level <= BandHigh"],
                MustNotContain = ["True"],
                Hint = "At least the low end, and at most the high end: level >= BandLow && level <= BandHigh.",
                Solution = """
                    const int BandLow = 1;
                    const int BandHigh = 9;
                    int level = 7;
                    bool inBand = level >= BandLow && level <= BandHigh;
                    Console.WriteLine("In band: " + inBand);
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Check before you divide",
                Prompt = "This crashes with a DivideByZeroException, because the hero has no companions. Put `companions > 0 &&` in front of the division, so it prints `Fair share: False` instead.",
                StarterCode = """
                    int loot = 90;
                    int companions = 0;
                    bool fairShare = loot / companions >= 30;
                    Console.WriteLine("Fair share: " + fairShare);
                    """,
                ExpectedOutput = "Fair share: False",
                MustContain = ["companions > 0 &&"],
                Hint = "When the left side of && is false, the right side never runs.",
                Solution = """
                    int loot = 90;
                    int companions = 0;
                    bool fairShare = companions > 0 && loot / companions >= 30;
                    Console.WriteLine("Fair share: " + fairShare);
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Brackets for the door",
                Prompt = "The door opens for someone with the key or a rogue, but never while it's barred. This prints `Door opens: True` even though the door is barred. Add brackets so it prints `Door opens: False`.",
                StarterCode = """
                    bool hasKey = true;
                    bool isRogue = false;
                    bool isBarred = true;
                    bool opens = hasKey || isRogue && !isBarred;
                    Console.WriteLine("Door opens: " + opens);
                    """,
                ExpectedOutput = "Door opens: False",
                MustContain = ["(hasKey || isRogue) && !isBarred"],
                Hint = "&& goes before ||. Which part has to be settled first?",
                Solution = """
                    bool hasKey = true;
                    bool isRogue = false;
                    bool isBarred = true;
                    bool opens = (hasKey || isRogue) && !isBarred;
                    Console.WriteLine("Door opens: " + opens);
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Exactly one lever",
                Prompt = "A puzzle gate opens when exactly one of its two levers is down. Print whether it's open with `^`, pull the right lever down too with `rightDown = true;`, and print again: `Gate open: True`, then `Gate open: False`.",
                StarterCode = """
                    bool leftDown = true;
                    bool rightDown = false;
                    // Print whether exactly one lever is down. Then pull the right lever down and print again.
                    """,
                ExpectedOutput = "Gate open: True\nGate open: False",
                MustContain = ["leftDown ^ rightDown"],
                MustNotContain = ["True", "False"],
                Hint = "^ on bools is true when the two sides are different. Bracket it when you join it to text.",
                Solution = """
                    bool leftDown = true;
                    bool rightDown = false;
                    Console.WriteLine("Gate open: " + (leftDown ^ rightDown));

                    rightDown = true;
                    Console.WriteLine("Gate open: " + (leftDown ^ rightDown));
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Not this and not that",
                Prompt = "Rewrite `canRest` using De Morgan's laws: no `!(`, just `!inCombat && !isPoisoned`. It should still print `Can rest: False`.",
                StarterCode = """
                    bool inCombat = false;
                    bool isPoisoned = true;
                    bool canRest = !(inCombat || isPoisoned);
                    Console.WriteLine("Can rest: " + canRest);
                    """,
                ExpectedOutput = "Can rest: False",
                MustContain = ["!inCombat && !isPoisoned"],
                MustNotContain = ["!("],
                Hint = "!(a || b) is !a && !b: \"not (fighting or poisoned)\" is \"not fighting and not poisoned\".",
                Solution = """
                    bool inCombat = false;
                    bool isPoisoned = true;
                    bool canRest = !inCombat && !isPoisoned;
                    Console.WriteLine("Can rest: " + canRest);
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The ambush rule",
                Prompt = "Bandits ambush the hero at night in the forest or the marsh, unless the hero is sneaking. And they always ambush anyone carrying the cursed idol. Write that as one bool expression, and print it three times: as things stand, after `isSneaking = true;`, and after `hasIdol = true;`. It should print `Ambush: True`, `Ambush: False` and `Ambush: True`.",
                StarterCode = """
                    bool isNight = true;
                    bool inForest = false;
                    bool inMarsh = true;
                    bool isSneaking = false;
                    bool hasIdol = false;
                    // Work out ambush and print it. Then set isSneaking to true, work it out again and print it.
                    // Then set hasIdol to true, work it out again and print it.
                    """,
                ExpectedOutput = "Ambush: True\nAmbush: False\nAmbush: True",
                MustContain = ["(inForest || inMarsh)", "!isSneaking", "hasIdol ||"],
                MustNotContain = ["True", "False"],
                Hint = "Build it from the inside: (inForest || inMarsh) is the place. Night, the place and not sneaking all have to be true together, and the idol overrides everything with ||.",
                Solution = """
                    bool isNight = true;
                    bool inForest = false;
                    bool inMarsh = true;
                    bool isSneaking = false;
                    bool hasIdol = false;

                    bool ambush = hasIdol || (isNight && (inForest || inMarsh) && !isSneaking);
                    Console.WriteLine("Ambush: " + ambush);

                    isSneaking = true;
                    ambush = hasIdol || (isNight && (inForest || inMarsh) && !isSneaking);
                    Console.WriteLine("Ambush: " + ambush);

                    hasIdol = true;
                    ambush = hasIdol || (isNight && (inForest || inMarsh) && !isSneaking);
                    Console.WriteLine("Ambush: " + ambush);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.7.d1",
                Prompt = "Should print `Fallen: False`. The compiler says **CS0023: Operator '!' cannot be applied to operand of type 'int'**.",
                BrokenCode = """
                    int health = 25;
                    bool hasFallen = !health > 0;
                    Console.WriteLine("Fallen: " + hasFallen);
                    """,
                ExpectedOutput = "Fallen: False",
                Hint = "! is applied before >, so it lands on health itself. Either bracket the comparison or ask the opposite question.",
                Solution = """
                    int health = 25;
                    bool hasFallen = health <= 0;
                    Console.WriteLine("Fallen: " + hasFallen);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.7.d2",
                Prompt = "The hero travels alone. Should print `Big share: False`, but it crashes with **System.DivideByZeroException: Attempted to divide by zero.**",
                BrokenCode = """
                    int loot = 200;
                    int companions = 0;
                    bool bigShare = loot / companions > 50 && companions > 0;
                    Console.WriteLine("Big share: " + bigShare);
                    """,
                ExpectedOutput = "Big share: False",
                Hint = "The safety check is there, but && evaluates from the left. It has to come first to protect the division.",
                Solution = """
                    int loot = 200;
                    int companions = 0;
                    bool bigShare = companions > 0 && loot / companions > 50;
                    Console.WriteLine("Big share: " + bigShare);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.7.d3",
                Prompt = "The marsh is for levels 10 to 19. Should print `In band: False` for a level 25 hero, but it prints `In band: True`.",
                BrokenCode = """
                    int level = 25;
                    bool inBand = level >= 10 || level <= 19;
                    Console.WriteLine("In band: " + inBand);
                    """,
                ExpectedOutput = "In band: False",
                Hint = "Every level is either at least 10 or at most 19. Both conditions have to hold at once.",
                Solution = """
                    int level = 25;
                    bool inBand = level >= 10 && level <= 19;
                    Console.WriteLine("In band: " + inBand);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When is `a && b` true?",
                null,
                ["Only when both a and b are true", "When at least one of them is true", "When exactly one of them is true", "When both are false"],
                0,
                "&& is \"and\": both sides must be true."),
            new QuizQuestion(
                "In `x != 0 && 100 / x > 5`, what happens when x is 0?",
                null,
                ["The division is skipped, and the answer is false", "It crashes with a DivideByZeroException", "The answer is true", "It doesn't compile"],
                0,
                "&& short-circuits: a false left side means the right side never runs."),
            new QuizQuestion(
                "Which is `a || b && c` the same as?",
                null,
                ["a || (b && c)", "(a || b) && c", "(a && b) || c", "a && b || c"],
                0,
                "&& has higher precedence than ||, just as * has higher precedence than +."),
            new QuizQuestion(
                "What's the difference between `&&` and `&` on bools?",
                null,
                ["& always evaluates both sides; && skips the right side when the left is false", "& is faster", "&& only works on ints", "There's no difference"],
                0,
                "Both mean \"and\", but only && short-circuits."),
            new QuizQuestion(
                "Which means the same as `!(isPoisoned || isBurning)`?",
                null,
                ["!isPoisoned && !isBurning", "!isPoisoned || !isBurning", "isPoisoned && isBurning", "!isPoisoned || isBurning"],
                0,
                "De Morgan's laws: flipping an \"or\" gives an \"and\" of the flipped parts."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.7.c1", "&&, || and !", "&& is true when both sides are, || when at least one is, and ! flips a bool."),
            new RecapCard("1.4.7.c2", "What is short-circuiting?", "&& skips its right side when the left is false, and || when the left is true. Put the safety check first: x != 0 && 10 / x > 1."),
            new RecapCard("1.4.7.c3", "&& or ||: which goes first?", "&& has higher precedence, so a || b && c is a || (b && c). Add brackets whenever you mix them."),
            new RecapCard("1.4.7.c4", "De Morgan's laws", "!(a && b) is !a || !b, and !(a || b) is !a && !b."),
        ],
    };

    private static LessonContent BitwiseAndShiftOperators() => new()
    {
        LessonId = "1.4.8",
        Concept = """
            An int is stored as 32 bits, each a 0 or a 1 (lesson 1.3.3). Usually you treat it as one number. The **bitwise operators** treat it as a row of 32 separate switches, and work on each switch on its own:

            - `&` (AND): a bit is 1 where **both** numbers have a 1. `0b1100 & 0b1010` is `0b1000`.
            - `|` (OR): a bit is 1 where **either** has a 1. `0b1100 | 0b1010` is `0b1110`.
            - `^` (XOR, exclusive or): a bit is 1 where they're **different**. `0b1100 ^ 0b1010` is `0b0110`.
            - `~` (NOT): flips **every** bit. `~0` is -1, because all 32 bits become 1s.

            The **shift operators** slide the bits along:

            - `<<` shifts left, filling the gap with 0s. Each place doubles the number: `1 << 3` is 8.
            - `>>` shifts right, dropping the bits that fall off the end. Each place halves it, rounding down: `40 >> 2` is 10.

            Think of a row of lanterns along a castle wall, each lit or dark. "Light lantern 3" is `|`. "Put out lantern 3" is `&` with `~`. "Is lantern 3 lit?" is `&`. The whole wall fits in one number, and you can change any lantern without touching the others.

            **Flags.** That's the main use in a game: many yes-or-no facts packed into one int. Each fact gets its own bit, so its value is a power of two:

            ```
            const int Poisoned = 1 << 0;   // 0b0001
            const int Burning = 1 << 1;    // 0b0010
            const int Stunned = 1 << 2;    // 0b0100

            int effects = 0;
            effects |= Poisoned;                          // add
            effects &= ~Poisoned;                         // remove
            effects ^= Burning;                           // toggle
            bool isStunned = (effects & Stunned) != 0;    // test
            ```

            Emberfall has at most six to eight status effects in the whole game, so all of them fit in one number. Lesson 1.14.3 gives flags proper names with a flags enum.

            **The rules:**

            - **Whole numbers only.** These operators work on the integer types. `2.5 & 1` is **CS0019**.
            - **Brackets for tests.** `&`, `^` and `|` have lower precedence than `==` and `!=`. So `effects & Stunned != 0` means `effects & (Stunned != 0)`, an int with a bool: **CS0019: Operator '&' cannot be applied to operands of type 'int' and 'bool'**. Write `(effects & Stunned) != 0`.
            - **Shifts come after `+` and `-`.** `1 << 2 + 1` is `1 << 3`. And `"Bonus: " + bonus << 1` joins first, then tries to shift text: CS0019. Bracket the shift.
            - **Small types become int.** byte & byte gives an int, as `+` does (lesson 1.4.1), so storing it in a byte is CS0266.
            - **`^` isn't a power.** `2 ^ 3` is 1, not 8. For powers of two, use `1 << n`. For other powers, there's `Math.Pow` in lesson 1.4.9.
            - **On bools, they're logic.** `&`, `|` and `^` on bools are the logical operators of lesson 1.4.7, without short-circuiting.

            **Seeing the bits.** `effects.ToString("B4")` turns a number into its bits, padded to at least 4 digits, and `ToString("X6")` turns it into hex, padded to 6. Format strings like these are lesson 1.6.4.

            **Common errors:**

            - **CS0019**: a flag test without brackets, or a bit operator on a double.
            - **CS0266**: the int answer from two bytes stored back in a byte.
            - `^` used as a power, which compiles and gives the wrong answer.
            """,
        UnderTheHood = """
            Each bitwise operator is a single IL instruction: `and`, `or`, `xor` and `not`, plus `shl`, `shr` and `shr.un` for the shifts. Each one becomes a single processor instruction, among the fastest a processor has.

            **Why `~5` is -6.** In two's complement (lesson 1.3.3), negating a number means flipping every bit and then adding one. So flipping without adding one gives one less than the negative: `~x` is always `-x - 1`.

            **Right shifts and the sign.** For signed types like int, `>>` is an **arithmetic shift**: it copies the sign bit into the gap, so negative numbers stay negative. `-7 >> 1` is -4, because it rounds down, while `-7 / 2` is -3, because division rounds toward zero. For unsigned types, `>>` fills with 0s. C# 11 added `>>>`, the **unsigned right shift**, which always fills with 0s, even for an int: `-8 >>> 1` is 2,147,483,644.

            **Shift counts wrap.** For an int, only the lowest five bits of the shift count are used, so counts go from 0 to 31: `1 << 32` is 1, not 0, and `1 << 33` is 2. For a long, the lowest six bits are used. C# defines this exactly. In C, shifting too far is undefined, and anything can happen.

            **Compound forms.** `&=`, `|=`, `^=`, `<<=`, `>>=` and `>>>=` all exist, and they convert back to the variable's type like every compound assignment (lesson 1.4.4). That's why `effects |= Burning;` works on a byte. Removing a flag from a byte is the awkward case: `~Burning` is a negative int, which can't be stored in a byte without a cast (unit 1.5). It's one reason flags are usually ints, or a flags enum.

            **Let the JIT do the tricks.** Multiplying and dividing by a constant power of two already become shifts where the answer is the same (lesson 1.4.2). So write `* 8` when you mean maths, and `<< 3` when you mean bits. The program is just as fast, and the reader knows what you meant.

            **Counting flags.** `int.PopCount(effects)` counts the bits that are on, which tells you how many effects the hero has.
            """,
        Examples =
        [
            new WorkedExample(
                "Status effects in one int",
                """
                const int Poisoned = 1 << 0;
                const int Burning = 1 << 1;
                const int Stunned = 1 << 2;

                int effects = 0;
                effects |= Poisoned;
                effects |= Stunned;
                Console.WriteLine("Effects: " + effects);
                Console.WriteLine("Stunned: " + ((effects & Stunned) != 0));
                Console.WriteLine("Burning: " + ((effects & Burning) != 0));

                effects &= ~Poisoned;
                Console.WriteLine("After the antidote: " + effects);
                """,
                """
                The three flags are 1, 2 and 4: bits 0, 1 and 2.

                - `|=` turns bits on. After poison and a stun, effects is `0b0101`, which prints as `Effects: 5`.
                - `effects & Stunned` keeps only the Stunned bit, which is on, so it isn't 0: `Stunned: True`. The Burning bit is off, so `effects & Burning` is 0: `Burning: False`.
                - `~Poisoned` is every bit on except bit 0. `&=` with it turns bit 0 off and leaves the rest alone, so it prints `After the antidote: 4`.

                Add `effects ^= Burning;` before the last line and predict what it prints.
                """),
            new WorkedExample(
                "Seeing the bits",
                """
                int a = 0b1100;
                int b = 0b1010;

                Console.WriteLine("a & b: " + (a & b).ToString("B4"));
                Console.WriteLine("a | b: " + (a | b).ToString("B4"));
                Console.WriteLine("a ^ b: " + (a ^ b).ToString("B4"));
                Console.WriteLine("~a: " + ~a);
                """,
                """
                `ToString("B4")` shows a number's bits, so you can check each operator column by column.

                - AND keeps only the bit both have on: `a & b: 1000`.
                - OR keeps every bit either has on: `a | b: 1110`.
                - XOR keeps the bits that differ: `a ^ b: 0110`.
                - NOT flips all 32 bits of 12, which gives -13: `~a: -13`.

                Every operation is in brackets before `.ToString`. Without them, `a & b.ToString("B4")` would try to AND an int with a string.
                """),
            new WorkedExample(
                "Shifting",
                """
                int bonus = 3;
                Console.WriteLine("Doubled: " + (bonus << 1));
                Console.WriteLine("Doubled four times: " + (bonus << 4));
                Console.WriteLine("Halved three times: " + (160 >> 3));

                Console.WriteLine("-7 >> 1: " + (-7 >> 1));
                Console.WriteLine("-7 / 2: " + (-7 / 2));
                Console.WriteLine("2 ^ 3: " + (2 ^ 3));
                """,
                """
                - Each place left doubles: 3, then 6. Four places is × 16, so 48. It prints `Doubled: 6` and `Doubled four times: 48`.
                - Each place right halves: 160, 80, 40, 20. It prints `Halved three times: 20`.
                - `>>` rounds down and `/` rounds toward zero, so for -7 they disagree: `-7 >> 1: -4` and `-7 / 2: -3`.
                - `^` is XOR, not a power: `0b10 ^ 0b11` is `0b01`, so it prints `2 ^ 3: 1`.

                Remove the brackets from the first line and read the error: + goes before <<, so it would try to shift text.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(6 & 3);
                """,
                "What does this print?",
                ["2", "7", "5", "9"],
                0,
                "6 is 0b110 and 3 is 0b011. Only the middle bit is on in both, and 0b010 is 2."),
            new PredictQuestion(
                """
                Console.WriteLine(6 | 3);
                """,
                "What does this print?",
                ["7", "9", "2", "5"],
                0,
                "0b110 | 0b011 is 0b111: every bit that's on in either. That's 7, not 6 + 3."),
            new PredictQuestion(
                """
                Console.WriteLine(1 << 5);
                """,
                "What does this print?",
                ["32", "5", "6", "10"],
                0,
                "Shifting 1 left five places doubles it five times: 2, 4, 8, 16, 32."),
            new PredictQuestion(
                """
                Console.WriteLine(~0);
                """,
                "What does this print?",
                ["-1", "1", "0", "4294967295"],
                0,
                "~0 turns all 32 bits on, and in an int that's -1. As a uint, the same bits would be 4294967295."),
            new PredictQuestion(
                """
                int effects = 5;
                Console.WriteLine(effects & 4 != 0);
                """,
                "What happens?",
                ["Error CS0019: != goes first, so it tries to AND an int with a bool", "It prints True", "It prints 4", "It prints 1"],
                0,
                "& has lower precedence than !=. Bracket the test: (effects & 4) != 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Into the fire",
                Prompt = "The poisoned hero steps into the fire. Add `Burning` to `effects` with `|=`, then print `Effects: 3`.",
                StarterCode = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;

                    int effects = Poisoned;
                    // Add Burning to effects, then print effects.
                    """,
                ExpectedOutput = "Effects: 3",
                MustContain = ["effects |= Burning"],
                MustNotContain = ["3"],
                Hint = "|= turns on the bits that are on in Burning, and leaves the rest as they were.",
                Solution = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;

                    int effects = Poisoned;
                    effects |= Burning;
                    Console.WriteLine("Effects: " + effects);
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Is the hero burning?",
                Prompt = "Test the Burning bit with `(effects & Burning) != 0`, store the answer in a bool, and print `Burning: False`.",
                StarterCode = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;
                    const int Stunned = 1 << 2;

                    int effects = Poisoned | Stunned;
                    // Store whether the Burning bit is on, then print it.
                    """,
                ExpectedOutput = "Burning: False",
                MustContain = ["(effects & Burning) != 0"],
                MustNotContain = ["False"],
                Hint = "effects & Burning is 0 unless the Burning bit is on. The brackets matter, because != goes before &.",
                Solution = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;
                    const int Stunned = 1 << 2;

                    int effects = Poisoned | Stunned;
                    bool isBurning = (effects & Burning) != 0;
                    Console.WriteLine("Burning: " + isBurning);
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e3",
                Tier = ExerciseTier.Core,
                Title = "The antidote",
                Prompt = "The antidote cures poison and nothing else. Remove `Poisoned` with `&=` and `~`, then print `Effects: 6`.",
                StarterCode = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;
                    const int Stunned = 1 << 2;

                    int effects = Poisoned | Burning | Stunned;
                    // Remove Poisoned, then print effects.
                    """,
                ExpectedOutput = "Effects: 6",
                MustContain = ["&= ~Poisoned"],
                MustNotContain = ["6"],
                Hint = "~Poisoned has every bit on except Poisoned's. ANDing with it turns that one bit off.",
                Solution = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;
                    const int Stunned = 1 << 2;

                    int effects = Poisoned | Burning | Stunned;
                    effects &= ~Poisoned;
                    Console.WriteLine("Effects: " + effects);
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Ranks that double",
                Prompt = "Each rank of a talent doubles its bonus. Shift `baseBonus` left by `rank` places, with no `*`, and print `Bonus: 48`.",
                StarterCode = """
                    int baseBonus = 3;
                    int rank = 4;
                    // Shift baseBonus left by rank places, then print it.
                    """,
                ExpectedOutput = "Bonus: 48",
                MustContain = ["<< rank"],
                MustNotContain = ["48", "*"],
                Hint = "int bonus = baseBonus << rank; Four places left is four doublings.",
                Solution = """
                    int baseBonus = 3;
                    int rank = 4;
                    int bonus = baseBonus << rank;
                    Console.WriteLine("Bonus: " + bonus);
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Flip the torch",
                Prompt = "Toggle the torch with `lights ^= Torch;` and print whether it's lit, using `(lights & Torch) != 0`. Then toggle it again and print again: `Torch lit: True`, then `Torch lit: False`.",
                StarterCode = """
                    const int Torch = 1 << 0;
                    const int Lantern = 1 << 1;

                    int lights = Lantern;
                    // Toggle the torch and print whether it's lit. Then toggle it again and print again.
                    """,
                ExpectedOutput = "Torch lit: True\nTorch lit: False",
                MustContain = ["lights ^= Torch", "(lights & Torch) != 0"],
                MustNotContain = ["True", "False"],
                Hint = "^= flips the bit each time, and leaves the lantern's bit alone. The test needs brackets twice: once round the &, and once round the whole comparison when you join it to text.",
                Solution = """
                    const int Torch = 1 << 0;
                    const int Lantern = 1 << 1;

                    int lights = Lantern;

                    lights ^= Torch;
                    Console.WriteLine("Torch lit: " + ((lights & Torch) != 0));

                    lights ^= Torch;
                    Console.WriteLine("Torch lit: " + ((lights & Torch) != 0));
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Pack a colour",
                Prompt = "The colour of a tavern's sign is stored as one int: red in the top byte, green in the middle and blue at the bottom. Pack red 255, green 120 and blue 40 into `colour` with `<<` and `|`, so it prints `Colour: FF7828`.",
                StarterCode = """
                    int red = 255;
                    int green = 120;
                    int blue = 40;
                    int colour = 0;
                    // Pack red, green and blue into colour: red shifted left 16 places, green 8, blue not at all.
                    Console.WriteLine("Colour: " + colour.ToString("X6"));
                    """,
                ExpectedOutput = "Colour: FF7828",
                MustContain = ["<< 16", "<< 8", "|"],
                MustNotContain = ["FF7828", "0xFF"],
                Hint = "(red << 16) | (green << 8) | blue. The shifts move each byte into place, and | puts them together without disturbing each other.",
                Solution = """
                    int red = 255;
                    int green = 120;
                    int blue = 40;
                    int colour = (red << 16) | (green << 8) | blue;
                    Console.WriteLine("Colour: " + colour.ToString("X6"));
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Unpack a colour",
                Prompt = "Now the other way. Pull each byte out of `colour` by shifting it to the bottom with `>>` and keeping only the lowest 8 bits with `& 0xFF`. Print `Red: 58`, `Green: 159` and `Blue: 92`.",
                StarterCode = """
                    int colour = 0x3A9F5C;
                    // Red is the top byte, green the middle one and blue the bottom one. Pull each out and print it.
                    """,
                ExpectedOutput = "Red: 58\nGreen: 159\nBlue: 92",
                MustContain = [">> 16", ">> 8", "& 0xFF"],
                MustNotContain = ["58", "159", "92"],
                Hint = "Green is (colour >> 8) & 0xFF: the shift drops blue off the end, and the & throws away red. Blue needs no shift at all.",
                Solution = """
                    int colour = 0x3A9F5C;

                    int red = (colour >> 16) & 0xFF;
                    int green = (colour >> 8) & 0xFF;
                    int blue = colour & 0xFF;

                    Console.WriteLine("Red: " + red);
                    Console.WriteLine("Green: " + green);
                    Console.WriteLine("Blue: " + blue);
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A bad day in the marsh",
                Prompt = "Follow the hero's day with flags. A fire trap adds Burning and Weakened in one statement. A wolf adds Bleeding. Rolling in the snow removes Burning and then toggles Frozen. Then print the effects as six bits with `effects.ToString(\"B6\")`, whether the hero can act (they can't if either Stunned or Frozen is on), and whether both Bleeding and Weakened are on: `Effects: 111000`, `Can act: False` and `Bleeding and weakened: True`.",
                StarterCode = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;
                    const int Stunned = 1 << 2;
                    const int Bleeding = 1 << 3;
                    const int Frozen = 1 << 4;
                    const int Weakened = 1 << 5;

                    int effects = 0;
                    // 1. The fire trap: add Burning and Weakened in one statement.
                    // 2. The wolf: add Bleeding.
                    // 3. The snow: remove Burning, then toggle Frozen.
                    // 4. Print the effects as six bits, whether the hero can act, and whether both Bleeding and Weakened are on.
                    """,
                ExpectedOutput = "Effects: 111000\nCan act: False\nBleeding and weakened: True",
                MustContain = ["|=", "&= ~Burning", "^= Frozen"],
                MustNotContain = ["111000", "True", "False", "56"],
                Hint = "Flags combine with |, so Burning | Weakened is both at once. \"Neither is on\" means effects & (Stunned | Frozen) is 0. \"Both are on\" means ANDing with both flags gives both flags back.",
                Solution = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;
                    const int Stunned = 1 << 2;
                    const int Bleeding = 1 << 3;
                    const int Frozen = 1 << 4;
                    const int Weakened = 1 << 5;

                    int effects = 0;
                    effects |= Burning | Weakened;
                    effects |= Bleeding;
                    effects &= ~Burning;
                    effects ^= Frozen;

                    bool canAct = (effects & (Stunned | Frozen)) == 0;
                    bool isBleedingAndWeakened = (effects & (Bleeding | Weakened)) == (Bleeding | Weakened);

                    Console.WriteLine("Effects: " + effects.ToString("B6"));
                    Console.WriteLine("Can act: " + canAct);
                    Console.WriteLine("Bleeding and weakened: " + isBleedingAndWeakened);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.8.d1",
                Prompt = "Should print `Stunned: True`. The compiler says **CS0019: Operator '&' cannot be applied to operands of type 'int' and 'bool'**.",
                BrokenCode = """
                    const int Poisoned = 1 << 0;
                    const int Stunned = 1 << 2;

                    int effects = Poisoned | Stunned;
                    bool isStunned = effects & Stunned != 0;
                    Console.WriteLine("Stunned: " + isStunned);
                    """,
                ExpectedOutput = "Stunned: True",
                Hint = "!= goes before &, so Stunned != 0 is worked out first and gives a bool. Make the & happen first.",
                Solution = """
                    const int Poisoned = 1 << 0;
                    const int Stunned = 1 << 2;

                    int effects = Poisoned | Stunned;
                    bool isStunned = (effects & Stunned) != 0;
                    Console.WriteLine("Stunned: " + isStunned);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.8.d2",
                Prompt = "The antidote should cure poison and leave the burning alone. Should print `Effects: 2`, but it prints `Effects: 1`.",
                BrokenCode = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;

                    int effects = Poisoned | Burning;
                    effects &= Poisoned;
                    Console.WriteLine("Effects: " + effects);
                    """,
                ExpectedOutput = "Effects: 2",
                Hint = "ANDing with Poisoned keeps only the Poisoned bit, which is the opposite of what you want. AND with every bit except Poisoned's.",
                Solution = """
                    const int Poisoned = 1 << 0;
                    const int Burning = 1 << 1;

                    int effects = Poisoned | Burning;
                    effects &= ~Poisoned;
                    Console.WriteLine("Effects: " + effects);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.8.d3",
                Prompt = "A rank 6 talent deals 2 to the power of 6 damage. Should print `Damage: 64`, but it prints `Damage: 4`.",
                BrokenCode = """
                    int rank = 6;
                    int damage = 2 ^ rank;
                    Console.WriteLine("Damage: " + damage);
                    """,
                ExpectedOutput = "Damage: 64",
                Hint = "In C#, ^ is exclusive or, not a power. For a power of two, shift a 1 left.",
                Solution = """
                    int rank = 6;
                    int damage = 1 << rank;
                    Console.WriteLine("Damage: " + damage);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `0b1100 & 0b1010`?",
                null,
                ["0b1000", "0b1110", "0b0110", "0b10110"],
                0,
                "& keeps only the bits that are on in both numbers, and only the top bit is."),
            new QuizQuestion(
                "Which statement removes the Burning flag from effects, and leaves the others alone?",
                null,
                ["effects &= ~Burning;", "effects |= Burning;", "effects &= Burning;", "effects -= ~Burning;"],
                0,
                "~Burning has every bit on except Burning's, so ANDing with it turns off just that one bit."),
            new QuizQuestion(
                "What does `x << 3` do to a positive int, as long as nothing falls off the top?",
                null,
                ["Multiplies it by 8", "Multiplies it by 3", "Adds 3", "Divides it by 8"],
                0,
                "Each place left doubles the number, and three doublings is × 8."),
            new QuizQuestion(
                "Why does `effects & Stunned != 0` fail to compile?",
                null,
                ["!= goes before &, so it tries to AND an int with a bool (CS0019)", "& only works on bools", "Stunned must be a bool", "!= can't be used with flags"],
                0,
                "Bracket the AND: (effects & Stunned) != 0."),
            new QuizQuestion(
                "What does `2 ^ 3` give in C#?",
                null,
                ["1, because ^ is exclusive or", "8, because ^ is a power", "6", "Error CS0019"],
                0,
                "0b10 ^ 0b11 is 0b01. C# has no power operator: use 1 << n or Math.Pow."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.8.c1", "& | ^ ~ on ints", "They work bit by bit: & keeps bits on in both, | in either, ^ in exactly one, and ~ flips every bit."),
            new RecapCard("1.4.8.c2", "Add, remove, toggle and test a flag", "Add: f |= Flag. Remove: f &= ~Flag. Toggle: f ^= Flag. Test: (f & Flag) != 0, with the brackets."),
            new RecapCard("1.4.8.c3", "What do << and >> do?", "Slide the bits. x << n multiplies by 2 to the power of n, and x >> n halves n times, rounding down."),
            new RecapCard("1.4.8.c4", "Is ^ a power operator?", "No. In C#, ^ is exclusive or: 2 ^ 3 is 1. Use 1 << n for powers of two, or Math.Pow."),
        ],
    };

    private static LessonContent TheMathClass() => new()
    {
        LessonId = "1.4.9",
        Concept = """
            Some maths comes up again and again: the bigger of two numbers, a square root, rounding up. You could build each one from operators, but .NET already has them, tested and fast, in the **Math** class. It's part of the `System` namespace, so it's always there.

            You use it by **calling** its **methods**, the same way you call `Console.WriteLine`: the class name, a dot, the method's name, and then the values it needs in brackets, separated by commas. Those values are its **arguments**. The method works out an answer and hands it back, so a call is an expression: you can store it, print it or use it in more maths.

            ```
            int damage = Math.Max(attack - armour, 1);
            ```

            Think of the tables at the back of a rulebook. Nobody works out the odds from scratch in the middle of a game. You look the answer up and carry on. Math is that back section, for numbers.

            **The methods you'll use most:**

            - `Math.Max(a, b)` and `Math.Min(a, b)` give the bigger and the smaller. Careful: `Math.Max(damage, 1)` means "at least 1", and `Math.Min(health, maxHealth)` means "at most maxHealth". That reversal trips everyone up once.
            - `Math.Clamp(value, min, max)` keeps a value inside a range: `Math.Clamp(morale, 0, 100)`.
            - `Math.Abs(x)` is the distance from zero, never negative. `Math.Abs(a - b) < 0.000001` checks two doubles are close, whichever is bigger (lesson 1.4.6).
            - `Math.Pow(x, y)` is x to the power of y: `Math.Pow(1.1, 3)` is 1.1 × 1.1 × 1.1.
            - `Math.Sqrt(x)` is the square root. The distance between two points on a map is `Math.Sqrt(dx * dx + dy * dy)`.
            - `Math.Floor(x)` rounds down, `Math.Ceiling(x)` rounds up, `Math.Truncate(x)` drops the fraction, toward zero, and `Math.Round(x)` goes to the nearest whole number. `Math.Round(x, 2)` keeps two decimal places.
            - `Math.PI` and `Math.E` are constants, not methods, so they have no brackets.

            **The rules:**

            1. **Know what type comes back.** `Max`, `Min`, `Clamp` and `Abs` give back the type you gave them: two ints in, an int out. Mix an int and a double, and you get a double. `Pow` and `Sqrt` always give a double, and `Floor`, `Ceiling`, `Truncate` and `Round` give a double when you give them one. So `int bonus = Math.Pow(2, 3);` is **CS0266**, even though 8 is a whole number. Store the answer in a double, or convert it (unit 1.5).
            2. **Halves go to even.** `Math.Round(2.5)` is 2, and `Math.Round(3.5)` is 4. This is called **banker's rounding**. Lesson 1.5.7 explains why, and shows how to choose another rule.
            3. **The right number of arguments.** `Math.Max(a, b, c)` is **CS1501: No overload for method 'Max' takes 3 arguments**. Nest the calls instead: `Math.Max(a, Math.Max(b, c))`.
            4. **Keep the `Math.`** On its own, `Max(a, b)` is **CS0103: The name 'Max' does not exist in the current context**. A misspelt method, like `Math.Squareroot`, is **CS0117**.

            **Common errors:**

            - **CS0266**: a double answer stored in an int.
            - **CS1501**: too many or too few arguments.
            - **CS0103** and **CS0117**: a missing `Math.` or a misspelt name.
            - Max where you meant Min, which compiles and does the opposite.
            """,
        UnderTheHood = """
            `Math` is a **static class** (lesson 2.5.2): you never create a Math object, and its methods belong to the class itself. Its full name is `System.Math`, and the implicit `using System;` (lesson 1.2.6) is why you can write just `Math`.

            Most of its methods come in several versions, called **overloads** (lesson 1.9.6). `Math.Max` has one for int, one for long, one for double, one for decimal and more. The compiler picks the best match for your arguments, using the same widening rules as the operators: for `Math.Max(3, 7.5)`, it picks the double version and widens 3 to 3.0. `Math.Pow` and `Math.Sqrt` only come in a double version, which is why they always give back a double.

            Calling a method usually costs a little, but many Math methods are **intrinsics**: the JIT compiler recognises them and puts a processor instruction in place of the call. `Math.Sqrt`, for example, becomes the processor's own square-root instruction, on both x64 and ARM64, the kind of processor in your phone.

            **Edge cases worth knowing:**

            - `Math.Sqrt(-1)` is NaN, not an error (lesson 1.3.4).
            - `Math.Abs(int.MinValue)` throws an `OverflowException`, because +2,147,483,648 doesn't fit in an int.
            - `Math.Clamp` throws an `ArgumentException` if min is bigger than max.
            - `Math.Floor(7)`, with an int, is **CS0121**, an ambiguous call: an int could become a double or a decimal, and neither is a better match. Floor, Ceiling and Round are for numbers that have fractions.
            - `Math.Round(2.675, 2)` is 2.67, not 2.68. As a double, 2.675 is really 2.67499999..., which is just below the halfway point. Lesson 1.5.6 is all about traps like this.

            Banker's rounding exists for totals. If every half always rounded up, rounding thousands of prices or damage numbers would push the total up a little each time. Sending halves to the even neighbour rounds up half the time and down half the time, so the errors cancel out.

            Two relatives: `MathF` has most of the same methods for floats, returning floats. And `Math.DivRem(17, 5)` gives you the quotient and the remainder together, from a single division, as a pair of values called a tuple (lesson 1.14.4).
            """,
        Examples =
        [
            new WorkedExample(
                "Keeping numbers in range",
                """
                int attack = 9;
                int armour = 14;
                int damage = Math.Max(attack - armour, 1);
                Console.WriteLine("Damage: " + damage);

                int health = 85;
                int maxHealth = 100;
                int heal = 40;
                health = Math.Min(health + heal, maxHealth);
                Console.WriteLine("Health: " + health);

                int morale = Math.Clamp(130, 0, 100);
                Console.WriteLine("Morale: " + morale);
                """,
                """
                Three ways to keep a number sensible.

                - The armour is thicker than the attack, so `attack - armour` is -5. A hit should never heal the target, so `Math.Max` makes it at least 1: `Damage: 1`.
                - 85 + 40 is 125, but health can't pass its maximum. `Math.Min` keeps the smaller: `Health: 100`.
                - `Math.Clamp` does both jobs at once: 130 is above 100, so it prints `Morale: 100`.

                Max for a floor, Min for a ceiling. Swap Max and Min in the first two calls and see what goes wrong.
                """),
            new WorkedExample(
                "Rounding four ways",
                """
                double averageHit = 7.6;
                Console.WriteLine("Round: " + Math.Round(averageHit));
                Console.WriteLine("Floor: " + Math.Floor(averageHit));
                Console.WriteLine("Ceiling: " + Math.Ceiling(averageHit));

                double loss = -7.6;
                Console.WriteLine("Truncate: " + Math.Truncate(loss));
                Console.WriteLine("Floor: " + Math.Floor(loss));

                Console.WriteLine("Round 2.5: " + Math.Round(2.5));
                Console.WriteLine("Round 3.5: " + Math.Round(3.5));
                Console.WriteLine("Two places: " + Math.Round(3.14159, 2));
                """,
                """
                - 7.6 rounds to the nearest, 8; floors down to 7; and ceilings up to 8. Each answer is a double, and a double with no fraction prints without a point.
                - For negatives, the difference between Truncate and Floor shows. Truncate drops the fraction, so -7.6 becomes -7. Floor goes down, and down from -7.6 is -8.
                - Halves go to the even neighbour: `Round 2.5: 2` and `Round 3.5: 4`.
                - With a second argument, Round keeps that many decimal places: `Two places: 3.14`.
                """),
            new WorkedExample(
                "Distance, powers and the XP curve",
                """
                int heroX = 2;
                int heroY = 3;
                int campX = 8;
                int campY = 11;

                int dx = campX - heroX;
                int dy = campY - heroY;
                double distance = Math.Sqrt(dx * dx + dy * dy);
                Console.WriteLine("Distance to camp: " + distance);

                double rankFiveBonus = Math.Pow(2, 5);
                Console.WriteLine("Rank 5 bonus: " + rankFiveBonus);

                double xpForLevelFive = Math.Round(165 * Math.Pow(1.1, 3));
                Console.WriteLine("XP for level 5: " + xpForLevelFive);
                """,
                """
                - The camp is 6 squares across and 8 up. By Pythagoras, the straight-line distance is the square root of 36 + 64, so it prints `Distance to camp: 10`.
                - `Math.Pow(2, 5)` is 2 × 2 × 2 × 2 × 2, a double: `Rank 5 bonus: 32`.
                - Level 2 needs 165 XP, and each level after needs 10% more. Level 5 is three steps on, so it's 165 × 1.1³, which is 219.615. Rounded, it prints `XP for level 5: 220`.

                Remove the `Math.Round` and run it again: the long tail of digits is double rounding at work (lesson 1.3.4). Round numbers before you show them to a player.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Math.Max(4, 9));
                """,
                "What does this print?",
                ["9", "4", "13", "True"],
                0,
                "Math.Max gives back the bigger of its two arguments."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Floor(-2.5));
                """,
                "What does this print?",
                ["-3", "-2", "-2.5", "3"],
                0,
                "Floor always goes down, and down from -2.5 is -3. Truncate would give -2."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Round(4.5));
                """,
                "What does this print?",
                ["4", "5", "4.5", "Error CS0121"],
                0,
                "Halves go to the even neighbour by default, and 4 is even."),
            new PredictQuestion(
                """
                int bonus = Math.Pow(2, 3);
                Console.WriteLine(bonus);
                """,
                "What happens?",
                ["Error CS0266: Math.Pow gives a double, which won't go into an int", "It prints 8", "It prints 6", "It prints 8.0"],
                0,
                "Math.Pow always returns a double, whatever its value."),
            new PredictQuestion(
                """
                Console.WriteLine(Math.Clamp(-20, 0, 100));
                """,
                "What does this print?",
                ["0", "-20", "100", "20"],
                0,
                "-20 is below the bottom of the range, so Clamp gives the bottom: 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.9.e1",
                Tier = ExerciseTier.Core,
                Title = "At least one",
                Prompt = "A hit always does at least 1 damage, however thick the armour. Work out each hit with `Math.Max(attack - armour, 1)` and print `Damage: 1` for the weak attack and `Damage: 7` for the strong one.",
                StarterCode = """
                    int armour = 12;

                    int attack = 7;
                    // Damage is attack minus armour, but never less than 1. Print it.

                    attack = 19;
                    // The same again for the stronger attack.
                    """,
                ExpectedOutput = "Damage: 1\nDamage: 7",
                MustContain = ["Math.Max(attack - armour, 1)"],
                MustNotContain = ["Damage: 1", "Damage: 7"],
                Hint = "int damage = Math.Max(attack - armour, 1); The second time, damage already exists, so just assign to it.",
                Solution = """
                    int armour = 12;

                    int attack = 7;
                    int damage = Math.Max(attack - armour, 1);
                    Console.WriteLine("Damage: " + damage);

                    attack = 19;
                    damage = Math.Max(attack - armour, 1);
                    Console.WriteLine("Damage: " + damage);
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Never above full",
                Prompt = "Healing can't take the hero past full health. Heal by `smallHeal` with `Math.Min`, and print `Health: 90`. Then heal by `bigHeal` the same way, and print `Health: 100`.",
                StarterCode = """
                    int health = 70;
                    int maxHealth = 100;
                    int smallHeal = 20;
                    int bigHeal = 45;
                    // Heal by smallHeal, but never above maxHealth, and print health. Then the same with bigHeal.
                    """,
                ExpectedOutput = "Health: 90\nHealth: 100",
                MustContain = ["Math.Min("],
                MustNotContain = ["90", "Health: 100"],
                Hint = "health = Math.Min(health + smallHeal, maxHealth); keeps the smaller of the healed health and the maximum.",
                Solution = """
                    int health = 70;
                    int maxHealth = 100;
                    int smallHeal = 20;
                    int bigHeal = 45;

                    health = Math.Min(health + smallHeal, maxHealth);
                    Console.WriteLine("Health: " + health);

                    health = Math.Min(health + bigHeal, maxHealth);
                    Console.WriteLine("Health: " + health);
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Morale stays in range",
                Prompt = "Morale runs from 0 to 100. Add the rally bonus and keep morale in range with `Math.Clamp`, and print `Morale: 100`. Then take off the ambush loss the same way, and print `Morale: 0`.",
                StarterCode = """
                    int morale = 80;
                    int rallyBonus = 35;
                    int ambushLoss = 140;
                    // Add rallyBonus, clamp morale between 0 and 100, and print it. Then the same with ambushLoss.
                    """,
                ExpectedOutput = "Morale: 100\nMorale: 0",
                MustContain = ["Math.Clamp("],
                MustNotContain = ["Morale: 100", "Morale: 0"],
                Hint = "morale = Math.Clamp(morale + rallyBonus, 0, 100); The arguments are the value, then the lowest and the highest it may be.",
                Solution = """
                    int morale = 80;
                    int rallyBonus = 35;
                    int ambushLoss = 140;

                    morale = Math.Clamp(morale + rallyBonus, 0, 100);
                    Console.WriteLine("Morale: " + morale);

                    morale = Math.Clamp(morale - ambushLoss, 0, 100);
                    Console.WriteLine("Morale: " + morale);
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Round up the bags",
                Prompt = "Bags hold 5 potions, and a part-full bag still counts. In lesson 1.4.2 you rounded up with integer maths. This time, use `Math.Ceiling(potions / bagSize)` and print `Bags: 5`.",
                StarterCode = """
                    int potions = 23;
                    double bagSize = 5;
                    // Work out the bags needed with Math.Ceiling, then print them.
                    """,
                ExpectedOutput = "Bags: 5",
                MustContain = ["Math.Ceiling(potions / bagSize)"],
                MustNotContain = ["Bags: 5", "- 1"],
                Hint = "bagSize is a double, so potions / bagSize keeps its fraction: 4.6. Ceiling rounds that up.",
                Solution = """
                    int potions = 23;
                    double bagSize = 5;
                    double bags = Math.Ceiling(potions / bagSize);
                    Console.WriteLine("Bags: " + bags);
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "As the crow flies",
                Prompt = "Work out how far the shrine is from the hero in a straight line: the square root of dx² + dy². Use `Math.Sqrt` and print `Distance: 13`.",
                StarterCode = """
                    int heroX = 3;
                    int heroY = 4;
                    int shrineX = 15;
                    int shrineY = 9;
                    // Work out dx and dy, then the distance, and print it.
                    """,
                ExpectedOutput = "Distance: 13",
                MustContain = ["Math.Sqrt("],
                MustNotContain = ["13", "169"],
                Hint = "dx is shrineX - heroX, and dy is shrineY - heroY. Square each by multiplying it by itself.",
                Solution = """
                    int heroX = 3;
                    int heroY = 4;
                    int shrineX = 15;
                    int shrineY = 9;

                    int dx = shrineX - heroX;
                    int dy = shrineY - heroY;
                    double distance = Math.Sqrt(dx * dx + dy * dy);
                    Console.WriteLine("Distance: " + distance);
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "XP for level 10",
                Prompt = "Level 2 needs 165 XP, and each level after needs 10% more, so level n needs 165 × 1.1 to the power of (n − 2). Work it out for `level` with `Math.Pow`, round it with `Math.Round`, and print `Level 10 needs 354 XP`.",
                StarterCode = """
                    int levelTwoXp = 165;
                    double growth = 1.1;
                    int level = 10;
                    // Work out the XP for level, round it to a whole number, and print it.
                    """,
                ExpectedOutput = "Level 10 needs 354 XP",
                MustContain = ["Math.Pow(growth, level - 2)", "Math.Round("],
                MustNotContain = ["354"],
                Hint = "double xp = Math.Round(levelTwoXp * Math.Pow(growth, level - 2)); Then join \"Level \", level, \" needs \", xp and \" XP\".",
                Solution = """
                    int levelTwoXp = 165;
                    double growth = 1.1;
                    int level = 10;

                    double xp = Math.Round(levelTwoXp * Math.Pow(growth, level - 2));
                    Console.WriteLine("Level " + level + " needs " + xp + " XP");
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Close enough",
                Prompt = "The alchemist's scale has 0.1 kg plus 0.2 kg of herbs on one side and a 0.3 kg weight on the other. Print whether they're exactly equal with `==`, then whether they're within `Tolerance` of each other with `Math.Abs`: `Exactly equal: False` and `Close enough: True`.",
                StarterCode = """
                    const double Tolerance = 0.000001;
                    double herbs = 0.1 + 0.2;
                    double weight = 0.3;
                    // Print whether herbs == weight, then whether the difference is smaller than Tolerance.
                    """,
                ExpectedOutput = "Exactly equal: False\nClose enough: True",
                MustContain = ["Math.Abs(", "=="],
                MustNotContain = ["True", "False"],
                Hint = "Math.Abs(herbs - weight) is the size of the difference, whichever is bigger. Compare that with Tolerance.",
                Solution = """
                    const double Tolerance = 0.000001;
                    double herbs = 0.1 + 0.2;
                    double weight = 0.3;

                    Console.WriteLine("Exactly equal: " + (herbs == weight));
                    Console.WriteLine("Close enough: " + (Math.Abs(herbs - weight) < Tolerance));
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Odds of the fight",
                Prompt = "Work out a fight's numbers in four steps, then print `Hit chance: 67%`, `Damage per hit: 18`, `Hits to kill: 6` and `Expected swings: 9`. Hit chance is `BaseHitChance` plus `ChancePerLevel` for each level the hero is above the enemy (minus, when below), kept between 5 and 95. Damage per hit is the hit minus the armour, but at least 1. Hits to kill is the enemy's health divided by the damage per hit, rounded up. Expected swings is hits to kill × 100 / hit chance, rounded up.",
                StarterCode = """
                    const int BaseHitChance = 75;
                    const int ChancePerLevel = 4;

                    int heroLevel = 8;
                    int enemyLevel = 10;
                    int hit = 30;
                    int enemyArmour = 12;
                    int enemyHealth = 100;

                    // 1. Hit chance, kept between 5 and 95.
                    // 2. Damage per hit, at least 1. Store it in a double, so the division in step 3 keeps its fraction.
                    // 3. Hits to kill, rounded up.
                    // 4. Expected swings, rounded up.
                    """,
                ExpectedOutput = "Hit chance: 67%\nDamage per hit: 18\nHits to kill: 6\nExpected swings: 9",
                MustContain = ["Math.Clamp(", "Math.Max(", "Math.Ceiling("],
                MustNotContain = ["67", "18", "Hits to kill: 6", "Expected swings: 9"],
                Hint = "The level difference is heroLevel - enemyLevel, which is negative here, so the chance goes down. An int stored in a double variable is widened, and then enemyHealth / damagePerHit keeps its fraction for Math.Ceiling to round up.",
                Solution = """
                    const int BaseHitChance = 75;
                    const int ChancePerLevel = 4;

                    int heroLevel = 8;
                    int enemyLevel = 10;
                    int hit = 30;
                    int enemyArmour = 12;
                    int enemyHealth = 100;

                    int hitChance = Math.Clamp(BaseHitChance + (heroLevel - enemyLevel) * ChancePerLevel, 5, 95);
                    double damagePerHit = Math.Max(hit - enemyArmour, 1);
                    double hitsToKill = Math.Ceiling(enemyHealth / damagePerHit);
                    double expectedSwings = Math.Ceiling(hitsToKill * 100 / hitChance);

                    Console.WriteLine("Hit chance: " + hitChance + "%");
                    Console.WriteLine("Damage per hit: " + damagePerHit);
                    Console.WriteLine("Hits to kill: " + hitsToKill);
                    Console.WriteLine("Expected swings: " + expectedSwings);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.9.d1",
                Prompt = "Should print `Bonus: 16`. The compiler says **CS0266: Cannot implicitly convert type 'double' to 'int'**.",
                BrokenCode = """
                    int rank = 4;
                    int bonus = Math.Pow(2, rank);
                    Console.WriteLine("Bonus: " + bonus);
                    """,
                ExpectedOutput = "Bonus: 16",
                Hint = "Math.Pow always gives back a double. Make the variable one.",
                Solution = """
                    int rank = 4;
                    double bonus = Math.Pow(2, rank);
                    Console.WriteLine("Bonus: " + bonus);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.9.d2",
                Prompt = "Healing should never take the hero past full health. Should print `Health: 120`, but it prints `Health: 135`.",
                BrokenCode = """
                    int health = 95;
                    int maxHealth = 120;
                    int heal = 40;
                    health = Math.Max(health + heal, maxHealth);
                    Console.WriteLine("Health: " + health);
                    """,
                ExpectedOutput = "Health: 120",
                Hint = "Max gives the bigger of the two, so the answer can never be below maxHealth. Which method can never be above it?",
                Solution = """
                    int health = 95;
                    int maxHealth = 120;
                    int heal = 40;
                    health = Math.Min(health + heal, maxHealth);
                    Console.WriteLine("Health: " + health);
                    """,
            },
            new DebugDrill
            {
                Id = "1.4.9.d3",
                Prompt = "Should print `Best stat: 17`. The compiler says **CS1501: No overload for method 'Max' takes 3 arguments**.",
                BrokenCode = """
                    int might = 12;
                    int finesse = 17;
                    int lore = 9;
                    int best = Math.Max(might, finesse, lore);
                    Console.WriteLine("Best stat: " + best);
                    """,
                ExpectedOutput = "Best stat: 17",
                Hint = "Math.Max compares two numbers at a time. Use one call's answer as an argument to another.",
                Solution = """
                    int might = 12;
                    int finesse = 17;
                    int lore = 9;
                    int best = Math.Max(might, Math.Max(finesse, lore));
                    Console.WriteLine("Best stat: " + best);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which keeps damage from going below 1?",
                null,
                ["Math.Max(damage, 1)", "Math.Min(damage, 1)", "Math.Abs(damage)", "Math.Ceiling(damage)"],
                0,
                "Max gives the bigger of the two, so the answer is never less than 1. Min would make it never more than 1."),
            new QuizQuestion(
                "What type does `Math.Sqrt(49)` give back?",
                null,
                ["double", "int", "decimal", "The same type as its argument"],
                0,
                "Math.Sqrt only has a double version, so it always returns a double, here 7.0."),
            new QuizQuestion(
                "What does `Math.Ceiling(4.1)` give?",
                null,
                ["5", "4", "4.1", "4.5"],
                0,
                "Ceiling always rounds up, however small the fraction."),
            new QuizQuestion(
                "Why is `Math.Round(2.5)` equal to 2?",
                null,
                ["By default, halves go to the nearest even number", "Round always rounds down", "2.5 is stored as 2.4999...", "Round drops the fraction"],
                0,
                "It's banker's rounding: 2.5 goes to 2 and 3.5 goes to 4. Lesson 1.5.7 shows how to choose another rule."),
            new QuizQuestion(
                "How do you find the biggest of three numbers a, b and c?",
                null,
                ["Math.Max(a, Math.Max(b, c))", "Math.Max(a, b, c)", "Math.Max(a + b + c)", "Math.Max(a, b) + c"],
                0,
                "Math.Max takes exactly two arguments, so nest one call inside another. Three arguments is CS1501."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.9.c1", "Math.Max, Math.Min and Math.Clamp", "Max gives the bigger and Min the smaller. Max(x, 1) means at least 1; Min(x, cap) means at most cap. Clamp(value, min, max) keeps a value in a range."),
            new RecapCard("1.4.9.c2", "Floor, Ceiling, Truncate and Round", "Floor goes down, Ceiling up, Truncate toward zero, and Round to the nearest, with halves going to the even number by default."),
            new RecapCard("1.4.9.c3", "What type do Math.Pow and Math.Sqrt give back?", "double, always. Storing the answer in an int is CS0266."),
            new RecapCard("1.4.9.c4", "How do you check two doubles are equal?", "Check they're close instead: Math.Abs(a - b) < tolerance, with a tiny tolerance."),
        ],
    };
}
