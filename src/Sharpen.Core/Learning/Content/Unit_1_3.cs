namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.3, Variables and types: naming values, storing them, and choosing what kind of value each one holds.</summary>
internal static class Unit_1_3
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhatAVariableIs(),
        DeclaringAndAssigning(),
        IntegerTypes(),
        FloatingPointAndDecimal(),
        ChoosingANumberType(),
    ];

    private static LessonContent WhatAVariableIs() => new()
    {
        LessonId = "1.3.1",
        Concept = """
            A **variable** is a named place in memory that holds a value. Programs use variables to remember things while they run: a hero's health, the gold in their purse, the name the player typed.

            Think of a character sheet. It has a line that says **Health: 30**. The label "Health" never changes, but the number next to it does: it goes down when a goblin hits you and up when you drink a potion. A variable is exactly that: a label with a value next to it.

            Every variable has three parts:

            - a **name**, so you can refer to it: `health`
            - a **type**, which says what kind of value it can hold: `int` for whole numbers, `string` for text
            - a **value**, what it holds right now: `30`

            This line creates one:

            ```
            int health = 30;
            ```

            Read it as "make an int variable called health, and put 30 in it".

            **Using a variable:**

            - **Read** it by writing its name: `Console.WriteLine(health);` prints `30`.
            - **Change** it by giving it a new value: `health = 22;`. The old value is gone. A variable holds one value at a time.
            - **Calculate** with it: `health + 10` uses whatever `health` holds at that moment.

            **`=` means "store", not "equals".** `health = health - 8;` would be nonsense in a maths lesson. In C#, it means: work out `health - 8` using the current value, then store the answer back in `health`. The right-hand side always happens first.

            **Why bother with variables?**

            1. Names explain meaning. `attack - armour` tells a story; `14 - 5` doesn't.
            2. One change, everywhere. If the starting gold appears in ten places, a variable means you change one line, not ten.
            3. Memory. A program needs somewhere to keep results, inputs and anything that changes as it runs.

            **The type never changes.** Once `health` is an `int`, it holds whole numbers for its whole life. Try `health = "full";` and you get **CS0029: Cannot implicitly convert type 'string' to 'int'**. C# is **statically typed**: every variable's type is fixed when you write the code, so the compiler catches mix-ups before your program ever runs.

            **Copies, not links.** `int startingHealth = health;` copies the value `health` has right now. Change `health` afterwards, and `startingHealth` keeps the old value. They're two separate variables. (Objects, from unit 2.1, behave differently, and that unit explains why.)

            **Common errors:**

            - **CS0103**: the name doesn't exist. Usually a typo or a wrong capital letter, like `Health` for `health`.
            - **CS0029**: a value of the wrong type, like text in an `int`.

            The rest of this unit looks at the types themselves: whole numbers (1.3.3), numbers with decimals (1.3.4), true and false (1.3.6), single characters (1.3.7) and text (1.3.8).
            """,
        UnderTheHood = """
            When the compiler meets a local variable, it reserves a **slot** for it in the method's **stack frame**: a small block of memory set up each time the method runs and cleared away when it finishes. An `int` slot needs 4 bytes. Your top-level statements live in a hidden method (lesson 1.2.4), so their variables are locals of that method.

            In the compiled code, the name is gone. Slots are numbered: local 0, local 1, and so on. The IL for `health = health - 8;`, with `health` in slot 0, looks like this:

            ```
            ldloc.0     // load local 0 (health)
            ldc.i4.8    // load the constant 8
            sub         // subtract: health - 8
            stloc.0     // store the result back into local 0
            ```

            That's the "right-hand side first" rule made visible: the old value is loaded and used before the new one is stored.

            When the JIT compiler turns that IL into machine code, it often keeps a busy variable in a **register**, a storage spot inside the processor itself, instead of in memory. That's faster, and you never notice: the program behaves exactly the same.

            Because every variable's type is known at compile time, the compiler can choose the right instruction in advance, such as whole-number subtraction for an `int`, and reject anything that doesn't fit, like CS0029. Languages that only check types while the program runs, like Python and JavaScript, find those mistakes later, sometimes in front of a player.

            Copying an `int` copies its 4 bytes from one slot to another. After that, the two slots have nothing to do with each other, which is why changing one variable never changes another.
            """,
        Examples =
        [
            new WorkedExample(
                "A hero's health changes",
                """
                int health = 30;
                Console.WriteLine("Health: " + health);

                health = health - 8;
                Console.WriteLine("After the goblin's hit: " + health);

                health = health + 15;
                Console.WriteLine("After a potion: " + health);
                """,
                """
                One variable, three different values over time.

                1. `int health = 30;` creates the variable with 30 in it, and the next line prints `Health: 30`.
                2. `health = health - 8;` works out 30 - 8, then stores 22. It prints `After the goblin's hit: 22`.
                3. `health = health + 15;` works out 22 + 15, then stores 37. It prints `After a potion: 37`.

                Notice that `int` appears only once. After the variable exists, you just use its name. Try changing the starting health to 10 and predict the output before you run it.
                """),
            new WorkedExample(
                "Names explain numbers",
                """
                int attack = 14;
                int armour = 5;
                int damage = attack - armour;
                Console.WriteLine("The hero deals " + damage + " damage.");
                """,
                """
                This could have been `Console.WriteLine(14 - 5);`, but then nobody would know what 14 and 5 mean.

                - `attack` and `armour` give the numbers meaning.
                - `damage` stores the result, 9, so the next line can use it.

                It prints `The hero deals 9 damage.` To try a stronger monster, change one line: make `armour` 10 and run it again.
                """),
            new WorkedExample(
                "Copies, not links",
                """
                int health = 40;
                int startingHealth = health;

                health = health - 25;

                Console.WriteLine("Health now: " + health);
                Console.WriteLine("Started with: " + startingHealth);
                """,
                """
                - `int startingHealth = health;` copies the value 40 into a brand-new variable.
                - `health = health - 25;` changes `health` to 15. `startingHealth` isn't touched.

                It prints `Health now: 15` and `Started with: 40`. Saving a value before it changes, like this, is a pattern you'll use all the time: to show how much damage a hit did, or to restore health after a battle.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 50;
                gold = gold + 20;
                gold = gold - 30;
                Console.WriteLine(gold);
                """,
                "What does this print?",
                ["40", "50", "20", "100"],
                0,
                "50 + 20 is 70, stored back in gold. Then 70 - 30 is 40."),
            new PredictQuestion(
                """
                int a = 5;
                int b = a;
                a = 9;
                Console.WriteLine(b);
                """,
                "What does this print?",
                ["5", "9", "14", "An error, because b has no value"],
                0,
                "int b = a; copies the value a held at that moment, 5. Changing a later doesn't affect b."),
            new PredictQuestion(
                """
                int level = 3;
                level = "four";
                Console.WriteLine(level);
                """,
                "What happens?",
                ["Error CS0029: a string can't be converted to an int", "It prints four", "It prints 4", "It prints 3"],
                0,
                "level is an int for its whole life, and \"four\" is text. C# won't turn words into numbers for you."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first variable",
                Prompt = "Declare a variable with `int gold = 120;`, then print it by passing `gold` to `Console.WriteLine`.",
                StarterCode = "// Declare gold, then print it.\n",
                ExpectedOutput = "120",
                MustContain = ["int gold = 120;", "WriteLine(gold)"],
                Hint = "Two lines: the declaration, then Console.WriteLine(gold);",
                Solution = """
                    int gold = 120;
                    Console.WriteLine(gold);
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Take a hit",
                Prompt = "The hero takes 18 damage. Update `health` with `health = health - 18;`, then print it.",
                StarterCode = """
                    int health = 50;
                    // The hero takes 18 damage. Update health, then print it.
                    """,
                ExpectedOutput = "32",
                MustContain = ["health = health - 18;"],
                MustNotContain = ["32"],
                Hint = "The right-hand side is worked out first, using the current value of health, then stored back in health.",
                Solution = """
                    int health = 50;
                    health = health - 18;
                    Console.WriteLine(health);
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Label the value",
                Prompt = "Print `Arrows: ` followed by the value of `arrows`, by joining the text and the variable with `+`.",
                StarterCode = """
                    int arrows = 12;
                    // Print "Arrows: " followed by the value of arrows.
                    """,
                ExpectedOutput = "Arrows: 12",
                MustContain = ["+ arrows"],
                MustNotContain = ["Arrows: 12"],
                Hint = "Console.WriteLine(\"Arrows: \" + arrows); The space after the colon goes inside the quotes.",
                Solution = """
                    int arrows = 12;
                    Console.WriteLine("Arrows: " + arrows);
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Names for numbers",
                Prompt = "Make the calculation readable: declare `int attack = 14;` and `int armour = 5;`, then print `attack - armour`.",
                StarterCode = "Console.WriteLine(14 - 5);",
                ExpectedOutput = "9",
                MustContain = ["int attack = 14;", "int armour = 5;", "attack - armour"],
                Hint = "Declare the two variables above the print line, then replace 14 - 5 with the names.",
                Solution = """
                    int attack = 14;
                    int armour = 5;
                    Console.WriteLine(attack - armour);
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Copy before it changes",
                Prompt = "On the first marked line, declare `int startingHealth = health;`. On the last one, print `Started with: ` followed by `startingHealth`.",
                StarterCode = """
                    int health = 60;
                    // Save the starting health in a new variable here.

                    health = health - 45;
                    Console.WriteLine("Health: " + health);
                    // Print "Started with: " and the saved value here.
                    """,
                ExpectedOutput = "Health: 15\nStarted with: 60",
                MustContain = ["int startingHealth = health;"],
                MustNotContain = ["Started with: 60", "+ 60"],
                Hint = "The copy has to happen before health changes. Afterwards, health is 15, but startingHealth still holds 60.",
                Solution = """
                    int health = 60;
                    int startingHealth = health;

                    health = health - 45;
                    Console.WriteLine("Health: " + health);
                    Console.WriteLine("Started with: " + startingHealth);
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Running total",
                Prompt = "The hero loots three chests holding 25, 40 and 15 gold. Start with `int gold = 0;`, add each chest with its own statement (`gold = gold + 25;` and so on), then print `Gold: ` followed by the total.",
                ExpectedOutput = "Gold: 80",
                MustContain = ["int gold = 0;", "gold = gold + 25;", "gold = gold + 40;", "gold = gold + 15;"],
                MustNotContain = ["80"],
                Hint = "Four lines change or create gold, and one prints it. Let C# do the adding.",
                Solution = """
                    int gold = 0;
                    gold = gold + 25;
                    gold = gold + 40;
                    gold = gold + 15;
                    Console.WriteLine("Gold: " + gold);
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Fix the type",
                Prompt = "The compiler says **CS0029: Cannot implicitly convert type 'string' to 'int'**. Change the variable's type to `string` so the program prints `Aria`.",
                StarterCode = """
                    int heroName = "Aria";
                    Console.WriteLine(heroName);
                    """,
                ExpectedOutput = "Aria",
                MustContain = ["string heroName"],
                Hint = "A name is text, and text lives in a string, not an int.",
                Solution = """
                    string heroName = "Aria";
                    Console.WriteLine(heroName);
                    """,
            },
            new Exercise
            {
                Id = "1.3.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Swap hands",
                Prompt = "The hero holds a sword in the main hand and a shield in the off hand. Swap them so it prints `Main hand: Shield` and `Off hand: Sword`. Use a third variable called `temp`, and don't type the words Sword or Shield again.",
                StarterCode = """
                    string mainHand = "Sword";
                    string offHand = "Shield";

                    // Swap them here, using a third variable called temp.

                    Console.WriteLine("Main hand: " + mainHand);
                    Console.WriteLine("Off hand: " + offHand);
                    """,
                ExpectedOutput = "Main hand: Shield\nOff hand: Sword",
                MustContain = ["temp"],
                MustNotContain = ["mainHand = \"Shield\"", "offHand = \"Sword\""],
                Hint = "If you copy offHand into mainHand straight away, the sword is lost. Save mainHand in temp first, then copy offHand into mainHand, then temp into offHand.",
                Solution = """
                    string mainHand = "Sword";
                    string offHand = "Shield";

                    string temp = mainHand;
                    mainHand = offHand;
                    offHand = temp;

                    Console.WriteLine("Main hand: " + mainHand);
                    Console.WriteLine("Off hand: " + offHand);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.1.d1",
                Prompt = "Should print `Reward: 250 gold`. The compiler says **CS0103: The name 'questreward' does not exist in the current context**.",
                BrokenCode = """
                    int questReward = 250;
                    Console.WriteLine("Reward: " + questreward + " gold");
                    """,
                ExpectedOutput = "Reward: 250 gold",
                Hint = "Compare the two spellings letter by letter, capitals included.",
                Solution = """
                    int questReward = 250;
                    Console.WriteLine("Reward: " + questReward + " gold");
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.1.d2",
                Prompt = "The potion should heal the hero for good, so both lines should print `50`. Instead, the second line still says 30: the sum is worked out, but never stored back in `health`.",
                BrokenCode = """
                    int health = 30;
                    int potion = 20;
                    int healed = health + potion;
                    Console.WriteLine("After the potion: " + healed);
                    Console.WriteLine("Health now: " + health);
                    """,
                ExpectedOutput = "After the potion: 50\nHealth now: 50",
                Hint = "Store the result in health itself with health = health + potion; then print health on both lines.",
                Solution = """
                    int health = 30;
                    int potion = 20;
                    health = health + potion;
                    Console.WriteLine("After the potion: " + health);
                    Console.WriteLine("Health now: " + health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What three parts does every variable have?",
                null,
                ["A name, a type and a value", "A name, a size and a colour", "A type, a method and a class", "A value and nothing else"],
                0,
                "The name lets you refer to it, the type fixes what it can hold, and the value is what it holds right now."),
            new QuizQuestion(
                "What does `health = health - 5;` do?",
                null,
                ["Works out health - 5 and stores the answer back in health", "Checks whether health equals health - 5", "Creates a second variable called health", "Causes an error, because health appears twice"],
                0,
                "= means store. The right-hand side is worked out first, using the current value."),
            new QuizQuestion(
                "After `int a = 3; int b = a; a = 10;`, what does b hold?",
                null,
                ["3", "10", "13", "Nothing"],
                0,
                "b got a copy of a's value at the time, 3. Changing a later doesn't change b."),
            new QuizQuestion(
                "Why does `int lives = \"three\";` fail?",
                null,
                ["A variable's type is fixed, and \"three\" is text, not an int", "Variable names can't contain the letter s", "lives is a keyword", "Numbers must be written in words"],
                0,
                "It's error CS0029. Use int lives = 3; or a string variable for text."),
            new QuizQuestion(
                "Which is the best reason to store 14 in a variable called `attack`?",
                null,
                ["The name explains what 14 means, and you can change it in one place", "Variables make numbers bigger", "C# can't print numbers that aren't in variables", "It makes the program use less memory"],
                0,
                "Variables give values meaning and keep each value in one place."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.1.c1", "What is a variable?", "A named place in memory that holds one value of a fixed type, like int health = 30;"),
            new RecapCard("1.3.1.c2", "What does = do?", "Assignment: work out the right-hand side, then store the result in the variable on the left. It doesn't mean equals."),
            new RecapCard("1.3.1.c3", "Does int b = a; link b to a?", "No. It copies a's current value. Changing a later doesn't change b."),
            new RecapCard("1.3.1.c4", "What does CS0029 mean?", "A value of the wrong type, like text going into an int. A variable's type never changes."),
        ],
    };

    private static LessonContent DeclaringAndAssigning() => new()
    {
        LessonId = "1.3.2",
        Concept = """
            **Declaring** a variable creates it. **Assigning** puts a value in it. You can do both in one statement, or separately:

            ```
            int score;      // declare: score exists, but holds no value yet
            score = 10;     // assign: now it holds 10
            int lives = 3;  // declare and assign in one go
            ```

            A declaration starts with a type. An assignment doesn't. That difference matters: writing the type means "make a **new** variable", so writing it again for a name that already exists is an error.

            Picture the storeroom at an inn. Declaring a variable puts a labelled box on the shelf. Assigning puts something inside it. You can put the box up first and fill it later, but you can't take anything out of an empty box, and you can't have two boxes on one shelf with the same label.

            **The rules:**

            1. **Declare before you use.** Code runs from top to bottom, so using a variable on a line above its declaration fails with **CS0841: Cannot use local variable 'x' before it is declared**.
            2. **Assign before you read.** C# never invents a starting value for a local variable. Reading one that hasn't been given a value is **CS0165: Use of unassigned local variable 'x'**.
            3. **One declaration per name.** Declaring the same name twice in a block is **CS0128: A local variable or function named 'x' is already defined in this scope**. To change a variable, assign to it without the type: `score = 20;`.
            4. **Spell it exactly.** A misspelt or wrongly capitalised name is **CS0103**.

            **Assignment works right to left.** C# works out everything on the right of `=` first, using the values the variables hold right now, and then stores the answer on the left. So `gold = gold + reward;` adds the reward to the current gold.

            **Best practice: declare where you need it, with a value.** Declaring a variable just before it's first used, and giving it a value straight away, keeps related lines together and makes CS0165 impossible. Declaring now and assigning later is useful when the value depends on a decision, which you'll see with `if` in unit 1.7.

            **Several at once.** `int strength = 10, agility = 8;` declares two variables in one statement. It's legal, but the standard style is one declaration per line (lesson 1.2.8).

            **Warnings, not errors.** Two warnings point at variables you never use:

            - **CS0168: The variable 'x' is declared but never used**
            - **CS0219: The variable 'x' is assigned but its value is never used**

            The program still runs, but these usually mean a typo or leftover code. Use the variable or delete it.
            """,
        UnderTheHood = """
            **Definite assignment** is the analysis behind CS0165. As the compiler works through a method, it tracks, for every local variable at every point, whether the variable has definitely been given a value on every route the program could take to get there. If a read could happen before an assignment on even one route, that's CS0165. Once you learn `if` (unit 1.7), you'll see why this matters: a variable assigned in only one branch isn't definitely assigned after the `if`.

            All of this happens at compile time, so it costs nothing while the program runs. In fact, .NET clears a method's local slots to zero when the method starts, but C# deliberately won't let you rely on that. Reading a variable you never set is almost always a bug, so the language makes it an error instead of quietly handing you a 0.

            **Fields**, the variables that belong to objects (unit 2.1), follow different rules: they automatically start at a default value, such as 0, false or null.

            A bare declaration like `int score;` produces no instructions at all. It just reserves a slot. `int score = 10;` compiles to a single store of 10 into that slot.

            **A name belongs to its whole block.** A local variable's scope is the entire block it's declared in, even the lines above the declaration. That's why using it too early gives CS0841, "before it is declared", rather than CS0103, "does not exist": the compiler knows exactly which variable you mean, it just won't let you use it yet.

            **Assignment is an expression.** `score = 10` doesn't just store 10, it also produces the value 10. So `a = b = 0;` sets `b` to 0, then sets `a` to that same 0. It's legal and occasionally handy, but most code keeps one assignment per statement because it's easier to read.
            """,
        Examples =
        [
            new WorkedExample(
                "Declare now, assign later",
                """
                int damage;
                damage = 12;
                Console.WriteLine("Damage: " + damage);

                damage = 20;
                Console.WriteLine("Critical damage: " + damage);
                """,
                """
                - Line 1 declares `damage` without a value. At this point, reading it would be CS0165.
                - Line 2 assigns 12, so line 3 can safely print `Damage: 12`.
                - Line 5 assigns a new value. There's no `int` in front, because the variable already exists. Line 6 prints `Critical damage: 20`.

                Try putting `int` in front of line 5 and read the CS0128 error.
                """),
            new WorkedExample(
                "The right side comes first",
                """
                int gold = 40;
                int reward = 25;

                gold = gold + reward;
                reward = 0;

                Console.WriteLine("Gold: " + gold);
                Console.WriteLine("Reward left to claim: " + reward);
                """,
                """
                - `gold = gold + reward;` reads both current values, 40 and 25, adds them, and only then stores 65 in `gold`.
                - `reward = 0;` marks the reward as claimed. It doesn't affect `gold`, which already holds its own copy of the sum.

                It prints `Gold: 65` and `Reward left to claim: 0`. Swap the two middle lines and predict what changes before you run it.
                """),
            new WorkedExample(
                "Legal, but not the usual style",
                """
                int strength = 10, agility = 8;
                Console.WriteLine(strength);
                Console.WriteLine(agility);

                int bronze;
                int silver;
                bronze = silver = 0;
                Console.WriteLine(bronze);
                Console.WriteLine(silver);
                """,
                """
                Two things you'll see in other people's code:

                - Line 1 declares two variables in one statement, separated by a comma. It prints `10` and `8`.
                - Line 7 is a **chained assignment**. `silver = 0` runs first and produces 0, which is then stored in `bronze`. Both print `0`.

                Both work, but the standard style is one declaration and one assignment per statement. Rewrite this program that way: it gets longer, but easier to scan.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int coins;
                Console.WriteLine(coins);
                """,
                "What happens?",
                ["Error CS0165: use of unassigned local variable", "It prints 0", "It prints nothing", "It prints coins"],
                0,
                "C# never invents a starting value for a local variable. Give it one: int coins = 0;"),
            new PredictQuestion(
                """
                int mana = 10;
                int mana = 20;
                Console.WriteLine(mana);
                """,
                "What happens?",
                ["Error CS0128: mana is already defined", "It prints 20", "It prints 10", "It prints 30"],
                0,
                "The second line has a type, so it tries to make a new variable with a name that's taken. Drop the int to change the existing one."),
            new PredictQuestion(
                """
                int x = 4;
                x = x * 3;
                x = x - 2;
                Console.WriteLine(x);
                """,
                "What does this print?",
                ["10", "4", "12", "2"],
                0,
                "4 * 3 is 12, stored in x. Then 12 - 2 is 10."),
            new PredictQuestion(
                """
                Console.WriteLine(arrows);
                int arrows = 20;
                """,
                "What happens?",
                ["Error CS0841: arrows is used before it is declared", "It prints 20", "It prints 0", "Error CS0165"],
                0,
                "Code runs from top to bottom, and the first line comes before the declaration."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Declare, then assign",
                Prompt = "Declare `int stamina;` with no value. On the next line, assign it `75`. Then print it.",
                StarterCode = "// Declare stamina, assign 75 on the next line, then print it.\n",
                ExpectedOutput = "75",
                MustContain = ["int stamina;", "stamina = 75;"],
                Hint = "Three statements: int stamina; then stamina = 75; then Console.WriteLine(stamina);",
                Solution = """
                    int stamina;
                    stamina = 75;
                    Console.WriteLine(stamina);
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Give it a value first",
                Prompt = "The compiler says **CS0165: Use of unassigned local variable 'kills'**. Give `kills` a starting value of `0` where it's declared, so the program prints `Monsters defeated: 0`.",
                StarterCode = """
                    int kills;
                    Console.WriteLine("Monsters defeated: " + kills);
                    """,
                ExpectedOutput = "Monsters defeated: 0",
                MustContain = ["int kills = 0;"],
                Hint = "Add = 0 to the declaration.",
                Solution = """
                    int kills = 0;
                    Console.WriteLine("Monsters defeated: " + kills);
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Assign, don't redeclare",
                Prompt = "The compiler says **CS0128: A local variable or function named 'mana' is already defined in this scope**. The third line should change the existing variable, not make a new one. Fix it so the program prints `Mana: 30` and `Mana after the spell: 10`.",
                StarterCode = """
                    int mana = 30;
                    Console.WriteLine("Mana: " + mana);
                    int mana = 10;
                    Console.WriteLine("Mana after the spell: " + mana);
                    """,
                ExpectedOutput = "Mana: 30\nMana after the spell: 10",
                Hint = "A type at the start of a line means a new variable. Remove it from line 3.",
                Solution = """
                    int mana = 30;
                    Console.WriteLine("Mana: " + mana);
                    mana = 10;
                    Console.WriteLine("Mana after the spell: " + mana);
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Declare before use",
                Prompt = "The compiler says **CS0841: Cannot use local variable 'arrows' before it is declared**. Fix the order so the program prints `Quiver: 20`.",
                StarterCode = """
                    Console.WriteLine("Quiver: " + arrows);
                    int arrows = 20;
                    """,
                ExpectedOutput = "Quiver: 20",
                Hint = "Code runs from top to bottom. Which line has to come first?",
                Solution = """
                    int arrows = 20;
                    Console.WriteLine("Quiver: " + arrows);
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Right side first",
                Prompt = "Start with `int gold = 100;`. Then use three assignments that each build on gold's current value: double it (`gold = gold * 2;`), add 30, then subtract 80. Print `Gold: ` followed by the result.",
                ExpectedOutput = "Gold: 150",
                MustContain = ["gold = gold * 2;", "gold = gold + 30;", "gold = gold - 80;"],
                MustNotContain = ["150"],
                Hint = "Each assignment reads the value the one before it stored: 100, then 200, then 230, then 150.",
                Solution = """
                    int gold = 100;
                    gold = gold * 2;
                    gold = gold + 30;
                    gold = gold - 80;
                    Console.WriteLine("Gold: " + gold);
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Clear the clutter",
                Prompt = "Sharpen shows warning **CS0219: The variable 'luck' is assigned but its value is never used**. The program runs, but leftover variables are clutter. Delete the unused one. It should still print `Power: 21`.",
                StarterCode = """
                    int strength = 12;
                    int agility = 9;
                    int luck = 7;
                    int power = strength + agility;
                    Console.WriteLine("Power: " + power);
                    """,
                ExpectedOutput = "Power: 21",
                MustNotContain = ["luck"],
                Hint = "Find the variable that's declared but never read anywhere else, and delete its line.",
                Solution = """
                    int strength = 12;
                    int agility = 9;
                    int power = strength + agility;
                    Console.WriteLine("Power: " + power);
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Experience tracker",
                Prompt = "Declare `int experience = 0;`. The hero defeats a slime (15 XP), a wolf (40 XP) and a troll (120 XP). After each one, add its XP to `experience` with an assignment, then print `Experience: ` followed by the new total.",
                ExpectedOutput = "Experience: 15\nExperience: 55\nExperience: 175",
                MustContain = ["int experience = 0;"],
                MustNotContain = ["55", "175"],
                Hint = "Each fight is two statements: experience = experience + 15; then the WriteLine. Repeat with 40 and 120.",
                Solution = """
                    int experience = 0;

                    experience = experience + 15;
                    Console.WriteLine("Experience: " + experience);

                    experience = experience + 40;
                    Console.WriteLine("Experience: " + experience);

                    experience = experience + 120;
                    Console.WriteLine("Experience: " + experience);
                    """,
            },
            new Exercise
            {
                Id = "1.3.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fix every error",
                Prompt = "This should print `Hero: Brannoc`, `Level: 1` and `Gold: 35`. It has four errors: a variable used before it's declared, one read before it has a value (it should start at 1), one declared twice, and one wrong capital letter. Fix them all.",
                StarterCode = """
                    Console.WriteLine("Hero: " + name);
                    string name = "Brannoc";
                    int level;
                    Console.WriteLine("Level: " + level);
                    int gold = 10;
                    int gold = 35;
                    Console.WriteLine("Gold: " + Gold);
                    """,
                ExpectedOutput = "Hero: Brannoc\nLevel: 1\nGold: 35",
                Hint = "Read the errors from the top. CS0841: move a declaration up. CS0165: give level a value. CS0128: drop a type. CS0103: fix a capital.",
                Solution = """
                    string name = "Brannoc";
                    Console.WriteLine("Hero: " + name);
                    int level = 1;
                    Console.WriteLine("Level: " + level);
                    int gold = 10;
                    gold = 35;
                    Console.WriteLine("Gold: " + gold);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.2.d1",
                Prompt = "Should print `Potions: 1`. The compiler says **CS0165: Use of unassigned local variable 'potions'**.",
                BrokenCode = """
                    int potions;
                    potions = potions + 1;
                    Console.WriteLine("Potions: " + potions);
                    """,
                ExpectedOutput = "Potions: 1",
                Hint = "potions + 1 reads potions before it has ever held a value. Start it at 0.",
                Solution = """
                    int potions = 0;
                    potions = potions + 1;
                    Console.WriteLine("Potions: " + potions);
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.2.d2",
                Prompt = "Should print `Damage taken: 9`. The compiler says **CS0103: The name 'shieldblock' does not exist in the current context**.",
                BrokenCode = """
                    int shieldBlock = 6;
                    int incomingDamage = 15;
                    int damageTaken = incomingDamage - shieldblock;
                    Console.WriteLine("Damage taken: " + damageTaken);
                    """,
                ExpectedOutput = "Damage taken: 9",
                Hint = "The variable exists, but not with that exact spelling. Check the capitals.",
                Solution = """
                    int shieldBlock = 6;
                    int incomingDamage = 15;
                    int damageTaken = incomingDamage - shieldBlock;
                    Console.WriteLine("Damage taken: " + damageTaken);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which line is an assignment, not a declaration?",
                null,
                ["score = 10;", "int score = 10;", "int score;", "string name = \"Aria\";"],
                0,
                "A declaration starts with a type. An assignment changes a variable that already exists."),
            new QuizQuestion(
                "What does CS0165 mean?",
                null,
                ["A local variable was read before it was given a value", "A variable was declared twice", "A variable's name is misspelt", "A variable was never used"],
                0,
                "Give the variable a value when you declare it, or before the first read."),
            new QuizQuestion(
                "What does CS0128 mean?",
                null,
                ["The same name was declared twice in one scope", "A variable was used before its declaration", "A string went into an int", "A variable has no value"],
                0,
                "To change an existing variable, assign to it without writing the type again."),
            new QuizQuestion(
                "What does `int x = 1, y = 2;` do?",
                null,
                ["Declares two int variables, x holding 1 and y holding 2", "Declares x holding the pair 1, 2", "Causes an error, because only one variable fits per statement", "Declares x holding 1, and y with no type"],
                0,
                "Several variables of the same type can share a declaration, but one per line is the usual style."),
            new QuizQuestion(
                "Is CS0219, a variable assigned but never used, an error?",
                null,
                ["No, it's a warning: the program still runs", "Yes, the program won't compile", "Yes, but only in Sharpen", "No, it's not reported at all"],
                0,
                "Warnings don't stop the program, but this one usually means leftover code or a typo."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.2.c1", "Declaring vs assigning", "int score; declares. score = 10; assigns. int score = 10; does both in one statement."),
            new RecapCard("1.3.2.c2", "What does CS0165 mean?", "A local variable was read before it had a value. Give it one when you declare it."),
            new RecapCard("1.3.2.c3", "CS0128 vs CS0841", "CS0128: the same name declared twice in one scope. CS0841: a variable used on a line above its declaration."),
            new RecapCard("1.3.2.c4", "CS0168 and CS0219", "Warnings about variables you never use. The program runs, but use the variable or delete it."),
        ],
    };

    private static LessonContent IntegerTypes() => new()
    {
        LessonId = "1.3.3",
        Concept = """
            Whole numbers are everywhere in a game: health, gold, levels, arrows in a quiver. C# has several **integer types** for them. They differ in size, the number of bytes each value takes in memory, and the size decides the **range**: the smallest and largest value the type can hold.

            Think of a mileage counter in a car. With four digits it can count up to 9,999; with six, up to 999,999. More digits, more range. More bytes work the same way.

            **The four you'll use:**

            - `byte`: 1 byte. 0 to 255.
            - `short`: 2 bytes. -32,768 to 32,767.
            - `int`: 4 bytes. About -2.1 billion to 2.1 billion (exactly -2,147,483,648 to 2,147,483,647).
            - `long`: 8 bytes. About -9.2 quintillion to 9.2 quintillion, which is 19 digits.

            **int is the default.** Use it for any whole number unless you have a reason not to. A whole-number literal like `42` is an `int`, and programs, libraries and processors are all built around it.

            **long** is for numbers that might pass two billion: play time in milliseconds, total experience over a very long game, file sizes in bytes. A literal too big for an int, like `9000000000`, automatically becomes a long. You can also make any literal a long with an `L` suffix: `25L`. (A lower-case `l` works too, but it looks like a 1, so the compiler warns you: **CS0078**.)

            **byte** is for raw data: the bytes in a file or an image, or a colour channel from 0 to 255.

            **short** is rare. You'll mostly meet it when matching a file format.

            **Signed and unsigned.** Most integer types are **signed**: they hold negative numbers too. Each has an **unsigned** twin that holds only zero and up, with about twice the top value: `sbyte` and `byte`, `short` and `ushort`, `int` and `uint`, `long` and `ulong`. Notice that `byte` is the unsigned one. Lesson 1.3.5 explains why unsigned types are rarely the right choice.

            **Every integer type knows its limits:** `int.MaxValue` is 2147483647, and `byte.MinValue` is 0.

            **Three things that catch people out:**

            - **Literals must fit.** `byte level = 300;` fails with **CS0031: Constant value '300' cannot be converted to a 'byte'**.
            - **Small types do their maths as int.** Adding two bytes gives an int, so `byte total = a + b;` fails with **CS0266: Cannot implicitly convert type 'int' to 'byte'. An explicit conversion exists (are you missing a cast?)**. Store the result in an int, or use a cast (unit 1.5).
            - **Overflow wraps around.** Go past the top and the value silently wraps round to the bottom: adding 1 to an int holding `int.MaxValue` gives `-2147483648`. No error, no warning. When both sides are constants, the compiler spots it first: **CS0220: The operation overflows at compile time in checked mode**. Lesson 1.5.5 shows how to make C# check while the program runs, too.

            The keywords are short **aliases** for .NET types. `int` is `System.Int32`, where 32 is the size in bits. `long` is `System.Int64`, `short` is `System.Int16` and `byte` is `System.Byte`.
            """,
        UnderTheHood = """
            A byte is 8 **bits**, each either 0 or 1, so it has 2 to the power of 8 = 256 possible patterns. As an unsigned `byte`, they mean 0 to 255. An `int` has 32 bits, so it has about 4.3 billion patterns.

            Signed types use **two's complement**. The top bit counts as a large negative number (for an int, -2,147,483,648), and the other 31 bits add positive amounts on top. That's why the range is lopsided, with one more negative value than positive, and why all 32 bits set to 1 means -1.

            It also explains overflow. 2,147,483,647 is a 0 followed by 31 ones. Add 1 and the carry ripples all the way up: you get a 1 followed by 31 zeros, which in two's complement is -2,147,483,648. C# compiles `+` to the IL instruction `add`, which wraps exactly like that. With overflow checking turned on, it uses `add.ovf` instead, which throws an exception (lesson 1.5.5).

            Why is `byte + byte` an int? The IL **evaluation stack**, where calculations happen, has no byte or short type at all. Small values are widened to 32 bits as they're loaded, and the arithmetic is done on 32-bit values. C# is honest about that and makes the result an int.

            Modern 64-bit processors handle 32-bit and 64-bit arithmetic equally quickly, so smaller types don't make maths faster. They only save memory, which matters when you store millions of values: a million bytes take 1 MB, a million ints 4 MB. `sizeof(int)` tells you the size in bytes: 4.

            Need even more? `Int128` (since .NET 7) holds 128-bit whole numbers, and `System.Numerics.BigInteger`, from lesson 1.2.5, has no limit at all, at the cost of speed.
            """,
        Examples =
        [
            new WorkedExample(
                "The four sizes",
                """
                byte red = 255;
                short altitude = -1200;
                int gold = 2500000;
                long totalExperience = 9000000000;

                Console.WriteLine(red);
                Console.WriteLine(altitude);
                Console.WriteLine(gold);
                Console.WriteLine(totalExperience);
                """,
                """
                Each value sits comfortably in its type's range.

                - `red` is a colour channel, 0 to 255, so `byte` is a natural fit.
                - `altitude` is negative, which `short` allows.
                - `gold` is an everyday whole number, so it's an `int`.
                - 9 billion is too big for an int. The literal `9000000000` is automatically a long, and it goes into a `long` variable.

                It prints `255`, `-1200`, `2500000` and `9000000000`. Try changing `red` to 256 and read the CS0031 error.
                """),
            new WorkedExample(
                "Every type knows its limits",
                """
                Console.WriteLine("byte:  " + byte.MinValue + " to " + byte.MaxValue);
                Console.WriteLine("short: " + short.MinValue + " to " + short.MaxValue);
                Console.WriteLine("int:   " + int.MinValue + " to " + int.MaxValue);
                Console.WriteLine("long:  " + long.MinValue + " to " + long.MaxValue);
                """,
                """
                `MinValue` and `MaxValue` are built into every integer type, so you never have to memorise the numbers. It prints:

                ```
                byte:  0 to 255
                short: -32768 to 32767
                int:   -2147483648 to 2147483647
                long:  -9223372036854775808 to 9223372036854775807
                ```

                The extra spaces after each colon just line the columns up. Add a line for `sbyte` or `ushort` and see their ranges too.
                """),
            new WorkedExample(
                "Overflow wraps around",
                """
                int gold = int.MaxValue;
                Console.WriteLine(gold);

                gold = gold + 1;
                Console.WriteLine(gold);

                long bigGold = int.MaxValue;
                bigGold = bigGold + 1;
                Console.WriteLine(bigGold);
                """,
                """
                - `gold` starts at the largest possible int, `2147483647`.
                - Adding 1 doesn't crash. It silently wraps round to the most negative int: `-2147483648`. In a game, a hero who earns one more coin and ends up with minus two billion is a real bug.
                - `bigGold` starts at the same value, but a `long` has room for much more, so adding 1 gives `2147483648`.

                Lesson 1.5.5 shows how to turn overflow into an error you can catch.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                byte level = 300;
                Console.WriteLine(level);
                """,
                "What happens?",
                ["Error CS0031: 300 can't be converted to a byte", "It prints 300", "It prints 44", "It prints 255"],
                0,
                "A byte only goes up to 255, and the compiler can see that 300 is a constant that won't fit."),
            new PredictQuestion(
                """
                int coins = int.MaxValue;
                coins = coins + 1;
                Console.WriteLine(coins);
                """,
                "What does this print?",
                ["-2147483648", "2147483648", "2147483647", "Nothing: it crashes with an OverflowException"],
                0,
                "By default, integer overflow wraps round from the top of the range to the bottom, with no error."),
            new PredictQuestion(
                """
                byte a = 100;
                byte b = 50;
                byte total = a + b;
                Console.WriteLine(total);
                """,
                "What happens?",
                ["Error CS0266: a + b is an int, which can't go into a byte without a cast", "It prints 150", "Error CS0031", "It prints 255"],
                0,
                "C# does arithmetic on small types as int, so the sum is an int, even though 150 would fit in a byte."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.3.e1",
                Tier = ExerciseTier.Core,
                Title = "One of each",
                Prompt = "Declare `byte torchLight = 200;`, `short depth = -350;`, `int gold = 48000;` and `long totalSteps = 12000000000;`, then print each one on its own line, in that order.",
                ExpectedOutput = "200\n-350\n48000\n12000000000",
                MustContain = ["byte torchLight", "short depth", "int gold", "long totalSteps"],
                Hint = "Four declarations, then four Console.WriteLine lines, one per variable.",
                Solution = """
                    byte torchLight = 200;
                    short depth = -350;
                    int gold = 48000;
                    long totalSteps = 12000000000;

                    Console.WriteLine(torchLight);
                    Console.WriteLine(depth);
                    Console.WriteLine(gold);
                    Console.WriteLine(totalSteps);
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Too big for int",
                Prompt = "The compiler says **CS0266: Cannot implicitly convert type 'long' to 'int'**. Eight billion people won't fit in an `int`. Change the type so it prints `8100000000`.",
                StarterCode = """
                    int realmPopulation = 8100000000;
                    Console.WriteLine(realmPopulation);
                    """,
                ExpectedOutput = "8100000000",
                MustContain = ["long realmPopulation"],
                Hint = "An int stops at about 2.1 billion. Which type holds bigger whole numbers?",
                Solution = """
                    long realmPopulation = 8100000000;
                    Console.WriteLine(realmPopulation);
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Read the limits",
                Prompt = "Print `byte.MaxValue`, `short.MaxValue` and `int.MaxValue` on separate lines. Don't type the numbers yourself.",
                ExpectedOutput = "255\n32767\n2147483647",
                MustContain = ["byte.MaxValue", "short.MaxValue", "int.MaxValue"],
                MustNotContain = ["255", "32767", "2147483647"],
                Hint = "Each one goes inside its own Console.WriteLine, like Console.WriteLine(byte.MaxValue);",
                Solution = """
                    Console.WriteLine(byte.MaxValue);
                    Console.WriteLine(short.MaxValue);
                    Console.WriteLine(int.MaxValue);
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Fits in a byte?",
                Prompt = "The compiler says **CS0031: Constant value '300' cannot be converted to a 'byte'**. A byte only goes up to 255. Change the type to `int`, the right default for a number like this, so it prints `Level cap: 300`.",
                StarterCode = """
                    byte maxLevel = 300;
                    Console.WriteLine("Level cap: " + maxLevel);
                    """,
                ExpectedOutput = "Level cap: 300",
                MustContain = ["int maxLevel"],
                Hint = "Only the type on the first line needs to change.",
                Solution = """
                    int maxLevel = 300;
                    Console.WriteLine("Level cap: " + maxLevel);
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Small types add as int",
                Prompt = "The compiler says **CS0266: Cannot implicitly convert type 'int' to 'byte'**. Adding two bytes gives an `int`. Make `totalArmour` an `int` so it prints `Armour: 65`.",
                StarterCode = """
                    byte baseArmour = 40;
                    byte shieldArmour = 25;
                    byte totalArmour = baseArmour + shieldArmour;
                    Console.WriteLine("Armour: " + totalArmour);
                    """,
                ExpectedOutput = "Armour: 65",
                MustContain = ["int totalArmour"],
                Hint = "The two bytes can stay as they are. Only the variable holding the sum needs to be bigger.",
                Solution = """
                    byte baseArmour = 40;
                    byte shieldArmour = 25;
                    int totalArmour = baseArmour + shieldArmour;
                    Console.WriteLine("Armour: " + totalArmour);
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Watch it wrap",
                Prompt = "Declare `int counter = int.MaxValue;`, add 1 with `counter = counter + 1;`, and print it. Then do the same with `long bigCounter = int.MaxValue;` and `bigCounter = bigCounter + 1;`.",
                StarterCode = "// Overflow an int, then do the same with a long.\n",
                ExpectedOutput = "-2147483648\n2147483648",
                MustContain = ["int counter = int.MaxValue;", "counter = counter + 1;", "long bigCounter = int.MaxValue;", "bigCounter = bigCounter + 1;"],
                MustNotContain = ["2147483648"],
                Hint = "Six statements: declare, add, print for the int, then the same three for the long.",
                Solution = """
                    int counter = int.MaxValue;
                    counter = counter + 1;
                    Console.WriteLine(counter);

                    long bigCounter = int.MaxValue;
                    bigCounter = bigCounter + 1;
                    Console.WriteLine(bigCounter);
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Overflow before it arrives",
                Prompt = "This should print `2700000000`, but it prints a negative number. Both values are `int`, so the multiplication happens in `int` and overflows before the answer ever reaches the `long`. Make `goldPerQuest` a `long` so the maths happens in `long`.",
                StarterCode = """
                    int goldPerQuest = 300000;
                    int questsCompleted = 9000;
                    long totalGold = goldPerQuest * questsCompleted;
                    Console.WriteLine(totalGold);
                    """,
                ExpectedOutput = "2700000000",
                MustContain = ["long goldPerQuest"],
                Hint = "When one side of * is a long, C# does the whole multiplication in long.",
                Solution = """
                    long goldPerQuest = 300000;
                    int questsCompleted = 9000;
                    long totalGold = goldPerQuest * questsCompleted;
                    Console.WriteLine(totalGold);
                    """,
            },
            new Exercise
            {
                Id = "1.3.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The realm's gold",
                Prompt = "There are 1,200,000 townsfolk in the realm, and each carries 2,500 gold. The first two lines must stay exactly as they are. Work out the total in a `long` called `totalGold` and print `Total gold: 3000000000`. Right now it prints a negative number.",
                StarterCode = """
                    int townsfolk = 1200000;
                    int goldEach = 2500;
                    long totalGold = townsfolk * goldEach;
                    Console.WriteLine("Total gold: " + totalGold);
                    """,
                ExpectedOutput = "Total gold: 3000000000",
                MustContain = ["int townsfolk = 1200000;", "int goldEach = 2500;", "long totalGold"],
                MustNotContain = ["3000000000"],
                Hint = "townsfolk * goldEach overflows because both sides are int. Can you get one of the values into a long before any multiplying happens? totalGold is already a long.",
                Solution = """
                    int townsfolk = 1200000;
                    int goldEach = 2500;
                    long totalGold = townsfolk;
                    totalGold = totalGold * goldEach;
                    Console.WriteLine("Total gold: " + totalGold);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.3.d1",
                Prompt = "Torch fuel runs from 0 to 255, so `byte` is the right type, and this torch should start full. The compiler says **CS0031: Constant value '256' cannot be converted to a 'byte'**. Should print `Fuel: 255`.",
                BrokenCode = """
                    byte torchFuel = 256;
                    Console.WriteLine("Fuel: " + torchFuel);
                    """,
                ExpectedOutput = "Fuel: 255",
                Hint = "A byte's 256 values run from 0 to 255, so full is 255. byte.MaxValue says that without a magic number.",
                Solution = """
                    byte torchFuel = byte.MaxValue;
                    Console.WriteLine("Fuel: " + torchFuel);
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.3.d2",
                Prompt = "The hero banks a quest reward. Should print `Total: 2500000000`, but it prints a negative number.",
                BrokenCode = """
                    int bankedGold = 2000000000;
                    int questReward = 500000000;
                    int total = bankedGold + questReward;
                    Console.WriteLine("Total: " + total);
                    """,
                ExpectedOutput = "Total: 2500000000",
                Hint = "2.5 billion is past int.MaxValue. Making only total a long isn't enough, because int + int is still worked out as an int. Make all three long.",
                Solution = """
                    long bankedGold = 2000000000;
                    long questReward = 500000000;
                    long total = bankedGold + questReward;
                    Console.WriteLine("Total: " + total);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which type is the default choice for whole numbers?",
                null,
                ["int", "long", "short", "byte"],
                0,
                "int is what literals like 42 are, and what most of .NET uses. Pick something else only for a reason."),
            new QuizQuestion(
                "What is the largest value a byte can hold?",
                null,
                ["255", "256", "127", "65535"],
                0,
                "A byte has 256 possible values, and they start at 0, so the top is 255."),
            new QuizQuestion(
                "An int variable holds int.MaxValue, and 1 is added. What does it hold now?",
                null,
                ["-2147483648, because it wraps round", "2147483648", "It stays at int.MaxValue", "The program always crashes"],
                0,
                "By default, overflow wraps silently. Lesson 1.5.5 shows how to make it an error instead."),
            new QuizQuestion(
                "Why does `byte c = a + b;` fail when a and b are bytes?",
                null,
                ["Adding bytes gives an int, which needs a cast to go into a byte", "Bytes can't be added at all", "The answer is always bigger than 255", "c is a keyword"],
                0,
                "C# does arithmetic on small types as int. That's error CS0266."),
            new QuizQuestion(
                "What is `int` short for?",
                null,
                ["System.Int32, a 32-bit integer", "System.Integer, an integer of any size", "System.Int64, a 64-bit integer", "Nothing: int is its own type"],
                0,
                "The C# keywords are aliases for .NET types. The number in the name is the size in bits."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.3.c1", "The four main integer types", "byte: 1 byte, 0 to 255. short: 2 bytes, about ±32 thousand. int: 4 bytes, about ±2.1 billion. long: 8 bytes, about ±9.2 quintillion."),
            new RecapCard("1.3.3.c2", "Which integer type by default?", "int. Use long when values might pass about 2.1 billion, and byte for raw data like files and colours."),
            new RecapCard("1.3.3.c3", "What happens when an int overflows?", "By default it wraps round silently: int.MaxValue + 1 becomes int.MinValue."),
            new RecapCard("1.3.3.c4", "Why is byte + byte an int?", "C# does arithmetic on small types as int, so the result needs an int variable or a cast."),
        ],
    };

    private static LessonContent FloatingPointAndDecimal() => new()
    {
        LessonId = "1.3.4",
        Concept = """
            Whole numbers aren't enough. A sword weighs 3.5 kg, a critical hit lands 25% of the time, a potion costs 2.99. For numbers with a fractional part, C# has three types:

            - `double`: 8 bytes, about 15 to 17 significant digits. The default: any literal with a decimal point, like `3.5`, is a double.
            - `float`: 4 bytes, about 6 to 9 significant digits. Its literals need an `f` suffix: `3.5f`.
            - `decimal`: 16 bytes, 28 to 29 significant digits, and it counts in tens. Its literals need an `m` suffix: `2.99m`. Think "m for money".

            **Significant digits** are how many digits of a number the type can keep, wherever the decimal point falls. A double can store 1234.5678 or 0.00012345678 equally well, but not 20 digits of either.

            **double** is the everyday choice for measurements: distances, speeds, weights, percentages, averages, chances.

            **float** saves memory, and it's what game engines and graphics cards usually work in. Use it when a library asks for it.

            **decimal** is for money, and anything else where the exact decimal digits matter.

            **Why not double for money?** double and float store numbers in binary. Most decimal fractions, like 0.1, can't be written exactly in binary, in the same way that 1/3 can't be written exactly in decimal: 0.3333... goes on forever. So tiny errors creep in. As doubles, `0.1 + 0.2` is `0.30000000000000004`. As decimals, `0.1m + 0.2m` is exactly `0.3`. For a shop, a bank or a business app, those errors aren't acceptable.

            **Suffixes matter.** `decimal price = 2.99;` fails with **CS0664: Literal of type double cannot be implicitly converted to type 'decimal'; use an 'M' suffix to create a literal of this type**. `float speed = 1.5;` fails the same way, asking for an `F`. Upper- and lower-case suffixes both work.

            **Mixing types.** A whole number fits into any of the three: `double weight = 3;` is fine. But decimal doesn't mix with double or float. `price * 1.2`, where `price` is a decimal, fails with **CS0019: Operator '*' cannot be applied to operands of type 'decimal' and 'double'**. Write `price * 1.2m`. And storing a double variable in a decimal, or the other way round, needs a cast (unit 1.5), or you get **CS0266**.

            **Printing.** `Console.WriteLine(2.50)` prints `2.5`: a double doesn't remember trailing zeros. A decimal does: `2.50m` prints `2.50`. Format strings (lesson 1.6.4) give you full control over how numbers look.

            **Dividing.** Dividing two ints throws the fraction away: 7 / 2 is 3 (lesson 1.4.2 explains). With a double on either side, 7.0 / 2 is 3.5. Dividing a double by zero doesn't crash: you get infinity, or NaN ("not a number") for 0.0 / 0. Dividing a decimal or an int by zero crashes with a `DivideByZeroException`.
            """,
        UnderTheHood = """
            float and double follow the **IEEE 754** standard, which almost every processor implements in hardware. A double's 64 bits are split into 1 sign bit, 11 exponent bits and 52 fraction bits. The number is stored as roughly 1.fraction × 2 to the power of the exponent: scientific notation in binary. A float has 1, 8 and 23 bits.

            Because the exponent moves the binary point, a double can be enormous (up to about 1.7 × 10^308) or tiny, but it always keeps the same number of significant binary digits: 53, counting a hidden leading 1. So precision is relative. Near 1, doubles are packed incredibly closely. Past about 9 quadrillion (2 to the power of 53), they're spaced more than 1 apart, so a double can't even hold every whole number there.

            In binary, 0.1 is 0.000110011001100... repeating forever, so it's rounded to the nearest double, which is about 0.1000000000000000055511151231257827. Add two rounded numbers and the rounding errors can show. .NET prints the shortest text that turns back into exactly the same double, which is why you see `0.30000000000000004` rather than 0.3.

            A decimal is stored as a 96-bit whole number, a **scale** from 0 to 28 (how many digits sit after the point) and a sign. 2.99m is 299 with a scale of 2. Because it counts in tenths and hundredths, 0.1 is exact. The scale is also why 2.50m remembers its trailing zero: it's 250 with a scale of 2.

            Processors have no hardware for decimal, so its maths runs in software and is much slower than double. For money, that's a price worth paying. decimal also has no infinity: dividing by zero throws instead.

            The keywords are aliases again: `double` is `System.Double`, `float` is `System.Single` (single precision) and `decimal` is `System.Decimal`.
            """,
        Examples =
        [
            new WorkedExample(
                "Three types, three suffixes",
                """
                double swordWeight = 3.5;
                float walkSpeed = 1.25f;
                decimal potionPrice = 2.99m;

                Console.WriteLine("Sword: " + swordWeight + " kg");
                Console.WriteLine("Speed: " + walkSpeed + " m/s");
                Console.WriteLine("Potion: " + potionPrice + " gold");
                """,
                """
                - `3.5` needs no suffix, because a decimal-point literal is a double already.
                - `1.25f` is a float. Without the `f` you'd get CS0664.
                - `2.99m` is a decimal, the right type for a price.

                It prints `Sword: 3.5 kg`, `Speed: 1.25 m/s` and `Potion: 2.99 gold`. Delete the `m` from `2.99m` and read the error.
                """),
            new WorkedExample(
                "Why money needs decimal",
                """
                double doubleTotal = 0.1 + 0.2;
                decimal decimalTotal = 0.1m + 0.2m;

                Console.WriteLine(doubleTotal);
                Console.WriteLine(decimalTotal);
                Console.WriteLine(doubleTotal == 0.3);
                """,
                """
                - As doubles, 0.1 and 0.2 are both slightly off, and their sum prints as `0.30000000000000004`.
                - As decimals, both are exact, and the sum is exactly `0.3`.
                - `==` asks "are these equal?" (lesson 1.4.6). For the double, the answer is `False`.

                Imagine a shop that checks whether a customer paid exactly the right amount. With doubles, it would sometimes say no to a correct payment. Lesson 1.5.6 covers more of these traps.
                """),
            new WorkedExample(
                "How many digits each type keeps",
                """
                float floatThird = 1f / 3;
                double doubleThird = 1.0 / 3;
                decimal decimalThird = 1m / 3;

                Console.WriteLine(floatThird);
                Console.WriteLine(doubleThird);
                Console.WriteLine(decimalThird);
                """,
                """
                One third goes on forever in any base, so each type keeps as many digits as it can:

                ```
                0.33333334
                0.3333333333333333
                0.3333333333333333333333333333
                ```

                - The float keeps about 8 digits, and its last one is already wrong.
                - The double keeps 16.
                - The decimal keeps 28.

                The suffixes matter here too: `1 / 3` with no suffix and no decimal point is integer division, which gives `0`.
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
                "A decimal remembers its scale, so the trailing zero stays. The m suffix is only part of the code, never the output."),
            new PredictQuestion(
                """
                double half = 7.0 / 2;
                Console.WriteLine(half);
                """,
                "What does this print?",
                ["3.5", "3", "4", "3.50"],
                0,
                "7.0 is a double, so the division keeps the fraction. A double doesn't keep trailing zeros, so it's 3.5, not 3.50."),
            new PredictQuestion(
                """
                decimal cost = 9.99;
                Console.WriteLine(cost);
                """,
                "What happens?",
                ["Error CS0664: the literal is a double and needs an M suffix", "It prints 9.99", "It prints 9.990000000000000", "It prints 10"],
                0,
                "9.99 on its own is a double literal, and C# won't silently turn a double into a decimal. Write 9.99m."),
            new PredictQuestion(
                """
                Console.WriteLine(0.1 + 0.2 == 0.3);
                """,
                "What does this print?",
                ["False", "True", "0.3", "An error"],
                0,
                "As doubles, 0.1 + 0.2 is 0.30000000000000004, which isn't quite the double nearest to 0.3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Pick the suffix",
                Prompt = "Both declarations fail with **CS0664**. Keep the types as they are, and add the right suffix to each number so the program prints `3.75` and `2.5`.",
                StarterCode = """
                    decimal potionPrice = 3.75;
                    float jumpHeight = 2.5;
                    Console.WriteLine(potionPrice);
                    Console.WriteLine(jumpHeight);
                    """,
                ExpectedOutput = "3.75\n2.5",
                MustContain = ["decimal potionPrice", "float jumpHeight"],
                Hint = "m for decimal, f for float, written straight after the last digit.",
                Solution = """
                    decimal potionPrice = 3.75m;
                    float jumpHeight = 2.5f;
                    Console.WriteLine(potionPrice);
                    Console.WriteLine(jumpHeight);
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A double for distance",
                Prompt = "The hero walks 2.5 km to the village and then 4.75 km to the castle. Store both distances in `double` variables, add them up, and print `Total: 7.25 km`.",
                ExpectedOutput = "Total: 7.25 km",
                MustContain = ["double"],
                MustNotContain = ["7.25"],
                Hint = "Declare two doubles and a third for the total, then print \"Total: \" + total + \" km\".",
                Solution = """
                    double toVillage = 2.5;
                    double toCastle = 4.75;
                    double total = toVillage + toCastle;
                    Console.WriteLine("Total: " + total + " km");
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Money adds up exactly",
                Prompt = "A shopping trip: a potion for 2.99, an antidote for 1.49 and a map for 5.50. Store each price as a `decimal`, add them up, and print `Total: 9.98`.",
                ExpectedOutput = "Total: 9.98",
                MustContain = ["decimal"],
                MustNotContain = ["9.98", "double"],
                Hint = "Every price needs the m suffix, like 2.99m. Then add the three variables into a fourth.",
                Solution = """
                    decimal potionPrice = 2.99m;
                    decimal antidotePrice = 1.49m;
                    decimal mapPrice = 5.50m;
                    decimal total = potionPrice + antidotePrice + mapPrice;
                    Console.WriteLine("Total: " + total);
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Don't mix decimal and double",
                Prompt = "The compiler says **CS0019: Operator '*' cannot be applied to operands of type 'decimal' and 'double'**. Make `1.2` a decimal so the program prints `48.0`.",
                StarterCode = """
                    decimal swordPrice = 40m;
                    decimal withTax = swordPrice * 1.2;
                    Console.WriteLine(withTax);
                    """,
                ExpectedOutput = "48.0",
                MustContain = ["swordPrice *"],
                MustNotContain = ["48"],
                Hint = "1.2 is a double literal. Add the decimal suffix. Notice the answer keeps one decimal place, because 1.2m has one.",
                Solution = """
                    decimal swordPrice = 40m;
                    decimal withTax = swordPrice * 1.2m;
                    Console.WriteLine(withTax);
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "One third, three ways",
                Prompt = "Print one third as a float, a double and a decimal, in that order, using `1f / 3`, `1.0 / 3` and `1m / 3`. Compare how many digits each one keeps.",
                StarterCode = "// Print 1f / 3, then 1.0 / 3, then 1m / 3.\n",
                ExpectedOutput = "0.33333334\n0.3333333333333333\n0.3333333333333333333333333333",
                MustContain = ["1f / 3", "1.0 / 3", "1m / 3"],
                Hint = "Each expression can go straight inside Console.WriteLine.",
                Solution = """
                    Console.WriteLine(1f / 3);
                    Console.WriteLine(1.0 / 3);
                    Console.WriteLine(1m / 3);
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Average damage",
                Prompt = "This prints `Average: 8`. `total / 3` divides two ints, which throws the fraction away before the answer ever becomes a double. Divide by `3.0` instead so it prints `Average: 8.333333333333334`.",
                StarterCode = """
                    int firstHit = 7;
                    int secondHit = 8;
                    int thirdHit = 10;
                    int total = firstHit + secondHit + thirdHit;
                    double average = total / 3;
                    Console.WriteLine("Average: " + average);
                    """,
                ExpectedOutput = "Average: 8.333333333333334",
                MustContain = ["/ 3.0"],
                Hint = "With a double on one side of /, C# divides as doubles and keeps the fraction.",
                Solution = """
                    int firstHit = 7;
                    int secondHit = 8;
                    int thirdHit = 10;
                    int total = firstHit + secondHit + thirdHit;
                    double average = total / 3.0;
                    Console.WriteLine("Average: " + average);
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A decimal purse",
                Prompt = "The compiler says **CS0266: Cannot implicitly convert type 'double' to 'decimal'**. Gold is money, so make `purse` a `decimal` (with the right suffix on its value). It should print `12.5`.",
                StarterCode = """
                    double purse = 12.5;
                    decimal savings = purse;
                    Console.WriteLine(savings);
                    """,
                ExpectedOutput = "12.5",
                MustContain = ["decimal purse"],
                Hint = "Change the type on line 1 and add m to 12.5. Then both variables are decimals and the copy just works.",
                Solution = """
                    decimal purse = 12.5m;
                    decimal savings = purse;
                    Console.WriteLine(savings);
                    """,
            },
            new Exercise
            {
                Id = "1.3.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The shop's bill",
                Prompt = "Write the shop's bill using `decimal` for every price. Four potions cost 2.49 each, a lantern costs 10.00, and the shopkeeper takes 1.50 off. Print `Potions: 9.96`, `Before discount: 19.96` and `To pay: 18.46`. Let C# do every sum.",
                ExpectedOutput = "Potions: 9.96\nBefore discount: 19.96\nTo pay: 18.46",
                MustContain = ["decimal"],
                MustNotContain = ["double", "9.96", "18.46"],
                Hint = "Declare the three prices with the m suffix. Then work out potionsCost (price × 4), beforeDiscount (add the lantern) and toPay (take the discount off), and print each one.",
                Solution = """
                    decimal potionPrice = 2.49m;
                    decimal lanternPrice = 10.00m;
                    decimal discount = 1.50m;

                    decimal potionsCost = potionPrice * 4;
                    decimal beforeDiscount = potionsCost + lanternPrice;
                    decimal toPay = beforeDiscount - discount;

                    Console.WriteLine("Potions: " + potionsCost);
                    Console.WriteLine("Before discount: " + beforeDiscount);
                    Console.WriteLine("To pay: " + toPay);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.4.d1",
                Prompt = "Should print `Shield: 24.99 gold`. The compiler says **CS0664: Literal of type double cannot be implicitly converted to type 'decimal'; use an 'M' suffix to create a literal of this type**.",
                BrokenCode = """
                    decimal shieldPrice = 24.99;
                    Console.WriteLine("Shield: " + shieldPrice + " gold");
                    """,
                ExpectedOutput = "Shield: 24.99 gold",
                Hint = "The error message tells you the fix.",
                Solution = """
                    decimal shieldPrice = 24.99m;
                    Console.WriteLine("Shield: " + shieldPrice + " gold");
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.4.d2",
                Prompt = "The hero pays exactly the right amount for a trinket, so the change should print as `Change: 0.0`. Instead it prints a strange, tiny number. Money belongs in `decimal`.",
                BrokenCode = """
                    double purse = 0.1 + 0.2;
                    double trinketPrice = 0.3;
                    double change = purse - trinketPrice;
                    Console.WriteLine("Change: " + change);
                    """,
                ExpectedOutput = "Change: 0.0",
                Hint = "Make all three variables decimal, and give every number the m suffix.",
                Solution = """
                    decimal purse = 0.1m + 0.2m;
                    decimal trinketPrice = 0.3m;
                    decimal change = purse - trinketPrice;
                    Console.WriteLine("Change: " + change);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which type should hold a price in a shop?",
                null,
                ["decimal", "double", "float", "int, always"],
                0,
                "decimal stores decimal digits exactly, so sums of prices come out right to the penny."),
            new QuizQuestion(
                "What type is the literal `4.5`?",
                null,
                ["double", "float", "decimal", "int"],
                0,
                "A literal with a decimal point and no suffix is a double. Add f for float or m for decimal."),
            new QuizQuestion(
                "Why does `0.1 + 0.2` print `0.30000000000000004` as a double?",
                null,
                ["double stores numbers in binary, and 0.1 can't be stored exactly", "There's a bug in .NET", "double only keeps 2 digits", "Console.WriteLine adds extra digits"],
                0,
                "Like 1/3 in decimal, 0.1 goes on forever in binary, so it's rounded, and the rounding shows in the sum."),
            new QuizQuestion(
                "Which suffix makes a decimal literal?",
                null,
                ["m", "d", "f", "dec"],
                0,
                "m, for money. d is for double, which numbers with a decimal point already are, and f is for float."),
            new QuizQuestion(
                "What does `Console.WriteLine(7.0 / 2);` print?",
                null,
                ["3.5", "3", "3.50", "4"],
                0,
                "7.0 is a double, so the division keeps the fraction. Doubles don't print trailing zeros."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.4.c1", "double, float and decimal", "double: 8 bytes, about 15 to 17 digits, the default. float: 4 bytes, about 6 to 9 digits, suffix f. decimal: 16 bytes, 28 to 29 digits, counts in tens, suffix m."),
            new RecapCard("1.3.4.c2", "Why use decimal for money?", "It stores decimal digits exactly, so 0.1m + 0.2m is exactly 0.3. double works in binary and picks up tiny errors."),
            new RecapCard("1.3.4.c3", "What does CS0664 mean?", "A literal like 9.99 is a double. Add m to make it a decimal (9.99m) or f to make it a float (1.5f)."),
            new RecapCard("1.3.4.c4", "Can decimal and double mix?", "No. decimal * double is CS0019. Make both decimal, for example price * 1.2m."),
        ],
    };

    private static LessonContent ChoosingANumberType() => new()
    {
        LessonId = "1.3.5",
        Concept = """
            You now know seven number types. Picking the right one takes a few seconds once you know which questions to ask, and picking the wrong one causes some of the sneakiest bugs in programming: money that's off by a fraction of a penny, or gold that jumps to four billion.

            Think of it like choosing a container in a kitchen. You wouldn't store soup in a sieve or flour in a thimble. Each container suits a kind of thing, and the same goes for number types.

            **Ask these questions, in order:**

            1. **Is it money, or something else that must be exact in decimal steps?** Use `decimal`. Prices with pennies, wages, balances, tax rates.
            2. **Is it a count of whole things?** Use `int`. Health, levels, arrows, monsters defeated. Gold that only ever comes in whole coins is a count too.
            3. **Could the count pass about 2 billion?** Use `long`. Play time in milliseconds, file sizes in bytes, totals added up over a very long game.
            4. **Is it a measurement or a ratio?** Use `double`. Distances, speeds, weights, percentages, averages, chances.
            5. **Does a library ask for something specific?** Use what it asks for. Many game engines work in `float`, and file and image code works in `byte`.

            The short version: **int for counting, double for measuring, decimal for money.**

            **Leave headroom, and don't shrink.** A level cap of 60 fits in a byte, but use an int anyway. You'd save 3 bytes, and small types make you write casts everywhere (lesson 1.3.3). Small types are for storing millions of values, or matching a file format.

            **"Can't be negative" isn't a reason to go unsigned.** It's tempting to store gold in a `uint`, because gold can't be negative. Don't. If a bug ever subtracts too much, a `uint` doesn't go negative: it wraps round to over 4 billion, and the hero is suddenly rich. With an `int`, the gold goes to -15, which is obviously wrong and easy to check for (unit 1.7). .NET itself follows this rule: the length of an array is an `int`.

            **Exact or approximate?** If two results must match exactly after some maths, as with money or points awarded in fixed steps, avoid double. If tiny errors don't matter, as in physics, graphics or statistics, double is faster and has a huge range.

            **Range isn't precision.** Range is how big a number can be; precision is how many digits it keeps. A float can reach about 3.4 × 10^38, but it only keeps about 7 digits, so store 16,777,217 in a float and you get 16,777,216.

            **Errors to expect when you choose wrongly:**

            - **CS0266** when a value needs a bigger or different type, like a long going into an int.
            - **CS0019** when decimal meets double in one calculation.
            - No error at all when an int or uint overflows. That's what makes those bugs dangerous.
            """,
        UnderTheHood = """
            **Speed.** `int`, `long`, `float` and `double` map straight onto processor instructions: adding two doubles is a single instruction on a modern chip. `decimal` has no hardware support. Each decimal operation is a method call that does the work in several integer steps, so it's many times slower. In a game loop doing millions of calculations a second, that adds up. In a shop or an invoice, it never will.

            **Memory.** One variable never matters. Big arrays do: a million `double`s take 8 MB, a million `float`s 4 MB, and a million `decimal`s 16 MB. That's one reason game engines use float for the positions of everything in a 3D world.

            **What uint really does.** To the processor, signed and unsigned subtraction are the same instruction on the same bits. 3 - 5 gives the bit pattern for -2. Read as an int, that's -2. Read as a uint, the very same bits mean 4,294,967,294. The type only decides how the bits are interpreted.

            **How each kind fails.** Integers overflow by wrapping round, silently. Doubles that get too big become infinity, and impossible results like 0.0 / 0 become NaN ("not a number"). Decimals that overflow throw an `OverflowException`, and dividing a decimal by zero throws too. Knowing how each type fails tells you what to check for.

            **Why .NET avoids unsigned types.** They aren't part of the **Common Language Specification**, the set of features every .NET language promises to support. So public methods in libraries use `int` for counts and lengths, so that any .NET language can call them.
            """,
        Examples =
        [
            new WorkedExample(
                "Each value in its natural type",
                """
                int potions = 3;
                long playTimeMs = 5400000000;
                double criticalChance = 0.15;
                decimal shopBalance = 1250.75m;

                Console.WriteLine("Potions: " + potions);
                Console.WriteLine("Play time: " + playTimeMs + " ms");
                Console.WriteLine("Critical chance: " + criticalChance);
                Console.WriteLine("Shop balance: " + shopBalance);
                """,
                """
                Each variable went through the questions:

                - `potions` counts whole things, so `int`.
                - `playTimeMs` counts too, but 5.4 billion milliseconds (about 62 days) is past int's limit, so `long`.
                - `criticalChance` is a ratio, so `double`.
                - `shopBalance` is money, so `decimal`.

                It prints `Potions: 3`, `Play time: 5400000000 ms`, `Critical chance: 0.15` and `Shop balance: 1250.75`.
                """),
            new WorkedExample(
                "Why not uint?",
                """
                uint goldUnsigned = 3;
                goldUnsigned = goldUnsigned - 5;
                Console.WriteLine(goldUnsigned);

                int gold = 3;
                gold = gold - 5;
                Console.WriteLine(gold);
                """,
                """
                Both heroes have 3 gold and both spend 5, which a bug has allowed.

                - The `uint` can't go negative, so it wraps round and prints `4294967294`. The bug just made the hero rich, and nothing looks wrong.
                - The `int` goes to `-2`. That's still a bug, but it's obvious, and a simple check (unit 1.7) can catch it.

                This is why int is the right choice even for values that should never be negative.
                """),
            new WorkedExample(
                "Coins that add up exactly",
                """
                decimal exactPurse = 0m;
                exactPurse = exactPurse + 0.10m;
                exactPurse = exactPurse + 0.10m;
                exactPurse = exactPurse + 0.10m;
                Console.WriteLine(exactPurse);

                double roughPurse = 0;
                roughPurse = roughPurse + 0.10;
                roughPurse = roughPurse + 0.10;
                roughPurse = roughPurse + 0.10;
                Console.WriteLine(roughPurse);
                """,
                """
                Three silver coins worth 0.10 each, added to two purses.

                - The decimal purse prints `0.30`: exact, and it even keeps the two decimal places.
                - The double purse prints `0.30000000000000004`.

                A few of these tiny errors in a game's shop might go unnoticed. In a real business app, adding up thousands of payments, they turn into accounts that don't balance.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                uint arrows = 2;
                arrows = arrows - 3;
                Console.WriteLine(arrows);
                """,
                "What does this print?",
                ["4294967295", "-1", "0", "An error, because a uint can't go below 0"],
                0,
                "A uint can't hold -1, so it wraps round to its largest value. There's no error and no warning."),
            new PredictQuestion(
                """
                long steps = 3000000000;
                int stepsCopy = steps;
                """,
                "What happens?",
                ["Error CS0266: a long can't go into an int without a cast", "stepsCopy holds 3000000000", "stepsCopy wraps to a negative number", "stepsCopy holds int.MaxValue"],
                0,
                "Every long might be too big for an int, so C# refuses the conversion unless you ask for it with a cast (unit 1.5)."),
            new PredictQuestion(
                """
                decimal coins = 0.10m + 0.10m + 0.10m;
                Console.WriteLine(coins);
                """,
                "What does this print?",
                ["0.30", "0.3", "0.30000000000000004", "0"],
                0,
                "Decimal addition is exact, and the result keeps the two decimal places of its parts."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Types for a hero",
                Prompt = "Declare `level` (14), `gold` (2350 whole coins), `walkSpeed` (1.4 metres per second) and `criticalChance` (0.2), each with the type this lesson recommends. Then print them in that order, one per line.",
                ExpectedOutput = "14\n2350\n1.4\n0.2",
                MustContain = ["int level", "int gold", "double walkSpeed", "double criticalChance"],
                Hint = "Two of them are counts and two are measurements or ratios.",
                Solution = """
                    int level = 14;
                    int gold = 2350;
                    double walkSpeed = 1.4;
                    double criticalChance = 0.2;

                    Console.WriteLine(level);
                    Console.WriteLine(gold);
                    Console.WriteLine(walkSpeed);
                    Console.WriteLine(criticalChance);
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The innkeeper's ledger",
                Prompt = "The innkeeper's ledger shows 149.99 crowns, and a traveller pays 50.01. Use the right type for money, add the payment to the balance, and print `Balance: 200.00`.",
                ExpectedOutput = "Balance: 200.00",
                MustContain = ["decimal"],
                MustNotContain = ["200", "double"],
                Hint = "Money is decimal, and decimal literals need the m suffix. The result keeps two decimal places by itself.",
                Solution = """
                    decimal balance = 149.99m;
                    decimal payment = 50.01m;
                    balance = balance + payment;
                    Console.WriteLine("Balance: " + balance);
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Too many milliseconds",
                Prompt = "Five billion milliseconds, about 58 days of play, won't fit in an `int`. The compiler says **CS0266: Cannot implicitly convert type 'long' to 'int'**. Pick the right type so it prints `Played for 5000000000 ms`.",
                StarterCode = """
                    int playTimeMs = 5000000000;
                    Console.WriteLine("Played for " + playTimeMs + " ms");
                    """,
                ExpectedOutput = "Played for 5000000000 ms",
                MustContain = ["long playTimeMs"],
                Hint = "It's still a count of whole things, just a very big one.",
                Solution = """
                    long playTimeMs = 5000000000;
                    Console.WriteLine("Played for " + playTimeMs + " ms");
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Measurements aren't counts",
                Prompt = "The compiler says **CS0266: Cannot implicitly convert type 'double' to 'int'**. A sword's length and weight are measurements. Fix the types so it prints `Length: 0.85 m` and `Weight: 1.6 kg`.",
                StarterCode = """
                    int swordLength = 0.85;
                    int swordWeight = 1.6;
                    Console.WriteLine("Length: " + swordLength + " m");
                    Console.WriteLine("Weight: " + swordWeight + " kg");
                    """,
                ExpectedOutput = "Length: 0.85 m\nWeight: 1.6 kg",
                MustContain = ["double swordLength", "double swordWeight"],
                Hint = "Measurements with fractions belong in double.",
                Solution = """
                    double swordLength = 0.85;
                    double swordWeight = 1.6;
                    Console.WriteLine("Length: " + swordLength + " m");
                    Console.WriteLine("Weight: " + swordWeight + " kg");
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Don't go unsigned",
                Prompt = "The hero buys a sword they can't afford, and instead of going negative, their gold jumps to over 4 billion. Switch both variables to `int` so the bug is visible: it should print `Gold: -15`.",
                StarterCode = """
                    uint gold = 20;
                    uint swordPrice = 35;
                    gold = gold - swordPrice;
                    Console.WriteLine("Gold: " + gold);
                    """,
                ExpectedOutput = "Gold: -15",
                MustContain = ["int gold", "int swordPrice"],
                MustNotContain = ["uint"],
                Hint = "Change uint to int on both declarations. The subtraction stays the same.",
                Solution = """
                    int gold = 20;
                    int swordPrice = 35;
                    gold = gold - swordPrice;
                    Console.WriteLine("Gold: " + gold);
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Exact coins",
                Prompt = "This prints `0.30000000000000004`. Make `purse` a `decimal`, and every number in it a decimal too, so it prints exactly `0.30`.",
                StarterCode = """
                    double purse = 0.10;
                    purse = purse + 0.10;
                    purse = purse + 0.10;
                    Console.WriteLine(purse);
                    """,
                ExpectedOutput = "0.30",
                MustContain = ["decimal purse"],
                Hint = "Change the type, then put m after each of the three 0.10s.",
                Solution = """
                    decimal purse = 0.10m;
                    purse = purse + 0.10m;
                    purse = purse + 0.10m;
                    Console.WriteLine(purse);
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A save file's numbers",
                Prompt = "A save file records the hero's level (37), the total gold earned over the whole game (6400000000), the hero's height in metres (1.82) and the price paid for their house (2500.50 crowns). Declare them as `level`, `totalGoldEarned`, `height` and `housePrice`, each with the best type, and print each on its own line.",
                ExpectedOutput = "37\n6400000000\n1.82\n2500.50",
                MustContain = ["int level", "long totalGoldEarned", "double height", "decimal housePrice"],
                Hint = "Go through the questions for each one: a small count, a huge count, a measurement, and money.",
                Solution = """
                    int level = 37;
                    long totalGoldEarned = 6400000000;
                    double height = 1.82;
                    decimal housePrice = 2500.50m;

                    Console.WriteLine(level);
                    Console.WriteLine(totalGoldEarned);
                    Console.WriteLine(height);
                    Console.WriteLine(housePrice);
                    """,
            },
            new Exercise
            {
                Id = "1.3.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The arrow caravan",
                Prompt = "A caravan carries 1,500,000 crates. Each crate holds 2,000 arrows and costs 12.75 crowns. Choose types for the crates, the arrows per crate and the price, then work out the total number of arrows and the total cost. Print `Arrows: 3000000000` and `Cost: 19125000.00`.",
                ExpectedOutput = "Arrows: 3000000000\nCost: 19125000.00",
                MustContain = ["long", "decimal"],
                MustNotContain = ["3000000000", "19125000"],
                Hint = "3 billion arrows won't fit in an int, and an int times an int overflows before it's stored, so make the crate count a long. The cost is money, so it's a decimal, and long times decimal gives a decimal.",
                Solution = """
                    long crates = 1500000;
                    int arrowsPerCrate = 2000;
                    decimal cratePrice = 12.75m;

                    long totalArrows = crates * arrowsPerCrate;
                    decimal totalCost = crates * cratePrice;

                    Console.WriteLine("Arrows: " + totalArrows);
                    Console.WriteLine("Cost: " + totalCost);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.5.d1",
                Prompt = "Should print `Played for 3000000000 ms`, but it prints a negative number. Three million seconds is fine as an int, but in milliseconds it's 3 billion.",
                BrokenCode = """
                    int secondsPlayed = 3000000;
                    int msPlayed = secondsPlayed * 1000;
                    Console.WriteLine("Played for " + msPlayed + " ms");
                    """,
                ExpectedOutput = "Played for 3000000000 ms",
                Hint = "msPlayed needs to be a long, and the multiplication has to happen in long too. 1000L is a long literal.",
                Solution = """
                    int secondsPlayed = 3000000;
                    long msPlayed = secondsPlayed * 1000L;
                    Console.WriteLine("Played for " + msPlayed + " ms");
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.5.d2",
                Prompt = "Should print `Level: 260`. The compiler says **CS0266: Cannot implicitly convert type 'int' to 'byte'**, and even with a cast, 260 wouldn't fit in a byte. Choose a better type.",
                BrokenCode = """
                    byte level = 250;
                    byte levelsGained = 10;
                    level = level + levelsGained;
                    Console.WriteLine("Level: " + level);
                    """,
                ExpectedOutput = "Level: 260",
                Hint = "Saving three bytes isn't worth it. Use the default type for counts.",
                Solution = """
                    int level = 250;
                    int levelsGained = 10;
                    level = level + levelsGained;
                    Console.WriteLine("Level: " + level);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which type fits a count of monsters defeated?",
                null,
                ["int", "double", "decimal", "byte"],
                0,
                "Counts of whole things are int, unless they might pass about 2 billion."),
            new QuizQuestion(
                "Which type fits a price in a real shop app?",
                null,
                ["decimal", "double", "float", "long"],
                0,
                "Money needs exact decimal digits, which only decimal gives you."),
            new QuizQuestion(
                "Why is uint a poor choice for gold, even though gold can't be negative?",
                null,
                ["A bug that subtracts too much wraps it to over 4 billion instead of going negative", "uint is slower than int", "uint can't hold numbers above 255", "uint is only for text"],
                0,
                "With int, the bug shows up as a negative number you can spot and check for."),
            new QuizQuestion(
                "Which type fits a hero's walking speed in metres per second?",
                null,
                ["double", "int", "decimal", "long"],
                0,
                "It's a measurement with a fraction, and tiny rounding errors don't matter."),
            new QuizQuestion(
                "A count might reach 5 billion. Which type?",
                null,
                ["long", "int", "uint", "short"],
                0,
                "int stops at about 2.1 billion, and even uint stops at about 4.3 billion."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.5.c1", "The rule of thumb for number types", "int for counting, double for measuring, decimal for money. long when a count might pass about 2 billion."),
            new RecapCard("1.3.5.c2", "Why avoid uint for values that can't be negative?", "Going below zero wraps it round to over 4 billion, silently. An int goes negative, which is easy to spot and check."),
            new RecapCard("1.3.5.c3", "When do byte and short help?", "When storing huge numbers of values, like big arrays, files or images, or to match a format. For single variables, use int."),
            new RecapCard("1.3.5.c4", "Range vs precision", "Range is how big a number can get; precision is how many digits it keeps. A float reaches about 10^38 but keeps only about 7 digits."),
        ],
    };
}
