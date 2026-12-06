namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.12, More ways to decide: the conditional operator, switch expressions, patterns, nested ifs, guard clauses,
/// truth tables and short-circuiting, and how to choose the clearest of them, ending with a spell resolver that puts
/// them all to work.
/// </summary>
internal static class Unit_1_12
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TheConditionalOperator(),
        SwitchExpressions(),
        Patterns(),
        DecisionsInsideDecisions(),
        GuardClausesAndEarlyReturns(),
        BooleanLogicAndTruthTables(),
        ChoosingTheClearestDecision(),
        ProjectTheSpellResolver(),
    ];

    private static LessonContent TheConditionalOperator() => new()
    {
        LessonId = "1.12.1",
        Concept = """
            Lots of if statements exist only to pick one of two values: `potion` or `potions`, double damage or normal damage, `open` or `shut`. The **conditional operator**, written `?:`, makes that choice inside an expression: `condition ? a : b` gives `a` when the condition is true, and `b` when it's false.

            Picture the line `You have 1 potion.` With an if statement and an else, choosing between "potion" and "potions" takes nine lines. The conditional operator does it in one, right where the word is needed.

            It's like asking a friend on the way out: "Is it raining? Then bring the umbrella, otherwise the sun hat." Whatever the weather, they come back with exactly one of the two.

            **Choosing a word:**

            ```
            int potions = 1;
            string word = potions == 1 ? "potion" : "potions";
            Console.WriteLine($"You have {potions} {word}.");
            ```

            ```text
            You have 1 potion.
            ```

            **Piece by piece:**

            - `potions == 1` is the condition: a question whose answer is true or false, just as in an if statement.
            - `?` comes straight after it. Read it as "if so".
            - `"potion"` is the value when the condition is true.
            - `:` separates the two values. Read it as "otherwise".
            - `"potions"` is the value when the condition is false.

            The whole of `potions == 1 ? "potion" : "potions"` is one expression. Here it works out to `"potion"`, and that's what goes into `word`. It does exactly what these nine lines do:

            ```
            string word;
            if (potions == 1)
            {
                word = "potion";
            }
            else
            {
                word = "potions";
            }
            ```

            **It goes anywhere a value can:** after `=`, in a sum, as an argument, or after the `=>` of a one-line method:

            ```
            int damage = isCritical ? baseDamage * 2 : baseDamage;
            Console.WriteLine(arrows > 0 ? "You loose an arrow." : "Your quiver is empty.");
            string Rank(int level) => level >= 10 ? "Veteran" : "Recruit";
            ```

            You'll also hear it called the **ternary operator**, because it's the only operator in C# with three parts.

            **The rules:**

            1. The condition must be a bool, as in an if statement.
            2. Only the chosen value is worked out. The other one is skipped.
            3. The two values must fit one type. An int and a double fit together as a double; an int and a string don't fit at all.
            4. It chooses a value; it doesn't run statements. To do one of two things, use if and else. To print one of two messages, choose the text with `?:` and print it once, as in the arrows line above.
            5. Give it brackets when it sits among other things, because nearly every other operator is worked out before it.
            6. Keep it short. For more than two choices, the switch expression in lesson 1.12.2 reads far better than one `?:` inside another.

            **Common mistakes:**

            - Values that don't fit one type. `var prize = isBoss ? 100 : "none";` is **CS0173**: Type of conditional expression cannot be determined because there is no implicit conversion between 'int' and 'string'.
            - No brackets inside `$"..."`. There, a `:` starts a format specifier, as in `{price:F2}`, so `$"Torch: {isLit ? "lit" : "out"}"` is **CS8361**. Write `$"Torch: {(isLit ? "lit" : "out")}"`.
            - No brackets after `+`. In `"The door is " + isOpen ? "open" : "shut"`, the `+` goes first, so the condition becomes the text `"The door is " + isOpen`: **CS0029**: Cannot implicitly convert type 'string' to 'bool'. Write `"The door is " + (isOpen ? "open" : "shut")`.
            """,
        UnderTheHood = """
            When C# reaches a `?:`, it works out the condition first, and then only the side that was chosen. The other side is never worked out at all. So `party > 0 ? gold / party : 0` is safe: when party is 0, `gold / party` never runs, and nothing is divided by zero.

            The type of the whole expression is settled by the compiler, from both sides together, before the program runs. That's why `isBoss ? 100 : 12.5` is always a double, even when isBoss is true and the answer is 100: it comes out as the double 100, which prints as `100`. It's also why an int and a string can't be mixed. Whichever way the condition goes, the compiler has to know in advance what type of value it will get.

            A `?:`, and an if statement with an else that sets a variable, turn into the same steps, so neither is faster. Choose the one that reads better: `?:` for a short choice between two values, if and else for anything more.
            """,
        Words =
        [
            new GlossaryWord("ternary operator", "Another name for the conditional operator, ?:, which is the only C# operator with three parts."),
        ],
        Examples =
        [
            new WorkedExample(
                "One potion, three potions",
                """
                int potions = 1;
                string word = potions == 1 ? "potion" : "potions";
                Console.WriteLine($"You have {potions} {word}.");

                potions = 3;
                word = potions == 1 ? "potion" : "potions";
                Console.WriteLine($"You have {potions} {word}.");
                """,
                """
                This prints `You have 1 potion.` and then `You have 3 potions.`

                - On line 2, `potions == 1` is true, so the conditional operator gives `"potion"`.
                - After `potions = 3;`, the same expression asks again. This time the condition is false, so it gives `"potions"`.

                The choice is made afresh every time the line runs, from whatever potions holds at that moment.

                **Try this:** set potions to 0 before the last two lines. English says "0 potions", and so does the program.
                """),
            new WorkedExample(
                "A critical hit",
                """
                int baseDamage = 9;
                bool isCritical = true;
                int damage = isCritical ? baseDamage * 2 : baseDamage;
                Console.WriteLine($"You strike for {damage} damage.");
                Console.WriteLine($"Critical: {(isCritical ? "yes" : "no")}");
                """,
                """
                This prints `You strike for 18 damage.` and then `Critical: yes`.

                - On line 3, each value is a small calculation. isCritical is true, so only `baseDamage * 2` is worked out: 18.
                - On line 5, the conditional operator sits inside `$"..."`, so it has brackets of its own. Without them, the `:` would start a format specifier, and the compiler would report CS8361.

                **Try this:** set isCritical to false. Both lines change: 9 damage, and `Critical: no`.
                """),
            new WorkedExample(
                "A rank in one line",
                """
                Console.WriteLine($"Level 4: {Rank(4)}");
                Console.WriteLine($"Level 10: {Rank(10)}");
                Console.WriteLine($"Level 23: {Rank(23)}");

                string Rank(int level) => level >= 10 ? "Veteran" : "Recruit";
                """,
                """
                This prints `Level 4: Recruit`, `Level 10: Veteran` and `Level 23: Veteran`.

                In lesson 1.7.9, Rank needed braces, an if statement and two returns. With the conditional operator, its whole body is one expression, so it fits after `=>` on one line. Each call hands the level in, and the method hands back whichever word the condition picks.

                **Try this:** change `>= 10` to `> 10`, and predict which line changes before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 30;
                Console.WriteLine(gold >= 50 ? "You buy the sword." : "You can't afford it.");
                """,
                "What does this print?",
                ["You can't afford it.", "You buy the sword.", "False", "Nothing: ?: can't go inside WriteLine"],
                0,
                "30 >= 50 is false, so the conditional operator gives the second value. Its answer is text, so WriteLine prints it."),
            new PredictQuestion(
                """
                int health = 0;
                string state = health > 0 ? "standing" : "down";
                Console.WriteLine($"The wolf is {state}.");
                """,
                "What does this print?",
                ["The wolf is down.", "The wolf is standing.", "The wolf is False.", "The wolf is ."],
                0,
                "0 > 0 is false, so state gets the value after the colon: \"down\"."),
            new PredictQuestion(
                """
                bool isBoss = true;
                double xp = isBoss ? 100 : 12.5;
                Console.WriteLine(xp);
                """,
                "What does this print?",
                ["100", "100.0", "12.5", "Error CS0173"],
                0,
                "An int and a double fit together as a double, so xp is the double 100. A double with nothing after the point prints without one."),
            new PredictQuestion(
                """
                int gold = 90;
                int party = 0;
                int share = party > 0 ? gold / party : gold;
                Console.WriteLine(share);
                """,
                "What does this print?",
                ["90", "It stops with a DivideByZeroException", "0", "Error CS0020"],
                0,
                "Only the chosen side is worked out. party > 0 is false, so gold / party never runs, and share is 90."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.1.e1",
                Tier = ExerciseTier.Core,
                Title = "One line instead of nine",
                Prompt = """
                    This program picks `arrow` or `arrows` with an if statement and an else. Replace them, and the line that declares word, with one line that uses the conditional operator. It should still print:

                    ```text
                    Quiver: 1 arrow
                    ```
                    """,
                StarterCode = """
                    int arrows = 1;
                    string word;
                    if (arrows == 1)
                    {
                        word = "arrow";
                    }
                    else
                    {
                        word = "arrows";
                    }
                    Console.WriteLine($"Quiver: {arrows} {word}");
                    """,
                ExpectedOutput = "Quiver: 1 arrow",
                MustContain = ["?"],
                MustNotContain = ["else"],
                Hint = "Declare word and give it its value in one go: the condition, then ?, the word for true, :, and the word for false.",
                Solution = """
                    int arrows = 1;
                    string word = arrows == 1 ? "arrow" : "arrows";
                    Console.WriteLine($"Quiver: {arrows} {word}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e2",
                Tier = ExerciseTier.Core,
                Title = "The inn's lantern",
                Prompt = """
                    Write a program with `bool isNight = true;` that prints the line below. Choose the word, `lit` at night and `unlit` by day, with the conditional operator, right inside the `$"..."`:

                    ```text
                    The lantern is lit.
                    ```
                    """,
                ExpectedOutput = "The lantern is lit.",
                MustContain = ["?", "$\""],
                MustNotContain = ["is lit"],
                Hint = "Inside $\"...\", the whole conditional operator goes in brackets: {(condition ? a : b)}.",
                Solution = """
                    bool isNight = true;
                    Console.WriteLine($"The lantern is {(isNight ? "lit" : "unlit")}.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Double damage",
                Prompt = """
                    Write a program with `int baseDamage = 12;` and `bool isCritical = true;`. Work out the damage with the conditional operator: twice the base damage on a critical hit, and the base damage otherwise. Then print:

                    ```text
                    You hit for 24 damage.
                    ```
                    """,
                ExpectedOutput = "You hit for 24 damage.",
                MustContain = ["?"],
                MustNotContain = ["24"],
                Hint = "int damage = the condition ? the damage for a critical hit : the normal damage;",
                Solution = """
                    int baseDamage = 12;
                    bool isCritical = true;
                    int damage = isCritical ? baseDamage * 2 : baseDamage;
                    Console.WriteLine($"You hit for {damage} damage.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Coin or coins",
                Prompt = """
                    Write a program that asks how many coins the hero found, reads the number with int.Parse, and prints it with `coin` for 1 and `coins` for any other number. Choose the word with the conditional operator.

                    The check types `1`, so the output should be:

                    ```text
                    How many coins?
                    You found 1 coin.
                    ```

                    With `7`, it would print `You found 7 coins.`
                    """,
                Input = ["1"],
                ExpectedOutput = "How many coins?\nYou found 1 coin.",
                MustContain = [" ? "],
                MustNotContain = ["1 coin"],
                Hint = "After reading the number, choose the word on a line of its own: string word = coins == 1 ? ... : ...;",
                Solution = """
                    Console.WriteLine("How many coins?");
                    int coins = int.Parse(Console.ReadLine() ?? "");
                    string word = coins == 1 ? "coin" : "coins";
                    Console.WriteLine($"You found {coins} {word}.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a hunter's title",
                Prompt = """
                    Without looking back, write a one-line method `Title`, with `=>` and the conditional operator, that hands back `Wolfbane` for 100 or more wolves and `Hunter` for fewer. Call it for 40 and for 120, and print:

                    ```text
                    40 wolves: Hunter
                    120 wolves: Wolfbane
                    ```
                    """,
                ExpectedOutput = "40 wolves: Hunter\n120 wolves: Wolfbane",
                MustContain = ["=>", "?"],
                MustNotContain = ["wolves: Hunter", "wolves: Wolfbane"],
                Hint = "string Title(int wolves) => the condition ? \"Wolfbane\" : \"Hunter\"; Then call it inside $\"...\" on each line.",
                Solution = """
                    Console.WriteLine($"40 wolves: {Title(40)}");
                    Console.WriteLine($"120 wolves: {Title(120)}");

                    string Title(int wolves) => wolves >= 100 ? "Wolfbane" : "Hunter";
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Whose turn?",
                Prompt = """
                    In this duel, Ayla acts on odd turns and the wolf on even ones. Write a for loop over turns 1 to 4 that picks the name with the conditional operator and `%`, and prints:

                    ```text
                    Turn 1: Ayla acts.
                    Turn 2: the wolf acts.
                    Turn 3: Ayla acts.
                    Turn 4: the wolf acts.
                    ```
                    """,
                ExpectedOutput = "Turn 1: Ayla acts.\nTurn 2: the wolf acts.\nTurn 3: Ayla acts.\nTurn 4: the wolf acts.",
                MustContain = ["for (", "?", "%"],
                MustNotContain = ["if ("],
                Hint = "An odd turn leaves 1 over when divided by 2: turn % 2 == 1. Use that as the condition.",
                Solution = """
                    for (int turn = 1; turn <= 4; turn++)
                    {
                        string actor = turn % 2 == 1 ? "Ayla" : "the wolf";
                        Console.WriteLine($"Turn {turn}: {actor} acts.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A plural helper",
                Prompt = """
                    This program calls a method `Plural` that doesn't exist yet. Write it at the bottom, on one line: it hands back the word as it is for a count of 1, and the word with an `s` on the end for any other count. Then the program prints:

                    ```text
                    1 potion
                    3 potions
                    0 arrows
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"1 {Plural(1, "potion")}");
                    Console.WriteLine($"3 {Plural(3, "potion")}");
                    Console.WriteLine($"0 {Plural(0, "arrow")}");

                    // Write Plural here.
                    """,
                ExpectedOutput = "1 potion\n3 potions\n0 arrows",
                MustContain = ["?"],
                Hint = "It takes an int and a string, and hands back a string. The value for the false side can be word + \"s\".",
                Solution = """
                    Console.WriteLine($"1 {Plural(1, "potion")}");
                    Console.WriteLine($"3 {Plural(3, "potion")}");
                    Console.WriteLine($"0 {Plural(0, "arrow")}");

                    string Plural(int count, string word) => count == 1 ? word : word + "s";
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The status line",
                Prompt = """
                    Write a program that keeps four facts about Ayla: health 25, max health 100, 1 potion, and a torch that isn't lit. Then print her status line, choosing each word with the conditional operator:

                    - `wounded` when her health is below half her max health, and `healthy` otherwise.
                    - `potion` for one potion, and `potions` for any other number.
                    - `torch lit` or `torch out`.

                    ```text
                    Ayla: 25/100 (wounded) | 1 potion | torch out
                    ```
                    """,
                ExpectedOutput = "Ayla: 25/100 (wounded) | 1 potion | torch out",
                MustContain = ["?"],
                MustNotContain = ["if (", "(wounded)", "1 potion"],
                Hint = "Choose each word into a variable of its own, one line each, then build the status line from all of them with $\"...\".",
                Solution = """
                    int health = 25;
                    int maxHealth = 100;
                    int potions = 1;
                    bool torchLit = false;

                    string condition = health < maxHealth / 2 ? "wounded" : "healthy";
                    string potionWord = potions == 1 ? "potion" : "potions";
                    string torch = torchLit ? "torch lit" : "torch out";
                    Console.WriteLine($"Ayla: {health}/{maxHealth} ({condition}) | {potions} {potionWord} | {torch}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.1.d1",
                Prompt = """
                    This program won't run: the compiler reports **CS8361** on line 2. Inside `$"..."`, the `:` is read as the start of a format specifier. Fix it so it prints:

                    ```text
                    Torch: lit
                    ```
                    """,
                BrokenCode = """
                    bool isLit = true;
                    Console.WriteLine($"Torch: {isLit ? "lit" : "out"}");
                    """,
                ExpectedOutput = "Torch: lit",
                Hint = "Inside the braces of $\"...\", wrap the whole conditional operator in round brackets of its own.",
                Solution = """
                    bool isLit = true;
                    Console.WriteLine($"Torch: {(isLit ? "lit" : "out")}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.1.d2",
                Prompt = """
                    The compiler reports **CS0029**: Cannot implicitly convert type 'string' to 'bool'. The `+` is worked out before `?:`, so the text ends up as the condition. Fix it so it prints:

                    ```text
                    The door is shut.
                    ```
                    """,
                BrokenCode = """
                    bool isOpen = false;
                    Console.WriteLine("The door is " + isOpen ? "open." : "shut.");
                    """,
                ExpectedOutput = "The door is shut.",
                Hint = "Brackets around the whole conditional operator make it go first, so its answer is what gets joined to the text.",
                Solution = """
                    bool isOpen = false;
                    Console.WriteLine("The door is " + (isOpen ? "open." : "shut."));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does condition ? a : b give?",
                null,
                ["a when the condition is true, and b when it's false", "b when the condition is true, and a when it's false", "Both a and b, one after the other", "true or false"],
                0,
                "The value before the colon is for true, and the value after it is for false. Only one of them is worked out."),
            new QuizQuestion(
                "What is title?",
                "int level = 7;\nstring title = level >= 10 ? \"Veteran\" : \"Recruit\";",
                ["\"Recruit\"", "\"Veteran\"", "false", "7"],
                0,
                "7 >= 10 is false, so title gets the value after the colon."),
            new QuizQuestion(
                "Which line prints Torch: out when isLit is false, without an error?",
                null,
                ["Console.WriteLine($\"Torch: {(isLit ? \"lit\" : \"out\")}\");", "Console.WriteLine($\"Torch: {isLit ? \"lit\" : \"out\"}\");", "Console.WriteLine(\"Torch: \" + isLit ? \"lit\" : \"out\");", "isLit ? Console.WriteLine(\"Torch: lit\") : Console.WriteLine(\"Torch: out\");"],
                0,
                "Inside $\"...\" the conditional operator needs brackets (CS8361 without them). After +, it needs them too (CS0029). And it chooses values, so it can't choose between two calls to WriteLine."),
            new QuizQuestion(
                "Why is this an error?",
                "var prize = isBoss ? 100 : \"none\";",
                ["The two values have no type in common: an int and a string", "isBoss must be written as isBoss == true", "var can't hold a number", "The values must both be text"],
                0,
                "Both sides must fit one type, so the compiler knows what kind of value it gets. An int and a string don't, so it reports CS0173."),
            new QuizQuestion(
                "When should you use if and else instead of ?:?",
                null,
                ["When you need to run statements, not just choose a value", "Whenever the condition uses a comparison", "Whenever the values are strings", "Never: ?: can always replace them"],
                0,
                "The conditional operator chooses a value. To do things, such as print two lines or change two variables, use if and else."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.1.c1", "What does the conditional operator do?", "condition ? a : b gives a when the condition is true and b when it's false. Only the chosen value is worked out."),
            new RecapCard("1.12.1.c2", "How do you put ?: inside $\"...\"?", "In brackets: {(isLit ? \"lit\" : \"out\")}. Without them, the : starts a format specifier, and you get CS8361."),
            new RecapCard("1.12.1.c3", "Can the two values of ?: be different types?", "Only if they fit one type: an int and a double make a double. An int and a string is CS0173."),
            new RecapCard("1.12.1.c4", "?: or if and else?", "?: to choose between two values. If and else to run statements."),
        ],
    };

    private static LessonContent SwitchExpressions() => new()
    {
        LessonId = "1.12.2",
        Concept = """
            In lesson 1.4.10, a switch statement ran different code for each case. Very often, though, each case only picks a value: a name for a slot, a price for an item, a multiplier for a rarity. A **switch expression** does that directly. It matches one value against a list, and works out to the result next to the match.

            Items in Emberfall come in rarities, and each rarity multiplies an item's power: 1.0 for common, 1.35 for uncommon, 1.8 for rare and 2.4 for epic. With a switch statement, every rarity would need a case, a line setting a variable, and a break. A switch expression is a short table instead.

            It's like the price board on a smithy's wall. You find your row and read the answer across from it. There are no steps to follow, just a lookup.

            **A switch expression:**

            ```
            string rarity = "Rare";
            double multiplier = rarity switch
            {
                "Common" => 1.0,
                "Uncommon" => 1.35,
                "Rare" => 1.8,
                "Epic" => 2.4,
                _ => 1.0,
            };
            Console.WriteLine($"Multiplier: {multiplier}");
            ```

            ```text
            Multiplier: 1.8
            ```

            **Piece by piece:**

            - `rarity switch` names the value to match, then the word switch. The value comes before the word, the other way round from a switch statement.
            - The braces hold the **arms**, separated by commas. An **arm** is what to match, then `=>`, then the result. `"Rare" => 1.8` means "when rarity is "Rare", the answer is 1.8".
            - `_` is a **discard**. It matches anything, so its arm catches every value the arms above it didn't. It does the job that default does in a switch statement.
            - Everything from `rarity` to the closing brace works out to one value, which goes into `multiplier`. The `;` after the brace ends the statement, as it would after any value.
            - A comma after the last arm is allowed, and it makes adding another arm easier.

            **Compared with a switch statement.** There's no case, no break, no default, no colons, and no variable to set in every case. And because it's an expression, it goes anywhere a value can, even after the `=>` of a one-line method:

            ```
            string SlotName(int slot) => slot switch
            {
                1 => "head",
                2 => "chest",
                3 => "hands",
                _ => "unknown",
            };
            ```

            **The rules:**

            1. The arms are tried from the top, and the first one that matches gives the answer.
            2. Finish with a `_` arm, last, so that every value gets an answer.
            3. All the results must fit one type, as with `?:`. Ints and doubles mix, giving a double.
            4. Each result is one expression. When a case needs several statements, use a switch statement.
            5. Like a switch statement's cases, the arms match values written in the code, not variables.
            6. Use a switch expression to choose a value, and a switch statement to do things, such as print several lines.

            **The discard elsewhere.** `_` also stands for a value you don't need. `int.TryParse(text, out _)` only asks whether the text is a whole number, and throws the number away.

            **Common mistakes:**

            - An arm below `_`, or the same value in two arms: **CS8510**. Nothing could ever reach the second one, because an earlier arm already handles it.
            - No `_` arm: warning **CS8509**, The switch expression does not handle all possible values of its input type. The program still runs, but if a value with no arm turns up, it stops with a `SwitchExpressionException`.
            - `default =>` instead of `_ =>`: **CS8505**. Switch expressions use `_`.
            - Results that can't fit one type, such as a number in one arm and text in another. With var, that's **CS8506**: the compiler can't find a best type for the switch expression.
            - No `;` after the closing brace: **CS1002**, `; expected`.

            Lesson 1.12.3 shows arms that match more than one value, such as every number below 25.
            """,
        UnderTheHood = """
            The compiler reads all the arms at once and plans its checks from them, so it doesn't always test them strictly one by one. Whatever plan it makes, the answer is always the same as trying the arms from the top: the first match wins.

            Seeing every arm at once is also how it spots the mistakes above. It can tell when an arm can never be reached, because earlier arms already cover everything it would match (CS8510). And it can tell when some values reach no arm at all (CS8509). For those, it quietly adds one last step: stop the program with a `SwitchExpressionException`. That's the price of a missing `_`.

            A bool has only two values, so a switch expression with a `true` arm and a `false` arm covers everything, and needs no `_`. An int has more than four billion values, and a string has endless ones, so for those you'll almost always want `_`.

            The type of the answer is worked out the same way as for `?:`: from all the results together, while compiling.

            Switch expressions arrived in C# 8, in 2019. Lesson 1.7.9 promised you'd meet `=>` again: here it is, pointing to an expression, as always.
            """,
        Words =
        [
            new GlossaryWord("arm", "One line of a switch expression: what to match, then =>, then the result it gives when it matches."),
        ],
        Examples =
        [
            new WorkedExample(
                "Rarity multipliers",
                """
                string rarity = "Rare";
                double multiplier = rarity switch
                {
                    "Common" => 1.0,
                    "Uncommon" => 1.35,
                    "Rare" => 1.8,
                    "Epic" => 2.4,
                    _ => 1.0,
                };
                Console.WriteLine($"Multiplier: {multiplier}");
                """,
                """
                This prints `Multiplier: 1.8`.

                The switch expression compares rarity with each arm from the top. "Common" doesn't match, nor does "Uncommon", but "Rare" does, so the whole expression works out to 1.8, and that's stored in multiplier.

                The `_` arm is there for anything else, such as a typo. It gives 1.0, so an unknown rarity is treated as common.

                **Try this:** set rarity to `"Epic"`, then to `"Shiny"`. The second prints `Multiplier: 1`, from the `_` arm.
                """),
            new WorkedExample(
                "Slot names",
                """
                for (int number = 1; number <= 4; number++)
                {
                    Console.WriteLine($"Slot {number}: {SlotName(number)}");
                }

                string SlotName(int slot) => slot switch
                {
                    1 => "head",
                    2 => "chest",
                    3 => "hands",
                    _ => "unknown",
                };
                """,
                """
                This prints four lines: `Slot 1: head`, `Slot 2: chest`, `Slot 3: hands` and `Slot 4: unknown`.

                SlotName's whole body is one switch expression, so it fits after `=>`. Each call hands a number in, the arms find its name, and that name comes back to the loop to be printed. 4 has no arm of its own, so `_` answers it.

                **Try this:** add an arm for 4, `"feet"`, above the `_` arm, and change the loop to go up to 5.
                """),
            new WorkedExample(
                "Which way?",
                """
                char key = 'e';
                string direction = key switch
                {
                    'n' => "north",
                    's' => "south",
                    'e' => "east",
                    'w' => "west",
                    _ => "nowhere",
                };
                Console.WriteLine($"You head {direction}.");
                """,
                """
                This prints `You head east.`

                The value being matched is a char, so each arm matches a char, in single quotes. The results are strings, so direction is a string. The value being matched and the results don't have to be the same type: the arms turn one into the other.

                **Try this:** set key to `'x'`, and see the `_` arm answer.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 2;
                string title = level switch
                {
                    1 => "Novice",
                    2 => "Apprentice",
                    3 => "Adept",
                    _ => "Master",
                };
                Console.WriteLine(title);
                """,
                "What does this print?",
                ["Apprentice", "Novice", "Master", "2"],
                0,
                "The arms are tried from the top, and the 2 arm is the first to match, so the answer is \"Apprentice\"."),
            new PredictQuestion(
                """
                string rarity = "Legendary";
                double multiplier = rarity switch
                {
                    "Common" => 1.0,
                    "Rare" => 1.8,
                    _ => 1.0,
                };
                Console.WriteLine(multiplier);
                """,
                "What does this print?",
                ["1", "1.8", "1.0", "Legendary"],
                0,
                "No arm matches \"Legendary\", so the _ arm answers 1.0. A double with nothing after the point prints as 1."),
            new PredictQuestion(
                """
                int slot = 5;
                string name = slot switch
                {
                    1 => "head",
                    2 => "chest",
                };
                Console.WriteLine(name);
                """,
                "What happens?",
                ["It compiles with warning CS8509, then stops with a SwitchExpressionException", "It prints nothing", "It prints head", "It won't compile: CS8509 is an error"],
                0,
                "Without a _ arm, the compiler warns that some values have no arm. The program still runs, and when 5 turns up, nothing matches, so it stops."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The epic arm",
                Prompt = """
                    This program prints `Multiplier: 1`, because there's no arm for an epic item. Add one, above the `_` arm, so an epic item has a multiplier of 2.4 and the program prints:

                    ```text
                    Multiplier: 2.4
                    ```
                    """,
                StarterCode = """
                    string rarity = "Epic";
                    double multiplier = rarity switch
                    {
                        "Common" => 1.0,
                        "Uncommon" => 1.35,
                        "Rare" => 1.8,
                        _ => 1.0,
                    };
                    Console.WriteLine($"Multiplier: {multiplier}");
                    """,
                ExpectedOutput = "Multiplier: 2.4",
                MustContain = ["\"Epic\" =>"],
                MustNotContain = ["Multiplier: 2.4"],
                Hint = "An arm is the value to match, =>, the result, and a comma. It must go above the _ arm, or it could never be reached.",
                Solution = """
                    string rarity = "Epic";
                    double multiplier = rarity switch
                    {
                        "Common" => 1.0,
                        "Uncommon" => 1.35,
                        "Rare" => 1.8,
                        "Epic" => 2.4,
                        _ => 1.0,
                    };
                    Console.WriteLine($"Multiplier: {multiplier}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The weather",
                Prompt = """
                    Write a program with `int weather = 2;` and a switch expression that turns the number into words: 1 is `clear skies`, 2 is `rain`, 3 is `fog`, and anything else is `strange lights`. Print:

                    ```text
                    Today: rain
                    ```
                    """,
                ExpectedOutput = "Today: rain",
                MustContain = ["switch", "_ =>"],
                MustNotContain = ["Today: rain", "case"],
                Hint = "string forecast = weather switch { ... }; with one arm per line, a comma after each, and _ last. Then print forecast.",
                Solution = """
                    int weather = 2;
                    string forecast = weather switch
                    {
                        1 => "clear skies",
                        2 => "rain",
                        3 => "fog",
                        _ => "strange lights",
                    };
                    Console.WriteLine($"Today: {forecast}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e3",
                Tier = ExerciseTier.Core,
                Title = "The general store",
                Prompt = """
                    Write a program with `string item = "rope";` and a switch expression that gives each item's price in gold: torch 2, rope 5, lantern 12, and 0 for anything else. Print:

                    ```text
                    A rope costs 5 gold.
                    ```
                    """,
                ExpectedOutput = "A rope costs 5 gold.",
                MustContain = ["switch", "=>"],
                MustNotContain = ["5 gold", "case"],
                Hint = "The value you match is a string, so each arm matches text in double quotes. The results are whole numbers, so price is an int.",
                Solution = """
                    string item = "rope";
                    int price = item switch
                    {
                        "torch" => 2,
                        "rope" => 5,
                        "lantern" => 12,
                        _ => 0,
                    };
                    Console.WriteLine($"A {item} costs {price} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Which way?",
                Prompt = """
                    Write a program that asks which way to go, and turns the letter the player types into a direction with a switch expression: `n`, `s`, `e` and `w` for north, south, east and west, and `in circles` for anything else.

                    The check types `e`, so the output should be:

                    ```text
                    Which way? (n, s, e or w)
                    You head east.
                    ```

                    If the player typed `x`, it would print `You head in circles.`
                    """,
                Input = ["e"],
                ExpectedOutput = "Which way? (n, s, e or w)\nYou head east.",
                MustContain = ["switch", "_ =>"],
                Hint = "Read the answer with Console.ReadLine() ?? \"\". It's a string, so the arms match \"n\", \"s\" and so on, in double quotes.",
                Solution = """
                    Console.WriteLine("Which way? (n, s, e or w)");
                    string way = Console.ReadLine() ?? "";
                    string direction = way switch
                    {
                        "n" => "north",
                        "s" => "south",
                        "e" => "east",
                        "w" => "west",
                        _ => "in circles",
                    };
                    Console.WriteLine($"You head {direction}.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: slot names",
                Prompt = """
                    Without looking back, write a method `SlotName` whose body is a switch expression after `=>`. It turns a slot number into a name: 1 `head`, 2 `chest`, 3 `legs`, 4 `feet`, and `none` for anything else. Then use a for loop to print slots 1 to 5:

                    ```text
                    Slot 1: head
                    Slot 2: chest
                    Slot 3: legs
                    Slot 4: feet
                    Slot 5: none
                    ```
                    """,
                ExpectedOutput = "Slot 1: head\nSlot 2: chest\nSlot 3: legs\nSlot 4: feet\nSlot 5: none",
                MustContain = ["=>", "switch", "for ("],
                MustNotContain = ["Slot 1: head"],
                Hint = "string SlotName(int slot) => slot switch { ... }; goes at the bottom. Call the loop's counter something like number, so it's easy to tell apart from the method's slot.",
                Solution = """
                    for (int number = 1; number <= 5; number++)
                    {
                        Console.WriteLine($"Slot {number}: {SlotName(number)}");
                    }

                    string SlotName(int slot) => slot switch
                    {
                        1 => "head",
                        2 => "chest",
                        3 => "legs",
                        4 => "feet",
                        _ => "none",
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Selling the loot",
                Prompt = """
                    The merchant pays 20 gold for a common item, and a percentage of that for rarer ones: Common 100, Uncommon 135, Rare 180, Epic 240, and 100 for anything else. Start from this bag:

                    ```
                    string[] bag = ["Common", "Rare", "Common", "Uncommon"];
                    ```

                    Use a foreach loop with a switch expression for the percentage. Work out each price as `20 * percent / 100`, print it, and add it to a total. Then print the total:

                    ```text
                    Common: 20 gold
                    Rare: 36 gold
                    Common: 20 gold
                    Uncommon: 27 gold
                    Total: 103 gold
                    ```
                    """,
                ExpectedOutput = "Common: 20 gold\nRare: 36 gold\nCommon: 20 gold\nUncommon: 27 gold\nTotal: 103 gold",
                MustContain = ["switch", "foreach"],
                MustNotContain = ["36", "103"],
                Hint = "Inside the loop: int percent = rarity switch { ... }; then the price, then total += price;. Declare total before the loop, starting at 0.",
                Solution = """
                    string[] bag = ["Common", "Rare", "Common", "Uncommon"];
                    int total = 0;
                    foreach (string rarity in bag)
                    {
                        int percent = rarity switch
                        {
                            "Common" => 100,
                            "Uncommon" => 135,
                            "Rare" => 180,
                            "Epic" => 240,
                            _ => 100,
                        };
                        int price = 20 * percent / 100;
                        total += price;
                        Console.WriteLine($"{rarity}: {price} gold");
                    }
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "True or false",
                Prompt = """
                    This program stops with a `SwitchExpressionException`, because isNight is false and nothing matches false. Add a `false` arm that gives `Good morning`. Don't add a `_` arm: a bool is only ever true or false, so with both arms nothing is left over. It should print:

                    ```text
                    Good morning, traveller.
                    ```
                    """,
                StarterCode = """
                    bool isNight = false;
                    string greeting = isNight switch
                    {
                        true => "Good evening",
                    };
                    Console.WriteLine($"{greeting}, traveller.");
                    """,
                ExpectedOutput = "Good morning, traveller.",
                MustContain = ["false =>"],
                MustNotContain = ["_ =>"],
                Hint = "An arm can match the value false, just as it matches a number: false => \"Good morning\",",
                Solution = """
                    bool isNight = false;
                    string greeting = isNight switch
                    {
                        true => "Good evening",
                        false => "Good morning",
                    };
                    Console.WriteLine($"{greeting}, traveller.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The tavern menu",
                Prompt = """
                    Write the tavern's menu. Print the three dishes, ask what the player will have, and read the choice. Then use two switch expressions: one for the dish's name and one for its price. For a choice that isn't on the menu, the name is empty text, `""`, and the price is 0; then print `The cook shrugs.` instead of the order.

                    The check types `2`, so the output should be:

                    ```text
                    1. Bread and cheese (1 gold)
                    2. Mushroom stew (3 gold)
                    3. Roast boar (8 gold)
                    What will you have?
                    You order the mushroom stew for 3 gold.
                    ```
                    """,
                Input = ["2"],
                ExpectedOutput = "1. Bread and cheese (1 gold)\n2. Mushroom stew (3 gold)\n3. Roast boar (8 gold)\nWhat will you have?\nYou order the mushroom stew for 3 gold.",
                MustContain = ["switch"],
                MustNotContain = ["order the mushroom stew"],
                Hint = "The choice is text, so the arms match \"1\", \"2\" and \"3\". After both switch expressions, an if statement checks whether the name is \"\".",
                Solution = """
                    Console.WriteLine("1. Bread and cheese (1 gold)");
                    Console.WriteLine("2. Mushroom stew (3 gold)");
                    Console.WriteLine("3. Roast boar (8 gold)");
                    Console.WriteLine("What will you have?");
                    string choice = Console.ReadLine() ?? "";

                    string dish = choice switch
                    {
                        "1" => "bread and cheese",
                        "2" => "mushroom stew",
                        "3" => "roast boar",
                        _ => "",
                    };
                    int price = choice switch
                    {
                        "1" => 1,
                        "2" => 3,
                        "3" => 8,
                        _ => 0,
                    };

                    if (dish == "")
                    {
                        Console.WriteLine("The cook shrugs.");
                    }
                    else
                    {
                        Console.WriteLine($"You order the {dish} for {price} gold.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.2.d1",
                Prompt = """
                    This program won't run: the compiler reports **CS8505** on the last arm. Switch expressions don't use default. Fix it so it prints:

                    ```text
                    Weight: 0.8
                    ```
                    """,
                BrokenCode = """
                    string slot = "hands";
                    double weight = slot switch
                    {
                        "weapon" => 1.6,
                        "chest" => 1.2,
                        "head" => 1.0,
                        default => 0.8,
                    };
                    Console.WriteLine($"Weight: {weight}");
                    """,
                ExpectedOutput = "Weight: 0.8",
                Hint = "In a switch expression, the arm that matches anything else starts with the discard.",
                Solution = """
                    string slot = "hands";
                    double weight = slot switch
                    {
                        "weapon" => 1.6,
                        "chest" => 1.2,
                        "head" => 1.0,
                        _ => 0.8,
                    };
                    Console.WriteLine($"Weight: {weight}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.2.d2",
                Prompt = """
                    The compiler reports **CS8510** on three arms: nothing can ever reach them. Fix the switch expression so it prints:

                    ```text
                    Title: Adept
                    ```
                    """,
                BrokenCode = """
                    int level = 3;
                    string title = level switch
                    {
                        _ => "Master",
                        1 => "Novice",
                        2 => "Apprentice",
                        3 => "Adept",
                    };
                    Console.WriteLine($"Title: {title}");
                    """,
                ExpectedOutput = "Title: Adept",
                Hint = "Arms are tried from the top, and _ matches everything. Where must it go so the others get a chance?",
                Solution = """
                    int level = 3;
                    string title = level switch
                    {
                        1 => "Novice",
                        2 => "Apprentice",
                        3 => "Adept",
                        _ => "Master",
                    };
                    Console.WriteLine($"Title: {title}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.2.d3",
                Prompt = """
                    This program compiles with warning **CS8509**, then stops with a `SwitchExpressionException`, because nothing matches 4. Give it an arm for every other value that answers `none`, so it prints:

                    ```text
                    Slot 4: none
                    ```
                    """,
                BrokenCode = """
                    int slot = 4;
                    string name = slot switch
                    {
                        1 => "head",
                        2 => "chest",
                        3 => "hands",
                    };
                    Console.WriteLine($"Slot {slot}: {name}");
                    """,
                ExpectedOutput = "Slot 4: none",
                Hint = "The discard matches anything. Its arm goes last.",
                Solution = """
                    int slot = 4;
                    string name = slot switch
                    {
                        1 => "head",
                        2 => "chest",
                        3 => "hands",
                        _ => "none",
                    };
                    Console.WriteLine($"Slot {slot}: {name}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a switch expression do?",
                null,
                ["Picks a value by matching one value against a list of arms", "Runs a block of statements for each case", "Repeats its arms until one matches", "Turns any value into a string"],
                0,
                "Each arm is what to match, =>, and a result. The whole switch expression works out to the result of the first arm that matches."),
            new QuizQuestion(
                "What does _ match in a switch expression?",
                null,
                ["Any value at all", "Only empty text", "Only 0", "Nothing: it leaves a gap"],
                0,
                "_ is a discard: it matches anything, so its arm catches every value the arms above it didn't."),
            new QuizQuestion(
                "Why must the _ arm come last?",
                null,
                ["Arms are tried from the top, so nothing below _ could ever be reached: CS8510", "C# tries the arms from the bottom up", "So the program runs faster", "It doesn't have to: it can go anywhere"],
                0,
                "_ matches everything, so any arm under it is unreachable, and the compiler won't allow that."),
            new QuizQuestion(
                "Each menu choice prints three lines and changes the gold. Which fits best?",
                null,
                ["A switch statement, because each case does several things", "A switch expression, because it's shorter", "A switch expression with a _ arm", "A conditional operator for each line"],
                0,
                "A switch expression chooses one value. To run several statements for each case, use a switch statement."),
            new QuizQuestion(
                "What does this give?",
                "char key = 'q';\nstring action = key switch\n{\n    'w' => \"walk\",\n    'r' => \"run\",\n    _ => \"wait\",\n};",
                ["\"wait\"", "\"walk\"", "\"q\"", "Error CS8509"],
                0,
                "Neither 'w' nor 'r' matches 'q', so the _ arm gives the answer. With a _ arm, every value is handled, so there's no warning."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.2.c1", "What is a switch expression?", "An expression that picks a value by matching one value against a list of arms, each written as what to match => the result."),
            new RecapCard("1.12.2.c2", "What does _ do in a switch expression?", "It's a discard: it matches anything. Its arm goes last and answers every value the others didn't."),
            new RecapCard("1.12.2.c3", "What happens if no arm matches?", "The compiler warns with CS8509. If it happens while the program runs, the program stops with a SwitchExpressionException."),
            new RecapCard("1.12.2.c4", "Switch expression or switch statement?", "A switch expression to choose a value. A switch statement to do things, such as print several lines."),
        ],
    };

    private static LessonContent Patterns() => new()
    {
        LessonId = "1.12.3",
        Concept = """
            So far, every arm of a switch expression has matched one exact value: `2`, `"Rare"`, `'n'`. But plenty of questions in a game are about ranges. Is the hero badly hurt, with under 25 health? Is the roll from 1 to 6? Did the player type y, or yes? A **pattern** is a shape a value is tested against, such as `< 25`, `"y" or "yes"`, or `not 0`. The part of an arm before `=>` is a pattern, and a single value is the simplest pattern there is.

            Think of a gatekeeper given a description instead of a list of names: "anyone of level 10 or more", "anyone but the baker". He doesn't need to know every name. He checks each traveller against the description.

            **Health in bands:**

            ```
            int health = 18;
            string state = health switch
            {
                <= 0 => "fallen",
                < 25 => "badly hurt",
                < 75 => "wounded",
                _ => "healthy",
            };
            Console.WriteLine($"Ayla is {state}.");
            ```

            ```text
            Ayla is badly hurt.
            ```

            **Piece by piece:**

            - `<= 0` is a pattern that matches any value of 0 or less. Any of `<`, `<=`, `>` and `>=`, followed by a value, makes a pattern like it.
            - The arms are tried from the top. 18 isn't 0 or less, but it is less than 25, so state is `"badly hurt"`.
            - The `< 75` arm doesn't need to say "and 25 or more". Anything below 25 has already been caught by the arm above it.

            **Joining patterns.** Three words combine patterns into bigger ones:

            - `and`: both must match. `>= 1 and <= 6` matches 1 to 6.
            - `or`: either may match. `"y" or "yes"` matches both answers.
            - `not`: the opposite. `not 0` matches everything except 0.

            **The is operator.** `is` tests a value against a pattern and gives true or false, so it can go anywhere a condition can:

            ```
            int roll = 4;
            if (roll is >= 1 and <= 6)
            {
                Console.WriteLine("A fair roll.");
            }
            ```

            The value is written once, and the condition reads like English: "if roll is 1 or more and 6 or less". In the same way, `answer is "y" or "yes"` and `key is not 'q'` are conditions, and `roll is 4` means the same as `roll == 4`.

            **Patterns in a switch statement.** A case can hold a pattern too, such as `case "n" or "north":` or `case >= 90:`.

            **The rules:**

            1. Patterns hold values written in the code, or constants made with const (lesson 1.10.9). An ordinary variable isn't allowed: compare with it the usual way instead, as in `health < limit`.
            2. Inside a pattern, use the words `and`, `or` and `not`. To join whole conditions, use `&&`, `||` and `!`, as before.
            3. `not` is worked out first, then `and`, then `or`. Add brackets to say what you mean: `key is not ('q' or 'x')`.
            4. In a switch expression, put the narrowest arms first. An arm that the arms above it already cover can never be reached.

            **Common mistakes:**

            - `&&` inside a pattern. `level is >= 10 && <= 19` is **CS1525**: Invalid expression term '<='. Write `level is >= 10 and <= 19`.
            - An ordinary variable inside a pattern. It doesn't compile, because the compiler expects a constant value there.
            - `not` without brackets. `key is not 'q' or 'x'` means `(not 'q') or 'x'`, which is true for every key except q.
            - Arms in the wrong order. With `< 75` above `< 25`, nothing can ever reach the `< 25` arm: **CS8510**.
            """,
        UnderTheHood = """
            `roll is >= 1 and <= 6` turns into the same two comparisons you'd write by hand, `roll >= 1 && roll <= 6`, except that roll is only read once. A pattern is a neater way to ask the question, not a slower one.

            Why only values written in the code? The compiler plans the checks for a whole switch while it compiles, before any variable has a value. Knowing every value in every pattern lets it check your arms for you. It can see that `< 25` below `< 75` can never match. And it can prove that arms like `< 0`, `0` and `> 0` leave out no int at all, so a switch expression with just those three arms needs no `_`.

            The words `and`, `or` and `not` only have this meaning inside a pattern: after `is`, before an arm's `=>`, or after case. Everywhere else, conditions are joined with `&&`, `||` and `!`, as they always have been.

            These patterns arrived in C# 9, in 2020. Patterns can do a lot more, such as look inside objects and lists, and unit 2.15 shows them all.
            """,
        Examples =
        [
            new WorkedExample(
                "Health in bands",
                """
                int[] healths = [0, 18, 60, 90];
                foreach (int health in healths)
                {
                    string state = health switch
                    {
                        <= 0 => "fallen",
                        < 25 => "badly hurt",
                        < 75 => "wounded",
                        _ => "healthy",
                    };
                    Console.WriteLine($"{health}: {state}");
                }
                """,
                """
                This prints `0: fallen`, `18: badly hurt`, `60: wounded` and `90: healthy`.

                Each time round the loop, the switch expression tries its arms from the top. 0 matches `<= 0` straight away. 60 isn't 0 or less, and isn't below 25, but it is below 75. 90 matches none of the three patterns, so `_` answers it.

                **Try this:** add 40 to the array, then add the arm `< 50 => "hurt",` between the 25 and 75 arms. Only 40 changes: every other health is caught by the same arm as before.
                """),
            new WorkedExample(
                "Asking with is",
                """
                int roll = 4;
                if (roll is >= 1 and <= 6)
                {
                    Console.WriteLine("A fair roll.");
                }

                string answer = "yes";
                if (answer is "y" or "yes")
                {
                    Console.WriteLine("You rest by the fire.");
                }

                char key = 'm';
                if (key is not ('q' or 'x'))
                {
                    Console.WriteLine("The game goes on.");
                }
                """,
                """
                This prints all three lines: `A fair roll.`, `You rest by the fire.` and `The game goes on.`

                - `roll is >= 1 and <= 6` is true when roll matches both halves: 4 does.
                - `answer is "y" or "yes"` is true when answer matches either: "yes" does.
                - `key is not ('q' or 'x')` is true when key is neither. The brackets make `or` go first, then `not` turns its answer round.

                **Try this:** set roll to 9, answer to `"no"` and key to `'x'`. Now nothing is printed.
                """),
            new WorkedExample(
                "Zones by level",
                """
                Console.WriteLine($"Level 5: {Zone(5)}");
                Console.WriteLine($"Level 15: {Zone(15)}");
                Console.WriteLine($"Level 25: {Zone(25)}");
                Console.WriteLine($"Level 0: {Zone(0)}");

                string Zone(int level) => level switch
                {
                    >= 1 and <= 9 => "Greenvale",
                    >= 10 and <= 19 => "the Ashen Hills",
                    >= 20 => "the Frostreach",
                    _ => "nowhere",
                };
                """,
                """
                This prints `Level 5: Greenvale`, `Level 15: the Ashen Hills`, `Level 25: the Frostreach` and `Level 0: nowhere`.

                Each arm describes a whole band of levels with `and`. Danger grows with distance from home, so the zones get harder as the levels rise. Level 0 is in no band, so `_` answers it.

                **Try this:** add the arm `>= 30 => "the Sunken Isles",` just above the `>= 20` arm, and call Zone(35). Then move it below the `>= 20` arm. The compiler reports CS8510, because `>= 20` already catches every level it would.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int roll = 7;
                Console.WriteLine(roll is >= 1 and <= 6);
                """,
                "What does this print?",
                ["False", "True", "7", "Error: is needs =="],
                0,
                "7 is 1 or more, but it isn't 6 or less, and and needs both halves to match. So the answer is false, printed as False."),
            new PredictQuestion(
                """
                int gold = 10;
                string purse = gold switch
                {
                    0 => "empty",
                    < 10 => "light",
                    < 50 => "heavy",
                    _ => "bursting",
                };
                Console.WriteLine(purse);
                """,
                "What does this print?",
                ["heavy", "light", "empty", "bursting"],
                0,
                "10 isn't 0, and it isn't less than 10. It is less than 50, so the third arm answers."),
            new PredictQuestion(
                """
                char key = 'x';
                Console.WriteLine(key is not ('q' or 'x'));
                """,
                "What does this print?",
                ["False", "True", "x", "Error CS1525"],
                0,
                "The brackets go first: 'x' matches ('q' or 'x'). Then not turns that round, so the answer is False."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.3.e1",
                Tier = ExerciseTier.Core,
                Title = "One more band",
                Prompt = """
                    This program prints `Ayla is wounded.` Add an arm in the right place, so a health below 25 gives `badly hurt`, and it prints:

                    ```text
                    Ayla is badly hurt.
                    ```
                    """,
                StarterCode = """
                    int health = 18;
                    string state = health switch
                    {
                        <= 0 => "fallen",
                        < 75 => "wounded",
                        _ => "healthy",
                    };
                    Console.WriteLine($"Ayla is {state}.");
                    """,
                ExpectedOutput = "Ayla is badly hurt.",
                MustContain = ["< 25"],
                Hint = "Arms are tried from the top, so the narrower band must come before the wider one: below 25 before below 75.",
                Solution = """
                    int health = 18;
                    string state = health switch
                    {
                        <= 0 => "fallen",
                        < 25 => "badly hurt",
                        < 75 => "wounded",
                        _ => "healthy",
                    };
                    Console.WriteLine($"Ayla is {state}.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A fair roll",
                Prompt = """
                    Write a program with `int roll = 4;` that prints `A fair roll.` when roll is from 1 to 6, and `Loaded dice!` otherwise. Use `is` and `and`, not `&&`:

                    ```text
                    A fair roll.
                    ```
                    """,
                ExpectedOutput = "A fair roll.",
                MustContain = [" is ", " and "],
                MustNotContain = ["&&"],
                Hint = "if (roll is >= 1 and <= 6), with an else for the loaded dice.",
                Solution = """
                    int roll = 4;
                    if (roll is >= 1 and <= 6)
                    {
                        Console.WriteLine("A fair roll.");
                    }
                    else
                    {
                        Console.WriteLine("Loaded dice!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Rest at the inn?",
                Prompt = """
                    Write a program that asks `Rest at the inn? (y/n)`. If the player types `y` or `yes`, print `You sleep until dawn.`, and otherwise print `You head back out.` Use `is` and `or`.

                    The check types `yes`, so the output should be:

                    ```text
                    Rest at the inn? (y/n)
                    You sleep until dawn.
                    ```
                    """,
                Input = ["yes"],
                ExpectedOutput = "Rest at the inn? (y/n)\nYou sleep until dawn.",
                MustContain = [" is ", " or "],
                MustNotContain = ["||"],
                Hint = "Read the answer into a string, then test it with answer is \"y\" or \"yes\".",
                Solution = """
                    Console.WriteLine("Rest at the inn? (y/n)");
                    string answer = Console.ReadLine() ?? "";
                    if (answer is "y" or "yes")
                    {
                        Console.WriteLine("You sleep until dawn.");
                    }
                    else
                    {
                        Console.WriteLine("You head back out.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The purse",
                Prompt = """
                    Write a program with `int gold = 37;` and a switch expression with patterns that describes the purse: 0 is `empty`, below 10 is `light`, below 100 is `heavy`, and anything else is `bursting`. Print:

                    ```text
                    Your purse is heavy.
                    ```
                    """,
                ExpectedOutput = "Your purse is heavy.",
                MustContain = ["switch", "< 10", "< 100"],
                MustNotContain = ["purse is heavy"],
                Hint = "One arm for 0, then < 10, then < 100, then _. The first that matches wins, so that order works.",
                Solution = """
                    int gold = 37;
                    string purse = gold switch
                    {
                        0 => "empty",
                        < 10 => "light",
                        < 100 => "heavy",
                        _ => "bursting",
                    };
                    Console.WriteLine($"Your purse is {purse}.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the wolf's mood",
                Prompt = """
                    Without looking back, write a method `Mood` whose body is a switch expression with patterns. From the wolf's health, it gives: 0 or less `lies still`, below 10 `limps away`, below 30 `growls`, and anything else `circles you`. Call it for 0, 8, 25 and 40, and print:

                    ```text
                    The wolf lies still.
                    The wolf limps away.
                    The wolf growls.
                    The wolf circles you.
                    ```
                    """,
                ExpectedOutput = "The wolf lies still.\nThe wolf limps away.\nThe wolf growls.\nThe wolf circles you.",
                MustContain = ["switch", "<"],
                MustNotContain = ["wolf lies still", "wolf growls"],
                Hint = "string Mood(int health) => health switch { ... }; with the arms in order from the lowest health up.",
                Solution = """
                    Console.WriteLine($"The wolf {Mood(0)}.");
                    Console.WriteLine($"The wolf {Mood(8)}.");
                    Console.WriteLine($"The wolf {Mood(25)}.");
                    Console.WriteLine($"The wolf {Mood(40)}.");

                    string Mood(int health) => health switch
                    {
                        <= 0 => "lies still",
                        < 10 => "limps away",
                        < 30 => "growls",
                        _ => "circles you",
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Hit or miss",
                Prompt = """
                    A d20 roll decides an attack: 1 is a `fumble`, 2 to 9 a `miss`, 10 to 19 a `hit`, and 20 a `critical`. Anything else isn't a d20 roll at all. Write a program with the rolls `[1, 7, 15, 20]` in an array, and a foreach loop that prints each roll's result, chosen with a switch expression:

                    ```text
                    1: fumble
                    7: miss
                    15: hit
                    20: critical
                    ```
                    """,
                ExpectedOutput = "1: fumble\n7: miss\n15: hit\n20: critical",
                MustContain = ["switch", "foreach"],
                MustNotContain = ["7: miss"],
                Hint = "Use and for the two middle bands, such as >= 2 and <= 9. Finish with a _ arm for anything that isn't a d20 roll.",
                Solution = """
                    int[] rolls = [1, 7, 15, 20];
                    foreach (int roll in rolls)
                    {
                        string result = roll switch
                        {
                            1 => "fumble",
                            >= 2 and <= 9 => "miss",
                            >= 10 and <= 19 => "hit",
                            20 => "critical",
                            _ => "not a d20 roll",
                        };
                        Console.WriteLine($"{roll}: {result}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Long and short",
                Prompt = """
                    Players type whole words as often as letters. Change each arm so it matches both, with `or`: `"n" or "north"`, and so on. way is `"south"`, so it should print:

                    ```text
                    You head south.
                    ```
                    """,
                StarterCode = """
                    string way = "south";
                    string direction = way switch
                    {
                        "n" => "north",
                        "s" => "south",
                        "e" => "east",
                        "w" => "west",
                        _ => "nowhere",
                    };
                    Console.WriteLine($"You head {direction}.");
                    """,
                ExpectedOutput = "You head south.",
                MustContain = [" or "],
                Hint = "The part before => is a pattern, so it can be two values joined with or.",
                Solution = """
                    string way = "south";
                    string direction = way switch
                    {
                        "n" or "north" => "north",
                        "s" or "south" => "south",
                        "e" or "east" => "east",
                        "w" or "west" => "west",
                        _ => "nowhere",
                    };
                    Console.WriteLine($"You head {direction}.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Commands, long and short",
                Prompt = """
                    This switch statement only understands one-letter commands. Let each case take the whole word too, with a pattern: `q` or `quit`, and `i` or `inventory`. command is `"quit"`, so it should print:

                    ```text
                    Farewell, traveller.
                    ```
                    """,
                StarterCode = """
                    string command = "quit";
                    switch (command)
                    {
                        case "q":
                            Console.WriteLine("Farewell, traveller.");
                            break;
                        case "i":
                            Console.WriteLine("Your bag holds a rope and a torch.");
                            break;
                        default:
                            Console.WriteLine("Unknown command.");
                            break;
                    }
                    """,
                ExpectedOutput = "Farewell, traveller.",
                MustContain = [" or "],
                Hint = "A case can hold a pattern: case \"q\" or \"quit\":",
                Solution = """
                    string command = "quit";
                    switch (command)
                    {
                        case "q" or "quit":
                            Console.WriteLine("Farewell, traveller.");
                            break;
                        case "i" or "inventory":
                            Console.WriteLine("Your bag holds a rope and a torch.");
                            break;
                        default:
                            Console.WriteLine("Unknown command.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The gate guard",
                Prompt = """
                    Write the gate guard of the Ashen Hills. Ask `What level are you?`, and read the answer with int.TryParse. If it isn't a whole number, print `That isn't a number.` Otherwise, choose the guard's reply with a switch expression and patterns:

                    - below 1 or above 60: `There's no such level.`
                    - 1 to 9: `Too green. Go back to Greenvale.`
                    - 10 to 19: `Welcome to the Ashen Hills.`
                    - 20 to 60: `The Frostreach needs you more than we do.`

                    The check types `14`, so the output should be:

                    ```text
                    What level are you?
                    Welcome to the Ashen Hills.
                    ```
                    """,
                Input = ["14"],
                ExpectedOutput = "What level are you?\nWelcome to the Ashen Hills.",
                MustContain = ["switch", " or "],
                MustNotContain = ["(\"Welcome"],
                Hint = "Put the impossible levels first, with < 1 or > 60. After that arm, every level left is from 1 to 60, so the next arms can be <= 9, <= 19 and _.",
                Solution = """
                    Console.WriteLine("What level are you?");
                    string typed = Console.ReadLine() ?? "";
                    if (int.TryParse(typed, out int level))
                    {
                        string reply = level switch
                        {
                            < 1 or > 60 => "There's no such level.",
                            <= 9 => "Too green. Go back to Greenvale.",
                            <= 19 => "Welcome to the Ashen Hills.",
                            _ => "The Frostreach needs you more than we do.",
                        };
                        Console.WriteLine(reply);
                    }
                    else
                    {
                        Console.WriteLine("That isn't a number.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.3.d1",
                Prompt = """
                    This program won't run: the compiler reports **CS1525**: Invalid expression term '<='. Inside a pattern, and is a word, not `&&`. Fix it so it prints:

                    ```text
                    Welcome to the Ashen Hills.
                    ```
                    """,
                BrokenCode = """
                    int level = 14;
                    if (level is >= 10 && <= 19)
                    {
                        Console.WriteLine("Welcome to the Ashen Hills.");
                    }
                    """,
                ExpectedOutput = "Welcome to the Ashen Hills.",
                Hint = "&& joins two whole conditions, and <= 19 on its own isn't one. Patterns join with and.",
                Solution = """
                    int level = 14;
                    if (level is >= 10 and <= 19)
                    {
                        Console.WriteLine("Welcome to the Ashen Hills.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.3.d2",
                Prompt = """
                    The compiler reports **CS8510** on the `< 25` arm: nothing can ever reach it. Put the arms in the right order, so it prints:

                    ```text
                    Ayla is badly hurt.
                    ```
                    """,
                BrokenCode = """
                    int health = 18;
                    string state = health switch
                    {
                        <= 0 => "fallen",
                        < 75 => "wounded",
                        < 25 => "badly hurt",
                        _ => "healthy",
                    };
                    Console.WriteLine($"Ayla is {state}.");
                    """,
                ExpectedOutput = "Ayla is badly hurt.",
                Hint = "Every health below 25 is also below 75. Which arm has to come first, so the narrower band gets its chance?",
                Solution = """
                    int health = 18;
                    string state = health switch
                    {
                        <= 0 => "fallen",
                        < 25 => "badly hurt",
                        < 75 => "wounded",
                        _ => "healthy",
                    };
                    Console.WriteLine($"Ayla is {state}.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.3.d3",
                Prompt = """
                    The game should go on for any key except q and x. But when the key is x, this prints `The game goes on.` anyway, because `not` is worked out before `or`. Fix the pattern, so it prints:

                    ```text
                    You leave the game.
                    ```
                    """,
                BrokenCode = """
                    char key = 'x';
                    if (key is not 'q' or 'x')
                    {
                        Console.WriteLine("The game goes on.");
                    }
                    else
                    {
                        Console.WriteLine("You leave the game.");
                    }
                    """,
                ExpectedOutput = "You leave the game.",
                Hint = "Without brackets, this means (not 'q') or 'x'. Brackets can make or go first, so not turns round the whole of it.",
                Solution = """
                    char key = 'x';
                    if (key is not ('q' or 'x'))
                    {
                        Console.WriteLine("The game goes on.");
                    }
                    else
                    {
                        Console.WriteLine("You leave the game.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a pattern?",
                null,
                ["A shape a value is tested against, such as < 25, or \"y\" or \"yes\"", "A loop that repeats in a fixed way", "A variable that holds a condition", "A list of values in square brackets"],
                0,
                "A pattern describes the values that match it. A single value is the simplest pattern; < 25 and \"y\" or \"yes\" match more than one."),
            new QuizQuestion(
                "What is fair?",
                "int roll = 6;\nbool fair = roll is >= 1 and <= 6;",
                ["true", "false", "6", "It's an error: is needs =="],
                0,
                "6 is 1 or more, and 6 or less, so both halves of the and pattern match."),
            new QuizQuestion(
                "Inside a pattern, which joins two patterns so both must match?",
                null,
                ["and", "&&", "&", "both"],
                0,
                "Patterns are joined with the words and, or and not. && joins whole conditions."),
            new QuizQuestion(
                "What does key is not 'q' or 'x' mean?",
                null,
                ["(not 'q') or 'x': true for every key except q", "Neither q nor x", "Only q or x", "It's an error"],
                0,
                "not is worked out before or. To mean neither, write key is not ('q' or 'x')."),
            new QuizQuestion(
                "Why can't a pattern hold an ordinary variable, as in health is < limit?",
                null,
                ["The compiler checks patterns while it compiles, before any variable has a value", "Variables can't be compared with <", "is only works with strings", "Because limit starts with a small letter"],
                0,
                "Patterns hold values written in the code, or constants. Then the compiler can check the arms' order and gaps. To compare with a variable, use health < limit."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.3.c1", "What is a pattern?", "A shape a value is tested against, such as < 25, \"y\" or \"yes\", or not 0."),
            new RecapCard("1.12.3.c2", "What does roll is >= 1 and <= 6 do?", "It tests roll against the pattern, and gives true when roll is from 1 to 6."),
            new RecapCard("1.12.3.c3", "and, or, not, or &&, ||, !?", "and, or and not join patterns. &&, || and ! join whole conditions."),
            new RecapCard("1.12.3.c4", "In a pattern, which goes first: not, and, or or?", "not, then and, then or. Use brackets when you mean something else, as in not ('q' or 'x')."),
        ],
    };

    private static LessonContent DecisionsInsideDecisions() => new()
    {
        LessonId = "1.12.4",
        Concept = """
            An if statement's block can hold any statements at all, including another if statement. An if statement inside another if statement's block is a **nested if**. Its question is only asked when the outer if statement's answer leads into that block.

            Think of a locked chest. If it's locked, the next question matters: do you have the key? With it, the chest opens; without it, it stays shut. If the chest isn't locked, nobody needs to ask about keys at all.

            It's like a shopkeeper who asks "Anything to drink?", and only if you say yes asks "Hot or cold?"

            **A nested if:**

            ```
            bool isLocked = true;
            bool hasKey = false;

            if (isLocked)
            {
                if (hasKey)
                {
                    Console.WriteLine("You turn the key. The chest opens.");
                }
                else
                {
                    Console.WriteLine("The chest is locked tight.");
                }
            }
            else
            {
                Console.WriteLine("The lid swings open.");
            }
            ```

            ```text
            The chest is locked tight.
            ```

            **Piece by piece:**

            - The outer if statement asks the first question: is the chest locked?
            - Its block holds a whole if statement of its own, with its own else. That inner if only runs when the chest is locked.
            - The outer else belongs to the outer if. It runs when the chest isn't locked, and then hasKey is never looked at.
            - Each level is indented four spaces more than the one around it, so you can see at a glance which block each line is in.

            **Count the paths.** This program has three ways through it: locked with the key, locked without it, and not locked. Each prints something different. When you test a nested if, try values that take every path, not just the one you expect.

            **Which if does an else belong to?** The one whose block it comes straight after. With braces round every block, as this course always writes them, that's easy to see. A closing brace in the wrong place can hand an else to a different if, and the compiler won't complain, because both are allowed.

            **Nest, or join with &&?** When neither if has an else, two nested ifs ask the same thing as one if with `&&`. These do exactly the same:

            ```
            if (isLocked)
            {
                if (hasKey)
                {
                    Console.WriteLine("You turn the key.");
                }
            }

            if (isLocked && hasKey)
            {
                Console.WriteLine("You turn the key.");
            }
            ```

            Join them with `&&` when all you care about is that both are true. Nest them when the inner question has its own else, or when the outer block has other work to do as well.

            **Keep it shallow.** Two levels read easily. At three or four, it's hard to tell which else answers which question, and the paths multiply. The next lesson shows a way to flatten deep nesting.

            **The rules:**

            1. Indent each block four spaces more than the line it belongs to.
            2. Put braces round every block, so each else belongs to the if you mean.
            3. Test every path through the code.

            **Common mistakes:**

            - A missing brace, easy to lose among so many: **CS1513**: } expected. It's often reported at the very end of the file, far from the gap.
            - A variable given a value on some paths but not all, then used after the if statements: **CS0165**: Use of unassigned local variable.
            - An else attached to the wrong if, after a brace in the wrong place. It compiles, so only testing every path catches it.
            """,
        UnderTheHood = """
            To the compiler, an if statement is just a statement, and a block can hold any statements, so there's no limit to how deep nesting can go. The braces are what it reads; the indentation is only for people.

            When the compiler checks that a variable has a value before it's used (CS0165), it follows every path, at every level. An inner if without an else adds a hidden path: the one where its condition was false and its block was skipped. If a variable only gets its value inside that block, there's a way through where it never gets one.

            Every if with an else splits a path in two. An if and else inside each block of another if and else makes four paths, and one more level makes eight. That's why deep nesting is hard to test, and why programmers keep it shallow.
            """,
        Examples =
        [
            new WorkedExample(
                "The locked chest",
                """
                bool isLocked = true;
                bool hasKey = false;

                if (isLocked)
                {
                    if (hasKey)
                    {
                        Console.WriteLine("You turn the key. The chest opens.");
                    }
                    else
                    {
                        Console.WriteLine("The chest is locked tight.");
                    }
                }
                else
                {
                    Console.WriteLine("The lid swings open.");
                }
                """,
                """
                This prints `The chest is locked tight.`

                isLocked is true, so the outer block runs, and the inner if asks about the key. hasKey is false, so the inner else runs. The outer else is skipped, because the outer condition was true.

                **Try this:** take all three paths. Set hasKey to true and run it; then set isLocked to false and run it again. Notice that once the chest is unlocked, hasKey makes no difference.
                """),
            new WorkedExample(
                "A shopkeeper who checks twice",
                """
                int gold = 30;
                int price = 25;
                bool bagFull = true;

                if (gold >= price)
                {
                    if (bagFull)
                    {
                        Console.WriteLine("You can afford it, but your bag is full.");
                    }
                    else
                    {
                        Console.WriteLine("You buy the lantern.");
                    }
                }
                else
                {
                    Console.WriteLine($"You need {price - gold} more gold.");
                }
                """,
                """
                This prints `You can afford it, but your bag is full.`

                The first question is the money. Only when that's settled does the bag matter, so the bag question sits inside the money question's block. Each question has its own else, with its own answer.

                **Try this:** set gold to 20. The outer else runs and prints `You need 5 more gold.`, and the bag is never checked.
                """),
            new WorkedExample(
                "Wolves in the clearing",
                """
                int[] wolves = [12, 0, 4];
                for (int i = 0; i < wolves.Length; i++)
                {
                    if (wolves[i] > 0)
                    {
                        if (wolves[i] < 5)
                        {
                            Console.WriteLine($"Wolf {i + 1} limps away.");
                        }
                        else
                        {
                            Console.WriteLine($"Wolf {i + 1} snarls.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Wolf {i + 1} lies still.");
                    }
                }
                """,
                """
                This prints `Wolf 1 snarls.`, `Wolf 2 lies still.` and `Wolf 3 limps away.`

                The nested if sits inside a loop, so the questions are asked afresh for every wolf. A wolf with no health left never gets the second question, because a fallen wolf neither limps nor snarls.

                **Try this:** add a fourth wolf with 5 health to the array. Predict its line before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                bool isNight = true;
                bool hasTorch = true;
                if (isNight)
                {
                    if (hasTorch)
                    {
                        Console.WriteLine("Your torch lights the way.");
                    }
                    else
                    {
                        Console.WriteLine("You stumble in the dark.");
                    }
                }
                else
                {
                    Console.WriteLine("The sun is up.");
                }
                """,
                "What does this print?",
                ["Your torch lights the way.", "You stumble in the dark.", "The sun is up.", "Your torch lights the way. and then The sun is up."],
                0,
                "isNight is true, so the outer block runs. hasTorch is true too, so the inner if prints the torch line. The outer else is skipped."),
            new PredictQuestion(
                """
                bool isNight = false;
                bool hasTorch = false;
                if (isNight)
                {
                    if (hasTorch)
                    {
                        Console.WriteLine("Your torch lights the way.");
                    }
                    else
                    {
                        Console.WriteLine("You stumble in the dark.");
                    }
                }
                else
                {
                    Console.WriteLine("The sun is up.");
                }
                """,
                "What does this print?",
                ["The sun is up.", "You stumble in the dark.", "Nothing", "You stumble in the dark. and then The sun is up."],
                0,
                "isNight is false, so the whole outer block is skipped, inner if and all. The torch is never checked: the outer else prints instead."),
            new PredictQuestion(
                """
                if (isNight)
                {
                    if (hasTorch)
                    {
                        Console.WriteLine("Torchlight.");
                    }
                    else
                    {
                        Console.WriteLine("Darkness.");
                    }
                }
                else
                {
                    if (isRaining)
                    {
                        Console.WriteLine("Rain.");
                    }
                    else
                    {
                        Console.WriteLine("Sunshine.");
                    }
                }
                """,
                "Depending on the three bools, how many different lines could this print?",
                ["4", "3", "8", "2"],
                0,
                "The outer if splits the paths in two, and each half splits in two again: four paths, one line each. hasTorch only matters at night, and isRaining only by day, so it isn't 8."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The missing else",
                Prompt = """
                    The chest is locked and the hero has no key, but this program prints nothing. Give the inner if an else that prints `The chest is locked tight.`, so the program prints:

                    ```text
                    The chest is locked tight.
                    ```
                    """,
                StarterCode = """
                    bool isLocked = true;
                    bool hasKey = false;

                    if (isLocked)
                    {
                        if (hasKey)
                        {
                            Console.WriteLine("You turn the key. The chest opens.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("The lid swings open.");
                    }
                    """,
                ExpectedOutput = "The chest is locked tight.",
                Hint = "The new else goes straight after the inner if's closing brace, still inside the outer block.",
                Solution = """
                    bool isLocked = true;
                    bool hasKey = false;

                    if (isLocked)
                    {
                        if (hasKey)
                        {
                            Console.WriteLine("You turn the key. The chest opens.");
                        }
                        else
                        {
                            Console.WriteLine("The chest is locked tight.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("The lid swings open.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Torch in the dark",
                Prompt = """
                    Write a program with `bool isNight = true;` and `bool hasTorch = false;`. If it's night, a nested if checks the torch: with one, print `Your torch lights the way.`, and without, `You stumble in the dark.` If it isn't night, print `The sun is up.`

                    ```text
                    You stumble in the dark.
                    ```
                    """,
                ExpectedOutput = "You stumble in the dark.",
                MustContain = ["else"],
                MustNotContain = ["&&"],
                Hint = "The outer if asks about the night. Inside its block, a second if and else ask about the torch. The outer else is for the day.",
                Solution = """
                    bool isNight = true;
                    bool hasTorch = false;

                    if (isNight)
                    {
                        if (hasTorch)
                        {
                            Console.WriteLine("Your torch lights the way.");
                        }
                        else
                        {
                            Console.WriteLine("You stumble in the dark.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("The sun is up.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The lantern seller",
                Prompt = """
                    Write a program with `int gold = 40;`, `int price = 25;` and `bool bagFull = false;`. If the hero can afford the lantern, a nested if checks her bag: print `Your bag is full.` or `You buy the lantern.` If she can't afford it, print how much more gold she needs, such as `You need 5 more gold.`

                    ```text
                    You buy the lantern.
                    ```
                    """,
                ExpectedOutput = "You buy the lantern.",
                MustContain = ["else"],
                MustNotContain = ["&&"],
                Hint = "The money is the outer question: gold >= price. The bag is the inner one, with its own else.",
                Solution = """
                    int gold = 40;
                    int price = 25;
                    bool bagFull = false;

                    if (gold >= price)
                    {
                        if (bagFull)
                        {
                            Console.WriteLine("Your bag is full.");
                        }
                        else
                        {
                            Console.WriteLine("You buy the lantern.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"You need {price - gold} more gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The bridge troll",
                Prompt = """
                    The bridge troll asks two questions, but the second only if the first answer is yes. Write a program that asks `Do you have a toll coin? (y/n)`. If the answer is `y`, ask `Will you pay it? (y/n)`: if that's `y` too, print `The troll steps aside.`, and otherwise `The troll blocks the bridge.` If the first answer isn't `y`, print `No coin, no crossing.`

                    The check types `y` and then `n`, so the output should be:

                    ```text
                    Do you have a toll coin? (y/n)
                    Will you pay it? (y/n)
                    The troll blocks the bridge.
                    ```
                    """,
                Input = ["y", "n"],
                ExpectedOutput = "Do you have a toll coin? (y/n)\nWill you pay it? (y/n)\nThe troll blocks the bridge.",
                MustContain = ["else"],
                Hint = "The second question, and the ReadLine for its answer, both go inside the first if's block. That's what keeps it from being asked when there's no coin.",
                Solution = """
                    Console.WriteLine("Do you have a toll coin? (y/n)");
                    string hasCoin = Console.ReadLine() ?? "";
                    if (hasCoin == "y")
                    {
                        Console.WriteLine("Will you pay it? (y/n)");
                        string willPay = Console.ReadLine() ?? "";
                        if (willPay == "y")
                        {
                            Console.WriteLine("The troll steps aside.");
                        }
                        else
                        {
                            Console.WriteLine("The troll blocks the bridge.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No coin, no crossing.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the locked chest",
                Prompt = """
                    Without looking back, write the locked chest, with `bool isLocked = true;` and `bool hasKey = true;`. A locked chest opens with the key (`You turn the key. The chest opens.`) and stays shut without it (`The chest is locked tight.`). A chest that isn't locked prints `The lid swings open.`

                    ```text
                    You turn the key. The chest opens.
                    ```
                    """,
                ExpectedOutput = "You turn the key. The chest opens.",
                MustContain = ["else"],
                MustNotContain = ["&&"],
                Hint = "Two questions, the second only asked when the first is true: an if and else inside the outer if's block, and an else for the outer if.",
                Solution = """
                    bool isLocked = true;
                    bool hasKey = true;

                    if (isLocked)
                    {
                        if (hasKey)
                        {
                            Console.WriteLine("You turn the key. The chest opens.");
                        }
                        else
                        {
                            Console.WriteLine("The chest is locked tight.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("The lid swings open.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Four doors",
                Prompt = """
                    A corridor has four doors, `bool[] locked = [false, true, true, false];`, and the hero carries one key, `int keys = 1;`. Write a for loop that walks past each door. For a locked door, a nested if checks for a key: with one, use it up (`keys--`) and print that the door is unlocked; with none, print that a key is needed. An unlocked door just opens. Number the doors from 1:

                    ```text
                    Door 1: open.
                    Door 2: you unlock it.
                    Door 3: locked. You need a key.
                    Door 4: open.
                    ```
                    """,
                ExpectedOutput = "Door 1: open.\nDoor 2: you unlock it.\nDoor 3: locked. You need a key.\nDoor 4: open.",
                MustContain = ["for (", "keys--"],
                MustNotContain = ["Door 2: you", "Door 3: locked"],
                Hint = "The outer if asks locked[i]. Inside it, the inner if asks keys > 0. The door's number is i + 1.",
                Solution = """
                    bool[] locked = [false, true, true, false];
                    int keys = 1;
                    for (int i = 0; i < locked.Length; i++)
                    {
                        int door = i + 1;
                        if (locked[i])
                        {
                            if (keys > 0)
                            {
                                keys--;
                                Console.WriteLine($"Door {door}: you unlock it.");
                            }
                            else
                            {
                                Console.WriteLine($"Door {door}: locked. You need a key.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Door {door}: open.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Join them with &&",
                Prompt = """
                    Neither of these if statements has an else, so they ask the same as one if with `&&`. Rewrite them as a single if statement. It should still print:

                    ```text
                    The guard waves you through.
                    ```
                    """,
                StarterCode = """
                    int level = 12;
                    bool hasPass = true;
                    if (level >= 10)
                    {
                        if (hasPass)
                        {
                            Console.WriteLine("The guard waves you through.");
                        }
                    }
                    """,
                ExpectedOutput = "The guard waves you through.",
                MustContain = ["&&"],
                Hint = "Put both conditions into one if, joined by &&, and keep just the one block with the WriteLine.",
                Solution = """
                    int level = 12;
                    bool hasPass = true;
                    if (level >= 10 && hasPass)
                    {
                        Console.WriteLine("The guard waves you through.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The healer's hut",
                Prompt = """
                    A healer mends wounded heroes for 5 gold. Write a program that asks for the hero's health, out of 100, and then her gold. Keep the fee in a constant.

                    - With full health, print `You're in fine health. Off you go.`
                    - Wounded, with enough gold: take the fee, and print `The healer patches you up: 100/100.` and then the gold left.
                    - Wounded, without enough gold: print `You can't pay. The healer gives you a herb instead.`

                    The check types `40` and then `12`, so the output should be:

                    ```text
                    Health?
                    Gold?
                    The healer patches you up: 100/100.
                    Gold left: 7
                    ```
                    """,
                Input = ["40", "12"],
                ExpectedOutput = "Health?\nGold?\nThe healer patches you up: 100/100.\nGold left: 7",
                MustContain = ["const", "else"],
                MustNotContain = ["Gold left: 7"],
                Hint = "The outer question is whether she's wounded: health < 100. Only then does the gold matter, so the gold question goes inside, with gold -= Fee in its first block.",
                Solution = """
                    const int Fee = 5;
                    Console.WriteLine("Health?");
                    int health = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Gold?");
                    int gold = int.Parse(Console.ReadLine() ?? "");

                    if (health < 100)
                    {
                        if (gold >= Fee)
                        {
                            gold -= Fee;
                            Console.WriteLine("The healer patches you up: 100/100.");
                            Console.WriteLine($"Gold left: {gold}");
                        }
                        else
                        {
                            Console.WriteLine("You can't pay. The healer gives you a herb instead.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("You're in fine health. Off you go.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.4.d1",
                Prompt = """
                    This program won't run: **CS0165**: Use of unassigned local variable 'reward'. One path through the nested if never gives reward a value. A quest finished late pays 5 gold: give that path its value, so it prints:

                    ```text
                    Reward: 5 gold
                    ```
                    """,
                BrokenCode = """
                    bool questDone = true;
                    bool onTime = false;
                    int reward;
                    if (questDone)
                    {
                        if (onTime)
                        {
                            reward = 20;
                        }
                    }
                    else
                    {
                        reward = 0;
                    }
                    Console.WriteLine($"Reward: {reward} gold");
                    """,
                ExpectedOutput = "Reward: 5 gold",
                Hint = "Follow the path where the quest is done but late. The inner if has no else, so on that path reward is never set.",
                Solution = """
                    bool questDone = true;
                    bool onTime = false;
                    int reward;
                    if (questDone)
                    {
                        if (onTime)
                        {
                            reward = 20;
                        }
                        else
                        {
                            reward = 5;
                        }
                    }
                    else
                    {
                        reward = 0;
                    }
                    Console.WriteLine($"Reward: {reward} gold");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.4.d2",
                Prompt = """
                    At night with no torch, this should print `You stumble in the dark.`, but it prints nothing. The else is attached to the wrong if: it answers "is it night?" instead of "is there a torch?". Move it, so the program prints:

                    ```text
                    You stumble in the dark.
                    ```
                    """,
                BrokenCode = """
                    bool isNight = true;
                    bool hasTorch = false;
                    if (isNight)
                    {
                        if (hasTorch)
                        {
                            Console.WriteLine("Your torch lights the way.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("You stumble in the dark.");
                    }
                    """,
                ExpectedOutput = "You stumble in the dark.",
                Hint = "An else belongs to the if whose block it comes straight after. It needs to follow the inner if's block, inside the outer one.",
                Solution = """
                    bool isNight = true;
                    bool hasTorch = false;
                    if (isNight)
                    {
                        if (hasTorch)
                        {
                            Console.WriteLine("Your torch lights the way.");
                        }
                        else
                        {
                            Console.WriteLine("You stumble in the dark.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a nested if?",
                null,
                ["An if statement inside another if statement's block", "An if statement with an else", "Two if statements, one after the other", "An if statement inside a loop"],
                0,
                "Nested means one inside the other. The inner if is part of the outer if's block."),
            new QuizQuestion(
                "isLocked is false. What happens to the inner if?",
                "if (isLocked)\n{\n    if (hasKey)\n    {\n        Console.WriteLine(\"Click.\");\n    }\n}",
                ["It's skipped: its condition is never even checked", "It runs, and prints Click.", "It checks hasKey, then skips the block", "It's an error: an if can't hold an if"],
                0,
                "The inner if is inside the outer block, and the outer block is skipped when isLocked is false, inner if and all."),
            new QuizQuestion(
                "Which single if does the same as these two?",
                "if (isLocked)\n{\n    if (hasKey)\n    {\n        Console.WriteLine(\"Click.\");\n    }\n}",
                ["if (isLocked && hasKey)", "if (isLocked || hasKey)", "if (isLocked == hasKey)", "if (!isLocked && hasKey)"],
                0,
                "Neither if has an else, so Click. is printed only when both are true. That's exactly what && asks."),
            new QuizQuestion(
                "Which if does an else belong to?",
                null,
                ["The one whose block it comes straight after", "Always the first if in the program", "Always the innermost if", "The if with the longest condition"],
                0,
                "An else follows the block of its own if. With braces round every block, you can see which one that is."),
            new QuizQuestion(
                "Why keep nesting shallow?",
                null,
                ["Each level adds paths, and it gets hard to see which else answers which question", "The compiler only allows two levels", "Deep nesting makes the program run slowly", "Indentation runs off the screen and causes errors"],
                0,
                "There's no limit on nesting, but every level makes the code harder to read and to test. The next lesson shows how to flatten it."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.4.c1", "What is a nested if?", "An if statement inside another if statement's block. Its question is only asked when the outer block runs."),
            new RecapCard("1.12.4.c2", "When can two nested ifs become one if with &&?", "When neither has an else and the outer block does nothing else: if (a) { if (b) { ... } } is if (a && b) { ... }."),
            new RecapCard("1.12.4.c3", "How do you test a nested if?", "Try values that take every path through it, not just the one you expect."),
        ],
    };

    private static LessonContent GuardClausesAndEarlyReturns() => new()
    {
        LessonId = "1.12.5",
        Concept = """
            Some checks aren't a choice between two ordinary paths. They're problems: not enough gold, a full bag, a number that makes no sense. Handle each problem with a nested if, and the real work ends up buried two levels deep, with each problem's message a long way from its check:

            ```
            void Buy(int gold, int price, bool bagFull)
            {
                if (gold >= price)
                {
                    if (!bagFull)
                    {
                        Console.WriteLine("You buy the lantern.");
                    }
                    else
                    {
                        Console.WriteLine("Your bag is full.");
                    }
                }
                else
                {
                    Console.WriteLine("You can't afford it.");
                }
            }
            ```

            A **guard clause** turns that inside out. It's a check at the start of a method that looks for one problem, deals with it, and leaves the method straight away. Leaving a method before its end like that is an **early return**.

            Think of the doorman at an inn. He turns away anyone without a coin, and anyone with muddy boots, right there at the door. Everyone who gets inside has passed both checks, so the innkeeper never has to ask.

            **With guard clauses:**

            ```
            Buy(40, 25, false);

            void Buy(int gold, int price, bool bagFull)
            {
                if (gold < price)
                {
                    Console.WriteLine("You can't afford it.");
                    return;
                }

                if (bagFull)
                {
                    Console.WriteLine("Your bag is full.");
                    return;
                }

                Console.WriteLine("You buy the lantern.");
            }
            ```

            ```text
            You buy the lantern.
            ```

            **Piece by piece:**

            - `if (gold < price)` asks about the problem, not the good case. Buying needs `gold >= price`, so the problem is the opposite: `gold < price`.
            - Inside, it deals with the problem, here by printing a message. Then `return;` ends the method at once, and nothing below it runs.
            - Buy is a void method, so it hands nothing back, and its return has no value: just `return;`.
            - After the guards, every problem has been ruled out, so the last line simply does the job, with no if around it.

            **Early returns with a value.** In a method with a return type, a guard hands back its answer straight away. Lesson 1.7.6 showed that a method can have more than one return; a guard clause uses that on purpose, problems first:

            ```
            int Share(int gold, int party)
            {
                if (party <= 0)
                {
                    return 0;
                }

                return gold / party;
            }
            ```

            **Flipping the condition.** A guard tests the opposite of what the work needs, so flip each comparison: the opposite of `>=` is `<`, the opposite of `>` is `<=`, and the opposite of `==` is `!=`. For a bool, put `!` in front, or take it away. Mind the edge: the opposite of `>=` is `<`, not `<=`. The next lesson shows how to flip a whole condition with `&&` or `||` in it.

            **The rules:**

            1. Test for the problem, not the good case.
            2. Deal with it right next to the check, then return.
            3. Put the guards first, in a sensible order: there's no point checking the price of something the shop doesn't sell.
            4. After the guards, write the main work with no nesting.
            5. Use guards for problems that stop the work. When both outcomes are ordinary, like day and night, use if and else.

            **Common mistakes:**

            - Forgetting the return. The problem's message prints, then the method carries on and does the work anyway. It compiles, so test the problem cases too.
            - A statement straight after a return, in the same block. It can never run, and the compiler warns: **CS0162**: Unreachable code detected.
            - A value after return in a void method: **CS0127**. A return with no value in a method with a return type: **CS0126**.
            - Flipping onto the wrong edge. `if (gold <= price)` turns away a hero with exactly enough gold, and it compiles, so test the value right on the edge.
            """,
        UnderTheHood = """
            `return` doesn't care how deep it is. Inside an if, inside a loop, or inside an if inside a loop, it ends the whole method at once and goes back to the line that called it.

            Loops have small guards of their own, from lesson 1.5.6. `continue` skips the rest of one trip round a loop when something's wrong with the current item, and `break` leaves the loop altogether. A return inside a loop leaves the loop and the method together.

            The statements at the top of your file, outside any method, are wrapped in a method by the compiler too, as lesson 1.18.3 will show. So a `return;` there ends the whole program, which can be handy right after checking what the player typed.

            Why not always nest? Nesting suits two ordinary choices. Guard clauses shine when there are several ways for something to fail: each one becomes a few flat lines at the top, in the order they're checked, instead of another level of indentation. Reading the method, you meet every way it can stop before you reach the main work, and once you're past them, you know they're all ruled out.
            """,
        Examples =
        [
            new WorkedExample(
                "The lantern shop",
                """
                Buy(10, 25, false);
                Buy(40, 25, true);
                Buy(40, 25, false);

                void Buy(int gold, int price, bool bagFull)
                {
                    if (gold < price)
                    {
                        Console.WriteLine($"You need {price - gold} more gold.");
                        return;
                    }

                    if (bagFull)
                    {
                        Console.WriteLine("Your bag is full.");
                        return;
                    }

                    Console.WriteLine($"You buy the lantern. Gold left: {gold - price}");
                }
                """,
                """
                This prints `You need 15 more gold.`, then `Your bag is full.`, then `You buy the lantern. Gold left: 15`.

                - The first call fails the first guard: 10 is less than 25. Its return ends the call there, so the bag is never checked.
                - The second call passes the money guard but fails the bag guard, and returns.
                - The third passes both guards and reaches the last line.

                Each call takes exactly one path, and every path ends in one clear message.

                **Try this:** delete the first `return;` and run it again. The first call now prints two lines, and the hero buys a lantern she can't afford.
                """),
            new WorkedExample(
                "Sharing the loot safely",
                """
                Console.WriteLine($"Each share: {Share(90, 3)}");
                Console.WriteLine($"Each share: {Share(90, 0)}");

                int Share(int gold, int party)
                {
                    if (party <= 0)
                    {
                        return 0;
                    }

                    return gold / party;
                }
                """,
                """
                This prints `Each share: 30` and then `Each share: 0`.

                Share has a return type, so its guard hands back a value: 0, straight away. With a party of 0, the division on the last line never runs, so nothing is divided by zero. With a party of 3, the guard doesn't fire, and the last line hands back 90 / 3.

                **Try this:** delete the guard and run it. The second call stops the program with a DivideByZeroException.
                """),
            new WorkedExample(
                "Casting a spell",
                """
                Cast("fireball", 12, 30);
                Cast("fireball", 12, 5);
                Cast("", 12, 30);

                void Cast(string spell, int cost, int mana)
                {
                    if (spell == "")
                    {
                        Console.WriteLine("You wave your hands. Nothing happens.");
                        return;
                    }

                    if (mana < cost)
                    {
                        Console.WriteLine($"Not enough mana for {spell}.");
                        return;
                    }

                    Console.WriteLine($"You cast {spell}! Mana left: {mana - cost}");
                }
                """,
                """
                This prints `You cast fireball! Mana left: 18`, then `Not enough mana for fireball.`, then `You wave your hands. Nothing happens.`

                The guards are in a sensible order: first, is there a spell at all? Only then is it worth asking whether there's mana for it. The main work, the last line, can trust both.

                **Try this:** add a third guard, for a cost of 0 or less, that prints `That's no spell.` and returns.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Enter(4);
                Enter(15);

                void Enter(int level)
                {
                    if (level < 10)
                    {
                        Console.WriteLine("Too green.");
                        return;
                    }

                    Console.WriteLine("Welcome.");
                }
                """,
                "What does this print?",
                ["Too green. and then Welcome.", "Too green., Welcome. and then Welcome.", "Welcome. twice", "Only Too green."],
                0,
                "Enter(4) fails the guard, prints Too green. and returns. Enter(15) passes it, and reaches the last line."),
            new PredictQuestion(
                """
                Drink(0);

                void Drink(int potions)
                {
                    if (potions == 0)
                    {
                        Console.WriteLine("No potions left.");
                    }

                    Console.WriteLine("You drink a potion.");
                }
                """,
                "What does this print?",
                ["No potions left. and then You drink a potion.", "Only No potions left.", "Only You drink a potion.", "Error CS0161"],
                0,
                "The guard has no return, so after its message the method carries on, and the last line runs too. That's the bug a missing return causes."),
            new PredictQuestion(
                """
                Buy(25);

                void Buy(int gold)
                {
                    if (gold <= 25)
                    {
                        Console.WriteLine("You can't afford it.");
                        return;
                    }

                    Console.WriteLine("You buy the sword.");
                }
                """,
                "The sword costs 25 gold, and the hero has 25. What does this print?",
                ["You can't afford it.", "You buy the sword.", "Both lines", "Nothing"],
                0,
                "<= includes 25 itself, so the guard turns her away. Buying needs gold >= 25, so the guard should be its opposite: gold < 25."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The missing return",
                Prompt = """
                    With no potions, this prints its message and then drinks one anyway. Add the early return the guard clause needs, so it prints only:

                    ```text
                    Your flask is empty.
                    ```
                    """,
                StarterCode = """
                    Drink(0);

                    void Drink(int potions)
                    {
                        if (potions == 0)
                        {
                            Console.WriteLine("Your flask is empty.");
                        }

                        Console.WriteLine("You drink a potion. You feel better.");
                    }
                    """,
                ExpectedOutput = "Your flask is empty.",
                MustContain = ["return;"],
                Hint = "After the guard's message, the method should stop. Drink is a void method, so its return has no value.",
                Solution = """
                    Drink(0);

                    void Drink(int potions)
                    {
                        if (potions == 0)
                        {
                            Console.WriteLine("Your flask is empty.");
                            return;
                        }

                        Console.WriteLine("You drink a potion. You feel better.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The bridge toll",
                Prompt = """
                    Write a method `void Cross(int gold)` with a guard clause: with less than 3 gold, print `The troll wants 3 gold.` and return early. Otherwise, print `You pay and cross the bridge.` Call it with 1, then with 10:

                    ```text
                    The troll wants 3 gold.
                    You pay and cross the bridge.
                    ```
                    """,
                ExpectedOutput = "The troll wants 3 gold.\nYou pay and cross the bridge.",
                MustContain = ["return;"],
                MustNotContain = ["else"],
                Hint = "Inside Cross: if (gold < 3) { the message; return; } and after it, the line for crossing, with no else.",
                Solution = """
                    Cross(1);
                    Cross(10);

                    void Cross(int gold)
                    {
                        if (gold < 3)
                        {
                            Console.WriteLine("The troll wants 3 gold.");
                            return;
                        }

                        Console.WriteLine("You pay and cross the bridge.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A safe share",
                Prompt = """
                    Write a method `int Share(int gold, int party)` that hands back each hero's share, `gold / party`. Give it a guard clause that hands back 0 straight away when the party is 0 or less. Print the shares of 100 gold for a party of 4 and for a party of 0:

                    ```text
                    Share: 25
                    Share: 0
                    ```
                    """,
                ExpectedOutput = "Share: 25\nShare: 0",
                MustContain = ["return 0;"],
                MustNotContain = ["else"],
                Hint = "Share has a return type, so the guard's return hands back a value: return 0;. The last line hands back the division.",
                Solution = """
                    Console.WriteLine($"Share: {Share(100, 4)}");
                    Console.WriteLine($"Share: {Share(100, 0)}");

                    int Share(int gold, int party)
                    {
                        if (party <= 0)
                        {
                            return 0;
                        }

                        return gold / party;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The training yard",
                Prompt = """
                    Write `void Train(int level, int gold)` with two guard clauses, in this order: below level 5, print `Come back at level 5.`; with less than 10 gold, print `Training costs 10 gold.` Otherwise, print `You train with the sword master.` Call it three times: `Train(3, 50);`, `Train(8, 4);` and `Train(8, 50);`

                    ```text
                    Come back at level 5.
                    Training costs 10 gold.
                    You train with the sword master.
                    ```
                    """,
                ExpectedOutput = "Come back at level 5.\nTraining costs 10 gold.\nYou train with the sword master.",
                MustContain = ["return;"],
                MustNotContain = ["else"],
                Hint = "Two guards, one after the other, each with its message and return;. The training line comes last, after both.",
                Solution = """
                    Train(3, 50);
                    Train(8, 4);
                    Train(8, 50);

                    void Train(int level, int gold)
                    {
                        if (level < 5)
                        {
                            Console.WriteLine("Come back at level 5.");
                            return;
                        }

                        if (gold < 10)
                        {
                            Console.WriteLine("Training costs 10 gold.");
                            return;
                        }

                        Console.WriteLine("You train with the sword master.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a bed for the night",
                Prompt = """
                    Without looking back, write `void Rest(int gold, bool roomFree)` with two guard clauses. With no free room, print `The inn is full.`; with less than 1 gold, print `A night costs 1 gold.` Otherwise, print `You sleep until dawn.` and the gold left after paying 1. Call it as `Rest(5, false);`, `Rest(0, true);` and `Rest(5, true);`

                    ```text
                    The inn is full.
                    A night costs 1 gold.
                    You sleep until dawn. Gold left: 4
                    ```
                    """,
                ExpectedOutput = "The inn is full.\nA night costs 1 gold.\nYou sleep until dawn. Gold left: 4",
                MustContain = ["return;"],
                MustNotContain = ["else", "Gold left: 4"],
                Hint = "The first guard tests the problem: no free room is !roomFree. The second is gold < 1. The gold left is gold - 1.",
                Solution = """
                    Rest(5, false);
                    Rest(0, true);
                    Rest(5, true);

                    void Rest(int gold, bool roomFree)
                    {
                        if (!roomFree)
                        {
                            Console.WriteLine("The inn is full.");
                            return;
                        }

                        if (gold < 1)
                        {
                            Console.WriteLine("A night costs 1 gold.");
                            return;
                        }

                        Console.WriteLine($"You sleep until dawn. Gold left: {gold - 1}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Flatten the nest",
                Prompt = """
                    This method works, but its real work is two levels deep. Rewrite Cast with guard clauses and early returns, and no else at all, so it prints the same:

                    ```text
                    The spell flares. Mana left: 18
                    Not enough mana.
                    You're silenced. You can't cast.
                    ```
                    """,
                StarterCode = """
                    Cast(30, 12, true);
                    Cast(5, 12, true);
                    Cast(30, 12, false);

                    void Cast(int mana, int cost, bool canSpeak)
                    {
                        if (canSpeak)
                        {
                            if (mana >= cost)
                            {
                                Console.WriteLine($"The spell flares. Mana left: {mana - cost}");
                            }
                            else
                            {
                                Console.WriteLine("Not enough mana.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("You're silenced. You can't cast.");
                        }
                    }
                    """,
                ExpectedOutput = "The spell flares. Mana left: 18\nNot enough mana.\nYou're silenced. You can't cast.",
                MustContain = ["return;"],
                MustNotContain = ["else"],
                Hint = "Each else holds a problem. Turn each one into a guard: flip its condition (!canSpeak, mana < cost), print its message, and return.",
                Solution = """
                    Cast(30, 12, true);
                    Cast(5, 12, true);
                    Cast(30, 12, false);

                    void Cast(int mana, int cost, bool canSpeak)
                    {
                        if (!canSpeak)
                        {
                            Console.WriteLine("You're silenced. You can't cast.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        Console.WriteLine($"The spell flares. Mana left: {mana - cost}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A healing potion",
                Prompt = """
                    Write `int Heal(int health, int maxHealth, int amount)` that hands back a hero's health after a healing potion. Give it two guard clauses: a fallen hero, with health 0 or less, can't be healed, so hand back health as it is; a hero already at full health stays at maxHealth. Otherwise, hand back health plus amount, but never more than maxHealth. Print `Heal(0, 100, 30)`, `Heal(100, 100, 30)`, `Heal(50, 100, 30)` and `Heal(85, 100, 30)`, one on each line:

                    ```text
                    0
                    100
                    80
                    100
                    ```
                    """,
                ExpectedOutput = "0\n100\n80\n100",
                MustContain = ["Math.Min"],
                MustNotContain = ["else"],
                Hint = "Each guard hands back its value at once. The last line can use Math.Min(health + amount, maxHealth) for \"never more than\".",
                Solution = """
                    Console.WriteLine(Heal(0, 100, 30));
                    Console.WriteLine(Heal(100, 100, 30));
                    Console.WriteLine(Heal(50, 100, 30));
                    Console.WriteLine(Heal(85, 100, 30));

                    int Heal(int health, int maxHealth, int amount)
                    {
                        if (health <= 0)
                        {
                            return health;
                        }

                        if (health >= maxHealth)
                        {
                            return maxHealth;
                        }

                        return Math.Min(health + amount, maxHealth);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The fletcher",
                Prompt = """
                    The fletcher sells arrows at 2 gold each, and the hero has 15 gold. Write a program that asks `How many arrows? (2 gold each)`, reads the answer, and passes it with the gold to `void Order(string typed, int gold)`. Keep the price in a constant inside Order. Order has three guard clauses, in this order:

                    - Text that isn't a whole number: `That isn't a number.`
                    - A number below 1: `You must buy at least 1 arrow.`
                    - A cost above the gold, such as for 10 arrows: `That costs 20 gold. You have 15.`

                    Otherwise, print what was bought and the gold left. Use `arrow` for 1 and `arrows` for more.

                    The check types `6`, so the output should be:

                    ```text
                    How many arrows? (2 gold each)
                    You buy 6 arrows. Gold left: 3
                    ```
                    """,
                Input = ["6"],
                ExpectedOutput = "How many arrows? (2 gold each)\nYou buy 6 arrows. Gold left: 3",
                MustContain = ["return;", "TryParse"],
                MustNotContain = ["Gold left: 3"],
                Hint = "The first guard is if (!int.TryParse(typed, out int count)). count can be used after that if, because every path that gets past it has parsed a number.",
                Solution = """
                    Console.WriteLine("How many arrows? (2 gold each)");
                    string answer = Console.ReadLine() ?? "";
                    Order(answer, 15);

                    void Order(string typed, int gold)
                    {
                        const int ArrowPrice = 2;
                        if (!int.TryParse(typed, out int count))
                        {
                            Console.WriteLine("That isn't a number.");
                            return;
                        }

                        if (count < 1)
                        {
                            Console.WriteLine("You must buy at least 1 arrow.");
                            return;
                        }

                        int cost = count * ArrowPrice;
                        if (cost > gold)
                        {
                            Console.WriteLine($"That costs {cost} gold. You have {gold}.");
                            return;
                        }

                        string word = count == 1 ? "arrow" : "arrows";
                        Console.WriteLine($"You buy {count} {word}. Gold left: {gold - cost}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.5.d1",
                Prompt = """
                    A night at the inn costs 1 gold. With exactly 1 gold, the hero should get a bed, but the innkeeper turns her away. Fix the guard's condition, so it prints:

                    ```text
                    You sleep until dawn.
                    ```
                    """,
                BrokenCode = """
                    Rest(1);

                    void Rest(int gold)
                    {
                        if (gold <= 1)
                        {
                            Console.WriteLine("A night costs 1 gold.");
                            return;
                        }

                        Console.WriteLine("You sleep until dawn.");
                    }
                    """,
                ExpectedOutput = "You sleep until dawn.",
                Hint = "Resting needs gold >= 1. The guard should be the exact opposite of that. Is 1 itself a problem?",
                Solution = """
                    Rest(1);

                    void Rest(int gold)
                    {
                        if (gold < 1)
                        {
                            Console.WriteLine("A night costs 1 gold.");
                            return;
                        }

                        Console.WriteLine("You sleep until dawn.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.5.d2",
                Prompt = """
                    This program won't run: the compiler reports **CS0127**, because Buy is a void method and its return tries to hand back a value. The guard only needs to leave the method. Fix it so it prints:

                    ```text
                    You can't afford it.
                    ```
                    """,
                BrokenCode = """
                    Buy(5, 25);

                    void Buy(int gold, int price)
                    {
                        if (gold < price)
                        {
                            Console.WriteLine("You can't afford it.");
                            return false;
                        }

                        Console.WriteLine("You buy it.");
                    }
                    """,
                ExpectedOutput = "You can't afford it.",
                Hint = "A void method hands nothing back, so its early return is just the word return and a semicolon.",
                Solution = """
                    Buy(5, 25);

                    void Buy(int gold, int price)
                    {
                        if (gold < price)
                        {
                            Console.WriteLine("You can't afford it.");
                            return;
                        }

                        Console.WriteLine("You buy it.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a guard clause?",
                null,
                ["A check at the start of a method that deals with a problem and returns early", "An if statement with an else on every path", "A comment that warns about a problem", "A loop that keeps asking until the input is right"],
                0,
                "A guard clause looks for one problem, deals with it, and leaves the method, so the rest of the method can assume all is well."),
            new QuizQuestion(
                "What does return; do in a void method?",
                null,
                ["Ends the method straight away, handing nothing back", "Ends the whole program", "Starts the method again from the top", "Hands back 0"],
                0,
                "return ends the method it's in, however deep it is. In a void method there's nothing to hand back, so it has no value."),
            new QuizQuestion(
                "Buying needs gold >= price. What's the guard clause's condition?",
                null,
                ["gold < price", "gold <= price", "gold > price", "gold != price"],
                0,
                "A guard tests the opposite of what the work needs. The opposite of >= is <. With <=, a hero with exactly enough gold would be turned away."),
            new QuizQuestion(
                "A guard clause prints its message but has no return. What happens?",
                null,
                ["The method carries on, and does the work anyway", "The compiler reports an error", "The method stops after the message", "The message isn't printed"],
                0,
                "Without return, nothing stops the method, so it runs on past the guard. It compiles, which is why the problem cases need testing too."),
            new QuizQuestion(
                "Why use guard clauses rather than nesting?",
                null,
                ["Each problem sits with its own check, and the main work isn't buried inside ifs", "They make the program run faster", "The compiler doesn't allow nesting in methods", "They let a method have no return type"],
                0,
                "Guards keep the main path flat and readable. Nesting still suits two ordinary choices, such as day and night."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.5.c1", "What is a guard clause?", "A check at the start of a method that deals with a problem and returns early, so the rest of the method can assume all is well."),
            new RecapCard("1.12.5.c2", "What is an early return?", "Leaving a method before its end with return, once there's nothing more to do: return; in a void method, or return with a value."),
            new RecapCard("1.12.5.c3", "How do you write a guard's condition?", "Flip what the work needs: gold >= price becomes gold < price. Mind the edge."),
            new RecapCard("1.12.5.c4", "What does a guard with no return do?", "Prints its message, then lets the method carry on and do the work anyway: a bug, with no error."),
        ],
    };

    private static LessonContent BooleanLogicAndTruthTables() => new()
    {
        LessonId = "1.12.6",
        Concept = """
            Every if statement, loop and guard clause in this unit hangs on a bool. A small condition is easy to check by eye. A bigger one, such as `hasKey || isRogue && !alarmRaised`, can hide a mistake, and the compiler can't help, because a wrong condition still compiles. This lesson gives you a way to be sure.

            **Truth tables.** A **truth table** lists every combination of true and false for a condition's parts, with the result for each one. Here's the one for `&&` and `||`:

            ```text
            a      b      a && b  a || b
            False  False  False   False
            False  True   False   True
            True   False  False   True
            True   True   True    True
            ```

            Two parts make four rows, and each extra part doubles them: three parts make 8 rows. That's few enough to check by hand, and once every row is right, the condition is right.

            It's like testing a lock with two levers. Rather than argue about whether it opens, you try all four positions and write down what happens.

            **A truth table from code.** Loops can write one for you. Here, the chest opens with the key, but only while the guard sleeps:

            ```
            bool[] values = [false, true];
            Console.WriteLine("hasKey guardAwake opens");
            foreach (bool hasKey in values)
            {
                foreach (bool guardAwake in values)
                {
                    bool opens = hasKey && !guardAwake;
                    Console.WriteLine($"{hasKey,-7}{guardAwake,-11}{opens}");
                }
            }
            ```

            ```text
            hasKey guardAwake opens
            False  False      False
            False  True       False
            True   False      True
            True   True       False
            ```

            - The two loops go through both values of each bool, so every combination comes up exactly once.
            - `,-7` and `,-11` pad each column, as in lesson 1.9.11, so the table lines up.
            - Only one row says True: key in hand, guard asleep. If that's what you meant, the condition is right.

            **Short-circuit.** C# works out `&&` and `||` from the left, and stops as soon as the answer is certain. When the left side of `&&` is false, the answer is false whatever the right side says, so the right side isn't worked out at all. When the left side of `||` is true, its right side is skipped in the same way. Both operators **short-circuit** like this. It's like a list of entry rules: fail the first, and nobody bothers reading you the second.

            It matters when the right side is only safe because of the left:

            ```
            int party = 0;
            int gold = 90;
            if (party > 0 && gold / party >= 10)
            {
                Console.WriteLine("Everyone gets at least 10 gold.");
            }
            ```

            When party is 0, `party > 0` is false, so `gold / party` never runs, and nothing is divided by zero. Swap the two sides, and the program stops with a DivideByZeroException. In the same way, `i < bag.Length && bag[i] == "rope"` checks that the index is in range before using it.

            **Flipping a condition.** A guard clause needs the opposite of a whole condition. Flip each part, and swap `&&` with `||`:

            - The opposite of `hasKey && !guardAwake` is `!hasKey || guardAwake`.
            - The opposite of `level >= 10 || hasPass` is `level < 10 && !hasPass`.

            These two rules are called **De Morgan's laws**. A truth table proves them: on every row, the flipped condition gives the opposite answer.

            **The rules:**

            1. List every combination: 2 parts make 4 rows, and 3 parts make 8.
            2. Put the check that makes the rest safe on the left of `&&`.
            3. To flip a condition, flip every part and swap `&&` with `||`.
            4. When you mix `&&` and `||`, add brackets to show what goes together. Without them, `&&` is worked out first.

            **Common mistakes:**

            - A condition that's always true, such as `level > 5 || level < 10`: every level is one or the other. Try a level below 5, one between, and one above 10, and none of them comes out False.
            - Flipping only half. The opposite of `a && b` isn't `!a && !b`, which is wrong whenever just one of them is true.
            - The safety check on the right of `&&`, where it comes too late. `gold / party >= 10 && party > 0` stops with a DivideByZeroException when party is 0.
            """,
        UnderTheHood = """
            True and false have an algebra of their own, called Boolean logic after George Boole, who set it out in a book in 1854. C#'s bool is named after him. A processor is built from billions of tiny switches wired up to do and, or and not, so in the end your conditions run on exactly this logic.

            Lesson 1.4.7 warned that a single `&` or `|` means something slightly different. On bools, they follow the same truth tables as `&&` and `||`, but they never short-circuit: both sides are always worked out. That's almost never what you want in a condition, which is why conditions use the doubled ones.

            Short-circuiting also means that a method called on the right of `&&` or `||` might not run at all. If that method prints something or changes a variable, it only happens some of the time. Lesson 1.7.6's advice helps here: keep the methods in your conditions to ones that only answer a question.

            A truth table checks what a condition means, not how fast it runs. `!(a && b)` and `!a || !b` always give the same answer, so pick whichever reads more clearly.
            """,
        Words =
        [
            new GlossaryWord("De Morgan's laws", "Two rules for flipping a condition: the opposite of a && b is !a || !b, and the opposite of a || b is !a && !b."),
        ],
        Examples =
        [
            new WorkedExample(
                "Printing a truth table",
                """
                bool[] values = [false, true];
                Console.WriteLine("a      b      a && b  a || b");
                foreach (bool a in values)
                {
                    foreach (bool b in values)
                    {
                        Console.WriteLine($"{a,-7}{b,-7}{a && b,-8}{a || b}");
                    }
                }
                """,
                """
                This prints the truth table for `&&` and `||`: a header, then four rows.

                The outer loop gives a each of its two values, and for each one the inner loop gives b both of its values. That's 2 × 2 = 4 trips round the inner loop, one for each row. Each row works out `a && b` and `a || b` for that combination, and the padding keeps the columns straight.

                Read down the columns: `&&` is True on one row only, and `||` is False on one row only.

                **Try this:** add a third column that shows `!a`, with its own heading.
                """),
            new WorkedExample(
                "Short-circuit keeps it safe",
                """
                int gold = 90;
                int[] partySizes = [3, 0];
                foreach (int party in partySizes)
                {
                    if (party > 0 && gold / party >= 10)
                    {
                        Console.WriteLine($"A party of {party}: at least 10 gold each.");
                    }
                    else
                    {
                        Console.WriteLine($"A party of {party}: not enough to go round.");
                    }
                }
                """,
                """
                This prints `A party of 3: at least 10 gold each.` and then `A party of 0: not enough to go round.`

                For the party of 3, both sides are worked out: 3 > 0, and 90 / 3 is 30, which is at least 10. For the party of 0, the left side is false, so `&&` short-circuits: the division is never worked out, and the else runs.

                **Try this:** swap the two sides of `&&`. The party of 3 still works, but the party of 0 stops the program with a DivideByZeroException.
                """),
            new WorkedExample(
                "Flipping a rule",
                """
                Enter(12, false);
                Enter(4, true);
                Enter(4, false);

                void Enter(int level, bool hasPass)
                {
                    // The rule to get in: level >= 10 || hasPass
                    if (level < 10 && !hasPass)
                    {
                        Console.WriteLine("The guard turns you away.");
                        return;
                    }

                    Console.WriteLine("The guard lets you in.");
                }
                """,
                """
                This prints `The guard lets you in.` twice, then `The guard turns you away.`

                The guard clause needs the opposite of the rule. Each part is flipped, `>=` to `<` and `hasPass` to `!hasPass`, and `||` becomes `&&`. Only the third hero has neither the level nor a pass, so only the third is turned away.

                **Try this:** change the guard to `level < 10 || !hasPass`, half a flip, and see the second hero, who has a pass, turned away.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                bool[] values = [false, true];
                int rows = 0;
                foreach (bool a in values)
                {
                    foreach (bool b in values)
                    {
                        foreach (bool c in values)
                        {
                            rows++;
                        }
                    }
                }
                Console.WriteLine(rows);
                """,
                "What does this print?",
                ["8", "6", "3", "4"],
                0,
                "Each loop has two values, and each is inside the other: 2 × 2 × 2 is 8. A truth table for three bools has 8 rows."),
            new PredictQuestion(
                """
                bool awake = false;
                if (awake && Shout())
                {
                    Console.WriteLine("Both true.");
                }
                Console.WriteLine("Done.");

                bool Shout()
                {
                    Console.WriteLine("Shout!");
                    return true;
                }
                """,
                "What does this print?",
                ["Done.", "Shout! and then Done.", "Shout!, Both true. and then Done.", "Both true. and then Done."],
                0,
                "awake is false, so && short-circuits: Shout is never called, and Shout! is never printed. The block is skipped, and only Done. is printed."),
            new PredictQuestion(
                """
                int level = 7;
                bool hasPass = false;
                bool turnedAway = !(level >= 10 || hasPass);
                Console.WriteLine(turnedAway);
                """,
                "What does this print?",
                ["True", "False", "7", "Error: ! can't go before brackets"],
                0,
                "level >= 10 is false and hasPass is false, so the || is false, and ! turns it to True. It's the same as level < 10 && !hasPass."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.6.e1",
                Tier = ExerciseTier.Core,
                Title = "The or table",
                Prompt = """
                    This program prints the truth table for `&&`. Change it to print the table for `||` instead:

                    ```text
                    False False False
                    False True True
                    True False True
                    True True True
                    ```
                    """,
                StarterCode = """
                    bool[] values = [false, true];
                    foreach (bool a in values)
                    {
                        foreach (bool b in values)
                        {
                            Console.WriteLine($"{a} {b} {a && b}");
                        }
                    }
                    """,
                ExpectedOutput = "False False False\nFalse True True\nTrue False True\nTrue True True",
                MustContain = ["||"],
                Hint = "The loops already make every combination. Only the operator in the last column needs to change.",
                Solution = """
                    bool[] values = [false, true];
                    foreach (bool a in values)
                    {
                        foreach (bool b in values)
                        {
                            Console.WriteLine($"{a} {b} {a || b}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The not table",
                Prompt = """
                    Write a program that prints the truth table for `!`, with a foreach loop over the array `[false, true]`:

                    ```text
                    False -> True
                    True -> False
                    ```
                    """,
                ExpectedOutput = "False -> True\nTrue -> False",
                MustContain = ["foreach", "!"],
                MustNotContain = ["False -> True"],
                Hint = "One loop is enough, because ! has only one part. Print each value, then !value, inside $\"...\".",
                Solution = """
                    bool[] values = [false, true];
                    foreach (bool a in values)
                    {
                        Console.WriteLine($"{a} -> {!a}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Can you rest?",
                Prompt = """
                    A hero can rest when she isn't in combat and isn't poisoned: `!inCombat && !poisoned`. Write a program with two nested foreach loops over `[false, true]` that prints the truth table for that condition, under a heading. Pad the first two columns to 9 characters with `,-9`:

                    ```text
                    inCombat poisoned canRest
                    False    False    True
                    False    True     False
                    True     False    False
                    True     True     False
                    ```
                    """,
                ExpectedOutput = "inCombat poisoned canRest\nFalse    False    True\nFalse    True     False\nTrue     False    False\nTrue     True     False",
                MustContain = ["foreach", "&&"],
                MustNotContain = ["False    False"],
                Hint = "Name the loop variables inCombat and poisoned. Inside the inner loop, work out bool canRest = !inCombat && !poisoned; and print the row.",
                Solution = """
                    bool[] values = [false, true];
                    Console.WriteLine("inCombat poisoned canRest");
                    foreach (bool inCombat in values)
                    {
                        foreach (bool poisoned in values)
                        {
                            bool canRest = !inCombat && !poisoned;
                            Console.WriteLine($"{inCombat,-9}{poisoned,-9}{canRest}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Check the index first",
                Prompt = """
                    Write a program with `string[] bag = ["rope", "torch"];` and `int slot = 5;`. In one if statement with `&&`, check that the slot is inside the bag and that it holds a torch. Order the two sides so short-circuit keeps the program from reading outside the array:

                    ```text
                    No torch in slot 5.
                    ```

                    If the slot held a torch, it would print `Slot 1 holds a torch.`, with its number.
                    """,
                ExpectedOutput = "No torch in slot 5.",
                MustContain = ["&&"],
                MustNotContain = ["slot 5"],
                Hint = "The check that makes bag[slot] safe is slot < bag.Length. It has to come first, on the left of &&.",
                Solution = """
                    string[] bag = ["rope", "torch"];
                    int slot = 5;
                    if (slot < bag.Length && bag[slot] == "torch")
                    {
                        Console.WriteLine($"Slot {slot} holds a torch.");
                    }
                    else
                    {
                        Console.WriteLine($"No torch in slot {slot}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: and and or",
                Prompt = """
                    Without looking back, write a program that prints the truth table for `&&` and `||` together, with two nested foreach loops. Pad the columns with `,-7`, `,-7` and `,-8`:

                    ```text
                    a      b      a && b  a || b
                    False  False  False   False
                    False  True   False   True
                    True   False  False   True
                    True   True   True    True
                    ```
                    """,
                ExpectedOutput = "a      b      a && b  a || b\nFalse  False  False   False\nFalse  True   False   True\nTrue   False  False   True\nTrue   True   True    True",
                MustContain = ["foreach", "&&", "||"],
                MustNotContain = ["False  False"],
                Hint = "The heading is one WriteLine. Each row is $\"{a,-7}{b,-7}{a && b,-8}{a || b}\", inside both loops.",
                Solution = """
                    bool[] values = [false, true];
                    Console.WriteLine("a      b      a && b  a || b");
                    foreach (bool a in values)
                    {
                        foreach (bool b in values)
                        {
                            Console.WriteLine($"{a,-7}{b,-7}{a && b,-8}{a || b}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Flip the gate's rule",
                Prompt = """
                    The gate's rule is that you may enter with `level >= 10 || hasPass`. Write `void Gate(int level, bool hasPass)` whose guard clause prints `Turned away.` and returns for everyone else. Write the guard's condition by flipping each part and swapping the operator, not with `!` in front of brackets. Otherwise, print `Welcome.` Call it as `Gate(12, false);`, `Gate(4, true);` and `Gate(4, false);`

                    ```text
                    Welcome.
                    Welcome.
                    Turned away.
                    ```
                    """,
                ExpectedOutput = "Welcome.\nWelcome.\nTurned away.",
                MustContain = ["&&", "return;"],
                MustNotContain = ["||", "!("],
                Hint = "The opposite of level >= 10 is level < 10, the opposite of hasPass is !hasPass, and || becomes &&.",
                Solution = """
                    Gate(12, false);
                    Gate(4, true);
                    Gate(4, false);

                    void Gate(int level, bool hasPass)
                    {
                        if (level < 10 && !hasPass)
                        {
                            Console.WriteLine("Turned away.");
                            return;
                        }

                        Console.WriteLine("Welcome.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The vault",
                Prompt = """
                    The vault opens for anyone with the key, or for a rogue when the alarm isn't raised: `hasKey || (isRogue && !alarm)`. Write three nested foreach loops over `[false, true]` that print its 8-row truth table under a heading. Pad the columns with `,-7`, `,-8` and `,-6`:

                    ```text
                    hasKey isRogue alarm opens
                    False  False   False False
                    False  False   True  False
                    False  True    False True
                    False  True    True  False
                    True   False   False True
                    True   False   True  True
                    True   True    False True
                    True   True    True  True
                    ```
                    """,
                ExpectedOutput = "hasKey isRogue alarm opens\nFalse  False   False False\nFalse  False   True  False\nFalse  True    False True\nFalse  True    True  False\nTrue   False   False True\nTrue   False   True  True\nTrue   True    False True\nTrue   True    True  True",
                MustContain = ["foreach", "&&", "||"],
                MustNotContain = ["False  False   False"],
                Hint = "Loop hasKey on the outside, then isRogue, then alarm on the inside, so the rows come out in this order.",
                Solution = """
                    bool[] values = [false, true];
                    Console.WriteLine("hasKey isRogue alarm opens");
                    foreach (bool hasKey in values)
                    {
                        foreach (bool isRogue in values)
                        {
                            foreach (bool alarm in values)
                            {
                                bool opens = hasKey || (isRogue && !alarm);
                                Console.WriteLine($"{hasKey,-7}{isRogue,-8}{alarm,-6}{opens}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Prove the flip",
                Prompt = """
                    Check the first of De Morgan's laws, row by row. For every combination of a and b, print a, b, `!(a && b)` and `!a || !b`, separated by spaces. Keep a bool that starts true and becomes false on any row where the last two disagree. At the end, use it to print `They always agree.`, or `They disagree somewhere.` if any row didn't match:

                    ```text
                    False False True True
                    False True True True
                    True False True True
                    True True False False
                    They always agree.
                    ```
                    """,
                ExpectedOutput = "False False True True\nFalse True True True\nTrue False True True\nTrue True False False\nThey always agree.",
                MustContain = ["foreach", "!(a && b)"],
                MustNotContain = ["(\"They always agree.\")"],
                Hint = "Before the loops: bool allAgree = true;. Inside: if (left != right) { allAgree = false; }. After the loops, choose the message with ?:.",
                Solution = """
                    bool[] values = [false, true];
                    bool allAgree = true;
                    foreach (bool a in values)
                    {
                        foreach (bool b in values)
                        {
                            bool left = !(a && b);
                            bool right = !a || !b;
                            Console.WriteLine($"{a} {b} {left} {right}");
                            if (left != right)
                            {
                                allAgree = false;
                            }
                        }
                    }
                    Console.WriteLine(allAgree ? "They always agree." : "They disagree somewhere.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.6.d1",
                Prompt = """
                    This program stops with `DivideByZeroException: Attempted to divide by zero.` when the party is empty. Reorder the condition, so short-circuit skips the division, and it prints:

                    ```text
                    Not enough to go round.
                    ```
                    """,
                BrokenCode = """
                    int gold = 90;
                    int party = 0;
                    if (gold / party >= 10 && party > 0)
                    {
                        Console.WriteLine("Everyone gets at least 10 gold.");
                    }
                    else
                    {
                        Console.WriteLine("Not enough to go round.");
                    }
                    """,
                ExpectedOutput = "Not enough to go round.",
                Hint = "&& works out its left side first. Which check makes the other one safe? That one belongs on the left.",
                Solution = """
                    int gold = 90;
                    int party = 0;
                    if (party > 0 && gold / party >= 10)
                    {
                        Console.WriteLine("Everyone gets at least 10 gold.");
                    }
                    else
                    {
                        Console.WriteLine("Not enough to go round.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.6.d2",
                Prompt = """
                    The gate lets in anyone of level 10 or more, or anyone with a pass, so the guard should only turn away a hero with neither. But a level 4 hero with a pass is turned away. The condition was only half flipped. Fix it, so it prints:

                    ```text
                    Welcome.
                    ```
                    """,
                BrokenCode = """
                    Gate(4, true);

                    void Gate(int level, bool hasPass)
                    {
                        if (level < 10 || !hasPass)
                        {
                            Console.WriteLine("Turned away.");
                            return;
                        }

                        Console.WriteLine("Welcome.");
                    }
                    """,
                ExpectedOutput = "Welcome.",
                Hint = "Each part was flipped, but the operator wasn't swapped. The opposite of level >= 10 || hasPass needs &&.",
                Solution = """
                    Gate(4, true);

                    void Gate(int level, bool hasPass)
                    {
                        if (level < 10 && !hasPass)
                        {
                            Console.WriteLine("Turned away.");
                            return;
                        }

                        Console.WriteLine("Welcome.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a truth table?",
                null,
                ["A table of every combination of true and false for a condition's parts, with the result for each", "A list of every bool variable in a program", "A table the compiler fills in to find errors", "The rows of an array of bools"],
                0,
                "It lists every combination, so you can check the condition is right in every case, not just the ones you thought of."),
            new QuizQuestion(
                "How many rows does a truth table for three bools have?",
                null,
                ["8", "3", "6", "9"],
                0,
                "Each extra part doubles the rows: 2 for one bool, 4 for two, 8 for three."),
            new QuizQuestion(
                "In a && b, when is b not worked out at all?",
                null,
                ["When a is false", "When a is true", "When b is false", "Never: both sides are always worked out"],
                0,
                "If a is false, a && b is false whatever b is, so && short-circuits and skips b."),
            new QuizQuestion(
                "What is the opposite of hasKey && !guardAwake?",
                null,
                ["!hasKey || guardAwake", "!hasKey && guardAwake", "hasKey || !guardAwake", "!hasKey && !guardAwake"],
                0,
                "Flip each part and swap && with ||: that's De Morgan's laws. The others each break at least one row of the truth table."),
            new QuizQuestion(
                "party might be 0. Which condition never divides by zero?",
                null,
                ["party > 0 && gold / party > 5", "gold / party > 5 && party > 0", "gold / party > 5 || party == 0", "gold / party > 5"],
                0,
                "With party > 0 on the left, && skips the division whenever party is 0. In the others, the division comes first and runs anyway."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.6.c1", "What is a truth table?", "A table of every combination of true and false for a condition's parts, with the result for each: 4 rows for 2 parts, 8 for 3."),
            new RecapCard("1.12.6.c2", "What does short-circuit mean?", "&& skips its right side when the left is false, and || skips its right side when the left is true, because the answer is already decided."),
            new RecapCard("1.12.6.c3", "Where does a safety check go in a && condition?", "On the left, as in party > 0 && gold / party > 5, so the risky part only runs when it's safe."),
            new RecapCard("1.12.6.c4", "How do you flip a whole condition?", "Flip every part and swap && with ||: the opposite of a && b is !a || !b."),
        ],
    };

    private static LessonContent ChoosingTheClearestDecision() => new()
    {
        LessonId = "1.12.7",
        Concept = """
            You now have a whole toolbox for decisions: if and else, else if chains, nested ifs, switch statements, the conditional operator, switch expressions, patterns with is, and guard clauses. They overlap. Most decisions could be written three or four ways, and the program would do exactly the same. So the question becomes: which way reads most clearly? Code is read far more often than it's written, and the clearest version is the one with the fewest places for a bug to hide.

            It's like a real toolbox. You could drive in a screw with the handle of a spoon, but a screwdriver does it better, and nobody watching wonders what you're up to.

            **One decision, two ways.** Both of these give a hero her title:

            ```
            string title;
            if (level >= 20)
            {
                title = "Champion";
            }
            else if (level >= 10)
            {
                title = "Veteran";
            }
            else
            {
                title = "Recruit";
            }
            ```

            ```
            string title = level switch
            {
                >= 20 => "Champion",
                >= 10 => "Veteran",
                _ => "Recruit",
            };
            ```

            They do the same, but the second says it in one place: title depends on level, and here's the table. It can't leave title without a value, and the compiler checks its arms for you.

            **Which tool for which job:**

            - Choosing one of two values: the conditional operator, as in `string word = count == 1 ? "arrow" : "arrows";`.
            - Choosing one of many values from one variable: a switch expression, with patterns for ranges.
            - Doing things, not just choosing a value: if and else, or a switch statement when one value has many cases.
            - Questions about different variables: an else if chain, or a nested if when one question only matters after another.
            - Problems that should stop the work: guard clauses at the top of the method.
            - A quick yes or no about one value: `is` with a pattern, as in `roll is >= 1 and <= 6`.

            **Name your conditions.** A long condition reads better in named pieces. Store it in a bool whose name says what it means:

            ```
            bool canRest = !inCombat && health < maxHealth;
            if (canRest)
            {
                Console.WriteLine("You make camp.");
            }
            ```

            When the same question is asked in several places, make it a method instead, as lesson 1.7.6 showed: `bool CanRest(bool inCombat, int health, int maxHealth) => !inCombat && health < maxHealth;`

            **Say it once.** Some code says the same thing twice:

            - `if (isAlive == true)` is just `if (isAlive)`, and `isAlive == false` is `!isAlive`.
            - An if and else that only set a bool to true or false can set it to the condition: `bool isHurt = health < 50;`
            - An if and else that only choose between two values can become one `?:`.
            - A `?:` inside another `?:` is hard to read: use a switch expression.
            - Nesting three deep is hard to follow: use guard clauses, or join conditions with `&&`.

            **The rules:**

            1. Choose a value with an expression: `?:` or a switch expression. Do things with statements: if and else, or a switch statement.
            2. Keep each decision short enough to read in one go.
            3. Give long conditions names.
            4. When two versions are equally clear, pick the one with less to go wrong.

            **Common mistakes:**

            - Using `?:` to run code, as in `isNight ? Console.WriteLine("Owls hoot.") : Console.WriteLine("Birds sing.");`. It doesn't compile, because WriteLine gives back no value for `?:` to choose. Choose the text instead, and print it once.
            - A gap in an else if chain, such as `level < 10` followed by `level > 10`. Level 10 matches neither, and it compiles without a word. The same gap in a switch expression gets warning **CS8509**.
            """,
        UnderTheHood = """
            Under the surface, many of these forms turn into much the same steps. A `?:` and an if with an else become the same jumps, and a switch expression makes much the same checks as the else if chain it replaces. So for the programs in this course, speed is never the reason to pick one form over another. Clarity is.

            Where the forms really differ is in what the compiler can check for you. A switch expression has to give a value for every input, so it warns about gaps (CS8509) and refuses arms that can never be reached (CS8510). A variable set by `?:` or a switch expression gets its value in one place, so it can't be left without one on some path (CS0165). An else if chain checks none of this: a gap, or a branch that can never run, compiles silently.

            Teams of programmers agree on choices like these in a written style guide, so that everyone's code reads the same, and editors suggest small tidy-ups such as dropping `== true`. Lesson 1.18.8 says more about style. The goal is always code that the next reader understands at first glance, and the next reader is very often you, a month later.
            """,
        Examples =
        [
            new WorkedExample(
                "Two ways to a title",
                """
                Console.WriteLine($"4: {TitleWithIf(4)} / {TitleWithSwitch(4)}");
                Console.WriteLine($"12: {TitleWithIf(12)} / {TitleWithSwitch(12)}");
                Console.WriteLine($"25: {TitleWithIf(25)} / {TitleWithSwitch(25)}");

                string TitleWithIf(int level)
                {
                    if (level >= 20)
                    {
                        return "Champion";
                    }
                    else if (level >= 10)
                    {
                        return "Veteran";
                    }
                    else
                    {
                        return "Recruit";
                    }
                }

                string TitleWithSwitch(int level) => level switch
                {
                    >= 20 => "Champion",
                    >= 10 => "Veteran",
                    _ => "Recruit",
                };
                """,
                """
                This prints `4: Recruit / Recruit`, `12: Veteran / Veteran` and `25: Champion / Champion`.

                The two methods always agree: they're the same decision, written two ways. TitleWithIf needs braces and three returns, and repeats `level` in every condition. TitleWithSwitch is one expression, so it fits after `=>`, and reads as a table.

                **Try this:** add a fourth title, `Legend` for level 40 and above, to both. Which one was quicker to change, and which one could you get wrong?
                """),
            new WorkedExample(
                "Naming a condition",
                """
                bool inCombat = false;
                int health = 60;
                int maxHealth = 100;

                bool canRest = !inCombat && health < maxHealth;
                Console.WriteLine(canRest ? "You make camp and rest." : "No time to rest.");
                """,
                """
                This prints `You make camp and rest.`

                The rule for resting has two parts: not in combat, and not already at full health. Giving the whole rule a name, canRest, means the line that uses it reads like English, and the rule itself sits on a line of its own where it's easy to check.

                **Try this:** set inCombat to true. Then set it back, and set health to 100. Each change on its own is enough to stop the rest.
                """),
            new WorkedExample(
                "A value, then some actions",
                """
                bool isNight = true;
                int torches = 2;

                // Choosing a value: one line.
                string sky = isNight ? "stars" : "clouds";
                Console.WriteLine($"Above you: {sky}.");

                // Doing two things: if and else.
                if (isNight)
                {
                    torches--;
                    Console.WriteLine($"You light a torch. Torches left: {torches}");
                }
                else
                {
                    Console.WriteLine("You save your torches.");
                }
                """,
                """
                This prints `Above you: stars.` and then `You light a torch. Torches left: 1`.

                Both decisions ask the same question, but they need different tools. The first only chooses a word, so `?:` fits in one line. The second does two things at night, change a variable and print a line, so it needs statements: an if and an else.

                **Try this:** set isNight to false, and check that both decisions change together.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 30;
                bool isHurt;
                if (health < 50)
                {
                    isHurt = true;
                }
                else
                {
                    isHurt = false;
                }
                Console.WriteLine(isHurt);
                """,
                "Which single line could replace the declaration of isHurt and the whole if and else?",
                ["bool isHurt = health < 50;", "bool isHurt = health < 50 ? false : true;", "bool isHurt = health >= 50;", "bool isHurt = true;"],
                0,
                "The if and else only copy the condition's answer into isHurt, so store the condition itself. The second and third options give the opposite answer, and the last is only right for this one health."),
            new PredictQuestion(
                """
                int level = 10;
                string band = level switch
                {
                    < 10 => "low",
                    > 10 => "high",
                };
                Console.WriteLine(band);
                """,
                "What happens?",
                ["Warning CS8509 when it's compiled, then a SwitchExpressionException when it runs", "It prints low", "It prints high", "It prints an empty line"],
                0,
                "No arm matches 10. The compiler sees the gap and warns. When 10 really turns up, nothing matches, so the program stops."),
            new PredictQuestion(
                """
                int level = 10;
                if (level < 10)
                {
                    Console.WriteLine("low");
                }
                else if (level > 10)
                {
                    Console.WriteLine("high");
                }
                Console.WriteLine("done");
                """,
                "What does this print?",
                ["Only done", "low, then done", "high, then done", "Warning CS8509, then done"],
                0,
                "Neither condition is true for 10, so both blocks are skipped. An else if chain isn't checked for gaps, so there's no warning: the gap just goes unnoticed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Say it once",
                Prompt = """
                    Both conditions here compare a bool with true or false, which says the same thing twice. Write them the clear way, without `== true` or `== false`. It should still print:

                    ```text
                    Ayla stands.
                    Her blood runs clean.
                    ```
                    """,
                StarterCode = """
                    bool isAlive = true;
                    bool isPoisoned = false;
                    if (isAlive == true)
                    {
                        Console.WriteLine("Ayla stands.");
                    }
                    if (isPoisoned == false)
                    {
                        Console.WriteLine("Her blood runs clean.");
                    }
                    """,
                ExpectedOutput = "Ayla stands.\nHer blood runs clean.",
                MustNotContain = ["== true", "== false"],
                Hint = "A bool already is true or false, so it can be the whole condition. For \"is false\", put ! in front of it.",
                Solution = """
                    bool isAlive = true;
                    bool isPoisoned = false;
                    if (isAlive)
                    {
                        Console.WriteLine("Ayla stands.");
                    }
                    if (!isPoisoned)
                    {
                        Console.WriteLine("Her blood runs clean.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Store the condition",
                Prompt = """
                    This if and else only copy the condition's answer into isHurt. Replace them, and the line that declares isHurt, with one line that stores the condition itself. It should still print:

                    ```text
                    Hurt: True
                    ```
                    """,
                StarterCode = """
                    int health = 30;
                    bool isHurt;
                    if (health < 50)
                    {
                        isHurt = true;
                    }
                    else
                    {
                        isHurt = false;
                    }
                    Console.WriteLine($"Hurt: {isHurt}");
                    """,
                ExpectedOutput = "Hurt: True",
                MustNotContain = ["if ("],
                Hint = "health < 50 already works out to true or false, so it can go straight after bool isHurt =.",
                Solution = """
                    int health = 30;
                    bool isHurt = health < 50;
                    Console.WriteLine($"Hurt: {isHurt}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Name the rule",
                Prompt = """
                    A hero may enter the duel when she's at least level 5, isn't injured, and has the 10 gold fee. Write a program with `int level = 7;`, `bool injured = false;` and `int gold = 12;`. Store the whole rule in a bool called `canDuel`, then use it in an if statement that prints `You step into the ring.` or `Not today.`:

                    ```text
                    You step into the ring.
                    ```
                    """,
                ExpectedOutput = "You step into the ring.",
                MustContain = ["bool canDuel =", "if (canDuel)"],
                Hint = "Three parts joined with &&: level >= 5, !injured, and gold >= 10. The if then only needs the name.",
                Solution = """
                    int level = 7;
                    bool injured = false;
                    int gold = 12;

                    bool canDuel = level >= 5 && !injured && gold >= 10;
                    if (canDuel)
                    {
                        Console.WriteLine("You step into the ring.");
                    }
                    else
                    {
                        Console.WriteLine("Not today.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e4",
                Tier = ExerciseTier.Core,
                Title = "The right tool for damage",
                Prompt = """
                    Each weapon does a set amount of damage: dagger 4, sword 7, axe 9, and 1 for anything else, such as fists. Turning one value into one of many is a job for a switch expression, so write a method `int Damage(string weapon)` with one, after `=>`. Call it for `"sword"` and `"fists"`, and print:

                    ```text
                    Sword: 7
                    Fists: 1
                    ```
                    """,
                ExpectedOutput = "Sword: 7\nFists: 1",
                MustContain = ["switch", "=>"],
                MustNotContain = ["if (", "Sword: 7"],
                Hint = "int Damage(string weapon) => weapon switch { \"dagger\" => 4, ... _ => 1, };",
                Solution = """
                    Console.WriteLine($"Sword: {Damage("sword")}");
                    Console.WriteLine($"Fists: {Damage("fists")}");

                    int Damage(string weapon) => weapon switch
                    {
                        "dagger" => 4,
                        "sword" => 7,
                        "axe" => 9,
                        _ => 1,
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Untangle the chain",
                Prompt = """
                    This line chains three conditional operators together. It works, but it's hard to read. Rewrite it as a switch expression with patterns, with no `?` anywhere. It should still print:

                    ```text
                    Ayla is wounded.
                    ```
                    """,
                StarterCode = """
                    int health = 40;
                    string state = health <= 0 ? "fallen" : health < 25 ? "badly hurt" : health < 75 ? "wounded" : "healthy";
                    Console.WriteLine($"Ayla is {state}.");
                    """,
                ExpectedOutput = "Ayla is wounded.",
                MustContain = ["switch"],
                MustNotContain = ["?"],
                Hint = "Each condition becomes an arm, in the same order: <= 0, < 25, < 75. The last value becomes the _ arm.",
                Solution = """
                    int health = 40;
                    string state = health switch
                    {
                        <= 0 => "fallen",
                        < 25 => "badly hurt",
                        < 75 => "wounded",
                        _ => "healthy",
                    };
                    Console.WriteLine($"Ayla is {state}.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a guard, then a table",
                Prompt = """
                    Without looking back, write `string Reward(int kills)`. A guard clause hands back `nothing` for 0 kills or fewer. After it, a switch expression with patterns gives `a pouch of coins` for up to 4 kills, `a silver ring` for up to 9, and `a hero's medal` for more. Print the rewards for 0, 3 and 12 kills:

                    ```text
                    0: nothing
                    3: a pouch of coins
                    12: a hero's medal
                    ```
                    """,
                ExpectedOutput = "0: nothing\n3: a pouch of coins\n12: a hero's medal",
                MustContain = ["return \"nothing\";", "switch"],
                MustNotContain = ["3: a pouch"],
                Hint = "After the guard, the method can hand back the switch expression itself: return kills switch { ... };",
                Solution = """
                    Console.WriteLine($"0: {Reward(0)}");
                    Console.WriteLine($"3: {Reward(3)}");
                    Console.WriteLine($"12: {Reward(12)}");

                    string Reward(int kills)
                    {
                        if (kills <= 0)
                        {
                            return "nothing";
                        }

                        return kills switch
                        {
                            <= 4 => "a pouch of coins",
                            <= 9 => "a silver ring",
                            _ => "a hero's medal",
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No gaps, no discard",
                Prompt = """
                    Write a method `string Change(int gold)`, with a switch expression after `=>`, that describes a change in gold: `lost` below 0, `no change` for 0, and `gained` above 0. Use three pattern arms and no `_` arm: the compiler can tell that they cover every int. Print:

                    ```text
                    -5: lost
                    0: no change
                    12: gained
                    ```
                    """,
                ExpectedOutput = "-5: lost\n0: no change\n12: gained",
                MustContain = ["switch"],
                MustNotContain = ["_ =>"],
                Hint = "The arms are < 0, 0 and > 0. If you leave a gap, the compiler warns with CS8509.",
                Solution = """
                    Console.WriteLine($"-5: {Change(-5)}");
                    Console.WriteLine($"0: {Change(0)}");
                    Console.WriteLine($"12: {Change(12)}");

                    string Change(int gold) => gold switch
                    {
                        < 0 => "lost",
                        0 => "no change",
                        > 0 => "gained",
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quartermaster",
                Prompt = """
                    The quartermaster sells arrows (1 gold), potions (5 gold) and maps (12 gold). Write a program that asks what the player needs and reads it, trimmed and in lower case, then asks how many and reads that as text. Pass both to `void Order(string name, string typed)`, and choose the clearest tool for each decision inside it:

                    - The price, from the name: 0 for anything not sold.
                    - A guard clause: something not sold prints `We don't sell that.`
                    - A guard clause: text that isn't a whole number, or a number below 1, prints `That's not a number I can sell.`
                    - The word: the name as it is for 1, and with an `s` for more.

                    The check types `potion` and then `3`, so the output should be:

                    ```text
                    What do you need? (arrow, potion or map)
                    How many?
                    3 potions: 15 gold.
                    ```
                    """,
                Input = ["potion", "3"],
                ExpectedOutput = "What do you need? (arrow, potion or map)\nHow many?\n3 potions: 15 gold.",
                MustContain = ["switch", " ? ", "return;"],
                MustNotContain = ["15 gold"],
                Hint = "A switch expression for the price; guards with return; for the problems; ?: for the word. The number guard can join !int.TryParse(typed, out int count) and count < 1 with ||: short-circuit keeps it safe.",
                Solution = """
                    Console.WriteLine("What do you need? (arrow, potion or map)");
                    string item = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("How many?");
                    string countText = Console.ReadLine() ?? "";
                    Order(item, countText);

                    void Order(string name, string typed)
                    {
                        int price = name switch
                        {
                            "arrow" => 1,
                            "potion" => 5,
                            "map" => 12,
                            _ => 0,
                        };
                        if (price == 0)
                        {
                            Console.WriteLine("We don't sell that.");
                            return;
                        }

                        if (!int.TryParse(typed, out int count) || count < 1)
                        {
                            Console.WriteLine("That's not a number I can sell.");
                            return;
                        }

                        string label = count == 1 ? name : name + "s";
                        Console.WriteLine($"{count} {label}: {count * price} gold.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.7.d1",
                Prompt = """
                    This program won't compile: the conditional operator chooses values, and Console.WriteLine gives back no value to choose. Rewrite the second line so it prints:

                    ```text
                    Owls hoot in the dark.
                    ```
                    """,
                BrokenCode = """
                    bool isNight = true;
                    isNight ? Console.WriteLine("Owls hoot in the dark.") : Console.WriteLine("Birds sing.");
                    """,
                ExpectedOutput = "Owls hoot in the dark.",
                Hint = "Let ?: choose the text, and call Console.WriteLine once, with that choice inside its brackets.",
                Solution = """
                    bool isNight = true;
                    Console.WriteLine(isNight ? "Owls hoot in the dark." : "Birds sing.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.7.d2",
                Prompt = """
                    With level 10, this prints `Level 10:` and no zone at all: the else if chain has a gap, and nothing warned about it. Rewrite the decision as a switch expression, where levels below 10 are `Greenvale` and every other level is `the Ashen Hills`, so it prints:

                    ```text
                    Level 10: the Ashen Hills
                    ```
                    """,
                BrokenCode = """
                    int level = 10;
                    string zone = "";
                    if (level < 10)
                    {
                        zone = "Greenvale";
                    }
                    else if (level > 10)
                    {
                        zone = "the Ashen Hills";
                    }
                    Console.WriteLine($"Level {level}: {zone}");
                    """,
                ExpectedOutput = "Level 10: the Ashen Hills",
                Hint = "string zone = level switch { < 10 => ..., _ => ... }; leaves no gap, because _ catches everything the first arm doesn't.",
                Solution = """
                    int level = 10;
                    string zone = level switch
                    {
                        < 10 => "Greenvale",
                        _ => "the Ashen Hills",
                    };
                    Console.WriteLine($"Level {level}: {zone}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which fits best for choosing between \"arrow\" and \"arrows\"?",
                null,
                ["The conditional operator", "A switch statement", "A nested if", "A guard clause"],
                0,
                "It's a choice between two values, so one ?: says it in one line."),
            new QuizQuestion(
                "Each menu choice prints three lines and changes the hero's gold. Which fits best?",
                null,
                ["A switch statement", "A switch expression", "The conditional operator", "is with a pattern"],
                0,
                "Each case does several things, so it needs statements. A switch statement handles one value with many cases."),
            new QuizQuestion(
                "Which fits best for turning a level into one of five zone names?",
                null,
                ["A switch expression with patterns", "Five separate if statements", "A conditional operator inside a conditional operator", "A guard clause for each zone"],
                0,
                "One value in, one of many values out: a switch expression, with patterns for the level ranges. The compiler checks its arms too."),
            new QuizQuestion(
                "What's the clearest way to write if (isReady == true)?",
                null,
                ["if (isReady)", "if (isReady != false)", "if (isReady == true == true)", "if (true == isReady)"],
                0,
                "isReady already is true or false, so it can be the whole condition."),
            new QuizQuestion(
                "Why can a switch expression be safer than an else if chain over one value?",
                null,
                ["The compiler warns about gaps (CS8509) and refuses arms that can't be reached (CS8510)", "It runs much faster", "It can run several statements in each arm", "It never needs a _ arm"],
                0,
                "A switch expression must give a value for every input, so the compiler checks its arms. An else if chain with a gap compiles silently."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.7.c1", "Which tool chooses one of two values?", "The conditional operator: condition ? a : b."),
            new RecapCard("1.12.7.c2", "Which tool turns one value into one of many?", "A switch expression, with patterns for ranges."),
            new RecapCard("1.12.7.c3", "What's a clearer way to write if (isAlive == true)?", "if (isAlive). And isAlive == false is !isAlive."),
            new RecapCard("1.12.7.c4", "Why give a long condition a name?", "A bool like canRest says what the rule means, so the if reads like English and the rule sits on one line where it's easy to check."),
        ],
    };

    private static LessonContent ProjectTheSpellResolver() => new()
    {
        LessonId = "1.12.8",
        Concept = """
            **What you'll build:** the spell resolver, the part of a combat system that works out what happens when the hero casts a spell. The player picks a spell and makes a focus roll. The resolver checks that the cast is possible, decides how well it goes, and tells the story: what the spell did to the wolf, or how much it healed. It puts the whole unit to work: switch expressions and patterns for the lookups, guard clauses for everything that can stop a spell, short-circuit to check the roll safely, the conditional operator to choose words, and a nested if for the wolf.

            **The magic, as rules:**

            - Fire costs 12 mana and has 10 power. Frost costs 8 and has 6. Heal costs 10 and has 15.
            - The focus roll goes from 1 to 20. A 1 is a fumble, with no power at all; 2 to 9 is weak, with half power; 10 to 17 is steady, with normal power; and 18 to 20 is critical, with double power.
            - Fire and frost hit the wolf, which has 20 health, and frost also slows a wolf that's still standing. Heal mends the hero instead.

            **A sample run.** If you type `fire` and then `19`, the program prints:

            ```text
            SPELL RESOLVER
            Mana: 30 | Wolf: 20 health
            Spells: fire (12), frost (8), heal (10)
            Which spell?
            Focus roll? (1-20)
            You spend 12 mana. Mana left: 18
            Focus: critical
            Flames lash the wolf: 20 damage.
            The wolf falls.
            ```

            **The plan:**

            1. The opening screen, and a method with a switch expression for each spell's cost.
            2. A Resolve method, with guard clauses for an unknown spell and too little mana.
            3. The focus roll, with a guard clause against anything that isn't a number from 1 to 20.
            4. A method with a switch expression and patterns that names the focus.
            5. The spell's power, and an early return when it fizzles.
            6. The heal spell.
            7. The strike, worded with the conditional operator.
            8. The wolf's health, with a nested if.

            Each step starts from your code for the step before. Give each decision its clearest form, as lesson 1.12.7 suggests: a small method for each lookup, guards at the top of Resolve, and the main story underneath. Run it after every step, and try spells and rolls of your own, not just the ones the check types.
            """,
        UnderTheHood = """
            A resolver like this is all decisions, so a programmer starts by writing the rules down as tables, before any code: spell to cost, spell to power, roll to focus, focus to power. A table with one row per case turns straight into a switch expression, and it's easy to check against the design, row by row.

            Next come the ways a cast can fail: a spell nobody knows, too little mana, a roll that isn't 1 to 20. Each one becomes a guard clause, in an order that makes sense. There's no point checking the mana for a spell that doesn't exist.

            Testing means taking every path at least once. A good set for this program is `fire` with `19` (a critical that fells the wolf), `frost` with `18` (the wolf survives, slowed), `heal` with `12`, `fire` with `1` (a fumble that fizzles), `dance` (a spell nobody knows), and `fire` with `25` and with `abc` (rolls that aren't allowed). Test the edges too: rolls of 9 and 10, and 17 and 18, where the focus changes.

            Notice how the small methods help. Cost, Focus and Power each answer one question and print nothing, so each can be checked on its own: `Focus(17)` should be `"steady"`, and `Focus(18)` should be `"critical"`. When something goes wrong, there's one small place to look.
            """,
        Examples =
        [
            new WorkedExample(
                "A potion brewer",
                """
                Brew("ember", 3);
                Brew("frost", 1);
                Brew("moon", 2);

                void Brew(string herb, int herbs)
                {
                    string potion = herb switch
                    {
                        "ember" => "fire resistance",
                        "frost" => "cooling",
                        _ => "",
                    };
                    if (potion == "")
                    {
                        Console.WriteLine($"Nobody brews with {herb}.");
                        return;
                    }

                    if (herbs < 2)
                    {
                        Console.WriteLine($"You need 2 {herb} herbs for a potion of {potion}.");
                        return;
                    }

                    int made = herbs / 2;
                    string word = made == 1 ? "potion" : "potions";
                    Console.WriteLine($"You brew {made} {word} of {potion}.");
                }
                """,
                """
                This prints `You brew 1 potion of fire resistance.`, then `You need 2 frost herbs for a potion of cooling.`, then `Nobody brews with moon.`

                It has the project's shape on a smaller scale. A switch expression looks the herb up; an empty answer means nobody knows it, and the first guard clause catches that. The second guard catches too few herbs. Only then comes the main work, with a conditional operator to choose the word.

                **Try this:** add a third herb, `"moss" => "healing"`, and brew 5 of it. 5 / 2 is 2, so you get 2 potions.
                """),
            new WorkedExample(
                "An arrow volley",
                """
                Shoot(20, 3);
                Shoot(7, 2);
                Shoot(12, 0);

                void Shoot(int roll, int arrows)
                {
                    if (arrows == 0)
                    {
                        Console.WriteLine("Your quiver is empty.");
                        return;
                    }

                    string shot = roll switch
                    {
                        1 => "The string snaps",
                        <= 10 => "The arrow goes wide",
                        < 20 => "The arrow strikes home",
                        _ => "A perfect shot",
                    };
                    Console.WriteLine($"{shot}. Arrows left: {arrows - 1}");
                }
                """,
                """
                This prints `A perfect shot. Arrows left: 2`, then `The arrow goes wide. Arrows left: 1`, then `Your quiver is empty.`

                A guard clause first, then a switch expression with patterns that turns a roll into words, just like the focus roll in the project. The arms run from narrow to wide: 1 first, then up to 10, then below 20, and `_` for the rest.

                **Try this:** call `Shoot(1, 4)`, and then `Shoot(15, 1)`. Predict both lines first.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Focus(9));

                string Focus(int roll) => roll switch
                {
                    1 => "fumble",
                    <= 9 => "weak",
                    <= 17 => "steady",
                    _ => "critical",
                };
                """,
                "What does this print?",
                ["weak", "steady", "fumble", "critical"],
                0,
                "9 isn't 1, but it is 9 or less, so the second arm answers. The arms are tried from the top, and the first match wins."),
            new PredictQuestion(
                """
                string typedRoll = "abc";
                if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                {
                    Console.WriteLine("Bad roll.");
                }
                else
                {
                    Console.WriteLine($"Roll: {roll}");
                }
                """,
                "What does this print?",
                ["Bad roll.", "Roll: 0", "Roll: abc", "It stops with an exception"],
                0,
                "\"abc\" isn't a number, so TryParse gives back false, and !false is true. || short-circuits there: the pattern is never checked, and the guard's block runs."),
            new PredictQuestion(
                """
                Console.WriteLine(Power("frost", "weak"));

                int Power(string name, string focus)
                {
                    int basePower = name switch
                    {
                        "fire" => 10,
                        "frost" => 6,
                        _ => 15,
                    };

                    return focus switch
                    {
                        "fumble" => 0,
                        "weak" => basePower / 2,
                        "critical" => basePower * 2,
                        _ => basePower,
                    };
                }
                """,
                "What does this print?",
                ["3", "6", "12", "0"],
                0,
                "Frost's base power is 6, and a weak focus halves it: 6 / 2 is 3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the opening and the cost",
                Prompt = """
                    Without looking back, write the opening of the resolver. Start with a comment naming the program, and two constants: `StartingMana`, 30, and `WolfMaxHealth`, 20. Print the title, the status line and the spells, using the constants in the status line. Ask `Which spell?` and read the answer, trimmed and in lower case. Then write a one-line method `int Cost(string name)` with a switch expression, fire 12, frost 8, heal 10 and 0 for anything else, and print the spell's cost.

                    The check types `fire`, so the output should be:

                    ```text
                    SPELL RESOLVER
                    Mana: 30 | Wolf: 20 health
                    Spells: fire (12), frost (8), heal (10)
                    Which spell?
                    Cost: 12 mana
                    ```
                    """,
                Input = ["fire"],
                ExpectedOutput = "SPELL RESOLVER\nMana: 30 | Wolf: 20 health\nSpells: fire (12), frost (8), heal (10)\nWhich spell?\nCost: 12 mana",
                MustContain = ["const", "switch", "Trim()", "ToLower()"],
                MustNotContain = ["Cost: 12"],
                Hint = "(Console.ReadLine() ?? \"\").Trim().ToLower() reads, trims and lowers in one line. Cost goes at the bottom: int Cost(string name) => name switch { ... };",
                Solution = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine($"Cost: {Cost(spell)} mana");

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: guard clauses",
                Prompt = """
                    Replace the line that prints the cost with a call, `Resolve(spell, StartingMana);`, and write `void Resolve(string name, int mana)` above Cost. Inside, get the cost from Cost, then write two guard clauses: a cost of 0 means a spell nobody knows, so print `You don't know that spell.`; less mana than the cost prints `Not enough mana.` After the guards, take the cost from mana and print what was spent. 30 mana is enough for any spell today, but the guard keeps Resolve safe whatever mana it's given.

                    The check types `frost`, so the output should be:

                    ```text
                    SPELL RESOLVER
                    Mana: 30 | Wolf: 20 health
                    Spells: fire (12), frost (8), heal (10)
                    Which spell?
                    You spend 8 mana. Mana left: 22
                    ```
                    """,
                StarterCode = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine($"Cost: {Cost(spell)} mana");

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };
                    """,
                Input = ["frost"],
                ExpectedOutput = "SPELL RESOLVER\nMana: 30 | Wolf: 20 health\nSpells: fire (12), frost (8), heal (10)\nWhich spell?\nYou spend 8 mana. Mana left: 22",
                MustContain = ["void Resolve(", "return;"],
                MustNotContain = ["Mana left: 22"],
                Hint = "Each guard prints its message and then return;. After both of them: mana -= cost; and the message about what was spent.",
                Solution = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Resolve(spell, StartingMana);

                    void Resolve(string name, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the focus roll",
                Prompt = """
                    Now the focus roll. After reading the spell, ask `Focus roll? (1-20)` and read the answer as text. Pass it to Resolve as a new second parameter, `string typedRoll`. Add a third guard clause, after the other two, that prints `A focus roll is a number from 1 to 20.` when the text isn't a whole number, or the number is below 1 or above 20. Write its condition as `!int.TryParse(...)` and a pattern with `is`, joined with `||`.

                    The check types `fire` and then `25`, so the output should be:

                    ```text
                    SPELL RESOLVER
                    Mana: 30 | Wolf: 20 health
                    Spells: fire (12), frost (8), heal (10)
                    Which spell?
                    Focus roll? (1-20)
                    A focus roll is a number from 1 to 20.
                    ```
                    """,
                StarterCode = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Resolve(spell, StartingMana);

                    void Resolve(string name, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };
                    """,
                Input = ["fire", "25"],
                ExpectedOutput = "SPELL RESOLVER\nMana: 30 | Wolf: 20 health\nSpells: fire (12), frost (8), heal (10)\nWhich spell?\nFocus roll? (1-20)\nA focus roll is a number from 1 to 20.",
                MustContain = ["TryParse", "||", " is "],
                Hint = "if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20). If the text isn't a number, short-circuit skips the pattern.",
                Solution = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana);

                    void Resolve(string name, string typedRoll, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the focus",
                Prompt = """
                    Name the focus. Write a one-line method `string Focus(int roll)` with a switch expression and patterns: 1 is `fumble`, 2 to 9 `weak`, 10 to 17 `steady`, and 18 to 20 `critical`. At the end of Resolve, after the line about mana, print the focus.

                    The check types `fire` and then `12`, so the output should be:

                    ```text
                    SPELL RESOLVER
                    Mana: 30 | Wolf: 20 health
                    Spells: fire (12), frost (8), heal (10)
                    Which spell?
                    Focus roll? (1-20)
                    You spend 12 mana. Mana left: 18
                    Focus: steady
                    ```
                    """,
                StarterCode = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana);

                    void Resolve(string name, string typedRoll, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };
                    """,
                Input = ["fire", "12"],
                ExpectedOutput = "SPELL RESOLVER\nMana: 30 | Wolf: 20 health\nSpells: fire (12), frost (8), heal (10)\nWhich spell?\nFocus roll? (1-20)\nYou spend 12 mana. Mana left: 18\nFocus: steady",
                MustContain = ["string Focus(", "<= 9"],
                MustNotContain = ["Focus: steady"],
                Hint = "By the time Focus is called, the guard has made sure the roll is from 1 to 20. So after the 1 arm, <= 9 and <= 17 are enough, and _ can answer critical.",
                Solution = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana);

                    void Resolve(string name, string typedRoll, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");

                        string focus = Focus(roll);
                        Console.WriteLine($"Focus: {focus}");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 9 => "weak",
                        <= 17 => "steady",
                        _ => "critical",
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the power",
                Prompt = """
                    Work out the spell's power. Write `int Power(string name, string focus)`. In it, a switch expression gives the base power, fire 10, frost 6 and heal 15, and a second one, handed back with return, changes it by the focus: 0 for a fumble, half for weak, double for critical, and the base power for anything else. In Resolve, after printing the focus, get the power. If it's 0, print `The spell fizzles.` and return early; otherwise, for now, print `Power: ` and the power.

                    The check types `fire` and then `19`, so the output should be:

                    ```text
                    SPELL RESOLVER
                    Mana: 30 | Wolf: 20 health
                    Spells: fire (12), frost (8), heal (10)
                    Which spell?
                    Focus roll? (1-20)
                    You spend 12 mana. Mana left: 18
                    Focus: critical
                    Power: 20
                    ```
                    """,
                StarterCode = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana);

                    void Resolve(string name, string typedRoll, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");

                        string focus = Focus(roll);
                        Console.WriteLine($"Focus: {focus}");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 9 => "weak",
                        <= 17 => "steady",
                        _ => "critical",
                    };
                    """,
                Input = ["fire", "19"],
                ExpectedOutput = "SPELL RESOLVER\nMana: 30 | Wolf: 20 health\nSpells: fire (12), frost (8), heal (10)\nWhich spell?\nFocus roll? (1-20)\nYou spend 12 mana. Mana left: 18\nFocus: critical\nPower: 20",
                MustContain = ["int Power(", "fizzles"],
                MustNotContain = ["Power: 20"],
                Hint = "Half is basePower / 2, with integer division. The base power's switch expression can end with _ => 15, because Cost has already ruled out every spell but these three.",
                Solution = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana);

                    void Resolve(string name, string typedRoll, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");

                        string focus = Focus(roll);
                        Console.WriteLine($"Focus: {focus}");

                        int power = Power(name, focus);
                        if (power == 0)
                        {
                            Console.WriteLine("The spell fizzles.");
                            return;
                        }

                        Console.WriteLine($"Power: {power}");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 9 => "weak",
                        <= 17 => "steady",
                        _ => "critical",
                    };

                    int Power(string name, string focus)
                    {
                        int basePower = name switch
                        {
                            "fire" => 10,
                            "frost" => 6,
                            _ => 15,
                        };

                        return focus switch
                        {
                            "fumble" => 0,
                            "weak" => basePower / 2,
                            "critical" => basePower * 2,
                            _ => basePower,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the heal",
                Prompt = """
                    Heal mends the hero instead of hurting the wolf. Replace the line that prints the power. If the spell is heal, print `Warm light mends 15 health.`, with the real power, and return early, because there's nothing more to do. Otherwise, print `The wolf takes 10 damage.`, again with the real power.

                    The check types `heal` and then `12`, so the output should be:

                    ```text
                    SPELL RESOLVER
                    Mana: 30 | Wolf: 20 health
                    Spells: fire (12), frost (8), heal (10)
                    Which spell?
                    Focus roll? (1-20)
                    You spend 10 mana. Mana left: 20
                    Focus: steady
                    Warm light mends 15 health.
                    ```
                    """,
                StarterCode = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana);

                    void Resolve(string name, string typedRoll, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");

                        string focus = Focus(roll);
                        Console.WriteLine($"Focus: {focus}");

                        int power = Power(name, focus);
                        if (power == 0)
                        {
                            Console.WriteLine("The spell fizzles.");
                            return;
                        }

                        Console.WriteLine($"Power: {power}");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 9 => "weak",
                        <= 17 => "steady",
                        _ => "critical",
                    };

                    int Power(string name, string focus)
                    {
                        int basePower = name switch
                        {
                            "fire" => 10,
                            "frost" => 6,
                            _ => 15,
                        };

                        return focus switch
                        {
                            "fumble" => 0,
                            "weak" => basePower / 2,
                            "critical" => basePower * 2,
                            _ => basePower,
                        };
                    }
                    """,
                Input = ["heal", "12"],
                ExpectedOutput = "SPELL RESOLVER\nMana: 30 | Wolf: 20 health\nSpells: fire (12), frost (8), heal (10)\nWhich spell?\nFocus roll? (1-20)\nYou spend 10 mana. Mana left: 20\nFocus: steady\nWarm light mends 15 health.",
                MustNotContain = ["mends 15"],
                Hint = "if (name == \"heal\") { the message; return; } and then the wolf's line after it, with no else.",
                Solution = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana);

                    void Resolve(string name, string typedRoll, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");

                        string focus = Focus(roll);
                        Console.WriteLine($"Focus: {focus}");

                        int power = Power(name, focus);
                        if (power == 0)
                        {
                            Console.WriteLine("The spell fizzles.");
                            return;
                        }

                        if (name == "heal")
                        {
                            Console.WriteLine($"Warm light mends {power} health.");
                            return;
                        }

                        Console.WriteLine($"The wolf takes {power} damage.");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 9 => "weak",
                        <= 17 => "steady",
                        _ => "critical",
                    };

                    int Power(string name, string focus)
                    {
                        int basePower = name switch
                        {
                            "fire" => 10,
                            "frost" => 6,
                            _ => 15,
                        };

                        return focus switch
                        {
                            "fumble" => 0,
                            "weak" => basePower / 2,
                            "critical" => basePower * 2,
                            _ => basePower,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the strike",
                Prompt = """
                    Give the strike some words. Replace the wolf's damage line: choose `Flames lash the wolf` for fire and `Frost bites the wolf` otherwise, with the conditional operator, then print it with the damage, as in `Frost bites the wolf: 3 damage.`

                    The check types `frost` and then `5`, so the output should be:

                    ```text
                    SPELL RESOLVER
                    Mana: 30 | Wolf: 20 health
                    Spells: fire (12), frost (8), heal (10)
                    Which spell?
                    Focus roll? (1-20)
                    You spend 8 mana. Mana left: 22
                    Focus: weak
                    Frost bites the wolf: 3 damage.
                    ```
                    """,
                StarterCode = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana);

                    void Resolve(string name, string typedRoll, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");

                        string focus = Focus(roll);
                        Console.WriteLine($"Focus: {focus}");

                        int power = Power(name, focus);
                        if (power == 0)
                        {
                            Console.WriteLine("The spell fizzles.");
                            return;
                        }

                        if (name == "heal")
                        {
                            Console.WriteLine($"Warm light mends {power} health.");
                            return;
                        }

                        Console.WriteLine($"The wolf takes {power} damage.");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 9 => "weak",
                        <= 17 => "steady",
                        _ => "critical",
                    };

                    int Power(string name, string focus)
                    {
                        int basePower = name switch
                        {
                            "fire" => 10,
                            "frost" => 6,
                            _ => 15,
                        };

                        return focus switch
                        {
                            "fumble" => 0,
                            "weak" => basePower / 2,
                            "critical" => basePower * 2,
                            _ => basePower,
                        };
                    }
                    """,
                Input = ["frost", "5"],
                ExpectedOutput = "SPELL RESOLVER\nMana: 30 | Wolf: 20 health\nSpells: fire (12), frost (8), heal (10)\nWhich spell?\nFocus roll? (1-20)\nYou spend 8 mana. Mana left: 22\nFocus: weak\nFrost bites the wolf: 3 damage.",
                MustContain = [" ? "],
                MustNotContain = ["bites the wolf: 3"],
                Hint = "string strike = name == \"fire\" ? ... : ...; then print $\"{strike}: {power} damage.\". Heal has already returned, so only fire and frost get this far.",
                Solution = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana);

                    void Resolve(string name, string typedRoll, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");

                        string focus = Focus(roll);
                        Console.WriteLine($"Focus: {focus}");

                        int power = Power(name, focus);
                        if (power == 0)
                        {
                            Console.WriteLine("The spell fizzles.");
                            return;
                        }

                        if (name == "heal")
                        {
                            Console.WriteLine($"Warm light mends {power} health.");
                            return;
                        }

                        string strike = name == "fire" ? "Flames lash the wolf" : "Frost bites the wolf";
                        Console.WriteLine($"{strike}: {power} damage.");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 9 => "weak",
                        <= 17 => "steady",
                        _ => "critical",
                    };

                    int Power(string name, string focus)
                    {
                        int basePower = name switch
                        {
                            "fire" => 10,
                            "frost" => 6,
                            _ => 15,
                        };

                        return focus switch
                        {
                            "fumble" => 0,
                            "weak" => basePower / 2,
                            "critical" => basePower * 2,
                            _ => basePower,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the wolf",
                Prompt = """
                    Finish with the wolf. Give Resolve a fourth parameter, `int wolfHealth`, and pass it WolfMaxHealth. After the strike, work out the wolf's health left, never below 0. Then use a nested if: if the wolf is still standing, print its health left, adding `, and the frost slows it` for frost; if it isn't, print `The wolf falls.`

                    The check types `frost` and then `18`, so the output should be:

                    ```text
                    SPELL RESOLVER
                    Mana: 30 | Wolf: 20 health
                    Spells: fire (12), frost (8), heal (10)
                    Which spell?
                    Focus roll? (1-20)
                    You spend 8 mana. Mana left: 22
                    Focus: critical
                    Frost bites the wolf: 12 damage.
                    The wolf has 8 health left, and the frost slows it.
                    ```

                    That's the whole resolver. Try `fire` with `19` too: the wolf falls.
                    """,
                StarterCode = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana);

                    void Resolve(string name, string typedRoll, int mana)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");

                        string focus = Focus(roll);
                        Console.WriteLine($"Focus: {focus}");

                        int power = Power(name, focus);
                        if (power == 0)
                        {
                            Console.WriteLine("The spell fizzles.");
                            return;
                        }

                        if (name == "heal")
                        {
                            Console.WriteLine($"Warm light mends {power} health.");
                            return;
                        }

                        string strike = name == "fire" ? "Flames lash the wolf" : "Frost bites the wolf";
                        Console.WriteLine($"{strike}: {power} damage.");
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 9 => "weak",
                        <= 17 => "steady",
                        _ => "critical",
                    };

                    int Power(string name, string focus)
                    {
                        int basePower = name switch
                        {
                            "fire" => 10,
                            "frost" => 6,
                            _ => 15,
                        };

                        return focus switch
                        {
                            "fumble" => 0,
                            "weak" => basePower / 2,
                            "critical" => basePower * 2,
                            _ => basePower,
                        };
                    }
                    """,
                Input = ["frost", "18"],
                ExpectedOutput = "SPELL RESOLVER\nMana: 30 | Wolf: 20 health\nSpells: fire (12), frost (8), heal (10)\nWhich spell?\nFocus roll? (1-20)\nYou spend 8 mana. Mana left: 22\nFocus: critical\nFrost bites the wolf: 12 damage.\nThe wolf has 8 health left, and the frost slows it.",
                MustContain = ["int wolfHealth", "Math.Max"],
                MustNotContain = ["8 health left"],
                Hint = "int wolfLeft = Math.Max(wolfHealth - power, 0);. The outer if asks wolfLeft > 0; inside its block, an if and an else ask whether the spell is frost.",
                Solution = """
                    // The spell resolver
                    const int StartingMana = 30;
                    const int WolfMaxHealth = 20;

                    Console.WriteLine("SPELL RESOLVER");
                    Console.WriteLine($"Mana: {StartingMana} | Wolf: {WolfMaxHealth} health");
                    Console.WriteLine("Spells: fire (12), frost (8), heal (10)");
                    Console.WriteLine("Which spell?");
                    string spell = (Console.ReadLine() ?? "").Trim().ToLower();
                    Console.WriteLine("Focus roll? (1-20)");
                    string rollText = Console.ReadLine() ?? "";
                    Resolve(spell, rollText, StartingMana, WolfMaxHealth);

                    void Resolve(string name, string typedRoll, int mana, int wolfHealth)
                    {
                        int cost = Cost(name);
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana.");
                            return;
                        }

                        if (!int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20)
                        {
                            Console.WriteLine("A focus roll is a number from 1 to 20.");
                            return;
                        }

                        mana -= cost;
                        Console.WriteLine($"You spend {cost} mana. Mana left: {mana}");

                        string focus = Focus(roll);
                        Console.WriteLine($"Focus: {focus}");

                        int power = Power(name, focus);
                        if (power == 0)
                        {
                            Console.WriteLine("The spell fizzles.");
                            return;
                        }

                        if (name == "heal")
                        {
                            Console.WriteLine($"Warm light mends {power} health.");
                            return;
                        }

                        string strike = name == "fire" ? "Flames lash the wolf" : "Frost bites the wolf";
                        Console.WriteLine($"{strike}: {power} damage.");

                        int wolfLeft = Math.Max(wolfHealth - power, 0);
                        if (wolfLeft > 0)
                        {
                            if (name == "frost")
                            {
                                Console.WriteLine($"The wolf has {wolfLeft} health left, and the frost slows it.");
                            }
                            else
                            {
                                Console.WriteLine($"The wolf has {wolfLeft} health left.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("The wolf falls.");
                        }
                    }

                    int Cost(string name) => name switch
                    {
                        "fire" => 12,
                        "frost" => 8,
                        "heal" => 10,
                        _ => 0,
                    };

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 9 => "weak",
                        <= 17 => "steady",
                        _ => "critical",
                    };

                    int Power(string name, string focus)
                    {
                        int basePower = name switch
                        {
                            "fire" => 10,
                            "frost" => 6,
                            _ => 15,
                        };

                        return focus switch
                        {
                            "fumble" => 0,
                            "weak" => basePower / 2,
                            "critical" => basePower * 2,
                            _ => basePower,
                        };
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.8.d1",
                Prompt = """
                    The compiler reports **CS8510** on the `<= 9` arm: nothing can ever reach it. Fix the order of the arms, so a roll of 12 gives:

                    ```text
                    steady
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(Focus(12));

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 17 => "steady",
                        <= 9 => "weak",
                        _ => "critical",
                    };
                    """,
                ExpectedOutput = "steady",
                Hint = "Every roll of 9 or less is also 17 or less. The narrower band has to come first.",
                Solution = """
                    Console.WriteLine(Focus(12));

                    string Focus(int roll) => roll switch
                    {
                        1 => "fumble",
                        <= 9 => "weak",
                        <= 17 => "steady",
                        _ => "critical",
                    };
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.8.d2",
                Prompt = """
                    Nobody knows a spell called dance, so this should print only `You don't know that spell.` Instead, it goes on and spends 0 mana. Fix the guard clause, so it prints:

                    ```text
                    You don't know that spell.
                    ```
                    """,
                BrokenCode = """
                    Resolve("dance");

                    void Resolve(string name)
                    {
                        int cost = name switch
                        {
                            "fire" => 12,
                            "frost" => 8,
                            _ => 0,
                        };
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                        }

                        Console.WriteLine($"You spend {cost} mana.");
                    }
                    """,
                ExpectedOutput = "You don't know that spell.",
                Hint = "A guard clause deals with the problem and then leaves the method. What's missing after its message?",
                Solution = """
                    Resolve("dance");

                    void Resolve(string name)
                    {
                        int cost = name switch
                        {
                            "fire" => 12,
                            "frost" => 8,
                            _ => 0,
                        };
                        if (cost == 0)
                        {
                            Console.WriteLine("You don't know that spell.");
                            return;
                        }

                        Console.WriteLine($"You spend {cost} mana.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which form suits looking up a spell's cost from its name?",
                null,
                ["A switch expression", "A nested if", "A guard clause", "A truth table"],
                0,
                "One value in, one of a few values out, with a default for anything else: that's a table, and a switch expression is a table in code."),
            new QuizQuestion(
                "In !int.TryParse(typedRoll, out int roll) || roll is < 1 or > 20, why does the TryParse part come first?",
                null,
                ["If the text isn't a number, short-circuit skips the range check, which would only be checking a meaningless 0", "|| always works out its right side first", "TryParse has to be the last thing in a condition", "The order makes no difference to what it means"],
                0,
                "Read left to right, it says: not a number, or out of range. Once the first part is true, || has its answer and stops."),
            new QuizQuestion(
                "In the finished resolver, a fire spell with a roll of 1 prints Focus: fumble. What comes next?",
                null,
                ["The spell fizzles.", "Flames lash the wolf: 0 damage.", "The wolf falls.", "A focus roll is a number from 1 to 20."],
                0,
                "A fumble gives a power of 0, and the early return for a power of 0 prints its message and ends Resolve."),
            new QuizQuestion(
                "Healing isn't a problem, so why does the heal spell end Resolve with return?",
                null,
                ["There's nothing more to do for a heal, so the method can end right there", "Every if statement needs a return", "So the hero's mana goes back up", "Because heal costs no mana"],
                0,
                "An early return isn't only for problems: it ends a method once there's nothing more to do. Everything after it is about the wolf."),
            new QuizQuestion(
                "Why are Cost, Focus and Power small methods that only hand back an answer?",
                null,
                ["Each answers one question, so it can be read and checked on its own", "A method that prints is an error", "C# allows only one switch expression per method", "So the program uses less memory"],
                0,
                "Small methods with clear names keep Resolve readable, and you can test each one alone, such as checking that Focus(18) is \"critical\"."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.8.c1", "How do you plan a program that's full of decisions?", "Write the rules down as tables first. Each table becomes a switch expression, and each way to fail becomes a guard clause."),
            new RecapCard("1.12.8.c2", "How do you test a program with many decisions?", "Choose inputs that take every path at least once, and try the edges, where one band turns into the next."),
            new RecapCard("1.12.8.c3", "Why keep each lookup in a small method that only answers?", "It has one job and a name, so it's easy to read and to check on its own, such as Focus(18) giving \"critical\"."),
        ],
    };
}
