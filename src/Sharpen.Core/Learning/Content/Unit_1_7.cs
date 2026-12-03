namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.7, Making decisions: if and else, chains, nesting, ?:, switches, patterns, guard clauses and the logic behind conditions.</summary>
internal static class Unit_1_7
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        IfAndElse(),
        ElseIfChains(),
        NestedConditions(),
        TheConditionalOperator(),
        SwitchStatements(),
        SwitchExpressions(),
        FirstLookAtPatternMatching(),
        GuardClausesAndEarlyReturns(),
        BooleanLogicAndTruthTables(),
    ];

    private static LessonContent IfAndElse() => new()
    {
        LessonId = "1.7.1",
        Concept = """
            So far, every program has run every line, from top to bottom. Real programs **make decisions**: drink a potion only when you're hurt, open the crypt only for heroes of level 10, rent a room only if you can pay. The **`if` statement** runs a piece of code only when a condition is true.

            ```
            if (health < 30)
            {
                Console.WriteLine("You drink a potion.");
            }
            ```

            Think of a guard at a town gate with one question on his list: "Do you have a pass?" If you do, you walk through. If you don't, you walk on round the walls. Either way, your journey carries on afterwards.

            **The parts.** The keyword `if`, then a **condition** in brackets, then a block called the **body**. The condition can be anything that gives a bool: a comparison like `health < 30`, a bool variable like `isNight`, or a combination like `hasPass && !isWanted` (lesson 1.4.7). When it's true, the body runs. When it's false, the body is skipped. Either way, the program then carries on from the line after the `}`.

            **else.** An `if` can have an **`else`**: a second block that runs when the condition is false.

            ```
            if (gold >= 1)
            {
                Console.WriteLine("You rent a room for the night.");
            }
            else
            {
                Console.WriteLine("You sleep in the stable.");
            }
            ```

            Exactly one of the two blocks runs. Never both, and never neither.

            **The rules:**

            1. **The condition must be a bool.** `if (health)` is **CS0029: Cannot implicitly convert type 'int' to 'bool'**. In C#, numbers are never true or false, so say what you mean: `if (health > 0)`.
            2. **`==` compares, `=` stores.** `if (level = 10)` stores 10 and gives an int, so it's CS0029 too. With a bool it's sneakier: `if (isPoisoned = true)` compiles, stores true and always runs the body. The compiler only warns, with **CS0665**.
            3. **A bool is already a condition.** Write `if (isPoisoned)`, not `if (isPoisoned == true)`, and `if (!isPoisoned)` for the opposite. It's shorter, and the slip in rule 2 can't happen.
            4. **Always use braces.** Without them, `if` controls only the one statement after it, whatever the indentation says (lesson 1.2.2). C# allows it, but professional code uses braces every time.
            5. **No semicolon after the brackets.** `if (health < 30);` ends the `if` right there, with an empty statement. The block below isn't part of it, so it always runs. The compiler warns with **CS0642: Possible mistaken empty statement**.
            6. **`else` belongs to an `if`.** It comes straight after the if's body. With nothing to attach to, the compiler reports that `else` cannot start a statement.

            **Variables and branches.** A variable declared inside a body only exists inside it (CS0103 outside, as in lesson 1.2.2). When you need a value after the `if`, declare the variable before it and give it a value in each branch. The compiler checks every route through your code: if one branch forgets, reading the variable afterwards is **CS0165: Use of unassigned local variable**.

            **Common errors:**

            - **CS0029**: a condition that isn't a bool, often `=` where you meant `==`.
            - **CS0642** (a warning): a `;` straight after `if (...)`.
            - **CS0165**: a variable given a value in only one branch.
            """,
        UnderTheHood = """
            The processor has no idea what an `if` is. It runs instructions one after another, and a few of them are **jumps**: "carry on from over there instead". Every `if` becomes jumps.

            For `if (condition) { A } else { B }`, the compiler produces roughly this:

            1. Work out the condition.
            2. If it's false, jump to B.
            3. Run A, then jump past B to the end.
            4. Run B.
            5. The end, where both routes meet again.

            The IL instructions for step 2 are `brfalse` ("branch if false") and `brtrue`. For a comparison, the compiler can often use one instruction that compares and jumps at once, such as `bge` ("branch if greater or equal"). Both blocks are in the program, but only one runs, and skipping a block costs no more than a jump.

            **Flow analysis.** Because every `if` splits the program into routes, the compiler checks each route separately. That's how CS0165 works: after an `if` with an `else`, a variable is definitely assigned only if both routes assign it. An `if` without an `else` has a hidden second route, "the condition was false", which goes straight past the body. So a value given only inside the body might never have been given.

            The compiler also notices conditions it can work out on its own. In `if (false) { ... }`, the body can never run, and you get warning **CS0162: Unreachable code detected**.

            **Why braces matter.** In 2014, a security bug in Apple's code for secure connections came down to one duplicated line under an `if` without braces. The second copy wasn't part of the `if`, so it always ran, and it jumped past the last of the security checks. The indentation made it look correct. Braces on every `if` make that kind of mistake easy to see.
            """,
        Examples =
        [
            new WorkedExample(
                "Drink a potion when you're hurt",
                """
                int health = 22;
                int maxHealth = 120;

                if (health < 30)
                {
                    Console.WriteLine("You're badly hurt. You drink a potion.");
                    health += 40;
                }

                Console.WriteLine($"Health: {health}/{maxHealth}");
                """,
                """
                - `health < 30` is a comparison, so it gives a bool. 22 is less than 30, so it's true and the body runs.
                - The body has two statements: it prints a message and adds 40 to health. Braces make both of them part of the `if`.
                - The last line isn't inside the braces, so it runs either way. It prints `Health: 62/120`.

                Change `health` to `80` and run it again. The condition is false, the body is skipped, and only `Health: 80/120` appears.
                """),
            new WorkedExample(
                "A room or the stable",
                """
                int gold = 0;
                const int RoomPrice = 1;

                if (gold >= RoomPrice)
                {
                    gold -= RoomPrice;
                    Console.WriteLine("You rent a room and sleep soundly.");
                }
                else
                {
                    Console.WriteLine("You can't afford a room. You sleep in the stable.");
                }

                Console.WriteLine($"Gold left: {gold}");
                """,
                """
                A night at the inn costs 1 gold, and the hero has none.

                - `gold >= RoomPrice` is `0 >= 1`, which is false, so the first block is skipped and the `else` block runs. It prints `You can't afford a room. You sleep in the stable.`
                - Only the chosen block runs, so no gold is taken.
                - `Gold left: 0` prints either way.

                Set `gold` to `5`: now the `if` block runs instead, and the last line says `Gold left: 4`.
                """),
            new WorkedExample(
                "A value from both branches",
                """
                int level = 12;
                string greeting;

                if (level >= 10)
                {
                    greeting = "The guard nods. Welcome back, veteran.";
                }
                else
                {
                    greeting = "The guard frowns. Mind the wolves, new blood.";
                }

                Console.WriteLine(greeting);
                """,
                """
                `greeting` is declared before the `if`, without a value, and each branch gives it one. Because it's declared outside the braces, it still exists after them.

                The compiler checks both routes: the `if` route assigns `greeting`, and so does the `else` route. So it's definitely assigned on the last line, which prints `The guard nods. Welcome back, veteran.`

                Delete the whole `else` block and look at the error: **CS0165: Use of unassigned local variable 'greeting'**. On the route where the level is below 10, nothing would ever have set it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 50;
                if (health < 30)
                {
                    Console.WriteLine("Drink a potion.");
                }
                Console.WriteLine("Onwards.");
                """,
                "What does this print?",
                ["Only Onwards.", "Drink a potion. and then Onwards.", "Only Drink a potion.", "Nothing"],
                0,
                "50 < 30 is false, so the body is skipped. The last line is outside the braces, so it always runs."),
            new PredictQuestion(
                """
                int gold = 0;
                if (gold >= 5);
                {
                    Console.WriteLine("You buy a torch.");
                }
                """,
                "What does this print?",
                ["You buy a torch.", "Nothing, because gold is 0", "Error CS1002", "Error CS0029"],
                0,
                "The ; ends the if with an empty statement, so the block below isn't part of it and always runs. The compiler only warns, with CS0642."),
            new PredictQuestion(
                """
                bool isNight = false;
                if (isNight)
                    Console.WriteLine("Wolves howl.");
                    Console.WriteLine("You light a torch.");
                """,
                "What does this print?",
                ["Only You light a torch.", "Nothing", "Both lines", "Only Wolves howl."],
                0,
                "Without braces, the if controls only the next statement. The second line is indented, but it isn't part of the if."),
            new PredictQuestion(
                """
                int level = 10;
                if (level > 10)
                {
                    Console.WriteLine("You may enter.");
                }
                else
                {
                    Console.WriteLine("Come back at level 11.");
                }
                """,
                "What does this print?",
                ["Come back at level 11.", "You may enter.", "Both lines", "Nothing"],
                0,
                "10 > 10 is false, because 10 isn't more than itself, so the else block runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Drink when hurt",
                Prompt = "Add an `if (health < 30)` that prints `You drink a potion.` The health line already prints either way, so the program should print `You drink a potion.` and then `Health: 18`.",
                StarterCode = """
                    int health = 18;
                    // If health is below 30, print "You drink a potion."
                    Console.WriteLine($"Health: {health}");
                    """,
                ExpectedOutput = "You drink a potion.\nHealth: 18",
                MustContain = ["if (health < 30)"],
                Hint = "Put the if between the declaration and the health line, and the WriteLine inside its braces.",
                Solution = """
                    int health = 18;

                    if (health < 30)
                    {
                        Console.WriteLine("You drink a potion.");
                    }

                    Console.WriteLine($"Health: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A room or the stable",
                Prompt = "A room at the inn costs 1 gold. With `if` and `else`, print `You rent a room.` when the hero has at least 1 gold, and `You sleep in the stable.` otherwise. The hero has 0 gold, so it should print `You sleep in the stable.`",
                StarterCode = """
                    int gold = 0;
                    // Rent a room if gold is at least 1. Otherwise, sleep in the stable.
                    """,
                ExpectedOutput = "You sleep in the stable.",
                MustContain = ["if (", "else"],
                Hint = "At least 1 is gold >= 1. Each message goes in its own block.",
                Solution = """
                    int gold = 0;

                    if (gold >= 1)
                    {
                        Console.WriteLine("You rent a room.");
                    }
                    else
                    {
                        Console.WriteLine("You sleep in the stable.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The bool is the condition",
                Prompt = "A bool is already true or false, so `== true` adds nothing. Tidy the condition to `if (hasTorch)`. It should still print `You light the torch.`",
                StarterCode = """
                    bool hasTorch = true;

                    if (hasTorch == true)
                    {
                        Console.WriteLine("You light the torch.");
                    }
                    else
                    {
                        Console.WriteLine("It's too dark to see.");
                    }
                    """,
                ExpectedOutput = "You light the torch.",
                MustContain = ["if (hasTorch)"],
                MustNotContain = ["== true"],
                Hint = "hasTorch == true is true exactly when hasTorch is. Use the variable on its own.",
                Solution = """
                    bool hasTorch = true;

                    if (hasTorch)
                    {
                        Console.WriteLine("You light the torch.");
                    }
                    else
                    {
                        Console.WriteLine("It's too dark to see.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e4",
                Tier = ExerciseTier.Core,
                Title = "The password",
                Prompt = "The gatekeeper asks for the password. Read a line with `Console.ReadLine()`. If it's `ember`, print `The gate swings open.`, otherwise print `Wrong. Go away.` The check types `ember`.",
                StarterCode = """
                    string? answer = Console.ReadLine();
                    // Open the gate if the answer is "ember".
                    """,
                ExpectedOutput = "The gate swings open.",
                Input = ["ember"],
                MustContain = ["if (", "else"],
                Hint = "== compares strings letter by letter: answer == \"ember\".",
                Solution = """
                    string? answer = Console.ReadLine();

                    if (answer == "ember")
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("Wrong. Go away.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A value on every route",
                Prompt = "This fails with **CS0165: Use of unassigned local variable 'title'**, because `title` only gets a value when the `if` is true. Add an `else` that sets `title` to `\"Wanderer\"`, so it prints `Wanderer Ayla`.",
                StarterCode = """
                    int level = 5;
                    string title;

                    if (level >= 20)
                    {
                        title = "Champion";
                    }

                    Console.WriteLine($"{title} Ayla");
                    """,
                ExpectedOutput = "Wanderer Ayla",
                MustContain = ["else"],
                MustNotContain = ["string title ="],
                Hint = "Every route to the last line has to give title a value. The else covers the route where the level is below 20.",
                Solution = """
                    int level = 5;
                    string title;

                    if (level >= 20)
                    {
                        title = "Champion";
                    }
                    else
                    {
                        title = "Wanderer";
                    }

                    Console.WriteLine($"{title} Ayla");
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Braces save gold",
                Prompt = "Without braces, the `if` only controls the first line under it, so the hero pays for a room they didn't get. Add braces so both indented lines belong to the `if`. With 0 gold, it should print only `Gold: 0`.",
                StarterCode = """
                    int gold = 0;

                    if (gold >= 1)
                        Console.WriteLine("You rent a room.");
                        gold -= 1;

                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 0",
                MustContain = ["gold -= 1;"],
                Hint = "Put a { on its own line after the if and a } after gold -= 1;.",
                Solution = """
                    int gold = 0;

                    if (gold >= 1)
                    {
                        Console.WriteLine("You rent a room.");
                        gold -= 1;
                    }

                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Buy a potion",
                Prompt = """
                    A potion costs `PotionPrice`. If the hero can afford one, take the gold, add a potion and print `You buy a potion.` Otherwise, print how much more gold they need, worked out with `PotionPrice - gold`.

                    The hero has 18 gold, so it should print `You need 7 more gold.` and then `Gold: 18, potions: 2`.
                    """,
                StarterCode = """
                    int gold = 18;
                    int potions = 2;
                    const int PotionPrice = 25;
                    // Buy a potion if you can afford it. Otherwise, say how much more gold you need.
                    Console.WriteLine($"Gold: {gold}, potions: {potions}");
                    """,
                ExpectedOutput = "You need 7 more gold.\nGold: 18, potions: 2",
                MustContain = ["else", "PotionPrice - gold"],
                MustNotContain = ["7"],
                Hint = "The if block changes gold and potions and prints one line. The else block prints the other line, with PotionPrice - gold inside the interpolation.",
                Solution = """
                    int gold = 18;
                    int potions = 2;
                    const int PotionPrice = 25;

                    if (gold >= PotionPrice)
                    {
                        gold -= PotionPrice;
                        potions++;
                        Console.WriteLine("You buy a potion.");
                    }
                    else
                    {
                        Console.WriteLine($"You need {PotionPrice - gold} more gold.");
                    }

                    Console.WriteLine($"Gold: {gold}, potions: {potions}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Parse or complain",
                Prompt = "`int.TryParse` gives back a bool, so it can be the condition of an `if`. Read a line, and print `You have {gold} gold.` when it's a whole number, or `That's not a number.` when it isn't. The check types `forty`, so it should print `That's not a number.`",
                StarterCode = """
                    string? text = Console.ReadLine();
                    // If text is a whole number, say how much gold. Otherwise, say it isn't a number.
                    """,
                ExpectedOutput = "That's not a number.",
                Input = ["forty"],
                MustContain = ["int.TryParse(", "else"],
                Hint = "if (int.TryParse(text, out int gold)) runs its body only when the parse worked, and gold holds the number there.",
                Solution = """
                    string? text = Console.ReadLine();

                    if (int.TryParse(text, out int gold))
                    {
                        Console.WriteLine($"You have {gold} gold.");
                    }
                    else
                    {
                        Console.WriteLine("That's not a number.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Level up",
                Prompt = """
                    The hero earns 40 XP from a quest. If `xp` has reached `xpToNext`, the hero goes up a level: keep the leftover XP, make the next level need 10% more XP (whole numbers only), add 1 to `level` and print `Level up! You are now level {level}.`

                    The last line prints the XP either way. It should print `Level up! You are now level 2.` and then `XP: 15/181`.
                    """,
                StarterCode = """
                    int level = 1;
                    int xp = 140;
                    int xpToNext = 165;
                    const int QuestReward = 40;

                    xp += QuestReward;
                    // If xp has reached xpToNext, level up.
                    Console.WriteLine($"XP: {xp}/{xpToNext}");
                    """,
                ExpectedOutput = "Level up! You are now level 2.\nXP: 15/181",
                MustContain = ["if ("],
                MustNotContain = ["181", "15/"],
                Hint = "Order matters. Take xpToNext away from xp before you raise xpToNext, or you'll subtract the new, bigger number. xpToNext * 110 / 100 adds 10% with ints.",
                Solution = """
                    int level = 1;
                    int xp = 140;
                    int xpToNext = 165;
                    const int QuestReward = 40;

                    xp += QuestReward;
                    if (xp >= xpToNext)
                    {
                        xp -= xpToNext;
                        xpToNext = xpToNext * 110 / 100;
                        level++;
                        Console.WriteLine($"Level up! You are now level {level}.");
                    }

                    Console.WriteLine($"XP: {xp}/{xpToNext}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.1.d1",
                Prompt = "The hero has no key, so this should print only `You move on.` Instead, the chest opens too. The compiler warns **CS0642: Possible mistaken empty statement**.",
                BrokenCode = """
                    bool hasKey = false;

                    if (hasKey);
                    {
                        Console.WriteLine("The chest creaks open.");
                    }

                    Console.WriteLine("You move on.");
                    """,
                ExpectedOutput = "You move on.",
                Hint = "Look at the end of the if line. What does a ; do there?",
                Solution = """
                    bool hasKey = false;

                    if (hasKey)
                    {
                        Console.WriteLine("The chest creaks open.");
                    }

                    Console.WriteLine("You move on.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.1.d2",
                Prompt = "Should print `You have fallen.` The compiler says **CS0029: Cannot implicitly convert type 'int' to 'bool'**.",
                BrokenCode = """
                    int health = 0;

                    if (health)
                    {
                        Console.WriteLine("You fight on.");
                    }
                    else
                    {
                        Console.WriteLine("You have fallen.");
                    }
                    """,
                ExpectedOutput = "You have fallen.",
                Hint = "An int is never true or false in C#. What question about health decides whether you fight on?",
                Solution = """
                    int health = 0;

                    if (health > 0)
                    {
                        Console.WriteLine("You fight on.");
                    }
                    else
                    {
                        Console.WriteLine("You have fallen.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does the body of `if (gold >= 10)` run?",
                null,
                ["Only when gold is 10 or more", "Always", "Only when gold is exactly 10", "Only when gold is less than 10"],
                0,
                "The body runs when the condition is true, and gold >= 10 is true for 10 and anything above."),
            new QuizQuestion(
                "With an `if` and an `else`, how many of the two blocks run?",
                null,
                ["Exactly one", "Both", "Neither, unless you add a third block", "It depends on the semicolons"],
                0,
                "The if block runs when the condition is true and the else block when it's false, so it's always exactly one."),
            new QuizQuestion(
                "Why is `if (health)` an error when health is an int?",
                null,
                ["The condition must be a bool, and numbers are never true or false in C#", "health needs to be a double", "An if needs a semicolon after the brackets", "The brackets should be braces"],
                0,
                "That's CS0029. Write the question you mean, such as health > 0."),
            new QuizQuestion(
                "What does a `;` straight after `if (x > 0)` do?",
                null,
                ["It ends the if with an empty statement, so the block below always runs", "Nothing, because it's ignored", "It's required", "It makes the if run twice"],
                0,
                "The compiler warns with CS0642, but the program still runs the wrong way."),
            new QuizQuestion(
                "Which is the clearest way to test a bool called `isPoisoned`?",
                null,
                ["if (isPoisoned)", "if (isPoisoned == true)", "if (isPoisoned = true)", "if (isPoisoned != false)"],
                0,
                "A bool is already a condition. The = version is a bug: it stores true and always runs the body."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.1.c1", "What does an if statement do?", "It runs its body only when its condition, a bool, is true. Then the program carries on after it."),
            new RecapCard("1.7.1.c2", "What does else add?", "A block that runs when the condition is false. Exactly one of the two blocks runs."),
            new RecapCard("1.7.1.c3", "Why always use braces with if?", "Without them, an if controls only the next statement, and the indentation can make it look like more."),
            new RecapCard("1.7.1.c4", "A variable set inside an if is read after it: CS0165. Why?", "On some route it never got a value. Give it a value in every branch, or before the if."),
        ],
    };

    private static LessonContent ElseIfChains() => new()
    {
        LessonId = "1.7.2",
        Concept = """
            `if` and `else` choose between two paths. Often there are more than two. In a fight, the state line describes your health in words: steady, bruised, bleeding or barely standing. That's four answers to one question, and an **`else if` chain** picks one of them:

            ```
            if (percent >= 75)
            {
                state = "steady";
            }
            else if (percent >= 50)
            {
                state = "bruised";
            }
            else if (percent >= 25)
            {
                state = "bleeding";
            }
            else
            {
                state = "barely standing";
            }
            ```

            Picture a healer at camp checking a wounded traveller. Is the wound deep? Stitch it. If not, is it dirty? Clean it. If not, is it bruised? Cool it. Otherwise, send them on their way. She stops at the first yes. She doesn't go on to clean a wound she has just stitched.

            **How it runs.** The conditions are tested from the top, one at a time. The first one that's true wins: its block runs, and the rest of the chain is skipped, even if later conditions would be true as well. If none is true, the final `else` runs. Without a final `else`, nothing runs at all.

            **Order matters.** Because the first match wins, put the narrowest test first. `percent >= 75` must come before `percent >= 50`, because every value that's at least 75 is also at least 50. Swap them, and 90 lands in "bruised", while the "steady" block can never run. The compiler doesn't spot that. It's a logic error, and it's up to you to catch it.

            **Earlier tests narrow later ones.** By the time the chain reaches `else if (percent >= 50)`, it already knows `percent` is below 75, or the first block would have run. So there's no need to write `percent >= 50 && percent < 75`. Leaving the upper limit out is shorter, and it's one less number to get wrong.

            **Edges.** Most chain bugs live at the boundaries. Decide which side each threshold belongs to, choose `>` or `>=` to match, and test the exact boundary values: 74, 75 and 76.

            **A chain or separate ifs?** In a chain, at most one block runs. Separate `if` statements are each checked on their own, so several can run. Use a chain when the answers exclude each other (a hero is in exactly one level band) and separate `if`s when several things can be true at once (a hero can have a key and a torch).

            **`else if` isn't a new keyword.** It's an `else` whose statement happens to be another `if`. C# has no `elseif` written as one word, and a plain `else` always comes last.

            **Common errors:**

            - Tests in the wrong order, so a block can never run. It compiles, so test it.
            - Off-by-one boundaries: `>` where you meant `>=`.
            - A plain `else` before an `else if`: the compiler reports that `else` cannot start a statement.
            - **CS0165**: a variable set in every branch but one, or in a chain with no final `else`.
            """,
        UnderTheHood = """
            There's no special "chain" in the compiler. `else if` is an `else` whose statement is an `if`, so this:

            ```
            if (a) { X } else if (b) { Y } else { Z }
            ```

            is exactly the same as this, with more braces:

            ```
            if (a) { X } else { if (b) { Y } else { Z } }
            ```

            A chain is a staircase of if/else pairs, written flat so it's easier to read. The syntax tree shows the staircase: each `else` holds the next `if` inside it.

            The compiled code is a ladder of tests. Test a, and if it's false, jump to the test for b. If that's false, jump to Z. Each block ends with a jump past the rest of the chain. So the last branch is the slowest to reach, because every test above it runs first. With a handful of tests that doesn't matter, but it's one reason a long chain comparing one value with many constants is often better as a `switch` (lesson 1.7.5), which can sometimes jump straight to the right case.

            The compiler never reorders your tests. A condition can have side effects, such as calling a method that prints or changes something, and "the first match wins" is part of what your code means. Moving a test would change the program.

            The compiler also doesn't reason about ranges in an `if` chain, so it won't tell you that `percent >= 50` hides a later `percent >= 75`. Switch expressions with patterns are different: there, the compiler does check, and lesson 1.7.7 shows it catching exactly this kind of mistake.
            """,
        Examples =
        [
            new WorkedExample(
                "Health in plain words",
                """
                int health = 41;
                int maxHealth = 120;
                int percent = health * 100 / maxHealth;

                string state;
                if (percent >= 75)
                {
                    state = "steady";
                }
                else if (percent >= 50)
                {
                    state = "bruised";
                }
                else if (percent >= 25)
                {
                    state = "bleeding";
                }
                else
                {
                    state = "barely standing";
                }

                Console.WriteLine($"Health {health}/{maxHealth}: you are {state}.");
                """,
                """
                - `health * 100 / maxHealth` is 4100 / 120, which is 34 with integer division (lesson 1.4.2).
                - 34 isn't at least 75, or at least 50, but it is at least 25. So the third block runs and the chain stops there.
                - Every route through the chain sets `state`, including the final `else`, so the compiler is happy to let you read it afterwards.

                It prints `Health 41/120: you are bleeding.` Try 120, 90, 60 and 10 for health, and predict each answer before you run it.
                """),
            new WorkedExample(
                "A drop table",
                """
                int roll = 934; // a roll from 0 to 999; unit 5.6 makes real ones

                string drop;
                if (roll < 700)
                {
                    drop = "coins or trade goods";
                }
                else if (roll < 920)
                {
                    drop = "a common item";
                }
                else if (roll < 985)
                {
                    drop = "an uncommon item";
                }
                else if (roll < 999)
                {
                    drop = "a rare item";
                }
                else
                {
                    drop = "an epic item";
                }

                Console.WriteLine($"Roll {roll}: {drop}.");
                """,
                """
                This is the drop table for a normal enemy, with chances out of 1,000.

                - Rolls 0 to 699 give coins or goods: 700 rolls, 70%.
                - 700 to 919 give a common item: 220 rolls, 22%. The test only says `roll < 920`, because anything below 700 was caught by the first test.
                - 920 to 984 give an uncommon item (6.5%), 985 to 998 a rare one (1.4%), and only 999 an epic one (0.1%).

                934 falls through the first two tests and stops at the third: `Roll 934: an uncommon item.` Try 0, 699, 700, 998 and 999.
                """),
            new WorkedExample(
                "A chain or separate ifs",
                """
                int level = 15;

                Console.WriteLine("Separate ifs:");
                if (level >= 5)
                {
                    Console.WriteLine("  You can ride a horse.");
                }
                if (level >= 10)
                {
                    Console.WriteLine("  You can train a talent.");
                }

                Console.WriteLine("One chain:");
                if (level >= 10)
                {
                    Console.WriteLine("  Veteran");
                }
                else if (level >= 5)
                {
                    Console.WriteLine("  Adventurer");
                }
                else
                {
                    Console.WriteLine("  Novice");
                }
                """,
                """
                The same level goes through two different shapes.

                - The two separate `if`s are unrelated. Level 15 passes both, so both lines print: the hero has both abilities.
                - The chain gives one rank. 15 passes the first test, so it prints `  Veteran` and skips the rest, even though 15 is also at least 5.

                Use separate ifs for things that can all be true, and a chain for one answer out of several.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 60;
                if (health > 50)
                {
                    Console.WriteLine("Healthy");
                }
                else if (health > 25)
                {
                    Console.WriteLine("Hurt");
                }
                else
                {
                    Console.WriteLine("Critical");
                }
                """,
                "What does this print?",
                ["Healthy", "Healthy, then Hurt", "Hurt", "Critical"],
                0,
                "60 > 50 is true, so the first block runs and the chain stops. 60 > 25 is true too, but it's never tested."),
            new PredictQuestion(
                """
                int level = 30;
                if (level >= 10)
                {
                    Console.WriteLine("Bronze");
                }
                else if (level >= 20)
                {
                    Console.WriteLine("Silver");
                }
                else if (level >= 30)
                {
                    Console.WriteLine("Gold");
                }
                """,
                "What does this print?",
                ["Bronze", "Gold", "Bronze, Silver and Gold", "Silver"],
                0,
                "The first test is the widest, so it catches every level from 10 up. Silver and Gold can never be reached: the tests are in the wrong order."),
            new PredictQuestion(
                """
                int gold = 0;
                if (gold > 100)
                {
                    Console.WriteLine("Rich");
                }
                else if (gold > 0)
                {
                    Console.WriteLine("Getting by");
                }
                Console.WriteLine("Done");
                """,
                "What does this print?",
                ["Only Done", "Getting by, then Done", "Rich, then Done", "An error, because there's no else"],
                0,
                "Neither test is true for 0, and there's no final else, so nothing in the chain runs. A final else is optional."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Three states",
                Prompt = "Use `if`, `else if` and `else` to print `Steady` when `health` is 70 or more, `Wounded` when it's 30 or more, and `Critical` otherwise. Health is 45, so it should print `Wounded`.",
                StarterCode = """
                    int health = 45;
                    // Print Steady, Wounded or Critical.
                    """,
                ExpectedOutput = "Wounded",
                MustContain = ["else if"],
                Hint = "Test 70 first. By the time you test 30, you already know health is below 70.",
                Solution = """
                    int health = 45;

                    if (health >= 70)
                    {
                        Console.WriteLine("Steady");
                    }
                    else if (health >= 30)
                    {
                        Console.WriteLine("Wounded");
                    }
                    else
                    {
                        Console.WriteLine("Critical");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Which zone?",
                Prompt = "Set `zone` with a chain: `Greenwood` for levels up to 5, `Ashen Hills` for levels 6 to 12, and `Cinder Peaks` for 13 and up. The hero is level 9, so it should print `Level 9: Ashen Hills`.",
                StarterCode = """
                    int level = 9;
                    string zone;
                    // Set zone with if, else if and else.
                    Console.WriteLine($"Level {level}: {zone}");
                    """,
                ExpectedOutput = "Level 9: Ashen Hills",
                MustContain = ["else if"],
                Hint = "level <= 5 first, then level <= 12. Anything left over is 13 or more, so it can go in the else.",
                Solution = """
                    int level = 9;
                    string zone;

                    if (level <= 5)
                    {
                        zone = "Greenwood";
                    }
                    else if (level <= 12)
                    {
                        zone = "Ashen Hills";
                    }
                    else
                    {
                        zone = "Cinder Peaks";
                    }

                    Console.WriteLine($"Level {level}: {zone}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Fix the order",
                Prompt = "Hunters with 50 or more kills are `Slayer`, with 10 or more `Hunter`, and the rest `Novice`. This hero has 64 kills but is called `Hunter`. Reorder the tests so it prints `Slayer`.",
                StarterCode = """
                    int kills = 64;

                    if (kills >= 10)
                    {
                        Console.WriteLine("Hunter");
                    }
                    else if (kills >= 50)
                    {
                        Console.WriteLine("Slayer");
                    }
                    else
                    {
                        Console.WriteLine("Novice");
                    }
                    """,
                ExpectedOutput = "Slayer",
                MustContain = ["else if"],
                Hint = "Every count of 50 or more is also 10 or more, so the 10 test catches it first. Which test is narrower?",
                Solution = """
                    int kills = 64;

                    if (kills >= 50)
                    {
                        Console.WriteLine("Slayer");
                    }
                    else if (kills >= 10)
                    {
                        Console.WriteLine("Hunter");
                    }
                    else
                    {
                        Console.WriteLine("Novice");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Which way?",
                Prompt = "Read a direction. Print `The old mill` for `north`, `The river ford` for `east`, `Wolf Hollow` for `west`, and `You can't go that way.` for anything else. The check types `west`.",
                StarterCode = """
                    string? direction = Console.ReadLine();
                    // Print the place in that direction.
                    """,
                ExpectedOutput = "Wolf Hollow",
                Input = ["west"],
                MustContain = ["else if"],
                Hint = "One test per direction, each comparing direction with == and a string, and a final else for everything else.",
                Solution = """
                    string? direction = Console.ReadLine();

                    if (direction == "north")
                    {
                        Console.WriteLine("The old mill");
                    }
                    else if (direction == "east")
                    {
                        Console.WriteLine("The river ford");
                    }
                    else if (direction == "west")
                    {
                        Console.WriteLine("Wolf Hollow");
                    }
                    else
                    {
                        Console.WriteLine("You can't go that way.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Drop the extra checks",
                Prompt = "This chain works, but it checks upper limits the earlier tests already rule out. Remove every `&&` part, so each test is a single comparison. It should still print `Bruised`.",
                StarterCode = """
                    int health = 64;

                    if (health >= 75)
                    {
                        Console.WriteLine("Steady");
                    }
                    else if (health >= 50 && health < 75)
                    {
                        Console.WriteLine("Bruised");
                    }
                    else if (health >= 25 && health < 50)
                    {
                        Console.WriteLine("Bleeding");
                    }
                    else
                    {
                        Console.WriteLine("Barely standing");
                    }
                    """,
                ExpectedOutput = "Bruised",
                MustNotContain = ["&&"],
                Hint = "To reach the second test, health >= 75 must have been false, so health < 75 is already known.",
                Solution = """
                    int health = 64;

                    if (health >= 75)
                    {
                        Console.WriteLine("Steady");
                    }
                    else if (health >= 50)
                    {
                        Console.WriteLine("Bruised");
                    }
                    else if (health >= 25)
                    {
                        Console.WriteLine("Bleeding");
                    }
                    else
                    {
                        Console.WriteLine("Barely standing");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "XP by level difference",
                Prompt = """
                    A kill's XP depends on how many levels the enemy is above the hero:

                    - 3 or more above: 30 XP
                    - 1 or 2 above: 25 XP
                    - the same level: 20 XP
                    - 1 or 2 below: 15 XP
                    - 3 or more below: 5 XP

                    Set `xp` with a chain on `difference` and print `XP: {xp}`. The enemy is 2 levels below the hero, so it should print `XP: 15`.
                    """,
                StarterCode = """
                    int heroLevel = 12;
                    int enemyLevel = 10;
                    int difference = enemyLevel - heroLevel;
                    // Set xp from difference, then print it.
                    """,
                ExpectedOutput = "XP: 15",
                MustContain = ["else if"],
                Hint = "Go from the top down: difference >= 3, then >= 1, then == 0, then >= -2, and the else catches the rest.",
                Solution = """
                    int heroLevel = 12;
                    int enemyLevel = 10;
                    int difference = enemyLevel - heroLevel;
                    int xp;

                    if (difference >= 3)
                    {
                        xp = 30;
                    }
                    else if (difference >= 1)
                    {
                        xp = 25;
                    }
                    else if (difference == 0)
                    {
                        xp = 20;
                    }
                    else if (difference >= -2)
                    {
                        xp = 15;
                    }
                    else
                    {
                        xp = 5;
                    }

                    Console.WriteLine($"XP: {xp}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Not a chain",
                Prompt = "The hero has a key and a torch, so both lines should print: `You unlock the door.` and `Your torch lights the hall.` The chain only lets one through. Make them two separate `if` statements, with no `else`.",
                StarterCode = """
                    bool hasKey = true;
                    bool hasTorch = true;

                    if (hasKey)
                    {
                        Console.WriteLine("You unlock the door.");
                    }
                    else if (hasTorch)
                    {
                        Console.WriteLine("Your torch lights the hall.");
                    }
                    """,
                ExpectedOutput = "You unlock the door.\nYour torch lights the hall.",
                MustNotContain = ["else"],
                Hint = "A key and a torch don't exclude each other, so each check should stand on its own.",
                Solution = """
                    bool hasKey = true;
                    bool hasTorch = true;

                    if (hasKey)
                    {
                        Console.WriteLine("You unlock the door.");
                    }

                    if (hasTorch)
                    {
                        Console.WriteLine("Your torch lights the hall.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Right on the edge",
                Prompt = "A same-level attack roll runs from 0 to 99. It misses below 25, hits from 25 to 94, and is a critical hit from 95. A roll of exactly 95 prints `Hit.` here, because the boundaries are wrong. Fix them so it prints `Critical hit!`",
                StarterCode = """
                    int roll = 95;

                    if (roll > 95)
                    {
                        Console.WriteLine("Critical hit!");
                    }
                    else if (roll > 25)
                    {
                        Console.WriteLine("Hit.");
                    }
                    else
                    {
                        Console.WriteLine("Miss.");
                    }
                    """,
                ExpectedOutput = "Critical hit!",
                MustContain = [">= 95", ">= 25"],
                Hint = "95 belongs to the critical band and 25 to the hit band. > leaves the boundary value out.",
                Solution = """
                    int roll = 95;

                    if (roll >= 95)
                    {
                        Console.WriteLine("Critical hit!");
                    }
                    else if (roll >= 25)
                    {
                        Console.WriteLine("Hit.");
                    }
                    else
                    {
                        Console.WriteLine("Miss.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e9",
                Tier = ExerciseTier.Challenge,
                Title = "A drop table you can tune",
                Prompt = """
                    The chances for a drop, out of 1,000, are stored as constants. Write a chain that sets `drop` to `coins or trade goods`, `a common item`, `an uncommon item`, `a rare item` or `an epic item`, then prints `Roll {roll}: {drop}.`

                    Don't type the boundaries as numbers. Build each one by adding up the chances, such as `CoinChance + CommonChance`, so changing one chance moves every boundary after it. The roll is 997, so it should print `Roll 997: a rare item.`
                    """,
                StarterCode = """
                    const int CoinChance = 700;
                    const int CommonChance = 220;
                    const int UncommonChance = 65;
                    const int RareChance = 14;
                    int roll = 997;
                    // Set drop with a chain, then print it.
                    """,
                ExpectedOutput = "Roll 997: a rare item.",
                MustContain = ["CoinChance + CommonChance"],
                MustNotContain = ["920", "985", "999"],
                Hint = "Rolls below CoinChance are coins. Rolls below CoinChance + CommonChance (but not below CoinChance, or the first test would have caught them) are common, and so on. Whatever is left is epic.",
                Solution = """
                    const int CoinChance = 700;
                    const int CommonChance = 220;
                    const int UncommonChance = 65;
                    const int RareChance = 14;
                    int roll = 997;

                    string drop;
                    if (roll < CoinChance)
                    {
                        drop = "coins or trade goods";
                    }
                    else if (roll < CoinChance + CommonChance)
                    {
                        drop = "a common item";
                    }
                    else if (roll < CoinChance + CommonChance + UncommonChance)
                    {
                        drop = "an uncommon item";
                    }
                    else if (roll < CoinChance + CommonChance + UncommonChance + RareChance)
                    {
                        drop = "a rare item";
                    }
                    else
                    {
                        drop = "an epic item";
                    }

                    Console.WriteLine($"Roll {roll}: {drop}.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.2.d1",
                Prompt = "A hero on 90% health should be `Steady`, but this prints `Bleeding`. Every branch after the first one can never run.",
                BrokenCode = """
                    int percent = 90;

                    if (percent >= 25)
                    {
                        Console.WriteLine("Bleeding");
                    }
                    else if (percent >= 50)
                    {
                        Console.WriteLine("Bruised");
                    }
                    else if (percent >= 75)
                    {
                        Console.WriteLine("Steady");
                    }
                    else
                    {
                        Console.WriteLine("Barely standing");
                    }
                    """,
                ExpectedOutput = "Steady",
                Hint = "The first true test wins. Put the narrowest test, the highest threshold, at the top.",
                Solution = """
                    int percent = 90;

                    if (percent >= 75)
                    {
                        Console.WriteLine("Steady");
                    }
                    else if (percent >= 50)
                    {
                        Console.WriteLine("Bruised");
                    }
                    else if (percent >= 25)
                    {
                        Console.WriteLine("Bleeding");
                    }
                    else
                    {
                        Console.WriteLine("Barely standing");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.2.d2",
                Prompt = "Should print `The merchant nods.` It doesn't compile: the compiler reports that `else` cannot start a statement.",
                BrokenCode = """
                    int gold = 40;

                    if (gold >= 100)
                    {
                        Console.WriteLine("The merchant bows deeply.");
                    }
                    else
                    {
                        Console.WriteLine("The merchant ignores you.");
                    }
                    else if (gold >= 10)
                    {
                        Console.WriteLine("The merchant nods.");
                    }
                    """,
                ExpectedOutput = "The merchant nods.",
                Hint = "A plain else ends the chain, so nothing can follow it. Where does the catch-all belong?",
                Solution = """
                    int gold = 40;

                    if (gold >= 100)
                    {
                        Console.WriteLine("The merchant bows deeply.");
                    }
                    else if (gold >= 10)
                    {
                        Console.WriteLine("The merchant nods.");
                    }
                    else
                    {
                        Console.WriteLine("The merchant ignores you.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In an if / else if / else chain, how many blocks run?",
                null,
                ["Exactly one: the first whose condition is true, or the else", "Every block whose condition is true", "All of them, in order", "Only the else"],
                0,
                "The chain stops at the first true condition. If none is true, the final else runs."),
            new QuizQuestion(
                "Why must `health >= 75` come before `health >= 50` in a chain?",
                null,
                ["The first true test wins, so the narrower test must come first", "C# requires bigger numbers first", "It makes the program faster", "It doesn't matter"],
                0,
                "Every value that's at least 75 is also at least 50. With 50 first, the 75 block could never run."),
            new QuizQuestion(
                "In `if (h >= 75) { ... } else if (h >= 50) { ... }`, what do you know about h inside the second block?",
                null,
                ["It's at least 50 and less than 75", "It's at least 75", "Nothing at all", "It's less than 50"],
                0,
                "To reach the second test, the first must have been false, so h is below 75."),
            new QuizQuestion(
                "What's the difference between two separate `if`s and an `if` with an `else if`?",
                null,
                ["Separate ifs can both run; in a chain, at most one block runs", "There's no difference", "Separate ifs are an error", "A chain tests every condition"],
                0,
                "Use a chain for one answer out of several, and separate ifs for things that can all be true."),
            new QuizQuestion(
                "What is `else if` in C#?",
                null,
                ["An else whose statement is another if", "One keyword written as two words", "The same as elseif", "A kind of switch"],
                0,
                "That's why a chain behaves exactly like nested if/else pairs."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.2.c1", "How does an else if chain decide?", "From the top. The first true condition's block runs and the rest are skipped. The final else runs if none was true."),
            new RecapCard("1.7.2.c2", "Why does order matter in a chain?", "The first match wins. Put narrower tests (health >= 75) before wider ones (health >= 50), or the narrow ones never run."),
            new RecapCard("1.7.2.c3", "A chain or separate ifs?", "A chain when the answers exclude each other. Separate ifs when several can be true at once."),
            new RecapCard("1.7.2.c4", "Where do chain bugs hide?", "At the boundaries. Choose > or >= on purpose and test the values on each side of every threshold."),
        ],
    };

    private static LessonContent NestedConditions() => new()
    {
        LessonId = "1.7.3",
        Concept = """
            The body of an `if` can hold any statements, including another `if`. That's a **nested condition**: a second question that's only asked once the first has been answered.

            ```
            if (hasKey)
            {
                Console.WriteLine("The key turns in the lock.");
                if (level >= 10)
                {
                    Console.WriteLine("You step into the crypt.");
                }
                else
                {
                    Console.WriteLine("A cold voice whispers: not yet.");
                }
            }
            else
            {
                Console.WriteLine("The door is locked.");
            }
            ```

            Think of a conversation with a quest-giver. "Did you find my brother?" If you say yes, she asks, "Was he alive?", and the story splits again. If you say no, that second question never comes up. Nesting is how a program asks follow-up questions.

            **How it runs.** The inner `if` is only reached when the outer condition lets execution in. Then it's an ordinary `if`, with its own condition and its own `else`. Each level of nesting is indented by four more spaces, so you can see at a glance which block you're in.

            **The dangling else.** Without braces, which `if` does an `else` belong to? The rule is: **the nearest `if` before it that doesn't already have an `else`**, whatever the indentation says.

            ```
            if (shopOpen)
                if (gold >= 5)
                    Console.WriteLine("You buy a torch.");
            else
                Console.WriteLine("The shop is closed.");
            ```

            The `else` is lined up with `if (shopOpen)`, but it belongs to `if (gold >= 5)`. When the shop is closed, nothing prints at all. It compiles, so nothing warns you. Braces on every `if` make the dangling else impossible.

            **Nest or combine?** When an outer `if` contains only an inner `if`, with nothing else at either level, the two can be joined with `&&`:

            ```
            if (isNight && inForest)
            {
                Console.WriteLine("Wolves circle the camp.");
            }
            ```

            Keep them nested when the outer level does more: prints something first, has its own `else`, or runs several inner checks.

            **Don't go too deep.** Two levels are fine. Four levels push the main work far to the right, and it gets hard to tell which `else` answers which question. This shape is called **arrow code**, after the arrow its indentation draws. Three cures: join conditions with `&&`, turn the nesting into an `else if` chain, or handle the problem cases first with guard clauses (lesson 1.7.8). In unit 1.9, methods give you a fourth.

            **Count the routes.** An `if`/`else` inside each branch of another `if`/`else` gives four routes. Check that every route does the right thing, and that every route gives a value to any variable you read afterwards, or you'll meet **CS0165** again.

            **Common errors:**

            - The dangling `else`: it compiles and does the wrong thing.
            - **CS1513: } expected**: a missing brace, easy to lose when blocks are nested.
            - **CS0165**: a variable set on some routes but not all of them.
            """,
        UnderTheHood = """
            The grammar of C# says an `if` controls one **embedded statement**, and a block in braces counts as one statement. Since an `if` statement is also a statement, it can be the embedded statement of another `if`. Nothing special was added for nesting: it falls out of the grammar.

            That's also where the dangling else comes from. In `if (a) if (b) X; else Y;` the parser could, in theory, attach the `else` to either `if`. The C# language specification settles it: an `else` part belongs to the lexically nearest preceding `if` that's allowed to have it. The parser simply reads on, and the inner `if` is still open when the `else` arrives. C, C++, Java and JavaScript all follow the same rule.

            Nesting has no run-time cost of its own. `if (a) { if (b) { X } }` and `if (a && b) { X }` both become two conditional jumps that skip X when either test fails, because `&&` is made of jumps too (lesson 1.4.7). Choose between them for readability, not speed.

            The compiler's flow analysis treats nested routes the same way as single ones. For a variable read after the outer `if`, it follows every combination of branches. One inner `if` without an `else` is enough to leave a route where nothing was assigned, and that's CS0165.

            Missing braces in deep nesting tend to produce errors far from the real mistake. The parser pairs each `}` with the nearest open `{`, so one missing `}` shifts every pairing after it, and the complaint (often **CS1513: } expected**) only arrives at the end of the file. When that happens, start from the top and match the braces level by level. Consistent indentation makes a missing one stand out.
            """,
        Examples =
        [
            new WorkedExample(
                "The crypt door",
                """
                bool hasKey = true;
                int level = 8;
                const int CryptLevel = 10;

                if (hasKey)
                {
                    Console.WriteLine("The key turns in the lock.");
                    if (level >= CryptLevel)
                    {
                        Console.WriteLine("You step into the crypt.");
                    }
                    else
                    {
                        Console.WriteLine($"A cold voice whispers: come back at level {CryptLevel}.");
                    }
                }
                else
                {
                    Console.WriteLine("The door is locked.");
                }
                """,
                """
                - The outer `if` asks about the key. The hero has it, so the outer body runs and prints `The key turns in the lock.`
                - Inside, the inner `if` asks about the level. 8 is below 10, so its `else` prints `A cold voice whispers: come back at level 10.`
                - The outer `else` belongs to `if (hasKey)` and is skipped.

                There are three routes: no key, key but too low, and key and high enough. Make `hasKey` false and see the level never being checked.
                """),
            new WorkedExample(
                "The dangling else",
                """
                bool shopOpen = false;
                int gold = 12;

                if (shopOpen)
                    if (gold >= 5)
                        Console.WriteLine("You buy a torch.");
                else
                    Console.WriteLine("The shop is closed.");

                Console.WriteLine("You walk on.");
                """,
                """
                The indentation says the `else` answers `if (shopOpen)`. It doesn't. It belongs to the nearest unfinished `if`, which is `if (gold >= 5)`.

                The shop is closed, so the outer `if` skips everything inside it, and the `else` is inside it. Only `You walk on.` prints, although the shop is closed.

                Fix it by giving both `if`s braces and putting the `else` after the outer `}`. Then it prints `The shop is closed.` as intended.
                """),
            new WorkedExample(
                "Nested, or joined with &&",
                """
                bool isNight = true;
                bool inForest = true;

                if (isNight)
                {
                    if (inForest)
                    {
                        Console.WriteLine("Nested: wolves circle the camp.");
                    }
                }

                if (isNight && inForest)
                {
                    Console.WriteLine("Joined: wolves circle the camp.");
                }
                """,
                """
                Both `if`s express the same rule, and both lines print.

                The nested version has nothing at the outer level except the inner `if`: no message, no `else`. When that's true, `&&` says the same thing in one line, and readers see the whole rule at once.

                Now add an `else` to the outer `if`, printing `The sun is up.` The joined version can't say that, because it can't tell "it's day" apart from "it's night, but not in the forest". That's when nesting earns its place.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 10;
                bool hasPotion = false;
                if (health < 30)
                {
                    if (hasPotion)
                    {
                        Console.WriteLine("You drink a potion.");
                    }
                    else
                    {
                        Console.WriteLine("You have nothing to drink!");
                    }
                }
                else
                {
                    Console.WriteLine("You feel fine.");
                }
                """,
                "What does this print?",
                ["You have nothing to drink!", "You drink a potion.", "You feel fine.", "Nothing"],
                0,
                "10 < 30 lets execution into the outer block. There, hasPotion is false, so the inner else runs."),
            new PredictQuestion(
                """
                bool a = false;
                bool b = true;
                if (a)
                    if (b)
                        Console.WriteLine("One");
                else
                    Console.WriteLine("Two");
                Console.WriteLine("Three");
                """,
                "What does this print?",
                ["Only Three", "Two, then Three", "One, then Three", "An error"],
                0,
                "The else belongs to if (b), the nearest if, so it's inside if (a). a is false, so everything inside is skipped."),
            new PredictQuestion(
                """
                int level = 15;
                bool hasMount = false;
                if (level >= 10)
                {
                    Console.WriteLine("You may travel the high road.");
                    if (hasMount)
                    {
                        Console.WriteLine("You ride.");
                    }
                }
                Console.WriteLine("You set off.");
                """,
                "What does this print?",
                ["You may travel the high road., then You set off.", "Only You set off.", "All three lines", "You may travel the high road., You ride."],
                0,
                "The outer condition is true, so its first line prints. The inner if is false and has no else. The last line is outside both."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The vault",
                Prompt = "Inside the `if (hasKey)` block, after the first line, add a nested `if`/`else`: print `You enter the vault.` when `level >= 15`, and `The vault guardian blocks the way.` otherwise. The hero has the key and is level 12, so it should print `The key turns.` and then `The vault guardian blocks the way.`",
                StarterCode = """
                    bool hasKey = true;
                    int level = 12;

                    if (hasKey)
                    {
                        Console.WriteLine("The key turns.");
                        // Add a nested if and else here.
                    }
                    else
                    {
                        Console.WriteLine("The vault is locked.");
                    }
                    """,
                ExpectedOutput = "The key turns.\nThe vault guardian blocks the way.",
                MustContain = ["level >= 15"],
                Hint = "Write a complete if/else inside the outer braces, indented four more spaces.",
                Solution = """
                    bool hasKey = true;
                    int level = 12;

                    if (hasKey)
                    {
                        Console.WriteLine("The key turns.");
                        if (level >= 15)
                        {
                            Console.WriteLine("You enter the vault.");
                        }
                        else
                        {
                            Console.WriteLine("The vault guardian blocks the way.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("The vault is locked.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Join them",
                Prompt = "The outer `if` holds nothing but the inner one. Rewrite the two as a single `if` with `isAlive && hasArrows`. It should still print `You loose an arrow.`",
                StarterCode = """
                    bool isAlive = true;
                    bool hasArrows = true;

                    if (isAlive)
                    {
                        if (hasArrows)
                        {
                            Console.WriteLine("You loose an arrow.");
                        }
                    }
                    """,
                ExpectedOutput = "You loose an arrow.",
                MustContain = ["isAlive && hasArrows"],
                Hint = "The message prints only when both are true, and that's exactly what && means.",
                Solution = """
                    bool isAlive = true;
                    bool hasArrows = true;

                    if (isAlive && hasArrows)
                    {
                        Console.WriteLine("You loose an arrow.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Brace the dangling else",
                Prompt = "The shop is closed, but this prints nothing, because the `else` belongs to the inner `if`. Add braces so the `else` answers `if (shopOpen)`, and the program prints `The shop is closed.`",
                StarterCode = """
                    bool shopOpen = false;
                    int gold = 12;

                    if (shopOpen)
                        if (gold >= 5)
                            Console.WriteLine("You buy a torch.");
                    else
                        Console.WriteLine("The shop is closed.");
                    """,
                ExpectedOutput = "The shop is closed.",
                Hint = "Give the outer if a block that holds the inner if, and put the else after the outer block's }.",
                Solution = """
                    bool shopOpen = false;
                    int gold = 12;

                    if (shopOpen)
                    {
                        if (gold >= 5)
                        {
                            Console.WriteLine("You buy a torch.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("The shop is closed.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Night or day",
                Prompt = """
                    Print one line, decided by two nested `if`/`else`s:

                    - At night, with a torch: `Your torch keeps the dark away.`
                    - At night, without one: `Something moves in the dark.`
                    - By day, in town: `The market is busy.`
                    - By day, anywhere else: `Birds sing in the hedges.`

                    It's night and the hero has no torch, so it should print `Something moves in the dark.`
                    """,
                StarterCode = """
                    bool isNight = true;
                    bool hasTorch = false;
                    bool inTown = false;
                    // Ask about the night first, then the torch or the town.
                    """,
                ExpectedOutput = "Something moves in the dark.",
                MustContain = ["if (isNight)", "if (hasTorch)", "if (inTown)"],
                Hint = "The outer if/else asks about the night. Its if block holds the torch question, and its else block holds the town question.",
                Solution = """
                    bool isNight = true;
                    bool hasTorch = false;
                    bool inTown = false;

                    if (isNight)
                    {
                        if (hasTorch)
                        {
                            Console.WriteLine("Your torch keeps the dark away.");
                        }
                        else
                        {
                            Console.WriteLine("Something moves in the dark.");
                        }
                    }
                    else
                    {
                        if (inTown)
                        {
                            Console.WriteLine("The market is busy.");
                        }
                        else
                        {
                            Console.WriteLine("Birds sing in the hedges.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Flatten into a chain",
                Prompt = "This works, but the nesting hides a simple rule. Rewrite it as one flat chain that starts with `if (health >= 30)` and has an `else if (hasPotion)`. It should still print `You drink a potion.`",
                StarterCode = """
                    int health = 20;
                    bool hasPotion = true;

                    if (health < 30)
                    {
                        if (hasPotion)
                        {
                            Console.WriteLine("You drink a potion.");
                        }
                        else
                        {
                            Console.WriteLine("You fall back.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("You fight on.");
                    }
                    """,
                ExpectedOutput = "You drink a potion.",
                MustContain = ["if (health >= 30)", "else if (hasPotion)"],
                Hint = "Flip the outer test so the short case comes first. Once it's been ruled out, you know health is below 30, so the potion question can be the next link in the chain.",
                Solution = """
                    int health = 20;
                    bool hasPotion = true;

                    if (health >= 30)
                    {
                        Console.WriteLine("You fight on.");
                    }
                    else if (hasPotion)
                    {
                        Console.WriteLine("You drink a potion.");
                    }
                    else
                    {
                        Console.WriteLine("You fall back.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The missing route",
                Prompt = "This fails with **CS0165: Use of unassigned local variable 'reward'**: one route through the nested `if`s never sets `reward`. A quest finished late pays 5 gold. Find the route and set it, so the program prints `Reward: 5 gold`.",
                StarterCode = """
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
                MustNotContain = ["int reward ="],
                Hint = "Trace the route where the quest is done but not on time. Which if has no else?",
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
            new Exercise
            {
                Id = "1.7.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The trapped chest",
                Prompt = """
                    If the hero has the key, print `You unlock the chest.` Then, only if it's trapped, print `A needle pricks you.` and take 8 health. Then print `You find 30 gold.` and add 30 gold. Without the key, print `The chest is locked.` The last line prints either way.

                    The hero has the key and the chest is trapped, so it should print `You unlock the chest.`, `A needle pricks you.`, `You find 30 gold.` and `Health: 42, gold: 40`.
                    """,
                StarterCode = """
                    bool hasKey = true;
                    bool isTrapped = true;
                    int health = 50;
                    int gold = 10;
                    // Open the chest, with a nested check for the trap.
                    Console.WriteLine($"Health: {health}, gold: {gold}");
                    """,
                ExpectedOutput = "You unlock the chest.\nA needle pricks you.\nYou find 30 gold.\nHealth: 42, gold: 40",
                MustContain = ["if (isTrapped)"],
                MustNotContain = ["42", "40"],
                Hint = "The trap check sits in the middle of the key block, with work before and after it. That's a case for nesting, not &&.",
                Solution = """
                    bool hasKey = true;
                    bool isTrapped = true;
                    int health = 50;
                    int gold = 10;

                    if (hasKey)
                    {
                        Console.WriteLine("You unlock the chest.");
                        if (isTrapped)
                        {
                            Console.WriteLine("A needle pricks you.");
                            health -= 8;
                        }

                        Console.WriteLine("You find 30 gold.");
                        gold += 30;
                    }
                    else
                    {
                        Console.WriteLine("The chest is locked.");
                    }

                    Console.WriteLine($"Health: {health}, gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rest at camp",
                Prompt = """
                    Write the rules for resting at camp:

                    - In combat, print `You can't rest while fighting.` and nothing else changes.
                    - Out of combat, if the hero is hurt, they recover 30% of their maximum health, but never more than they're missing. Print `You rest and recover {recovered} health.`
                    - Out of combat at full health, print `You're already at full health.`
                    - Out of combat at night, whether hurt or not, also print `You sleep until dawn.`

                    The last line prints the health either way. With these values it should print `You rest and recover 20 health.`, `You sleep until dawn.` and `Health: 120/120`.
                    """,
                StarterCode = """
                    bool inCombat = false;
                    bool isNight = true;
                    int health = 100;
                    int maxHealth = 120;
                    // Rest, following the rules.
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    """,
                ExpectedOutput = "You rest and recover 20 health.\nYou sleep until dawn.\nHealth: 120/120",
                MustContain = ["if (inCombat)", "if (isNight)"],
                MustNotContain = ["20 health", "120/120"],
                Hint = "The else of the combat check holds two separate questions: hurt or not (an if/else), then night or not (an if). For the amount, Math.Min(maxHealth * 30 / 100, maxHealth - health) picks the smaller of the two limits.",
                Solution = """
                    bool inCombat = false;
                    bool isNight = true;
                    int health = 100;
                    int maxHealth = 120;

                    if (inCombat)
                    {
                        Console.WriteLine("You can't rest while fighting.");
                    }
                    else
                    {
                        if (health < maxHealth)
                        {
                            int recovered = Math.Min(maxHealth * 30 / 100, maxHealth - health);
                            health += recovered;
                            Console.WriteLine($"You rest and recover {recovered} health.");
                        }
                        else
                        {
                            Console.WriteLine("You're already at full health.");
                        }

                        if (isNight)
                        {
                            Console.WriteLine("You sleep until dawn.");
                        }
                    }

                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.3.d1",
                Prompt = "The hero has no bow, so this should print `You have no bow. You draw your dagger.` It prints nothing, because the `else` has attached itself to the wrong `if`.",
                BrokenCode = """
                    bool hasBow = false;
                    int arrows = 0;

                    if (hasBow)
                        if (arrows > 0)
                            Console.WriteLine("You shoot.");
                    else
                        Console.WriteLine("You have no bow. You draw your dagger.");
                    """,
                ExpectedOutput = "You have no bow. You draw your dagger.",
                Hint = "Without braces, an else joins the nearest if. Braces decide where the inner if ends.",
                Solution = """
                    bool hasBow = false;
                    int arrows = 0;

                    if (hasBow)
                    {
                        if (arrows > 0)
                        {
                            Console.WriteLine("You shoot.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("You have no bow. You draw your dagger.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.3.d2",
                Prompt = "Should print `You find the hidden pass.` The compiler says **CS1513: } expected**. The `else` is meant to answer the level check.",
                BrokenCode = """
                    int level = 12;
                    bool hasMap = true;

                    if (level >= 10)
                    {
                        if (hasMap)
                        {
                            Console.WriteLine("You find the hidden pass.");
                        }
                    else
                    {
                        Console.WriteLine("The mountains are too dangerous.");
                    }
                    """,
                ExpectedOutput = "You find the hidden pass.",
                Hint = "Match the braces level by level. The block that opens after if (level >= 10) never closes, so the else ends up inside it.",
                Solution = """
                    int level = 12;
                    bool hasMap = true;

                    if (level >= 10)
                    {
                        if (hasMap)
                        {
                            Console.WriteLine("You find the hidden pass.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("The mountains are too dangerous.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When is the inner `if` in `if (a) { if (b) { ... } }` tested?",
                null,
                ["Only when a is true", "Always", "Only when a is false", "Only when b is true"],
                0,
                "Execution only reaches the inner if when the outer condition lets it into the block."),
            new QuizQuestion(
                "Without braces, which `if` does an `else` belong to?",
                null,
                ["The nearest if before it that doesn't have an else yet", "Whichever if it's lined up with", "The outermost if", "The first if in the file"],
                0,
                "Indentation means nothing to the compiler. Braces make the pairing clear."),
            new QuizQuestion(
                "Which single `if` does the same as `if (a) { if (b) { X } }`?",
                null,
                ["if (a && b) { X }", "if (a || b) { X }", "if (a) { X } else if (b) { X }", "if (!a && b) { X }"],
                0,
                "X runs only when both are true, which is what && means."),
            new QuizQuestion(
                "When should two `if`s stay nested instead of being joined with `&&`?",
                null,
                ["When the outer level does more, such as printing first or having its own else", "Never: always join them", "When both conditions are bools", "When the inner block is short"],
                0,
                "&& can only express \"both true\". It can't run code for the outer case alone."),
            new QuizQuestion(
                "What is arrow code?",
                null,
                ["Code nested so deeply that its indentation forms an arrow, making it hard to follow", "Code that uses the => arrow", "Code that runs very fast", "A kind of switch"],
                0,
                "Join conditions, use a chain, or use guard clauses (lesson 1.7.8) to flatten it."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.3.c1", "When is an inner if tested?", "Only when every if around it has let execution in."),
            new RecapCard("1.7.3.c2", "What is the dangling else?", "Without braces, an else belongs to the nearest if that has no else yet, whatever the indentation says."),
            new RecapCard("1.7.3.c3", "How do you join if (a) { if (b) { X } }?", "if (a && b) { X }, as long as the outer level does nothing else and has no else."),
            new RecapCard("1.7.3.c4", "Three ways to flatten deep nesting?", "Join conditions with &&, turn it into an else if chain, or handle the problem cases first with guard clauses."),
        ],
    };

    private static LessonContent TheConditionalOperator() => new()
    {
        LessonId = "1.7.4",
        Concept = """
            Often an `if`/`else` exists only to pick one of two values:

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

            That's nine lines to choose a word. The **conditional operator** `?:` does it in one:

            ```
            string word = potions == 1 ? "potion" : "potions";
            ```

            Read it as a question: is `potions == 1`? If so, "potion". If not, "potions". It's the only C# operator with three parts, so it's often called the **ternary operator**.

            Picture a signpost at a fork with a lantern on top. If the lantern is lit, the arrow points left; if not, it points right. Either way, you're handed exactly one direction.

            **The shape:** `condition ? valueIfTrue : valueIfFalse`. The condition must be a bool, just as with `if`. The whole thing is an **expression**: it gives a value, so it can go anywhere a value can. On the right of `=`, as an argument, inside interpolation, even in the middle of a calculation:

            ```
            int damage = isCritical ? baseDamage * 2 : baseDamage;
            Console.WriteLine(arrows > 0 ? "Fire!" : "Out of arrows.");
            ```

            **The rules:**

            1. **Only one side is evaluated.** Like `&&`, it skips work it doesn't need: `companions > 0 ? loot / companions : loot` never divides by zero.
            2. **The two values need a common type.** One must convert to the other: an int and a double give a double. An int and a string have nothing in common, so `var reward = isBoss ? 100 : "none";` is **CS0173: Type of conditional expression cannot be determined because there is no implicit conversion between 'int' and 'string'**.
            3. **Its precedence is very low.** Nearly every operator goes first. In `"The door is " + isOpen ? "open" : "shut"`, the `+` joins the text to `isOpen`, then that string is used as the condition: **CS0029: Cannot implicitly convert type 'string' to 'bool'**. Bracket it: `"The door is " + (isOpen ? "open" : "shut")`.
            4. **Inside interpolation, always bracket it.** In `$"{...}"`, a `:` starts a format string (lesson 1.6.4), so `$"{isOpen ? "open" : "shut"}"` is **CS8361**. Write `$"{(isOpen ? "open" : "shut")}"`.
            5. **It chooses values, not actions.** It isn't a short `if`. `isNight ? Console.WriteLine("Owls hoot.") : Console.WriteLine("Birds sing.");` doesn't compile, because `WriteLine` gives back no value to choose. To run statements, use `if`/`else`. To print one of two things, choose the text and print it once: `Console.WriteLine(isNight ? "Owls hoot." : "Birds sing.");`

            **Chaining.** The false side can be another `?:`. It groups from the right, so `a ? x : b ? y : z` means `a ? x : (b ? y : z)`, which works like an `else if` chain. Laid out with one condition per line, two or three levels read well. Beyond that, an `else if` chain or a switch expression (lesson 1.7.6) is clearer.

            **When to use it.** For a short choice between two values. If the line gets hard to read, give the result a name on a line of its own, or go back to `if`. And for the bigger of two numbers, `Math.Max(a, b)` already says it (lesson 1.4.9).

            **Common errors:**

            - **CS0173**: the two values have no common type.
            - **CS0029**: a missing bracket, so the condition swallows the text in front of it.
            - **CS8361**: an unbracketed `?:` inside interpolation.
            """,
        UnderTheHood = """
            `x = c ? a : b;` compiles to the same jumps as an `if`/`else` that assigns `x`: test c, jump to b if it's false, otherwise evaluate a. Both routes meet again with one value ready to store. There's no speed difference between the two forms, so choose whichever reads better.

            **The type of a `?:`** is decided while compiling, not while running. The compiler looks at both values. If one converts implicitly to the other's type, that type is the answer, called the **natural type**. `isBoss ? 100 : 12.5` has the natural type double, so even when `isBoss` is true you get the double 100.0, which prints as `100`.

            Since C# 9 there's a second chance. When the two values have no natural type, but you store the result somewhere both of them convert to, the compiler uses that **target type** instead. You'll see where this helps in unit 2.13, with values that can be missing: `int? bonus = isBoss ? 50 : null;`.

            **It groups from the right.** Most operators group from the left: `a - b - c` is `(a - b) - c`. `?:` groups from the right, and that's what makes chains work. In `a ? x : b ? y : z`, the second `?:` is the whole false side of the first.

            **Why the brackets in interpolation?** Inside the `{ }` of an interpolated string, the compiler reads an expression until it meets a `,` (alignment), a `:` (format) or the closing `}`. A bare `?:` runs into its own `:` first. The compiler recognises this mistake and reports CS8361, whose message tells you to put the conditional expression in brackets.
            """,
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
                - The first time, `potions == 1` is true, so `word` gets the value before the `:`, and it prints `You have 1 potion.`
                - The second time, the condition is false, so `word` gets the value after the `:`: `You have 3 potions.`

                Try 0. English says "0 potions", and so does the code, because 0 isn't 1.
                """),
            new WorkedExample(
                "Choosing inside bigger expressions",
                """
                int baseDamage = 14;
                bool isCritical = true;

                int damage = isCritical ? baseDamage * 2 : baseDamage;
                Console.WriteLine($"You strike for {damage}{(isCritical ? "!" : ".")}");

                int wolfHealth = 0;
                Console.WriteLine("The wolf is " + (wolfHealth > 0 ? "still standing" : "down") + ".");
                """,
                """
                - The values can be calculations. On a critical, `baseDamage * 2` is chosen, so `damage` is 28. The other side is never worked out.
                - Inside the interpolation, the `?:` is wrapped in brackets, so its `:` isn't mistaken for a format. It picks the punctuation: `You strike for 28!`
                - In the last line, the brackets make the choice happen before the `+` joins the pieces: `The wolf is down.`

                Remove the brackets on the last line and read the error: the `+` grabs `wolfHealth` first.
                """),
            new WorkedExample(
                "A short chain",
                """
                int percent = 40;

                string state = percent >= 75 ? "steady"
                    : percent >= 25 ? "hurt"
                    : "barely standing";

                Console.WriteLine($"You are {state}.");
                """,
                """
                The false side of the first `?:` is a second `?:`. Laid out like this, it reads like an `else if` chain: the first true condition wins, and the last value is the "otherwise".

                40 isn't at least 75, but it is at least 25, so it prints `You are hurt.`

                Two levels are about the limit. For four or five health states, the chain from lesson 1.7.2 or a switch expression is easier to read.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int arrows = 0;
                Console.WriteLine(arrows > 0 ? "Fire!" : "Out of arrows.");
                """,
                "What does this print?",
                ["Out of arrows.", "Fire!", "False", "Nothing"],
                0,
                "0 > 0 is false, so ?: gives the value after the colon."),
            new PredictQuestion(
                """
                int level = 5;
                string rank = level >= 10 ? "veteran" : level >= 3 ? "adventurer" : "novice";
                Console.WriteLine(rank);
                """,
                "What does this print?",
                ["adventurer", "veteran", "novice", "An error"],
                0,
                "It groups from the right: level >= 10 ? \"veteran\" : (level >= 3 ? \"adventurer\" : \"novice\"). 5 fails the first test and passes the second."),
            new PredictQuestion(
                """
                bool isBoss = false;
                int xp = isBoss ? 100 : 12;
                Console.WriteLine(xp * 2);
                """,
                "What does this print?",
                ["24", "200", "12", "False"],
                0,
                "isBoss is false, so xp is 12, and 12 * 2 is 24."),
            new PredictQuestion(
                """
                int gold = 7;
                var price = gold > 5 ? 2 : 1.5;
                Console.WriteLine(price);
                """,
                "What does this print?",
                ["2", "2.0", "1.5", "Error CS0173"],
                0,
                "An int and a double have a common type: double. So price is the double 2, which prints as 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.4.e1",
                Tier = ExerciseTier.Core,
                Title = "One potion",
                Prompt = "Set `word` with `potions == 1 ? \"potion\" : \"potions\"`, so the program prints `You have 1 potion.`",
                StarterCode = """
                    int potions = 1;
                    string word = "potions";
                    Console.WriteLine($"You have {potions} {word}.");
                    """,
                ExpectedOutput = "You have 1 potion.",
                MustContain = ["potions == 1 ?"],
                Hint = "Replace the \"potions\" on the second line with the whole ?: expression.",
                Solution = """
                    int potions = 1;
                    string word = potions == 1 ? "potion" : "potions";
                    Console.WriteLine($"You have {potions} {word}.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Critical damage",
                Prompt = "A critical hit does double damage. Use `?:` to set `damage` to `baseDamage * 2` when `isCritical` is true and `baseDamage` otherwise, then print `You hit for {damage}.` It should print `You hit for 30.`",
                StarterCode = """
                    int baseDamage = 15;
                    bool isCritical = true;
                    // Set damage with ?:, then print it.
                    """,
                ExpectedOutput = "You hit for 30.",
                MustContain = ["isCritical ?"],
                MustNotContain = ["30"],
                Hint = "int damage = isCritical ? ... : ...; The value for true goes before the colon.",
                Solution = """
                    int baseDamage = 15;
                    bool isCritical = true;
                    int damage = isCritical ? baseDamage * 2 : baseDamage;
                    Console.WriteLine($"You hit for {damage}.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Bracket the choice",
                Prompt = "The compiler says **CS0029: Cannot implicitly convert type 'string' to 'bool'**, because `+` runs before `?:`. Add brackets so the program prints `The door is shut`.",
                StarterCode = """
                    bool isOpen = false;
                    Console.WriteLine("The door is " + isOpen ? "open" : "shut");
                    """,
                ExpectedOutput = "The door is shut",
                Hint = "Wrap the whole isOpen ? ... : ... part in brackets, so the choice is made before the text is joined.",
                Solution = """
                    bool isOpen = false;
                    Console.WriteLine("The door is " + (isOpen ? "open" : "shut"));
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Inside the interpolation",
                Prompt = "The compiler says **CS8361**: a conditional expression can't be used directly in a string interpolation, because the `:` ends the interpolation. Fix it so the program prints `Torch: lit`.",
                StarterCode = """
                    bool hasTorch = true;
                    Console.WriteLine($"Torch: {hasTorch ? "lit" : "out"}");
                    """,
                ExpectedOutput = "Torch: lit",
                Hint = "Keep the braces of the interpolation, and put brackets just inside them, around the ?:.",
                Solution = """
                    bool hasTorch = true;
                    Console.WriteLine($"Torch: {(hasTorch ? "lit" : "out")}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Nine lines into one",
                Prompt = "This `if`/`else` only chooses a value. Replace it with a single declaration using `?:`, with no `else` left. It should still print `Sir Bram the Champion`.",
                StarterCode = """
                    int level = 20;
                    string title;
                    if (level >= 20)
                    {
                        title = "Champion";
                    }
                    else
                    {
                        title = "Squire";
                    }
                    Console.WriteLine($"Sir Bram the {title}");
                    """,
                ExpectedOutput = "Sir Bram the Champion",
                MustContain = [" ? "],
                MustNotContain = ["else"],
                Hint = "string title = condition ? value : value; Then the if and the else can go.",
                Solution = """
                    int level = 20;
                    string title = level >= 20 ? "Champion" : "Squire";
                    Console.WriteLine($"Sir Bram the {title}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The better roll",
                Prompt = "The first kill of a new kind of enemy rolls its loot twice and keeps the better roll. Use `?:` to set `best` to the bigger of `rollA` and `rollB`, and print `You keep {best}.` It should print `You keep 82.` (`Math.Max` does the same job, but practise `?:` here.)",
                StarterCode = """
                    int rollA = 37;
                    int rollB = 82;
                    // Set best to the bigger roll, then print it.
                    """,
                ExpectedOutput = "You keep 82.",
                MustContain = [" ? "],
                MustNotContain = ["keep 82", "Math.Max"],
                Hint = "Ask whether rollA is bigger than rollB. If so, rollA; if not, rollB.",
                Solution = """
                    int rollA = 37;
                    int rollB = 82;
                    int best = rollA > rollB ? rollA : rollB;
                    Console.WriteLine($"You keep {best}.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Name the choices",
                Prompt = """
                    Health is `low` when it's below a quarter of the maximum, and `ok` otherwise. Mana shows `Fireball ready` when it's at least 30, and `recovering` otherwise.

                    Choose each word with `?:` and store it in a variable with a good name, then print the status line: `Health 18/120 (low). Mana 40 (Fireball ready).`
                    """,
                StarterCode = """
                    int health = 18;
                    int maxHealth = 120;
                    int mana = 40;
                    // Choose the two words, then print the status line.
                    """,
                ExpectedOutput = "Health 18/120 (low). Mana 40 (Fireball ready).",
                MustContain = [" ? "],
                MustNotContain = ["(low)", "(Fireball ready)"],
                Hint = "Two short lines, such as string healthWord = health < maxHealth / 4 ? \"low\" : \"ok\";, keep the WriteLine readable.",
                Solution = """
                    int health = 18;
                    int maxHealth = 120;
                    int mana = 40;

                    string healthWord = health < maxHealth / 4 ? "low" : "ok";
                    string manaWord = mana >= 30 ? "Fireball ready" : "recovering";
                    Console.WriteLine($"Health {health}/{maxHealth} ({healthWord}). Mana {mana} ({manaWord}).");
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Your coat turns the blow",
                Prompt = """
                    Armour turns away up to `Armour` points of every blow, but a blow always does at least 1 damage. Use `?:` to work out `damage`, then print how much the armour turned and how much got through: `Your coat turns {turned} of the blow. You take {damage} damage.`

                    Do it for a bite of 20, then again for a bite of 9. It should print `Your coat turns 14 of the blow. You take 6 damage.` and then `Your coat turns 8 of the blow. You take 1 damage.`
                    """,
                StarterCode = """
                    const int Armour = 14;
                    int bite = 20;
                    // Work out the damage (at least 1) and print the line.
                    // Then set bite to 9 and do the same again.
                    """,
                ExpectedOutput = "Your coat turns 14 of the blow. You take 6 damage.\nYour coat turns 8 of the blow. You take 1 damage.",
                MustContain = [" ? "],
                MustNotContain = ["turns 14", "turns 8", "take 6", "take 1"],
                Hint = "Damage is bite - Armour when that's more than 1, and 1 otherwise. What got turned away is whatever didn't get through: bite - damage.",
                Solution = """
                    const int Armour = 14;

                    int bite = 20;
                    int damage = bite - Armour > 1 ? bite - Armour : 1;
                    Console.WriteLine($"Your coat turns {bite - damage} of the blow. You take {damage} damage.");

                    bite = 9;
                    damage = bite - Armour > 1 ? bite - Armour : 1;
                    Console.WriteLine($"Your coat turns {bite - damage} of the blow. You take {damage} damage.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.4.d1",
                Prompt = "A boss gives 150 XP and a normal enemy 12. Should print `You gain 150 XP.` The compiler says **CS0173: Type of conditional expression cannot be determined because there is no implicit conversion between 'int' and 'string'**.",
                BrokenCode = """
                    bool isBoss = true;
                    var xp = isBoss ? 150 : "a little";
                    Console.WriteLine($"You gain {xp} XP.");
                    """,
                ExpectedOutput = "You gain 150 XP.",
                Hint = "Both sides of the colon must be the same kind of value. XP is a number.",
                Solution = """
                    bool isBoss = true;
                    int xp = isBoss ? 150 : 12;
                    Console.WriteLine($"You gain {xp} XP.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.4.d2",
                Prompt = "Should print `The wolf is down`. The compiler says **CS0019: Operator '>' cannot be applied to operands of type 'string' and 'int'**.",
                BrokenCode = """
                    int wolfHealth = 0;
                    Console.WriteLine("The wolf is " + wolfHealth > 0 ? "standing" : "down");
                    """,
                ExpectedOutput = "The wolf is down",
                Hint = "+ runs before > and long before ?:, so the text gets joined to wolfHealth and then compared with 0. Bracket the choice.",
                Solution = """
                    int wolfHealth = 0;
                    Console.WriteLine("The wolf is " + (wolfHealth > 0 ? "standing" : "down"));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `x > 0 ? \"yes\" : \"no\"` give when x is 0?",
                null,
                ["\"no\"", "\"yes\"", "false", "Nothing"],
                0,
                "The condition is false, so you get the value after the colon."),
            new QuizQuestion(
                "Why is `\"HP: \" + alive ? \"up\" : \"down\"` an error?",
                null,
                ["+ goes first, so the condition becomes a string", "?: can't choose between strings", "alive must be an int", "There must be no spaces around ?"],
                0,
                "?: has very low precedence. Bracket it: \"HP: \" + (alive ? \"up\" : \"down\")."),
            new QuizQuestion(
                "What's wrong with `$\"{ok ? \"a\" : \"b\"}\"`?",
                null,
                ["The : ends the interpolation, so the ?: needs brackets around it", "Strings can't go inside interpolation", "?: doesn't work with bools", "Nothing"],
                0,
                "That's CS8361. Write $\"{(ok ? \"a\" : \"b\")}\"."),
            new QuizQuestion(
                "When is `?:` the wrong tool?",
                null,
                ["When you want to run statements rather than choose a value", "When both values are strings", "When the condition uses &&", "When the result is stored in a variable"],
                0,
                "?: chooses a value. To do one of two things, use if/else."),
            new QuizQuestion(
                "How is `a ? x : b ? y : z` grouped?",
                null,
                ["a ? x : (b ? y : z)", "(a ? x : b) ? y : z", "It's an error", "It depends on the types"],
                0,
                "?: groups from the right, so a chain works like an else if chain."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.4.c1", "What does condition ? a : b do?", "It gives a when the condition is true and b when it's false. Only the chosen side is evaluated."),
            new RecapCard("1.7.4.c2", "When does ?: need brackets?", "When it's part of a bigger expression, such as text joined with +, and always inside an interpolation hole, where : would start a format."),
            new RecapCard("1.7.4.c3", "What types can the two values of ?: have?", "One must convert to the other: an int and a double give a double. An int and a string is CS0173."),
            new RecapCard("1.7.4.c4", "?: or if/else?", "?: to choose between two values. if/else to run statements, or when the ?: would be hard to read."),
        ],
    };

    private static LessonContent SwitchStatements() => new()
    {
        LessonId = "1.7.5",
        Concept = """
            When one value is compared with many fixed values, an `else if` chain repeats itself: `choice == "1"`, then `choice == "2"`, then `choice == "3"`. The **switch statement** names the value once:

            ```
            switch (choice)
            {
                case "1":
                    Console.WriteLine("You swing your axe.");
                    break;
                case "2":
                    Console.WriteLine("You raise your shield.");
                    break;
                default:
                    Console.WriteLine("You hesitate.");
                    break;
            }
            ```

            Picture the pigeonholes behind an inn's counter, one for each room. A letter goes straight into the hole with its room number on it. A letter with no matching number goes into the box marked "other".

            **The parts.** `switch`, then the value to test, in brackets. Then a block of **switch sections**. Each section starts with one or more **case labels**, such as `case "1":`, and holds the statements to run when the value matches. **`default:`** is the "other" box: it runs when no label matches. It's optional, and without it, a value with no match does nothing at all.

            **The rules:**

            1. **Every section must end with a jump,** usually `break`, which leaves the switch. Control may not run on into the next section: that's **CS0163: Control cannot fall through from one case label to another**. The last section needs one too, or you get **CS8070: Control cannot fall out of switch from final case label**. `return` (lesson 1.7.8) works as well.
            2. **Stack labels to share code.** Several labels in a row, with no statements between them, all lead to the same section: `case "n":` on one line, `case "north":` on the next, then the statements both should run.
            3. **Labels are constants:** literals such as `3`, `'n'` and `"attack"`, or `const` values. You can switch on ints, chars, strings and bools, and on enums from lesson 1.14.1.
            4. **Each label once.** The same value twice is **CS0152**.
            5. **Strings match exactly.** `case "attack":` doesn't match `"Attack"`. When capitals shouldn't matter, switch on `command.ToLower()` (lesson 1.3.8) and write the labels in lower case.
            6. **All the sections share one scope.** The switch's braces are a single block, so two sections can't both declare `int damage`: **CS0128: A local variable or function named 'damage' is already defined in this scope**. Wrap a section's statements in braces of their own to give it its own scope.

            **Switch or chain?** A switch fits one value compared with many fixed values: menu choices, commands, directions, slot numbers. An `else if` chain fits ranges and conditions that mix several variables, such as `health < 30 && hasPotion`. Lesson 1.7.7 shows how patterns let a switch handle ranges too.

            **A value from every section.** If every section, `default` included, gives a variable a value, the compiler knows it's set after the switch. Leave out `default`, and a value with no match goes straight past every assignment: **CS0165**.

            **Common errors:**

            - **CS0163** and **CS8070**: a section with no `break`.
            - **CS0152**: the same label twice.
            - **CS0128**: the same variable declared in two sections.
            """,
        UnderTheHood = """
            A switch looks like an `else if` chain, but the compiler has more freedom with it, because the labels are constants and they can't overlap.

            - **Close-together ints** become a **jump table**. IL has an instruction called `switch` that takes a number and a list of destinations, and jumps straight to the one at that position. Five cases or fifty, it's a single lookup.
            - **Scattered values**, such as 1, 100 and 5,000, are tested with comparisons arranged like a binary search: below 100? Then is it 1? That takes a few steps, not one per case.
            - **Strings** can't index a table. With a few labels, the compiler compares the text with each one in turn. With more, it first narrows the choice with a cheap test, such as the string's length, one of its characters or a hash of the text, and then compares the whole string with the one or two labels that could still match.

            **Why no fall-through?** In C, C++ and Java, a section without `break` runs straight on into the next one. Now and then that's on purpose, but far more often it's a forgotten `break`, one of the most famous bugs in programming. C#'s designers made it an error, but kept the `break` keyword so the code looks familiar. When you really want to carry on in another section, say so with `goto case "2";` or `goto default;`. You'll rarely need them.

            The order of the sections doesn't change which one runs. The labels can't overlap, so at most one can match, and `default` only runs when none does, wherever it's written. Put `default` last anyway: that's where readers look for it.
            """,
        Examples =
        [
            new WorkedExample(
                "The combat menu",
                """
                string choice = "2";

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("You swing your axe.");
                        break;
                    case "2":
                        Console.WriteLine("You raise your shield.");
                        break;
                    case "3":
                        Console.WriteLine("You drink a potion.");
                        break;
                    case "4":
                        Console.WriteLine("You flee into the trees.");
                        break;
                    default:
                        Console.WriteLine("Choose 1, 2, 3 or 4.");
                        break;
                }
                """,
                """
                Every round of a fight offers a few choices, always including defend, use an item and flee. Here they're numbered.

                - `switch (choice)` names the value once. The labels are strings, because `choice` is a string.
                - `"2"` matches `case "2":`, so that section runs and prints `You raise your shield.`
                - `break` leaves the switch. Without it, the compiler would refuse to build the program.

                Try `"7"` and `"two"`: neither has a label, so `default` runs. In a real game, `choice` would come from `Console.ReadLine()`.
                """),
            new WorkedExample(
                "Stacked labels",
                """
                char key = 'N';

                switch (key)
                {
                    case 'n':
                    case 'N':
                        Console.WriteLine("You head north, towards the mill.");
                        break;
                    case 's':
                    case 'S':
                        Console.WriteLine("You head south, towards the ford.");
                        break;
                    default:
                        Console.WriteLine("You stay where you are.");
                        break;
                }
                """,
                """
                A switch works on chars too. Each direction should work with or without a capital, so each section has two labels.

                `case 'n':` has no statements of its own, so it's stacked with `case 'N':`, and both lead to the same code. That isn't fall-through: it's two labels on one section. It prints `You head north, towards the mill.`

                Add an east section that accepts `'e'` and `'E'`.
                """),
            new WorkedExample(
                "Every section sets the value",
                """
                int slot = 3;
                string slotName;

                switch (slot)
                {
                    case 1:
                        slotName = "head";
                        break;
                    case 2:
                        slotName = "chest";
                        break;
                    case 3:
                        slotName = "hands";
                        break;
                    default:
                        slotName = "bag";
                        break;
                }

                Console.WriteLine($"Slot {slot}: {slotName}");
                """,
                """
                Each section gives `slotName` a value, and so does `default`, so every route through the switch sets it. It prints `Slot 3: hands`.

                Delete the `default` section and read the error: CS0165, because a slot of 7 would pass every label and leave `slotName` empty.

                A switch statement that only chooses a value is a lot of lines for one decision. The next lesson does the same job in far fewer.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int roll = 3;
                switch (roll)
                {
                    case 1:
                        Console.WriteLine("Miss");
                        break;
                    case 2:
                    case 3:
                        Console.WriteLine("Hit");
                        break;
                    default:
                        Console.WriteLine("Critical");
                        break;
                }
                """,
                "What does this print?",
                ["Hit", "Miss", "Critical", "Hit, then Critical"],
                0,
                "case 2: and case 3: are stacked on one section, so 3 runs it. break leaves the switch."),
            new PredictQuestion(
                """
                string command = "Attack";
                switch (command)
                {
                    case "attack":
                        Console.WriteLine("You attack.");
                        break;
                    default:
                        Console.WriteLine("Unknown command.");
                        break;
                }
                """,
                "What does this print?",
                ["Unknown command.", "You attack.", "Both lines", "An error"],
                0,
                "String labels match exactly, capitals included. \"Attack\" isn't \"attack\"."),
            new PredictQuestion(
                """
                int choice = 1;
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Attack");
                    case 2:
                        Console.WriteLine("Defend");
                        break;
                }
                """,
                "What happens?",
                ["Error CS0163: control can't fall through to the next section", "It prints Attack, then Defend", "It prints only Attack", "It prints only Defend"],
                0,
                "The case 1 section has no break. Other languages would fall through into case 2; C# refuses to compile it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The combat menu",
                Prompt = "Read the hero's choice and use a `switch` to print `You attack.` for `1`, `You defend.` for `2`, `You drink a potion.` for `3`, `You flee.` for `4`, and `Pick 1 to 4.` for anything else. The check types `3`.",
                StarterCode = """
                    string? choice = Console.ReadLine();
                    // Switch on choice.
                    """,
                ExpectedOutput = "You drink a potion.",
                Input = ["3"],
                MustContain = ["switch (", "default:"],
                Hint = "choice is a string, so the labels are strings: case \"1\":. End every section with break;.",
                Solution = """
                    string? choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("You attack.");
                            break;
                        case "2":
                            Console.WriteLine("You defend.");
                            break;
                        case "3":
                            Console.WriteLine("You drink a potion.");
                            break;
                        case "4":
                            Console.WriteLine("You flee.");
                            break;
                        default:
                            Console.WriteLine("Pick 1 to 4.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e2",
                Tier = ExerciseTier.Core,
                Title = "From chain to switch",
                Prompt = "Rewrite this chain as a `switch` on `direction`, with no `else` left. The check types `west`, so it should still print `Wolf Hollow`.",
                StarterCode = """
                    string? direction = Console.ReadLine();

                    if (direction == "north")
                    {
                        Console.WriteLine("The old mill");
                    }
                    else if (direction == "east")
                    {
                        Console.WriteLine("The river ford");
                    }
                    else if (direction == "west")
                    {
                        Console.WriteLine("Wolf Hollow");
                    }
                    else
                    {
                        Console.WriteLine("You can't go that way.");
                    }
                    """,
                ExpectedOutput = "Wolf Hollow",
                Input = ["west"],
                MustContain = ["switch (direction)"],
                MustNotContain = ["else"],
                Hint = "Each direction == \"...\" test becomes a case label, and the final else becomes default.",
                Solution = """
                    string? direction = Console.ReadLine();

                    switch (direction)
                    {
                        case "north":
                            Console.WriteLine("The old mill");
                            break;
                        case "east":
                            Console.WriteLine("The river ford");
                            break;
                        case "west":
                            Console.WriteLine("Wolf Hollow");
                            break;
                        default:
                            Console.WriteLine("You can't go that way.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Stack the labels",
                Prompt = "Both `y` and `yes` should accept the quest. Stack a `case \"y\":` label with `case \"yes\":`. The check types `y`, so it should print `You accept the quest.`",
                StarterCode = """
                    string? answer = Console.ReadLine();

                    switch (answer)
                    {
                        case "yes":
                            Console.WriteLine("You accept the quest.");
                            break;
                        default:
                            Console.WriteLine("You walk away.");
                            break;
                    }
                    """,
                ExpectedOutput = "You accept the quest.",
                Input = ["y"],
                MustContain = ["case \"y\":"],
                Hint = "Put the new label on the line straight above case \"yes\":, with nothing between them.",
                Solution = """
                    string? answer = Console.ReadLine();

                    switch (answer)
                    {
                        case "y":
                        case "yes":
                            Console.WriteLine("You accept the quest.");
                            break;
                        default:
                            Console.WriteLine("You walk away.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Equipment slots",
                Prompt = "Set `slotName` with a `switch` on `slot`: 1 is `head`, 2 is `shoulders`, 3 is `chest`, 4 is `hands` and 5 is `feet`. Any other number is `bag`. It should print `Slot 5: feet`.",
                StarterCode = """
                    int slot = 5;
                    string slotName;
                    // Set slotName with a switch.
                    Console.WriteLine($"Slot {slot}: {slotName}");
                    """,
                ExpectedOutput = "Slot 5: feet",
                MustContain = ["switch (slot)", "default:"],
                Hint = "One section per number, each setting slotName and ending with break. default sets \"bag\", so every route gives slotName a value.",
                Solution = """
                    int slot = 5;
                    string slotName;

                    switch (slot)
                    {
                        case 1:
                            slotName = "head";
                            break;
                        case 2:
                            slotName = "shoulders";
                            break;
                        case 3:
                            slotName = "chest";
                            break;
                        case 4:
                            slotName = "hands";
                            break;
                        case 5:
                            slotName = "feet";
                            break;
                        default:
                            slotName = "bag";
                            break;
                    }

                    Console.WriteLine($"Slot {slot}: {slotName}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Capitals don't matter",
                Prompt = "The command comes from an old save file, and it has a capital letter, so it falls through to `default`. Switch on `command.ToLower()` instead, so it prints `You raise your shield.`",
                StarterCode = """
                    string command = "Defend";

                    switch (command)
                    {
                        case "attack":
                            Console.WriteLine("You swing your sword.");
                            break;
                        case "defend":
                            Console.WriteLine("You raise your shield.");
                            break;
                        default:
                            Console.WriteLine("You hesitate.");
                            break;
                    }
                    """,
                ExpectedOutput = "You raise your shield.",
                MustContain = [".ToLower()"],
                Hint = "ToLower makes a lower-case copy of the text, which matches the labels. Only the switch line needs to change.",
                Solution = """
                    string command = "Defend";

                    switch (command.ToLower())
                    {
                        case "attack":
                            Console.WriteLine("You swing your sword.");
                            break;
                        case "defend":
                            Console.WriteLine("You raise your shield.");
                            break;
                        default:
                            Console.WriteLine("You hesitate.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A scope for each section",
                Prompt = "The compiler says **CS0128: A local variable or function named 'damage' is already defined in this scope**, because all the sections share one block. Give the dagger and axe sections braces of their own, so each `damage` lives in its own scope. It should print `You chop for 13.`",
                StarterCode = """
                    string weapon = "axe";
                    int might = 4;

                    switch (weapon)
                    {
                        case "dagger":
                            int damage = 6 + might;
                            Console.WriteLine($"You stab for {damage}.");
                            break;
                        case "axe":
                            int damage = 9 + might;
                            Console.WriteLine($"You chop for {damage}.");
                            break;
                        default:
                            Console.WriteLine("You punch for 1.");
                            break;
                    }
                    """,
                ExpectedOutput = "You chop for 13.",
                Hint = "Put a { on the line after case \"dagger\": and a } after its break;, then do the same for the axe.",
                Solution = """
                    string weapon = "axe";
                    int might = 4;

                    switch (weapon)
                    {
                        case "dagger":
                            {
                                int damage = 6 + might;
                                Console.WriteLine($"You stab for {damage}.");
                                break;
                            }
                        case "axe":
                            {
                                int damage = 9 + might;
                                Console.WriteLine($"You chop for {damage}.");
                                break;
                            }
                        default:
                            Console.WriteLine("You punch for 1.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "An unknown rarity",
                Prompt = "This fails with **CS0165: Use of unassigned local variable 'multiplier'**: a rarity with no label leaves `multiplier` unset. Add a `default` section that prints `Unknown rarity: {rarity}` and uses a multiplier of `1.0`. It should print `Unknown rarity: Shiny` and then `Multiplier: 1`.",
                StarterCode = """
                    string rarity = "Shiny";
                    double multiplier;

                    switch (rarity)
                    {
                        case "Common":
                            multiplier = 1.0;
                            break;
                        case "Uncommon":
                            multiplier = 1.35;
                            break;
                        case "Rare":
                            multiplier = 1.8;
                            break;
                        case "Epic":
                            multiplier = 2.4;
                            break;
                    }

                    Console.WriteLine($"Multiplier: {multiplier}");
                    """,
                ExpectedOutput = "Unknown rarity: Shiny\nMultiplier: 1",
                MustContain = ["default:"],
                Hint = "The default section needs three statements: the message, the assignment and break. The double 1.0 prints as 1.",
                Solution = """
                    string rarity = "Shiny";
                    double multiplier;

                    switch (rarity)
                    {
                        case "Common":
                            multiplier = 1.0;
                            break;
                        case "Uncommon":
                            multiplier = 1.35;
                            break;
                        case "Rare":
                            multiplier = 1.8;
                            break;
                        case "Epic":
                            multiplier = 2.4;
                            break;
                        default:
                            Console.WriteLine($"Unknown rarity: {rarity}");
                            multiplier = 1.0;
                            break;
                    }

                    Console.WriteLine($"Multiplier: {multiplier}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "One round of combat",
                Prompt = """
                    Write one round of a fight against a wolf. Read the hero's choice and use a `switch`:

                    - `1`: the wolf takes 12 damage. Print `Your blade bites: 12 damage.`
                    - `2`: print `You brace behind your shield.`
                    - `3`: if the hero has a potion, use it up and heal 40, but never above `MaxHealth`, then print `You drink a potion: {health} health, {potions} left.` With no potions, print `Your bag is empty.`
                    - `4`: print `You escape into the trees.`
                    - Anything else: print `The wolf won't wait. Choose 1 to 4.`

                    The state line at the end prints either way. The check types `3`, so it should print `You drink a potion: 100 health, 1 left.` and then `You: 100 health. Wolf: 30 health.`
                    """,
                StarterCode = """
                    string? choice = Console.ReadLine();
                    int health = 60;
                    const int MaxHealth = 100;
                    int potions = 2;
                    int wolfHealth = 30;

                    // Switch on choice.

                    Console.WriteLine($"You: {health} health. Wolf: {wolfHealth} health.");
                    """,
                ExpectedOutput = "You drink a potion: 100 health, 1 left.\nYou: 100 health. Wolf: 30 health.",
                Input = ["3"],
                MustContain = ["switch (choice)", "default:"],
                MustNotContain = ["100 health", "1 left"],
                Hint = "A section can hold any statements, including an if/else. Math.Min(health + 40, MaxHealth) heals without going over the maximum. The break comes after the whole if/else.",
                Solution = """
                    string? choice = Console.ReadLine();
                    int health = 60;
                    const int MaxHealth = 100;
                    int potions = 2;
                    int wolfHealth = 30;

                    switch (choice)
                    {
                        case "1":
                            wolfHealth -= 12;
                            Console.WriteLine("Your blade bites: 12 damage.");
                            break;
                        case "2":
                            Console.WriteLine("You brace behind your shield.");
                            break;
                        case "3":
                            if (potions > 0)
                            {
                                potions--;
                                health = Math.Min(health + 40, MaxHealth);
                                Console.WriteLine($"You drink a potion: {health} health, {potions} left.");
                            }
                            else
                            {
                                Console.WriteLine("Your bag is empty.");
                            }
                            break;
                        case "4":
                            Console.WriteLine("You escape into the trees.");
                            break;
                        default:
                            Console.WriteLine("The wolf won't wait. Choose 1 to 4.");
                            break;
                    }

                    Console.WriteLine($"You: {health} health. Wolf: {wolfHealth} health.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.5.d1",
                Prompt = "Should print `You defend.` The compiler says **CS0163: Control cannot fall through from one case label ('case 2:') to another**.",
                BrokenCode = """
                    int choice = 2;

                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("You attack.");
                            break;
                        case 2:
                            Console.WriteLine("You defend.");
                        case 3:
                            Console.WriteLine("You flee.");
                            break;
                    }
                    """,
                ExpectedOutput = "You defend.",
                Hint = "Every section ends with a jump. Which one doesn't?",
                Solution = """
                    int choice = 2;

                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("You attack.");
                            break;
                        case 2:
                            Console.WriteLine("You defend.");
                            break;
                        case 3:
                            Console.WriteLine("You flee.");
                            break;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.5.d2",
                Prompt = "Should print `You can't use the rope here.` The compiler says **CS8070: Control cannot fall out of switch from final case label ('default:')**.",
                BrokenCode = """
                    string item = "rope";

                    switch (item)
                    {
                        case "potion":
                            Console.WriteLine("You drink it.");
                            break;
                        default:
                            Console.WriteLine($"You can't use the {item} here.");
                    }
                    """,
                ExpectedOutput = "You can't use the rope here.",
                Hint = "The last section needs a jump too, even though there's nothing after it to fall into.",
                Solution = """
                    string item = "rope";

                    switch (item)
                    {
                        case "potion":
                            Console.WriteLine("You drink it.");
                            break;
                        default:
                            Console.WriteLine($"You can't use the {item} here.");
                            break;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What must every switch section end with?",
                null,
                ["A jump such as break, so control can't run on into the next section", "A semicolon", "A default label", "Nothing"],
                0,
                "Without one, you get CS0163, or CS8070 for the last section."),
            new QuizQuestion(
                "When does the `default:` section run?",
                null,
                ["When no case label matches", "Before every case", "After every case", "Only when it's written first"],
                0,
                "It's the catch-all, wherever it's written. Put it last by convention."),
            new QuizQuestion(
                "How do two values share one section?",
                null,
                ["Stack their labels: case \"y\": case \"yes\":", "case \"y\" || \"yes\":", "case \"y\", \"yes\":", "You can't; copy the section"],
                0,
                "Labels with no statements between them lead to the same code. Lesson 1.7.7 shows a pattern form too."),
            new QuizQuestion(
                "Two sections each declare `int damage`. Why is that CS0128?",
                null,
                ["All sections share one scope; braces around a section give it its own", "Switch sections can't declare variables", "damage is a keyword", "Only default can declare variables"],
                0,
                "The switch's braces form one block. Each section's own braces make a smaller one."),
            new QuizQuestion(
                "Does `case \"Attack\":` match the text `attack`?",
                null,
                ["No: string labels are exact, capitals included", "Yes: capitals are ignored", "Only in the default section", "Only with break"],
                0,
                "Switch on text.ToLower() and use lower-case labels when capitals shouldn't matter."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.5.c1", "What does a switch statement do?", "It compares one value with constant case labels and runs the matching section, or default when none matches."),
            new RecapCard("1.7.5.c2", "Why does every section need break?", "C# doesn't let control fall through to the next section (CS0163) or off the end of the last one (CS8070)."),
            new RecapCard("1.7.5.c3", "How do several values share one section?", "Stack the labels, case 'n': case 'N':, with no statements between them."),
            new RecapCard("1.7.5.c4", "Why wrap a section in braces?", "The sections share one scope. Braces give a section its own, so each can declare its own variables."),
        ],
    };

    private static LessonContent SwitchExpressions() => new()
    {
        LessonId = "1.7.6",
        Concept = """
            A switch statement runs statements. But very often each case exists only to produce a value, like the slot names in the last lesson. A **switch expression**, added in C# 8, does that directly:

            ```
            double multiplier = rarity switch
            {
                "Common" => 1.0,
                "Uncommon" => 1.35,
                "Rare" => 1.8,
                "Epic" => 2.4,
                _ => 1.0,
            };
            ```

            Think of the price board on the wall of a smithy. You find your row and read the answer across from it. There are no steps to follow, just a lookup.

            **The parts.** The value comes first, then the keyword `switch`, then braces holding the **arms**, separated by commas. Each arm is `pattern => result`: when the value matches the pattern, the whole expression gives that result. The **discard** `_` matches anything, so it goes last, as the catch-all. The whole thing is one expression, so the statement around it ends with a `;` after the closing brace. A comma after the last arm is allowed, and it makes adding arms tidier.

            Compare it with the switch statement: no `case`, no `break`, no `default`, and no variable to set in every section. Because it's an expression, it goes anywhere a value can: after `=`, as an argument, in the middle of a calculation.

            **The rules:**

            1. **The first matching arm wins.** Arms are tried from the top, so the catch-all `_` goes last. An arm that can never be reached, because an earlier one catches everything it would, is error **CS8510**. Anything after `_` is like that.
            2. **Every input needs an arm.** If the compiler can see values that no arm handles, it warns with **CS8509: The switch expression does not handle all possible values of its input type**. It's only a warning, but if such a value turns up while the program runs, it crashes with a **SwitchExpressionException**. For strings and ints, you almost always want a `_` arm. A switch on a bool with `true` and `false` arms covers everything, so it doesn't need one.
            3. **`_`, not `default`.** `default => 0` is **CS8505**. Switch expressions use `_`, and their arms don't start with `case` either.
            4. **The results need a common type.** `1 => 1.5, _ => "none"` can't work. With `var`, mismatched arms give **CS8506: No best type was found for the switch expression**. With a declared type, such as `double`, every result must convert to it.
            5. **Each arm is one expression.** It can be a calculation, a `?:`, a method call that gives back a value, even another switch expression, but not a list of statements. When a case needs several steps, use a switch statement.

            **Statement or expression?** Use the expression to choose a value: a multiplier, a name, a price. Use the statement to do things: print several lines, change several variables, take an action.

            Arms can match more than single constants. `"Rare" or "Epic" => ...` and `>= 10 => ...` are patterns, and they're the subject of the next lesson.

            **Common errors:**

            - **CS8509** (a warning), then a SwitchExpressionException when it runs: a missing `_` arm.
            - **CS8510**: an arm after one that already catches everything it would.
            - **CS8505**: `default` where `_` belongs.
            """,
        UnderTheHood = """
            The compiler turns a switch expression into a **decision tree**: a plan of tests that leads from the input to the right arm. It works the plan out from all the arms together, so it can share tests between arms and skip tests whose answer it already knows, while keeping the rule that the first matching arm wins. For arms that are plain constants, the code ends up much like a switch statement's: a jump table for close-together ints, and narrowing tests for strings.

            The same tree gives you the two checks. Walking it, the compiler can see whether an arm is never reached (CS8510) and whether some inputs reach no arm at all (CS8509). For a bool, `true` and `false` cover every value. For an int, the arms would have to cover more than four billion values, which in practice means `_`. Next lesson, you'll see the compiler doing this with whole ranges.

            For the inputs it can't rule out, the compiler adds a hidden last arm that throws a `SwitchExpressionException`. The exception keeps the value that didn't match, in its `UnmatchedValue` property, which helps when you're tracking the bug down.

            **The result's type** is worked out like the type of `?:` (lesson 1.7.4): if all the results convert to one of their types, that's the natural type. A switch expression can also be target-typed: when the arms have no natural type, it takes the type of the variable it's stored in, as long as every result converts to that.

            The idea comes from functional languages such as F#, where choosing a value by matching it is the normal way to make decisions. C# 8 brought switch expressions in 2019, as part of a big expansion of pattern matching.
            """,
        Examples =
        [
            new WorkedExample(
                "An item's stat budget",
                """
                int level = 15;
                string rarity = "Rare";
                string slot = "weapon";

                double rarityMultiplier = rarity switch
                {
                    "Common" => 1.0,
                    "Uncommon" => 1.35,
                    "Rare" => 1.8,
                    "Epic" => 2.4,
                    _ => 1.0,
                };

                double slotWeight = slot switch
                {
                    "weapon" => 1.6,
                    "chest" => 1.2,
                    "head" => 1.0,
                    "legs" => 1.0,
                    "trinket" => 0.6,
                    _ => 0.8,
                };

                int budget = (int)(level * rarityMultiplier * slotWeight);
                Console.WriteLine($"A level {level} {rarity.ToLower()} {slot} has {budget} stat points to spend.");
                """,
                """
                Every item gets a budget of stat points: its level × a rarity multiplier × a weight for its slot.

                - The first switch expression looks up the rarity: `"Rare"` gives 1.8.
                - The second looks up the slot: `"weapon"` gives 1.6. The `_` arm covers the lighter slots, such as hands and feet.
                - 15 × 1.8 × 1.6 is 43.2, and the cast keeps the whole number (lesson 1.5.2).

                It prints `A level 15 rare weapon has 43 stat points to spend.` Try an epic chest piece at level 20.
                """),
            new WorkedExample(
                "The slot names again",
                """
                int slot = 3;

                string slotName = slot switch
                {
                    1 => "head",
                    2 => "chest",
                    3 => "hands",
                    _ => "bag",
                };

                Console.WriteLine($"Slot {slot}: {slotName}");
                """,
                """
                This is the same decision as the last example of lesson 1.7.5, which needed a switch statement with a `break` and an assignment in every section.

                Here, `slotName` is declared and given its value in one statement. Each arm is just a value, and `_` plays the part of `default`. The compiler doesn't need to check that every section assigns the variable, because there's only one assignment.

                It prints `Slot 3: hands`. Delete the `_` arm and look at warning CS8509, then set `slot` to 9 and run it to see the SwitchExpressionException.
                """),
            new WorkedExample(
                "Every bool, and every range",
                """
                bool isNight = true;
                string sky = isNight switch
                {
                    true => "Stars wheel overhead.",
                    false => "The sun beats down.",
                };
                Console.WriteLine(sky);

                int range = 1;
                string distance = range switch
                {
                    0 => "engaged",
                    1 => "near",
                    2 => "far",
                    _ => "out of sight",
                };
                Console.WriteLine($"The wolf is {distance}.");
                """,
                """
                - A bool only has two values, and the switch has an arm for each, so the compiler knows nothing is missing and there's no need for `_`. It prints `Stars wheel overhead.` (For two choices, `?:` is usually shorter. This is here to show the rule.)
                - In a fight, range is described in words: engaged, near or far. An int has billions of other values, so the `_` arm catches them. It prints `The wolf is near.`
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int roll = 4;
                string result = roll switch
                {
                    1 => "fumble",
                    6 => "critical",
                    _ => "hit",
                };
                Console.WriteLine(result);
                """,
                "What does this print?",
                ["hit", "fumble", "critical", "4"],
                0,
                "4 matches neither 1 nor 6, so it reaches the discard arm."),
            new PredictQuestion(
                """
                string rarity = "Epic";
                int price = rarity switch
                {
                    "Common" => 5,
                    "Rare" => 40,
                };
                Console.WriteLine(price);
                """,
                "What happens?",
                ["It compiles with warning CS8509, then crashes with a SwitchExpressionException", "It prints 0", "It prints 40", "It doesn't compile"],
                0,
                "Missing arms are only a warning, but \"Epic\" matches nothing, so the hidden last arm throws."),
            new PredictQuestion(
                """
                int level = 60;
                string title = level switch
                {
                    _ => "Adventurer",
                    60 => "Legend",
                };
                Console.WriteLine(title);
                """,
                "What happens?",
                ["Error CS8510: the 60 arm can never be reached", "It prints Legend", "It prints Adventurer", "It prints Adventurer, then Legend"],
                0,
                "The first matching arm wins, and _ matches everything, so nothing after it can ever be chosen."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Range in words",
                Prompt = "Set `distance` with a switch expression on `range`: 0 is `engaged`, 1 is `near`, 2 is `far`, and anything else is `out of sight`. Then print `The wolf is {distance}.` It should print `The wolf is near.`",
                StarterCode = """
                    int range = 1;
                    // Set distance with a switch expression, then print it.
                    """,
                ExpectedOutput = "The wolf is near.",
                MustContain = ["range switch", "_ =>"],
                Hint = "string distance = range switch { 0 => \"engaged\", ... };, with the arms on separate lines and _ last.",
                Solution = """
                    int range = 1;

                    string distance = range switch
                    {
                        0 => "engaged",
                        1 => "near",
                        2 => "far",
                        _ => "out of sight",
                    };

                    Console.WriteLine($"The wolf is {distance}.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Rarity multiplier",
                Prompt = "Set `multiplier` with a switch expression: `Common` 1.0, `Uncommon` 1.35, `Rare` 1.8, `Epic` 2.4, and 1.0 for anything else. It should print `Multiplier: 1.35`.",
                StarterCode = """
                    string rarity = "Uncommon";
                    // Set multiplier with a switch expression.
                    Console.WriteLine($"Multiplier: {multiplier}");
                    """,
                ExpectedOutput = "Multiplier: 1.35",
                MustContain = ["rarity switch", "_ =>"],
                Hint = "double multiplier = rarity switch { ... }; goes between the first line and the WriteLine.",
                Solution = """
                    string rarity = "Uncommon";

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
                Id = "1.7.6.e3",
                Tier = ExerciseTier.Core,
                Title = "From statement to expression",
                Prompt = "This switch statement only chooses a value. Rewrite it as a switch expression, with no `case` or `break` left. It should still print `Enemies deal 150% damage.`",
                StarterCode = """
                    string difficulty = "Heroic";
                    int damagePercent;

                    switch (difficulty)
                    {
                        case "Story":
                            damagePercent = 50;
                            break;
                        case "Classic":
                            damagePercent = 100;
                            break;
                        case "Heroic":
                            damagePercent = 150;
                            break;
                        default:
                            damagePercent = 100;
                            break;
                    }

                    Console.WriteLine($"Enemies deal {damagePercent}% damage.");
                    """,
                ExpectedOutput = "Enemies deal 150% damage.",
                MustContain = ["difficulty switch"],
                MustNotContain = ["case", "break"],
                Hint = "Each case label becomes the left side of an arm, each assigned value the right side, and default becomes _.",
                Solution = """
                    string difficulty = "Heroic";

                    int damagePercent = difficulty switch
                    {
                        "Story" => 50,
                        "Classic" => 100,
                        "Heroic" => 150,
                        _ => 100,
                    };

                    Console.WriteLine($"Enemies deal {damagePercent}% damage.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Something strange",
                Prompt = "An old save holds an item whose rarity is `Relic`, and this crashes with a **SwitchExpressionException**. Add a discard arm that describes anything else as `strange`, so it prints `You find a strange amulet.`",
                StarterCode = """
                    string rarity = "Relic";

                    string look = rarity switch
                    {
                        "Common" => "plain",
                        "Uncommon" => "fine",
                        "Rare" => "gleaming",
                        "Epic" => "radiant",
                    };

                    Console.WriteLine($"You find a {look} amulet.");
                    """,
                ExpectedOutput = "You find a strange amulet.",
                MustContain = ["_ =>"],
                Hint = "Add _ => \"strange\", as the last arm.",
                Solution = """
                    string rarity = "Relic";

                    string look = rarity switch
                    {
                        "Common" => "plain",
                        "Uncommon" => "fine",
                        "Rare" => "gleaming",
                        "Epic" => "radiant",
                        _ => "strange",
                    };

                    Console.WriteLine($"You find a {look} amulet.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A chest piece's budget",
                Prompt = """
                    Work out an item's stat budget: level × rarity multiplier × slot weight, cast to an int.

                    - Rarity: `Common` 1.0, `Uncommon` 1.35, `Rare` 1.8, `Epic` 2.4, anything else 1.0.
                    - Slot: `weapon` 1.6, `chest` 1.2, `head` 1.0, `legs` 1.0, `trinket` 0.6, anything else 0.8.

                    Use a switch expression for each, then print `Budget: {budget}`. A level 20 epic chest piece should print `Budget: 57`.
                    """,
                StarterCode = """
                    int level = 20;
                    string rarity = "Epic";
                    string slot = "chest";
                    // Look up the multiplier and the weight, then work out and print the budget.
                    """,
                ExpectedOutput = "Budget: 57",
                MustContain = ["rarity switch", "slot switch", "(int)"],
                MustNotContain = ["57"],
                Hint = "Two double variables from two switch expressions. Cast the whole product: (int)(level * multiplier * weight).",
                Solution = """
                    int level = 20;
                    string rarity = "Epic";
                    string slot = "chest";

                    double multiplier = rarity switch
                    {
                        "Common" => 1.0,
                        "Uncommon" => 1.35,
                        "Rare" => 1.8,
                        "Epic" => 2.4,
                        _ => 1.0,
                    };

                    double weight = slot switch
                    {
                        "weapon" => 1.6,
                        "chest" => 1.2,
                        "head" => 1.0,
                        "legs" => 1.0,
                        "trinket" => 0.6,
                        _ => 0.8,
                    };

                    int budget = (int)(level * multiplier * weight);
                    Console.WriteLine($"Budget: {budget}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "What a quest is worth",
                Prompt = "A quest is worth a share of the XP the hero needs for the next level: `main` 20%, `side` 8%, `hidden` 12% and `repeatable` 3%. Anything else is worth 0. Look up the percent with a switch expression, work out the XP from `xpToNext`, and print `This {questType} quest is worth {xp} XP.` It should print `This side quest is worth 80 XP.`",
                StarterCode = """
                    string questType = "side";
                    int xpToNext = 1000;
                    // Look up the percent, then work out and print the XP.
                    """,
                ExpectedOutput = "This side quest is worth 80 XP.",
                MustContain = ["questType switch"],
                MustNotContain = ["80"],
                Hint = "The switch expression gives an int percent. Then xpToNext * percent / 100 is the XP.",
                Solution = """
                    string questType = "side";
                    int xpToNext = 1000;

                    int percent = questType switch
                    {
                        "main" => 20,
                        "side" => 8,
                        "hidden" => 12,
                        "repeatable" => 3,
                        _ => 0,
                    };

                    int xp = xpToNext * percent / 100;
                    Console.WriteLine($"This {questType} quest is worth {xp} XP.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Arms that calculate",
                Prompt = "Each weapon's damage comes from a stat: a `dagger` does 4 + Finesse × 2, an `axe` 9 + Might × 2, and a `staff` 3 + Lore × 3. Anything else does 1. Work it out with one switch expression whose arms are calculations, and print `You strike for {damage}.` It should print `You strike for 24.`",
                StarterCode = """
                    string weapon = "staff";
                    int might = 5;
                    int finesse = 3;
                    int lore = 7;
                    // Work out damage with a switch expression, then print it.
                    """,
                ExpectedOutput = "You strike for 24.",
                MustContain = ["weapon switch"],
                MustNotContain = ["24"],
                Hint = "An arm's result can be any expression: \"staff\" => 3 + lore * 3,",
                Solution = """
                    string weapon = "staff";
                    int might = 5;
                    int finesse = 3;
                    int lore = 7;

                    int damage = weapon switch
                    {
                        "dagger" => 4 + finesse * 2,
                        "axe" => 9 + might * 2,
                        "staff" => 3 + lore * 3,
                        _ => 1,
                    };

                    Console.WriteLine($"You strike for {damage}.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Salvage or sell",
                Prompt = """
                    An item's vendor price is its level × a price per level: `Common` 2, `Uncommon` 4, `Rare` 10, `Epic` 30, anything else 1. A duplicate rare becomes salvage worth 3 times its vendor price, and a duplicate epic 5 times. Every other item, duplicate or not, just sells at the vendor price.

                    Use switch expressions for the price per level and for the duplicate multiplier. Print `Salvage value: {value} gold` when the item is salvage, and `Vendor price: {value} gold` otherwise. This duplicate level 12 rare should print `Salvage value: 360 gold`.
                    """,
                StarterCode = """
                    int level = 12;
                    string rarity = "Rare";
                    bool isDuplicate = true;
                    // Work out the vendor price and whether the item is salvage, then print one line.
                    """,
                ExpectedOutput = "Salvage value: 360 gold",
                MustContain = ["rarity switch"],
                MustNotContain = ["120", "360"],
                Hint = "Look up the price per level and a duplicate multiplier (3, 5 or 1) with two switch expressions. Use the multiplier only when isDuplicate is true, with ?:. Then a multiplier above 1 means salvage.",
                Solution = """
                    int level = 12;
                    string rarity = "Rare";
                    bool isDuplicate = true;

                    int pricePerLevel = rarity switch
                    {
                        "Common" => 2,
                        "Uncommon" => 4,
                        "Rare" => 10,
                        "Epic" => 30,
                        _ => 1,
                    };

                    int duplicateMultiplier = rarity switch
                    {
                        "Rare" => 3,
                        "Epic" => 5,
                        _ => 1,
                    };

                    int vendorPrice = level * pricePerLevel;
                    int salvageMultiplier = isDuplicate ? duplicateMultiplier : 1;

                    string line = salvageMultiplier > 1
                        ? $"Salvage value: {vendorPrice * salvageMultiplier} gold"
                        : $"Vendor price: {vendorPrice} gold";
                    Console.WriteLine(line);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.6.d1",
                Prompt = "A blessed die can roll above 6, and anything from 6 up should count as a critical, so this should print `Roll 7: critical`. It compiles with warning CS8509, then crashes with a **SwitchExpressionException**.",
                BrokenCode = """
                    int roll = 7;

                    string result = roll switch
                    {
                        1 => "fumble",
                        2 => "graze",
                        3 => "hit",
                        4 => "hit",
                        5 => "hit",
                        6 => "critical",
                    };

                    Console.WriteLine($"Roll {roll}: {result}");
                    """,
                ExpectedOutput = "Roll 7: critical",
                Hint = "Every roll that isn't 1 to 5 should be a critical. Which arm matches everything that's left?",
                Solution = """
                    int roll = 7;

                    string result = roll switch
                    {
                        1 => "fumble",
                        2 => "graze",
                        3 => "hit",
                        4 => "hit",
                        5 => "hit",
                        _ => "critical",
                    };

                    Console.WriteLine($"Roll {roll}: {result}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.6.d2",
                Prompt = "Should print `Weight: 0.8`. The compiler says **CS8505**: a default literal 'default' is not valid as a pattern.",
                BrokenCode = """
                    string slot = "feet";

                    double weight = slot switch
                    {
                        "weapon" => 1.6,
                        "chest" => 1.2,
                        default => 0.8,
                    };

                    Console.WriteLine($"Weight: {weight}");
                    """,
                ExpectedOutput = "Weight: 0.8",
                Hint = "default belongs to switch statements. What's the catch-all in a switch expression?",
                Solution = """
                    string slot = "feet";

                    double weight = slot switch
                    {
                        "weapon" => 1.6,
                        "chest" => 1.2,
                        _ => 0.8,
                    };

                    Console.WriteLine($"Weight: {weight}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.6.d3",
                Prompt = "Should print `Legend`. The compiler says **CS8510**: the pattern is unreachable, because a previous arm already handles it.",
                BrokenCode = """
                    int level = 60;

                    string title = level switch
                    {
                        _ => "Adventurer",
                        60 => "Legend",
                    };

                    Console.WriteLine(title);
                    """,
                ExpectedOutput = "Legend",
                Hint = "The first matching arm wins, and _ matches everything.",
                Solution = """
                    int level = 60;

                    string title = level switch
                    {
                        60 => "Legend",
                        _ => "Adventurer",
                    };

                    Console.WriteLine(title);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `_` mean in a switch expression?",
                null,
                ["Match anything: it's the catch-all arm", "Match nothing", "Match only an empty string", "Repeat the arm above"],
                0,
                "It's called the discard. Put it last, because the first matching arm wins."),
            new QuizQuestion(
                "What happens when no arm matches while the program runs?",
                null,
                ["It throws a SwitchExpressionException", "It gives 0", "It gives the last arm's value", "It skips the line"],
                0,
                "The compiler warns about this with CS8509. A _ arm prevents it."),
            new QuizQuestion(
                "To work out one value from several cases, which fits best?",
                null,
                ["A switch expression", "A switch statement with an assignment in every section", "Separate ifs", "Nested ifs"],
                0,
                "A switch expression gives the value directly, with no variable to set in every branch."),
            new QuizQuestion(
                "Why is `default => 0` wrong in a switch expression?",
                null,
                ["Switch expressions use _ for the catch-all; default isn't a pattern", "default must come first", "0 isn't allowed as a result", "default needs a break"],
                0,
                "That's CS8505. default: belongs to switch statements."),
            new QuizQuestion(
                "Which can a switch expression arm hold?",
                null,
                ["One expression, such as 3 + lore * 3", "Several statements and a break", "A case label and a colon", "Any statement at all"],
                0,
                "When a case needs several statements, use a switch statement."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.6.c1", "How is a switch expression written?", "value switch { pattern => result, ..., _ => fallback }; Each arm gives a value, and the whole thing is one expression."),
            new RecapCard("1.7.6.c2", "What does warning CS8509 mean?", "Some inputs have no arm. If one turns up, a SwitchExpressionException crashes the program. Add a _ arm."),
            new RecapCard("1.7.6.c3", "Switch statement or switch expression?", "The expression to choose a value. The statement to run several statements for a case."),
            new RecapCard("1.7.6.c4", "Why does the order of arms matter?", "The first matching arm wins. An arm hidden by an earlier one is CS8510, so put _ last."),
        ],
    };

    private static LessonContent FirstLookAtPatternMatching() => new()
    {
        LessonId = "1.7.7",
        Concept = """
            A **pattern** describes a shape a value might have: "exactly 60", "less than 25", "between 1 and 9", "null". **Pattern matching** means testing a value against a pattern. You've already done it: every arm of a switch expression starts with a pattern, and so far they've all been single constants. This lesson adds patterns that describe whole ranges and combinations.

            Think of a gatekeeper with a description instead of a name: "Let in anyone between level 10 and 19, or anyone carrying the seal." He doesn't need a list of every hero. He checks each one against the description.

            **The `is` operator** tests a value against a pattern and gives a bool:

            ```
            if (level is >= 10 and <= 19)
            {
                Console.WriteLine("Welcome to the Ashen Hills.");
            }
            ```

            **Three kinds of pattern for now:**

            - **Constant patterns** match one value: `level is 60`, `rune is 'F'`, `name is "Ayla"`, `text is null`.
            - **Relational patterns** match a range: `<`, `>`, `<=` or `>=`, followed by a constant. `health is < 25` means "health is less than 25".
            - **Logical patterns** combine patterns with the words `and`, `or` and `not`: `level is >= 1 and <= 9`, `key is 'n' or 's' or 'e' or 'w'`, `text is not null`. Brackets group them, as in `rune is not ('F' or 'I')`.

            Notice the value is written once. `level is >= 1 and <= 9` reads like English, and there's no second `level` to mistype.

            **The same patterns work in switches.** In a switch expression, they let arms cover ranges:

            ```
            string band = level switch
            {
                <= 9 => "the starter band",
                <= 19 => "the second band",
                _ => "a higher band",
            };
            ```

            And in a switch statement, after `case`: `case >= 95:` or `case "y" or "yes":`. With patterns, labels can overlap, so order matters again: the first match wins, just as in an `else if` chain.

            **The rules:**

            1. **Patterns hold constants.** `health is < lowHealth` doesn't compile when `lowHealth` is an ordinary variable: the compiler expects a constant value. Make it a `const`, or use a normal comparison, `health < lowHealth`.
            2. **`and`, `or` and `not` belong to patterns. `&&`, `||` and `!` belong to bools.** `level is >= 10 && <= 19` doesn't compile: `&&` needs a whole bool expression on its right, and `<= 19` on its own isn't one. Inside a pattern, use the words.
            3. **`not` binds tightest, then `and`, then `or`.** So `rune is not 'F' or 'I'` means `(not 'F') or 'I'`, which is true for every rune except `'F'`. To say "neither", bracket it: `rune is not ('F' or 'I')`.
            4. **The compiler checks the ranges.** In a switch expression, an arm hidden by earlier ones is **CS8510**, and gaps give **CS8509**. With arms like `< 0`, `0` and `> 0`, every int is covered, and the compiler knows it, so no `_` is needed.
            5. **`is null` is the clearest null check.** `Console.ReadLine()` gives a `string?`, which can be null. After `if (name is not null)`, the compiler knows `name` holds real text inside the block.

            Patterns can do much more: test types, look inside objects and match lists. Unit 2.15 covers them all.

            **Common errors:**

            - `&&` or `||` inside a pattern: use `and` and `or`.
            - A variable inside a pattern: the compiler expects a constant value.
            - **CS8510**: an arm that earlier patterns already cover.
            - `not` without brackets, which compiles and means something else.
            """,
        UnderTheHood = """
            `level is >= 1 and <= 9` compiles to the same comparisons you'd write by hand, `level >= 1 && level <= 9`, with one difference: `level` is read only once. That matters when the value comes from something slow or something with side effects, such as a method call.

            **Why constants?** For each switch, the compiler builds a decision tree (lesson 1.7.6). To build it, it has to know every value it's testing against while it compiles: that 9 comes before 19, that `< 0`, `0` and `> 0` leave no gaps. A variable's value is only known when the program runs, so the compiler couldn't plan the tests, check the order or prove that nothing is missing. That's the trade: patterns only take constants, and in return the compiler can check your logic.

            Here's the kind of mistake that buys you. In an `if` chain, `>= 50` before `>= 75` compiles without a murmur (lesson 1.7.2). In a switch expression, `>= 50 => "bruised"` before `>= 75 => "steady"` is CS8510, because the compiler can see that no value reaches the second arm.

            **`is null` and `== null`.** For a string, both work. The difference shows up in unit 2.10: a type can change what `==` means, but it can't change `is null`, which always checks for "no object at all". That's why modern C# prefers `is null` and `is not null`.

            **A short history.** C# 7 (2017) added `is` with type patterns, C# 8 (2019) switch expressions and property patterns, C# 9 (2020) the relational patterns and `and`, `or` and `not` from this lesson, and C# 11 (2022) list patterns. Each step let you say more about a value's shape without writing the checks out by hand.
            """,
        Examples =
        [
            new WorkedExample(
                "Level bands with ranges",
                """
                int level = 23;

                string band = level switch
                {
                    < 1 => "no real level",
                    <= 9 => "the starter band",
                    <= 19 => "the second band",
                    <= 29 => "the third band",
                    <= 60 => "the high bands",
                    _ => "beyond the level cap",
                };

                Console.WriteLine($"Level {level} is in {band}.");
                """,
                """
                The arms are relational patterns, tried from the top, like an `else if` chain.

                - 23 isn't below 1, or at most 9, or at most 19.
                - It is at most 29, so it gets `the third band`, and the rest are skipped.

                It prints `Level 23 is in the third band.` Now move the `<= 29` arm above `<= 19` and read the error: CS8510, because nothing could ever reach the `<= 19` arm. An `if` chain would have compiled without a word.
                """),
            new WorkedExample(
                "is with and, or and not",
                """
                char key = 'e';
                bool isDirection = key is 'n' or 's' or 'e' or 'w';
                Console.WriteLine($"Is '{key}' a direction? {isDirection}");

                int health = 18;
                if (health is > 0 and < 25)
                {
                    Console.WriteLine("You're badly hurt, but still standing.");
                }

                string? companion = null;
                if (companion is null)
                {
                    Console.WriteLine("You travel alone.");
                }
                """,
                """
                - `key is 'n' or 's' or 'e' or 'w'` names `key` once and lists the four constants. It prints `Is 'e' a direction? True`.
                - `health is > 0 and < 25` is a range with both ends: more than 0 and less than 25. 18 fits, so the message prints.
                - `companion` is a `string?` with no value yet. `is null` is true, so it prints `You travel alone.`

                Try `key = 'x'` and `health = 0`, and predict the output first.
                """),
            new WorkedExample(
                "Patterns after case",
                """
                int roll = 97;

                switch (roll)
                {
                    case < 25:
                        Console.WriteLine("Miss.");
                        break;
                    case >= 95:
                        Console.WriteLine("Critical hit!");
                        break;
                    default:
                        Console.WriteLine("Hit.");
                        break;
                }

                string answer = "yes";
                switch (answer)
                {
                    case "y" or "yes":
                        Console.WriteLine("You take the quest.");
                        break;
                    default:
                        Console.WriteLine("You walk on.");
                        break;
                }
                """,
                """
                Switch statements take patterns too.

                - A roll from 0 to 99 misses below 25, so a same-level attack hits 75% of the time. 97 is at least 95, so it prints `Critical hit!`. Everything between falls to `default`: a normal hit.
                - `case "y" or "yes":` does in one label what stacked labels did in lesson 1.7.5. It prints `You take the quest.`
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 9;
                Console.WriteLine(level is >= 1 and <= 9);
                Console.WriteLine(level is < 5 or > 8);
                """,
                "What does this print?",
                ["True, then True", "True, then False", "False, then True", "False, then False"],
                0,
                "9 is between 1 and 9, inclusive. And 9 isn't below 5, but it is above 8, so the or pattern matches too."),
            new PredictQuestion(
                """
                int health = 0;
                string state = health switch
                {
                    > 50 => "strong",
                    > 0 => "weak",
                    _ => "down",
                };
                Console.WriteLine(state);
                """,
                "What does this print?",
                ["down", "weak", "strong", "An error, because 0 has no arm"],
                0,
                "0 isn't more than 50 or more than 0, so it reaches the discard arm."),
            new PredictQuestion(
                """
                char rune = 'I';
                Console.WriteLine(rune is not 'F' or 'I');
                Console.WriteLine(rune is not ('F' or 'I'));
                """,
                "What does this print?",
                ["True, then False", "False, then False", "True, then True", "False, then True"],
                0,
                "not binds first, so the first line is (not 'F') or 'I', which 'I' matches. The second means neither 'F' nor 'I'."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.7.e1",
                Tier = ExerciseTier.Core,
                Title = "In the band",
                Prompt = "Store `level is >= 10 and <= 19` in `inBand`, and print `In band: {inBand}`. The hero is level 14, so it should print `In band: True`.",
                StarterCode = """
                    int level = 14;
                    // Store whether level is from 10 to 19, using is, then print it.
                    """,
                ExpectedOutput = "In band: True",
                MustContain = ["is >= 10 and <= 19"],
                MustNotContain = ["&&", "True"],
                Hint = "bool inBand = level is >= 10 and <= 19;",
                Solution = """
                    int level = 14;
                    bool inBand = level is >= 10 and <= 19;
                    Console.WriteLine($"In band: {inBand}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A real rune",
                Prompt = "The only runes are `F`, `I`, `W` and `E`: fire, ice, wind and earth. Use `is` with `or` to store whether `rune` is one of them, and print `Rune W is real: {isReal}`. It should print `Rune W is real: True`.",
                StarterCode = """
                    char rune = 'W';
                    // Store whether rune is F, I, W or E, then print it.
                    """,
                ExpectedOutput = "Rune W is real: True",
                MustContain = [" or "],
                MustNotContain = ["||", "True"],
                Hint = "Char constants go in single quotes: rune is 'F' or 'I' or ...",
                Solution = """
                    char rune = 'W';
                    bool isReal = rune is 'F' or 'I' or 'W' or 'E';
                    Console.WriteLine($"Rune {rune} is real: {isReal}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Health with patterns",
                Prompt = "Set `state` with a switch expression whose arms are relational patterns on `percent`: 75 or more is `steady`, 50 or more `bruised`, 25 or more `bleeding`, more than 0 `barely standing`, and anything else `down`. It should print `You are bleeding.`",
                StarterCode = """
                    int health = 70;
                    int maxHealth = 200;
                    int percent = health * 100 / maxHealth;
                    // Set state with a switch expression, then print it.
                    """,
                ExpectedOutput = "You are bleeding.",
                MustContain = ["percent switch", ">= 75 =>"],
                Hint = "Arms like >= 75 => \"steady\", are tried from the top, so start with the highest threshold.",
                Solution = """
                    int health = 70;
                    int maxHealth = 200;
                    int percent = health * 100 / maxHealth;

                    string state = percent switch
                    {
                        >= 75 => "steady",
                        >= 50 => "bruised",
                        >= 25 => "bleeding",
                        > 0 => "barely standing",
                        _ => "down",
                    };

                    Console.WriteLine($"You are {state}.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e4",
                Tier = ExerciseTier.Core,
                Title = "No name at all",
                Prompt = "The check types nothing, so `Console.ReadLine()` gives back `null`. Use `is null` to print `You stay silent.` when there's no name, and `Hello, {name}!` otherwise. It should print `You stay silent.`",
                StarterCode = """
                    string? name = Console.ReadLine();
                    // Check name with is null.
                    """,
                ExpectedOutput = "You stay silent.",
                MustContain = ["is null"],
                Hint = "if (name is null) { ... } else { ... }",
                Solution = """
                    string? name = Console.ReadLine();

                    if (name is null)
                    {
                        Console.WriteLine("You stay silent.");
                    }
                    else
                    {
                        Console.WriteLine($"Hello, {name}!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Patterns after case",
                Prompt = "Rewrite this chain as a switch statement on `roll`, with `case >= 95:` and `case >= 25:` sections and a `default`, and no `else` left. It should still print `Miss.`",
                StarterCode = """
                    int roll = 12;

                    if (roll >= 95)
                    {
                        Console.WriteLine("Critical hit!");
                    }
                    else if (roll >= 25)
                    {
                        Console.WriteLine("Hit.");
                    }
                    else
                    {
                        Console.WriteLine("Miss.");
                    }
                    """,
                ExpectedOutput = "Miss.",
                MustContain = ["case >= 95:", "case >= 25:", "default:"],
                MustNotContain = ["else"],
                Hint = "Patterns can overlap, so order matters: put case >= 95: above case >= 25:, as the chain does.",
                Solution = """
                    int roll = 12;

                    switch (roll)
                    {
                        case >= 95:
                            Console.WriteLine("Critical hit!");
                            break;
                        case >= 25:
                            Console.WriteLine("Hit.");
                            break;
                        default:
                            Console.WriteLine("Miss.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Not null and not empty",
                Prompt = "The check presses Enter without typing, so the name is an empty string. Print `Welcome, {name}.` only when the name is neither null nor empty, using `is not (null or \"\")`. Otherwise print `A hero needs a name.` It should print `A hero needs a name.`",
                StarterCode = """
                    string? name = Console.ReadLine();
                    // Welcome the hero only if name is neither null nor "".
                    """,
                ExpectedOutput = "A hero needs a name.",
                Input = [""],
                MustContain = ["is not (null or \"\")"],
                Hint = "The brackets matter: not (null or \"\") means neither of them.",
                Solution = """
                    string? name = Console.ReadLine();

                    if (name is not (null or ""))
                    {
                        Console.WriteLine($"Welcome, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("A hero needs a name.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Every int covered",
                Prompt = "Describe the purse with a switch expression on `gold` that has no `_` arm: below 0 is `in debt`, 0 is `empty`, 1 is `one coin`, and more than 1 is `{gold} coins`. Those four patterns cover every int, so the compiler won't warn. Print `Purse: {purse}`. It should print `Purse: in debt`.",
                StarterCode = """
                    int gold = -3;
                    // Set purse with a switch expression that has no _ arm, then print it.
                    """,
                ExpectedOutput = "Purse: in debt",
                MustContain = ["gold switch", "< 0 =>"],
                MustNotContain = ["_ =>"],
                Hint = "Four arms: < 0, 0, 1 and > 1. The last result can be an interpolated string.",
                Solution = """
                    int gold = -3;

                    string purse = gold switch
                    {
                        < 0 => "in debt",
                        0 => "empty",
                        1 => "one coin",
                        > 1 => $"{gold} coins",
                    };

                    Console.WriteLine($"Purse: {purse}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The world clock",
                Prompt = """
                    Turn an hour of the day into words with a switch expression of patterns:

                    - Below 0 or above 23: `a broken clock`
                    - 0 to 4: `deep night`
                    - 5 to 7: `dawn`
                    - 8 to 11: `morning`
                    - 12 to 16: `afternoon`
                    - 17 to 20: `evening`
                    - 21 to 23: `night`

                    Print `{hour}:00 is {timeOfDay}.` Then, using `is` with `or`, print `Wolves roam the roads.` when the hour is from 21 to 23 or from 0 to 4. The hour is 22, so it should print `22:00 is night.` and `Wolves roam the roads.`
                    """,
                StarterCode = """
                    int hour = 22;
                    // Name the time of day, then warn about wolves at night.
                    """,
                ExpectedOutput = "22:00 is night.\nWolves roam the roads.",
                MustContain = ["hour switch", " or ", "if (hour is"],
                MustNotContain = ["&&", "||"],
                Hint = "Start with the broken clock: < 0 or > 23. After that, each arm only needs its upper end: < 5, < 8 and so on, with _ for the last stretch. For the wolves, hour is (>= 21 and <= 23) or (>= 0 and <= 4).",
                Solution = """
                    int hour = 22;

                    string timeOfDay = hour switch
                    {
                        < 0 or > 23 => "a broken clock",
                        < 5 => "deep night",
                        < 8 => "dawn",
                        < 12 => "morning",
                        < 17 => "afternoon",
                        < 21 => "evening",
                        _ => "night",
                    };

                    Console.WriteLine($"{hour}:00 is {timeOfDay}.");

                    if (hour is (>= 21 and <= 23) or (>= 0 and <= 4))
                    {
                        Console.WriteLine("Wolves roam the roads.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.7.d1",
                Prompt = "Should print `Welcome to the Ashen Hills.` It doesn't compile: `&&` needs a whole bool expression on its right, and `<= 19` on its own isn't one.",
                BrokenCode = """
                    int level = 15;

                    if (level is >= 10 && <= 19)
                    {
                        Console.WriteLine("Welcome to the Ashen Hills.");
                    }
                    """,
                ExpectedOutput = "Welcome to the Ashen Hills.",
                Hint = "Inside a pattern, combine with words, not symbols.",
                Solution = """
                    int level = 15;

                    if (level is >= 10 and <= 19)
                    {
                        Console.WriteLine("Welcome to the Ashen Hills.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.7.d2",
                Prompt = "Fire and ice runes flare, and any other rune fizzles. This is an ice rune, so it should print `The rune flares.`, but it prints `The rune fizzles.`",
                BrokenCode = """
                    char rune = 'I';

                    if (rune is not 'F' or 'I')
                    {
                        Console.WriteLine("The rune fizzles.");
                    }
                    else
                    {
                        Console.WriteLine("The rune flares.");
                    }
                    """,
                ExpectedOutput = "The rune flares.",
                Hint = "not binds tighter than or. What does the pattern mean as written, and where do the brackets belong?",
                Solution = """
                    char rune = 'I';

                    if (rune is not ('F' or 'I'))
                    {
                        Console.WriteLine("The rune fizzles.");
                    }
                    else
                    {
                        Console.WriteLine("The rune flares.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.7.d3",
                Prompt = "Should print `Drink a potion!` It doesn't compile: the compiler expects a constant value in the pattern, and `lowHealth` is an ordinary variable.",
                BrokenCode = """
                    int health = 20;
                    int lowHealth = 25;

                    if (health is < lowHealth)
                    {
                        Console.WriteLine("Drink a potion!");
                    }
                    """,
                ExpectedOutput = "Drink a potion!",
                Hint = "Patterns need values the compiler knows while compiling. lowHealth never changes, so it can be a constant.",
                Solution = """
                    int health = 20;
                    const int LowHealth = 25;

                    if (health is < LowHealth)
                    {
                        Console.WriteLine("Drink a potion!");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `level is >= 1 and <= 9` mean?",
                null,
                ["level is from 1 to 9, inclusive", "level is 1 or 9", "level is at least 9", "It's an error"],
                0,
                "Both relational patterns must match, so level is at least 1 and at most 9."),
            new QuizQuestion(
                "Which words combine patterns?",
                null,
                ["and, or, not", "&&, ||, !", "Both sets work", "Neither: patterns can't be combined"],
                0,
                "&&, || and ! join bools. Inside a pattern, use the words."),
            new QuizQuestion(
                "Why can't you write `health is < limit` when `limit` is an ordinary variable?",
                null,
                ["Patterns need constants, which the compiler knows while compiling", "limit must be a double", "is only works with strings", "< isn't allowed in patterns"],
                0,
                "Make limit a const, or use a plain comparison: health < limit."),
            new QuizQuestion(
                "What does `c is not 'a' or 'b'` mean?",
                null,
                ["(not 'a') or 'b', which is true for everything except 'a'", "c is neither 'a' nor 'b'", "c is 'a' or 'b'", "It's an error"],
                0,
                "not binds tightest. For \"neither\", write c is not ('a' or 'b')."),
            new QuizQuestion(
                "A switch expression has arms `< 0`, `0` and `> 0` on an int. Does it need `_`?",
                null,
                ["No: the compiler can see that every int is covered", "Yes: every switch expression needs _", "Yes, or it won't compile", "Only if the int is negative"],
                0,
                "The compiler checks ranges in patterns, so it knows there's no gap."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.7.c1", "What does the is operator do?", "It tests a value against a pattern, such as is 0, is < 25 or is not null, and gives a bool."),
            new RecapCard("1.7.7.c2", "Name three kinds of pattern.", "Constant (is 60, is null), relational (is >= 10) and logical (and, or, not)."),
            new RecapCard("1.7.7.c3", "Why bracket a not pattern?", "not binds tightest: not 'a' or 'b' means (not 'a') or 'b'. Write not ('a' or 'b') for \"neither\"."),
            new RecapCard("1.7.7.c4", "Why must patterns use constants?", "So the compiler can plan the tests, check the order of arms (CS8510) and spot gaps (CS8509)."),
        ],
    };

    private static LessonContent GuardClausesAndEarlyReturns() => new()
    {
        LessonId = "1.7.8",
        Concept = """
            Some checks aren't really a choice between two equal paths. They're problems: the input isn't a number, the hero can't afford it, the bag is full. Handle them with nesting, and the real work ends up buried inside:

            ```
            if (gold >= Price)
            {
                if (bagSpace > 0)
                {
                    // the real work, two levels deep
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
            ```

            A **guard clause** turns this inside out. It checks for a problem first, deals with it, and leaves straight away with an **early return**. The real work then runs at the top level, with no nesting at all:

            ```
            if (gold < Price)
            {
                Console.WriteLine("You can't afford it.");
                return;
            }

            if (bagSpace == 0)
            {
                Console.WriteLine("Your bag is full.");
                return;
            }

            // the real work, not nested at all
            ```

            Think of a quest-giver who checks you over before she tells her story. Too low a level? Come back later. Already helped her? Thank you again. Otherwise, sit down: here's what happened. She sends people away at the door, and everyone still there hears the whole story.

            **`return`** ends the method it's in. Your top-level statements are compiled into a method (lesson 1.2.4), so at the top level, `return;` ends the whole program. In unit 1.9, every method you write can use guard clauses in the same way, and there `return` can also hand back a value.

            **Writing a guard:**

            1. **Test for the problem, not the good case.** The rule "you can buy it when `gold >= Price`" becomes the guard `if (gold < Price)`. Flipping a condition is easy to get wrong at the edge: the opposite of `>=` is `<`, not `<=`. Lesson 1.7.9 covers flipping conditions properly.
            2. **Handle it next to the check.** Print the message, then `return;`. Each problem sits with its answer.
            3. **Order the guards.** Put first the ones that make later checks meaningless: there's no point checking the price if the input isn't a number.
            4. **Keep the main path flat.** After the guards, the code can rely on everything they ruled out.

            **Guards teach the compiler too.** After `if (!int.TryParse(text, out int gold)) { ...; return; }`, `gold` is still in scope, because an `out` variable declared in an `if` condition lives on after the `if`. And every route that reaches the next line parsed successfully. After `if (name is null) { ...; return; }`, the compiler knows `name` isn't null from there on, so it won't warn when you use it.

            **Code after a return.** A statement straight after `return` in the same block can never run. The compiler warns with **CS0162: Unreachable code detected**. Move the statement above the `return`, or delete it.

            **When not to.** Guards are for "this can't go on". When both outcomes are ordinary, like day and night, use `if`/`else`.

            **Common errors:**

            - A guard that forgets its `return`, so the main path runs anyway.
            - A guard flipped wrongly, such as `gold <= Price` for "can't afford", which turns away a hero with exactly enough.
            - **CS0162** (a warning): code after a `return`.
            """,
        UnderTheHood = """
            Top-level statements are compiled into a hidden method, the program's entry point (lesson 1.2.4). `return;` leaves that method, and when the entry point finishes, the program ends. That's all an early return is: leaving a method before its last line.

            In IL, `return` becomes the `ret` instruction, or a jump to a shared `ret` at the end of the method. Either way, the statements after it in the same block can't be reached by any route, and the compiler's flow analysis (lesson 1.7.1) notices. It reports CS0162 on the first unreachable statement. It's a warning, not an error: unreachable code is harmless, just almost always a mistake.

            Guard clauses suit flow analysis because the route past a guard is narrow. After `if (gold < Price) { ...; return; }`, the only route to the next line is the one where `gold < Price` was false. The compiler doesn't track numbers like that, but it does track two things you've met: **definite assignment** and **null state**. After `if (name is null) { ...; return; }`, the only route left is the one where `name` wasn't null, so from there on it's treated as not null. `int.TryParse` is marked so that the compiler knows the text it was given wasn't null whenever it returns true.

            **One exit or many?** Older advice, from languages where a function had to clean up after itself by hand, said every function should have exactly one `return`, at the end. In C#, clean-up can be guaranteed wherever you leave (`finally` in lesson 4.1.3, `using` in lesson 4.6.3), so modern C# style prefers guard clauses: deal with the special cases first and keep the main path easy to read. Unit 4.2 takes guard clauses further, with ready-made helpers for checking arguments.
            """,
        Examples =
        [
            new WorkedExample(
                "Buying a lantern",
                """
                int gold = 40;
                int bagSpace = 0;
                const int Price = 25;

                if (gold < Price)
                {
                    Console.WriteLine($"The lantern costs {Price}. You need {Price - gold} more gold.");
                    return;
                }

                if (bagSpace == 0)
                {
                    Console.WriteLine("Your bag is full.");
                    return;
                }

                gold -= Price;
                bagSpace--;
                Console.WriteLine($"You buy the lantern. Gold left: {gold}.");
                """,
                """
                Two guards protect the purchase.

                - The first checks for the problem "not enough gold": `gold < Price`. 40 isn't less than 25, so the hero passes.
                - The second checks for a full bag. `bagSpace` is 0, so it prints `Your bag is full.`, and `return` ends the program there.
                - The purchase at the bottom never runs, and no gold is taken.

                Set `bagSpace` to `3`: both guards pass, and it prints `You buy the lantern. Gold left: 15.` Then set `gold` to `10` and see the first guard stop it.
                """),
            new WorkedExample(
                "Guards that teach the compiler",
                """
                string? name = "Ayla";
                string goldText = "35";

                if (name is null)
                {
                    Console.WriteLine("Every hero needs a name.");
                    return;
                }

                if (!int.TryParse(goldText, out int gold))
                {
                    Console.WriteLine("That isn't a number of coins.");
                    return;
                }

                Console.WriteLine($"{name.ToUpper()} sets out with {gold} gold.");
                """,
                """
                - `name` is a `string?`, a string that's allowed to be null, like the one `Console.ReadLine()` gives back. After the first guard, the compiler treats it as not null, so `name.ToUpper()` gets no warning.
                - The second guard parses the text. `gold` is declared in the `if` condition, but it's still in scope after the `if`, and the only route that gets past is the one where the parse worked.

                It prints `AYLA sets out with 35 gold.` Change `goldText` to `"lots"` and the second guard ends the program instead.
                """),
            new WorkedExample(
                "Nothing runs after return",
                """
                Console.WriteLine("You reach the old bridge.");
                Console.WriteLine("It has collapsed into the river.");
                return;
                Console.WriteLine("You cross the bridge.");
                """,
                """
                `return` ends the program after the second line, so it prints only `You reach the old bridge.` and `It has collapsed into the river.`

                Look at the last line: it's marked with warning **CS0162: Unreachable code detected**, because no route can ever reach it. The program still runs, since a warning isn't an error, but the warning nearly always points at a mistake.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 3;
                if (gold < 5)
                {
                    Console.WriteLine("Too poor.");
                    return;
                }
                Console.WriteLine("You buy bread.");
                Console.WriteLine("Done.");
                """,
                "What does this print?",
                ["Only Too poor.", "Too poor., then Done.", "Too poor., You buy bread. and Done.", "An error: return needs a value"],
                0,
                "The guard fires, and return ends the program straight away. Nothing after it runs."),
            new PredictQuestion(
                """
                Console.WriteLine("Start");
                return;
                Console.WriteLine("End");
                """,
                "What happens?",
                ["It prints Start, with a warning that the last line can never run", "It prints Start, then End", "Error: return isn't allowed at the top level", "It prints nothing"],
                0,
                "return ends the program. The last line is unreachable, which is warning CS0162."),
            new PredictQuestion(
                """
                string text = "12";
                if (!int.TryParse(text, out int arrows))
                {
                    Console.WriteLine("Not a number.");
                    return;
                }
                Console.WriteLine(arrows * 2);
                """,
                "What does this print?",
                ["24", "Error CS0103: arrows doesn't exist here", "Not a number.", "12"],
                0,
                "The parse works, so the guard doesn't fire. arrows was declared in the if condition, and it stays in scope after the if."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Too poor to rest",
                Prompt = "A room costs 1 gold. Add a guard clause above the last line: when `gold` is less than 1, print `You can't afford a room.` and `return`. The hero has no gold, so it should print only `You can't afford a room.`",
                StarterCode = """
                    int gold = 0;
                    // Add a guard clause here.
                    Console.WriteLine("You sleep at the inn.");
                    """,
                ExpectedOutput = "You can't afford a room.",
                MustContain = ["return;"],
                Hint = "if (gold < 1) { print the message; return; }",
                Solution = """
                    int gold = 0;

                    if (gold < 1)
                    {
                        Console.WriteLine("You can't afford a room.");
                        return;
                    }

                    Console.WriteLine("You sleep at the inn.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Flip it into a guard",
                Prompt = "The main job is buried inside the `if`. Rewrite it with a guard clause for heroes below level 5, so there's no `else` left and the quest lines sit at the top level. The hero is level 4, so it should print `Come back when you're level 5.`",
                StarterCode = """
                    int level = 4;

                    if (level >= 5)
                    {
                        Console.WriteLine("The elder tells you of the stolen bell.");
                        Console.WriteLine("Quest accepted: The Silent Bell.");
                    }
                    else
                    {
                        Console.WriteLine("Come back when you're level 5.");
                    }
                    """,
                ExpectedOutput = "Come back when you're level 5.",
                MustContain = ["return;"],
                MustNotContain = ["else"],
                Hint = "The opposite of level >= 5 is level < 5. That's the guard; the else block's line goes inside it, followed by return;.",
                Solution = """
                    int level = 4;

                    if (level < 5)
                    {
                        Console.WriteLine("Come back when you're level 5.");
                        return;
                    }

                    Console.WriteLine("The elder tells you of the stolen bell.");
                    Console.WriteLine("Quest accepted: The Silent Bell.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Whole arrows only",
                Prompt = "Add a guard that uses `!int.TryParse(text, out int arrows)`: when the text isn't a whole number, print `Arrows come in whole numbers.` and `return`. The check types `lots`, so it should print `Arrows come in whole numbers.`",
                StarterCode = """
                    string? text = Console.ReadLine();
                    // Add a guard that parses text into arrows.
                    Console.WriteLine($"You buy {arrows} arrows.");
                    """,
                ExpectedOutput = "Arrows come in whole numbers.",
                Input = ["lots"],
                MustContain = ["!int.TryParse(", "return;"],
                Hint = "The ! flips TryParse's answer, so the guard fires when parsing fails. arrows stays in scope after the if.",
                Solution = """
                    string? text = Console.ReadLine();

                    if (!int.TryParse(text, out int arrows))
                    {
                        Console.WriteLine("Arrows come in whole numbers.");
                        return;
                    }

                    Console.WriteLine($"You buy {arrows} arrows.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Fallen heroes don't swing",
                Prompt = "Add a guard: when `health` is 0 or less, print `You have fallen. Rest at the shrine.` and `return`. It should print only that line.",
                StarterCode = """
                    int health = 0;
                    // Add a guard clause here.
                    Console.WriteLine("You swing your sword.");
                    """,
                ExpectedOutput = "You have fallen. Rest at the shrine.",
                MustContain = ["return;"],
                Hint = "0 or less is health <= 0.",
                Solution = """
                    int health = 0;

                    if (health <= 0)
                    {
                        Console.WriteLine("You have fallen. Rest at the shrine.");
                        return;
                    }

                    Console.WriteLine("You swing your sword.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Three guards",
                Prompt = """
                    The hero types how much gold they have, to buy boots costing `Price`. Write three guards, in this order, each ending with `return`:

                    - The text isn't a whole number: print `That isn't a number.`
                    - The gold is less than `Price`: print `You need {Price - gold} more gold.`
                    - `bagSpace` is 0: print `Your bag is full.`

                    Otherwise, take the gold and print `You buy the boots. Gold left: {gold}.` The check types `60`, so it should print `Your bag is full.`
                    """,
                StarterCode = """
                    string? text = Console.ReadLine();
                    int bagSpace = 0;
                    const int Price = 45;
                    // Three guards, then the purchase.
                    """,
                ExpectedOutput = "Your bag is full.",
                Input = ["60"],
                MustContain = ["return;", "bagSpace == 0"],
                Hint = "The parse guard comes first, because the other two need the number it produces.",
                Solution = """
                    string? text = Console.ReadLine();
                    int bagSpace = 0;
                    const int Price = 45;

                    if (!int.TryParse(text, out int gold))
                    {
                        Console.WriteLine("That isn't a number.");
                        return;
                    }

                    if (gold < Price)
                    {
                        Console.WriteLine($"You need {Price - gold} more gold.");
                        return;
                    }

                    if (bagSpace == 0)
                    {
                        Console.WriteLine("Your bag is full.");
                        return;
                    }

                    gold -= Price;
                    Console.WriteLine($"You buy the boots. Gold left: {gold}.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Unreachable",
                Prompt = "The compiler warns **CS0162: Unreachable code detected**: the search line sits after `return`, so it never runs. Move it so the hero searches first. It should print `You search your bag.` and then `No potions left.`",
                StarterCode = """
                    int potions = 0;

                    if (potions == 0)
                    {
                        Console.WriteLine("No potions left.");
                        return;
                        Console.WriteLine("You search your bag.");
                    }

                    Console.WriteLine("You drink a potion.");
                    """,
                ExpectedOutput = "You search your bag.\nNo potions left.",
                Hint = "Nothing in a block runs after its return. The search belongs at the start of the block.",
                Solution = """
                    int potions = 0;

                    if (potions == 0)
                    {
                        Console.WriteLine("You search your bag.");
                        Console.WriteLine("No potions left.");
                        return;
                    }

                    Console.WriteLine("You drink a potion.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Untangle the ferry",
                Prompt = "This arrow code is three levels deep. Rewrite it as three guard clauses followed by the crossing, with no `else` left. Use `hour is < 6 or > 20` for the night guard. It should still print `The ferryman takes you across. Gold left: 5.`",
                StarterCode = """
                    int hour = 14;
                    int gold = 8;
                    bool hasIdol = false;
                    const int Fare = 3;

                    if (hour is >= 6 and <= 20)
                    {
                        if (gold >= Fare)
                        {
                            if (!hasIdol)
                            {
                                gold -= Fare;
                                Console.WriteLine($"The ferryman takes you across. Gold left: {gold}.");
                            }
                            else
                            {
                                Console.WriteLine("The ferryman won't carry that cursed thing.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("You can't pay the fare.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("The ferry doesn't run at night.");
                    }
                    """,
                ExpectedOutput = "The ferryman takes you across. Gold left: 5.",
                MustContain = ["return;", "hour is < 6 or > 20"],
                MustNotContain = ["else"],
                Hint = "Each if becomes a guard on its opposite: not daytime, not enough gold, carrying the idol. Each guard holds the message from the matching else.",
                Solution = """
                    int hour = 14;
                    int gold = 8;
                    bool hasIdol = false;
                    const int Fare = 3;

                    if (hour is < 6 or > 20)
                    {
                        Console.WriteLine("The ferry doesn't run at night.");
                        return;
                    }

                    if (gold < Fare)
                    {
                        Console.WriteLine("You can't pay the fare.");
                        return;
                    }

                    if (hasIdol)
                    {
                        Console.WriteLine("The ferryman won't carry that cursed thing.");
                        return;
                    }

                    gold -= Fare;
                    Console.WriteLine($"The ferryman takes you across. Gold left: {gold}.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The smith's repairs",
                Prompt = """
                    The check types two lines: an item's durability, then the hero's gold. Repairs cost `(100 - durability) / 5` gold. Write guards, in this order, each ending with `return`:

                    - Durability isn't a whole number: `Durability must be a number.`
                    - Durability is below 0 or above 100: `Durability runs from 0 to 100.`
                    - Durability is exactly 100: `It's already in perfect shape.`
                    - Gold isn't a whole number: `Gold must be a number.`
                    - The hero can't pay: `Repairs cost {cost} gold. You have {gold}.`

                    Otherwise, take the gold and print `The smith repairs it for {cost} gold. You have {gold} left.` The check types `35` and `9`, so it should print `Repairs cost 13 gold. You have 9.`
                    """,
                StarterCode = """
                    string? durabilityText = Console.ReadLine();
                    string? goldText = Console.ReadLine();
                    // Five guards, then the repair.
                    """,
                ExpectedOutput = "Repairs cost 13 gold. You have 9.",
                Input = ["35", "9"],
                MustContain = ["return;", "TryParse"],
                MustNotContain = ["13", "else"],
                Hint = "Parse with !int.TryParse(..., out int durability) and out int gold. A pattern makes the range guard short: durability is < 0 or > 100. Work out the cost after the gold guard, just before you need it.",
                Solution = """
                    string? durabilityText = Console.ReadLine();
                    string? goldText = Console.ReadLine();

                    if (!int.TryParse(durabilityText, out int durability))
                    {
                        Console.WriteLine("Durability must be a number.");
                        return;
                    }

                    if (durability is < 0 or > 100)
                    {
                        Console.WriteLine("Durability runs from 0 to 100.");
                        return;
                    }

                    if (durability == 100)
                    {
                        Console.WriteLine("It's already in perfect shape.");
                        return;
                    }

                    if (!int.TryParse(goldText, out int gold))
                    {
                        Console.WriteLine("Gold must be a number.");
                        return;
                    }

                    int cost = (100 - durability) / 5;
                    if (gold < cost)
                    {
                        Console.WriteLine($"Repairs cost {cost} gold. You have {gold}.");
                        return;
                    }

                    gold -= cost;
                    Console.WriteLine($"The smith repairs it for {cost} gold. You have {gold} left.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.8.d1",
                Prompt = "The hero can't afford the map, so this should print only `You can't afford the map.` Instead, it buys the map anyway and leaves the hero with -15 gold.",
                BrokenCode = """
                    int gold = 10;
                    const int Price = 25;

                    if (gold < Price)
                    {
                        Console.WriteLine("You can't afford the map.");
                    }

                    gold -= Price;
                    Console.WriteLine($"You buy the map. Gold left: {gold}.");
                    """,
                ExpectedOutput = "You can't afford the map.",
                Hint = "The guard notices the problem, but doesn't leave.",
                Solution = """
                    int gold = 10;
                    const int Price = 25;

                    if (gold < Price)
                    {
                        Console.WriteLine("You can't afford the map.");
                        return;
                    }

                    gold -= Price;
                    Console.WriteLine($"You buy the map. Gold left: {gold}.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.8.d2",
                Prompt = "The hero has 50 gold and the map costs 30, so this should print `You buy the map. Gold left: 20.` Instead, the guard turns the hero away.",
                BrokenCode = """
                    int gold = 50;
                    const int Price = 30;

                    if (gold >= Price)
                    {
                        Console.WriteLine("You can't afford the map.");
                        return;
                    }

                    gold -= Price;
                    Console.WriteLine($"You buy the map. Gold left: {gold}.");
                    """,
                ExpectedOutput = "You buy the map. Gold left: 20.",
                Hint = "A guard tests for the problem. Is gold >= Price the problem, or the good case?",
                Solution = """
                    int gold = 50;
                    const int Price = 30;

                    if (gold < Price)
                    {
                        Console.WriteLine("You can't afford the map.");
                        return;
                    }

                    gold -= Price;
                    Console.WriteLine($"You buy the map. Gold left: {gold}.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `return;` do in top-level statements?",
                null,
                ["It ends the program there", "It restarts the program", "It skips one line", "Nothing, because it only works in methods"],
                0,
                "Top-level statements are compiled into the program's entry point method, so leaving it ends the program."),
            new QuizQuestion(
                "What is a guard clause?",
                null,
                ["An if near the start that handles a case where the work can't go on, and leaves", "A comment explaining an if", "The else at the end of a chain", "A switch with a default"],
                0,
                "Guards deal with problems first, so the main path runs without nesting."),
            new QuizQuestion(
                "After `if (!int.TryParse(text, out int n)) { return; }`, can you use `n`?",
                null,
                ["Yes: it's in scope after the if, and the parse worked", "No: n only exists inside the if", "Only inside an else", "Only after declaring it again"],
                0,
                "An out variable declared in an if condition lives on after the if, and the guard only lets the successful route through."),
            new QuizQuestion(
                "What does warning CS0162 mean?",
                null,
                ["Some code can never run, such as a line straight after return", "A variable is never used", "A return is missing", "A guard clause is too long"],
                0,
                "It's Unreachable code detected. Move the line above the return or delete it."),
            new QuizQuestion(
                "The good case is `gold >= Price`. What should the guard test?",
                null,
                ["gold < Price", "gold <= Price", "gold > Price", "!gold >= Price"],
                0,
                "The opposite of >= is <. With <=, a hero with exactly enough gold would be turned away."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.8.c1", "What is a guard clause?", "An if near the start that checks for a case that stops the work, handles it and leaves with return, so the main path runs unindented."),
            new RecapCard("1.7.8.c2", "How do you write a guard's condition?", "Flip the good case: to protect code that needs gold >= Price, guard on gold < Price."),
            new RecapCard("1.7.8.c3", "What does return; do at the top level?", "It ends the program. Code after it in the same block can never run: warning CS0162."),
            new RecapCard("1.7.8.c4", "What do guards tell the compiler?", "Only the route where the guard didn't fire continues, so after if (name is null) return; the compiler treats name as not null."),
        ],
    };

    private static LessonContent BooleanLogicAndTruthTables() => new()
    {
        LessonId = "1.7.9",
        Concept = """
            Every decision in this unit comes down to a bool. When a condition is small, you can see at a glance whether it's right. When it grows, like `hasKey || isRogue && !isBarred`, mistakes hide in it, and the program compiles happily anyway. This lesson gives you the tools to be sure.

            **Truth tables.** A **truth table** lists every combination of inputs and the result for each one. Two bools have four combinations:

            ```
            a      b      a && b   a || b   a ^ b
            False  False  False    False    False
            False  True   False    True     True
            True   False  False    True     True
            True   True   True     True     False
            ```

            `!a` simply flips each value of `a`. Every extra input doubles the rows: three bools give 8, and four give 16. That's few enough to check by hand, and it's the only way to be completely sure what a condition does.

            Think of a lock with two levers. You don't argue about whether it opens. You try all four positions and write down what happens.

            **Laws worth knowing.** Each one can be proved by filling in a truth table:

            - **De Morgan's laws** (lesson 1.4.7): `!(a && b)` is `!a || !b`, and `!(a || b)` is `!a && !b`. To flip a whole condition, flip every part and swap `&&` with `||`.
            - **Flipping a comparison flips its edge too.** The opposite of `x > 5` is `x <= 5`, not `x < 5`. The opposite of `==` is `!=`.
            - **Absorption:** `a || (a && b)` is just `a`, and `a && (a || b)` is just `a`.
            - **Always true, never true:** `level >= 10 || level < 10` is true for every level, and `x > 5 && x < 3` is never true. Both compile. A condition like that is a bug.

            **Simplifying.** Shorter conditions have fewer places for bugs to hide:

            - `isAlive == true` is `isAlive`, and `isAlive == false` is `!isAlive`.
            - An `if`/`else` that only stores `true` or `false` can store the condition itself: `bool isHealthy = health > 30;`
            - `x > 10 && x > 5` is `x > 10`: the second test adds nothing.

            **Name your conditions.** A long condition reads better in named parts: `bool canRest = !inCombat && !isPoisoned;`, then `if (canRest)`. The name says what the rule means, and you can print it while you're checking it.

            **"If A, then B" as a check.** A rule like "anyone in the vault must carry the key" is only broken when someone is in the vault without the key: `inVault && !hasKey`. So the rule holds when `!inVault || hasKey`. This shape is called **implication**, and it's easy to get wrong. A truth table settles it in four rows.

            **Common errors:**

            - Flipping `>` into `<` instead of `<=`, so the edge value lands on the wrong side.
            - Half a De Morgan: `!(a && b)` rewritten as `!a && !b`.
            - `||` where you meant `&&`, giving a condition that's always true.
            """,
        UnderTheHood = """
            True and false have an algebra of their own, named after George Boole, who set it out in his 1854 book An Investigation of the Laws of Thought. In 1937, Claude Shannon showed in his master's thesis that electrical switching circuits can carry out Boole's algebra, and that the algebra can be used to design and simplify them. Every processor since has been built on that idea: billions of tiny switches wired into AND, OR, NOT and XOR gates. When your condition runs, it's carried out by gates like those.

            **In C#,** `&`, `|`, `^` and `!` on bools follow the truth tables exactly. `&&` and `||` give the same answer as `&` and `|` in every row. They only differ in what gets evaluated: when the left side already decides the row, they skip the right side (lesson 1.4.7). So a truth table tells you what a condition means, and short-circuiting only changes how much work it takes to find out.

            For two bools, `a ^ b` gives the same result as `a != b`, and `a == b` is true exactly when the two match, a relationship logicians call "if and only if".

            **Who simplifies?** The compiler and the JIT work to make your code fast, but they never change what it means, and they won't rewrite your logic to make it clearer. Simplifying conditions is for people: the next reader, and you in six months. A truth table is how you check that the simpler version still means the same thing.
            """,
        Examples =
        [
            new WorkedExample(
                "Printing a truth table",
                """
                Console.WriteLine($"{"a",-7}{"b",-7}{"a && b",-9}{"a || b",-9}a ^ b");

                bool a = false;
                bool b = false;
                Console.WriteLine($"{a,-7}{b,-7}{a && b,-9}{a || b,-9}{a ^ b}");

                b = true;
                Console.WriteLine($"{a,-7}{b,-7}{a && b,-9}{a || b,-9}{a ^ b}");

                a = true;
                b = false;
                Console.WriteLine($"{a,-7}{b,-7}{a && b,-9}{a || b,-9}{a ^ b}");

                b = true;
                Console.WriteLine($"{a,-7}{b,-7}{a && b,-9}{a || b,-9}{a ^ b}");
                """,
                """
                The program prints the table from the Concept step, working each result out instead of typing it.

                - `{a,-7}` pads a value to 7 characters, on the left (lesson 1.6.5), so the columns line up.
                - Each row sets `a` and `b` to the next combination: false false, false true, true false, true true. That order is like counting in binary, and it never misses a row.
                - The interpolation holes hold whole expressions, `a && b` included, so each row's results are calculated fresh.

                Add a column for `!(a && b)`. Unit 1.8 shows how a loop can print rows like these without repeating the line.
                """),
            new WorkedExample(
                "Simplifying a rule",
                """
                int level = 12;
                bool hasKey = false;
                bool isGuardAsleep = true;

                bool before = (hasKey == true || isGuardAsleep == true) && !(level < 10);
                bool after = (hasKey || isGuardAsleep) && level >= 10;

                Console.WriteLine($"Before: {before}");
                Console.WriteLine($"After: {after}");
                """,
                """
                The rule: you can slip into the keep if you have the key or the guard is asleep, and you're at least level 10.

                - `hasKey == true` is just `hasKey`, and the same goes for `isGuardAsleep`.
                - `!(level < 10)` flips a comparison, and the opposite of `<` is `>=`, so it's `level >= 10`.

                Both lines print `True`. Try other values for all three variables: the two always agree, which is the point. The second version is the one to keep.
                """),
            new WorkedExample(
                "If A, then B",
                """
                bool inVault = true;
                bool hasKey = false;

                bool breaksRule = inVault && !hasKey;
                bool followsRule = !inVault || hasKey;

                Console.WriteLine($"Breaks the rule: {breaksRule}");
                Console.WriteLine($"Follows the rule: {followsRule}");
                """,
                """
                The rule is "anyone in the vault must carry the key".

                - It's broken in exactly one situation: in the vault, with no key. That's `inVault && !hasKey`.
                - Following the rule is the opposite of breaking it. Flip it with De Morgan's laws: `!(inVault && !hasKey)` is `!inVault || hasKey`.

                It prints `Breaks the rule: True` and `Follows the rule: False`. Notice that someone outside the vault follows the rule whether or not they have the key. That's the part people find surprising, and the truth table makes it plain.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                bool a = true;
                bool b = false;
                Console.WriteLine(!(a && b));
                Console.WriteLine(!a || !b);
                """,
                "What does this print?",
                ["True, then True", "False, then False", "True, then False", "False, then True"],
                0,
                "De Morgan's laws say these two always agree. a && b is false, so the first is true; !b is true, so the second is true."),
            new PredictQuestion(
                """
                int level = 3;
                Console.WriteLine(level > 5 || level <= 5);
                """,
                "What does this print?",
                ["True", "False", "An error", "3"],
                0,
                "Every level is either above 5 or not, so this is true whatever level is. A condition like that is almost always a bug."),
            new PredictQuestion(
                """
                int x = 5;
                Console.WriteLine(!(x > 5));
                Console.WriteLine(x < 5);
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "False, then True"],
                0,
                "The opposite of x > 5 is x <= 5, which includes 5. x < 5 leaves the edge out."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.9.e1",
                Tier = ExerciseTier.Core,
                Title = "No need to ask twice",
                Prompt = "Simplify the condition to `isAlive && !isPoisoned`, with no `== true` or `== false`. It should still print `You feel fine.`",
                StarterCode = """
                    bool isAlive = true;
                    bool isPoisoned = false;

                    if (isAlive == true && isPoisoned == false)
                    {
                        Console.WriteLine("You feel fine.");
                    }
                    """,
                ExpectedOutput = "You feel fine.",
                MustContain = ["isAlive && !isPoisoned"],
                MustNotContain = ["== true", "== false"],
                Hint = "x == true is x, and x == false is !x.",
                Solution = """
                    bool isAlive = true;
                    bool isPoisoned = false;

                    if (isAlive && !isPoisoned)
                    {
                        Console.WriteLine("You feel fine.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Store the condition",
                Prompt = "This `if`/`else` only stores `true` or `false`. Replace it with `bool isHealthy = health > 30;`. It should still print `Healthy: True`.",
                StarterCode = """
                    int health = 40;
                    bool isHealthy;

                    if (health > 30)
                    {
                        isHealthy = true;
                    }
                    else
                    {
                        isHealthy = false;
                    }

                    Console.WriteLine($"Healthy: {isHealthy}");
                    """,
                ExpectedOutput = "Healthy: True",
                MustContain = ["= health > 30;"],
                MustNotContain = ["if (", "else"],
                Hint = "health > 30 is already true or false. Store it directly.",
                Solution = """
                    int health = 40;
                    bool isHealthy = health > 30;
                    Console.WriteLine($"Healthy: {isHealthy}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Flip it properly",
                Prompt = "Rewrite `!(health > 0)` as a single comparison with no `!`. Mind the edge. It should still print `Fallen: True`.",
                StarterCode = """
                    int health = 0;
                    bool hasFallen = !(health > 0);
                    Console.WriteLine($"Fallen: {hasFallen}");
                    """,
                ExpectedOutput = "Fallen: True",
                MustContain = ["health <= 0"],
                MustNotContain = ["!"],
                Hint = "The opposite of \"more than 0\" includes 0 itself.",
                Solution = """
                    int health = 0;
                    bool hasFallen = health <= 0;
                    Console.WriteLine($"Fallen: {hasFallen}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e4",
                Tier = ExerciseTier.Core,
                Title = "The OR table",
                Prompt = "The first row of the truth table for `a || b` is printed. Print the other three rows in order, `false true`, `true false` and `true true`, by changing `a` and `b` and printing the same line again. It should print `False False False`, `False True True`, `True False True` and `True True True`.",
                StarterCode = """
                    bool a = false;
                    bool b = false;
                    Console.WriteLine($"{a} {b} {a || b}");
                    // Print the other three rows.
                    """,
                ExpectedOutput = "False False False\nFalse True True\nTrue False True\nTrue True True",
                MustContain = ["a || b"],
                MustNotContain = ["True", "False"],
                Hint = "Set b = true; and print. Then a = true; b = false; and print. Then b = true; and print.",
                Solution = """
                    bool a = false;
                    bool b = false;
                    Console.WriteLine($"{a} {b} {a || b}");

                    b = true;
                    Console.WriteLine($"{a} {b} {a || b}");

                    a = true;
                    b = false;
                    Console.WriteLine($"{a} {b} {a || b}");

                    b = true;
                    Console.WriteLine($"{a} {b} {a || b}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Prove De Morgan",
                Prompt = "For each of the four rows, in the usual order, print `!(a && b)` and `!a || !b`, separated by a space. If De Morgan is right, the two columns always match. It should print `True True` three times, then `False False`.",
                StarterCode = """
                    bool a = false;
                    bool b = false;
                    // Print !(a && b) and !a || !b for each of the four rows.
                    """,
                ExpectedOutput = "True True\nTrue True\nTrue True\nFalse False",
                MustContain = ["!(a && b)", "!a || !b"],
                MustNotContain = ["True", "False"],
                Hint = "One line, $\"{!(a && b)} {!a || !b}\", printed after setting each combination.",
                Solution = """
                    bool a = false;
                    bool b = false;
                    Console.WriteLine($"{!(a && b)} {!a || !b}");

                    b = true;
                    Console.WriteLine($"{!(a && b)} {!a || !b}");

                    a = true;
                    b = false;
                    Console.WriteLine($"{!(a && b)} {!a || !b}");

                    b = true;
                    Console.WriteLine($"{!(a && b)} {!a || !b}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Tests that add nothing",
                Prompt = "Both rules have a part that adds nothing. Remove `level >= 5` from the first, use absorption to shrink the second to `canOpenChest = hasKey;`, and delete any variable that's no longer needed. It should still print `Enter the city: True` and `Open the chest: False`.",
                StarterCode = """
                    int level = 12;
                    bool hasPass = true;
                    bool hasKey = false;
                    bool isRogue = true;

                    bool canEnterCity = level >= 10 && level >= 5 && hasPass;
                    bool canOpenChest = hasKey || (hasKey && isRogue);

                    Console.WriteLine($"Enter the city: {canEnterCity}");
                    Console.WriteLine($"Open the chest: {canOpenChest}");
                    """,
                ExpectedOutput = "Enter the city: True\nOpen the chest: False",
                MustContain = ["canOpenChest = hasKey;"],
                MustNotContain = ["level >= 5", "isRogue"],
                Hint = "Anything at least 10 is at least 5. And hasKey || (hasKey && anything) is true exactly when hasKey is.",
                Solution = """
                    int level = 12;
                    bool hasPass = true;
                    bool hasKey = false;

                    bool canEnterCity = level >= 10 && hasPass;
                    bool canOpenChest = hasKey;

                    Console.WriteLine($"Enter the city: {canEnterCity}");
                    Console.WriteLine($"Open the chest: {canOpenChest}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The vault rule",
                Prompt = "Anyone in the vault must carry the key. Store `followsRule` as `!inVault || hasKey` and print `Follows the rule: {followsRule}`. Then set `inVault = true;`, work it out again and print it again. It should print `Follows the rule: True` and then `Follows the rule: False`.",
                StarterCode = """
                    bool inVault = false;
                    bool hasKey = false;
                    // Work out followsRule and print it. Then step into the vault and check again.
                    """,
                ExpectedOutput = "Follows the rule: True\nFollows the rule: False",
                MustContain = ["!inVault || hasKey"],
                MustNotContain = ["True", "False"],
                Hint = "Outside the vault, the rule can't be broken, key or no key. Inside without a key, it is.",
                Solution = """
                    bool inVault = false;
                    bool hasKey = false;

                    bool followsRule = !inVault || hasKey;
                    Console.WriteLine($"Follows the rule: {followsRule}");

                    inVault = true;
                    followsRule = !inVault || hasKey;
                    Console.WriteLine($"Follows the rule: {followsRule}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A guard from a rule",
                Prompt = """
                    The quest is open to heroes of level 5 or more who haven't finished it and who are in town or carry the letter:

                    ```
                    level >= 5 && !isDone && (inTown || hasLetter)
                    ```

                    Write a guard clause whose condition is the exact opposite of that rule, worked out with De Morgan's laws: no `!(` and no `else`, and keep the parts in the same order. When it's true, print `The quest isn't open to you.` and `return`. Otherwise, print `Quest accepted.` With these values, it should print `The quest isn't open to you.`
                    """,
                StarterCode = """
                    int level = 7;
                    bool isDone = false;
                    bool inTown = false;
                    bool hasLetter = false;
                    // Write the guard, then accept the quest.
                    """,
                ExpectedOutput = "The quest isn't open to you.",
                MustContain = ["level < 5 || isDone ||", "!inTown && !hasLetter", "return;"],
                MustNotContain = ["!(", "else"],
                Hint = "Flip each of the three parts and swap every && for ||. The opposite of level >= 5 is level < 5, the opposite of !isDone is isDone, and the bracketed part flips with De Morgan again.",
                Solution = """
                    int level = 7;
                    bool isDone = false;
                    bool inTown = false;
                    bool hasLetter = false;

                    if (level < 5 || isDone || (!inTown && !hasLetter))
                    {
                        Console.WriteLine("The quest isn't open to you.");
                        return;
                    }

                    Console.WriteLine("Quest accepted.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.9.d1",
                Prompt = "The cloak costs 25 and the hero has exactly 25 gold, which is enough. This should print `You buy the cloak.`, but the guard turns the hero away.",
                BrokenCode = """
                    int gold = 25;
                    const int Price = 25;

                    if (gold <= Price)
                    {
                        Console.WriteLine("You can't afford the cloak.");
                        return;
                    }

                    Console.WriteLine("You buy the cloak.");
                    """,
                ExpectedOutput = "You buy the cloak.",
                Hint = "The good case is gold >= Price. Its exact opposite doesn't include the edge.",
                Solution = """
                    int gold = 25;
                    const int Price = 25;

                    if (gold < Price)
                    {
                        Console.WriteLine("You can't afford the cloak.");
                        return;
                    }

                    Console.WriteLine("You buy the cloak.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.9.d2",
                Prompt = "You're safe when you're not (poisoned or burning). The hero is burning, so this should print `Safe: False`, but it prints `Safe: True`. Someone applied half of De Morgan's laws.",
                BrokenCode = """
                    bool isPoisoned = false;
                    bool isBurning = true;
                    bool isSafe = !isPoisoned || !isBurning;
                    Console.WriteLine($"Safe: {isSafe}");
                    """,
                ExpectedOutput = "Safe: False",
                Hint = "!(a || b) flips both parts and swaps the operator. Which half was forgotten?",
                Solution = """
                    bool isPoisoned = false;
                    bool isBurning = true;
                    bool isSafe = !isPoisoned && !isBurning;
                    Console.WriteLine($"Safe: {isSafe}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How many rows does a truth table for three bools have?",
                null,
                ["8", "3", "6", "9"],
                0,
                "Each bool doubles the rows: 2 × 2 × 2 = 8."),
            new QuizQuestion(
                "What's the exact opposite of `x > 5`?",
                null,
                ["x <= 5", "x < 5", "x >= 5", "x != 5"],
                0,
                "The opposite of \"more than 5\" includes 5 itself."),
            new QuizQuestion(
                "Which is the same as `!(a || b)`?",
                null,
                ["!a && !b", "!a || !b", "a && b", "!a || b"],
                0,
                "De Morgan: flip each part and swap || for &&."),
            new QuizQuestion(
                "What can `if (isAlive == true)` be simplified to?",
                null,
                ["if (isAlive)", "if (!isAlive)", "if (isAlive = true)", "It can't be simplified"],
                0,
                "A bool is already a condition. The = version stores true instead of comparing."),
            new QuizQuestion(
                "The rule \"anyone in the vault carries the key\" is broken when…",
                null,
                ["inVault && !hasKey", "!inVault && hasKey", "inVault && hasKey", "!inVault && !hasKey"],
                0,
                "That's the only row where the rule fails, so the rule holds when !inVault || hasKey."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.9.c1", "What is a truth table?", "Every combination of inputs with the result for each. With n bools, there are 2 to the power n rows."),
            new RecapCard("1.7.9.c2", "What's the opposite of x > 5?", "x <= 5. The opposite of \"more than\" includes \"equal to\"."),
            new RecapCard("1.7.9.c3", "How do you simplify an if/else that only stores true or false?", "Store the condition itself: bool isHealthy = health > 30;"),
            new RecapCard("1.7.9.c4", "How do you write \"if A, then B\" as a check?", "!a || b. It's only broken when a is true and b is false."),
        ],
    };
}
