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
        Booleans(),
        CharactersAndUnicode(),
        StringBasics(),
        VarAndTypeInference(),
        ConstantsAndLiterals(),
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

    private static LessonContent Booleans() => new()
    {
        LessonId = "1.3.6",
        Concept = """
            A **bool** holds one of exactly two values: `true` or `false`. It's the type for yes-or-no facts. Is the hero alive? Does she have the key? Is it night? Is the quest done? The name comes from George Boole, a mathematician who worked out an algebra of true and false in the 1800s.

            Think of the lever beside a dungeon door. It's either up or down. There's no "a bit up", and there's no number on it. A bool is that lever.

            ```
            bool isAlive = true;
            bool hasKey = false;
            ```

            **The rules:**

            - The values are the keywords `true` and `false`, in lower case. `True` is just an unknown name, so it's **CS0103**.
            - A bool prints as `True` or `False`, with a capital letter: `Console.WriteLine(hasKey);` prints `False`. That's the bool's text form, not the keyword.
            - Numbers aren't bools. In some languages 0 means false and 1 means true, but not in C#. `bool isAlive = 1;` is **CS0029: Cannot implicitly convert type 'int' to 'bool'**. Text isn't a bool either, even text that says true: `bool hasKey = "true";` is CS0029 too.

            **Name bools as questions.** Start with `is`, `has`, `can` or `should`: `isAlive`, `hasKey`, `canFly`, `shouldAutosave`. Then the code reads like English. A bool called `key` or `status` makes the reader guess what true means.

            **Comparisons make bools.** Most bools aren't typed in as `true` or `false`. They're answers to questions your code asks:

            ```
            bool isAlive = health > 0;
            bool isLowHealth = health < 20;
            bool isMaxLevel = level == 60;
            ```

            `>` means "greater than", `<` means "less than", and `==`, with two equals signs, asks "are these equal?". C# works out the answer and stores it. Lesson 1.4.6 covers all six comparison operators.

            **Careful: `=` stores, `==` compares.** `bool isDefeated = health = 0;` doesn't compare anything. It stores 0 in `health`, then tries to put that int into a bool, which is CS0029 again.

            **A bool holds an answer, not a question.** `bool isAlive = health > 0;` works the answer out once, on that line. If `health` changes later, `isAlive` doesn't update itself. When you need a fresh answer, work it out again.

            **Flipping with `!`.** The `!` operator, read "not", turns true into false and false into true. `isNight = !isNight;` flips a bool. Lesson 1.4.7 adds its partners, `&&` (and) and `||` (or).

            **What bools are for.** Decisions. In unit 1.7, `if (isAlive)` runs code only while the hero is alive, and in unit 1.8, loops keep going while a bool stays true. Every choice a game makes comes down to a bool.

            **Common errors:**

            - **CS0103**: `True` or `TRUE` instead of `true`.
            - **CS0029**: a number or a string where a bool should be, or `=` where you meant `==`.
            - **CS0246**: `Bool` with a capital B isn't a type. The keyword is `bool`.
            """,
        UnderTheHood = """
            The keyword `bool` is an alias for the .NET type `System.Boolean`, so `Boolean isAlive = true;` works too. A bool's text form comes from `bool.TrueString` and `bool.FalseString`, which are `"True"` and `"False"`. That's why the printed value and the keyword differ in case.

            A bool needs only one bit, but it takes a whole byte: `sizeof(bool)` is 1. Memory is addressed in bytes, so a byte is the smallest piece a processor can read or write by itself. When you need thousands of flags, `System.Collections.BitArray` and flags enums (lesson 1.14.3) pack eight into a byte.

            In the compiled IL, a bool is a number after all: `true` is loaded as 1 and `false` as 0. A comparison is a single instruction that leaves 1 or 0 behind. With `health` in local slot 0, `bool isAlive = health > 0;` compiles to:

            ```
            ldloc.0     // load health
            ldc.i4.0    // load 0
            cgt         // compare greater than: 1 if health > 0, otherwise 0
            stloc.1     // store the answer in isAlive
            ```

            `<` uses `clt` and `==` uses `ceq`. And `!isNight` compiles to "is it equal to 0?": load the bool, load 0, `ceq`. If the bool was 0, the answer is 1.

            So if the runtime stores bools as numbers anyway, why does C# refuse `bool isAlive = 1;`? To catch bugs. In C, `if (health = 0)` compiles, quietly sets health to zero and treats the result as false. C# turns that classic mistake into a compile error, because an int is never a bool.

            Fields of type bool (unit 2.1) start out as `false` if you don't set them. Local variables, as lesson 1.3.2 showed, must be given a value before they're read.
            """,
        Examples =
        [
            new WorkedExample(
                "Flags on a character sheet",
                """
                bool isAlive = true;
                bool hasKey = false;
                bool canFly = false;

                Console.WriteLine("Alive: " + isAlive);
                Console.WriteLine("Has the key: " + hasKey);
                Console.WriteLine("Can fly: " + canFly);

                hasKey = true;
                Console.WriteLine("Has the key: " + hasKey);
                """,
                """
                Three bools, each answering one question about the hero.

                - Joining a bool to text with `+` uses its text form, so the first three lines print `Alive: True`, `Has the key: False` and `Can fly: False`.
                - `hasKey = true;` is an ordinary assignment. The hero has found the key, so the last line prints `Has the key: True`.

                Notice how the names read: "has key: true" needs no explaining. Try renaming `canFly` to `flight` and see how much less it tells you.
                """),
            new WorkedExample(
                "Questions with yes-or-no answers",
                """
                int health = 12;
                int damage = 15;
                int level = 60;

                bool survivesHit = health > damage;
                bool isLowHealth = health < 20;
                bool isMaxLevel = level == 60;

                Console.WriteLine("Survives the hit: " + survivesHit);
                Console.WriteLine("Low health: " + isLowHealth);
                Console.WriteLine("At max level: " + isMaxLevel);
                """,
                """
                None of these bools is typed in as true or false. Each one is the answer to a comparison.

                - `health > damage` asks "is 12 greater than 15?". No, so `survivesHit` is false.
                - `health < 20` asks "is 12 less than 20?". Yes, so `isLowHealth` is true.
                - `level == 60` asks "is level equal to 60?". Yes, so `isMaxLevel` is true.

                It prints `Survives the hit: False`, `Low health: True` and `At max level: True`. Change `health` to 40 and predict all three lines before you run it.
                """),
            new WorkedExample(
                "Flip it with !",
                """
                bool isNight = false;
                Console.WriteLine("Night: " + isNight);

                isNight = !isNight;
                Console.WriteLine("Night: " + isNight);

                isNight = !isNight;
                Console.WriteLine("Night: " + isNight);
                """,
                """
                A day-and-night switch, flipped twice.

                - `!isNight` means "not isNight". When isNight is false, `!isNight` is true, and the assignment stores that.
                - The second flip turns it back.

                It prints `Night: False`, `Night: True` and `Night: False`. A line like `isNight = !isNight;` is called a **toggle**, and you'll use it for anything that switches on and off: torches, doors, sound.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                bool hasMap = true;
                Console.WriteLine(hasMap);
                """,
                "What does this print?",
                ["True", "true", "1", "hasMap"],
                0,
                "A bool's text form starts with a capital letter, even though the keyword doesn't."),
            new PredictQuestion(
                """
                int gold = 30;
                int price = 45;
                bool tooExpensive = price > gold;
                Console.WriteLine(tooExpensive);
                """,
                "What does this print?",
                ["True", "False", "15", "An error, because a comparison can't be stored"],
                0,
                "45 > 30 is true, and the answer is stored in tooExpensive like any other value."),
            new PredictQuestion(
                """
                bool hasKey = 1;
                Console.WriteLine(hasKey);
                """,
                "What happens?",
                ["Error CS0029: an int can't be converted to a bool", "It prints True", "It prints 1", "It prints False"],
                0,
                "In C#, numbers and truth values are different types. Write true or false."),
            new PredictQuestion(
                """
                int health = 10;
                bool isAlive = health > 0;
                health = health - 25;
                Console.WriteLine(isAlive);
                """,
                "What does this print?",
                ["True", "False", "-15", "An error"],
                0,
                "isAlive was worked out when health was 10. Changing health afterwards doesn't update it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first bool",
                Prompt = "Declare `bool isAlive = true;`, then print it. Notice how it's printed.",
                StarterCode = "// Declare isAlive, then print it.\n",
                ExpectedOutput = "True",
                MustContain = ["bool isAlive = true;", "WriteLine(isAlive)"],
                MustNotContain = ["\"True\""],
                Hint = "Two lines: the declaration, then Console.WriteLine(isAlive);",
                Solution = """
                    bool isAlive = true;
                    Console.WriteLine(isAlive);
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Lower case only",
                Prompt = "The compiler says **CS0103: The name 'True' does not exist in the current context**. Fix the value so the program prints `Has the key: True`.",
                StarterCode = """
                    bool hasKey = True;
                    Console.WriteLine("Has the key: " + hasKey);
                    """,
                ExpectedOutput = "Has the key: True",
                MustContain = ["bool hasKey = true;"],
                Hint = "C# keywords are all lower case. True with a capital T is only how a bool looks when it's printed.",
                Solution = """
                    bool hasKey = true;
                    Console.WriteLine("Has the key: " + hasKey);
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Not a number",
                Prompt = "The compiler says **CS0029: Cannot implicitly convert type 'int' to 'bool'**. The hero isn't poisoned. Replace the 0 with the right bool value so it prints `Poisoned: False`.",
                StarterCode = """
                    bool isPoisoned = 0;
                    Console.WriteLine("Poisoned: " + isPoisoned);
                    """,
                ExpectedOutput = "Poisoned: False",
                MustContain = ["bool isPoisoned = false;"],
                Hint = "In C#, 0 is a number, not false. Use the keyword.",
                Solution = """
                    bool isPoisoned = false;
                    Console.WriteLine("Poisoned: " + isPoisoned);
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Store the answer",
                Prompt = "A troll swings for 30 damage, and the hero has 25 health. Declare `bool survives = health > damage;`, then print `Survives: ` followed by it.",
                StarterCode = """
                    int health = 25;
                    int damage = 30;
                    // Store whether health is greater than damage in survives, then print it.
                    """,
                ExpectedOutput = "Survives: False",
                MustContain = ["health > damage"],
                MustNotContain = ["false", "False"],
                Hint = "C# works out health > damage, which gives a bool, and stores it. Then join \"Survives: \" and survives with +.",
                Solution = """
                    int health = 25;
                    int damage = 30;
                    bool survives = health > damage;
                    Console.WriteLine("Survives: " + survives);
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Flip the torch",
                Prompt = "Flip `torchLit` with `torchLit = !torchLit;`, then print `Torch lit: ` and its new value, so the program prints two lines.",
                StarterCode = """
                    bool torchLit = false;
                    Console.WriteLine("Torch lit: " + torchLit);
                    // Flip torchLit with ! and print it again.
                    """,
                ExpectedOutput = "Torch lit: False\nTorch lit: True",
                MustContain = ["torchLit = !torchLit;"],
                MustNotContain = ["torchLit = true"],
                Hint = "! turns false into true. After flipping, print the same message again.",
                Solution = """
                    bool torchLit = false;
                    Console.WriteLine("Torch lit: " + torchLit);
                    torchLit = !torchLit;
                    Console.WriteLine("Torch lit: " + torchLit);
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Three questions",
                Prompt = "Store three answers in bools, using `>`, `<` and `==`: `isVeteran` (level is greater than 10), `isShortOfGold` (gold is less than potionPrice) and `isLevelEight` (level equals 8). Print them as `Veteran: False`, `Short of gold: True` and `Level eight: True`, without typing true or false anywhere.",
                StarterCode = """
                    int level = 8;
                    int gold = 40;
                    int potionPrice = 50;
                    // Store and print the three answers.
                    """,
                ExpectedOutput = "Veteran: False\nShort of gold: True\nLevel eight: True",
                MustContain = ["level > 10", "gold < potionPrice", "level == 8"],
                MustNotContain = ["true", "false", "True", "False"],
                Hint = "Each bool gets a comparison: bool isVeteran = level > 10; and so on. Asking \"equals\" takes two equals signs.",
                Solution = """
                    int level = 8;
                    int gold = 40;
                    int potionPrice = 50;

                    bool isVeteran = level > 10;
                    bool isShortOfGold = gold < potionPrice;
                    bool isLevelEight = level == 8;

                    Console.WriteLine("Veteran: " + isVeteran);
                    Console.WriteLine("Short of gold: " + isShortOfGold);
                    Console.WriteLine("Level eight: " + isLevelEight);
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Compare, don't store",
                Prompt = "The compiler says **CS0029: Cannot implicitly convert type 'int' to 'bool'**. The second line was meant to ask whether health equals 0, but `=` stores instead of comparing. Fix it so the program prints `Defeated: True`.",
                StarterCode = """
                    int health = 0;
                    bool isDefeated = health = 0;
                    Console.WriteLine("Defeated: " + isDefeated);
                    """,
                ExpectedOutput = "Defeated: True",
                MustContain = ["health == 0"],
                Hint = "One equals sign stores. Two compare.",
                Solution = """
                    int health = 0;
                    bool isDefeated = health == 0;
                    Console.WriteLine("Defeated: " + isDefeated);
                    """,
            },
            new Exercise
            {
                Id = "1.3.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Still standing?",
                Prompt = "A wolf with 18 health takes three hits, and the last one should finish it. But the program prints `Wolf standing: True` three times. Make `isStanding` tell the truth after every hit, so it prints `True`, `True`, then `False`, without typing true or false anywhere.",
                StarterCode = """
                    int wolfHealth = 18;
                    bool isStanding = wolfHealth > 0;

                    wolfHealth = wolfHealth - 7;
                    Console.WriteLine("Wolf standing: " + isStanding);

                    wolfHealth = wolfHealth - 6;
                    Console.WriteLine("Wolf standing: " + isStanding);

                    wolfHealth = wolfHealth - 9;
                    Console.WriteLine("Wolf standing: " + isStanding);
                    """,
                ExpectedOutput = "Wolf standing: True\nWolf standing: True\nWolf standing: False",
                MustContain = ["wolfHealth > 0"],
                MustNotContain = ["true", "false", "True", "False"],
                Hint = "A bool stores an answer, not a question. Each time wolfHealth changes, the old answer may be out of date, so ask the question again before printing.",
                Solution = """
                    int wolfHealth = 18;
                    bool isStanding = wolfHealth > 0;

                    wolfHealth = wolfHealth - 7;
                    isStanding = wolfHealth > 0;
                    Console.WriteLine("Wolf standing: " + isStanding);

                    wolfHealth = wolfHealth - 6;
                    isStanding = wolfHealth > 0;
                    Console.WriteLine("Wolf standing: " + isStanding);

                    wolfHealth = wolfHealth - 9;
                    isStanding = wolfHealth > 0;
                    Console.WriteLine("Wolf standing: " + isStanding);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.6.d1",
                Prompt = "Should print `Cursed: False`. The compiler says **CS0029: Cannot implicitly convert type 'string' to 'bool'**.",
                BrokenCode = """
                    bool isCursed = "false";
                    Console.WriteLine("Cursed: " + isCursed);
                    """,
                ExpectedOutput = "Cursed: False",
                Hint = "\"false\" in quotes is text. The bool value has no quotes.",
                Solution = """
                    bool isCursed = false;
                    Console.WriteLine("Cursed: " + isCursed);
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.6.d2",
                Prompt = "Should print `Can swim: True`. The compiler says **CS0246: The type or namespace name 'Bool' could not be found (are you missing a using directive or an assembly reference?)**.",
                BrokenCode = """
                    Bool canSwim = true;
                    Console.WriteLine("Can swim: " + canSwim);
                    """,
                ExpectedOutput = "Can swim: True",
                Hint = "The type's keyword is all lower case, like int and string.",
                Solution = """
                    bool canSwim = true;
                    Console.WriteLine("Can swim: " + canSwim);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which values can a bool hold?",
                null,
                ["Only true and false", "Any whole number", "true, false and maybe", "0 and 1"],
                0,
                "Exactly two values. C# doesn't treat 0 and 1 as bools."),
            new QuizQuestion(
                "What does `Console.WriteLine(false);` print?",
                null,
                ["False", "false", "0", "no"],
                0,
                "A bool's text form is capitalised: True or False."),
            new QuizQuestion(
                "Why does `bool isAlive = 1;` fail?",
                null,
                ["C# doesn't treat numbers as bools, so it's CS0029", "1 must be written as one", "A bool can be declared but never given a value", "isAlive is a keyword"],
                0,
                "An int is never a bool. Write true or false, or a comparison like health > 0."),
            new QuizQuestion(
                "What does `bool isLow = health < 20;` store when health is 35?",
                null,
                ["false", "true", "15", "The text health < 20"],
                0,
                "35 isn't less than 20, so the comparison's answer is false."),
            new QuizQuestion(
                "Which is the best name for a bool?",
                null,
                ["hasKey", "key", "keyNumber", "k"],
                0,
                "Starting with is, has or can turns the name into a yes-or-no question, so true and false read naturally."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.6.c1", "What is a bool?", "A type with just two values, true and false, written in lower case. It answers a yes-or-no question."),
            new RecapCard("1.3.6.c2", "How does a bool print?", "As True or False, with a capital letter, even though the keywords are true and false."),
            new RecapCard("1.3.6.c3", "Where do bools usually come from?", "Comparisons. health > 0 works out to true or false, and you can store the answer: bool isAlive = health > 0;"),
            new RecapCard("1.3.6.c4", "Does a bool update when the values it came from change?", "No. It stores the answer from the moment it was worked out. Work it out again when you need a fresh one."),
            new RecapCard("1.3.6.c5", "What does ! do?", "It flips a bool: !true is false. isNight = !isNight; toggles it."),
        ],
    };

    private static LessonContent CharactersAndUnicode() => new()
    {
        LessonId = "1.3.7",
        Concept = """
            A **char** holds a single character: one letter, digit, symbol or space. You write a char in single quotes: `'A'`, `'7'`, `'?'`, `' '`.

            ```
            char grade = 'S';
            char exitDirection = 'N';
            ```

            Think of the tiles in a word game. Each tile holds one letter. A string, which lesson 1.3.8 covers, is a row of tiles; a char is one tile.

            **Single quotes for a char, double quotes for a string.** `'A'` is a char. `"A"` is a string that happens to hold one character. They're different types, so `char grade = "A";` is **CS0029: Cannot implicitly convert type 'string' to 'char'**.

            **Exactly one character.** `'AB'` is **CS1012: Too many characters in character literal**, and `''` is **CS1011: Empty character literal**. If you need more than one character, you need a string.

            **Escape sequences.** A few characters can't be typed between the quotes as they are, so they're written with a backslash in front:

            - `'\''` is a single quote.
            - `'\\'` is a backslash.
            - `'\n'` is a new line.
            - `'\t'` is a tab.

            Each one is still a single char. Lesson 1.6.6 covers escape sequences in full.

            **Every character is a number.** Computers only store numbers, so every character has a code. **Unicode** is the worldwide standard that gives every character in every writing system its own number, called a **code point**, written like U+0041. Its first 128 codes match the older **ASCII** standard: `'A'` is 65, `'a'` is 97, `'0'` is 48 and a space is 32.

            - A char turns into an int by itself: `int code = 'A';` stores 65.
            - You can write any character by its code, with `\u` and four hex digits (lesson 1.3.10 explains hex): `'\u00E9'` is é.
            - The digit `'7'` is a character, not the number 7. Its code is 55.

            **The + trap.** `'A' + 'B'` isn't "AB". C# has no way to add two chars, so it turns both into ints and adds those: 65 + 66 is 131. To join characters into text, start with a string: `"" + 'A' + 'B'` is "AB", and `"Grade: " + grade` is "Grade: S".

            **A char has 16 bits.** That gives it 65,536 possible values, from U+0000 to U+FFFF, which covers almost every character in everyday use: Latin, Greek, Cyrillic, Arabic, Chinese and many more. But Unicode has room for over a million code points. Characters above U+FFFF, including most emoji, take two chars, so they can't fit in one char literal. Lesson 1.12.11 explains how text is encoded.

            **Common errors:**

            - **CS0029**: double quotes around a char.
            - **CS1012** and **CS1011**: too many characters between single quotes, or none.
            - No error at all for `'A' + 'B'`. That's what makes it a trap.
            """,
        UnderTheHood = """
            The keyword `char` is an alias for `System.Char`. A char is an unsigned 16-bit number taking 2 bytes (`sizeof(char)` is 2), so `char.MinValue` has code 0 and `char.MaxValue` has code 65,535.

            What a char really holds is a **UTF-16 code unit**. UTF-16 is how .NET keeps text in memory: every code point up to U+FFFF is one 16-bit unit, and every code point above that is split into two units called a **surrogate pair**. The first unit comes from the range U+D800 to U+DBFF and the second from U+DC00 to U+DFFF. Those ranges are set aside for exactly this job, so no real character uses them on its own. That's why an emoji can't fit in one char, and why it counts as 2 in a string's length. When you need a whole code point in one value, .NET has `System.Text.Rune`.

            In the compiled IL, a char literal is just its number. `char grade = 'S';` loads the constant 83 and stores it. Nothing in those bits says "this is a letter". The type is what tells C# how to treat it: `Console.WriteLine` has one version for chars, which writes the character, and another for ints, which writes digits.

            `'A' + 'B'` becomes an int for the same reason `byte + byte` does (lesson 1.3.3): C# only defines `+` for int and the wider number types, and the IL evaluation stack works in 32-bit values anyway. A char converts to int and the wider number types without a cast, because every char code fits in them. Going the other way needs a cast (lesson 1.5.2), because most ints aren't valid char codes.

            Whether a character shows up properly is a separate question: that's down to the font. A character the font doesn't have usually appears as an empty box, even though the program holds exactly the right code.
            """,
        Examples =
        [
            new WorkedExample(
                "Characters and their codes",
                """
                char rank = 'A';
                char digit = '7';
                char space = ' ';

                int rankCode = rank;
                int digitCode = digit;
                int spaceCode = space;

                Console.WriteLine(rank + " is " + rankCode);
                Console.WriteLine(digit + " is " + digitCode);
                Console.WriteLine("[" + space + "] is " + spaceCode);
                """,
                """
                Every char has a number behind it.

                - `int rankCode = rank;` copies the char into an int, which gives its code. No conversion code is needed, because every char fits in an int.
                - In `rank + " is " + rankCode`, the string in the middle means `+` joins text, so the char appears as a letter and the int as digits.

                It prints `A is 65`, `7 is 55` and `[ ] is 32`. The brackets just make the space visible. Notice that the character `'7'` has the code 55, not 7. Try `'a'` and `'Z'` too.
                """),
            new WorkedExample(
                "The + trap",
                """
                char first = 'O';
                char second = 'K';

                Console.WriteLine(first + second);
                Console.WriteLine("" + first + second);
                Console.WriteLine("Signal: " + first + second);
                """,
                """
                Three lines that look alike but do different things.

                1. `first + second` adds two chars. There's no + for chars, so they become ints: 79 + 75. It prints `154`.
                2. `"" + first` starts with a string, so `+` joins: `"O"`, then `"OK"`. It prints `OK`.
                3. Starting with `"Signal: "` works the same way. It prints `Signal: OK`.

                The rule: once the left-hand side is a string, `+` joins. Before that, chars are numbers.
                """),
            new WorkedExample(
                "Writing characters by their codes",
                """
                char aCircumflex = '\u00E2';
                char sigma = '\u03A3';
                char quote = '\'';
                char backslash = '\\';

                Console.WriteLine("The town of Mirev" + aCircumflex + "l");
                Console.WriteLine("Rune of binding: " + sigma);
                Console.WriteLine("Quote: " + quote);
                Console.WriteLine("Backslash: " + backslash);
                """,
                """
                Four characters you might not be able to type directly.

                - `'\u00E2'` is code point U+00E2, â. The town's name prints as `The town of Mirevâl`.
                - `'\u03A3'` is U+03A3, the Greek capital letter sigma, so it prints `Rune of binding: Σ`.
                - `'\''` is a single quote. Without the backslash, the quote would end the literal.
                - `'\\'` is one backslash. The first backslash says "the next character is special".

                Each of these is exactly one char. Look up the code point of a letter from another alphabet and print it the same way.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine('A' + 'B');
                """,
                "What does this print?",
                ["131", "AB", "A B", "An error, because chars can't be added"],
                0,
                "Two chars added together become their codes added together: 65 + 66 is 131."),
            new PredictQuestion(
                """
                char letter = 'C';
                int code = letter;
                Console.WriteLine(code);
                """,
                "What does this print?",
                ["67", "C", "3", "An error, because a char can't go into an int"],
                0,
                "A char converts to an int by itself, and the int holds its code. 'A' is 65, so 'C' is 67."),
            new PredictQuestion(
                """
                char grade = "B";
                Console.WriteLine(grade);
                """,
                "What happens?",
                ["Error CS0029: a string can't be converted to a char", "It prints B", "It prints 66", "It prints \"B\""],
                0,
                "Double quotes make a string, even with one character inside. A char needs single quotes: 'B'."),
            new PredictQuestion(
                """
                Console.WriteLine("Rank " + 'S');
                """,
                "What does this print?",
                ["Rank S", "Rank 83", "83", "An error"],
                0,
                "The left-hand side is a string, so + joins the char on as text."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.7.e1",
                Tier = ExerciseTier.Core,
                Title = "One character",
                Prompt = "Declare `char rank = 'S';`, then print `Rank: S` by joining `\"Rank: \"` and `rank` with `+`.",
                StarterCode = "// Declare rank, then print \"Rank: \" followed by it.\n",
                ExpectedOutput = "Rank: S",
                MustContain = ["char rank = 'S';", "+ rank"],
                MustNotContain = ["Rank: S"],
                Hint = "Console.WriteLine(\"Rank: \" + rank); The space after the colon goes inside the quotes.",
                Solution = """
                    char rank = 'S';
                    Console.WriteLine("Rank: " + rank);
                    """,
            },
            new Exercise
            {
                Id = "1.3.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Single quotes",
                Prompt = "The compiler says **CS0029: Cannot implicitly convert type 'string' to 'char'**. Fix the literal so it's a char, and the program prints `Grade: A`.",
                StarterCode = """
                    char grade = "A";
                    Console.WriteLine("Grade: " + grade);
                    """,
                ExpectedOutput = "Grade: A",
                MustContain = ["char grade = 'A';"],
                Hint = "Double quotes make a string. A char goes in single quotes.",
                Solution = """
                    char grade = 'A';
                    Console.WriteLine("Grade: " + grade);
                    """,
            },
            new Exercise
            {
                Id = "1.3.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Behind the letter",
                Prompt = "Store the code of `letter` in an int with `int code = letter;`, then print `K is 75` by joining `letter`, `\" is \"` and `code`.",
                StarterCode = """
                    char letter = 'K';
                    // Store letter's code in an int called code, then print letter, " is " and code.
                    """,
                ExpectedOutput = "K is 75",
                MustContain = ["int code = letter;"],
                MustNotContain = ["75"],
                Hint = "Console.WriteLine(letter + \" is \" + code); The string in the middle makes + join text.",
                Solution = """
                    char letter = 'K';
                    int code = letter;
                    Console.WriteLine(letter + " is " + code);
                    """,
            },
            new Exercise
            {
                Id = "1.3.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Too many characters",
                Prompt = "The compiler says **CS1012: Too many characters in character literal**. `heroInitial` should hold only the first letter of Brannoc. Fix it so the program prints `Initial: B`.",
                StarterCode = """
                    char heroInitial = 'Br';
                    Console.WriteLine("Initial: " + heroInitial);
                    """,
                ExpectedOutput = "Initial: B",
                MustContain = ["char heroInitial = 'B';"],
                Hint = "A char holds exactly one character.",
                Solution = """
                    char heroInitial = 'B';
                    Console.WriteLine("Initial: " + heroInitial);
                    """,
            },
            new Exercise
            {
                Id = "1.3.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Join, don't add",
                Prompt = "This should print `HP`, but it prints `152`. Keep both chars, and make `+` join them instead of adding their codes.",
                StarterCode = """
                    char first = 'H';
                    char second = 'P';
                    Console.WriteLine(first + second);
                    """,
                ExpectedOutput = "HP",
                MustContain = ["first", "second"],
                MustNotContain = ["\"HP\"", "'H' +", "+ 'P'"],
                Hint = "+ joins as soon as its left-hand side is a string. What's the shortest string you could start with?",
                Solution = """
                    char first = 'H';
                    char second = 'P';
                    Console.WriteLine("" + first + second);
                    """,
            },
            new Exercise
            {
                Id = "1.3.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Escape the quote",
                Prompt = "The compiler can't make sense of `'''`. Declare `apostrophe` with an escape sequence instead, so the program prints `Hero's sword`.",
                StarterCode = """
                    char apostrophe = ''';
                    Console.WriteLine("Hero" + apostrophe + "s sword");
                    """,
                ExpectedOutput = "Hero's sword",
                MustContain = ["'\\''"],
                MustNotContain = ["Hero's"],
                Hint = "A backslash before the quote says \"this quote is the character, not the end of the literal\".",
                Solution = """
                    char apostrophe = '\'';
                    Console.WriteLine("Hero" + apostrophe + "s sword");
                    """,
            },
            new Exercise
            {
                Id = "1.3.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A letter by its code",
                Prompt = "The town of Mirevâl has a letter that's hard to type on some keyboards: â, code point U+00E2. Declare a char holding `'\\u00E2'`, then print the town's name by joining `\"Mirev\"`, the char and `\"l\"`.",
                StarterCode = """
                    // Declare a char holding '\u00E2', then print "Mirev", the char and "l".
                    """,
                ExpectedOutput = "Mirevâl",
                MustContain = ["'\\u00E2'"],
                MustNotContain = ["â"],
                Hint = "char aCircumflex = '\\u00E2'; Then join the three parts with +, starting with the string.",
                Solution = """
                    char aCircumflex = '\u00E2';
                    Console.WriteLine("Mirev" + aCircumflex + "l");
                    """,
            },
            new Exercise
            {
                Id = "1.3.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The rune key",
                Prompt = "A rune door opens for a word and a number. Using the three chars `'O'`, `'R'` and `'C'`, print the word they spell, `ORC`, then `Key: 228`: the sum of their character codes. Use `+` for both, and don't type any numbers.",
                StarterCode = """
                    char first = 'O';
                    char second = 'R';
                    char third = 'C';
                    // Print the word they spell, then "Key: " and the sum of their codes.
                    """,
                ExpectedOutput = "ORC\nKey: 228",
                MustContain = ["'O'", "'R'", "'C'"],
                MustNotContain = ["\"ORC\"", "228", "79", "82", "67"],
                Hint = "For the word, start with a string so + joins. For the key, add the chars on their own first and store the sum in an int; once a string is involved, + joins instead of adding.",
                Solution = """
                    char first = 'O';
                    char second = 'R';
                    char third = 'C';

                    Console.WriteLine("" + first + second + third);

                    int key = first + second + third;
                    Console.WriteLine("Key: " + key);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.7.d1",
                Prompt = "Should print `Grade: A+`. The compiler says **CS1012: Too many characters in character literal**. A grade with a plus sign is two characters.",
                BrokenCode = """
                    char grade = 'A+';
                    Console.WriteLine("Grade: " + grade);
                    """,
                ExpectedOutput = "Grade: A+",
                Hint = "More than one character needs a string, with double quotes.",
                Solution = """
                    string grade = "A+";
                    Console.WriteLine("Grade: " + grade);
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.7.d2",
                Prompt = "Should print `Exits: N E`, but it prints `179`.",
                BrokenCode = """
                    char north = 'N';
                    char east = 'E';
                    char space = ' ';
                    Console.WriteLine(north + space + east);
                    """,
                ExpectedOutput = "Exits: N E",
                Hint = "Three chars added together are three numbers added together. Start the line with the text \"Exits: \" so every + joins.",
                Solution = """
                    char north = 'N';
                    char east = 'E';
                    char space = ' ';
                    Console.WriteLine("Exits: " + north + space + east);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which of these is a char?",
                null,
                ["'A'", "\"A\"", "A", "'AB'"],
                0,
                "Single quotes around exactly one character. \"A\" is a string, A on its own is a name, and 'AB' is CS1012."),
            new QuizQuestion(
                "What does `'A' + 'B'` give you?",
                null,
                ["The int 131", "The string \"AB\"", "The char 'C'", "Error CS0019"],
                0,
                "C# has no + for chars, so both become ints: 65 + 66."),
            new QuizQuestion(
                "Is the char `'7'` the same as the number 7?",
                null,
                ["No: it's a character, and its code is 55", "Yes, always", "Only inside strings", "Yes, but only when it's printed"],
                0,
                "Digits are characters like any other. '0' is 48, so '7' is 55."),
            new QuizQuestion(
                "How many bits does a char have?",
                null,
                ["16", "8", "32", "It depends on the character"],
                0,
                "A char is one UTF-16 code unit: 16 bits, codes 0 to 65,535."),
            new QuizQuestion(
                "Why can't most emoji be stored in one char?",
                null,
                ["Their code points are above U+FFFF, so UTF-16 needs two chars for each", "A char only holds ASCII", "Emoji aren't part of Unicode", "A char only holds letters and digits"],
                0,
                "A char's 16 bits reach U+FFFF. Code points above that are stored as a surrogate pair."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.7.c1", "char vs string literals", "A char is one character in single quotes: 'A'. A string is text in double quotes: \"A\" or \"Aria\"."),
            new RecapCard("1.3.7.c2", "What number is 'A'?", "65. Every char has a Unicode code: 'a' is 97, '0' is 48 and a space is 32. int code = 'A'; stores it."),
            new RecapCard("1.3.7.c3", "Why does 'A' + 'B' give 131?", "+ on two chars adds their codes as ints. Start with a string to join them: \"\" + 'A' + 'B' is \"AB\"."),
            new RecapCard("1.3.7.c4", "How big is a char?", "16 bits: one UTF-16 code unit, 0 to 65,535. Characters above U+FFFF, like most emoji, need two chars."),
        ],
    };

    private static LessonContent StringBasics() => new()
    {
        LessonId = "1.3.8",
        Concept = """
            A **string** is text: a sequence of chars in order. You write one in double quotes:

            ```
            string heroName = "Aria";
            string greeting = "You enter the Gilded Flagon.";
            string nothing = "";
            ```

            Think of beads on a thread, each bead a character. The order matters, you can count the beads, and you can point at any one of them.

            **Joining strings.** `+` joins two strings into a new one. This is called **concatenation**. Nothing goes between them unless you put it there, so spaces are up to you: `"Sir" + "Bram"` is "SirBram", and `"Sir" + " " + "Bram"` is "Sir Bram".

            **Strings and other values.** If either side of `+` is a string, the other side is turned into text first. `"Gold: " + 50` is "Gold: 50", and `"Alive: " + true` is "Alive: True".

            **Left to right.** A chain of `+` is worked out from the left, one step at a time:

            - `"Gold: " + 20 + 30` is "Gold: 2030". The first `+` makes the text "Gold: 20", so the second joins "30" onto it.
            - `20 + 30 + " gold"` is "50 gold". The numbers are added before any text appears.
            - `"Gold: " + (20 + 30)` is "Gold: 50". Brackets go first, as in maths. Lesson 1.4.3 covers the order of operators.

            **Length.** `heroName.Length` is the number of chars: 4 for "Aria". Spaces and punctuation count. The **empty string**, `""`, has length 0, and `string.Empty` means the same thing.

            **One character at a time.** Square brackets after a string pick out one char by its position, called its **index**. Indexes start at 0, so for "Aria", `heroName[0]` is `'A'` and `heroName[3]` is `'a'`. The last char is always at `Length - 1`. An index past the end compiles, but crashes when it runs with an **IndexOutOfRangeException**. Arrays (unit 1.11) work the same way.

            **Strings can't be changed in place.** `heroName[0] = 'E';` is **CS0200: Property or indexer 'string.this[int]' cannot be assigned to -- it is read only**. To change the text, make a new string and store that: `heroName = "Eria";`. Lesson 1.12.1 explains why strings are built like this.

            **Handy methods.** A string comes with methods that make new strings from it. `ToUpper()` and `ToLower()` change the case: `"Fireball".ToUpper()` is "FIREBALL". Unit 1.12 has many more.

            **Quotes and new lines inside.** A double quote would end the string, so write `\"` for one inside it: `"She said \"run\""`. And `\n` starts a new line. Lessons 1.6.6 and 1.6.7 cover both properly.

            **Common errors:**

            - **CS1010: Newline in constant**: a string that's missing its closing quote.
            - **CS1012**: text in single quotes, which are only for one char.
            - **CS0029**: a number where a string should be, such as `string level = 5;`.
            - **CS0200**: assigning to one character of a string.

            Building text with `+` works, but lesson 1.6.3 shows a neater way, string interpolation, which most modern C# uses.
            """,
        UnderTheHood = """
            `string` is an alias for `System.String`. Unlike the types so far, a string isn't stored in the variable itself. The text lives in an object on the **heap**, an area of memory for things whose size isn't fixed in advance, and the variable holds a **reference** to it: where to find it. Unit 2.1 explains references properly. For now, the important part is that a string object never changes after it's made, so it's safe for many variables to refer to the same one.

            Inside the object, .NET keeps the length followed by the chars, in UTF-16 (lesson 1.3.7). Because the length is stored, reading `Length` is instant: nothing gets counted. And because every char takes the same 2 bytes, `name[5]` can jump straight to the right place.

            That's also why `Length` counts chars, not the symbols you see. An emoji is two chars, a surrogate pair, so `"😀".Length` is 2.

            Concatenation always makes a new string. The compiler gathers a whole chain like `"Hero: " + name + ", level " + level` into one call to `string.Concat`, which works out the total length, makes one new string of exactly that size and copies each part in. Values that aren't strings are turned into text first, with their `ToString` method. When every part is a constant, like `"Ember" + "fall"`, the compiler joins them itself, and the program just contains "Emberfall".

            Identical string literals in one program share a single object. This is called **interning**, and it's safe because strings never change.

            The exception for a bad index says "Index was outside the bounds of the array.", even for a string. .NET checks indexes against the length, which is how it stops a program from reading memory that doesn't belong to the string.
            """,
        Examples =
        [
            new WorkedExample(
                "Building a greeting",
                """
                string heroName = "Aria";
                string title = "the Bold";

                string fullName = heroName + " " + title;
                Console.WriteLine(fullName);
                Console.WriteLine("Welcome, " + fullName + "!");
                Console.WriteLine("Letters in the name: " + heroName.Length);
                """,
                """
                - `heroName + " " + title` joins three strings: the name, a space and the title. Without the `" "`, you'd get `Ariathe Bold`.
                - The second line joins more text around `fullName`.
                - `heroName.Length` is the int 4. Joined onto text, it becomes "4".

                It prints `Aria the Bold`, `Welcome, Aria the Bold!` and `Letters in the name: 4`. Change the title and run it again: `fullName` changes with it, because it's built from the parts.
                """),
            new WorkedExample(
                "Left to right",
                """
                int potions = 2;
                int elixirs = 3;

                Console.WriteLine("Flasks: " + potions + elixirs);
                Console.WriteLine("Flasks: " + (potions + elixirs));
                Console.WriteLine(potions + elixirs + " flasks");
                """,
                """
                The same two numbers, three different results.

                1. `"Flasks: " + potions` is already text, "Flasks: 2", so `+ elixirs` joins a "3" on. It prints `Flasks: 23`.
                2. The brackets make the addition happen first: 2 + 3 is 5. It prints `Flasks: 5`.
                3. Here the two ints come first, so they're added, and only then is text joined. It prints `5 flasks`.

                When a line mixes numbers and text, bracket the maths. It costs nothing and removes all doubt.
                """),
            new WorkedExample(
                "Characters by position",
                """
                string spell = "Fireball";

                char first = spell[0];
                char last = spell[spell.Length - 1];

                Console.WriteLine("Length: " + spell.Length);
                Console.WriteLine("First letter: " + first);
                Console.WriteLine("Last letter: " + last);
                Console.WriteLine(spell.ToUpper());
                """,
                """
                - "Fireball" has 8 chars, at indexes 0 to 7.
                - `spell[0]` is the first char, `'F'`.
                - `spell.Length - 1` is 7, so `spell[7]` is the last char, `'l'`. This works for a string of any length.
                - `ToUpper()` makes a new, upper-case string. `spell` itself is unchanged.

                It prints `Length: 8`, `First letter: F`, `Last letter: l` and `FIREBALL`. Try `spell[8]` and read the exception: there is no ninth char.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Level " + 1 + 2);
                """,
                "What does this print?",
                ["Level 12", "Level 3", "Level 1 2", "An error"],
                0,
                "+ works left to right. \"Level \" + 1 is the text \"Level 1\", and joining 2 onto that gives \"Level 12\"."),
            new PredictQuestion(
                """
                string name = "Brannoc";
                Console.WriteLine(name.Length);
                """,
                "What does this print?",
                ["7", "6", "8", "Brannoc"],
                0,
                "B, r, a, n, n, o, c: seven chars."),
            new PredictQuestion(
                """
                string monster = "Orc";
                Console.WriteLine(monster[1]);
                """,
                "What does this print?",
                ["r", "O", "c", "An error"],
                0,
                "Indexes start at 0, so [0] is O and [1] is r."),
            new PredictQuestion(
                """
                string race = "Elf";
                Console.WriteLine(race[3]);
                """,
                "What happens?",
                ["It crashes with an IndexOutOfRangeException", "It prints f", "It prints nothing", "Error CS0200"],
                0,
                "\"Elf\" has indexes 0, 1 and 2. Index 3 is past the end, which compiles but crashes when it runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Name the hero",
                Prompt = "Declare `string heroName = \"Ysolde\";`, then print `Hero: Ysolde` by joining `\"Hero: \"` and `heroName` with `+`.",
                StarterCode = "// Declare heroName, then print \"Hero: \" followed by it.\n",
                ExpectedOutput = "Hero: Ysolde",
                MustContain = ["string heroName = \"Ysolde\";", "+ heroName"],
                MustNotContain = ["Hero: Ysolde"],
                Hint = "Console.WriteLine(\"Hero: \" + heroName);",
                Solution = """
                    string heroName = "Ysolde";
                    Console.WriteLine("Hero: " + heroName);
                    """,
            },
            new Exercise
            {
                Id = "1.3.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Mind the space",
                Prompt = "This prints `TamsinVey`. Join a space between the two names so it prints `Tamsin Vey`.",
                StarterCode = """
                    string firstName = "Tamsin";
                    string lastName = "Vey";
                    Console.WriteLine(firstName + lastName);
                    """,
                ExpectedOutput = "Tamsin Vey",
                MustContain = ["firstName + \" \" + lastName"],
                Hint = "+ adds nothing between the parts. A space is a string too: \" \".",
                Solution = """
                    string firstName = "Tamsin";
                    string lastName = "Vey";
                    Console.WriteLine(firstName + " " + lastName);
                    """,
            },
            new Exercise
            {
                Id = "1.3.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the letters",
                Prompt = "Print `Thunderclap has 11 letters`, using `spell` and `spell.Length` rather than typing the name or the number.",
                StarterCode = """
                    string spell = "Thunderclap";
                    // Print the spell, " has ", its length and " letters".
                    """,
                ExpectedOutput = "Thunderclap has 11 letters",
                MustContain = ["spell.Length"],
                MustNotContain = ["11", "Thunderclap has"],
                Hint = "Join four parts: spell, \" has \", spell.Length and \" letters\".",
                Solution = """
                    string spell = "Thunderclap";
                    Console.WriteLine(spell + " has " + spell.Length + " letters");
                    """,
            },
            new Exercise
            {
                Id = "1.3.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Close the string",
                Prompt = "The compiler says **CS1010: Newline in constant**. The string runs off the end of the line. Fix it so the program prints `Welcome to the Gilded Flagon`.",
                StarterCode = """
                    string greeting = "Welcome to the Gilded Flagon;
                    Console.WriteLine(greeting);
                    """,
                ExpectedOutput = "Welcome to the Gilded Flagon",
                MustContain = ["\"Welcome to the Gilded Flagon\";"],
                Hint = "Every string needs a closing double quote before the semicolon.",
                Solution = """
                    string greeting = "Welcome to the Gilded Flagon";
                    Console.WriteLine(greeting);
                    """,
            },
            new Exercise
            {
                Id = "1.3.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "First and last",
                Prompt = "Print `First: B` and `Last: k` for the monster below, using `[0]` for the first letter and `Length - 1` for the last.",
                StarterCode = """
                    string monster = "Basilisk";
                    // Print the first and last letters.
                    """,
                ExpectedOutput = "First: B\nLast: k",
                MustContain = ["monster[0]", "monster.Length - 1"],
                MustNotContain = ["'B'", "'k'", "First: B", "Last: k", "[7]"],
                Hint = "The last index is always one less than the length, because indexes start at 0.",
                Solution = """
                    string monster = "Basilisk";
                    Console.WriteLine("First: " + monster[0]);
                    Console.WriteLine("Last: " + monster[monster.Length - 1]);
                    """,
            },
            new Exercise
            {
                Id = "1.3.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Total, not text",
                Prompt = "This prints `Gold found: 1230`, because `+` joins the two numbers as text. Make it add them first, so it prints `Gold found: 42`.",
                StarterCode = """
                    int goldFromWolves = 12;
                    int goldFromChest = 30;
                    Console.WriteLine("Gold found: " + goldFromWolves + goldFromChest);
                    """,
                ExpectedOutput = "Gold found: 42",
                MustNotContain = ["42"],
                Hint = "Brackets around the sum make it happen before any text is joined. Or add the two into a variable first.",
                Solution = """
                    int goldFromWolves = 12;
                    int goldFromChest = 30;
                    Console.WriteLine("Gold found: " + (goldFromWolves + goldFromChest));
                    """,
            },
            new Exercise
            {
                Id = "1.3.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The battle cry",
                Prompt = "Print the battle cry as it is, then again in capitals with `ToUpper()` and an exclamation mark on the end: `For the dawn` and `FOR THE DAWN!`.",
                StarterCode = """
                    string cry = "For the dawn";
                    // Print cry, then cry in capitals followed by "!".
                    """,
                ExpectedOutput = "For the dawn\nFOR THE DAWN!",
                MustContain = ["ToUpper()"],
                MustNotContain = ["FOR THE DAWN"],
                Hint = "cry.ToUpper() makes a new string in capitals. Join \"!\" onto it with +.",
                Solution = """
                    string cry = "For the dawn";
                    Console.WriteLine(cry);
                    Console.WriteLine(cry.ToUpper() + "!");
                    """,
            },
            new Exercise
            {
                Id = "1.3.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A name tag",
                Prompt = "From the two names below, print three lines: the full name with a space between (`Ilsa Marrow`), the initials (`Initials: I.M.`) and the number of letters in both names together, not counting the space (`Letters: 10`). Don't type any of the answers.",
                StarterCode = """
                    string firstName = "Ilsa";
                    string lastName = "Marrow";
                    // Print the full name, the initials and the number of letters.
                    """,
                ExpectedOutput = "Ilsa Marrow\nInitials: I.M.\nLetters: 10",
                MustContain = ["[0]", ".Length"],
                MustNotContain = ["\"Ilsa Marrow\"", "I.M.", "10", "'I'", "'M'"],
                Hint = "Initials are firstName[0] and lastName[0], with \".\" joined after each. For the letters, add the two lengths, in brackets so they're added before being joined to the text.",
                Solution = """
                    string firstName = "Ilsa";
                    string lastName = "Marrow";

                    Console.WriteLine(firstName + " " + lastName);
                    Console.WriteLine("Initials: " + firstName[0] + "." + lastName[0] + ".");
                    Console.WriteLine("Letters: " + (firstName.Length + lastName.Length));
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.8.d1",
                Prompt = "Should print `Quest: The Drowned Bell`. The compiler says **CS1012: Too many characters in character literal**.",
                BrokenCode = """
                    string quest = 'The Drowned Bell';
                    Console.WriteLine("Quest: " + quest);
                    """,
                ExpectedOutput = "Quest: The Drowned Bell",
                Hint = "Single quotes are for one char. Text goes in double quotes.",
                Solution = """
                    string quest = "The Drowned Bell";
                    Console.WriteLine("Quest: " + quest);
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.8.d2",
                Prompt = "The hero renames their horse. Should print `Old name: Bram` and `New name: Gram`. The compiler says **CS0200: Property or indexer 'string.this[int]' cannot be assigned to -- it is read only**.",
                BrokenCode = """
                    string horseName = "Bram";
                    Console.WriteLine("Old name: " + horseName);
                    horseName[0] = 'G';
                    Console.WriteLine("New name: " + horseName);
                    """,
                ExpectedOutput = "Old name: Bram\nNew name: Gram",
                Hint = "You can't change one character of a string, but you can give the variable a whole new string.",
                Solution = """
                    string horseName = "Bram";
                    Console.WriteLine("Old name: " + horseName);
                    horseName = "Gram";
                    Console.WriteLine("New name: " + horseName);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `\"Gold: \" + 4 + 5` produce?",
                null,
                ["\"Gold: 45\"", "\"Gold: 9\"", "\"Gold: 4 5\"", "An error"],
                0,
                "Left to right: \"Gold: \" + 4 is text, so + 5 joins a 5 on. Bracket the maths to add first."),
            new QuizQuestion(
                "What is `\"Rune\".Length`?",
                null,
                ["4", "3", "5", "R"],
                0,
                "Length counts the chars: R, u, n, e."),
            new QuizQuestion(
                "If `name` is \"Ayla\", what is `name[0]`?",
                null,
                ["The char 'A'", "The string \"Ayla\"", "The char 'y'", "The number 0"],
                0,
                "Indexes start at 0, and indexing a string gives a char."),
            new QuizQuestion(
                "Why does `name[0] = 'B';` fail?",
                null,
                ["A string's characters are read-only (CS0200)", "Index 0 doesn't exist", "'B' should be \"B\"", "name must be declared with var"],
                0,
                "Strings never change. Assign a whole new string to the variable instead."),
            new QuizQuestion(
                "Which of these is the empty string?",
                null,
                ["\"\"", "\" \"", "''", "\"0\""],
                0,
                "\"\" has no chars at all. \" \" holds a space, '' is error CS1011, and \"0\" holds the digit 0."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.8.c1", "What is a string?", "Text: a sequence of chars in double quotes, like \"Aria\". Its Length is how many chars it holds."),
            new RecapCard("1.3.8.c2", "What does + do with a string?", "Joins (concatenates). If either side is a string, the other becomes text. It works left to right, so \"Gold: \" + 2 + 3 is \"Gold: 23\"."),
            new RecapCard("1.3.8.c3", "How do you get one character from a string?", "Index it from 0: name[0] is the first char and name[name.Length - 1] the last. Past the end crashes with an IndexOutOfRangeException."),
            new RecapCard("1.3.8.c4", "Can you change one character of a string?", "No. A string's characters are read-only (CS0200). Make a new string and assign it to the variable."),
        ],
    };

    private static LessonContent VarAndTypeInference() => new()
    {
        LessonId = "1.3.9",
        Concept = """
            So far, every declaration has started with a type: `int gold = 120;`. But look at the right-hand side. `120` is obviously an int, and the compiler can see that too. The keyword **`var`** tells it to work the type out for you:

            ```
            var gold = 120;          // int
            var walkSpeed = 1.4;     // double
            var price = 2.99m;       // decimal
            var heroName = "Aria";   // string
            var isAlive = true;      // bool
            var rank = 'S';          // char
            ```

            This is called **type inference**: the compiler infers, or deduces, the type from the value.

            Think of a librarian shelving a new book. You don't have to say "this one's history": the librarian reads the cover and puts it on the right shelf. But once it's on the history shelf, that's where it stays.

            **var doesn't mean "any type".** The variable still gets one fixed type, decided when the program is compiled, exactly as if you'd written it. After `var gold = 120;`, gold is an int for good, so `gold = "lots";` is **CS0029**. `var` saves typing; it doesn't make anything flexible.

            **The value decides, so check the value.** The type comes from the literal, by the rules in lessons 1.3.3 and 1.3.4:

            - `var health = 30;` makes an int. Later, `health = health * 1.5;` is **CS0266: Cannot implicitly convert type 'double' to 'int'**. If you wanted a double, write `var health = 30.0;`.
            - `var price = 2.99;` makes a double, not a decimal. For money, the `m` matters: `var price = 2.99m;`.
            - `var total = level * 1.5;` makes a double, because an int times a double is a double.

            **The rules:**

            1. **It needs a value.** `var gold;` is **CS0818: Implicitly-typed variables must be initialized**. With no value, there's nothing to infer from.
            2. **Not null.** `var target = null;` is **CS0815: Cannot assign <null> to an implicitly-typed variable**. `null` (unit 2.1) has no type of its own.
            3. **One variable per statement.** `var a = 1, b = 2;` is **CS0819: Implicitly-typed variables cannot have multiple declarators**.
            4. **Local variables only.** `var` works for variables inside methods and top-level statements. Fields (unit 2.1) always write their type.

            **Seeing the type.** Every value has a `GetType()` method that reports its type while the program runs. `Console.WriteLine(gold.GetType());` prints `System.Int32`, the .NET name for int.

            **When should you use var?** Teams choose a style and record it in their `.editorconfig` (lesson 1.2.8). The two common choices are:

            - **var when the type is obvious** from the right-hand side, as in `var price = 2.99m;`, and the type written out otherwise.
            - **var almost everywhere**, relying on good names and the editor to show types.

            Sharpen's own `.editorconfig` asks for `var` with built-in types like int and string, and wherever the type is apparent. `var` really shines when type names get long: `var inventory = new List<string>();` (unit 3.1) says "list of strings" once instead of twice.

            In these early lessons, writing the type out is good practice, because it makes you decide which type each value needs. You'll meet both styles in real code.

            **Common errors:** CS0818, CS0815 and CS0819 break the rules above. CS0029 and CS0266 mean a later value doesn't fit the type `var` chose.
            """,
        UnderTheHood = """
            `var` is a **contextual keyword** (lesson 1.2.7). It only means "infer the type" where a type is expected, which is why old code could still have a variable called `var`. When the compiler meets `var gold = 120;`, it works out the type of the expression on the right first, then declares the variable with exactly that type. From then on, it's as if you'd typed `int`. The compiled IL for `var gold = 120;` and `int gold = 120;` is identical. There's no cost while the program runs, and no flexibility either.

            Because the literal decides the type, the literal rules really matter. A whole-number literal takes the first of these types that can hold it: `int`, `uint`, `long`, `ulong`. So `var total = 3000000000;` makes a **uint**, because 3 billion is too big for an int but fits in a uint, while `var total = 5000000000;` makes a long. If you write `long total = 3000000000;`, the uint value is simply converted to long. With `var`, the surprising uint becomes the variable's type. A literal with a decimal point and no suffix is always a double.

            `var` arrived in C# 3, in 2007, alongside LINQ (unit 3.8). LINQ can create values of **anonymous types**, types with no name you could write down, so a variable that holds one has to use `var`. Shorter declarations for long type names were a welcome side effect.

            `var` is not the same as `dynamic`, which really does postpone type checking until the program runs (lesson 13.5.7). And it's nothing like `var` in JavaScript, whose variables can hold anything.

            `GetType()` reports the type of the value while the program runs. For the simple types in this unit, that's always the type the compiler chose: `System.Int32` for int, `System.Double` for double, `System.Decimal` for decimal, `System.String` for string, `System.Boolean` for bool and `System.Char` for char.
            """,
        Examples =
        [
            new WorkedExample(
                "The compiler fills in the type",
                """
                var gold = 120;
                var walkSpeed = 1.4;
                var price = 2.99m;
                var heroName = "Aria";
                var isAlive = true;
                var rank = 'S';

                Console.WriteLine(gold.GetType());
                Console.WriteLine(walkSpeed.GetType());
                Console.WriteLine(price.GetType());
                Console.WriteLine(heroName.GetType());
                Console.WriteLine(isAlive.GetType());
                Console.WriteLine(rank.GetType());
                """,
                """
                Six variables, six literals, six types, and not one type name written.

                It prints:

                ```
                System.Int32
                System.Double
                System.Decimal
                System.String
                System.Boolean
                System.Char
                ```

                These are the .NET names behind the keywords. Remove the `m` from `2.99m` and run it again: price quietly becomes a `System.Double`.
                """),
            new WorkedExample(
                "Fixed once inferred",
                """
                var health = 30;
                health = health - 12;
                Console.WriteLine("Health: " + health);

                var maxHealth = 30.0;
                maxHealth = maxHealth * 1.5;
                Console.WriteLine("Max health: " + maxHealth);
                """,
                """
                - `health` is an int, because 30 is an int literal. Subtracting 12 keeps it an int, so it prints `Health: 18`.
                - `maxHealth` is a double, because `30.0` has a decimal point. Multiplying by 1.5 gives 45.0, which prints as `Max health: 45`.

                Now change the second line to `health = health * 1.5;`. The answer is a double, and health is an int for good, so you get CS0266.
                """),
            new WorkedExample(
                "The literal decides",
                """
                var smallCount = 2000000000;
                var bigCount = 3000000000;
                var hugeCount = 5000000000;

                Console.WriteLine(smallCount.GetType());
                Console.WriteLine(bigCount.GetType());
                Console.WriteLine(hugeCount.GetType());
                """,
                """
                Three whole numbers, three different types.

                - 2 billion fits in an int, so `System.Int32`.
                - 3 billion doesn't fit in an int but does fit in a uint, which comes next in line, so `System.UInt32`.
                - 5 billion is too big for both, so `System.Int64`, a long.

                That middle one is a trap: lesson 1.3.5 explained why uint is rarely what you want. When the size matters, write the type, or add a suffix like `3000000000L`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var level = 7;
                level = level + 0.5;
                Console.WriteLine(level);
                """,
                "What happens?",
                ["Error CS0266: level is an int, and level + 0.5 is a double", "It prints 7.5", "It prints 7", "It prints 8"],
                0,
                "var made level an int, because 7 is an int literal. A double can't be stored back in it."),
            new PredictQuestion(
                """
                var cost = 4.99;
                Console.WriteLine(cost.GetType());
                """,
                "What does this print?",
                ["System.Double", "System.Decimal", "System.Single", "var"],
                0,
                "A literal with a decimal point and no suffix is a double. For a decimal, write 4.99m."),
            new PredictQuestion(
                """
                var name;
                name = "Aria";
                Console.WriteLine(name);
                """,
                "What happens?",
                ["Error CS0818: a var variable must get its value where it's declared", "It prints Aria", "Error CS0165", "It prints nothing"],
                0,
                "The compiler infers the type from the starting value, and there isn't one."),
            new PredictQuestion(
                """
                var damage = 10;
                var hits = 4;
                var average = damage / hits;
                Console.WriteLine(average);
                """,
                "What does this print?",
                ["2", "2.5", "3", "An error"],
                0,
                "damage and hits are ints, so the division is between ints and throws the fraction away (lesson 1.4.2). average is an int too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Let the compiler decide",
                Prompt = "Change both declarations to use `var`. The program should still print `Hunter's quiver: 24`.",
                StarterCode = """
                    int arrows = 24;
                    string quiverName = "Hunter's quiver";
                    Console.WriteLine(quiverName + ": " + arrows);
                    """,
                ExpectedOutput = "Hunter's quiver: 24",
                MustContain = ["var arrows = 24;", "var quiverName"],
                MustNotContain = ["int arrows", "string quiverName"],
                Hint = "Replace each type name with var. Everything after the name stays the same.",
                Solution = """
                    var arrows = 24;
                    var quiverName = "Hunter's quiver";
                    Console.WriteLine(quiverName + ": " + arrows);
                    """,
            },
            new Exercise
            {
                Id = "1.3.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Give it a value",
                Prompt = "The compiler says **CS0818: Implicitly-typed variables must be initialized**. Keep `var`, and give `mana` its value where it's declared, so the program prints `Mana: 40`.",
                StarterCode = """
                    var mana;
                    mana = 40;
                    Console.WriteLine("Mana: " + mana);
                    """,
                ExpectedOutput = "Mana: 40",
                MustContain = ["var mana = 40;"],
                Hint = "Merge the first two lines into one.",
                Solution = """
                    var mana = 40;
                    Console.WriteLine("Mana: " + mana);
                    """,
            },
            new Exercise
            {
                Id = "1.3.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Ask for the type",
                Prompt = "A dragon's hoard holds 75 billion coins. Declare `var dragonHoard = 75000000000;`, then print its type with `GetType()`.",
                StarterCode = "// Declare dragonHoard with var, then print dragonHoard.GetType().\n",
                ExpectedOutput = "System.Int64",
                MustContain = ["var dragonHoard = 75000000000;", "dragonHoard.GetType()"],
                MustNotContain = ["Int64", "long"],
                Hint = "Console.WriteLine(dragonHoard.GetType()); Then think about why the compiler chose that type.",
                Solution = """
                    var dragonHoard = 75000000000;
                    Console.WriteLine(dragonHoard.GetType());
                    """,
            },
            new Exercise
            {
                Id = "1.3.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Money needs m",
                Prompt = "The compiler says **CS0019: Operator '-' cannot be applied to operands of type 'decimal' and 'double'**. `var` made the potion's price a double. Keep `var`, but make it a decimal, so the program prints `Purse: 6.51`.",
                StarterCode = """
                    var potionPrice = 3.49;
                    decimal purse = 10m;
                    purse = purse - potionPrice;
                    Console.WriteLine("Purse: " + purse);
                    """,
                ExpectedOutput = "Purse: 6.51",
                MustContain = ["var potionPrice = 3.49m;"],
                Hint = "The literal decides the type. Which suffix makes a decimal?",
                Solution = """
                    var potionPrice = 3.49m;
                    decimal purse = 10m;
                    purse = purse - potionPrice;
                    Console.WriteLine("Purse: " + purse);
                    """,
            },
            new Exercise
            {
                Id = "1.3.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Room for a fraction",
                Prompt = "The compiler says **CS0266: Cannot implicitly convert type 'double' to 'int'**. Keep `var`, but write the starting value as `50.0` so stamina is a double, and the program prints `Stamina: 62.5`.",
                StarterCode = """
                    var stamina = 50;
                    stamina = stamina * 1.25;
                    Console.WriteLine("Stamina: " + stamina);
                    """,
                ExpectedOutput = "Stamina: 62.5",
                MustContain = ["var stamina = 50.0;"],
                Hint = "50 is an int literal and 50.0 is a double literal. var takes the type from whichever you write.",
                Solution = """
                    var stamina = 50.0;
                    stamina = stamina * 1.25;
                    Console.WriteLine("Stamina: " + stamina);
                    """,
            },
            new Exercise
            {
                Id = "1.3.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Break the rules, fix the rules",
                Prompt = "Two errors: **CS0819** on the first line and **CS0815** on the second. Split the first line into two `var` declarations, and delete the line that can't work. It should print `Might: 12` and `Finesse: 9`.",
                StarterCode = """
                    var might = 12, finesse = 9;
                    var target = null;
                    Console.WriteLine("Might: " + might);
                    Console.WriteLine("Finesse: " + finesse);
                    """,
                ExpectedOutput = "Might: 12\nFinesse: 9",
                MustContain = ["var might = 12;", "var finesse = 9;"],
                MustNotContain = ["null"],
                Hint = "var allows one variable per statement, and it needs a value with a type. null has none.",
                Solution = """
                    var might = 12;
                    var finesse = 9;
                    Console.WriteLine("Might: " + might);
                    Console.WriteLine("Finesse: " + finesse);
                    """,
            },
            new Exercise
            {
                Id = "1.3.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "What did var choose?",
                Prompt = "Declare `var level = 10;`, `var weight = 10.0;`, `var price = 10m;` and `var speed = 10f;`, then print each one's type with `GetType()`, in that order. One of the .NET names may surprise you.",
                StarterCode = "// Declare the four variables with var, then print each one's GetType().\n",
                ExpectedOutput = "System.Int32\nSystem.Double\nSystem.Decimal\nSystem.Single",
                MustContain = ["var level = 10;", "var weight = 10.0;", "var price = 10m;", "var speed = 10f;", "GetType()"],
                MustNotContain = ["System."],
                Hint = "Four declarations, then four lines like Console.WriteLine(level.GetType());",
                Solution = """
                    var level = 10;
                    var weight = 10.0;
                    var price = 10m;
                    var speed = 10f;

                    Console.WriteLine(level.GetType());
                    Console.WriteLine(weight.GetType());
                    Console.WriteLine(price.GetType());
                    Console.WriteLine(speed.GetType());
                    """,
            },
            new Exercise
            {
                Id = "1.3.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Inferred, and right",
                Prompt = "Using `var` for every variable and no type names at all, store the stats might 14, finesse 11 and will 9, a purse of 25.50 gold and a quest reward of 12.75 gold. Print the average of the three stats (`Average: 11.333333333333334`), the purse after the reward is added (`Purse: 38.25`) and whether the average is greater than 10 (`Ready: True`).",
                StarterCode = "// Use var for everything. Gold is money, and the average needs its fraction.\n",
                ExpectedOutput = "Average: 11.333333333333334\nPurse: 38.25\nReady: True",
                MustContain = ["var might = 14;", "var finesse = 11;", "var will = 9;"],
                MustNotContain = ["int ", "double ", "decimal ", "bool ", "11.3", "38.25", "true"],
                Hint = "The literals decide everything: the gold needs the m suffix to be a decimal, and dividing the sum by 3.0 rather than 3 makes the average a double. The last line stores a comparison.",
                Solution = """
                    var might = 14;
                    var finesse = 11;
                    var will = 9;
                    var purse = 25.50m;
                    var reward = 12.75m;

                    var average = (might + finesse + will) / 3.0;
                    purse = purse + reward;
                    var isReady = average > 10;

                    Console.WriteLine("Average: " + average);
                    Console.WriteLine("Purse: " + purse);
                    Console.WriteLine("Ready: " + isReady);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.9.d1",
                Prompt = "Should print `Quest from: Old Maren`. The compiler says **CS0815: Cannot assign <null> to an implicitly-typed variable**.",
                BrokenCode = """
                    var questGiver = null;
                    questGiver = "Old Maren";
                    Console.WriteLine("Quest from: " + questGiver);
                    """,
                ExpectedOutput = "Quest from: Old Maren",
                Hint = "var needs a starting value with a type. Give it the real value straight away.",
                Solution = """
                    var questGiver = "Old Maren";
                    Console.WriteLine("Quest from: " + questGiver);
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.9.d2",
                Prompt = "Should print `Reward: 50 gold`. The compiler says **CS0029: Cannot implicitly convert type 'string' to 'int'**, because `var` made `reward` an int.",
                BrokenCode = """
                    var reward = 50;
                    reward = "50 gold";
                    Console.WriteLine("Reward: " + reward);
                    """,
                ExpectedOutput = "Reward: 50 gold",
                Hint = "Keep reward a number, and join \" gold\" on when you print it.",
                Solution = """
                    var reward = 50;
                    Console.WriteLine("Reward: " + reward + " gold");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What type does `var speed = 7.5;` give speed?",
                null,
                ["double", "decimal", "float", "No fixed type"],
                0,
                "A literal with a decimal point and no suffix is a double, so var makes a double."),
            new QuizQuestion(
                "After `var gold = 10;`, what does `gold = \"ten\";` do?",
                null,
                ["Error CS0029: gold is an int", "gold becomes a string", "gold stays 10 and nothing happens", "It works, because var can hold anything"],
                0,
                "var fixes the type at compile time, from the first value. Only the value can change after that."),
            new QuizQuestion(
                "Why is `var name;` an error?",
                null,
                ["There's no value to infer the type from (CS0818)", "name is a keyword", "var needs a capital V", "Variables can't be called name"],
                0,
                "var must be given its starting value in the same statement."),
            new QuizQuestion(
                "Does using var make a program slower?",
                null,
                ["No: the compiled code is the same as with the type written out", "Yes, the type is worked out every time it runs", "Only for strings", "Yes, because var variables are stored on the heap"],
                0,
                "Inference happens entirely at compile time. The IL is identical."),
            new QuizQuestion(
                "What type does `var big = 3000000000;` make?",
                null,
                ["uint", "long", "int", "double"],
                0,
                "A whole-number literal takes the first of int, uint, long and ulong that fits. 3 billion is too big for an int but fits in a uint."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.9.c1", "What does var do?", "Lets the compiler infer a local variable's type from its starting value. var gold = 120; is exactly int gold = 120;."),
            new RecapCard("1.3.9.c2", "Can a var variable change type?", "No. The type is fixed when the program is compiled. Only the value can change."),
            new RecapCard("1.3.9.c3", "The rules of var", "Local variables only, one per statement, and a starting value that isn't null (CS0818, CS0815, CS0819)."),
            new RecapCard("1.3.9.c4", "The var literal trap", "The literal decides: var price = 2.99; is a double, not a decimal, and var health = 30; is an int, so health * 1.5 won't fit back in."),
        ],
    };

    private static LessonContent ConstantsAndLiterals() => new()
    {
        LessonId = "1.3.10",
        Concept = """
            Some values never change while a program runs: the level cap, the number of seconds in a minute, the name of the game. A **constant** holds a value like that. You declare one with `const`:

            ```
            const int MaxLevel = 60;
            const string GameTitle = "Emberfall";
            ```

            Think of the difference between a character sheet and the rulebook. Your health is written on the sheet in pencil, and it changes all the time. The level cap is printed in the rulebook: everyone reads it, and nobody rubs it out.

            **Why use constants?**

            - **Names for magic numbers.** A bare `60` in the middle of a calculation is a **magic number**: nobody knows what it means. `MaxLevel` explains itself.
            - **One place to change.** If the cap rises to 70 in an expansion, you change one line.
            - **Safety.** The compiler won't let anything change a constant by accident.

            Constants use PascalCase (lesson 1.2.7): `MaxLevel`, not `maxLevel`.

            **The rules:**

            1. **Give it a value straight away.** `const int MaxLevel;` is **CS0145: A const field requires a value to be provided**.
            2. **The value must be known when the program is compiled.** Literals, other constants and maths on them are all fine: `const int SecondsPerHour = 60 * 60;`. A variable isn't: `const int GoldCap = level * 100;` is **CS0133: The expression being assigned to 'GoldCap' must be constant**.
            3. **It can never be assigned again.** `MaxLevel = 70;` is **CS0131: The left-hand side of an assignment must be a variable, property or indexer**.
            4. **Only simple types.** The number types, `bool`, `char` and `string` can be constants, and so can enums (unit 1.14).

            **Literals.** A **literal** is a value written straight into the code: `60`, `2.99m`, `'S'`, `"Emberfall"`, `true`. You've used plenty already. C# has a few more ways to write numbers:

            - **Digit separators.** Underscores between digits make big numbers readable: `1_000_000` is one million. The compiler ignores them.
            - **Hexadecimal**, or **hex**, is base 16, with the prefix `0x`. Its digits are 0 to 9 and then A to F for 10 to 15. `0xFF` is 15 × 16 + 15, which is 255. Hex is used for colours, character codes (like `'\u00E9'` in lesson 1.3.7) and raw data.
            - **Binary** is base 2, with the prefix `0b`. Each digit is one bit: `0b1011` is 8 + 0 + 2 + 1, which is 11. Binary shows exactly which bits are on, which lesson 1.4.8 uses for flags.
            - **Exponents.** `1.5e3` means 1.5 × 10³, which is 1500. It's a double.
            - **Suffixes**, from lessons 1.3.3 and 1.3.4: `L` for long, `U` for uint, `UL` for ulong, `f` for float and `m` for decimal.

            You can mix them: `0b1111_0000` is 240, and `0xFF_FF` is 65,535.

            **Hex and binary are only spellings.** `255`, `0xFF` and `0b1111_1111` are the same int. `Console.WriteLine(0xFF);` prints `255`, because numbers print in base 10 unless you ask for something else with a format string (lesson 1.6.4).

            **Common errors:** CS0145, CS0133 and CS0131, from the rules above.
            """,
        UnderTheHood = """
            A local constant isn't a variable at all. It has no slot in the stack frame (lesson 1.3.1). Instead, the compiler replaces every use of the name with the value itself. With `const int MaxLevel = 60;`, the line `Console.WriteLine(MaxLevel);` compiles exactly as if you'd written `Console.WriteLine(60);`: the IL loads the number 60 and calls the method.

            The compiler also does arithmetic on constants itself. This is called **constant folding**. `const int SecondsPerDay = 24 * 60 * 60;` puts 86400 straight into the program, and nothing is multiplied while it runs. It's also why overflow in a constant expression is caught at compile time, as **CS0220** (lesson 1.3.3).

            Public constants in a class library (lesson 10.8.2) are copied into every program that uses them, at the moment that program is compiled. If the library later changes the value, programs built against the old one keep the old one until they're rebuilt. So constants are for values that truly never change, like the number of minutes in an hour. Values that might change between versions are better as `static readonly` fields (lesson 2.5.3).

            The **lexer**, the first stage of the compiler, turns each literal into a number. It throws the underscores away and converts the base, so `255`, `0xFF` and `0b1111_1111` produce identical IL. Hex and binary literals follow the same type rules as ordinary ones: the first of `int`, `uint`, `long` and `ulong` that can hold the value. So `0xFFFFFFFF` isn't -1. It's the uint 4,294,967,295.

            A literal like `1.5e3` or `0.1` is turned into the nearest double when the program is compiled, so the rounding you met in lesson 1.3.4 happens then, not while it runs.
            """,
        Examples =
        [
            new WorkedExample(
                "Names for magic numbers",
                """
                const int MaxLevel = 60;
                const int StartingGold = 25;
                const string GameTitle = "Emberfall";

                Console.WriteLine(GameTitle);
                Console.WriteLine("Level cap: " + MaxLevel);
                Console.WriteLine("Starting gold: " + StartingGold);
                """,
                """
                Three constants, each a fact about the game that never changes while it runs.

                - The names are PascalCase, like other constants in C#.
                - Each one is used exactly like a variable, but none can be assigned to.

                It prints `Emberfall`, `Level cap: 60` and `Starting gold: 25`. Add the line `MaxLevel = 70;` and read the CS0131 error.
                """),
            new WorkedExample(
                "Constants built from constants",
                """
                const int SecondsPerMinute = 60;
                const int MinutesPerHour = 60;
                const int SecondsPerHour = SecondsPerMinute * MinutesPerHour;
                const int RestHours = 8;

                Console.WriteLine("Seconds in an hour: " + SecondsPerHour);
                Console.WriteLine("A night's rest: " + (RestHours * SecondsPerHour) + " seconds");
                """,
                """
                - `SecondsPerHour` is made from two other constants. The compiler multiplies them itself, so the program just contains 3600.
                - On the last line, the brackets make the multiplication happen before the text is joined. 8 × 3600 is 28800.

                It prints `Seconds in an hour: 3600` and `A night's rest: 28800 seconds`. Try making `RestHours` an ordinary `int` variable and building a constant from it: that's CS0133.
                """),
            new WorkedExample(
                "One number, many spellings",
                """
                int fromDecimal = 255;
                int fromHex = 0xFF;
                int fromBinary = 0b1111_1111;
                long realmGold = 12_500_000_000;
                double fromExponent = 1.5e3;

                Console.WriteLine(fromDecimal);
                Console.WriteLine(fromHex);
                Console.WriteLine(fromBinary);
                Console.WriteLine(realmGold);
                Console.WriteLine(fromExponent);
                """,
                """
                - The first three are the same number written three ways, so they all print `255`.
                - The underscores in `12_500_000_000` are just for reading. It prints `12500000000`, and it's a long because 12.5 billion doesn't fit in an int or a uint.
                - `1.5e3` is 1.5 × 1000, a double, and prints `1500`.

                Try `0x10` and `0b10`. Work them out first: 16 and 2.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(0x10);
                """,
                "What does this print?",
                ["16", "10", "0x10", "2"],
                0,
                "In hex, the 1 is in the sixteens column, so 0x10 is 16. Numbers always print in base 10."),
            new PredictQuestion(
                """
                const int MaxPotions = 5;
                MaxPotions = 6;
                Console.WriteLine(MaxPotions);
                """,
                "What happens?",
                ["Error CS0131: a constant can't be assigned to", "It prints 6", "It prints 5", "A warning, but it runs"],
                0,
                "A constant isn't a variable, so it can't appear on the left of =."),
            new PredictQuestion(
                """
                Console.WriteLine(0b101);
                """,
                "What does this print?",
                ["5", "101", "3", "0b101"],
                0,
                "Binary 101 is one four, no twos and one one: 4 + 1 is 5."),
            new PredictQuestion(
                """
                Console.WriteLine(1_000 + 1);
                """,
                "What does this print?",
                ["1001", "1_001", "2", "An error, because _ isn't allowed in numbers"],
                0,
                "Digit separators are ignored by the compiler. 1_000 is just 1000."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.3.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Name the cap",
                Prompt = "`60` is a magic number. Declare `const int MaxLevel = 60;` and use it in the message instead, so the program still prints `Level cap: 60`.",
                StarterCode = """
                    Console.WriteLine("Level cap: " + 60);
                    """,
                ExpectedOutput = "Level cap: 60",
                MustContain = ["const int MaxLevel = 60;", "+ MaxLevel"],
                Hint = "Declare the constant on the first line, then replace 60 in the message with MaxLevel.",
                Solution = """
                    const int MaxLevel = 60;
                    Console.WriteLine("Level cap: " + MaxLevel);
                    """,
            },
            new Exercise
            {
                Id = "1.3.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Constants stay put",
                Prompt = "The compiler says **CS0131: The left-hand side of an assignment must be a variable, property or indexer**. A night at the inn always costs 1 gold. Delete the line that tries to change the price, so the program prints `A night at the inn: 1 gold`.",
                StarterCode = """
                    const int InnPrice = 1;
                    InnPrice = 2;
                    Console.WriteLine("A night at the inn: " + InnPrice + " gold");
                    """,
                ExpectedOutput = "A night at the inn: 1 gold",
                MustContain = ["const int InnPrice = 1;"],
                MustNotContain = ["InnPrice = 2"],
                Hint = "A constant can never be assigned to after its declaration.",
                Solution = """
                    const int InnPrice = 1;
                    Console.WriteLine("A night at the inn: " + InnPrice + " gold");
                    """,
            },
            new Exercise
            {
                Id = "1.3.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Easier to read",
                Prompt = "Quick: is `7500000000` seven and a half billion or seven hundred and fifty million? Rewrite the literal with digit separators as `7_500_000_000`. It should still print `7500000000`.",
                StarterCode = """
                    long worldGold = 7500000000;
                    Console.WriteLine(worldGold);
                    """,
                ExpectedOutput = "7500000000",
                MustContain = ["7_500_000_000"],
                Hint = "Put an underscore between each group of three digits, counting from the right.",
                Solution = """
                    long worldGold = 7_500_000_000;
                    Console.WriteLine(worldGold);
                    """,
            },
            new Exercise
            {
                Id = "1.3.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Torchlight in hex",
                Prompt = "Torchlight's colour has a red channel of `0xFF`, a green channel of `0xA5` and a blue channel of `0x00`. Declare `red`, `green` and `blue` as ints with those hex literals, then print each on its own line.",
                StarterCode = "// Declare red, green and blue with hex literals, then print them.\n",
                ExpectedOutput = "255\n165\n0",
                MustContain = ["0xFF", "0xA5", "0x00"],
                MustNotContain = ["255", "165"],
                Hint = "int red = 0xFF; and so on, then three Console.WriteLine lines.",
                Solution = """
                    int red = 0xFF;
                    int green = 0xA5;
                    int blue = 0x00;

                    Console.WriteLine(red);
                    Console.WriteLine(green);
                    Console.WriteLine(blue);
                    """,
            },
            new Exercise
            {
                Id = "1.3.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Pins in binary",
                Prompt = "A lock's pins are up or down, one bit each. Store the pattern `0b1011` in an int called `pins` and print it. Then store `0b1111_0000` in an int called `mask` and print that.",
                StarterCode = "// Store the two binary patterns, then print them.\n",
                ExpectedOutput = "11\n240",
                MustContain = ["0b1011", "0b1111_0000"],
                MustNotContain = ["= 11", "240"],
                Hint = "Each binary digit is worth twice the one to its right: 1, 2, 4, 8, 16 and so on. The compiler does the converting for you.",
                Solution = """
                    int pins = 0b1011;
                    int mask = 0b1111_0000;

                    Console.WriteLine(pins);
                    Console.WriteLine(mask);
                    """,
            },
            new Exercise
            {
                Id = "1.3.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The world clock",
                Prompt = "A day in the game's world clock lasts two real hours. Declare `const int MinutesPerHour = 60;`, `const int HoursPerGameDay = 2;` and `const int MinutesPerGameDay = MinutesPerHour * HoursPerGameDay;`, then print `A game day lasts 120 minutes`.",
                StarterCode = "// Declare the three constants, then print the message.\n",
                ExpectedOutput = "A game day lasts 120 minutes",
                MustContain = ["const int MinutesPerGameDay = MinutesPerHour * HoursPerGameDay;"],
                MustNotContain = ["120"],
                Hint = "A constant can be built from other constants. Join MinutesPerGameDay into the message with +.",
                Solution = """
                    const int MinutesPerHour = 60;
                    const int HoursPerGameDay = 2;
                    const int MinutesPerGameDay = MinutesPerHour * HoursPerGameDay;
                    Console.WriteLine("A game day lasts " + MinutesPerGameDay + " minutes");
                    """,
            },
            new Exercise
            {
                Id = "1.3.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Not known in advance",
                Prompt = "The compiler says **CS0133: The expression being assigned to 'GoldCap' must be constant**. `level` is a variable, so the cap can't be a constant. Make it an ordinary int variable called `goldCap`, so the program prints `Gold cap: 2000`.",
                StarterCode = """
                    int level = 20;
                    const int GoldCap = level * 100;
                    Console.WriteLine("Gold cap: " + GoldCap);
                    """,
                ExpectedOutput = "Gold cap: 2000",
                MustContain = ["int goldCap = level * 100;"],
                MustNotContain = ["const"],
                Hint = "Remove const, and rename the variable in camelCase, the style for local variables. Don't forget the print line.",
                Solution = """
                    int level = 20;
                    int goldCap = level * 100;
                    Console.WriteLine("Gold cap: " + goldCap);
                    """,
            },
            new Exercise
            {
                Id = "1.3.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The coin purse",
                Prompt = "100 copper make a silver, and 100 silver make a gold. Declare `CopperPerSilver` and `SilverPerGold` as constants, and a third constant, `CopperPerGold`, built from them. The hero carries 3 gold, 45 silver and 6 copper. Print `Copper per gold: 10000`, then the hero's wealth in copper: `Total: 34506 copper`. Let C# do every sum.",
                StarterCode = "// Declare the three constants, then the hero's coins, then work out and print the totals.\n",
                ExpectedOutput = "Copper per gold: 10000\nTotal: 34506 copper",
                MustContain = ["const int CopperPerSilver", "const int SilverPerGold", "const int CopperPerGold"],
                MustNotContain = ["10000", "10_000", "34506", "34_506"],
                Hint = "CopperPerGold is CopperPerSilver times SilverPerGold. Then convert the gold and the silver into copper separately, and add all three amounts.",
                Solution = """
                    const int CopperPerSilver = 100;
                    const int SilverPerGold = 100;
                    const int CopperPerGold = CopperPerSilver * SilverPerGold;

                    int gold = 3;
                    int silver = 45;
                    int copper = 6;

                    int goldInCopper = gold * CopperPerGold;
                    int silverInCopper = silver * CopperPerSilver;
                    int total = goldInCopper + silverInCopper + copper;

                    Console.WriteLine("Copper per gold: " + CopperPerGold);
                    Console.WriteLine("Total: " + total + " copper");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.3.10.d1",
                Prompt = "A dungeon party is the hero plus two companions. Should print `Companions in a dungeon: 2`. The compiler says **CS0145: A const field requires a value to be provided**.",
                BrokenCode = """
                    const int MaxCompanions;
                    Console.WriteLine("Companions in a dungeon: " + MaxCompanions);
                    """,
                ExpectedOutput = "Companions in a dungeon: 2",
                Hint = "A constant gets its value in the same statement that declares it.",
                Solution = """
                    const int MaxCompanions = 2;
                    Console.WriteLine("Companions in a dungeon: " + MaxCompanions);
                    """,
            },
            new DebugDrill
            {
                Id = "1.3.10.d2",
                Prompt = "The lock's pins are the binary pattern 1011, so this should print `Pins: 11`. It prints `Pins: 1011`.",
                BrokenCode = """
                    int pins = 1011;
                    Console.WriteLine("Pins: " + pins);
                    """,
                ExpectedOutput = "Pins: 11",
                Hint = "Without a prefix, 1011 is one thousand and eleven. Tell the compiler it's binary.",
                Solution = """
                    int pins = 0b1011;
                    Console.WriteLine("Pins: " + pins);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `const` mean?",
                null,
                ["The value is fixed when the program is compiled and can never change", "The variable can only be read once", "The value is saved to a file", "The variable can hold any type"],
                0,
                "A constant is a named value the compiler knows in advance. Nothing can assign to it."),
            new QuizQuestion(
                "Which of these compiles?",
                null,
                ["const int Cap = 10 * 6;", "const int Cap = level * 6; where level is an int variable", "const int Cap;", "const int Cap = 60; followed by Cap = 70;"],
                0,
                "Maths on literals is constant. A variable isn't (CS0133), a constant needs a value (CS0145), and it can't be assigned again (CS0131)."),
            new QuizQuestion(
                "What is `0x20` in base 10?",
                null,
                ["32", "20", "2", "200"],
                0,
                "Hex digits count sixteens: 2 × 16 + 0 is 32."),
            new QuizQuestion(
                "What do the underscores in `1_000_000` do?",
                null,
                ["Nothing: they're only there to make it easier to read", "They multiply the number", "They make it a long", "They turn it into a string"],
                0,
                "Digit separators are ignored by the compiler. They're for people."),
            new QuizQuestion(
                "What does `Console.WriteLine(0b110);` print?",
                null,
                ["6", "110", "0b110", "3"],
                0,
                "Binary 110 is 4 + 2 + 0. Numbers print in base 10, whatever base you wrote them in."),
        ],
        RecapCards =
        [
            new RecapCard("1.3.10.c1", "What is a const?", "A named value fixed when the program is compiled: const int MaxLevel = 60;. Assigning to it later is CS0131."),
            new RecapCard("1.3.10.c2", "What can a const be set to?", "Only values the compiler knows: literals, other constants and maths on them. Using a variable is CS0133."),
            new RecapCard("1.3.10.c3", "Hex and binary literals", "0x for hex (0xFF is 255) and 0b for binary (0b1010 is 10). They're other spellings of the same numbers."),
            new RecapCard("1.3.10.c4", "Digit separators", "Underscores between digits, like 1_000_000, are ignored by the compiler and help people read big numbers."),
        ],
    };
}
