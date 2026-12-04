namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.4, Making decisions: true and false, comparing values, if and else, combining conditions, checking what the
/// player typed, comparing text and switch, one idea per lesson, ending with a project that puts them all to work.
/// </summary>
internal static class Unit_1_4
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TrueAndFalse(),
        ComparingValues(),
        IfOnlySometimes(),
        BlocksAndBraces(),
        ElseOtherwise(),
        ElseIfMoreThanTwoWays(),
        AndOrNot(),
        CheckingWhatThePlayerTyped(),
        ComparingText(),
        SwitchPickingFromAList(),
        ProjectTheGatekeeper(),
    ];

    private static LessonContent TrueAndFalse() => new()
    {
        LessonId = "1.4.1",
        Concept = """
            Some questions have only two possible answers: yes or no. Is the hero alive? Is the door locked? Has the quest been finished? C# has a type made for exactly that: **bool**. A bool value is either `true` or `false`, and nothing else.

            Games are full of facts like these. The hero has the key, or doesn't. It's night, or it isn't. Later in this unit, your programs will look at facts like these and decide what to do. First, they need a way to keep them.

            Think of a light switch: it's on or it's off, never halfway. A bool is a switch inside your program.

            **A bool in a program:**

            ```
            bool hasKey = true;
            Console.WriteLine(hasKey);
            ```

            ```text
            True
            ```

            **Piece by piece:**

            - `bool` is the type, just as `int` is the type for whole numbers and `string` is the type for text.
            - `hasKey` is the variable's name.
            - `true` is the value. It's a keyword, so it has no quotes round it. The only other bool value is `false`.

            **Printing a bool shows a capital letter.** In code you write `true` and `false` in lower case, but when a bool is printed, C# shows it as `True` or `False`. It works the same inside `$"..."`: `$"Has key: {hasKey}"` makes `Has key: True`.

            **A bool can change.** Like any variable, it can be given a new value with `=`:

            ```
            bool isLocked = true;
            isLocked = false;
            ```

            **Name a bool like a question.** Start the name with `is`, `has` or `can`: `isAlive`, `hasMap`, `canSwim`. Then `isAlive` reads as "is the hero alive?", and its value is the answer.

            **Conditions.** A **condition** is a question in code whose answer is true or false. A bool variable is the simplest condition there is: `isAlive` asks "is the hero alive?" and holds the answer. The next lesson shows how to write conditions that work out their own answer, such as whether the hero's health is above zero.

            **Common mistakes:**

            - `bool isReady = "true";` puts quotes round the value, which makes it a string. That's **CS0029**: Cannot implicitly convert type 'string' to 'bool'.
            - `bool isReady = True;` uses a capital T. C# is case-sensitive, so `True` is just a name it doesn't know: **CS0103**: The name 'True' does not exist in the current context.
            - `bool isReady = 1;` is CS0029 too. Some languages treat 1 as true, but in C# a number is never a bool.
            """,
        UnderTheHood = """
            The name bool is short for Boolean, after George Boole, an English mathematician of the 1800s. He showed that reasoning with true and false could follow rules as exact as the rules of arithmetic. His ideas are at the heart of how computers work: every decision a program makes comes down to true or false.

            To the computer, `true` and `false` are values like any other. A bool variable holds one of them, the way an int variable holds a number. The words `True` and `False`, with capitals, only appear when a bool is turned into text to be shown.

            There's no third value. A bool is never "maybe": it always holds exactly one of the two. C# does have a way to say "no value yet", for a fact that genuinely isn't known, and unit 2.13 covers it.
            """,
        Examples =
        [
            new WorkedExample(
                "Two facts",
                """
                bool isAlive = true;
                bool hasKey = false;

                Console.WriteLine(isAlive);
                Console.WriteLine(hasKey);
                """,
                """
                This prints `True` and then `False`.

                Each bool variable holds one fact about the hero. Look at the capitals: the code says `true` and `false`, but the output says `True` and `False`. That's how C# shows a bool as text.

                **Try this:** swap the two values, so the hero is not alive but has the key, and run it again.
                """),
            new WorkedExample(
                "Facts in a status line",
                """
                string name = "Ayla";
                int health = 120;
                bool isPoisoned = false;
                bool hasMap = true;

                Console.WriteLine($"{name} | Health {health} | Poisoned: {isPoisoned} | Map: {hasMap}");
                """,
                """
                This prints `Ayla | Health 120 | Poisoned: False | Map: True`.

                A bool goes into a `$"..."` string the same way as a string or an int: in braces. Each one is shown as `True` or `False`.

                **Try this:** add a fourth fact, `bool isNight = true;`, and show it at the end of the line as `Night: True`.
                """),
            new WorkedExample(
                "A fact that changes",
                """
                bool isLocked = true;
                Console.WriteLine($"Locked: {isLocked}");

                Console.WriteLine("You turn the iron key.");
                isLocked = false;

                Console.WriteLine($"Locked: {isLocked}");
                """,
                """
                This prints `Locked: True`, then `You turn the iron key.`, then `Locked: False`.

                `isLocked = false;` gives the variable a new value, just like changing a number. There's no `bool` in front, because the variable already exists: that line only changes it.

                **Try this:** add one more line that locks the door again, and print it a third time.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                bool isNight = false;
                Console.WriteLine(isNight);
                """,
                "What does this print?",
                ["False", "false", "0", "isNight"],
                0,
                "Printing a bool shows True or False, with a capital letter, even though the code writes false in lower case."),
            new PredictQuestion(
                """
                bool hasTorch = true;
                hasTorch = false;
                Console.WriteLine($"Torch: {hasTorch}");
                """,
                "What does this print?",
                ["Torch: False", "Torch: True", "Torch: false", "Torch: hasTorch"],
                0,
                "The second line gives hasTorch a new value, so by the time it's printed it holds false, shown as False."),
            new PredictQuestion(
                """
                bool isReady = "true";
                Console.WriteLine(isReady);
                """,
                "What happens when you run this?",
                ["Error CS0029: with quotes, true is a string, not a bool", "It prints True", "It prints true", "It prints False"],
                0,
                "The quotes make it a piece of text, and text can't go in a bool variable. Bool values are written without quotes."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Light the torch",
                Prompt = "This program says the hero has no torch. Change one word so it prints `Has torch: True`.",
                StarterCode = """
                    bool hasTorch = false;
                    Console.WriteLine($"Has torch: {hasTorch}");
                    """,
                ExpectedOutput = "Has torch: True",
                MustContain = ["bool hasTorch"],
                MustNotContain = ["Has torch: True"],
                Hint = "Only the value after the = needs to change. A bool is either true or false.",
                Solution = """
                    bool hasTorch = true;
                    Console.WriteLine($"Has torch: {hasTorch}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Your first bool",
                Prompt = """
                    Write a program that makes a bool variable called `isAlive`, set to `true`, and prints it:

                    ```text
                    True
                    ```
                    """,
                ExpectedOutput = "True",
                MustContain = ["bool isAlive"],
                MustNotContain = ["\"True\""],
                Hint = "Declare it like any other variable: the type bool, the name, = and the value true. Then print the variable, without quotes.",
                Solution = """
                    bool isAlive = true;
                    Console.WriteLine(isAlive);
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Two facts",
                Prompt = """
                    Write a program with two bool variables: `hasKey`, which is `true`, and `isNight`, which is `false`. Print them with labels, like this:

                    ```text
                    Has key: True
                    Night: False
                    ```
                    """,
                ExpectedOutput = "Has key: True\nNight: False",
                MustContain = ["bool hasKey", "bool isNight"],
                MustNotContain = ["True\"", "False\""],
                Hint = "Put each variable in a $\"...\" string, such as $\"Has key: {hasKey}\".",
                Solution = """
                    bool hasKey = true;
                    bool isNight = false;

                    Console.WriteLine($"Has key: {hasKey}");
                    Console.WriteLine($"Night: {isNight}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Unlock the door",
                Prompt = """
                    Write a program that makes a bool `isLocked`, set to `true`, and prints it. Then print `You turn the key.`, change `isLocked` to `false`, and print it again:

                    ```text
                    Locked: True
                    You turn the key.
                    Locked: False
                    ```
                    """,
                ExpectedOutput = "Locked: True\nYou turn the key.\nLocked: False",
                MustContain = ["isLocked = false"],
                MustNotContain = ["True\"", "False\""],
                Hint = "Change it with = on a line of its own, between the prints. Don't write bool in front: the variable already exists.",
                Solution = """
                    bool isLocked = true;
                    Console.WriteLine($"Locked: {isLocked}");

                    Console.WriteLine("You turn the key.");
                    isLocked = false;

                    Console.WriteLine($"Locked: {isLocked}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a hero card",
                Prompt = """
                    Without looking back, write a program that keeps a hero's name, level and two facts in variables, a string, an int and two bools, and prints this card:

                    ```text
                    Name: Bram
                    Level: 3
                    Poisoned: False
                    Has map: True
                    ```
                    """,
                ExpectedOutput = "Name: Bram\nLevel: 3\nPoisoned: False\nHas map: True",
                MustContain = ["bool "],
                MustNotContain = ["True\"", "False\""],
                Hint = "Four variables first, then four WriteLine statements, each with a $\"...\" string.",
                Solution = """
                    string name = "Bram";
                    int level = 3;
                    bool isPoisoned = false;
                    bool hasMap = true;

                    Console.WriteLine($"Name: {name}");
                    Console.WriteLine($"Level: {level}");
                    Console.WriteLine($"Poisoned: {isPoisoned}");
                    Console.WriteLine($"Has map: {hasMap}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Fix the facts",
                Prompt = """
                    This program won't run: each of its first two lines has a mistake. Fix them so it prints:

                    ```text
                    Hungry: True
                    Tired: False
                    ```
                    """,
                StarterCode = """
                    bool isHungry = "true";
                    bool isTired = False;

                    Console.WriteLine($"Hungry: {isHungry}");
                    Console.WriteLine($"Tired: {isTired}");
                    """,
                ExpectedOutput = "Hungry: True\nTired: False",
                Hint = "Bool values have no quotes, and they're written all in lower case: true and false.",
                Solution = """
                    bool isHungry = true;
                    bool isTired = false;

                    Console.WriteLine($"Hungry: {isHungry}");
                    Console.WriteLine($"Tired: {isTired}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Copy a fact",
                Prompt = """
                    A bool can take its value from another bool. Write a program with `hasKey` set to `true`, then a second bool, `canOpenDoor`, set to `hasKey`. Print both:

                    ```text
                    Has key: True
                    Can open door: True
                    ```
                    """,
                ExpectedOutput = "Has key: True\nCan open door: True",
                MustContain = ["= hasKey;"],
                MustNotContain = ["True\""],
                Hint = "bool canOpenDoor = hasKey; copies the value that's in hasKey at that moment.",
                Solution = """
                    bool hasKey = true;
                    bool canOpenDoor = hasKey;

                    Console.WriteLine($"Has key: {hasKey}");
                    Console.WriteLine($"Can open door: {canOpenDoor}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest log",
                Prompt = """
                    Write a program that keeps a quest in variables: its name, its reward in gold, and two facts, `isAccepted` (`true`) and `isComplete` (`false`). The hero's `gold` starts at `12`. Print the log. Then finish the quest: print a line, set `isComplete` to `true`, add the reward to the gold, and print the new state:

                    ```text
                    Quest: Wolves at the Mill
                    Reward: 20 gold
                    Accepted: True
                    Complete: False
                    You bring the wolf pelts to the miller.
                    Complete: True
                    Gold: 32
                    ```
                    """,
                ExpectedOutput = "Quest: Wolves at the Mill\nReward: 20 gold\nAccepted: True\nComplete: False\nYou bring the wolf pelts to the miller.\nComplete: True\nGold: 32",
                MustContain = ["isComplete = true"],
                MustNotContain = ["True\"", "False\"", "32"],
                Hint = "Declare all five variables first. After the first four lines are printed, change isComplete with =, add the reward with +=, then print the last two lines.",
                Solution = """
                    string quest = "Wolves at the Mill";
                    int reward = 20;
                    int gold = 12;
                    bool isAccepted = true;
                    bool isComplete = false;

                    Console.WriteLine($"Quest: {quest}");
                    Console.WriteLine($"Reward: {reward} gold");
                    Console.WriteLine($"Accepted: {isAccepted}");
                    Console.WriteLine($"Complete: {isComplete}");

                    Console.WriteLine("You bring the wolf pelts to the miller.");
                    isComplete = true;
                    gold += reward;

                    Console.WriteLine($"Complete: {isComplete}");
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.1.d1",
                Prompt = "This program should print `Ready: True`, but it won't run. The compiler says **CS0103**: The name 'True' does not exist in the current context. Fix it.",
                BrokenCode = """
                    bool isReady = True;
                    Console.WriteLine($"Ready: {isReady}");
                    """,
                ExpectedOutput = "Ready: True",
                Hint = "C# is case-sensitive. The two bool values are keywords, written all in lower case.",
                Solution = """
                    bool isReady = true;
                    Console.WriteLine($"Ready: {isReady}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What values can a bool hold?",
                null,
                ["Only true and false", "Any whole number", "Any text", "true, false and maybe"],
                0,
                "A bool holds exactly one of two values: true or false. There's no third choice."),
            new QuizQuestion(
                "What does this print?",
                "bool isAlive = true;\nConsole.WriteLine(isAlive);",
                ["True", "true", "1", "isAlive"],
                0,
                "Printing a bool shows True or False, with a capital first letter."),
            new QuizQuestion(
                "What's wrong with this line?",
                "bool hasMap = \"false\";",
                ["The quotes make it a string, so it's error CS0029", "Nothing: it stores false", "bool needs a capital B", "hasMap isn't allowed as a name"],
                0,
                "Bool values are keywords, written without quotes. With quotes, it's text, and text can't go in a bool."),
            new QuizQuestion(
                "Which is the best name for a bool that says whether the hero can swim?",
                null,
                ["canSwim", "swim", "swimming", "swimValue"],
                0,
                "A name that reads like a question, starting with is, has or can, makes the value read like its answer."),
            new QuizQuestion(
                "What is a condition?",
                null,
                ["A question in code whose answer is true or false", "A variable that holds text", "A statement that prints a message", "A number that can't change"],
                0,
                "A condition is a question with a true or false answer. A bool variable is the simplest one."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.1.c1", "What is a bool?", "C#'s type for values that are either true or false, and nothing else."),
            new RecapCard("1.4.1.c2", "How does a bool look when it's printed?", "As True or False, with a capital letter, although the code writes true and false."),
            new RecapCard("1.4.1.c3", "Why is bool isReady = \"true\"; an error?", "The quotes make it a string, and a string can't go in a bool: CS0029."),
            new RecapCard("1.4.1.c4", "What is a condition?", "A question in code whose answer is true or false. A bool variable such as isAlive is the simplest one."),
        ],
    };

    private static LessonContent ComparingValues() => new()
    {
        LessonId = "1.4.2",
        Concept = """
            A **comparison operator** compares two values and gives back a bool: `true` or `false`. It's how a program asks a question about its numbers and text. `health > 0` asks "is health more than 0?", and the answer is a bool.

            Games ask questions like this all the time. Does the hero have enough gold for the sword? Has the wolf's health reached zero? Did the player type the right password?

            It's like the sign at a fairground ride that says "you must be this tall to ride". You stand next to it, and the answer is yes or no.

            **There are six:**

            - `==` is equal to. That's two equals signs.
            - `!=` is not equal to.
            - `<` is less than.
            - `>` is greater than.
            - `<=` is less than or equal to.
            - `>=` is greater than or equal to.

            **A comparison in a program:**

            ```
            int gold = 12;
            bool canAfford = gold >= 10;
            Console.WriteLine(canAfford);
            ```

            ```text
            True
            ```

            `gold >= 10` is an expression, like `gold + 10`, but its answer is a bool instead of a number. Gold is 12, and 12 is greater than or equal to 10, so the answer is `true`, and that's what goes into `canAfford`. A comparison is a condition that works out its own answer.

            **The rules:**

            1. `=` and `==` are different. One equals sign puts a value into a variable. Two equals signs ask whether two values are the same. Mixing them up is one of the most common mistakes in C#.
            2. The two-character operators have no space in the middle, and the `=` always comes second: `>=` and `<=`, never `=>` or `> =`. (`=>` means something else in C#.)
            3. Compare like with like. Numbers can be compared with numbers, including an `int` with a `double`: `2 < 2.5` is true. Text can be compared with text using `==` and `!=`: `name == "Ayla"` is true only when the text matches exactly, letter for letter.
            4. Arithmetic is worked out before the comparison. In `gold - price >= 0`, the subtraction happens first, and then the answer is compared with 0.

            **Common mistakes:**

            - `bool isFull = health = 100;` has one equals sign where it needs two. It stores 100 in health and tries to put that number in a bool: **CS0029**: Cannot implicitly convert type 'int' to 'bool'. Write `health == 100`.
            - `"5" == 5` compares text with a number: **CS0019**: Operator '==' cannot be applied to operands of type 'string' and 'int'.
            - `<`, `>`, `<=` and `>=` only work on numbers, so `"apple" < "pear"` is CS0019 too.
            - `1 <= level <= 10` looks like maths, but C# works out `1 <= level` first, gets a bool, and then can't compare a bool with 10: CS0019 again. Checking that a value is between two others takes two comparisons joined together, which lesson 1.4.7 shows.
            """,
        UnderTheHood = """
            A comparison is worked out once, at the moment its line runs, and only the answer is kept. The variable doesn't remember the question:

            ```
            int gold = 12;
            bool canAfford = gold >= 10;
            gold = 3;
            Console.WriteLine(canAfford);
            ```

            This prints `True`. When the second line ran, gold was 12, so `canAfford` got `true`. Changing gold afterwards doesn't change `canAfford`, because it holds a value, not a rule. To get a fresh answer, do the comparison again after the change.

            Whole numbers always compare exactly. Numbers with a decimal point usually do too, but some, such as 0.1, can't be stored perfectly, so a sum like `0.1 + 0.2` comes out very slightly off, and comparing it with `==` can give false. Unit 1.10 explains why. Until then, use `==` with whole numbers and text, and `<` and `>` with doubles.
            """,
        Examples =
        [
            new WorkedExample(
                "Is the hero still standing?",
                """
                int health = 35;
                bool isAlive = health > 0;

                Console.WriteLine($"Health: {health}");
                Console.WriteLine($"Alive: {isAlive}");
                """,
                """
                This prints `Health: 35` and then `Alive: True`.

                `health > 0` asks whether 35 is greater than 0. It is, so the comparison gives `true`, and that goes into `isAlive`.

                **Try this:** set health to `0` and run it. 0 isn't greater than 0, so it prints `Alive: False`. Then try `-10`.
                """),
            new WorkedExample(
                "All six questions",
                """
                int level = 5;

                Console.WriteLine(level == 5);
                Console.WriteLine(level != 5);
                Console.WriteLine(level < 5);
                Console.WriteLine(level > 5);
                Console.WriteLine(level <= 5);
                Console.WriteLine(level >= 5);
                """,
                """
                This prints `True`, `False`, `False`, `False`, `True` and `True`, one per line.

                A comparison can go straight into WriteLine, which prints its answer. Look at the last four: `<` and `>` don't count the value itself, so 5 isn't less than 5 or greater than 5. `<=` and `>=` do count it, so both are true.

                **Try this:** change level to `6` and predict all six answers before you run it.
                """),
            new WorkedExample(
                "Gold and passwords",
                """
                int gold = 40;
                int swordPrice = 45;
                string password = "ember";
                string answer = "ember";

                Console.WriteLine($"Can afford the sword: {gold >= swordPrice}");
                Console.WriteLine($"Gold left after buying: {gold - swordPrice}");
                Console.WriteLine($"Password correct: {answer == password}");
                """,
                """
                This prints `Can afford the sword: False`, `Gold left after buying: -5` and `Password correct: True`.

                A comparison can go inside the braces of a `$"..."` string, just like arithmetic. The last line compares two strings: they hold exactly the same letters, so `==` gives true.

                **Try this:** change answer to `"Ember"`, with a capital E. The strings are no longer exactly the same, so it prints `False`. Lesson 1.4.9 shows how to compare text without caring about capitals.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 30;
                bool isHurt = health < 50;
                health = 90;
                Console.WriteLine(isHurt);
                """,
                "What does this print?",
                ["True", "False", "90", "An error, because health changed"],
                0,
                "isHurt got its answer when its line ran, while health was 30. Changing health afterwards doesn't change isHurt."),
            new PredictQuestion(
                """
                int level = 10;
                Console.WriteLine(level > 10);
                Console.WriteLine(level >= 10);
                """,
                "What does this print?",
                ["False, then True", "True, then True", "False, then False", "True, then False"],
                0,
                "10 isn't greater than 10, so > gives false. >= also counts being equal, so it gives true."),
            new PredictQuestion(
                """
                string door = "north";
                Console.WriteLine(door == "North");
                """,
                "What does this print?",
                ["False", "True", "north", "North"],
                0,
                "== compares text exactly, letter for letter, and capitals count: north and North aren't the same."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Still standing?",
                Prompt = """
                    Write a program with `health` set to `35`, and a bool `isAlive` that's set to `health > 0`. Print it like this:

                    ```text
                    Alive: True
                    ```
                    """,
                ExpectedOutput = "Alive: True",
                MustContain = [">"],
                MustNotContain = ["True\"", "= true"],
                Hint = "bool isAlive = health > 0; works out the answer and stores it. Then print it in a $\"...\" string.",
                Solution = """
                    int health = 35;
                    bool isAlive = health > 0;
                    Console.WriteLine($"Alive: {isAlive}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Enough gold?",
                Prompt = """
                    The hero has `25` gold and a potion costs `30`. Write a program that keeps both in variables, works out whether she can afford it with `>=`, and prints:

                    ```text
                    Gold: 25
                    Potion: 30
                    Can afford: False
                    ```
                    """,
                ExpectedOutput = "Gold: 25\nPotion: 30\nCan afford: False",
                MustContain = [">="],
                MustNotContain = ["False\""],
                Hint = "Having at least the price means gold >= potionPrice.",
                Solution = """
                    int gold = 25;
                    int potionPrice = 30;
                    bool canAfford = gold >= potionPrice;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Potion: {potionPrice}");
                    Console.WriteLine($"Can afford: {canAfford}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e3",
                Tier = ExerciseTier.Core,
                Title = "One equals sign too few",
                Prompt = "This program should check whether the hero's health is full, but it won't run: **CS0029**: Cannot implicitly convert type 'int' to 'bool'. Fix the comparison so it prints `Full health: False`.",
                StarterCode = """
                    int health = 85;
                    bool isFull = health = 100;
                    Console.WriteLine($"Full health: {isFull}");
                    """,
                ExpectedOutput = "Full health: False",
                MustContain = ["=="],
                Hint = "One = puts a value into a variable. Two == ask whether two values are equal.",
                Solution = """
                    int health = 85;
                    bool isFull = health == 100;
                    Console.WriteLine($"Full health: {isFull}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e4",
                Tier = ExerciseTier.Core,
                Title = "The password",
                Prompt = """
                    Write a program that asks `What's the password?`, reads the player's answer, and prints whether it's `ember`. The check types `ember`, so the output should be:

                    ```text
                    What's the password?
                    Correct: True
                    ```
                    """,
                ExpectedOutput = "What's the password?\nCorrect: True",
                Input = ["ember"],
                MustContain = ["=="],
                MustNotContain = ["True\""],
                Hint = "Read the answer with Console.ReadLine() ?? \"\", then compare it with \"ember\" using ==.",
                Solution = """
                    Console.WriteLine("What's the password?");
                    string answer = Console.ReadLine() ?? "";
                    bool isCorrect = answer == "ember";
                    Console.WriteLine($"Correct: {isCorrect}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: level checks",
                Prompt = """
                    Without looking back, write a program with `level` set to `7` that prints the answers to three questions, using a comparison for each:

                    ```text
                    Level 10 or more: False
                    Under level 10: True
                    Exactly level 7: True
                    ```
                    """,
                ExpectedOutput = "Level 10 or more: False\nUnder level 10: True\nExactly level 7: True",
                MustContain = [">=", "=="],
                MustNotContain = ["True\"", "False\""],
                Hint = "One comparison per line: >= for \"or more\", < for \"under\" and == for \"exactly\".",
                Solution = """
                    int level = 7;

                    Console.WriteLine($"Level 10 or more: {level >= 10}");
                    Console.WriteLine($"Under level 10: {level < 10}");
                    Console.WriteLine($"Exactly level 7: {level == 7}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "After the hit",
                Prompt = """
                    A wolf with `20` health takes a hit of `25`. Write a program that keeps both in variables, takes the hit off the wolf's health, and works out whether it's still standing, which means health above 0:

                    ```text
                    Wolf health: -5
                    Still standing: False
                    ```
                    """,
                ExpectedOutput = "Wolf health: -5\nStill standing: False",
                MustContain = [">"],
                MustNotContain = ["-5", "False\""],
                Hint = "Take the hit off with -=, and only then compare: the comparison has to see the new health.",
                Solution = """
                    int wolfHealth = 20;
                    int hit = 25;
                    wolfHealth -= hit;
                    bool isStanding = wolfHealth > 0;

                    Console.WriteLine($"Wolf health: {wolfHealth}");
                    Console.WriteLine($"Still standing: {isStanding}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ask again after the change",
                Prompt = """
                    This program decides whether the hero can afford a 20 gold shield before she sells her pelts for 15 gold, so its answer is out of date. Move one line so the comparison happens after the sale, and it prints:

                    ```text
                    Gold: 20
                    Can afford the shield: True
                    ```
                    """,
                StarterCode = """
                    int gold = 5;
                    bool canAfford = gold >= 20;
                    gold += 15;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Can afford the shield: {canAfford}");
                    """,
                ExpectedOutput = "Gold: 20\nCan afford the shield: True",
                MustContain = ["gold >= 20"],
                Hint = "A bool keeps the answer from the moment its line ran. Work it out after gold has changed.",
                Solution = """
                    int gold = 5;
                    gold += 15;
                    bool canAfford = gold >= 20;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Can afford the shield: {canAfford}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The fight report",
                Prompt = """
                    Write the report at the end of a fight. The hero has `50` health out of `120`. Her sword does `14` damage, and the wolf started with `40` health and took 3 hits. Keep each number in a variable, and work out every number and answer in the report from them. The wolf is defeated when its health is 0 or less:

                    ```text
                    Wolf health: -2
                    Wolf defeated: True
                    Hero health: 50/120
                    Hero below half health: True
                    ```
                    """,
                ExpectedOutput = "Wolf health: -2\nWolf defeated: True\nHero health: 50/120\nHero below half health: True",
                MustContain = ["<="],
                MustNotContain = ["-2", "True\""],
                Hint = "Take attack * 3 off the wolf's health. Half the hero's maximum health is maxHealth / 2, and a comparison can use it directly.",
                Solution = """
                    int heroHealth = 50;
                    int maxHealth = 120;
                    int attack = 14;
                    int wolfHealth = 40;

                    wolfHealth -= attack * 3;

                    Console.WriteLine($"Wolf health: {wolfHealth}");
                    Console.WriteLine($"Wolf defeated: {wolfHealth <= 0}");
                    Console.WriteLine($"Hero health: {heroHealth}/{maxHealth}");
                    Console.WriteLine($"Hero below half health: {heroHealth < maxHealth / 2}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.2.d1",
                Prompt = "A potion costs 10 gold and the hero has exactly 10. That should be enough, but this program prints `Can buy a potion: False`. Fix it so it prints `Can buy a potion: True`.",
                BrokenCode = """
                    int gold = 10;
                    int potionPrice = 10;
                    bool canBuy = gold > potionPrice;
                    Console.WriteLine($"Can buy a potion: {canBuy}");
                    """,
                ExpectedOutput = "Can buy a potion: True",
                Hint = "> means strictly more than, so 10 > 10 is false. Which operator also counts being equal?",
                Solution = """
                    int gold = 10;
                    int potionPrice = 10;
                    bool canBuy = gold >= potionPrice;
                    Console.WriteLine($"Can buy a potion: {canBuy}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a comparison operator give back?",
                null,
                ["A bool: true or false", "A number", "A string", "Nothing: it only prints"],
                0,
                "Every comparison answers a yes-or-no question, so it gives back a bool."),
            new QuizQuestion(
                "What's the difference between = and ==?",
                null,
                ["= puts a value into a variable; == asks whether two values are equal", "There's no difference", "== puts a value into a variable; = compares", "= is for numbers and == is for text"],
                0,
                "One equals sign stores a value. Two compare values and give true or false."),
            new QuizQuestion(
                "level is 10. Which of these is true?",
                null,
                ["level >= 10", "level > 10", "level < 10", "level != 10"],
                0,
                ">= counts being equal, so 10 >= 10 is true. 10 isn't more than 10 or less than 10, and it is equal to 10."),
            new QuizQuestion(
                "What happens with this line?",
                "bool same = \"5\" == 5;",
                ["Error CS0019: text can't be compared with a number", "same is true", "same is false", "It prints 5"],
                0,
                "\"5\" is a string and 5 is an int. C# won't compare values of such different types."),
            new QuizQuestion(
                "Why does `1 <= level <= 10` fail?",
                null,
                ["1 <= level gives a bool, and a bool can't be compared with 10", "C# has no <= operator", "level must be a double", "The numbers are the wrong way round"],
                0,
                "C# works out 1 <= level first. Its answer is true or false, and comparing that with 10 makes no sense, so it's CS0019."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.2.c1", "What are the six comparison operators?", "== equal, != not equal, < less than, > greater than, <= less than or equal, >= greater than or equal."),
            new RecapCard("1.4.2.c2", "What's the difference between = and ==?", "= puts a value into a variable. == compares two values and gives true or false."),
            new RecapCard("1.4.2.c3", "A bool is set from a comparison, then the numbers change. Does the bool change?", "No. It keeps the answer from when its line ran. Compare again to get a fresh answer."),
            new RecapCard("1.4.2.c4", "Can you compare text with < or >?", "No: that's CS0019. Text can be compared with == and !=."),
        ],
    };

    private static LessonContent IfOnlySometimes() => new()
    {
        LessonId = "1.4.3",
        Concept = """
            Until now, every program has run every one of its statements, from top to bottom. An **if statement** changes that: it runs some code only when its condition is true. When the condition is false, that code is skipped, and the program carries on after it.

            This is how a program makes a decision. Drink a potion only when you're badly hurt. Open the gate only when the password is right. Rent a room only if you can pay.

            You make decisions like this every day: if it's raining, take an umbrella. You check the sky, take the umbrella only if the answer is yes, and either way, you go out.

            **An if statement:**

            ```
            int health = 20;

            if (health < 30)
            {
                Console.WriteLine("You drink a potion.");
            }

            Console.WriteLine("You walk on.");
            ```

            ```text
            You drink a potion.
            You walk on.
            ```

            Change `health` to `80`, and the first line disappears: `80 < 30` is false, so the message is skipped. `You walk on.` is printed either way.

            **Piece by piece:**

            - `if` is a keyword. It starts the if statement.
            - `(health < 30)` is the condition, in round brackets. It's worked out to true or false.
            - The curly brackets, `{` and `}`, hold the code that runs only when the condition is true. Put each one on a line of its own, and start the lines between them four spaces in, as above. The next lesson explains them properly.
            - After the closing `}`, the program carries on as normal, whichever way the condition went.

            **Any condition will do.** A comparison works, and so does a bool variable on its own: `if (hasKey)` runs its code when `hasKey` is true. There's no need to write `if (hasKey == true)`: it asks the same question in a longer way.

            **One question at a time.** Several if statements in a row are separate decisions. Each one checks its own condition, so none, some or all of them can run.

            **Common mistakes:**

            - The condition must be a bool. `if (health)` is **CS0029**: Cannot implicitly convert type 'int' to 'bool'. A number isn't true or false in C#, so ask the question you mean: `if (health > 0)`.
            - `if (gold = 10)` has one equals sign, so it stores 10 instead of comparing, and that's CS0029 as well. Compare with `==`.
            - No semicolon after the round brackets. In `if (health < 30);` the `;` is a whole statement on its own, an empty one that does nothing, and that's all the if statement controls. The code in the curly brackets isn't part of it, so it always runs. The compiler only gives a warning: **CS0642**: Possible mistaken empty statement.
            """,
        UnderTheHood = """
            When an if statement runs, the computer first works out the condition. If the answer is true, it runs the code in the curly brackets. If it's false, it jumps straight past them to whatever comes after the `}`. None of the code inside runs, not even part of it.

            The code inside is still checked, though. The compiler reads all of your code before any of it runs, including code that won't run this time, so a typo inside an if statement stops the program even when the condition is false.

            What the compiler can't check is whether your decision is right. So test both ways: run the program with values that make the condition true, then change a value so it's false, and run it again. A program that has only been run one way has only been half tested.
            """,
        Examples =
        [
            new WorkedExample(
                "Drink a potion when you're hurt",
                """
                int health = 20;

                if (health < 30)
                {
                    Console.WriteLine("You're badly hurt. You drink a potion.");
                    health += 30;
                }

                Console.WriteLine($"Health: {health}");
                """,
                """
                This prints `You're badly hurt. You drink a potion.` and then `Health: 50`.

                `health < 30` is `20 < 30`, which is true, so both statements in the curly brackets run: the message, then 30 more health. The last line is outside the brackets, so it runs whatever happened.

                **Try this:** set health to `80`. The condition is false, both statements inside are skipped, and only `Health: 80` is printed.
                """),
            new WorkedExample(
                "A bool as the condition",
                """
                bool hasKey = true;

                Console.WriteLine("You reach the cellar door.");

                if (hasKey)
                {
                    Console.WriteLine("You unlock it with the iron key.");
                }

                Console.WriteLine("Cold air drifts up the steps.");
                """,
                """
                This prints all three lines. `hasKey` is already true or false, so it can be the condition just as it is.

                The first and last lines run every time. The middle one runs only when the hero has the key.

                **Try this:** set hasKey to `false`. The door message disappears, and the story jumps straight to the cold air.
                """),
            new WorkedExample(
                "Three separate questions",
                """
                int gold = 15;

                if (gold >= 1)
                {
                    Console.WriteLine("You can rent a room for 1 gold.");
                }

                if (gold >= 10)
                {
                    Console.WriteLine("You can buy a potion for 10 gold.");
                }

                if (gold >= 50)
                {
                    Console.WriteLine("You can buy a sword for 50 gold.");
                }
                """,
                """
                This prints the first two lines. Each if statement is its own decision: 15 is at least 1, and at least 10, but not at least 50.

                The three questions don't affect each other. Every one is checked, in order, and each prints its line only if its own answer is yes.

                **Try this:** set gold to `0`, then `60`, and predict the output each time before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 50;

                if (health < 30)
                {
                    Console.WriteLine("You drink a potion.");
                }

                Console.WriteLine("Onwards.");
                """,
                "What does this print?",
                ["Only Onwards.", "You drink a potion. and then Onwards.", "Only You drink a potion.", "Nothing"],
                0,
                "50 < 30 is false, so the code in the curly brackets is skipped. The last line is outside them, so it always runs."),
            new PredictQuestion(
                """
                int level = 12;

                if (level > 10)
                {
                    Console.WriteLine("The guards salute.");
                }

                if (level > 20)
                {
                    Console.WriteLine("The captain bows.");
                }
                """,
                "What does this print?",
                ["Only The guards salute.", "Both lines", "Only The captain bows.", "Nothing"],
                0,
                "Each if statement checks its own condition. 12 is more than 10 but not more than 20."),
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
                "The ; ends the if statement with an empty statement. The curly brackets below aren't part of it, so they always run. The compiler only warns, with CS0642."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Drink sooner",
                Prompt = """
                    This hero only drinks a potion when her health is below 30. Change the condition so she drinks when it's below 50. With health at 40, it should print:

                    ```text
                    You drink a potion.
                    You walk on.
                    ```
                    """,
                StarterCode = """
                    int health = 40;

                    if (health < 30)
                    {
                        Console.WriteLine("You drink a potion.");
                    }

                    Console.WriteLine("You walk on.");
                    """,
                ExpectedOutput = "You drink a potion.\nYou walk on.",
                MustContain = ["int health = 40;", "< 50"],
                Hint = "Only the number in the condition needs to change.",
                Solution = """
                    int health = 40;

                    if (health < 50)
                    {
                        Console.WriteLine("You drink a potion.");
                    }

                    Console.WriteLine("You walk on.");
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Shopping",
                Prompt = """
                    Write a program with `gold` set to `12`. If gold is at least `10`, print `You buy a potion.` Then, whatever happened, print `You leave the shop.`:

                    ```text
                    You buy a potion.
                    You leave the shop.
                    ```
                    """,
                ExpectedOutput = "You buy a potion.\nYou leave the shop.",
                MustContain = ["if (", ">="],
                Hint = "\"At least 10\" is gold >= 10. The last line goes after the closing }, so it always runs.",
                Solution = """
                    int gold = 12;

                    if (gold >= 10)
                    {
                        Console.WriteLine("You buy a potion.");
                    }

                    Console.WriteLine("You leave the shop.");
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Night falls",
                Prompt = """
                    Write a program with a bool `isNight` set to `true`. If it's night, print `Wolves howl in the dark.` Then always print `You make camp.`:

                    ```text
                    Wolves howl in the dark.
                    You make camp.
                    ```
                    """,
                ExpectedOutput = "Wolves howl in the dark.\nYou make camp.",
                MustContain = ["if (isNight)"],
                MustNotContain = ["== true"],
                Hint = "A bool can be the condition on its own: if (isNight).",
                Solution = """
                    bool isNight = true;

                    if (isNight)
                    {
                        Console.WriteLine("Wolves howl in the dark.");
                    }

                    Console.WriteLine("You make camp.");
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Accept the quest",
                Prompt = """
                    Write a program that asks `Will you help the miller?`, reads the player's answer, and prints `You accept the quest.` only if the answer is `yes`. Then it always prints `The miller nods.` The check types `yes`, so the output should be:

                    ```text
                    Will you help the miller?
                    You accept the quest.
                    The miller nods.
                    ```
                    """,
                ExpectedOutput = "Will you help the miller?\nYou accept the quest.\nThe miller nods.",
                Input = ["yes"],
                MustContain = ["if ("],
                Hint = "Read the answer into a string, then compare it with \"yes\" using == in the condition.",
                Solution = """
                    Console.WriteLine("Will you help the miller?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer == "yes")
                    {
                        Console.WriteLine("You accept the quest.");
                    }

                    Console.WriteLine("The miller nods.");
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the potion",
                Prompt = """
                    Without looking back, write a program with `health` set to `25`. If health is below `50`, print `You drink a potion.` and add `30` to health. Then print the health:

                    ```text
                    You drink a potion.
                    Health: 55
                    ```
                    """,
                ExpectedOutput = "You drink a potion.\nHealth: 55",
                MustContain = ["if ("],
                MustNotContain = ["55"],
                Hint = "Both the message and the += 30 go inside the curly brackets. The health is printed after them.",
                Solution = """
                    int health = 25;

                    if (health < 50)
                    {
                        Console.WriteLine("You drink a potion.");
                        health += 30;
                    }

                    Console.WriteLine($"Health: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Open areas",
                Prompt = """
                    Write a program with `level` set to `12` that prints which areas are open, using a separate if statement for each: the meadow opens at level 1, the forest at level 5, the caves at level 10 and the mountain at level 20:

                    ```text
                    The meadow is open.
                    The forest is open.
                    The caves are open.
                    ```
                    """,
                ExpectedOutput = "The meadow is open.\nThe forest is open.\nThe caves are open.",
                MustContain = ["if (", ">= 20"],
                Hint = "Four if statements, one after another, each with its own >= comparison. The mountain's line never prints at level 12, but it still needs its if statement.",
                Solution = """
                    int level = 12;

                    if (level >= 1)
                    {
                        Console.WriteLine("The meadow is open.");
                    }

                    if (level >= 5)
                    {
                        Console.WriteLine("The forest is open.");
                    }

                    if (level >= 10)
                    {
                        Console.WriteLine("The caves are open.");
                    }

                    if (level >= 20)
                    {
                        Console.WriteLine("The mountain is open.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The bridge toll",
                Prompt = """
                    Write a program that asks `How much gold do you have?`, reads a whole number with `int.Parse`, and prints `You can pay the toll.` if it's at least `5`. Then it always prints `The bridge creaks.` The check types `8`, so the output should be:

                    ```text
                    How much gold do you have?
                    You can pay the toll.
                    The bridge creaks.
                    ```
                    """,
                ExpectedOutput = "How much gold do you have?\nYou can pay the toll.\nThe bridge creaks.",
                Input = ["8"],
                MustContain = ["int.Parse(", "if ("],
                Hint = "Read the line, turn it into an int with int.Parse, then compare the int with 5.",
                Solution = """
                    Console.WriteLine("How much gold do you have?");
                    string text = Console.ReadLine() ?? "";
                    int gold = int.Parse(text);

                    if (gold >= 5)
                    {
                        Console.WriteLine("You can pay the toll.");
                    }

                    Console.WriteLine("The bridge creaks.");
                    """,
            },
            new Exercise
            {
                Id = "1.4.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The spike trap",
                Prompt = """
                    Write a program for a trap. The hero has `30` health and a bool `hasShield` that's `true`. The trap does `12` damage, kept in a variable. First print `A spike trap springs!` If she has a shield, print `Your shield takes some of the blow.` and take `5` off the damage. Then take the damage off her health and print both. Last, if her health is below `25`, print `You're badly hurt.`:

                    ```text
                    A spike trap springs!
                    Your shield takes some of the blow.
                    You take 7 damage. Health: 23
                    You're badly hurt.
                    ```
                    """,
                ExpectedOutput = "A spike trap springs!\nYour shield takes some of the blow.\nYou take 7 damage. Health: 23\nYou're badly hurt.",
                MustContain = ["if (hasShield)"],
                MustNotContain = ["23", "7 damage"],
                Hint = "Two if statements: one changes the damage before it's used, and one checks the health after the damage is taken.",
                Solution = """
                    int health = 30;
                    int damage = 12;
                    bool hasShield = true;

                    Console.WriteLine("A spike trap springs!");

                    if (hasShield)
                    {
                        Console.WriteLine("Your shield takes some of the blow.");
                        damage -= 5;
                    }

                    health -= damage;
                    Console.WriteLine($"You take {damage} damage. Health: {health}");

                    if (health < 25)
                    {
                        Console.WriteLine("You're badly hurt.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.3.d1",
                Prompt = """
                    With only 20 gold, the hero can't afford the 50 gold sword, but this program sells it to her anyway. The compiler gave a warning: **CS0642**: Possible mistaken empty statement. Fix it so it prints only:

                    ```text
                    You leave the smithy.
                    ```
                    """,
                BrokenCode = """
                    int gold = 20;

                    if (gold >= 50);
                    {
                        Console.WriteLine("You buy the sword.");
                    }

                    Console.WriteLine("You leave the smithy.");
                    """,
                ExpectedOutput = "You leave the smithy.",
                Hint = "Look at the end of the if line. Nothing goes between the condition's closing bracket and the {.",
                Solution = """
                    int gold = 20;

                    if (gold >= 50)
                    {
                        Console.WriteLine("You buy the sword.");
                    }

                    Console.WriteLine("You leave the smithy.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does an if statement do?",
                null,
                ["Runs some code only when its condition is true", "Runs some code over and over", "Stops the program when its condition is false", "Runs its code whether the condition is true or false"],
                0,
                "An if statement makes a decision: its code runs when the condition is true and is skipped when it's false."),
            new QuizQuestion(
                "What must the condition of an if statement be?",
                null,
                ["A bool: something that's true or false", "A number", "A string", "A variable called condition"],
                0,
                "The condition is a question with a true or false answer, such as a comparison or a bool variable."),
            new QuizQuestion(
                "What happens here?",
                "int health = 5;\nif (health)\n{\n    Console.WriteLine(\"Alive\");\n}",
                ["Error CS0029: an int isn't a bool", "It prints Alive", "Nothing is printed", "It prints 5"],
                0,
                "A number isn't true or false in C#. Ask the question you mean, such as health > 0."),
            new QuizQuestion(
                "What runs after an if statement's closing curly bracket?",
                null,
                ["The next statement, whichever way the condition went", "Nothing, if the condition was false", "The if statement again", "Only the code inside the curly brackets"],
                0,
                "The if statement only decides about its own code. Afterwards, the program carries on as normal."),
            new QuizQuestion(
                "Which is the clearest way to ask whether hasKey is true?",
                null,
                ["if (hasKey)", "if (hasKey == true)", "if (hasKey = true)", "if (hasKey != false)"],
                0,
                "hasKey is already true or false, so it can be the condition on its own. The others are longer, and if (hasKey = true) even changes hasKey."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.3.c1", "What does an if statement do?", "It runs the code in its curly brackets only when its condition is true, then the program carries on either way."),
            new RecapCard("1.4.3.c2", "Why is if (health) an error when health is an int?", "A condition must be a bool, and a number isn't true or false in C#: CS0029. Ask a question, like health > 0."),
            new RecapCard("1.4.3.c3", "What does a ; straight after if (...) do?", "It ends the if statement with an empty statement, so the code in the curly brackets always runs. The compiler warns: CS0642."),
        ],
    };

    private static LessonContent BlocksAndBraces() => new()
    {
        LessonId = "1.4.4",
        Concept = """
            In the last lesson, the curly brackets after `if` held the code that runs when the condition is true. Those curly brackets are called **braces**, and the statements between a pair of them make a **block**: a group of statements that act as one.

            A block lets one decision control several statements at once. When the hero drinks a potion, three things happen together: a message appears, her health goes up and a potion is used. Put them in one block, and they all happen or none of them do.

            Think of a block as a box. The if statement decides whether to open the box, and when it does, everything inside comes out together.

            **One decision, three statements:**

            ```
            int health = 20;
            int potions = 2;

            if (health < 30)
            {
                Console.WriteLine("You drink a potion.");
                health += 30;
                potions--;
            }

            Console.WriteLine($"Health: {health}, potions: {potions}");
            ```

            ```text
            You drink a potion.
            Health: 50, potions: 1
            ```

            **Braces come in pairs.** Every `{` needs a matching `}`. If one is missing, the compiler reports **CS1513**: } expected. It often only notices at the end of the file, so the error can point a long way from the real gap.

            **Indent what's inside.** **Indentation** is the spaces at the start of a line. Start each line inside a block four spaces further in than the braces, so you can see at a glance what belongs to what. People need it; the compiler ignores it completely. In C#, each brace usually goes on a line of its own, as in every example here.

            **Without braces, an if controls one statement.** C# lets you leave the braces out, but then the if statement controls only the single statement after it, whatever the indentation suggests:

            ```
            if (health < 30)
                Console.WriteLine("You drink a potion.");
                health += 30;
            ```

            Here `health += 30;` isn't part of the if statement, so it always runs. That's an easy bug to miss, so professional code puts braces round every if statement's code, even a single line. This course always does.

            **A block has its own variables.** A variable declared inside a block only exists inside it. The part of the code where a name can be used is its **scope**, and the scope of a variable declared in a block ends at that block's `}`. Using the variable after that is **CS0103**: The name 'title' does not exist in the current context.

            To use a value after the block, declare the variable before the if statement, and change it inside:

            ```
            int level = 12;
            string title = "Traveller";

            if (level >= 10)
            {
                title = "Veteran";
            }

            Console.WriteLine($"Welcome, {title}.");
            ```

            ```text
            Welcome, Veteran.
            ```

            **One name, one variable.** Code inside a block can use the variables from outside it, but it can't declare a new variable with the same name as one of them. Declaring `int health` inside the block above, when there's already a `health` outside, is **CS0136**.
            """,
        UnderTheHood = """
            The compiler doesn't use lines or spaces to work out what belongs to what: it reads the braces. Everything from a `{` to its matching `}` is one block, and to an if statement a whole block counts as one statement, the one it runs or skips. Without braces, the if statement gets just the next statement and nothing more, however the lines are indented.

            Because indentation means nothing to the compiler, code can look right and be wrong. Sharpen's Tidy my code, in the editor's menu, lays your code out by its braces, so it shows you what the compiler sees. If a line moves somewhere you didn't expect after tidying, the braces aren't where you think.

            Scope keeps names from getting in each other's way. When a block ends, the variables declared in it are finished with. Two blocks one after the other can even each declare a variable with the same name, because the first one's scope has ended before the second one's begins.
            """,
        Examples =
        [
            new WorkedExample(
                "A potion, three steps",
                """
                int health = 20;
                int potions = 2;

                if (health < 30)
                {
                    Console.WriteLine("You drink a potion.");
                    health += 30;
                    potions--;
                }

                Console.WriteLine($"Health: {health}, potions: {potions}");
                """,
                """
                This prints `You drink a potion.` and then `Health: 50, potions: 1`.

                The block holds three statements, and the condition decides about all of them together. Each line inside is indented four spaces, so it's easy to see they belong to the if statement.

                **Try this:** set health to `80`. None of the three statements run, and it prints `Health: 80, potions: 2`.
                """),
            new WorkedExample(
                "A value that outlives the block",
                """
                int level = 12;
                string title = "Traveller";

                if (level >= 10)
                {
                    title = "Veteran";
                }

                Console.WriteLine($"Welcome, {title}.");
                """,
                """
                This prints `Welcome, Veteran.`

                `title` is declared before the if statement, outside the block, so its scope is the whole program and it can be printed at the end. It starts as `Traveller`, and the block changes it only for heroes of level 10 or more.

                **Try this:** delete the line `string title = "Traveller";`, and write `string` in front of `title = "Veteran";` instead. Run it and read the error: `title` now only exists inside the block, so the last line can't see it.
                """),
            new WorkedExample(
                "The missing braces bug",
                """
                int gold = 5;

                if (gold >= 10)
                    Console.WriteLine("You buy a potion.");
                    gold -= 10;

                Console.WriteLine($"Gold: {gold}");
                """,
                """
                This prints `Gold: -5`. The hero can't afford the potion, and she pays for it anyway.

                Without braces, the if statement controls only `Console.WriteLine("You buy a potion.");`, so that line is skipped. `gold -= 10;` is indented as if it belonged too, but it doesn't, so it always runs.

                **Try this:** put braces round the two indented lines. Now both are skipped, and it prints `Gold: 5`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 80;
                int potions = 2;

                if (health < 30)
                {
                    Console.WriteLine("You drink a potion.");
                    health += 30;
                    potions--;
                }

                Console.WriteLine($"Health: {health}, potions: {potions}");
                """,
                "What does this print?",
                ["Only Health: 80, potions: 2", "You drink a potion. and then Health: 110, potions: 1", "Only Health: 110, potions: 1", "Nothing"],
                0,
                "80 < 30 is false, so the whole block is skipped: all three statements. Only the last line runs."),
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
                "Without braces, the if statement controls only the next statement. The second line is indented, but it isn't part of the if statement, so it always runs."),
            new PredictQuestion(
                """
                int level = 3;

                if (level >= 1)
                {
                    string rank = "Novice";
                }

                Console.WriteLine(rank);
                """,
                "What happens when you run this?",
                ["Error CS0103: rank only exists inside the block", "It prints Novice", "It prints nothing", "It prints rank"],
                0,
                "rank is declared inside the block, so its scope ends at the }. The last line is outside, where rank doesn't exist."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Add the braces",
                Prompt = """
                    The hero isn't hurt, so she shouldn't drink a potion, but she still gains health and loses a potion. Put braces round the three lines that belong to the if statement, so it prints:

                    ```text
                    Health: 80, potions: 2
                    ```
                    """,
                StarterCode = """
                    int health = 80;
                    int potions = 2;

                    if (health < 30)
                        Console.WriteLine("You drink a potion.");
                        health += 30;
                        potions--;

                    Console.WriteLine($"Health: {health}, potions: {potions}");
                    """,
                ExpectedOutput = "Health: 80, potions: 2",
                MustContain = ["{", "int health = 80;"],
                Hint = "Put a { on its own line after the if line, and a } on its own line after potions--;.",
                Solution = """
                    int health = 80;
                    int potions = 2;

                    if (health < 30)
                    {
                        Console.WriteLine("You drink a potion.");
                        health += 30;
                        potions--;
                    }

                    Console.WriteLine($"Health: {health}, potions: {potions}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Three things at once",
                Prompt = """
                    Write a program with `health` set to `15` and `potions` set to `3`. If health is below `40`, do three things in one block: print `You drink a potion.`, add `30` to health and take `1` from potions. Then print both:

                    ```text
                    You drink a potion.
                    Health: 45, potions: 2
                    ```
                    """,
                ExpectedOutput = "You drink a potion.\nHealth: 45, potions: 2",
                MustContain = ["if (", "{"],
                MustNotContain = ["45"],
                Hint = "All three statements go between the braces. The last line goes after the closing }.",
                Solution = """
                    int health = 15;
                    int potions = 3;

                    if (health < 40)
                    {
                        Console.WriteLine("You drink a potion.");
                        health += 30;
                        potions--;
                    }

                    Console.WriteLine($"Health: {health}, potions: {potions}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Out of scope",
                Prompt = "This program won't run: **CS0103**: The name 'title' does not exist in the current context. `title` is declared inside the block, so it's gone by the last line. Declare it before the if statement, starting as `Traveller`, and only change it inside the block, so it prints `Welcome, Veteran.`",
                StarterCode = """
                    int level = 12;

                    if (level >= 10)
                    {
                        string title = "Veteran";
                    }

                    Console.WriteLine($"Welcome, {title}.");
                    """,
                ExpectedOutput = "Welcome, Veteran.",
                MustContain = ["\"Traveller\""],
                Hint = "Move the declaration above the if statement, as string title = \"Traveller\";. Inside the block, write title = \"Veteran\"; with no string in front.",
                Solution = """
                    int level = 12;
                    string title = "Traveller";

                    if (level >= 10)
                    {
                        title = "Veteran";
                    }

                    Console.WriteLine($"Welcome, {title}.");
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A title of your own",
                Prompt = """
                    Write a program with `level` set to `4`, and a string `title` that starts as `Traveller`. If the level is `10` or more, change the title to `Veteran`. Then print the welcome. At level 4 it prints:

                    ```text
                    Welcome, Traveller.
                    ```
                    """,
                ExpectedOutput = "Welcome, Traveller.",
                MustContain = ["if (", "\"Veteran\""],
                Hint = "Declare title before the if statement, so it can still be used after the block.",
                Solution = """
                    int level = 4;
                    string title = "Traveller";

                    if (level >= 10)
                    {
                        title = "Veteran";
                    }

                    Console.WriteLine($"Welcome, {title}.");
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: buy the sword",
                Prompt = """
                    Without looking back, write a program where the hero has `60` gold and a bool `hasSword` that starts `false`. If she has at least `45` gold, do three things in one block: take `45` from her gold, set `hasSword` to `true` and print `You buy the sword.` Then print both variables:

                    ```text
                    You buy the sword.
                    Gold: 15
                    Has sword: True
                    ```
                    """,
                ExpectedOutput = "You buy the sword.\nGold: 15\nHas sword: True",
                MustContain = ["hasSword = true"],
                MustNotContain = ["15", "True\""],
                Hint = "Declare gold and hasSword before the if statement. Inside the block: gold -= 45;, hasSword = true; and the message.",
                Solution = """
                    int gold = 60;
                    bool hasSword = false;

                    if (gold >= 45)
                    {
                        gold -= 45;
                        hasSword = true;
                        Console.WriteLine("You buy the sword.");
                    }

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Has sword: {hasSword}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Find the missing brace",
                Prompt = """
                    This program won't run: **CS1513**: } expected. Add the missing brace in the right place, so `You move on.` is printed whether or not the hero has a lockpick. Without one, it prints:

                    ```text
                    The chest is locked.
                    You move on.
                    ```
                    """,
                StarterCode = """
                    bool hasLockpick = false;

                    Console.WriteLine("The chest is locked.");

                    if (hasLockpick)
                    {
                        Console.WriteLine("You pick the lock.");
                        Console.WriteLine("The chest creaks open.");

                    Console.WriteLine("You move on.");
                    """,
                ExpectedOutput = "The chest is locked.\nYou move on.",
                MustContain = ["bool hasLockpick = false;"],
                Hint = "Which lines belong to the lockpick? The block should end straight after them, before the line that always runs.",
                Solution = """
                    bool hasLockpick = false;

                    Console.WriteLine("The chest is locked.");

                    if (hasLockpick)
                    {
                        Console.WriteLine("You pick the lock.");
                        Console.WriteLine("The chest creaks open.");
                    }

                    Console.WriteLine("You move on.");
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Level up",
                Prompt = """
                    It takes `165` XP to reach level 2. Write a program where the hero is level `1` with `180` XP. If her XP is at least `165`, do three things in one block: add 1 to her level, take `165` off her XP and print `Level up!` Then print her level and the XP left over:

                    ```text
                    Level up!
                    Level 2, XP 15
                    ```
                    """,
                ExpectedOutput = "Level up!\nLevel 2, XP 15",
                MustContain = ["if ("],
                MustNotContain = ["Level 2"],
                Hint = "level++ adds 1, and xp -= 165 takes the cost off. Print the level and XP after the block, from the variables.",
                Solution = """
                    int level = 1;
                    int xp = 180;

                    if (xp >= 165)
                    {
                        level++;
                        xp -= 165;
                        Console.WriteLine("Level up!");
                    }

                    Console.WriteLine($"Level {level}, XP {xp}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A night at the inn",
                Prompt = """
                    A room at the inn costs `1` gold. Write a program where the hero has `7` gold, `40` health out of a maximum of `120`, and a bool `hasRested` that starts `false`. If she has at least 1 gold, do four things in one block: take the gold, set her health to the maximum, set `hasRested` to `true`, and print `You rent a room for 1 gold.` Then print her gold and health. Last, in a second if statement, print `You wake up refreshed.` if she rested:

                    ```text
                    You rent a room for 1 gold.
                    Gold: 6, health: 120/120
                    You wake up refreshed.
                    ```
                    """,
                ExpectedOutput = "You rent a room for 1 gold.\nGold: 6, health: 120/120\nYou wake up refreshed.",
                MustContain = ["if (hasRested)"],
                MustNotContain = ["Gold: 6", "120/120"],
                Hint = "Keep the maximum in its own variable, maxHealth, so health = maxHealth; fills her up. The second if statement only needs the bool.",
                Solution = """
                    int gold = 7;
                    int health = 40;
                    int maxHealth = 120;
                    bool hasRested = false;

                    if (gold >= 1)
                    {
                        gold -= 1;
                        health = maxHealth;
                        hasRested = true;
                        Console.WriteLine("You rent a room for 1 gold.");
                    }

                    Console.WriteLine($"Gold: {gold}, health: {health}/{maxHealth}");

                    if (hasRested)
                    {
                        Console.WriteLine("You wake up refreshed.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.4.d1",
                Prompt = """
                    This program won't run: **CS0136**. Inside the block, it declares a second variable called `health`, though there's already one outside. Fix the line so the potion adds 30 to the health that's already there, and it prints:

                    ```text
                    You drink a potion.
                    Health: 50
                    ```
                    """,
                BrokenCode = """
                    int health = 20;

                    if (health < 30)
                    {
                        Console.WriteLine("You drink a potion.");
                        int health = 50;
                    }

                    Console.WriteLine($"Health: {health}");
                    """,
                ExpectedOutput = "You drink a potion.\nHealth: 50",
                Hint = "Code inside the block can use the health from outside. Change it with +=, without int in front.",
                Solution = """
                    int health = 20;

                    if (health < 30)
                    {
                        Console.WriteLine("You drink a potion.");
                        health += 30;
                    }

                    Console.WriteLine($"Health: {health}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a block?",
                null,
                ["Statements grouped together inside braces, { and }", "One line of code", "A variable that can't change", "The condition of an if statement"],
                0,
                "A block is a group of statements between a pair of braces. An if statement runs or skips the whole block."),
            new QuizQuestion(
                "What does CS1513 mean?",
                null,
                ["A } is missing: braces come in pairs", "A ; is missing", "A variable is used outside its block", "The condition isn't a bool"],
                0,
                "CS1513 is \"} expected\". Every { needs a matching }."),
            new QuizQuestion(
                "How many statements does this if statement control?",
                "if (isNight)\n    Console.WriteLine(\"Wolves howl.\");\n    Console.WriteLine(\"You light a torch.\");",
                ["One: without braces, only the next statement", "Two: both indented lines", "None", "Every statement below it"],
                0,
                "Without braces, an if statement controls only the single statement after it. The compiler ignores indentation."),
            new QuizQuestion(
                "A variable is declared inside an if statement's block. Where can it be used?",
                null,
                ["Only inside that block: that's its scope", "Anywhere after it in the program", "Only before the if statement", "Anywhere at all"],
                0,
                "A variable's scope ends at the } of the block it was declared in. To use a value afterwards, declare it before the if statement."),
            new QuizQuestion(
                "Does the compiler care about indentation?",
                null,
                ["No. It's for people; the compiler reads the braces", "Yes: wrong indentation is an error", "Only inside blocks", "Only in if statements"],
                0,
                "Indentation shows people what belongs to what. The compiler works it out from the braces alone."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.4.c1", "What is a block?", "Statements grouped inside braces, { and }. An if statement runs or skips its whole block."),
            new RecapCard("1.4.4.c2", "What is a variable's scope?", "The part of the code where it can be used. A variable declared inside a block can only be used inside that block."),
            new RecapCard("1.4.4.c3", "Why put braces round an if statement's code even when it's one line?", "Without braces, an if statement controls only the next statement, whatever the indentation says, so bugs slip in easily."),
            new RecapCard("1.4.4.c4", "How do you use a value after an if statement's block?", "Declare the variable before the if statement, give it a starting value, and change it inside the block."),
        ],
    };

    private static LessonContent ElseOtherwise() => new()
    {
        LessonId = "1.4.5",
        Concept = """
            An if statement can have a second block, which runs when its condition is false. That block starts with **else**, which means "otherwise". With an else, exactly one of the two blocks runs, every time.

            Many decisions have two outcomes, and you want something to happen either way. You rent a room, or you sleep in the stable. The gate opens, or it stays shut.

            It's like a fork in a road: you take one path or the other, never both, and the two paths join up again further on.

            **An if statement with an else:**

            ```
            int gold = 0;

            if (gold >= 1)
            {
                Console.WriteLine("You rent a room for the night.");
            }
            else
            {
                Console.WriteLine("You sleep in the stable.");
            }

            Console.WriteLine("Morning comes.");
            ```

            ```text
            You sleep in the stable.
            Morning comes.
            ```

            Gold is 0, so `gold >= 1` is false. The first block is skipped and the else block runs. Then the program carries on after it, as always. With 5 gold, the first block would run instead, and the else block would be skipped.

            **Piece by piece:**

            - `else` comes straight after the closing brace of the if statement's block.
            - It has no condition of its own, and doesn't need one: it runs exactly when the if statement's condition was false.
            - It has its own block, in braces, indented like any other.

            **The rules:**

            1. Exactly one block runs: the first when the condition is true, the else block when it's false. Never both, and never neither.
            2. else never has a condition. To check another condition, use else if, in the next lesson.
            3. Nothing can come between the if statement's block and its else. An else with no if statement just before it is an error.

            **A value on every path.** A variable declared without a value can be given one in both blocks, and then used after them:

            ```
            int level = 12;
            string greeting;

            if (level >= 10)
            {
                greeting = "Welcome back, veteran.";
            }
            else
            {
                greeting = "Mind the wolves, newcomer.";
            }

            Console.WriteLine(greeting);
            ```

            The compiler checks every path through the code. If only one of the blocks gave `greeting` a value, it might have none when it's printed, and that's **CS0165**: Use of unassigned local variable 'greeting'.
            """,
        UnderTheHood = """
            The else block runs for every case the condition doesn't cover, so it helps to know what the opposite of a condition is. The opposite of `>=` is `<`, the opposite of `>` is `<=`, and the opposite of `==` is `!=`:

            ```text
            if (gold >= 10)       else means  gold < 10
            if (gold > 10)        else means  gold <= 10
            if (name == "Ayla")   else means  name != "Ayla"
            ```

            Mistakes at the edges are common. If the condition is `level > 10`, a hero who is exactly level 10 goes to the else block. When you test a decision, try the value right on the edge as well as one on each side of it.

            Underneath, an if statement with an else is two jumps. The computer works out the condition, and if it's false, jumps to the else block. Otherwise it runs the first block, then jumps past the else block. Both paths meet again on the line after it.
            """,
        Examples =
        [
            new WorkedExample(
                "Fights on or falls",
                """
                int health = 0;

                if (health > 0)
                {
                    Console.WriteLine("Ayla fights on.");
                }
                else
                {
                    Console.WriteLine("Ayla has fallen.");
                }
                """,
                """
                This prints `Ayla has fallen.`

                `health > 0` is `0 > 0`, which is false, so the first block is skipped and the else block runs. One of the two messages always prints, never both.

                **Try this:** set health to `1`. Now the condition is true, and only `Ayla fights on.` prints.
                """),
            new WorkedExample(
                "The password",
                """
                Console.WriteLine("The gatekeeper asks for the password.");
                string answer = Console.ReadLine() ?? "";

                if (answer == "ember")
                {
                    Console.WriteLine("The gate swings open.");
                }
                else
                {
                    Console.WriteLine("The gate stays shut.");
                }
                """,
                """
                Run it, type `ember`, and the gate swings open. Run it again and type anything else, and it stays shut.

                The else block catches every answer that isn't exactly `ember`: wrong words, an empty line, even `Ember` with a capital.

                **Try this:** change the password to one of your own.
                """),
            new WorkedExample(
                "Something happens either way",
                """
                int gold = 30;
                int shieldPrice = 45;

                if (gold >= shieldPrice)
                {
                    gold -= shieldPrice;
                    Console.WriteLine("You buy the shield.");
                }
                else
                {
                    Console.WriteLine($"You need {shieldPrice - gold} more gold.");
                }

                Console.WriteLine($"Gold: {gold}");
                """,
                """
                This prints `You need 15 more gold.` and then `Gold: 30`.

                The else block doesn't just say no: it works out how much more gold the hero needs, which is far more use to the player. Only the first block takes any gold, so here the gold is unchanged.

                **Try this:** set gold to `50`. Now she buys the shield, and the last line says `Gold: 5`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 3;

                if (gold >= 5)
                {
                    Console.WriteLine("You buy a torch.");
                }
                else
                {
                    Console.WriteLine("Torches cost 5 gold.");
                }
                """,
                "What does this print?",
                ["Torches cost 5 gold.", "You buy a torch.", "Both lines", "Nothing"],
                0,
                "3 >= 5 is false, so the else block runs instead of the first block."),
            new PredictQuestion(
                """
                int level = 10;

                if (level > 10)
                {
                    Console.WriteLine("Veteran");
                }
                else
                {
                    Console.WriteLine("Newcomer");
                }
                """,
                "What does this print?",
                ["Newcomer", "Veteran", "Veteran and then Newcomer", "Nothing"],
                0,
                "10 > 10 is false, so a hero who is exactly level 10 goes to the else block. To include level 10, the condition would need >=."),
            new PredictQuestion(
                """
                bool hasKey = true;

                if (hasKey)
                {
                    Console.WriteLine("The door opens.");
                }
                else
                {
                    Console.WriteLine("The door is locked.");
                }

                Console.WriteLine("A draught blows past.");
                """,
                "What does this print?",
                ["The door opens. and then A draught blows past.", "Only The door opens.", "The door is locked. and then A draught blows past.", "All three lines"],
                0,
                "hasKey is true, so the first block runs and the else block is skipped. The last line is after the if statement, so it always runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Or the stable",
                Prompt = """
                    This program only says something when the hero can pay. Add an else block that prints `You sleep in the stable.`, so with 0 gold it prints:

                    ```text
                    You sleep in the stable.
                    ```
                    """,
                StarterCode = """
                    int gold = 0;

                    if (gold >= 1)
                    {
                        Console.WriteLine("You rent a room for the night.");
                    }
                    """,
                ExpectedOutput = "You sleep in the stable.",
                MustContain = ["else", "int gold = 0;"],
                Hint = "Write else straight after the closing }, then a block of its own with the message in it.",
                Solution = """
                    int gold = 0;

                    if (gold >= 1)
                    {
                        Console.WriteLine("You rent a room for the night.");
                    }
                    else
                    {
                        Console.WriteLine("You sleep in the stable.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Night or day",
                Prompt = """
                    Write a program with a bool `isNight` set to `false`. If it's night, print `The stars are out.`, otherwise print `The sun is shining.`:

                    ```text
                    The sun is shining.
                    ```
                    """,
                ExpectedOutput = "The sun is shining.",
                MustContain = ["if (isNight)", "else"],
                Hint = "if (isNight) with one message in its block, then else with the other.",
                Solution = """
                    bool isNight = false;

                    if (isNight)
                    {
                        Console.WriteLine("The stars are out.");
                    }
                    else
                    {
                        Console.WriteLine("The sun is shining.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The password",
                Prompt = """
                    Write a program that asks `What's the password?` and reads the answer. If it's `ember`, print `The gate swings open.`, otherwise print `The gate stays shut.` The check types `ash`, so the output should be:

                    ```text
                    What's the password?
                    The gate stays shut.
                    ```
                    """,
                ExpectedOutput = "What's the password?\nThe gate stays shut.",
                Input = ["ash"],
                MustContain = ["else"],
                Hint = "Compare the answer with \"ember\" using ==. The else block covers every other answer.",
                Solution = """
                    Console.WriteLine("What's the password?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer == "ember")
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Not yet",
                Prompt = """
                    The fighters' guild only takes heroes of level 10 or more. Write a program with `level` set to `7`. If the level is high enough, print `The guild welcomes you.`, otherwise print how many more levels are needed, worked out from `level`:

                    ```text
                    Come back in 3 levels.
                    ```
                    """,
                ExpectedOutput = "Come back in 3 levels.",
                MustContain = ["else"],
                MustNotContain = ["3 levels"],
                Hint = "In the else block, 10 - level is how many levels are still needed. Put it in a $\"...\" string.",
                Solution = """
                    int level = 7;

                    if (level >= 10)
                    {
                        Console.WriteLine("The guild welcomes you.");
                    }
                    else
                    {
                        Console.WriteLine($"Come back in {10 - level} levels.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the shield",
                Prompt = """
                    Without looking back, write a program where the hero has `30` gold and a shield costs `45`. If she can afford it, take the price from her gold and print `You buy the shield.`, otherwise print how much more gold she needs. Then always print her gold:

                    ```text
                    You need 15 more gold.
                    Gold: 30
                    ```
                    """,
                ExpectedOutput = "You need 15 more gold.\nGold: 30",
                MustContain = ["else"],
                MustNotContain = ["15"],
                Hint = "Work out the gold still needed as shieldPrice - gold, inside the else block.",
                Solution = """
                    int gold = 30;
                    int shieldPrice = 45;

                    if (gold >= shieldPrice)
                    {
                        gold -= shieldPrice;
                        Console.WriteLine("You buy the shield.");
                    }
                    else
                    {
                        Console.WriteLine($"You need {shieldPrice - gold} more gold.");
                    }

                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "How many potions?",
                Prompt = """
                    Potions cost `10` gold each, and the hero has `35`. Write a program that asks `How many potions?`, reads a whole number with `int.Parse`, and works out the cost. If she can afford them, print `You buy 3 potions for 30 gold.`, with the real numbers; otherwise print `You can't afford 4 potions. They cost 40 gold.`, again with the real numbers. The check types `4`, so the output should be:

                    ```text
                    How many potions?
                    You can't afford 4 potions. They cost 40 gold.
                    ```
                    """,
                ExpectedOutput = "How many potions?\nYou can't afford 4 potions. They cost 40 gold.",
                Input = ["4"],
                MustContain = ["int.Parse(", "else"],
                MustNotContain = ["40 gold"],
                Hint = "Work out the cost as count * price before the if statement. She can afford it when the cost is no more than her gold: cost <= gold.",
                Solution = """
                    int gold = 35;
                    int price = 10;

                    Console.WriteLine("How many potions?");
                    string text = Console.ReadLine() ?? "";
                    int count = int.Parse(text);
                    int cost = count * price;

                    if (cost <= gold)
                    {
                        Console.WriteLine($"You buy {count} potions for {cost} gold.");
                    }
                    else
                    {
                        Console.WriteLine($"You can't afford {count} potions. They cost {cost} gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The troll's club",
                Prompt = """
                    Write a program where the hero has `50` health and a bool `hasArmour` set to `false`. A troll's club hits for `16`. If she has armour, it does half that and you print `Your armour turns half the blow: 8 damage.`; otherwise print `The troll's club hits you for 16 damage.` Use the real number of damage in both messages. Then take the damage off her health and print it:

                    ```text
                    The troll's club hits you for 16 damage.
                    Health: 34
                    ```
                    """,
                ExpectedOutput = "The troll's club hits you for 16 damage.\nHealth: 34",
                MustContain = ["if (hasArmour)", "else"],
                MustNotContain = ["34"],
                Hint = "Keep the hit in a variable. In the armour block, hit /= 2 halves it before it's printed. Take it off her health after the if statement, so it happens on both paths.",
                Solution = """
                    int health = 50;
                    int hit = 16;
                    bool hasArmour = false;

                    if (hasArmour)
                    {
                        hit /= 2;
                        Console.WriteLine($"Your armour turns half the blow: {hit} damage.");
                    }
                    else
                    {
                        Console.WriteLine($"The troll's club hits you for {hit} damage.");
                    }

                    health -= hit;
                    Console.WriteLine($"Health: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Defend or attack",
                Prompt = """
                    Write one moment of a fight. The hero has `41` health, and a wolf bites for `9`. Ask `Type defend or attack:` and read the answer. Store whether she's defending in a bool: `bool isDefending = answer == "defend";`.

                    If she's defending, the bite does 5 less damage and you print `You raise your shield. The bite does 4 damage.`; otherwise print `The wolf bites deep: 9 damage.`, with the real numbers. Take the damage off her health. Then, if her health is above 0, print `You stand firm with 37 health.`, with the real number, otherwise print `You fall.` The check types `defend`, so the output should be:

                    ```text
                    Type defend or attack:
                    You raise your shield. The bite does 4 damage.
                    You stand firm with 37 health.
                    ```
                    """,
                ExpectedOutput = "Type defend or attack:\nYou raise your shield. The bite does 4 damage.\nYou stand firm with 37 health.",
                Input = ["defend"],
                MustContain = ["bool isDefending", "else"],
                MustNotContain = ["37", "4 damage"],
                Hint = "Two if statements with an else each: the first decides the damage, the second looks at her health once the damage is taken.",
                Solution = """
                    int health = 41;
                    int bite = 9;

                    Console.WriteLine("Type defend or attack:");
                    string answer = Console.ReadLine() ?? "";
                    bool isDefending = answer == "defend";

                    if (isDefending)
                    {
                        bite -= 5;
                        Console.WriteLine($"You raise your shield. The bite does {bite} damage.");
                    }
                    else
                    {
                        Console.WriteLine($"The wolf bites deep: {bite} damage.");
                    }

                    health -= bite;

                    if (health > 0)
                    {
                        Console.WriteLine($"You stand firm with {health} health.");
                    }
                    else
                    {
                        Console.WriteLine("You fall.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.5.d1",
                Prompt = """
                    This program won't run: **CS0165**: Use of unassigned local variable 'title'. `title` only gets a value when the condition is true. Give it one on the other path too, with an else block that sets it to `Wanderer`, so it prints:

                    ```text
                    Wanderer Ayla
                    ```
                    """,
                BrokenCode = """
                    int level = 5;
                    string title;

                    if (level >= 10)
                    {
                        title = "Captain";
                    }

                    Console.WriteLine($"{title} Ayla");
                    """,
                ExpectedOutput = "Wanderer Ayla",
                Hint = "The compiler checks every path. On the path where level is below 10, nothing gives title a value.",
                Solution = """
                    int level = 5;
                    string title;

                    if (level >= 10)
                    {
                        title = "Captain";
                    }
                    else
                    {
                        title = "Wanderer";
                    }

                    Console.WriteLine($"{title} Ayla");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does an else block run?",
                null,
                ["When the if statement's condition is false", "When the condition is true", "Always, after the first block", "Only when there's an error"],
                0,
                "else means otherwise: its block runs exactly when the condition was false."),
            new QuizQuestion(
                "In an if statement with an else, how many of the two blocks run?",
                null,
                ["Exactly one", "Both", "None or one", "It depends on the indentation"],
                0,
                "The first block runs when the condition is true and the else block when it's false, so it's always exactly one."),
            new QuizQuestion(
                "What's wrong with this code?",
                "if (gold >= 1)\n{\n    Console.WriteLine(\"A room.\");\n}\nelse (gold < 1)\n{\n    Console.WriteLine(\"The stable.\");\n}",
                ["else can't have a condition", "Nothing", "The if line needs a semicolon", "else must come before if"],
                0,
                "else runs whenever the condition was false, so it never has a condition of its own."),
            new QuizQuestion(
                "The condition is level > 10. Which levels go to the else block?",
                null,
                ["10 and below", "Only levels below 10", "11 and above", "Only level 10"],
                0,
                "The opposite of > is <=, so the else block gets level 10 and everything below it."),
            new QuizQuestion(
                "What's the opposite of gold >= 10?",
                null,
                ["gold < 10", "gold <= 10", "gold > 10", "gold != 10"],
                0,
                "If gold isn't 10 or more, it must be less than 10. 10 itself belongs to the >= side."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.5.c1", "What does else do?", "It gives an if statement a second block, which runs when the condition is false. Exactly one of the two blocks runs."),
            new RecapCard("1.4.5.c2", "Does else have a condition?", "No. It runs exactly when the if statement's condition was false."),
            new RecapCard("1.4.5.c3", "What does CS0165 mean after an if statement?", "A variable is read on a path where it never got a value. Give it a value in both blocks, or a starting value."),
            new RecapCard("1.4.5.c4", "What's the opposite of gold >= 10? Of gold > 10?", "gold < 10, and gold <= 10."),
        ],
    };

    private static LessonContent ElseIfMoreThanTwoWays() => new()
    {
        LessonId = "1.4.6",
        Concept = """
            Some decisions have more than two outcomes. **else if** adds another condition to an if statement, checked only when the conditions before it were false. Chain several together, and the program picks one path out of many.

            A hero's health might be described in four ways: unhurt, wounded, badly hurt or fallen. A road might lead north, south, east or west. That's more than an if and an else can say.

            Think of a sorting office. Is this letter for the town? If not, is it for the north road? If not, the south road? Otherwise, it goes back to the sender. Each question is only asked when the answers before it were no.

            **A chain:**

            ```
            int health = 45;

            if (health >= 100)
            {
                Console.WriteLine("You're unhurt.");
            }
            else if (health >= 50)
            {
                Console.WriteLine("You're wounded.");
            }
            else if (health > 0)
            {
                Console.WriteLine("You're badly hurt.");
            }
            else
            {
                Console.WriteLine("You've fallen.");
            }
            ```

            ```text
            You're badly hurt.
            ```

            **How it runs.** The conditions are checked from the top. 45 isn't 100 or more, so the first block is skipped. It isn't 50 or more either. It is more than 0, so `You're badly hurt.` is printed, and the rest of the chain is skipped: the final else isn't even looked at.

            **The rules:**

            1. The first true condition wins. Only its block runs, even if a later condition would be true too.
            2. Each else if has its own condition in round brackets, and its own block.
            3. The final else is optional. It catches everything the conditions above it didn't. Without it, a chain might run no block at all.
            4. Order matters, so put the narrowest condition first. If `health > 0` came first, it would catch 45, but it would also catch 120, and the hero would never be unhurt.

            **Each check can rely on the ones before.** By the time `health >= 50` is checked, the program already knows health is below 100, or the first block would have run. So there's no need to write "below 100 and at least 50": the order says it for you.

            **Common mistake:** writing separate if statements when you mean one chain. Separate if statements are separate decisions, so a hero with 120 health would be unhurt, wounded and badly hurt, all at once. Use else if when only one answer should win.
            """,
        UnderTheHood = """
            C# has no special word for else if. It's an else whose block is another if statement, written on one line so the chain stays flat and easy to read. That's why only one block can run: the second if statement is only reached through the first one's else, the third only through the second one's else, and so on down.

            So when you read a chain, read it as a list of questions asked in order, stopping at the first yes.

            When you test a chain, test every path, including the final else, and try the values on the edges. For the health chain, that means 100 and 99, 50 and 49, 1 and 0. Edges are where chains go wrong: a `>` that should have been `>=` only shows up on the edge.
            """,
        Examples =
        [
            new WorkedExample(
                "Health in words",
                """
                int health = 45;

                if (health >= 100)
                {
                    Console.WriteLine("You're unhurt.");
                }
                else if (health >= 50)
                {
                    Console.WriteLine("You're wounded.");
                }
                else if (health > 0)
                {
                    Console.WriteLine("You're badly hurt.");
                }
                else
                {
                    Console.WriteLine("You've fallen.");
                }
                """,
                """
                This prints `You're badly hurt.`

                The chain asks its questions in order and stops at the first yes. 45 fails the first two and passes the third, so the third block runs and nothing after it is checked.

                **Try this:** run it with health at `120`, `60`, `1` and `0`, predicting the line each time. Each one reaches a different block.
                """),
            new WorkedExample(
                "Which way?",
                """
                Console.WriteLine("Which way: north, south, east or west?");
                string way = Console.ReadLine() ?? "";

                if (way == "north")
                {
                    Console.WriteLine("You climb towards the old watchtower.");
                }
                else if (way == "south")
                {
                    Console.WriteLine("You follow the river to the mill.");
                }
                else if (way == "east")
                {
                    Console.WriteLine("You walk into the market square.");
                }
                else if (way == "west")
                {
                    Console.WriteLine("You step into the dark of Ashwood.");
                }
                else
                {
                    Console.WriteLine("You can't go that way.");
                }
                """,
                """
                Run it and type a direction. Each else if compares the answer with a different word, and the final else answers everything else, including an empty line.

                Here the order doesn't matter, because the answer can only equal one of the words. It matters when the conditions overlap, as they do with numbers.

                **Try this:** add a fifth direction, `down`, with a message of your own.
                """),
            new WorkedExample(
                "When the order is wrong",
                """
                int level = 25;

                if (level >= 1)
                {
                    Console.WriteLine("Rank: Novice");
                }
                else if (level >= 10)
                {
                    Console.WriteLine("Rank: Adept");
                }
                else if (level >= 20)
                {
                    Console.WriteLine("Rank: Master");
                }
                """,
                """
                This prints `Rank: Novice`, for a level 25 hero. Every hero of level 1 or more is caught by the first condition, so the other two can never run.

                The fix is to ask the narrowest question first: `level >= 20`, then `level >= 10`, then `level >= 1`.

                **Try this:** reorder the chain, and check that level 25 is a Master, 12 an Adept and 3 a Novice.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 50;

                if (gold >= 100)
                {
                    Console.WriteLine("Rich");
                }
                else if (gold >= 50)
                {
                    Console.WriteLine("Comfortable");
                }
                else if (gold >= 10)
                {
                    Console.WriteLine("Getting by");
                }
                else
                {
                    Console.WriteLine("Penniless");
                }
                """,
                "What does this print?",
                ["Comfortable", "Comfortable, then Getting by", "Rich", "Getting by"],
                0,
                "50 >= 100 is false, and 50 >= 50 is true, so Comfortable is printed. The chain stops there, although 50 >= 10 is true as well."),
            new PredictQuestion(
                """
                int roll = 20;

                if (roll < 5)
                {
                    Console.WriteLine("A miss.");
                }
                else if (roll < 15)
                {
                    Console.WriteLine("A hit.");
                }
                """,
                "What does this print?",
                ["Nothing", "A hit.", "A miss.", "An error, because there's no else"],
                0,
                "Neither condition is true, and there's no final else, so no block runs. The final else is optional."),
            new PredictQuestion(
                """
                int health = 120;

                if (health >= 100)
                {
                    Console.WriteLine("Unhurt");
                }

                if (health >= 50)
                {
                    Console.WriteLine("Wounded");
                }
                """,
                "What does this print?",
                ["Unhurt, then Wounded", "Only Unhurt", "Only Wounded", "Nothing"],
                0,
                "These are two separate if statements, not a chain, so both conditions are checked and both are true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A middle path",
                Prompt = """
                    This program describes the hero as `Healthy` or `Hurt`. Add an else if between them, so that health from 25 up to 74 counts as `Wounded`. With health at 40 it should print:

                    ```text
                    Wounded
                    ```
                    """,
                StarterCode = """
                    int health = 40;

                    if (health >= 75)
                    {
                        Console.WriteLine("Healthy");
                    }
                    else
                    {
                        Console.WriteLine("Hurt");
                    }
                    """,
                ExpectedOutput = "Wounded",
                MustContain = ["else if (", "int health = 40;"],
                Hint = "Between the first block and the else, add else if (health >= 25) with its own block. It's only checked when health is below 75.",
                Solution = """
                    int health = 40;

                    if (health >= 75)
                    {
                        Console.WriteLine("Healthy");
                    }
                    else if (health >= 25)
                    {
                        Console.WriteLine("Wounded");
                    }
                    else
                    {
                        Console.WriteLine("Hurt");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The purse",
                Prompt = """
                    Write a program with `gold` set to `75` that describes the hero's purse: `Rich` for 100 or more, `Comfortable` for 50 or more, `Getting by` for 10 or more, and `Penniless` for anything less:

                    ```text
                    Comfortable
                    ```
                    """,
                ExpectedOutput = "Comfortable",
                MustContain = ["else if"],
                Hint = "Start with the biggest amount, >= 100, and work down. The final else catches anything under 10.",
                Solution = """
                    int gold = 75;

                    if (gold >= 100)
                    {
                        Console.WriteLine("Rich");
                    }
                    else if (gold >= 50)
                    {
                        Console.WriteLine("Comfortable");
                    }
                    else if (gold >= 10)
                    {
                        Console.WriteLine("Getting by");
                    }
                    else
                    {
                        Console.WriteLine("Penniless");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Which way?",
                Prompt = """
                    Write a program that asks `Which way?` and reads a direction. `north` prints `You climb towards the old watchtower.`, `south` prints `You follow the river to the mill.`, `east` prints `You walk into the market square.`, and anything else prints `You can't go that way.` The check types `east`, so the output should be:

                    ```text
                    Which way?
                    You walk into the market square.
                    ```
                    """,
                ExpectedOutput = "Which way?\nYou walk into the market square.",
                Input = ["east"],
                MustContain = ["else if"],
                Hint = "An if for north, an else if for south, another for east, and a final else for anything else.",
                Solution = """
                    Console.WriteLine("Which way?");
                    string way = Console.ReadLine() ?? "";

                    if (way == "north")
                    {
                        Console.WriteLine("You climb towards the old watchtower.");
                    }
                    else if (way == "south")
                    {
                        Console.WriteLine("You follow the river to the mill.");
                    }
                    else if (way == "east")
                    {
                        Console.WriteLine("You walk into the market square.");
                    }
                    else
                    {
                        Console.WriteLine("You can't go that way.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Time of day",
                Prompt = """
                    Write a program with `hour` set to `21`, which is 9 in the evening, that prints the time of day: `Night` before 6, `Morning` before 12, `Afternoon` before 18, `Evening` before 22, and `Night` again after that:

                    ```text
                    Evening
                    ```
                    """,
                ExpectedOutput = "Evening",
                MustContain = ["else if"],
                Hint = "Use < for each \"before\", in order from the earliest hour. Each check can rely on the earlier ones being false.",
                Solution = """
                    int hour = 21;

                    if (hour < 6)
                    {
                        Console.WriteLine("Night");
                    }
                    else if (hour < 12)
                    {
                        Console.WriteLine("Morning");
                    }
                    else if (hour < 18)
                    {
                        Console.WriteLine("Afternoon");
                    }
                    else if (hour < 22)
                    {
                        Console.WriteLine("Evening");
                    }
                    else
                    {
                        Console.WriteLine("Night");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: health in words",
                Prompt = """
                    Without looking back, write a chain that describes `health`, set to `30`: `Unhurt` for 100 or more, `Wounded` for 50 or more, `Badly hurt` for anything above 0, and `Fallen` otherwise:

                    ```text
                    Badly hurt
                    ```
                    """,
                ExpectedOutput = "Badly hurt",
                MustContain = ["else if"],
                Hint = "Narrowest first: >= 100, then >= 50, then > 0, then a final else.",
                Solution = """
                    int health = 30;

                    if (health >= 100)
                    {
                        Console.WriteLine("Unhurt");
                    }
                    else if (health >= 50)
                    {
                        Console.WriteLine("Wounded");
                    }
                    else if (health > 0)
                    {
                        Console.WriteLine("Badly hurt");
                    }
                    else
                    {
                        Console.WriteLine("Fallen");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Fix the order",
                Prompt = """
                    This program should give a level 25 hero the rank `Master`, but it says `Novice`, because the first condition catches everyone. Reorder the chain so it prints:

                    ```text
                    Rank: Master
                    ```
                    """,
                StarterCode = """
                    int level = 25;

                    if (level >= 1)
                    {
                        Console.WriteLine("Rank: Novice");
                    }
                    else if (level >= 10)
                    {
                        Console.WriteLine("Rank: Adept");
                    }
                    else if (level >= 20)
                    {
                        Console.WriteLine("Rank: Master");
                    }
                    """,
                ExpectedOutput = "Rank: Master",
                MustContain = ["int level = 25;", "else if"],
                Hint = "Ask the narrowest question first: level >= 20, then level >= 10, then level >= 1.",
                Solution = """
                    int level = 25;

                    if (level >= 20)
                    {
                        Console.WriteLine("Rank: Master");
                    }
                    else if (level >= 10)
                    {
                        Console.WriteLine("Rank: Adept");
                    }
                    else if (level >= 1)
                    {
                        Console.WriteLine("Rank: Novice");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The miller's reward",
                Prompt = """
                    The miller pays for every wolf you drive off. Write a program that asks `How many wolves did you drive off?`, reads a whole number with `int.Parse`, and prints the reward: 50 gold for 10 or more wolves, 20 gold for 5 to 9, 5 gold for 1 to 4, and `No wolves, no reward.` for anything less. The check types `7`, so the output should be:

                    ```text
                    How many wolves did you drive off?
                    The miller pays you 20 gold.
                    ```
                    """,
                ExpectedOutput = "How many wolves did you drive off?\nThe miller pays you 20 gold.",
                Input = ["7"],
                MustContain = ["int.Parse(", "else if"],
                Hint = "Start with the biggest reward, wolves >= 10, and work down. The final else catches 0 and below.",
                Solution = """
                    Console.WriteLine("How many wolves did you drive off?");
                    string text = Console.ReadLine() ?? "";
                    int wolves = int.Parse(text);

                    if (wolves >= 10)
                    {
                        Console.WriteLine("The miller pays you 50 gold.");
                    }
                    else if (wolves >= 5)
                    {
                        Console.WriteLine("The miller pays you 20 gold.");
                    }
                    else if (wolves >= 1)
                    {
                        Console.WriteLine("The miller pays you 5 gold.");
                    }
                    else
                    {
                        Console.WriteLine("No wolves, no reward.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Loot rarity",
                Prompt = """
                    When an enemy drops an item, a roll from 1 to 100 picks how rare it is. Write a program that asks `Roll (1 to 100):`, reads the roll, and prints its rarity: `Common` for 1 to 55, `Uncommon` for 56 to 85, `Rare` for 86 to 96 and `Epic` for 97 to 100. The check types `91`, so the output should be:

                    ```text
                    Roll (1 to 100):
                    Rarity: Rare
                    ```

                    Each condition can rely on the ones before it, so you only need one comparison on each line.
                    """,
                ExpectedOutput = "Roll (1 to 100):\nRarity: Rare",
                Input = ["91"],
                MustContain = ["else if", "<="],
                Hint = "Start from the bottom: roll <= 55 is Common. If that's false, roll <= 85 must mean 56 to 85, and so on. The final else is Epic.",
                Solution = """
                    Console.WriteLine("Roll (1 to 100):");
                    string text = Console.ReadLine() ?? "";
                    int roll = int.Parse(text);

                    if (roll <= 55)
                    {
                        Console.WriteLine("Rarity: Common");
                    }
                    else if (roll <= 85)
                    {
                        Console.WriteLine("Rarity: Uncommon");
                    }
                    else if (roll <= 96)
                    {
                        Console.WriteLine("Rarity: Rare");
                    }
                    else
                    {
                        Console.WriteLine("Rarity: Epic");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.6.d1",
                Prompt = """
                    This program should describe the hero's health in one word, but with 120 health it prints three. Join the if statements into one chain, so it prints only:

                    ```text
                    Unhurt
                    ```
                    """,
                BrokenCode = """
                    int health = 120;

                    if (health >= 100)
                    {
                        Console.WriteLine("Unhurt");
                    }

                    if (health >= 50)
                    {
                        Console.WriteLine("Wounded");
                    }

                    if (health > 0)
                    {
                        Console.WriteLine("Badly hurt");
                    }
                    """,
                ExpectedOutput = "Unhurt",
                Hint = "Separate if statements each make their own decision. Which word joins them into one chain, so only the first true one runs?",
                Solution = """
                    int health = 120;

                    if (health >= 100)
                    {
                        Console.WriteLine("Unhurt");
                    }
                    else if (health >= 50)
                    {
                        Console.WriteLine("Wounded");
                    }
                    else if (health > 0)
                    {
                        Console.WriteLine("Badly hurt");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In an if, else if, else chain, how many blocks run?",
                null,
                ["Exactly one", "Every block whose condition is true", "All of them", "None or one, even with a final else"],
                0,
                "The first true condition's block runs, or the final else's if none are true. With a final else, it's always exactly one."),
            new QuizQuestion(
                "What does this print?",
                "int health = 60;\nif (health >= 50)\n{\n    Console.WriteLine(\"Wounded\");\n}\nelse if (health >= 25)\n{\n    Console.WriteLine(\"Hurt\");\n}",
                ["Wounded", "Hurt", "Wounded, then Hurt", "Nothing"],
                0,
                "60 >= 50 is true, so the first block runs and the rest of the chain is skipped."),
            new QuizQuestion(
                "What is the final else in a chain for?",
                null,
                ["Everything the conditions above it didn't catch", "Checking the first condition again", "Running every block once more", "Nothing: it's required but does nothing"],
                0,
                "The final else runs when none of the conditions were true. It's optional, but it gives every case an answer."),
            new QuizQuestion(
                "Why does the order of a chain's conditions matter?",
                null,
                ["The first true condition wins, so a wide condition first can hide the ones after it", "C# checks the chain from the bottom up", "Only the last condition is checked", "It doesn't matter"],
                0,
                "A chain stops at the first yes. Put the narrowest condition first, so the wider ones only see what's left."),
            new QuizQuestion(
                "What is else if, really?",
                null,
                ["An else whose block is another if statement", "A keyword of its own, elseif", "Two if statements that both run", "An if that runs when every condition is true"],
                0,
                "C# has no special word for it: it's else followed by an if statement, written on one line."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.6.c1", "What does else if do?", "It adds another condition to an if statement, checked only when the conditions before it were false."),
            new RecapCard("1.4.6.c2", "In a chain, which block runs?", "Only the first one whose condition is true, or the final else if none are."),
            new RecapCard("1.4.6.c3", "How should you order the conditions in a chain?", "Narrowest first. Later conditions only see what the earlier ones let through."),
        ],
    };

    private static LessonContent AndOrNot() => new()
    {
        LessonId = "1.4.7",
        Concept = """
            Sometimes one question isn't enough. The guard lets you through if you're level 10 or more and you have a pass: that's two questions with one answer. A **logical operator** combines true and false values into one answer. C# has three:

            - `&&` means and. It's true only when both sides are true.
            - `||` means or. It's true when at least one side is true.
            - `!` means not. It turns true into false, and false into true.

            You use these words every day. You can go on the ride if you're tall enough and you have a ticket. You can pay with gold or with silver. Take a coat if it's not warm.

            **Two questions at once:**

            ```
            int level = 12;
            bool hasPass = true;

            if (level >= 10 && hasPass)
            {
                Console.WriteLine("The guard lets you through.");
            }
            else
            {
                Console.WriteLine("The guard blocks the way.");
            }
            ```

            ```text
            The guard lets you through.
            ```

            `level >= 10` is true and `hasPass` is true, so the whole condition is true. If either one were false, the guard would block the way.

            **Or.** `||` needs only one side to be true. `if (isOpen || knowsOwner)` lets the hero into the tavern when it's open, or when she knows the owner, or both.

            **Not.** `!` goes in front of a bool. `if (!hasTorch)` reads as "if not has torch", and runs its block when `hasTorch` is false.

            **Between two values.** A roll from 1 to 100 is two questions joined by and: `roll >= 1 && roll <= 100`. A roll outside that range is two questions joined by or: `roll < 1 || roll > 100`.

            **The rules:**

            1. Each side must be a whole question. `level >= 10 && <= 20` leaves the second comparison with nothing on its left: **CS1525**: Invalid expression term '<='. Write `level >= 10 && level <= 20`.
            2. They only work on bools. With two ints, `gold && level` is **CS0019**: Operator '&&' cannot be applied to operands of type 'int' and 'int', and `!gold` is **CS0023**.
            3. Write and and or doubled: `&&` and `||`. A single `&` or `|` means something slightly different, so use the doubled ones in conditions.
            4. When you mix `&&` and `||`, add round brackets to show what goes together: `(isOpen || knowsOwner) && gold >= 3`. Without brackets, `&&` is worked out before `||`, the way `*` comes before `+`, and that's easy to get wrong.
            5. To say "not" about a comparison, it's usually clearer to flip the comparison: `gold < 10` rather than `!(gold >= 10)`.
            """,
        UnderTheHood = """
            Here is every answer each operator can give:

            ```text
            true  && true    is true
            true  && false   is false
            false && true    is false
            false && false   is false

            true  || true    is true
            true  || false   is true
            false || true    is true
            false || false   is false

            !true    is false
            !false   is true
            ```

            C# works out the left side first, and stops as soon as the answer is certain. If the left side of `&&` is false, the whole thing must be false, so the right side isn't even looked at. If the left side of `||` is true, the whole thing must be true, so again the right side is skipped. Most of the time you won't notice, and lesson 1.12.6 shows when it matters.
            """,
        Examples =
        [
            new WorkedExample(
                "The guard's two questions",
                """
                int level = 12;
                bool hasPass = true;

                if (level >= 10 && hasPass)
                {
                    Console.WriteLine("The guard lets you through.");
                }
                else
                {
                    Console.WriteLine("The guard blocks the way.");
                }
                """,
                """
                This prints `The guard lets you through.`, because both sides of `&&` are true.

                The condition is one question made of two: is the level 10 or more, and does the hero have a pass? `&&` only says yes when both answers are yes.

                **Try this:** set hasPass to `false`, then set it back and set level to `8`. Either change is enough to block the way. Then change `&&` to `||` and try both again.
                """),
            new WorkedExample(
                "In range or not",
                """
                int roll = 140;

                if (roll >= 1 && roll <= 100)
                {
                    Console.WriteLine($"You rolled {roll}.");
                }
                else
                {
                    Console.WriteLine("Rolls go from 1 to 100.");
                }

                if (roll < 1 || roll > 100)
                {
                    Console.WriteLine("That roll doesn't count.");
                }
                """,
                """
                This prints `Rolls go from 1 to 100.` and then `That roll doesn't count.`

                The first condition asks whether the roll is inside the range: at least 1 and at most 100. 140 fails the second half, so the whole thing is false. The second condition asks whether it's outside: below 1 or above 100. 140 is above 100, which is enough.

                **Try this:** set roll to `100`, then `0`. Edges again: 100 is inside, 0 is outside.
                """),
            new WorkedExample(
                "Not, and brackets",
                """
                bool hasTorch = false;
                bool isOpen = true;
                bool knowsOwner = false;
                int gold = 4;

                if (!hasTorch)
                {
                    Console.WriteLine("It's too dark to read the sign.");
                }

                if ((isOpen || knowsOwner) && gold >= 3)
                {
                    Console.WriteLine("You buy a bowl of stew.");
                }
                """,
                """
                This prints both lines.

                `!hasTorch` is true when `hasTorch` is false. The second condition says: the tavern must be open or the hero must know the owner, and either way she needs 3 gold. The brackets make sure the `||` is worked out first, as one question.

                **Try this:** set gold to `2`. The stew line disappears, whatever the other two bools say.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 8;
                bool hasPass = true;

                if (level >= 10 && hasPass)
                {
                    Console.WriteLine("You may pass.");
                }
                else
                {
                    Console.WriteLine("Turn back.");
                }
                """,
                "What does this print?",
                ["Turn back.", "You may pass.", "Both lines", "Nothing"],
                0,
                "&& needs both sides to be true. level >= 10 is false, so the whole condition is false."),
            new PredictQuestion(
                """
                bool isNight = false;
                Console.WriteLine(!isNight);
                """,
                "What does this print?",
                ["True", "False", "!False", "Nothing"],
                0,
                "! turns false into true."),
            new PredictQuestion(
                """
                int gold = 0;
                bool hasCoupon = true;
                Console.WriteLine(gold >= 5 || hasCoupon);
                """,
                "What does this print?",
                ["True", "False", "0", "An error: you can't print a condition"],
                0,
                "|| needs only one side to be true. gold >= 5 is false, but hasCoupon is true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Both questions",
                Prompt = """
                    The guard should only let through heroes who are level 10 or more and have a pass, but this program only checks the level. Add `&& hasPass` to the condition, so a hero with no pass is stopped:

                    ```text
                    The guard blocks the way.
                    ```
                    """,
                StarterCode = """
                    int level = 12;
                    bool hasPass = false;

                    if (level >= 10)
                    {
                        Console.WriteLine("The guard lets you through.");
                    }
                    else
                    {
                        Console.WriteLine("The guard blocks the way.");
                    }
                    """,
                ExpectedOutput = "The guard blocks the way.",
                MustContain = ["&&", "bool hasPass = false;", "int level = 12;"],
                Hint = "The condition becomes level >= 10 && hasPass.",
                Solution = """
                    int level = 12;
                    bool hasPass = false;

                    if (level >= 10 && hasPass)
                    {
                        Console.WriteLine("The guard lets you through.");
                    }
                    else
                    {
                        Console.WriteLine("The guard blocks the way.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The tavern",
                Prompt = """
                    Write a program with two bools: `isOpen` is `false` and `knowsOwner` is `true`. If the tavern is open or the hero knows the owner, print `You step into the warm tavern.`, otherwise print `The door is barred.`:

                    ```text
                    You step into the warm tavern.
                    ```
                    """,
                ExpectedOutput = "You step into the warm tavern.",
                MustContain = ["||"],
                Hint = "Either one being true is enough, so join them with ||.",
                Solution = """
                    bool isOpen = false;
                    bool knowsOwner = true;

                    if (isOpen || knowsOwner)
                    {
                        Console.WriteLine("You step into the warm tavern.");
                    }
                    else
                    {
                        Console.WriteLine("The door is barred.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e3",
                Tier = ExerciseTier.Core,
                Title = "In the dark",
                Prompt = """
                    Write a program with a bool `hasTorch` set to `false`. Using `!`, print `It's too dark to see.` if the hero has no torch. Then always print `You turn back.`:

                    ```text
                    It's too dark to see.
                    You turn back.
                    ```
                    """,
                ExpectedOutput = "It's too dark to see.\nYou turn back.",
                MustContain = ["!hasTorch"],
                Hint = "if (!hasTorch) runs its block when hasTorch is false.",
                Solution = """
                    bool hasTorch = false;

                    if (!hasTorch)
                    {
                        Console.WriteLine("It's too dark to see.");
                    }

                    Console.WriteLine("You turn back.");
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Pick a door",
                Prompt = """
                    Write a program that asks `Pick a door from 1 to 3:` and reads a whole number with `int.Parse`. If it's from 1 to 3, print `You open door 2.`, with the number typed; otherwise print `There's no door 5.`, again with the number typed. Use `&&` to check both ends. The check types `5`, so the output should be:

                    ```text
                    Pick a door from 1 to 3:
                    There's no door 5.
                    ```
                    """,
                ExpectedOutput = "Pick a door from 1 to 3:\nThere's no door 5.",
                Input = ["5"],
                MustContain = ["&&", "int.Parse("],
                MustNotContain = ["door 5"],
                Hint = "door >= 1 && door <= 3 is true only for 1, 2 and 3.",
                Solution = """
                    Console.WriteLine("Pick a door from 1 to 3:");
                    string text = Console.ReadLine() ?? "";
                    int door = int.Parse(text);

                    if (door >= 1 && door <= 3)
                    {
                        Console.WriteLine($"You open door {door}.");
                    }
                    else
                    {
                        Console.WriteLine($"There's no door {door}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the sword",
                Prompt = """
                    Without looking back, write a program for the smith, who only sells his sword to heroes of level 5 or more with at least 50 gold. The hero is level `6` with `40` gold. Print `You buy the sword.` or `You can't buy the sword yet.`:

                    ```text
                    You can't buy the sword yet.
                    ```
                    """,
                ExpectedOutput = "You can't buy the sword yet.",
                MustContain = ["&&", "else"],
                Hint = "Both things must be true, so it's level >= 5 && gold >= 50.",
                Solution = """
                    int level = 6;
                    int gold = 40;

                    if (level >= 5 && gold >= 50)
                    {
                        Console.WriteLine("You buy the sword.");
                    }
                    else
                    {
                        Console.WriteLine("You can't buy the sword yet.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Finish each question",
                Prompt = """
                    This program won't run: **CS1525**: Invalid expression term '<='. Fix the condition so it checks that the level is from 10 to 20, and it prints:

                    ```text
                    The forest is the right place for you.
                    ```
                    """,
                StarterCode = """
                    int level = 14;

                    if (level >= 10 && <= 20)
                    {
                        Console.WriteLine("The forest is the right place for you.");
                    }
                    else
                    {
                        Console.WriteLine("Try somewhere else.");
                    }
                    """,
                ExpectedOutput = "The forest is the right place for you.",
                MustContain = ["level <= 20", "int level = 14;"],
                Hint = "Each side of && must be a whole comparison, with something on both sides of its operator.",
                Solution = """
                    int level = 14;

                    if (level >= 10 && level <= 20)
                    {
                        Console.WriteLine("The forest is the right place for you.");
                    }
                    else
                    {
                        Console.WriteLine("Try somewhere else.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Yes or y",
                Prompt = """
                    Write a program that asks `Will you join the hunt?` and reads the answer. If it's `yes` or `y`, print `You grab your bow.`, otherwise print `You stay by the fire.` The check types `y`, so the output should be:

                    ```text
                    Will you join the hunt?
                    You grab your bow.
                    ```
                    """,
                ExpectedOutput = "Will you join the hunt?\nYou grab your bow.",
                Input = ["y"],
                MustContain = ["||"],
                Hint = "Two whole comparisons joined by ||: answer == \"yes\" || answer == \"y\".",
                Solution = """
                    Console.WriteLine("Will you join the hunt?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer == "yes" || answer == "y")
                    {
                        Console.WriteLine("You grab your bow.");
                    }
                    else
                    {
                        Console.WriteLine("You stay by the fire.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fight or flee",
                Prompt = """
                    Write a program that decides what the hero does when a fight goes badly. She has `18` health, and two bools say what else is true: `hasPotion` is `false` and `isBoss` is `false`. Use one chain:

                    - If her health is below 30 and she has a potion, print `You drink your potion.`
                    - Otherwise, if her health is below 30 and the enemy isn't a boss, print `You flee into the trees.`
                    - Otherwise, if her health is below 30, print `There's no escape. You fight on.`
                    - Otherwise, print `You stand your ground.`

                    ```text
                    You flee into the trees.
                    ```
                    """,
                ExpectedOutput = "You flee into the trees.",
                MustContain = ["&&", "!isBoss", "else if"],
                Hint = "The second condition is health < 30 && !isBoss. The chain only reaches it when the first one was false.",
                Solution = """
                    int health = 18;
                    bool hasPotion = false;
                    bool isBoss = false;

                    if (health < 30 && hasPotion)
                    {
                        Console.WriteLine("You drink your potion.");
                    }
                    else if (health < 30 && !isBoss)
                    {
                        Console.WriteLine("You flee into the trees.");
                    }
                    else if (health < 30)
                    {
                        Console.WriteLine("There's no escape. You fight on.");
                    }
                    else
                    {
                        Console.WriteLine("You stand your ground.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.7.d1",
                Prompt = """
                    The guard should only let in heroes who are level 10 or more and have a pass. A level 3 hero with a pass walks straight in. Fix the condition so it prints:

                    ```text
                    The guard blocks the way.
                    ```
                    """,
                BrokenCode = """
                    int level = 3;
                    bool hasPass = true;

                    if (level >= 10 || hasPass)
                    {
                        Console.WriteLine("The guard lets you through.");
                    }
                    else
                    {
                        Console.WriteLine("The guard blocks the way.");
                    }
                    """,
                ExpectedOutput = "The guard blocks the way.",
                Hint = "|| is true when either side is true, so the pass alone is enough. Which operator needs both?",
                Solution = """
                    int level = 3;
                    bool hasPass = true;

                    if (level >= 10 && hasPass)
                    {
                        Console.WriteLine("The guard lets you through.");
                    }
                    else
                    {
                        Console.WriteLine("The guard blocks the way.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When is a && b true?",
                null,
                ["Only when both a and b are true", "When at least one of them is true", "When both are false", "Always"],
                0,
                "&& means and: both sides must be true."),
            new QuizQuestion(
                "When is a || b true?",
                null,
                ["When at least one of a and b is true", "Only when both are true", "Only when both are false", "Never"],
                0,
                "|| means or: one true side is enough, and two are fine too."),
            new QuizQuestion(
                "What does this print?",
                "bool isLocked = true;\nConsole.WriteLine(!isLocked);",
                ["False", "True", "!True", "An error"],
                0,
                "! turns true into false."),
            new QuizQuestion(
                "Which condition checks that level is from 10 to 20?",
                null,
                ["level >= 10 && level <= 20", "level >= 10 || level <= 20", "10 <= level <= 20", "level >= 10 && <= 20"],
                0,
                "Two whole comparisons joined by &&. With ||, every level would pass, and the last two don't compile."),
            new QuizQuestion(
                "What happens here?",
                "int gold = 5;\nint level = 3;\nif (gold && level)\n{\n    Console.WriteLine(\"Ready\");\n}",
                ["Error CS0019: && only works on bools", "It prints Ready, because both are above 0", "Nothing is printed", "It prints 8"],
                0,
                "Numbers aren't true or false in C#, so && can't combine them. Ask whole questions, such as gold > 0 && level > 0."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.7.c1", "What do &&, || and ! mean?", "And (both sides true), or (at least one side true) and not (turns true into false and false into true)."),
            new RecapCard("1.4.7.c2", "How do you check that roll is from 1 to 100?", "roll >= 1 && roll <= 100: two whole comparisons joined by &&."),
            new RecapCard("1.4.7.c3", "When you mix && and || in one condition, what should you add?", "Round brackets, to show what goes together. Without them, && is worked out before ||."),
        ],
    };

    private static LessonContent CheckingWhatThePlayerTyped() => new()
    {
        LessonId = "1.4.8",
        Concept = """
            When `int.Parse` is given text that isn't a whole number, such as `twelve` or an empty line, it can't do its job, so it stops the program with an exception (lesson 1.3.5). **TryParse** does the same job without crashing. It tries to parse the text, and gives back a bool: `true` if it worked, `false` if it didn't. Your program can then decide what to do, with an if statement.

            Players type all sorts: `12`, `twelve`, `12 gold`, or nothing at all. A game shouldn't fall over because of a typo. It should say "that's not a number" and carry on.

            Think of a ticket machine that checks your coin. If the coin is good, a green light comes on and a ticket drops into the tray. If it isn't, a red light comes on and the tray stays empty. TryParse's bool is the light, and the number is what lands in the tray.

            **TryParse in a program:**

            ```
            Console.WriteLine("How much gold will you offer?");
            string text = Console.ReadLine() ?? "";

            if (int.TryParse(text, out int gold))
            {
                Console.WriteLine($"You offer {gold} gold.");
            }
            else
            {
                Console.WriteLine("That isn't a number.");
            }
            ```

            Type `25`, and it prints `You offer 25 gold.` Type `lots`, and it prints `That isn't a number.` instead of crashing.

            **Piece by piece:**

            - `int.TryParse` is like `int.Parse`, but it tries instead of insisting.
            - `text` is the text to read, just as with Parse.
            - `out int gold` declares a new int variable, `gold`, right there in the brackets. The word **out** means the method fills this variable in. TryParse gives back the bool, so this is how it hands back the number as well.
            - The whole `int.TryParse(...)` is a bool, so it can be the condition of an if statement.

            **What counts as a number.** Digits, with a `-` or `+` in front if you like, and spaces before or after are fine: ` 42 ` gives 42. `3.5`, `12 gold`, `1,000`, `twelve` and an empty line all give false, and so does a number too big for an int, which is anything over 2,147,483,647.

            **When it fails, the number is 0.** TryParse always fills in its out variable, and when the text isn't a number it puts 0 there. So use the number only when TryParse said true.

            **Keeping the answer.** The bool can be stored like any other: `bool isNumber = int.TryParse(text, out int gold);`. Then `isNumber` and `gold` can both be used on the lines below, which helps when there's more to check, such as `isNumber && gold > 0`.

            **Common mistakes:**

            - Leaving out `out`: `int.TryParse(text, gold)` is **CS1620**: Argument 2 must be passed with the 'out' keyword.
            - Using a name twice. `out int gold` declares a variable just as `int gold;` does, so a second `out int gold` further down is **CS0128**: A local variable named 'gold' is already defined in this scope. Give each one its own name.

            **Parse or TryParse?** Use TryParse for anything a player types. Parse is fine for text your own program made, which you know is a number.
            """,
        UnderTheHood = """
            Usually, values go into a method through its brackets, and one value comes back. out turns that round for one variable: the method is handed the variable itself, and must put a value in it before it finishes. That's why `gold` always has a value after the TryParse line, whatever was typed: the compiler knows TryParse fills it in.

            You'll also meet an older way to write it, where the variable is declared first and out only names it:

            ```
            string text = "15";
            int gold;

            if (int.TryParse(text, out gold))
            {
                Console.WriteLine(gold);
            }
            ```

            Both work the same. Declaring the variable inside the brackets, `out int gold`, is shorter, and it's how modern C# is written.

            A variable declared in an if statement's condition belongs to the code around the if statement, not to its block. That's why a second `out int gold` in the same part of the program clashes with the first.

            TryParse exists for other types too, such as `double`, and lesson 1.11.5 shows them. Lesson 1.13.4 shows how to write methods with out of your own.
            """,
        Examples =
        [
            new WorkedExample(
                "Offer some gold",
                """
                Console.WriteLine("How much gold will you offer?");
                string text = Console.ReadLine() ?? "";

                if (int.TryParse(text, out int gold))
                {
                    Console.WriteLine($"You offer {gold} gold.");
                }
                else
                {
                    Console.WriteLine("That isn't a number.");
                }
                """,
                """
                Run it and type `25`: TryParse gives back true and fills `gold` with 25, so the first block runs. Run it again and type `lots`: TryParse gives back false, and the else block runs instead. Either way, nothing crashes.

                `gold` is only used in the first block, where it's sure to hold the number that was typed.

                **Try this:** type ` 7 `, with spaces round it, then `7.5`, then `-3`. Predict which ones count as whole numbers before you try.
                """),
            new WorkedExample(
                "Checking the number too",
                """
                Console.WriteLine("Which door: 1, 2 or 3?");
                string text = Console.ReadLine() ?? "";
                bool isNumber = int.TryParse(text, out int door);

                if (isNumber && door >= 1 && door <= 3)
                {
                    Console.WriteLine($"You open door {door}.");
                }
                else
                {
                    Console.WriteLine("Pick 1, 2 or 3.");
                }
                """,
                """
                Here TryParse's answer is kept in `isNumber`, and the condition asks three things at once: is it a number, is it at least 1, and is it at most 3?

                Typing `2` opens door 2. Typing `4` is a number, but not one of the doors, and typing `two` isn't a number at all. Both get `Pick 1, 2 or 3.`

                **Try this:** add a fourth door, by changing the 3 in the condition and both messages.
                """),
            new WorkedExample(
                "One answer for each problem",
                """
                int gold = 35;
                int price = 10;

                Console.WriteLine("How many potions?");
                string text = Console.ReadLine() ?? "";

                if (!int.TryParse(text, out int count))
                {
                    Console.WriteLine("Please type a number.");
                }
                else if (count < 1)
                {
                    Console.WriteLine("You buy nothing.");
                }
                else if (count * price > gold)
                {
                    Console.WriteLine($"{count} potions cost {count * price} gold. You have {gold}.");
                }
                else
                {
                    gold -= count * price;
                    Console.WriteLine($"You buy {count} potions. Gold left: {gold}.");
                }
                """,
                """
                The chain deals with each problem in turn. `!` turns TryParse's answer round, so the first block runs when the text isn't a number. After that, the chain knows `count` holds a real number, and checks it isn't too small, then that the hero can pay for it.

                Type `3` to buy three potions, `9` to be told they cost 90 gold, `0` to buy nothing, and `many` to be asked for a number.

                **Try this:** change the price to `12`, and work out the biggest number of potions she can afford before you test it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                bool isNumber = int.TryParse("42", out int number);
                Console.WriteLine($"{isNumber} {number}");
                """,
                "What does this print?",
                ["True 42", "42", "True", "False 0"],
                0,
                "\"42\" is a whole number, so TryParse gives back true and fills number with 42."),
            new PredictQuestion(
                """
                bool isNumber = int.TryParse("forty", out int number);
                Console.WriteLine($"{isNumber} {number}");
                """,
                "What does this print?",
                ["False 0", "True 40", "An exception stops the program", "False forty"],
                0,
                "TryParse never crashes. \"forty\" isn't made of digits, so it gives back false and puts 0 in number."),
            new PredictQuestion(
                """
                bool isNumber = int.TryParse("3.5", out int number);
                Console.WriteLine($"{isNumber} {number}");
                """,
                "What does this print?",
                ["False 0", "True 3", "True 4", "True 3.5"],
                0,
                "An int is a whole number, so text with a decimal point doesn't count. TryParse gives back false and number is 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.8.e1",
                Tier = ExerciseTier.Core,
                Title = "No more crashes",
                Prompt = """
                    This program crashes when the player types something that isn't a whole number. Change it to use `int.TryParse`, with an else block that prints `Arrows come in whole numbers.` The check types `lots`, so the output should be:

                    ```text
                    How many arrows?
                    Arrows come in whole numbers.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("How many arrows?");
                    string text = Console.ReadLine() ?? "";
                    int arrows = int.Parse(text);
                    Console.WriteLine($"You pack {arrows} arrows.");
                    """,
                ExpectedOutput = "How many arrows?\nArrows come in whole numbers.",
                Input = ["lots"],
                MustContain = ["int.TryParse(", "else"],
                Hint = "if (int.TryParse(text, out int arrows)) replaces the int.Parse line. The message about packing goes in its block.",
                Solution = """
                    Console.WriteLine("How many arrows?");
                    string text = Console.ReadLine() ?? "";

                    if (int.TryParse(text, out int arrows))
                    {
                        Console.WriteLine($"You pack {arrows} arrows.");
                    }
                    else
                    {
                        Console.WriteLine("Arrows come in whole numbers.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Make an offer",
                Prompt = """
                    Write a program that asks `How much gold will you offer?` If the answer is a whole number, print `You offer 25 gold.`, with the number typed; otherwise print `That isn't a number.` The check types `25`, so the output should be:

                    ```text
                    How much gold will you offer?
                    You offer 25 gold.
                    ```
                    """,
                ExpectedOutput = "How much gold will you offer?\nYou offer 25 gold.",
                Input = ["25"],
                MustContain = ["int.TryParse("],
                MustNotContain = ["25"],
                Hint = "if (int.TryParse(text, out int gold)), then use gold in the first block.",
                Solution = """
                    Console.WriteLine("How much gold will you offer?");
                    string text = Console.ReadLine() ?? "";

                    if (int.TryParse(text, out int gold))
                    {
                        Console.WriteLine($"You offer {gold} gold.");
                    }
                    else
                    {
                        Console.WriteLine("That isn't a number.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e3",
                Tier = ExerciseTier.Core,
                Title = "The scribe",
                Prompt = """
                    A scribe writes down each hero's level. Write a program that asks `What level are you?` If the answer is a whole number, print `Level 12 noted.`, with the number typed; otherwise print `The scribe can't read that.` The check types `twelve`, so the output should be:

                    ```text
                    What level are you?
                    The scribe can't read that.
                    ```
                    """,
                ExpectedOutput = "What level are you?\nThe scribe can't read that.",
                Input = ["twelve"],
                MustContain = ["int.TryParse(", "out int"],
                Hint = "The else block runs when TryParse gives back false.",
                Solution = """
                    Console.WriteLine("What level are you?");
                    string text = Console.ReadLine() ?? "";

                    if (int.TryParse(text, out int level))
                    {
                        Console.WriteLine($"Level {level} noted.");
                    }
                    else
                    {
                        Console.WriteLine("The scribe can't read that.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Out is missing",
                Prompt = """
                    This program won't run: **CS1620**: Argument 2 must be passed with the 'out' keyword. Fix the TryParse line, so that when the check types `8`, the output is:

                    ```text
                    How many hours will you rest?
                    You rest for 8 hours.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("How many hours will you rest?");
                    string text = Console.ReadLine() ?? "";
                    int hours = 0;

                    if (int.TryParse(text, hours))
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                    }
                    else
                    {
                        Console.WriteLine("Hours are whole numbers.");
                    }
                    """,
                ExpectedOutput = "How many hours will you rest?\nYou rest for 8 hours.",
                Input = ["8"],
                MustContain = ["out "],
                Hint = "TryParse has to be told it may fill hours in. Put out in front of it.",
                Solution = """
                    Console.WriteLine("How many hours will you rest?");
                    string text = Console.ReadLine() ?? "";
                    int hours = 0;

                    if (int.TryParse(text, out hours))
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                    }
                    else
                    {
                        Console.WriteLine("Hours are whole numbers.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: pick a door",
                Prompt = """
                    Without looking back, write a program that asks `Which door: 1, 2 or 3?`, reads the answer with TryParse, and prints `You open door 2.`, with the number, only if it's a number from 1 to 3. Anything else prints `Pick 1, 2 or 3.` The check types `4`, so the output should be:

                    ```text
                    Which door: 1, 2 or 3?
                    Pick 1, 2 or 3.
                    ```
                    """,
                ExpectedOutput = "Which door: 1, 2 or 3?\nPick 1, 2 or 3.",
                Input = ["4"],
                MustContain = ["int.TryParse(", "&&"],
                Hint = "Keep TryParse's answer in a bool, then ask three things at once with &&: it's a number, it's at least 1, and it's at most 3.",
                Solution = """
                    Console.WriteLine("Which door: 1, 2 or 3?");
                    string text = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(text, out int door);

                    if (isNumber && door >= 1 && door <= 3)
                    {
                        Console.WriteLine($"You open door {door}.");
                    }
                    else
                    {
                        Console.WriteLine("Pick 1, 2 or 3.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Buying arrows",
                Prompt = """
                    Arrows cost `2` gold each, and the hero has `15`. Write a program that asks `How many arrows?` and answers with one chain:

                    - Not a number: `Please type a number.`
                    - Less than 1: `You buy nothing.`
                    - Costs more than her gold: `9 arrows cost 18 gold. You have 15.`, with the real numbers.
                    - Otherwise: take the cost from her gold and print `You buy 5 arrows. Gold left: 5.`, with the real numbers.

                    The check types `9`, so the output should be:

                    ```text
                    How many arrows?
                    9 arrows cost 18 gold. You have 15.
                    ```
                    """,
                ExpectedOutput = "How many arrows?\n9 arrows cost 18 gold. You have 15.",
                Input = ["9"],
                MustContain = ["int.TryParse(", "else if"],
                MustNotContain = ["18"],
                Hint = "Start the chain with if (!int.TryParse(text, out int count)). The other checks come after it as else if, where count is sure to be a number.",
                Solution = """
                    int gold = 15;
                    int price = 2;

                    Console.WriteLine("How many arrows?");
                    string text = Console.ReadLine() ?? "";

                    if (!int.TryParse(text, out int count))
                    {
                        Console.WriteLine("Please type a number.");
                    }
                    else if (count < 1)
                    {
                        Console.WriteLine("You buy nothing.");
                    }
                    else if (count * price > gold)
                    {
                        Console.WriteLine($"{count} arrows cost {count * price} gold. You have {gold}.");
                    }
                    else
                    {
                        gold -= count * price;
                        Console.WriteLine($"You buy {count} arrows. Gold left: {gold}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two numbers, two names",
                Prompt = """
                    This program reads the hero's attack and the wolf's armour, but the second TryParse line was copied from the first and still says `attack`. The compiler reports **CS0128**: A local variable named 'attack' is already defined in this scope. Fix the second line so it reads the armour. The check types `14` and then `5`, so the output should be:

                    ```text
                    Attack:
                    Armour:
                    Damage: 9
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Attack:");
                    string attackText = Console.ReadLine() ?? "";
                    bool attackOk = int.TryParse(attackText, out int attack);

                    Console.WriteLine("Armour:");
                    string armourText = Console.ReadLine() ?? "";
                    bool armourOk = int.TryParse(armourText, out int attack);

                    if (attackOk && armourOk)
                    {
                        Console.WriteLine($"Damage: {attack - armour}");
                    }
                    else
                    {
                        Console.WriteLine("Both must be whole numbers.");
                    }
                    """,
                ExpectedOutput = "Attack:\nArmour:\nDamage: 9",
                Input = ["14", "5"],
                MustContain = ["out int armour"],
                Hint = "Each out variable needs its own name. The second one should be out int armour.",
                Solution = """
                    Console.WriteLine("Attack:");
                    string attackText = Console.ReadLine() ?? "";
                    bool attackOk = int.TryParse(attackText, out int attack);

                    Console.WriteLine("Armour:");
                    string armourText = Console.ReadLine() ?? "";
                    bool armourOk = int.TryParse(armourText, out int armour);

                    if (attackOk && armourOk)
                    {
                        Console.WriteLine($"Damage: {attack - armour}");
                    }
                    else
                    {
                        Console.WriteLine("Both must be whole numbers.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Haggling",
                Prompt = """
                    The merchant wants `40` gold for a lantern. Write a program that asks `Your offer?` and answers with one chain:

                    - Not a number: `The merchant frowns at your nonsense.`
                    - 40 or more: `Deal! The lantern is yours.`
                    - 30 to 39: `Meet me at 35, and it's yours.`
                    - 1 to 29: `You insult me!`
                    - Anything else: `Nothing is free here.`

                    The check types `32`, so the output should be:

                    ```text
                    Your offer?
                    Meet me at 35, and it's yours.
                    ```
                    """,
                ExpectedOutput = "Your offer?\nMeet me at 35, and it's yours.",
                Input = ["32"],
                MustContain = ["int.TryParse(", "else if"],
                Hint = "Put the TryParse check first, with !, then the offers from the biggest down. The final else catches 0 and below.",
                Solution = """
                    Console.WriteLine("Your offer?");
                    string text = Console.ReadLine() ?? "";

                    if (!int.TryParse(text, out int offer))
                    {
                        Console.WriteLine("The merchant frowns at your nonsense.");
                    }
                    else if (offer >= 40)
                    {
                        Console.WriteLine("Deal! The lantern is yours.");
                    }
                    else if (offer >= 30)
                    {
                        Console.WriteLine("Meet me at 35, and it's yours.");
                    }
                    else if (offer >= 1)
                    {
                        Console.WriteLine("You insult me!");
                    }
                    else
                    {
                        Console.WriteLine("Nothing is free here.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.8.d1",
                Prompt = """
                    This program ignores TryParse's answer. When the player types `many`, it prints `You offer 0 gold.`, which isn't what they meant at all. Use TryParse's answer in an if statement, so that when the check types `many`, the output is:

                    ```text
                    How much gold will you offer?
                    That isn't a number.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("How much gold will you offer?");
                    string text = Console.ReadLine() ?? "";
                    int.TryParse(text, out int gold);
                    Console.WriteLine($"You offer {gold} gold.");
                    """,
                ExpectedOutput = "How much gold will you offer?\nThat isn't a number.",
                Input = ["many"],
                Hint = "TryParse gives back true or false, and here nothing looks at it. Make it the condition of an if statement, with an else.",
                Solution = """
                    Console.WriteLine("How much gold will you offer?");
                    string text = Console.ReadLine() ?? "";

                    if (int.TryParse(text, out int gold))
                    {
                        Console.WriteLine($"You offer {gold} gold.");
                    }
                    else
                    {
                        Console.WriteLine("That isn't a number.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does int.TryParse give back?",
                null,
                ["true or false, with the number handed back through its out variable", "The number, or a crash", "A string", "Nothing at all"],
                0,
                "TryParse's own answer is a bool saying whether it worked. The number comes back through the out variable."),
            new QuizQuestion(
                "What does out do in int.TryParse(text, out int gold)?",
                null,
                ["It lets TryParse fill in the variable gold", "It prints gold", "It makes gold a string", "It stops the program if the text is wrong"],
                0,
                "out means the method fills that variable in. out int gold declares gold there and then, ready to be filled."),
            new QuizQuestion(
                "What's in number after this line?",
                "bool isNumber = int.TryParse(\"abc\", out int number);",
                ["0", "abc", "Nothing: the program crashes", "-1"],
                0,
                "When the text isn't a whole number, TryParse gives back false and puts 0 in the out variable."),
            new QuizQuestion(
                "Which of these does int.TryParse accept as a whole number?",
                null,
                ["-15", "15.0", "fifteen", "1,500"],
                0,
                "A minus sign in front is fine. A decimal point, letters or a comma make it fail."),
            new QuizQuestion(
                "What does CS1620 mean here?",
                "int.TryParse(text, gold)",
                ["out is missing in front of gold", "gold isn't a number", "text is empty", "TryParse doesn't exist"],
                0,
                "TryParse fills its second value in, and C# insists you say so with out."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.8.c1", "What does int.TryParse(text, out int n) do?", "Tries to turn text into a whole number without crashing. It gives back true or false, and when it's true, n holds the number."),
            new RecapCard("1.4.8.c2", "What does out mean?", "The method fills in that variable. It's how TryParse hands back the number as well as the bool."),
            new RecapCard("1.4.8.c3", "What's in the out variable when TryParse fails?", "0. Only use the number when TryParse gave back true."),
            new RecapCard("1.4.8.c4", "When should you use TryParse instead of Parse?", "For anything a player types. Parse crashes on text that isn't a number; TryParse lets you deal with it."),
        ],
    };

    private static LessonContent ComparingText() => new()
    {
        LessonId = "1.4.9",
        Concept = """
            `==` compares text exactly, character by character, and capital letters count: `"Ember" == "ember"` is false. When a player might type `YES`, `Yes` or `yes`, and all three should count, turn the text into one case first, then compare.

            Players type in all sorts of ways. A password check that turns away `Ember` when the password is `ember` feels broken to the player, even though the computer is doing exactly what it was told.

            **Upper case** means capital letters, such as A, B and C. **Lower case** means small letters, such as a, b and c. To the computer, `A` and `a` are as different as `A` and `B`. A person reading a list of names would treat AYLA and Ayla as the same name, but only because they know it is. The computer sees different characters, so you have to tell it to ignore the capitals.

            **Two methods change the case:**

            - `ToUpper()` gives back a copy of the text in upper case: `"Ayla".ToUpper()` is `"AYLA"`.
            - `ToLower()` gives back a copy in lower case: `"Ayla".ToLower()` is `"ayla"`.

            **Comparing without caring about capitals:**

            ```
            string answer = "EMBER";

            if (answer.ToLower() == "ember")
            {
                Console.WriteLine("The gate swings open.");
            }
            ```

            ```text
            The gate swings open.
            ```

            **Piece by piece:**

            - `answer.ToLower()` uses the ToLower method that belongs to the text in `answer`, the way `Console.WriteLine` uses the WriteLine that belongs to the console.
            - The brackets are empty, because ToLower needs nothing else to do its job. They still have to be there.
            - It gives back new text, `"ember"`, which is compared with `"ember"`: true.

            **The original doesn't change.** `answer.ToLower()` makes a lower-case copy; `answer` itself still holds `EMBER`. To keep the copy, store it: `string word = answer.ToLower();`.

            **A pattern to remember.** Read what the player typed, keep a lower-case copy, and compare that with lower-case text:

            ```
            Console.WriteLine("Which way?");
            string typed = Console.ReadLine() ?? "";
            string way = typed.ToLower();
            ```

            **Common mistakes:**

            - Comparing with text that has capitals in it: `answer.ToLower() == "Ember"` can never be true, because the left side never has any.
            - Forgetting the brackets. `string loud = name.ToUpper;` is **CS0428**: Cannot convert method group 'ToUpper' to non-delegate type 'string'. That's the compiler's way of saying you named the method but didn't use it.
            - Spaces count too: ` yes`, with a space in front, isn't `yes`. Lesson 1.9.2 shows how to trim spaces off.
            """,
        UnderTheHood = """
            `==` checks two strings character by character: they must be the same length, with the same characters in the same order. The computer stores each character as a number, and `A` and `a` have different numbers, which is why capitals matter.

            Text can't be changed once it's made. ToUpper and ToLower never touch the text they're used on: they build new text and give it back. That's why `name.ToUpper();` on a line of its own does nothing useful. The new text is made, nothing keeps it, and it's thrown away. Unit 1.9 has many more methods like these, and they all work the same way.

            ToUpper and ToLower follow the language settings of the device they run on. For English that makes no difference, but in a few languages, such as Turkish, capital and small letters pair up differently. Lesson 1.9.7 shows a way to compare text that ignores capitals and gives the same answer on every device.
            """,
        Examples =
        [
            new WorkedExample(
                "Capitals count",
                """
                string password = "ember";
                string typed = "Ember";

                Console.WriteLine(typed == password);
                Console.WriteLine(typed.ToLower() == password);
                """,
                """
                This prints `False` and then `True`.

                The first comparison fails because of one capital E. The second compares a lower-case copy, `"ember"`, with the password, and they match.

                **Try this:** set typed to `"EMBER"`, then `"eMbEr"`. The second line stays `True` for both.
                """),
            new WorkedExample(
                "Loud and quiet",
                """
                string name = "Ayla";

                Console.WriteLine(name.ToUpper());
                Console.WriteLine(name.ToLower());
                Console.WriteLine(name);
                """,
                """
                This prints `AYLA`, `ayla` and `Ayla`.

                Each method gives back a new copy of the text, which WriteLine prints. The last line shows that `name` itself never changed.

                **Try this:** put `name.ToUpper()` in a `$"..."` string, to print `AYLA HAS ARRIVED!`.
                """),
            new WorkedExample(
                "Directions in any case",
                """
                Console.WriteLine("Which way? north or south");
                string typed = Console.ReadLine() ?? "";
                string way = typed.ToLower();

                if (way == "north")
                {
                    Console.WriteLine("You climb towards the watchtower.");
                }
                else if (way == "south")
                {
                    Console.WriteLine("You follow the river to the mill.");
                }
                else
                {
                    Console.WriteLine("You can't go that way.");
                }
                """,
                """
                Run it and type `North`, `NORTH` or `north`: all three reach the watchtower. `way` is a lower-case copy of what was typed, so it's compared with lower-case words.

                Keeping both `typed` and `way` means the program can still show exactly what the player typed, if it wants to.

                **Try this:** change the last message to `$"You can't go {typed}."`, then run it and type `Up`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Yes" == "yes");
                """,
                "What does this print?",
                ["False", "True", "Yes", "An error"],
                0,
                "== compares text exactly, and Y and y are different characters."),
            new PredictQuestion(
                """
                string name = "bram";
                name.ToUpper();
                Console.WriteLine(name);
                """,
                "What does this print?",
                ["bram", "BRAM", "Bram", "An error"],
                0,
                "ToUpper gives back a new string, but nothing keeps it. name still holds bram."),
            new PredictQuestion(
                """
                string typed = "NORTH";
                Console.WriteLine(typed.ToLower() == "North");
                """,
                "What does this print?",
                ["False", "True", "north", "An error"],
                0,
                "typed.ToLower() is north, all lower case, and North has a capital N, so they aren't equal."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Any capitals",
                Prompt = """
                    The password is `ember`, but this program turns away a player who types `EMBER`. Use `ToLower()` so capitals don't matter. The check types `EMBER`, so the output should be:

                    ```text
                    What's the password?
                    The gate swings open.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("What's the password?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer == "ember")
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
                ExpectedOutput = "What's the password?\nThe gate swings open.",
                Input = ["EMBER"],
                MustContain = ["ToLower()"],
                Hint = "Compare a lower-case copy of the answer: answer.ToLower() == \"ember\".",
                Solution = """
                    Console.WriteLine("What's the password?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Shout it",
                Prompt = """
                    Write a program with a string `name` set to `Wren`, and use `ToUpper()` to print:

                    ```text
                    WREN HAS JOINED THE PARTY!
                    ```
                    """,
                ExpectedOutput = "WREN HAS JOINED THE PARTY!",
                MustContain = ["ToUpper()"],
                MustNotContain = ["WREN"],
                Hint = "A method can be used inside the braces of a $\"...\" string: {name.ToUpper()}.",
                Solution = """
                    string name = "Wren";
                    Console.WriteLine($"{name.ToUpper()} HAS JOINED THE PARTY!");
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Yes in any case",
                Prompt = """
                    Write a program that asks `Will you help the miller?` and accepts `yes` with any capitals: `yes`, `Yes` and `YES` all print `You accept the quest.`, and anything else prints `The miller sighs.` Use `ToLower()`. The check types `YES`, so the output should be:

                    ```text
                    Will you help the miller?
                    You accept the quest.
                    ```
                    """,
                ExpectedOutput = "Will you help the miller?\nYou accept the quest.",
                Input = ["YES"],
                MustContain = ["ToLower()", "else"],
                Hint = "Lower the answer, then compare it with \"yes\", all in lower case.",
                Solution = """
                    Console.WriteLine("Will you help the miller?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.ToLower() == "yes")
                    {
                        Console.WriteLine("You accept the quest.");
                    }
                    else
                    {
                        Console.WriteLine("The miller sighs.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Name tags",
                Prompt = """
                    Write a program that asks `Your name?` and prints the name twice: in upper case for the banner, and in lower case for the guest book. The check types `Ayla`, so the output should be:

                    ```text
                    Your name?
                    Banner: AYLA
                    Guest book: ayla
                    ```
                    """,
                ExpectedOutput = "Your name?\nBanner: AYLA\nGuest book: ayla",
                Input = ["Ayla"],
                MustContain = ["ToUpper()", "ToLower()"],
                Hint = "Read the name once, then use name.ToUpper() in one $\"...\" string and name.ToLower() in the other.",
                Solution = """
                    Console.WriteLine("Your name?");
                    string name = Console.ReadLine() ?? "";

                    Console.WriteLine($"Banner: {name.ToUpper()}");
                    Console.WriteLine($"Guest book: {name.ToLower()}");
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: which way",
                Prompt = """
                    Without looking back, write a program that asks `Which way?` and accepts directions with any capitals: `north` prints `You climb towards the watchtower.`, `west` prints `You head to the old mill.`, and anything else prints `You can't go that way.` The check types `West`, so the output should be:

                    ```text
                    Which way?
                    You head to the old mill.
                    ```
                    """,
                ExpectedOutput = "Which way?\nYou head to the old mill.",
                Input = ["West"],
                MustContain = ["ToLower()", "else if"],
                Hint = "Keep a lower-case copy of what was typed, then compare it with \"north\" and \"west\" in a chain.",
                Solution = """
                    Console.WriteLine("Which way?");
                    string typed = Console.ReadLine() ?? "";
                    string way = typed.ToLower();

                    if (way == "north")
                    {
                        Console.WriteLine("You climb towards the watchtower.");
                    }
                    else if (way == "west")
                    {
                        Console.WriteLine("You head to the old mill.");
                    }
                    else
                    {
                        Console.WriteLine("You can't go that way.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The riddle door",
                Prompt = """
                    A stone door asks a riddle: `What can you hold without touching it?` The answer is `breath`, and capitals shouldn't matter. Print `The door slides open.` for the right answer, otherwise `The door stays silent.` The check types `Breath`, so the output should be:

                    ```text
                    What can you hold without touching it?
                    The door slides open.
                    ```
                    """,
                ExpectedOutput = "What can you hold without touching it?\nThe door slides open.",
                Input = ["Breath"],
                MustContain = ["ToLower()"],
                Hint = "Same shape as the password: compare a lower-case copy of the answer with \"breath\".",
                Solution = """
                    Console.WriteLine("What can you hold without touching it?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.ToLower() == "breath")
                    {
                        Console.WriteLine("The door slides open.");
                    }
                    else
                    {
                        Console.WriteLine("The door stays silent.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the copy",
                Prompt = """
                    This program should print the hero's name in capitals, but it prints `cole`. `ToUpper()` gives back a new string, and nothing keeps it. Store the result in `name`, so it prints:

                    ```text
                    COLE
                    ```
                    """,
                StarterCode = """
                    string name = "cole";
                    name.ToUpper();
                    Console.WriteLine(name);
                    """,
                ExpectedOutput = "COLE",
                MustContain = ["= name.ToUpper()"],
                MustNotContain = ["\"COLE\""],
                Hint = "name = name.ToUpper(); puts the new text back into the variable.",
                Solution = """
                    string name = "cole";
                    name = name.ToUpper();
                    Console.WriteLine(name);
                    """,
            },
            new Exercise
            {
                Id = "1.4.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Choose your class",
                Prompt = """
                    Write a program that asks `Your name?` and then `Choose a class: warrior, mage or ranger`, accepting the class with any capitals. Each class starts with its own health: warrior 150, mage 90 and ranger 120. Print, for example, `Ayla the mage, health 90`, with the name as typed and the class in lower case. When the class isn't one of the three, print `There's no class called Bard.`, with the class as typed. The check types `Ayla` and then `MAGE`, so the output should be:

                    ```text
                    Your name?
                    Choose a class: warrior, mage or ranger
                    Ayla the mage, health 90
                    ```
                    """,
                ExpectedOutput = "Your name?\nChoose a class: warrior, mage or ranger\nAyla the mage, health 90",
                Input = ["Ayla", "MAGE"],
                MustContain = ["ToLower()", "else if"],
                MustNotContain = ["Ayla"],
                Hint = "Keep what was typed and a lower-case copy. Compare the copy in a chain; use what was typed in the message for an unknown class.",
                Solution = """
                    Console.WriteLine("Your name?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine("Choose a class: warrior, mage or ranger");
                    string typed = Console.ReadLine() ?? "";
                    string choice = typed.ToLower();

                    if (choice == "warrior")
                    {
                        Console.WriteLine($"{name} the warrior, health 150");
                    }
                    else if (choice == "mage")
                    {
                        Console.WriteLine($"{name} the mage, health 90");
                    }
                    else if (choice == "ranger")
                    {
                        Console.WriteLine($"{name} the ranger, health 120");
                    }
                    else
                    {
                        Console.WriteLine($"There's no class called {typed}.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.9.d1",
                Prompt = """
                    The player types `yes`, but this program says `The miller sighs.` Find the mistake in the comparison, so that when the check types `yes`, the output is:

                    ```text
                    Will you help the miller?
                    You accept the quest.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Will you help the miller?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.ToLower() == "Yes")
                    {
                        Console.WriteLine("You accept the quest.");
                    }
                    else
                    {
                        Console.WriteLine("The miller sighs.");
                    }
                    """,
                ExpectedOutput = "Will you help the miller?\nYou accept the quest.",
                Input = ["yes"],
                Hint = "answer.ToLower() never has any capitals in it. What is it being compared with?",
                Solution = """
                    Console.WriteLine("Will you help the miller?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.ToLower() == "yes")
                    {
                        Console.WriteLine("You accept the quest.");
                    }
                    else
                    {
                        Console.WriteLine("The miller sighs.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(\"Ember\" == \"ember\");",
                ["False", "True", "Ember", "An error"],
                0,
                "== compares text exactly, and the capital E makes the two strings different."),
            new QuizQuestion(
                "What does \"Ayla\".ToUpper() give back?",
                null,
                ["AYLA", "ayla", "Ayla", "Nothing: it changes the original text"],
                0,
                "ToUpper gives back a new copy of the text, in capital letters."),
            new QuizQuestion(
                "After these lines run, what's in name?",
                "string name = \"Bram\";\nname.ToLower();",
                ["Bram", "bram", "BRAM", "Nothing"],
                0,
                "ToLower gives back a new string and leaves name alone. To change name, write name = name.ToLower();."),
            new QuizQuestion(
                "Which condition accepts yes, Yes and YES?",
                null,
                ["answer.ToLower() == \"yes\"", "answer == \"yes\"", "answer.ToLower() == \"Yes\"", "answer.ToUpper() == \"yes\""],
                0,
                "Lower the answer, and compare it with lower-case text. The last two compare text in one case with text in the other, so they're never true."),
            new QuizQuestion(
                "What is upper case?",
                null,
                ["Capital letters, such as A, B and C", "Small letters, such as a, b and c", "Text inside quotes", "Text with spaces at the start"],
                0,
                "Upper case is capitals. Lower case is small letters."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.9.c1", "Is \"Ember\" == \"ember\" true?", "No. == compares text exactly, and capitals count."),
            new RecapCard("1.4.9.c2", "What do ToUpper() and ToLower() do?", "They give back a copy of the text in upper case or lower case. The original doesn't change."),
            new RecapCard("1.4.9.c3", "How do you compare a player's answer without caring about capitals?", "Lower it, then compare it with lower-case text: answer.ToLower() == \"yes\"."),
        ],
    };

    private static LessonContent SwitchPickingFromAList() => new()
    {
        LessonId = "1.4.10",
        Concept = """
            A **switch statement** looks at one value and compares it with a list of **cases**. The code for the case that matches runs. If none of them match, the **default** code runs instead.

            Menus are everywhere in games: 1 to attack, 2 to defend, 3 to drink a potion, 4 to flee. You could write that as an else if chain, but you'd write `choice ==` four times. A switch names the value once, then lists the options, which is easier to read and harder to get wrong.

            It's like ordering at an inn. You name a dish from the board, and the cook makes that one. Ask for something that isn't on the board, and you get the house stew.

            **A switch:**

            ```
            string choice = "2";

            switch (choice)
            {
                case "1":
                    Console.WriteLine("You attack!");
                    break;
                case "2":
                    Console.WriteLine("You raise your shield.");
                    break;
                default:
                    Console.WriteLine("You hesitate.");
                    break;
            }
            ```

            ```text
            You raise your shield.
            ```

            **Piece by piece:**

            - `switch (choice)` names the value to look at, in round brackets.
            - Braces hold all the cases.
            - `case "1":` is one **case**: the word case, a value, then a colon. When `choice` equals `"1"`, the statements under it run.
            - `break;` ends the case. The program jumps to the line after the switch's closing brace.
            - `default:` runs when no case matches. It's optional, but almost always worth having, so that an unexpected value still gets an answer.

            **The rules:**

            1. Every case ends with `break;`. Leave it out, and the compiler reports **CS0163**: Control cannot fall through from one case label ('case "1":') to another. For the last case in the switch, the error is **CS8070**.
            2. Case values are fixed values written in the code, such as `"1"` or `3`, not variables, and they must be the same type as the value being switched on: text for a string, whole numbers for an int.
            3. Each value can appear only once. The same case twice is **CS0152**.
            4. A case can hold several statements, even an if statement: they all go between its `case` line and its `break;`.
            5. Several values can share one block of code. Put their case lines one under another, with nothing between them:

            ```
            switch (way)
            {
                case "n":
                case "north":
                    Console.WriteLine("You climb towards the watchtower.");
                    break;
                default:
                    Console.WriteLine("You can't go that way.");
                    break;
            }
            ```

            **Switch or else if?** A switch compares one value with exact matches. For anything else, such as "health below 30" or two different variables, use if and else if. Unit 1.12 shows switch expressions, which can do more.
            """,
        UnderTheHood = """
            Older languages such as C let a case without a break carry on into the next case's code, which is called falling through. It was handy now and then, but far more often it was a forgotten break and a bug. C# made it an error, so every case has to say where it goes next. Shared cases are the exception: a case line with no code under it leads straight into the next one, because there's no code to forget a break after.

            `break` here means "leave the switch". Unit 1.5, on repeating code, uses it too.

            With many cases, a switch can also be quicker than a long else if chain: the compiler can often go straight to the matching case instead of trying each one in turn. For a game menu you'll never notice the difference, so choose whichever reads more clearly.
            """,
        Examples =
        [
            new WorkedExample(
                "A battle menu",
                """
                Console.WriteLine("1. Attack  2. Defend  3. Potion");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("You swing your sword.");
                        break;
                    case "2":
                        Console.WriteLine("You raise your shield.");
                        break;
                    case "3":
                        Console.WriteLine("You drink a potion.");
                        break;
                    default:
                        Console.WriteLine("You hesitate, and the wolf circles closer.");
                        break;
                }
                """,
                """
                Run it and type `1`, `2` or `3`. The switch compares what was typed with each case in turn, and runs the matching one. Anything else, even an empty line, goes to default.

                The cases are strings, `"1"` rather than `1`, because `choice` is a string: it's exactly what the player typed.

                **Try this:** add `4. Flee` to the menu, and a case for it.
                """),
            new WorkedExample(
                "Shortcuts that share a case",
                """
                Console.WriteLine("Which way?");
                string typed = Console.ReadLine() ?? "";
                string way = typed.ToLower();

                switch (way)
                {
                    case "n":
                    case "north":
                        Console.WriteLine("You climb towards the watchtower.");
                        break;
                    case "s":
                    case "south":
                        Console.WriteLine("You follow the river to the mill.");
                        break;
                    default:
                        Console.WriteLine("You can't go that way.");
                        break;
                }
                """,
                """
                Typing `n`, `N`, `north` or `North` all reach the watchtower. ToLower deals with the capitals, and the two case lines stacked together let the short and long words share one block.

                **Try this:** add `e` and `east`, sharing a block that walks into the market square.
                """),
            new WorkedExample(
                "A switch on a number",
                """
                int potionSize = 2;
                int health = 40;

                switch (potionSize)
                {
                    case 1:
                        health += 20;
                        Console.WriteLine("A small potion: +20 health.");
                        break;
                    case 2:
                        health += 35;
                        Console.WriteLine("A medium potion: +35 health.");
                        break;
                    case 3:
                        health += 60;
                        Console.WriteLine("A large potion: +60 health.");
                        break;
                    default:
                        Console.WriteLine("There's no potion that size.");
                        break;
                }

                Console.WriteLine($"Health: {health}");
                """,
                """
                This prints `A medium potion: +35 health.` and then `Health: 75`.

                `potionSize` is an int, so the cases are whole numbers, without quotes. Each case holds two statements before its break, and the last line, after the switch, runs whichever case was chosen.

                **Try this:** set potionSize to `5`. Default runs, and health stays at 40.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string choice = "3";

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Attack");
                        break;
                    case "2":
                        Console.WriteLine("Defend");
                        break;
                    default:
                        Console.WriteLine("Nothing happens.");
                        break;
                }
                """,
                "What does this print?",
                ["Nothing happens.", "Defend", "Attack", "Nothing at all"],
                0,
                "No case matches \"3\", so the default code runs."),
            new PredictQuestion(
                """
                string way = "n";

                switch (way)
                {
                    case "n":
                    case "north":
                        Console.WriteLine("The watchtower");
                        break;
                    case "s":
                    case "south":
                        Console.WriteLine("The mill");
                        break;
                    default:
                        Console.WriteLine("You can't go that way.");
                        break;
                }
                """,
                "What does this print?",
                ["The watchtower", "You can't go that way.", "The watchtower, then The mill", "The mill"],
                0,
                "case \"n\": and case \"north\": share one block, so n runs the watchtower code, then break leaves the switch."),
            new PredictQuestion(
                """
                int level = 2;

                switch (level)
                {
                    case 1:
                        Console.WriteLine("Novice");
                        break;
                    case 2:
                        Console.WriteLine("Apprentice");
                        break;
                    case 3:
                        Console.WriteLine("Adept");
                        break;
                }
                """,
                "What does this print?",
                ["Apprentice", "Novice", "Apprentice, then Adept", "Nothing"],
                0,
                "level is 2, so case 2 runs, and its break leaves the switch before case 3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.10.e1",
                Tier = ExerciseTier.Core,
                Title = "A third option",
                Prompt = """
                    This battle menu has no case for `3`. Add one that prints `You drink a potion.`, so that when the check types `3`, the output is:

                    ```text
                    1. Attack  2. Defend  3. Potion
                    You drink a potion.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("1. Attack  2. Defend  3. Potion");
                    string choice = Console.ReadLine() ?? "";

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("You swing your sword.");
                            break;
                        case "2":
                            Console.WriteLine("You raise your shield.");
                            break;
                        default:
                            Console.WriteLine("You hesitate.");
                            break;
                    }
                    """,
                ExpectedOutput = "1. Attack  2. Defend  3. Potion\nYou drink a potion.",
                Input = ["3"],
                MustContain = ["case \"3\":"],
                Hint = "Copy the shape of case \"2\": the case line, the message, then break;. Put it before default.",
                Solution = """
                    Console.WriteLine("1. Attack  2. Defend  3. Potion");
                    string choice = Console.ReadLine() ?? "";

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("You swing your sword.");
                            break;
                        case "2":
                            Console.WriteLine("You raise your shield.");
                            break;
                        case "3":
                            Console.WriteLine("You drink a potion.");
                            break;
                        default:
                            Console.WriteLine("You hesitate.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Pick a class",
                Prompt = """
                    Write a program with an int `classNumber` set to `2`, and a switch that prints `You chose the warrior.` for 1, `You chose the mage.` for 2, `You chose the ranger.` for 3, and `There's no class with that number.` for anything else:

                    ```text
                    You chose the mage.
                    ```
                    """,
                ExpectedOutput = "You chose the mage.",
                MustContain = ["switch (", "default:"],
                Hint = "classNumber is an int, so the cases are numbers without quotes: case 1:, case 2: and case 3:.",
                Solution = """
                    int classNumber = 2;

                    switch (classNumber)
                    {
                        case 1:
                            Console.WriteLine("You chose the warrior.");
                            break;
                        case 2:
                            Console.WriteLine("You chose the mage.");
                            break;
                        case 3:
                            Console.WriteLine("You chose the ranger.");
                            break;
                        default:
                            Console.WriteLine("There's no class with that number.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.10.e3",
                Tier = ExerciseTier.Core,
                Title = "The battle menu",
                Prompt = """
                    Write a program that prints `1. Attack  2. Defend  3. Flee` (with two spaces before each number after the first), reads the player's choice, and uses a switch: `1` prints `You swing your sword.`, `2` prints `You raise your shield.`, `3` prints `You run for the trees.`, and anything else prints `You hesitate.` The check types `2`, so the output should be:

                    ```text
                    1. Attack  2. Defend  3. Flee
                    You raise your shield.
                    ```
                    """,
                ExpectedOutput = "1. Attack  2. Defend  3. Flee\nYou raise your shield.",
                Input = ["2"],
                MustContain = ["switch (", "default:"],
                Hint = "What the player types is a string, so the cases are strings: case \"1\":. End every case with break;.",
                Solution = """
                    Console.WriteLine("1. Attack  2. Defend  3. Flee");
                    string choice = Console.ReadLine() ?? "";

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("You swing your sword.");
                            break;
                        case "2":
                            Console.WriteLine("You raise your shield.");
                            break;
                        case "3":
                            Console.WriteLine("You run for the trees.");
                            break;
                        default:
                            Console.WriteLine("You hesitate.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.10.e4",
                Tier = ExerciseTier.Core,
                Title = "The missing break",
                Prompt = """
                    This program won't run: **CS0163**: Control cannot fall through from one case label ('case "1":') to another. Add what's missing, so it prints:

                    ```text
                    You swing your sword.
                    ```
                    """,
                StarterCode = """
                    string choice = "1";

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("You swing your sword.");
                        case "2":
                            Console.WriteLine("You raise your shield.");
                            break;
                        default:
                            Console.WriteLine("You hesitate.");
                            break;
                    }
                    """,
                ExpectedOutput = "You swing your sword.",
                MustContain = ["string choice = \"1\";"],
                Hint = "Every case has to end with a line that says where to go next.",
                Solution = """
                    string choice = "1";

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("You swing your sword.");
                            break;
                        case "2":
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
                Id = "1.4.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the inn's menu",
                Prompt = """
                    Without looking back, write a program for the inn's menu. Ask `What will you eat?`, lower the answer, and use a switch: `bread` prints `Bread: 1 gold.`, `stew` prints `Stew: 3 gold.`, `pie` prints `Pie: 4 gold.`, and anything else prints `We don't serve that here.` The check types `Stew`, so the output should be:

                    ```text
                    What will you eat?
                    Stew: 3 gold.
                    ```
                    """,
                ExpectedOutput = "What will you eat?\nStew: 3 gold.",
                Input = ["Stew"],
                MustContain = ["switch (", "ToLower()", "default:"],
                Hint = "Keep a lower-case copy of the answer and switch on that, with lower-case cases.",
                Solution = """
                    Console.WriteLine("What will you eat?");
                    string typed = Console.ReadLine() ?? "";
                    string dish = typed.ToLower();

                    switch (dish)
                    {
                        case "bread":
                            Console.WriteLine("Bread: 1 gold.");
                            break;
                        case "stew":
                            Console.WriteLine("Stew: 3 gold.");
                            break;
                        case "pie":
                            Console.WriteLine("Pie: 4 gold.");
                            break;
                        default:
                            Console.WriteLine("We don't serve that here.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From chain to switch",
                Prompt = """
                    This chain works, but it says `way ==` three times. Rewrite it as a switch on `way` that gives the same results, with no else left in the program. The check types `east`, so the output should be:

                    ```text
                    Which way?
                    You walk into the market square.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Which way?");
                    string way = Console.ReadLine() ?? "";

                    if (way == "north")
                    {
                        Console.WriteLine("You climb towards the watchtower.");
                    }
                    else if (way == "south")
                    {
                        Console.WriteLine("You follow the river to the mill.");
                    }
                    else if (way == "east")
                    {
                        Console.WriteLine("You walk into the market square.");
                    }
                    else
                    {
                        Console.WriteLine("You can't go that way.");
                    }
                    """,
                ExpectedOutput = "Which way?\nYou walk into the market square.",
                Input = ["east"],
                MustContain = ["switch (way)"],
                MustNotContain = ["else"],
                Hint = "Each way == \"...\" becomes a case \"...\": line, and the final else becomes default:.",
                Solution = """
                    Console.WriteLine("Which way?");
                    string way = Console.ReadLine() ?? "";

                    switch (way)
                    {
                        case "north":
                            Console.WriteLine("You climb towards the watchtower.");
                            break;
                        case "south":
                            Console.WriteLine("You follow the river to the mill.");
                            break;
                        case "east":
                            Console.WriteLine("You walk into the market square.");
                            break;
                        default:
                            Console.WriteLine("You can't go that way.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Yes, y, no, n",
                Prompt = """
                    Write a program that asks `Will you take the quest?`, lowers the answer, and uses a switch with shared cases: `yes` or `y` prints `You take the quest.`, `no` or `n` prints `Maybe another time.`, and anything else prints `Please answer yes or no.` The check types `Y`, so the output should be:

                    ```text
                    Will you take the quest?
                    You take the quest.
                    ```
                    """,
                ExpectedOutput = "Will you take the quest?\nYou take the quest.",
                Input = ["Y"],
                MustContain = ["case \"y\":", "case \"yes\":", "default:"],
                Hint = "Stack case \"yes\": and case \"y\": one under the other, with the message and break; after the second.",
                Solution = """
                    Console.WriteLine("Will you take the quest?");
                    string typed = Console.ReadLine() ?? "";
                    string answer = typed.ToLower();

                    switch (answer)
                    {
                        case "yes":
                        case "y":
                            Console.WriteLine("You take the quest.");
                            break;
                        case "no":
                        case "n":
                            Console.WriteLine("Maybe another time.");
                            break;
                        default:
                            Console.WriteLine("Please answer yes or no.");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "One round of combat",
                Prompt = """
                    Write one round of a fight with a wolf. Ayla has `50` health out of `120` and `1` potion; the wolf has `30` health out of `40`, and her sword does `14` damage. Keep them all in variables. Print the state line and the menu, read the choice, then use a switch:

                    - `1`: take the sword's damage off the wolf's health and print `Your sword bites deep: 14 damage.`
                    - `2`: print `You raise your shield and wait.`
                    - `3`: if she has a potion, add `30` to her health, use up the potion and print `You drink a potion: +30 health.`; otherwise print `You have no potions left.`
                    - Anything else: print `You hesitate.`

                    Then print the state line again. The check types `1`, so the output should be:

                    ```text
                    Ayla 50/120 | Potions: 1 | Wolf 30/40
                    1. Attack  2. Defend  3. Potion
                    Your sword bites deep: 14 damage.
                    Ayla 50/120 | Potions: 1 | Wolf 16/40
                    ```
                    """,
                ExpectedOutput = "Ayla 50/120 | Potions: 1 | Wolf 30/40\n1. Attack  2. Defend  3. Potion\nYour sword bites deep: 14 damage.\nAyla 50/120 | Potions: 1 | Wolf 16/40",
                Input = ["1"],
                MustContain = ["switch (", "default:"],
                MustNotContain = ["16/40", "30/40"],
                Hint = "Build the state line from the variables, so the second one shows the changes. Case \"3\" holds an if statement with an else, and its break comes after both.",
                Solution = """
                    int health = 50;
                    int maxHealth = 120;
                    int potions = 1;
                    int wolfHealth = 30;
                    int wolfMaxHealth = 40;
                    int swordDamage = 14;

                    Console.WriteLine($"Ayla {health}/{maxHealth} | Potions: {potions} | Wolf {wolfHealth}/{wolfMaxHealth}");
                    Console.WriteLine("1. Attack  2. Defend  3. Potion");
                    string choice = Console.ReadLine() ?? "";

                    switch (choice)
                    {
                        case "1":
                            wolfHealth -= swordDamage;
                            Console.WriteLine($"Your sword bites deep: {swordDamage} damage.");
                            break;
                        case "2":
                            Console.WriteLine("You raise your shield and wait.");
                            break;
                        case "3":
                            if (potions > 0)
                            {
                                health += 30;
                                potions--;
                                Console.WriteLine("You drink a potion: +30 health.");
                            }
                            else
                            {
                                Console.WriteLine("You have no potions left.");
                            }
                            break;
                        default:
                            Console.WriteLine("You hesitate.");
                            break;
                    }

                    Console.WriteLine($"Ayla {health}/{maxHealth} | Potions: {potions} | Wolf {wolfHealth}/{wolfMaxHealth}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.10.d1",
                Prompt = """
                    The player types `North`, and the program lowers it before the switch, but it still says `You can't go that way.` Find the mistake in the cases, so that when the check types `North`, the output is:

                    ```text
                    Which way?
                    You climb towards the watchtower.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Which way?");
                    string typed = Console.ReadLine() ?? "";
                    string way = typed.ToLower();

                    switch (way)
                    {
                        case "North":
                            Console.WriteLine("You climb towards the watchtower.");
                            break;
                        case "South":
                            Console.WriteLine("You follow the river to the mill.");
                            break;
                        default:
                            Console.WriteLine("You can't go that way.");
                            break;
                    }
                    """,
                ExpectedOutput = "Which way?\nYou climb towards the watchtower.",
                Input = ["North"],
                Hint = "way is always in lower case. Can it ever equal a case value with a capital letter?",
                Solution = """
                    Console.WriteLine("Which way?");
                    string typed = Console.ReadLine() ?? "";
                    string way = typed.ToLower();

                    switch (way)
                    {
                        case "north":
                            Console.WriteLine("You climb towards the watchtower.");
                            break;
                        case "south":
                            Console.WriteLine("You follow the river to the mill.");
                            break;
                        default:
                            Console.WriteLine("You can't go that way.");
                            break;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does a switch's default code run?",
                null,
                ["When no case matches", "Always, before the cases", "When the first case matches", "Never"],
                0,
                "default is the answer for everything the cases don't cover."),
            new QuizQuestion(
                "What does break do at the end of a case?",
                null,
                ["Leaves the switch, so the program carries on after it", "Stops the whole program", "Runs the next case as well", "Starts the switch again"],
                0,
                "break jumps to the line after the switch's closing brace."),
            new QuizQuestion(
                "What happens when a case with code in it has no break before the next case?",
                null,
                ["The compiler reports an error, CS0163", "The next case runs as well", "Nothing: break is optional", "The default code runs"],
                0,
                "C# doesn't let one case carry on into the next. Every case has to end with break;."),
            new QuizQuestion(
                "When is a switch a better fit than else if?",
                null,
                ["When one value is compared with a list of exact values", "When checking whether health is below 30", "When comparing two different variables", "Never"],
                0,
                "A switch matches one value against exact cases. Ranges and different variables need if and else if."),
            new QuizQuestion(
                "What do the two case lines in this switch mean?",
                "switch (way)\n{\n    case \"n\":\n    case \"north\":\n        Console.WriteLine(\"North it is.\");\n        break;\n}",
                ["Either value runs the same code", "Only north works", "It's an error: each case needs its own break", "n runs, then north runs again"],
                0,
                "Case lines stacked with nothing between them share the block below them."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.10.c1", "What does a switch statement do?", "It compares one value with a list of cases and runs the code for the one that matches, or default if none do."),
            new RecapCard("1.4.10.c2", "How must each case in a switch end?", "With break;. Without it, the compiler reports CS0163."),
            new RecapCard("1.4.10.c3", "How can two values share one case's code?", "Put their case lines one under another with nothing between, such as case \"n\": then case \"north\":."),
            new RecapCard("1.4.10.c4", "When should you use if and else if instead of a switch?", "When the question isn't an exact match, such as health below 30, or involves more than one variable."),
        ],
    };

    private static LessonContent ProjectTheGatekeeper() => new()
    {
        LessonId = "1.4.11",
        Concept = """
            Time to put the whole unit to work. You'll build the gatekeeper of Emberfall: a conversation at the town gate, where every answer the player gives changes what happens. It uses everything from this unit, from bools and comparisons to else if chains, TryParse, ToLower and a switch, and you'll write it from an empty file.

            **The finished program.** In the editor, with `Bram`, `1`, `2` and `EMBER` typed, the console shows:

            ```text
            Gatekeeper: Halt! Who goes there?
            Bram
            Gatekeeper: Well met, Bram. What brings you to Emberfall?
            1. Trade
            2. Family
            3. Adventure
            1
            Gatekeeper: Selling, are we? Merchants pay extra.
            Gatekeeper: The toll is 5 gold.
            Gatekeeper: How much gold do you have?
            2
            Gatekeeper: Not enough. Unless you know the password?
            EMBER
            Gatekeeper: A friend of the Ember Guard. In you go.
            The gate swings open. Welcome to Emberfall, Bram.
            ```

            Other players get other answers. A name on the wanted poster is turned away whatever else happens. A player with enough gold pays and goes straight in. Someone who types `lots` for their gold doesn't crash the program: the gatekeeper just doesn't believe them.

            **The plan:**

            1. Ask for a name, and call the player Stranger if they don't give one.
            2. Show the menu of reasons, and use a switch to set the toll.
            3. Ask how much gold they have, and let them in if it's enough.
            4. Use TryParse, so that a word typed for the gold can't crash the program.
            5. Accept the reasons as words too, with any capitals.
            6. Give a player who can't pay one more chance: the password.
            7. Check the wanted poster before anything else.
            8. Finish with one line that says whether the gate opens.

            Each step is one exercise, and each starts from your answer to the one before, so by the last step you'll have the whole program. Run it after every step, and try more than the sample run: an empty name, an odd reason, too little gold.
            """,
        UnderTheHood = """
            Nobody writes a program like this from top to bottom in one go. Programmers build it in thin slices: get one small part working, run it, then add the next. When something breaks, it's almost always in the part just added, so it's quick to find. That's why this project has eight steps rather than one big one.

            A program full of decisions has many paths through it, and every path needs testing, not just the one in the sample run. Before you call it finished, plan a set of runs that between them reach every block:

            - an empty name, and a real one
            - each reason, as a number and as a word, and one that isn't on the menu
            - gold that's enough, exactly the toll, not enough, and not a number
            - the password in odd capitals, and a wrong one
            - each wanted name, typed with different capitals

            Edges deserve extra care: if the toll is 3, try 3 gold as well as 2 and 4.

            After every change, run the earlier tests again, not just a new one, because changing one part can break something that used to work. Professional programmers keep tests that run themselves for exactly this reason. Sharpen's exercise checks are tests like that, and unit 4.4 shows how to write your own.
            """,
        Examples =
        [
            new WorkedExample(
                "The ferryman",
                """
                Console.WriteLine("Ferryman: Where to?");
                string typed = Console.ReadLine() ?? "";
                string place = typed.ToLower();
                int fare;

                switch (place)
                {
                    case "mill":
                        fare = 2;
                        break;
                    case "isle":
                    case "the isle":
                        fare = 6;
                        break;
                    default:
                        fare = 0;
                        break;
                }

                if (fare > 0)
                {
                    Console.WriteLine($"Ferryman: That's {fare} gold.");
                }
                else
                {
                    Console.WriteLine("Ferryman: My boat doesn't go there.");
                }
                """,
                """
                The same shape as the gatekeeper's toll: a switch sets a value, and an if statement decides what to say about it. Every case gives `fare` a value, default included, so the compiler knows it has one after the switch. A fare of 0 stands for "no such trip".

                Run it and type `Mill`, `THE ISLE` and `castle`.

                **Try this:** add a third stop, `the falls`, for 4 gold.
                """),
            new WorkedExample(
                "The innkeeper",
                """
                bool isRegular = true;

                Console.WriteLine("Innkeeper: How many nights?");
                string text = Console.ReadLine() ?? "";
                bool isNumber = int.TryParse(text, out int nights);

                if (!isNumber || nights < 1)
                {
                    Console.WriteLine("Innkeeper: Come back when you've decided.");
                }
                else if (isRegular)
                {
                    Console.WriteLine($"Innkeeper: Rooms are 1 gold a night, so that's {nights} gold. Breakfast is on the house.");
                }
                else
                {
                    Console.WriteLine($"Innkeeper: Rooms are 1 gold a night, so that's {nights} gold.");
                }
                """,
                """
                TryParse's answer is kept in `isNumber`, and the first condition catches both kinds of bad answer at once: not a number, or a number below 1. After that, the chain knows `nights` is a sensible number.

                Run it and type `3`, `0` and `a week`.

                **Try this:** set isRegular to `false`, and run it with `3` again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string typed = "TRADE";
                string reason = typed.ToLower();
                int toll;

                switch (reason)
                {
                    case "1":
                    case "trade":
                        toll = 5;
                        break;
                    default:
                        toll = 10;
                        break;
                }

                Console.WriteLine(toll);
                """,
                "What does this print?",
                ["5", "10", "TRADE", "An error: toll has no value"],
                0,
                "reason is trade, which matches the second of the two shared case lines, so toll is 5."),
            new PredictQuestion(
                """
                bool isWanted = false;
                bool canPay = false;
                bool knowsPassword = true;

                Console.WriteLine(!isWanted && (canPay || knowsPassword));
                """,
                "What does this print?",
                ["True", "False", "An error: you can't print a condition", "knowsPassword"],
                0,
                "!isWanted is true. Inside the brackets, canPay is false but knowsPassword is true, so the || is true. true && true is true."),
            new PredictQuestion(
                """
                bool isNumber = int.TryParse("lots", out int gold);
                bool canPay = isNumber && gold >= 3;
                Console.WriteLine(canPay);
                """,
                "What does this print?",
                ["False", "True", "0", "An exception stops the program"],
                0,
                "lots isn't a number, so isNumber is false, and && needs both sides to be true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.4.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: who goes there?",
                Prompt = """
                    Start from an empty file. The gatekeeper prints `Gatekeeper: Halt! Who goes there?` and reads a name. If the player types nothing, he says `Gatekeeper: No name? Then I'll call you Stranger.` and the name becomes `Stranger`. Either way, he finishes with `Gatekeeper: Well met, Ayla. What brings you to Emberfall?`, with the name. The check presses Enter without typing anything, so the output should be:

                    ```text
                    Gatekeeper: Halt! Who goes there?
                    Gatekeeper: No name? Then I'll call you Stranger.
                    Gatekeeper: Well met, Stranger. What brings you to Emberfall?
                    ```
                    """,
                ExpectedOutput = "Gatekeeper: Halt! Who goes there?\nGatekeeper: No name? Then I'll call you Stranger.\nGatekeeper: Well met, Stranger. What brings you to Emberfall?",
                Input = [""],
                MustContain = ["if ("],
                MustNotContain = ["Well met, Stranger"],
                Hint = "An empty line reads as \"\", so the condition is name == \"\". Inside its block, give name a new value and print the line about Stranger.",
                Solution = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    """,
            },
            new Exercise
            {
                Id = "1.4.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the reason and the toll",
                Prompt = """
                    Add the menu: print `1. Trade`, `2. Family` and `3. Adventure` on their own lines, read the choice, and use a switch to set an int `toll` and print the gatekeeper's reply. Trade costs 5 gold (`Gatekeeper: Selling, are we? Merchants pay extra.`), family 1 (`Gatekeeper: Visiting family. That's cheap enough.`) and adventure 3 (`Gatekeeper: Another adventurer. Mind the wolves.`). Anything else costs 10 (`Gatekeeper: Can't say? Then you'll pay like a smuggler.`). After the switch, print `Gatekeeper: The toll is 3 gold.`, with the toll. The check types `Ayla` and then `3`, so the output should be:

                    ```text
                    Gatekeeper: Halt! Who goes there?
                    Gatekeeper: Well met, Ayla. What brings you to Emberfall?
                    1. Trade
                    2. Family
                    3. Adventure
                    Gatekeeper: Another adventurer. Mind the wolves.
                    Gatekeeper: The toll is 3 gold.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    """,
                ExpectedOutput = "Gatekeeper: Halt! Who goes there?\nGatekeeper: Well met, Ayla. What brings you to Emberfall?\n1. Trade\n2. Family\n3. Adventure\nGatekeeper: Another adventurer. Mind the wolves.\nGatekeeper: The toll is 3 gold.",
                Input = ["Ayla", "3"],
                MustContain = ["switch (", "default:"],
                MustNotContain = ["toll is 3"],
                Hint = "Declare int toll; before the switch, and set it in every case, default included. Then the compiler knows it has a value after the switch.",
                Solution = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string reason = Console.ReadLine() ?? "";
                    int toll;

                    switch (reason)
                    {
                        case "1":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.4.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: pay the toll",
                Prompt = """
                    Ask `Gatekeeper: How much gold do you have?` and read a whole number with `int.Parse`. If it's enough, take the toll, then print `You pay 3 gold and have 9 left.` and `The gate swings open. Welcome to Emberfall, Ayla.`, with the real numbers and name. If it isn't, print `Gatekeeper: Then you'll sleep outside the walls tonight.` The check types `Ayla`, `3` and `12`, so the output should be:

                    ```text
                    Gatekeeper: Halt! Who goes there?
                    Gatekeeper: Well met, Ayla. What brings you to Emberfall?
                    1. Trade
                    2. Family
                    3. Adventure
                    Gatekeeper: Another adventurer. Mind the wolves.
                    Gatekeeper: The toll is 3 gold.
                    Gatekeeper: How much gold do you have?
                    You pay 3 gold and have 9 left.
                    The gate swings open. Welcome to Emberfall, Ayla.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string reason = Console.ReadLine() ?? "";
                    int toll;

                    switch (reason)
                    {
                        case "1":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    """,
                ExpectedOutput = "Gatekeeper: Halt! Who goes there?\nGatekeeper: Well met, Ayla. What brings you to Emberfall?\n1. Trade\n2. Family\n3. Adventure\nGatekeeper: Another adventurer. Mind the wolves.\nGatekeeper: The toll is 3 gold.\nGatekeeper: How much gold do you have?\nYou pay 3 gold and have 9 left.\nThe gate swings open. Welcome to Emberfall, Ayla.",
                Input = ["Ayla", "3", "12"],
                MustContain = ["int.Parse(", "else"],
                MustNotContain = ["have 9 left"],
                Hint = "gold >= toll means she can pay. Take the toll off with -= before printing what's left.",
                Solution = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string reason = Console.ReadLine() ?? "";
                    int toll;

                    switch (reason)
                    {
                        case "1":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    int gold = int.Parse(goldText);

                    if (gold >= toll)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.11.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: no crashes",
                Prompt = """
                    Typing `lots` for the gold crashes the program. Use `int.TryParse` instead, and keep its answer in a bool, `isNumber`. If the text isn't a number, print `Gatekeeper: That's no number I know.` Then work out `bool canPay = isNumber && gold >= toll;` and use `canPay` as the condition for paying. The check types `Ayla`, `3` and `lots`, so the output should be:

                    ```text
                    Gatekeeper: Halt! Who goes there?
                    Gatekeeper: Well met, Ayla. What brings you to Emberfall?
                    1. Trade
                    2. Family
                    3. Adventure
                    Gatekeeper: Another adventurer. Mind the wolves.
                    Gatekeeper: The toll is 3 gold.
                    Gatekeeper: How much gold do you have?
                    Gatekeeper: That's no number I know.
                    Gatekeeper: Then you'll sleep outside the walls tonight.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string reason = Console.ReadLine() ?? "";
                    int toll;

                    switch (reason)
                    {
                        case "1":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    int gold = int.Parse(goldText);

                    if (gold >= toll)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }
                    """,
                ExpectedOutput = "Gatekeeper: Halt! Who goes there?\nGatekeeper: Well met, Ayla. What brings you to Emberfall?\n1. Trade\n2. Family\n3. Adventure\nGatekeeper: Another adventurer. Mind the wolves.\nGatekeeper: The toll is 3 gold.\nGatekeeper: How much gold do you have?\nGatekeeper: That's no number I know.\nGatekeeper: Then you'll sleep outside the walls tonight.",
                Input = ["Ayla", "3", "lots"],
                MustContain = ["int.TryParse(", "bool canPay"],
                MustNotContain = ["int.Parse("],
                Hint = "bool isNumber = int.TryParse(goldText, out int gold); replaces the int.Parse line. if (!isNumber) prints the complaint.",
                Solution = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string reason = Console.ReadLine() ?? "";
                    int toll;

                    switch (reason)
                    {
                        case "1":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(goldText, out int gold);

                    if (!isNumber)
                    {
                        Console.WriteLine("Gatekeeper: That's no number I know.");
                    }

                    bool canPay = isNumber && gold >= toll;
                    if (canPay)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: answers in words",
                Prompt = """
                    Players don't always type a number. Make the menu accept the words too, with any capitals: `trade`, `family` and `adventure` should work just like `1`, `2` and `3`. Keep what was typed in `typedReason`, switch on a lower-case copy, and give each word a case line of its own, sharing its number's block. The check types `Wren`, `Family` and `4`, so the output should be:

                    ```text
                    Gatekeeper: Halt! Who goes there?
                    Gatekeeper: Well met, Wren. What brings you to Emberfall?
                    1. Trade
                    2. Family
                    3. Adventure
                    Gatekeeper: Visiting family. That's cheap enough.
                    Gatekeeper: The toll is 1 gold.
                    Gatekeeper: How much gold do you have?
                    You pay 1 gold and have 3 left.
                    The gate swings open. Welcome to Emberfall, Wren.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string reason = Console.ReadLine() ?? "";
                    int toll;

                    switch (reason)
                    {
                        case "1":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(goldText, out int gold);

                    if (!isNumber)
                    {
                        Console.WriteLine("Gatekeeper: That's no number I know.");
                    }

                    bool canPay = isNumber && gold >= toll;
                    if (canPay)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }
                    """,
                ExpectedOutput = "Gatekeeper: Halt! Who goes there?\nGatekeeper: Well met, Wren. What brings you to Emberfall?\n1. Trade\n2. Family\n3. Adventure\nGatekeeper: Visiting family. That's cheap enough.\nGatekeeper: The toll is 1 gold.\nGatekeeper: How much gold do you have?\nYou pay 1 gold and have 3 left.\nThe gate swings open. Welcome to Emberfall, Wren.",
                Input = ["Wren", "Family", "4"],
                MustContain = ["ToLower()", "case \"family\":"],
                Hint = "string reason = typedReason.ToLower(); then stack case \"2\": and case \"family\": with nothing between them.",
                Solution = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string typedReason = Console.ReadLine() ?? "";
                    string reason = typedReason.ToLower();
                    int toll;

                    switch (reason)
                    {
                        case "1":
                        case "trade":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                        case "family":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                        case "adventure":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(goldText, out int gold);

                    if (!isNumber)
                    {
                        Console.WriteLine("Gatekeeper: That's no number I know.");
                    }

                    bool canPay = isNumber && gold >= toll;
                    if (canPay)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the password",
                Prompt = """
                    A player who can't pay gets one more chance. Add a bool `knowsPassword`, starting `false`. If she can't pay, print `Gatekeeper: Not enough. Unless you know the password?`, read the answer, and set `knowsPassword` to whether it's `ember`, with any capitals. Then turn the paying if statement into a chain: pay if she can, otherwise, if she knows the password, print `Gatekeeper: A friend of the Ember Guard. In you go.` and the gate line, otherwise sleep outside. The check types `Bram`, `1`, `2` and `EMBER`, so the output should be:

                    ```text
                    Gatekeeper: Halt! Who goes there?
                    Gatekeeper: Well met, Bram. What brings you to Emberfall?
                    1. Trade
                    2. Family
                    3. Adventure
                    Gatekeeper: Selling, are we? Merchants pay extra.
                    Gatekeeper: The toll is 5 gold.
                    Gatekeeper: How much gold do you have?
                    Gatekeeper: Not enough. Unless you know the password?
                    Gatekeeper: A friend of the Ember Guard. In you go.
                    The gate swings open. Welcome to Emberfall, Bram.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string typedReason = Console.ReadLine() ?? "";
                    string reason = typedReason.ToLower();
                    int toll;

                    switch (reason)
                    {
                        case "1":
                        case "trade":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                        case "family":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                        case "adventure":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(goldText, out int gold);

                    if (!isNumber)
                    {
                        Console.WriteLine("Gatekeeper: That's no number I know.");
                    }

                    bool canPay = isNumber && gold >= toll;
                    if (canPay)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }
                    """,
                ExpectedOutput = "Gatekeeper: Halt! Who goes there?\nGatekeeper: Well met, Bram. What brings you to Emberfall?\n1. Trade\n2. Family\n3. Adventure\nGatekeeper: Selling, are we? Merchants pay extra.\nGatekeeper: The toll is 5 gold.\nGatekeeper: How much gold do you have?\nGatekeeper: Not enough. Unless you know the password?\nGatekeeper: A friend of the Ember Guard. In you go.\nThe gate swings open. Welcome to Emberfall, Bram.",
                Input = ["Bram", "1", "2", "EMBER"],
                MustContain = ["bool knowsPassword", "if (!canPay)", "else if (knowsPassword)"],
                Hint = "knowsPassword = typedPassword.ToLower() == \"ember\"; stores the answer to the comparison. Declare knowsPassword before the if (!canPay) block, so it can be used after it.",
                Solution = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string typedReason = Console.ReadLine() ?? "";
                    string reason = typedReason.ToLower();
                    int toll;

                    switch (reason)
                    {
                        case "1":
                        case "trade":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                        case "family":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                        case "adventure":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(goldText, out int gold);

                    if (!isNumber)
                    {
                        Console.WriteLine("Gatekeeper: That's no number I know.");
                    }

                    bool canPay = isNumber && gold >= toll;
                    bool knowsPassword = false;

                    if (!canPay)
                    {
                        Console.WriteLine("Gatekeeper: Not enough. Unless you know the password?");
                        string typedPassword = Console.ReadLine() ?? "";
                        knowsPassword = typedPassword.ToLower() == "ember";
                    }
                    if (canPay)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else if (knowsPassword)
                    {
                        Console.WriteLine("Gatekeeper: A friend of the Ember Guard. In you go.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the wanted poster",
                Prompt = """
                    Before he opens the gate, the gatekeeper checks the wanted poster. Two names are on it: `Vex` and `Mara the Fox`, and they count with any capitals. Work out a bool `isWanted` with `||`, from a lower-case copy of the name. Put it first in the chain: a wanted hero gets `Gatekeeper: Vex? Your face is on the wanted poster. Guards!`, with the name as typed, and nothing else. The check types `Vex`, `3` and `50`, so the output should be:

                    ```text
                    Gatekeeper: Halt! Who goes there?
                    Gatekeeper: Well met, Vex. What brings you to Emberfall?
                    1. Trade
                    2. Family
                    3. Adventure
                    Gatekeeper: Another adventurer. Mind the wolves.
                    Gatekeeper: The toll is 3 gold.
                    Gatekeeper: How much gold do you have?
                    Gatekeeper: Vex? Your face is on the wanted poster. Guards!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string typedReason = Console.ReadLine() ?? "";
                    string reason = typedReason.ToLower();
                    int toll;

                    switch (reason)
                    {
                        case "1":
                        case "trade":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                        case "family":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                        case "adventure":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(goldText, out int gold);

                    if (!isNumber)
                    {
                        Console.WriteLine("Gatekeeper: That's no number I know.");
                    }

                    bool canPay = isNumber && gold >= toll;
                    bool knowsPassword = false;

                    if (!canPay)
                    {
                        Console.WriteLine("Gatekeeper: Not enough. Unless you know the password?");
                        string typedPassword = Console.ReadLine() ?? "";
                        knowsPassword = typedPassword.ToLower() == "ember";
                    }
                    if (canPay)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else if (knowsPassword)
                    {
                        Console.WriteLine("Gatekeeper: A friend of the Ember Guard. In you go.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }
                    """,
                ExpectedOutput = "Gatekeeper: Halt! Who goes there?\nGatekeeper: Well met, Vex. What brings you to Emberfall?\n1. Trade\n2. Family\n3. Adventure\nGatekeeper: Another adventurer. Mind the wolves.\nGatekeeper: The toll is 3 gold.\nGatekeeper: How much gold do you have?\nGatekeeper: Vex? Your face is on the wanted poster. Guards!",
                Input = ["Vex", "3", "50"],
                MustContain = ["bool isWanted", "||", "if (isWanted)"],
                Hint = "string lowerName = name.ToLower(); then compare lowerName with \"vex\" and with \"mara the fox\", joined by ||.",
                Solution = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string typedReason = Console.ReadLine() ?? "";
                    string reason = typedReason.ToLower();
                    int toll;

                    switch (reason)
                    {
                        case "1":
                        case "trade":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                        case "family":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                        case "adventure":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(goldText, out int gold);

                    if (!isNumber)
                    {
                        Console.WriteLine("Gatekeeper: That's no number I know.");
                    }

                    bool canPay = isNumber && gold >= toll;
                    bool knowsPassword = false;

                    if (!canPay)
                    {
                        Console.WriteLine("Gatekeeper: Not enough. Unless you know the password?");
                        string typedPassword = Console.ReadLine() ?? "";
                        knowsPassword = typedPassword.ToLower() == "ember";
                    }
                    string lowerName = name.ToLower();
                    bool isWanted = lowerName == "vex" || lowerName == "mara the fox";
                    if (isWanted)
                    {
                        Console.WriteLine($"Gatekeeper: {name}? Your face is on the wanted poster. Guards!");
                    }
                    else if (canPay)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else if (knowsPassword)
                    {
                        Console.WriteLine("Gatekeeper: A friend of the Ember Guard. In you go.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.4.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: one verdict",
                Prompt = """
                    Finish the gatekeeper. The gate line is now written twice, and a hero who's turned away never hears that the gate stays shut. Take the gate line out of the chain, and after it, work out `bool isLetIn` with `!`, `&&` and `||`: the hero gets in if she isn't wanted, and she can pay or knows the password. Then print `The gate swings open. Welcome to Emberfall, Bram.`, with the name, or `The gate stays shut.` That's the whole project. The check presses Enter, then types `fishing`, `lots` and `ash`, so the output should be:

                    ```text
                    Gatekeeper: Halt! Who goes there?
                    Gatekeeper: No name? Then I'll call you Stranger.
                    Gatekeeper: Well met, Stranger. What brings you to Emberfall?
                    1. Trade
                    2. Family
                    3. Adventure
                    Gatekeeper: Can't say? Then you'll pay like a smuggler.
                    Gatekeeper: The toll is 10 gold.
                    Gatekeeper: How much gold do you have?
                    Gatekeeper: That's no number I know.
                    Gatekeeper: Not enough. Unless you know the password?
                    Gatekeeper: Then you'll sleep outside the walls tonight.
                    The gate stays shut.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string typedReason = Console.ReadLine() ?? "";
                    string reason = typedReason.ToLower();
                    int toll;

                    switch (reason)
                    {
                        case "1":
                        case "trade":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                        case "family":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                        case "adventure":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(goldText, out int gold);

                    if (!isNumber)
                    {
                        Console.WriteLine("Gatekeeper: That's no number I know.");
                    }

                    bool canPay = isNumber && gold >= toll;
                    bool knowsPassword = false;

                    if (!canPay)
                    {
                        Console.WriteLine("Gatekeeper: Not enough. Unless you know the password?");
                        string typedPassword = Console.ReadLine() ?? "";
                        knowsPassword = typedPassword.ToLower() == "ember";
                    }
                    string lowerName = name.ToLower();
                    bool isWanted = lowerName == "vex" || lowerName == "mara the fox";
                    if (isWanted)
                    {
                        Console.WriteLine($"Gatekeeper: {name}? Your face is on the wanted poster. Guards!");
                    }
                    else if (canPay)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else if (knowsPassword)
                    {
                        Console.WriteLine("Gatekeeper: A friend of the Ember Guard. In you go.");
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }
                    """,
                ExpectedOutput = "Gatekeeper: Halt! Who goes there?\nGatekeeper: No name? Then I'll call you Stranger.\nGatekeeper: Well met, Stranger. What brings you to Emberfall?\n1. Trade\n2. Family\n3. Adventure\nGatekeeper: Can't say? Then you'll pay like a smuggler.\nGatekeeper: The toll is 10 gold.\nGatekeeper: How much gold do you have?\nGatekeeper: That's no number I know.\nGatekeeper: Not enough. Unless you know the password?\nGatekeeper: Then you'll sleep outside the walls tonight.\nThe gate stays shut.",
                Input = ["", "fishing", "lots", "ash"],
                MustContain = ["bool isLetIn", "!isWanted", "(canPay || knowsPassword)"],
                Hint = "bool isLetIn = !isWanted && (canPay || knowsPassword); The brackets keep the || together as one question.",
                Solution = """
                    Console.WriteLine("Gatekeeper: Halt! Who goes there?");
                    string name = Console.ReadLine() ?? "";

                    if (name == "")
                    {
                        name = "Stranger";
                        Console.WriteLine("Gatekeeper: No name? Then I'll call you Stranger.");
                    }

                    Console.WriteLine($"Gatekeeper: Well met, {name}. What brings you to Emberfall?");
                    Console.WriteLine("1. Trade");
                    Console.WriteLine("2. Family");
                    Console.WriteLine("3. Adventure");
                    string typedReason = Console.ReadLine() ?? "";
                    string reason = typedReason.ToLower();
                    int toll;

                    switch (reason)
                    {
                        case "1":
                        case "trade":
                            toll = 5;
                            Console.WriteLine("Gatekeeper: Selling, are we? Merchants pay extra.");
                            break;
                        case "2":
                        case "family":
                            toll = 1;
                            Console.WriteLine("Gatekeeper: Visiting family. That's cheap enough.");
                            break;
                        case "3":
                        case "adventure":
                            toll = 3;
                            Console.WriteLine("Gatekeeper: Another adventurer. Mind the wolves.");
                            break;
                        default:
                            toll = 10;
                            Console.WriteLine("Gatekeeper: Can't say? Then you'll pay like a smuggler.");
                            break;
                    }

                    Console.WriteLine($"Gatekeeper: The toll is {toll} gold.");
                    Console.WriteLine("Gatekeeper: How much gold do you have?");
                    string goldText = Console.ReadLine() ?? "";
                    bool isNumber = int.TryParse(goldText, out int gold);

                    if (!isNumber)
                    {
                        Console.WriteLine("Gatekeeper: That's no number I know.");
                    }

                    bool canPay = isNumber && gold >= toll;
                    bool knowsPassword = false;

                    if (!canPay)
                    {
                        Console.WriteLine("Gatekeeper: Not enough. Unless you know the password?");
                        string typedPassword = Console.ReadLine() ?? "";
                        knowsPassword = typedPassword.ToLower() == "ember";
                    }
                    string lowerName = name.ToLower();
                    bool isWanted = lowerName == "vex" || lowerName == "mara the fox";
                    if (isWanted)
                    {
                        Console.WriteLine($"Gatekeeper: {name}? Your face is on the wanted poster. Guards!");
                    }
                    else if (canPay)
                    {
                        gold -= toll;
                        Console.WriteLine($"You pay {toll} gold and have {gold} left.");
                    }
                    else if (knowsPassword)
                    {
                        Console.WriteLine("Gatekeeper: A friend of the Ember Guard. In you go.");
                    }
                    else
                    {
                        Console.WriteLine("Gatekeeper: Then you'll sleep outside the walls tonight.");
                    }

                    bool isLetIn = !isWanted && (canPay || knowsPassword);

                    if (isLetIn)
                    {
                        Console.WriteLine($"The gate swings open. Welcome to Emberfall, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.4.11.d1",
                Prompt = """
                    A hero on the wanted poster who knows the password is let straight in. The gate should stay shut for anyone who's wanted. Fix the condition so it prints:

                    ```text
                    The gate stays shut.
                    ```
                    """,
                BrokenCode = """
                    bool isWanted = true;
                    bool canPay = false;
                    bool knowsPassword = true;

                    bool isLetIn = !isWanted && canPay || knowsPassword;

                    if (isLetIn)
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
                ExpectedOutput = "The gate stays shut.",
                Hint = "Without brackets, && is worked out before ||, so knowsPassword on its own is enough. Which part should go in brackets?",
                Solution = """
                    bool isWanted = true;
                    bool canPay = false;
                    bool knowsPassword = true;

                    bool isLetIn = !isWanted && (canPay || knowsPassword);

                    if (isLetIn)
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why build a program like this in small steps?",
                null,
                ["When something breaks, it's almost always in the part you just added", "The compiler can only check short programs", "Small steps make the program run faster", "C# needs each step in a separate file"],
                0,
                "Running after every small step means a new problem can only be in the little bit of code that's new."),
            new QuizQuestion(
                "The toll is 3 gold. Which amounts are most worth testing?",
                null,
                ["2, 3 and 4: either side of the edge, and the edge itself", "Only 3", "Only big amounts, such as 100", "Only text that isn't a number"],
                0,
                "Mistakes such as > instead of >= only show up right on the edge, so test the edge and its neighbours."),
            new QuizQuestion(
                "Why does every case of the toll switch, default included, set toll?",
                null,
                ["So toll has a value on every path; otherwise using it after the switch is CS0165", "Because a switch must have exactly four cases", "So the program runs faster", "It doesn't need to"],
                0,
                "The compiler checks every path. If any case left toll without a value, it couldn't be used after the switch."),
            new QuizQuestion(
                "What does this condition mean?",
                "!isWanted && (canPay || knowsPassword)",
                ["Not wanted, and either able to pay or knowing the password", "Wanted, or able to pay", "Not wanted, or knowing the password", "Able to pay and knowing the password"],
                0,
                "The brackets make canPay || knowsPassword one question, and && joins it to !isWanted."),
            new QuizQuestion(
                "Why does the gatekeeper compare name.ToLower() with \"vex\"?",
                null,
                ["So Vex, VEX and vex all match", "So the name is printed in lower case", "Because == only works on lower-case text", "To make the name shorter"],
                0,
                "A lower-case copy of the name matches lower-case text whatever capitals the player typed."),
        ],
        RecapCards =
        [
            new RecapCard("1.4.11.c1", "How do programmers build a program full of decisions?", "A thin slice at a time: get one part working, run it, then add the next."),
            new RecapCard("1.4.11.c2", "How do you test a program with many paths?", "Plan runs that between them reach every block, including the edges, and run them all again after every change."),
            new RecapCard("1.4.11.c3", "How can a variable set in a switch be used after it?", "Give it a value in every case, default included, so it has one on every path."),
        ],
    };
}
