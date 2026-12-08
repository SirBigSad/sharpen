namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.19, Problem solving: breaking a problem into steps, planning them in pseudocode, building the plan a piece at
/// a time with stubs, keeping code readable and refactoring it, and spotting the mistakes every beginner makes. The
/// project plans and builds a small text adventure from an empty file.
/// </summary>
internal static class Unit_1_19
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        BreakingProblemsDown(),
        Pseudocode(),
        FromPlanToCode(),
        WritingReadableCode(),
        CommonBeginnerMistakes(),
        ProjectMiniAdventure(),
    ];

    private static LessonContent BreakingProblemsDown() => new()
    {
        LessonId = "1.19.1",
        Concept = """
            Some problems are too big to write in one go. "Run the inn" is too big. So is "run a fight". But "print the price of a room" is one line, and you could write it without stopping to think. Most of programming is turning big problems into small ones like that.

            **Decomposition** is breaking a big problem into smaller ones, until each is small enough to solve on its own. You solve the small ones one at a time, then put them together.

            Think of a quest in your journal. Nobody hands you "save the village" and walks off. The journal breaks it down: talk to the miller, follow the tracks to the den, drive out the wolves, go back for the reward. Each step is something you know how to do.

            **A problem, broken down.** After training, you want a report: given the hits a hero landed on the dummy, show the total damage, the best hit and a rating. As steps:

            1. Add up the hits.
            2. Find the best hit.
            3. Choose a rating from the total.
            4. Print the report.

            You've done each of these before: adding up and keeping the best are from lesson 1.5.5. So each step becomes a method or a line, and the top of the program reads like the list:

            ```
            int[] hits = [12, 7, 15, 9];

            int total = Total(hits);
            int best = Best(hits);
            Console.WriteLine($"Total damage: {total}");
            Console.WriteLine($"Best hit: {best}");
            Console.WriteLine($"Rating: {Rating(total)}");

            int Total(int[] values)
            {
                int sum = 0;
                foreach (int value in values)
                {
                    sum += value;
                }
                return sum;
            }

            int Best(int[] values)
            {
                int highest = values[0];
                foreach (int value in values)
                {
                    if (value > highest)
                    {
                        highest = value;
                    }
                }
                return highest;
            }

            string Rating(int damage) => damage >= 40 ? "fierce" : "steady";
            ```

            ```text
            Total damage: 43
            Best hit: 15
            Rating: fierce
            ```

            **Piece by piece:**

            - The statements at the top are the plan, turned into code. You can see what the program does without reading how any step works.
            - Adding up and finding the best each need a loop, so each got a method, named for its job. Choosing the rating is a rule, so it got a short method too.
            - What a step needs became its parameters: Total needs the hits. What it hands back became its return value: one number.
            - Printing is one line for each part of the report, so it stayed at the top.

            **How to break a problem down:**

            1. Say the whole problem in one sentence, with what goes in and what comes out.
            2. List the steps in order, each starting with a verb: add, find, choose, print.
            3. Look hard at each step. If you can't see how to write it in a few lines, break it down again.
            4. Give each step that's more than a line or two its own method, named for its job.
            5. Ask what each step needs and what it hands back. Those are its parameters and its return value.

            **Clues in the words.** "For each" and "until" mean a loop. "If" and "depending on" mean a decision. "The total", "the best" and "how many" mean a variable that a loop keeps up to date.

            **Signs a step is still too big:**

            - You need the word "and" to say what it does.
            - You can't say what goes in and what comes out.
            - You can't picture the code for it.

            **Errors you'll meet on the way:**

            - Calling a step you haven't written yet: **CS0103**, The name 'Best' does not exist in the current context.
            - A method that should hand back a value, but whose body doesn't return one yet: **CS0161**, not all code paths return a value.
            """,
        UnderTheHood = """
            **Why it works for people.** People can only keep a few things in mind at once. A sixty-line block asks you to juggle all of it. A method with a good name is one thing: once Best works, you can use it without remembering how it works inside.

            **What it costs the computer.** Almost nothing. Calling a method takes a few instructions, and for small methods the JIT compiler often copies the method's code straight into the place that calls it, so no call is left at all. Write for the person reading; the runtime takes care of speed.

            **Top-down and bottom-up.** Breaking a problem down from the whole to its parts is called working top-down. Working bottom-up is the opposite: you start with small pieces you're sure of, such as Total, and build upwards. Programmers mix the two: plan from the top, then build and check the pieces one at a time. Lesson 1.19.3 shows how.

            **Pieces you can check.** A method with clear inputs and a clear result can be checked on its own: call Total with three hits of 1, 2 and 3, and see whether it gives 6. Unit 4.4 turns checks like that into tests that run every time you change the code.
            """,
        Examples =
        [
            new WorkedExample(
                "From one sentence to a program",
                """
                int gold = 50;
                int price = 12;
                int wanted = 3;

                int cost = Cost(price, wanted);
                if (CanAfford(gold, cost))
                {
                    gold -= cost;
                    Console.WriteLine($"You buy {wanted} potions for {cost} gold.");
                }
                else
                {
                    Console.WriteLine("You can't afford that.");
                }
                Console.WriteLine($"Gold left: {gold}");

                int Cost(int each, int count) => each * count;

                bool CanAfford(int purse, int amount) => purse >= amount;
                """,
                """
                The sentence was: given the hero's gold, a price and how many potions they want, buy them if they can afford it. The steps were: work out the cost, check it, pay, and print what happened.

                - Working out the cost and checking it are rules, so each got a method with a name that says what it does.
                - Paying and printing are a line each, so they stayed where they are.
                - It prints `You buy 3 potions for 36 gold.` and then `Gold left: 14`.

                **Try this:** change `wanted` to 5. The cost is 60, CanAfford says no, and the else branch runs instead.
                """),
            new WorkedExample(
                "A step that was too big",
                """
                string[] names = ["Ayla", "Al", "Bram7", "dain"];

                foreach (string name in names)
                {
                    Console.WriteLine($"{name}: {Verdict(name)}");
                }

                string Verdict(string candidate)
                {
                    if (!HasGoodLength(candidate))
                    {
                        return "use 3 to 12 letters";
                    }
                    if (!IsAllLetters(candidate))
                    {
                        return "letters only";
                    }
                    if (!char.IsUpper(candidate[0]))
                    {
                        return "start with a capital";
                    }
                    return "ok";
                }

                bool HasGoodLength(string text) => text.Length >= 3 && text.Length <= 12;

                bool IsAllLetters(string text)
                {
                    foreach (char character in text)
                    {
                        if (!char.IsLetter(character))
                        {
                            return false;
                        }
                    }
                    return true;
                }
                """,
                """
                "Check a hero's name" was too big for one condition, so it was broken into three rules, each with a method of its own. Verdict uses them one at a time, with guard clauses from lesson 1.12.5.

                It prints:

                ```text
                Ayla: ok
                Al: use 3 to 12 letters
                Bram7: letters only
                dain: start with a capital
                ```

                Each name breaks a different rule, so every rule gets checked. Adding a fourth rule would mean one more small method and one more if.

                **Try this:** add `"Wren Ash"` to the array. A space isn't a letter, so which answer does it get?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Greet();
                Fight();
                Reward();

                void Greet() => Console.Write("A");
                void Reward() => Console.Write("C");
                void Fight() => Console.Write("B");
                """,
                "What does this print?",
                ["ABC", "ACB", "CBA", "Nothing: the methods are written in the wrong order"],
                0,
                "Methods run when they're called, in the order of the calls. The order they're written in at the bottom doesn't matter."),
            new PredictQuestion(
                """
                int[] hits = [5, 8, 4];
                Console.WriteLine(Total(hits) - Best(hits));

                int Total(int[] values)
                {
                    int sum = 0;
                    foreach (int value in values)
                    {
                        sum += value;
                    }
                    return sum;
                }

                int Best(int[] values)
                {
                    int highest = values[0];
                    foreach (int value in values)
                    {
                        if (value > highest)
                        {
                            highest = value;
                        }
                    }
                    return highest;
                }
                """,
                "What does this print?",
                ["9", "17", "8", "25"],
                0,
                "Total gives back 17 and Best gives back 8, so the line prints 17 - 8, which is 9. Each step is easy to check on its own."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.19.1.e1",
                Tier = ExerciseTier.Core,
                Title = "The quest notice",
                Prompt = """
                    Printing a quest notice breaks down into three steps: the title, the reward and who to ask. Write a method for each at the bottom of the file, `ShowTitle()`, `ShowReward(int gold)` and `ShowGiver(string name)`, and call them in order at the top, so the program prints:

                    ```text
                    QUEST: The Lost Ring
                    Reward: 30 gold
                    Ask for: Marta at the mill
                    ```
                    """,
                ExpectedOutput = "QUEST: The Lost Ring\nReward: 30 gold\nAsk for: Marta at the mill",
                MustContain = ["void ShowTitle()", "void ShowReward(int ", "void ShowGiver(string "],
                Hint = "Each method prints one line. The top of the program is three calls: ShowTitle(); then ShowReward(30); then ShowGiver(\"Marta\");.",
                Solution = """
                    ShowTitle();
                    ShowReward(30);
                    ShowGiver("Marta");

                    void ShowTitle() => Console.WriteLine("QUEST: The Lost Ring");

                    void ShowReward(int gold) => Console.WriteLine($"Reward: {gold} gold");

                    void ShowGiver(string name) => Console.WriteLine($"Ask for: {name} at the mill");
                    """,
            },
            new Exercise
            {
                Id = "1.19.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Weigh the bag",
                Prompt = """
                    Write a method `int TotalWeight(int[] items)` that adds up the weights it's given and hands back the total. At the top, make an array holding the weights 3, 5, 2 and 8, call the method, and print:

                    ```text
                    Bag weight: 18
                    ```
                    """,
                ExpectedOutput = "Bag weight: 18",
                MustContain = ["int TotalWeight(int[] "],
                MustNotContain = ["18"],
                Hint = "Inside the method: a total that starts at 0, a foreach that adds each weight to it, and return total; at the end.",
                Solution = """
                    int[] weights = [3, 5, 2, 8];
                    Console.WriteLine($"Bag weight: {TotalWeight(weights)}");

                    int TotalWeight(int[] items)
                    {
                        int total = 0;
                        foreach (int weight in items)
                        {
                            total += weight;
                        }
                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Pull out the price",
                Prompt = """
                    This program works out a price in the middle of everything else, so the rule can only price one hero. Move the price step into a method, `int PriceFor(int fullPrice, int heroLevel)`, at the bottom of the file. Then use it twice, to print the price for a level 12 hero and for a level 30 hero:

                    ```text
                    Price for a level 12 hero: 25 gold
                    Price for a level 30 hero: 10 gold
                    ```
                    """,
                StarterCode = """
                    int basePrice = 40;
                    int level = 12;

                    // 5 gold off for every 4 levels, but never below 10
                    int price = basePrice - level / 4 * 5;
                    if (price < 10)
                    {
                        price = 10;
                    }
                    Console.WriteLine($"Price for a level {level} hero: {price} gold");
                    """,
                ExpectedOutput = "Price for a level 12 hero: 25 gold\nPrice for a level 30 hero: 10 gold",
                MustContain = ["int PriceFor(int "],
                MustNotContain = ["25 gold", "10 gold"],
                Hint = "The lines that work out the price, the if included, go inside the method, using its parameters. It ends with return price;.",
                Solution = """
                    int basePrice = 40;

                    Console.WriteLine($"Price for a level 12 hero: {PriceFor(basePrice, 12)} gold");
                    Console.WriteLine($"Price for a level 30 hero: {PriceFor(basePrice, 30)} gold");

                    // 5 gold off for every 4 levels, but never below 10
                    int PriceFor(int fullPrice, int heroLevel)
                    {
                        int price = fullPrice - heroLevel / 4 * 5;
                        if (price < 10)
                        {
                            price = 10;
                        }
                        return price;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Rest at the inn",
                Prompt = """
                    Resting heals 25 health a night, but never above the hero's maximum. Write `int HealthAfterRest(int current, int maximum, int nights)`, which hands back the health after resting, using `Math.Min` to stop at the maximum. A hero has 31 health out of 90. Use the method to print:

                    ```text
                    After 1 night: 56 of 90
                    After 3 nights: 90 of 90
                    ```
                    """,
                ExpectedOutput = "After 1 night: 56 of 90\nAfter 3 nights: 90 of 90",
                MustContain = ["int HealthAfterRest(int ", "Math.Min("],
                MustNotContain = ["56"],
                Hint = "The health after resting is current + nights * 25. Math.Min of that and the maximum gives whichever is smaller.",
                Solution = """
                    int health = 31;
                    int maxHealth = 90;

                    Console.WriteLine($"After 1 night: {HealthAfterRest(health, maxHealth, 1)} of {maxHealth}");
                    Console.WriteLine($"After 3 nights: {HealthAfterRest(health, maxHealth, 3)} of {maxHealth}");

                    int HealthAfterRest(int current, int maximum, int nights) => Math.Min(current + nights * 25, maximum);
                    """,
            },
            new Exercise
            {
                Id = "1.19.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the training report",
                Prompt = """
                    Without looking back, write the training report from this lesson for the hits 9, 14, 6, 8 and 2. Break it into three methods: `Total` and `Best`, which each take the array of hits, and `Rating`, which takes the total and gives back `fierce` for 40 or more and `steady` for anything less. It should print:

                    ```text
                    Total damage: 39
                    Best hit: 14
                    Rating: steady
                    ```
                    """,
                ExpectedOutput = "Total damage: 39\nBest hit: 14\nRating: steady",
                MustContain = ["int Total(int[] ", "int Best(int[] ", "string Rating(int "],
                MustNotContain = ["39"],
                Hint = "Total is a running total. Best starts with the first hit and replaces it whenever a bigger one comes along. Rating can be one line with ?:.",
                Solution = """
                    int[] hits = [9, 14, 6, 8, 2];

                    int total = Total(hits);
                    Console.WriteLine($"Total damage: {total}");
                    Console.WriteLine($"Best hit: {Best(hits)}");
                    Console.WriteLine($"Rating: {Rating(total)}");

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int Best(int[] values)
                    {
                        int highest = values[0];
                        foreach (int value in values)
                        {
                            if (value > highest)
                            {
                                highest = value;
                            }
                        }
                        return highest;
                    }

                    string Rating(int damage) => damage >= 40 ? "fierce" : "steady";
                    """,
            },
            new Exercise
            {
                Id = "1.19.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Write the missing steps",
                Prompt = """
                    The top of this program is written, but its two steps aren't, so the compiler reports **CS0103**: The name 'ShowStatus' does not exist in the current context. Write them at the bottom: `ShowStatus` prints the health and potions as below, and `DrinkPotion` hands back the health after a potion, which heals 25. It should print:

                    ```text
                    Health 40, potions 2
                    Health 65, potions 1
                    ```
                    """,
                StarterCode = """
                    int heroHealth = 40;
                    int potions = 2;

                    ShowStatus(heroHealth, potions);
                    heroHealth = DrinkPotion(heroHealth);
                    potions--;
                    ShowStatus(heroHealth, potions);
                    """,
                ExpectedOutput = "Health 40, potions 2\nHealth 65, potions 1",
                MustContain = ["void ShowStatus(int ", "int DrinkPotion(int "],
                Hint = "Look at how each one is called. ShowStatus takes two ints and gives nothing back, so it's void. DrinkPotion takes the health and its answer is stored, so it returns an int.",
                Solution = """
                    int heroHealth = 40;
                    int potions = 2;

                    ShowStatus(heroHealth, potions);
                    heroHealth = DrinkPotion(heroHealth);
                    potions--;
                    ShowStatus(heroHealth, potions);

                    void ShowStatus(int health, int potionCount) => Console.WriteLine($"Health {health}, potions {potionCount}");

                    int DrinkPotion(int health) => health + 25;
                    """,
            },
            new Exercise
            {
                Id = "1.19.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Split the loot",
                Prompt = """
                    A party of Ayla, Bram and Cole shares 100 gold. Splitting it breaks down into three steps: work out each share, work out what's left over, and hand it out, with whatever's left over going to the leader, the first in the party. Write `int ShareEach(int total, int people)` and `int Leftover(int total, int people)`, and use them in a loop over the party to print:

                    ```text
                    Ayla gets 34 gold
                    Bram gets 33 gold
                    Cole gets 33 gold
                    ```
                    """,
                ExpectedOutput = "Ayla gets 34 gold\nBram gets 33 gold\nCole gets 33 gold",
                MustContain = ["int ShareEach(int ", "int Leftover(int "],
                MustNotContain = ["33", "34"],
                Hint = "Each share is integer division, total / people, and what's left is the remainder, total % people. In the loop, the leader is at index 0.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int gold = 100;

                    int share = ShareEach(gold, party.Length);
                    int leftover = Leftover(gold, party.Length);
                    for (int i = 0; i < party.Length; i++)
                    {
                        int amount = i == 0 ? share + leftover : share;
                        Console.WriteLine($"{party[i]} gets {amount} gold");
                    }

                    int ShareEach(int total, int people) => total / people;

                    int Leftover(int total, int people) => total % people;
                    """,
            },
            new Exercise
            {
                Id = "1.19.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Level from XP",
                Prompt = """
                    A hero's level comes from their XP. This array holds the XP needed to reach levels 1 to 5: level 1 at 0 XP, level 2 at 165, level 3 at 348, and so on.

                    ```
                    int[] levelAt = [0, 165, 348, 551, 776];
                    ```

                    Break the problem down into two methods:

                    - `int LevelFor(int xp, int[] thresholds)` gives back the highest level whose XP the hero has reached.
                    - `int XpToNext(int xp, int[] thresholds)` gives back how much more XP the next level needs, or 0 at the top level.

                    Then, at the top, print a line for each of these XP values: 0, 200, 550, 551 and 776. A hero at the top level gets `max level` instead of the XP to the next one:

                    ```text
                    XP 0: level 1, 165 to next
                    XP 200: level 2, 148 to next
                    XP 550: level 3, 1 to next
                    XP 551: level 4, 225 to next
                    XP 776: level 5, max level
                    ```
                    """,
                ExpectedOutput = "XP 0: level 1, 165 to next\nXP 200: level 2, 148 to next\nXP 550: level 3, 1 to next\nXP 551: level 4, 225 to next\nXP 776: level 5, max level",
                MustContain = ["int LevelFor(int ", "int XpToNext(int "],
                MustNotContain = ["148", "225"],
                Hint = "In LevelFor, loop over the thresholds and remember i + 1 each time the XP is at least thresholds[i]. In XpToNext, the next level's XP is at index level, because levels count from 1 and indexes from 0.",
                Solution = """
                    int[] levelAt = [0, 165, 348, 551, 776];
                    int[] samples = [0, 200, 550, 551, 776];

                    foreach (int xp in samples)
                    {
                        int level = LevelFor(xp, levelAt);
                        if (level == levelAt.Length)
                        {
                            Console.WriteLine($"XP {xp}: level {level}, max level");
                        }
                        else
                        {
                            Console.WriteLine($"XP {xp}: level {level}, {XpToNext(xp, levelAt)} to next");
                        }
                    }

                    int LevelFor(int xp, int[] thresholds)
                    {
                        int reached = 0;
                        for (int i = 0; i < thresholds.Length; i++)
                        {
                            if (xp >= thresholds[i])
                            {
                                reached = i + 1;
                            }
                        }
                        return reached;
                    }

                    int XpToNext(int xp, int[] thresholds)
                    {
                        int current = LevelFor(xp, thresholds);
                        if (current == thresholds.Length)
                        {
                            return 0;
                        }
                        return thresholds[current] - xp;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.19.1.d1",
                Prompt = """
                    The steps of this shop are right, but one is in the wrong place: the hero pays before the check, so they lose gold they don't have. Fix it so it prints:

                    ```text
                    You can't afford the sword.
                    Gold: 20
                    ```
                    """,
                BrokenCode = """
                    int gold = 20;
                    int price = 35;

                    gold = Pay(gold, price);
                    if (CanAfford(gold, price))
                    {
                        Console.WriteLine("You buy the sword.");
                    }
                    else
                    {
                        Console.WriteLine("You can't afford the sword.");
                    }
                    Console.WriteLine($"Gold: {gold}");

                    int Pay(int purse, int amount) => purse - amount;

                    bool CanAfford(int purse, int amount) => purse >= amount;
                    """,
                ExpectedOutput = "You can't afford the sword.\nGold: 20",
                Hint = "Paying should only happen when the check says yes. Which block should the payment be in?",
                Solution = """
                    int gold = 20;
                    int price = 35;

                    if (CanAfford(gold, price))
                    {
                        gold = Pay(gold, price);
                        Console.WriteLine("You buy the sword.");
                    }
                    else
                    {
                        Console.WriteLine("You can't afford the sword.");
                    }
                    Console.WriteLine($"Gold: {gold}");

                    int Pay(int purse, int amount) => purse - amount;

                    bool CanAfford(int purse, int amount) => purse >= amount;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is decomposition?",
                null,
                ["Breaking a big problem into smaller ones, until each can be solved on its own", "Writing a whole program as one long block", "Removing the parts of a program you don't need", "Turning C# into IL"],
                0,
                "Decomposition is breaking a problem down. Each small piece becomes a few lines or a method, and together they solve the whole thing."),
            new QuizQuestion(
                "Which of these steps is still too big to write as it is?",
                null,
                ["Run the shop and save the game", "Add 25 to the health", "Print the gold", "Check that the gold is at least the price"],
                0,
                "It needs \"and\" to say what it does, and each half is a big job of its own. Break it down again until every step is one you can picture in code."),
            new QuizQuestion(
                "A step works out a potion's price from the base price and the hero's level. As a method, what are its parameters?",
                null,
                ["The base price and the level", "Only the price it works out", "Nothing: a method can't be given values", "The base price, the level and the price it works out"],
                0,
                "Parameters are what the step needs. The price it works out is what it hands back, so that's its return value, not a parameter."),
            new QuizQuestion(
                "In a description of a problem, which words usually mean a loop?",
                null,
                ["\"For each\" and \"until\"", "\"If\" and \"depending on\"", "\"Print\" and \"show\"", "\"Total\" and \"best\""],
                0,
                "\"For each\" and \"until\" describe something repeated. \"If\" means a decision, and \"total\" and \"best\" mean a variable a loop keeps up to date."),
            new QuizQuestion(
                "Why does the top of a well broken-down program read like a list?",
                null,
                ["Each step is a call to a method named for its job", "The compiler sorts the statements into a list", "Methods have to be written at the top", "Comments are turned into code"],
                0,
                "When each step is a method with a clear name, the calls at the top say what happens, in order, and the detail lives in the methods."),
        ],
        RecapCards =
        [
            new RecapCard("1.19.1.c1", "What is decomposition?", "Breaking a big problem into smaller ones, until each is small enough to solve on its own."),
            new RecapCard("1.19.1.c2", "How can you tell a step is still too big?", "You need \"and\" to say what it does, or you can't say what goes in and what comes out."),
            new RecapCard("1.19.1.c3", "When a step becomes a method, what decides its parameters and return type?", "What the step needs becomes its parameters. What it hands back becomes its return value."),
        ],
    };

    private static LessonContent Pseudocode() => new()
    {
        LessonId = "1.19.2",
        Concept = """
            Before you write a program, it helps to know what it should do, step by step. **Pseudocode** is the steps of a program written in plain English first, before turning them into code. It has the shape of a program, with the steps in order and the steps inside a loop or a decision indented under it, but none of C#'s rules: no semicolons, no types, no brackets.

            Why bother? Writing code makes you think about two things at once: what should happen, and how to say it in C#. Pseudocode lets you get the first one right on its own. A mistake in your thinking shows up in the plan, where it's quick to fix, instead of hiding under a pile of compiler errors.

            It's like a battle plan scratched in the dirt with a stick before the fight. It's rough and quick, nobody minds the spelling, and it catches a bad idea while it's still easy to change.

            **A plan in pseudocode.** A trader only buys items worth at least 10 gold, and you want to know how much you'll get for your bag:

            ```text
            set the total to 0
            for each item's value in the bag
                if the value is at least 10
                    add the value to the total
            print the total
            ```

            **The same plan, turned into code.** Type each line of the plan as a comment, then write its code underneath:

            ```
            int[] values = [4, 12, 30, 7];

            // set the total to 0
            int total = 0;
            // for each item's value in the bag
            foreach (int value in values)
            {
                // if the value is at least 10
                if (value >= 10)
                {
                    // add the value to the total
                    total += value;
                }
            }
            // print the total
            Console.WriteLine($"The trader pays {total} gold.");
            ```

            ```text
            The trader pays 42 gold.
            ```

            Each line of the plan turned into a line or two of C#. Once the code works, keep the comments that name a step or say why, and delete the ones that only repeat the code.

            **How to write it:**

            - One action per line, starting with a verb: set, read, add, print.
            - Indent the steps that belong inside a loop or a decision.
            - Name what you keep track of: the total, the best so far, the rounds.
            - Stop adding detail when each line would turn into a line or two of C#.

            There's no official way to write pseudocode. Write whatever reads clearly to you.

            **Turning words into C#.** Most lines of a plan match something you already know:

            - "For each" is foreach, and "repeat while" is while.
            - "If ... otherwise" is if and else.
            - "Repeat until" is while with the opposite condition. C# has no until, so "repeat until the wolf's health is 0 or less" becomes `while (wolfHealth > 0)`.
            - "At least 10" is `>= 10`, and "more than 10" is `> 10`.
            - "At most 10" is `<= 10`, and "less than 10" or "fewer than 10" is `< 10`.
            - "From 5 to 10" usually includes both ends: `level >= 5 && level <= 10`.

            **Check the plan before you code it.** Walk through it with a tiny example, the way you traced code in lesson 1.6.1: two items, or a wolf with 10 health. If the plan is wrong, it's wrong in English too, and it's much quicker to fix there.

            **Common mistakes:**

            - Too vague: "handle the fight" isn't a step yet. Break it down, as in lesson 1.19.1.
            - Too detailed: C# with the semicolons left off. That skips the thinking the plan is for.
            - "More than" turned into `>=`. The plan was right, but the code isn't.
            - "Until" copied straight across: `while (wolfHealth <= 0)` asks the opposite of what you meant, so the loop never runs at all.
            - A line of the plan left in the code without `//` in front. The compiler tries to read the English as C#, and reports a pile of errors.
            """,
        UnderTheHood = """
            **The compiler never sees it.** Comments are skipped when your code is compiled, so a plan kept as comments isn't in the IL at all. It costs nothing when the program runs, however long it is.

            **Patterns behind the words.** Most lines of pseudocode are one of a few patterns you already know: a counter, a running total, the best so far, a loop that stops at a condition. Spotting the pattern is what makes translating quick. "Find the cheapest potion that heals at least 30" is the best so far with a filter: a variable for the best, a loop, and an if with two conditions.

            **Flipping a condition.** A while loop keeps going while its condition is true, so "until" needs the opposite. Flip each comparison: `>` becomes `<=`, and `==` becomes `!=`. When there are two parts, flip each one and swap `&&` with `||`: "until the wolf falls or you run out of arrows" becomes `while (wolfHealth > 0 && arrows > 0)`. Those are De Morgan's laws, from lesson 1.12.6.

            **Check first, or act first?** "Repeat until" usually means check first, which is while. If the plan says "do this, then check", that's do-while (lesson 1.5.7), which always runs at least once.

            **How algorithms are shared.** Books and websites often describe an algorithm in pseudocode, because pseudocode works for every language. When you look up how to do something, such as sorting or finding a way through a maze, you'll often find pseudocode to turn into C#.
            """,
        Examples =
        [
            new WorkedExample(
                "Plan, then code",
                """
                int[] heals = [10, 25, 20, 5, 40];

                // set the count to 0
                int strong = 0;
                // for each potion
                foreach (int heal in heals)
                {
                    // if it heals at least 20, add 1 to the count
                    if (heal >= 20)
                    {
                        strong++;
                    }
                }
                // print the count
                Console.WriteLine($"Strong potions: {strong}");
                """,
                """
                The plan was four lines of English, and each one is still there as a comment, with its code underneath.

                It prints `Strong potions: 3`: the potions that heal 25, 20 and 40. "At least 20" became `>= 20`, so the potion that heals exactly 20 counts.

                **Try this:** change `>=` to `>`. Now it prints 2, because that's what "more than 20" means. Which one did the plan ask for?
                """),
            new WorkedExample(
                "Repeat until, the C# way",
                """
                // set the wolf's health to 30, and the hits to 0
                int wolfHealth = 30;
                int hits = 0;

                // repeat until the wolf's health is 0 or less
                while (wolfHealth > 0)
                {
                    // take 8 off the wolf's health, and add 1 to the hits
                    wolfHealth -= 8;
                    hits++;
                }

                // print how many hits it took
                Console.WriteLine($"The wolf falls after {hits} hits.");
                """,
                """
                The plan says "until the wolf's health is 0 or less". C# has no until, so the loop asks the opposite: keep going while the wolf's health is more than 0.

                The health goes 30, 22, 14, 6 and then -2, so it prints `The wolf falls after 4 hits.`

                **Try this:** make each hit 10 instead of 8. The health goes 30, 20, 10, 0, and the loop stops at 0, because the plan said "0 or less". It takes 3 hits.
                """),
            new WorkedExample(
                "Words into comparisons",
                """
                int[] levels = [3, 5, 10, 11];

                // for each hero's level
                foreach (int level in levels)
                {
                    if (level >= 5 && level <= 10)
                    {
                        // from 5 to 10: they may enter the arena
                        Console.WriteLine($"Level {level}: welcome to the arena.");
                    }
                    else if (level > 10)
                    {
                        // more than 10: the arena is too easy for them
                        Console.WriteLine($"Level {level}: the arena is too easy for you.");
                    }
                    else
                    {
                        // otherwise, they're too new
                        Console.WriteLine($"Level {level}: come back when you're stronger.");
                    }
                }
                """,
                """
                The plan's words each became a comparison: "from 5 to 10" is `level >= 5 && level <= 10`, with both ends included, and "more than 10" is `level > 10`.

                It prints:

                ```text
                Level 3: come back when you're stronger.
                Level 5: welcome to the arena.
                Level 10: welcome to the arena.
                Level 11: the arena is too easy for you.
                ```

                The levels in the array were chosen on purpose: 5 and 10 sit exactly on the ends of the range, which is where a wrong comparison would show.

                **Try this:** change `level <= 10` to `level < 10`. Which line of the output changes?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 14;
                int potions = 0;

                // repeat until health is at least 30: drink a potion that heals 8
                while (health < 30)
                {
                    health += 8;
                    potions++;
                }
                Console.WriteLine($"{potions} potions, health {health}");
                """,
                "What does this print?",
                ["2 potions, health 30", "3 potions, health 38", "1 potions, health 22", "2 potions, health 22"],
                0,
                "\"Until at least 30\" became while (health < 30). Health goes 14, 22, 30, and at 30 the condition is false, so the loop stops after 2 potions."),
            new PredictQuestion(
                """
                int arrows = 3;

                // if you have at least 3 arrows, shoot a volley
                if (arrows > 3)
                {
                    Console.WriteLine("Volley!");
                }
                else
                {
                    Console.WriteLine("Not enough arrows.");
                }
                """,
                "The plan says \"at least 3\". What does this code print?",
                ["Not enough arrows.", "Volley!", "Both lines", "Nothing"],
                0,
                "3 > 3 is false, so the else branch runs. The plan was right and the code isn't: \"at least 3\" is arrows >= 3."),
            new PredictQuestion(
                """
                int wolfHealth = 12;
                int hits = 0;

                // repeat until the wolf's health is 0 or less
                while (wolfHealth <= 0)
                {
                    wolfHealth -= 5;
                    hits++;
                }
                Console.WriteLine(hits);
                """,
                "What does this print?",
                ["0", "3", "2", "Nothing: the loop never stops"],
                0,
                "The \"until\" was copied straight across. 12 <= 0 is false the first time it's checked, so the loop never runs and hits stays 0. It should be while (wolfHealth > 0)."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.19.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the wolves",
                Prompt = """
                    The plan is written as comments. Write the code for each line under it, so the program prints:

                    ```text
                    Wolves: 3
                    ```
                    """,
                StarterCode = """
                    // make the array of foes: wolf, boar, wolf, bandit, wolf
                    // set the count to 0
                    // for each foe
                    //     if the foe is a wolf, add 1 to the count
                    // print the count
                    """,
                ExpectedOutput = "Wolves: 3",
                MustContain = ["foreach", "== \"wolf\""],
                MustNotContain = ["Wolves: 3"],
                Hint = "\"For each\" is foreach. \"If the foe is a wolf\" compares the foe with \"wolf\" using ==, and \"add 1\" is ++.",
                Solution = """
                    // make the array of foes: wolf, boar, wolf, bandit, wolf
                    string[] foes = ["wolf", "boar", "wolf", "bandit", "wolf"];
                    // set the count to 0
                    int wolves = 0;
                    // for each foe
                    foreach (string foe in foes)
                    {
                        // if the foe is a wolf, add 1 to the count
                        if (foe == "wolf")
                        {
                            wolves++;
                        }
                    }
                    // print the count
                    Console.WriteLine($"Wolves: {wolves}");
                    """,
            },
            new Exercise
            {
                Id = "1.19.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Until the wolf falls",
                Prompt = """
                    Turn this plan into code, line by line. Remember that C# has no until. It should print:

                    ```text
                    The wolf falls after 5 hits.
                    ```
                    """,
                StarterCode = """
                    // set the wolf's health to 45, and the hits to 0
                    // repeat until the wolf's health is 0 or less
                    //     take 9 off the wolf's health
                    //     add 1 to the hits
                    // print how many hits it took
                    """,
                ExpectedOutput = "The wolf falls after 5 hits.",
                MustContain = ["while ("],
                MustNotContain = ["after 5"],
                Hint = "\"Until the health is 0 or less\" is the opposite of \"while the health is more than 0\".",
                Solution = """
                    // set the wolf's health to 45, and the hits to 0
                    int wolfHealth = 45;
                    int hits = 0;

                    // repeat until the wolf's health is 0 or less
                    while (wolfHealth > 0)
                    {
                        // take 9 off the wolf's health
                        wolfHealth -= 9;
                        // add 1 to the hits
                        hits++;
                    }

                    // print how many hits it took
                    Console.WriteLine($"The wolf falls after {hits} hits.");
                    """,
            },
            new Exercise
            {
                Id = "1.19.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Who may enter?",
                Prompt = """
                    Turn this plan into code. "From 5 to 12" includes both ends. It should print:

                    ```text
                    Level 4: may not enter
                    Level 5: may enter
                    Level 8: may enter
                    Level 12: may enter
                    Level 13: may not enter
                    ```
                    """,
                StarterCode = """
                    // make the array of levels: 4, 5, 8, 12, 13
                    // for each level
                    //     if the level is from 5 to 12, print that they may enter
                    //     otherwise, print that they may not
                    """,
                ExpectedOutput = "Level 4: may not enter\nLevel 5: may enter\nLevel 8: may enter\nLevel 12: may enter\nLevel 13: may not enter",
                MustContain = ["foreach", "&&"],
                Hint = "\"From 5 to 12\" is two comparisons joined with &&: at least 5, and at most 12.",
                Solution = """
                    // make the array of levels: 4, 5, 8, 12, 13
                    int[] levels = [4, 5, 8, 12, 13];
                    // for each level
                    foreach (int level in levels)
                    {
                        if (level >= 5 && level <= 12)
                        {
                            // from 5 to 12: they may enter
                            Console.WriteLine($"Level {level}: may enter");
                        }
                        else
                        {
                            // otherwise, they may not
                            Console.WriteLine($"Level {level}: may not enter");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Plan it yourself",
                Prompt = """
                    A hero rolled 3, 8, 6, 1 and 4, and only the even rolls count. Write the plan as comments first, then the code under each line, so the program adds up the even rolls and prints:

                    ```text
                    Even rolls add up to 18
                    ```

                    A roll is even when the remainder after dividing it by 2 is 0.
                    """,
                ExpectedOutput = "Even rolls add up to 18",
                MustContain = ["//", "% 2"],
                MustNotContain = ["18"],
                Hint = "The plan is the trader's from this lesson, with a different test: set the total to 0; for each roll, if it's even, add it to the total; print the total.",
                Solution = """
                    int[] rolls = [3, 8, 6, 1, 4];

                    // set the total to 0
                    int total = 0;
                    // for each roll
                    foreach (int roll in rolls)
                    {
                        // if the roll is even, add it to the total
                        if (roll % 2 == 0)
                        {
                            total += roll;
                        }
                    }
                    // print the total
                    Console.WriteLine($"Even rolls add up to {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.19.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the cheapest strong potion",
                Prompt = """
                    Without looking back, plan and write a program that finds the cheapest potion that heals at least 30. Write the plan as comments first. The potions are in two arrays, where the same index is the same potion:

                    ```
                    int[] heals = [20, 35, 50, 30];
                    int[] prices = [8, 15, 30, 11];
                    ```

                    It should print:

                    ```text
                    Best buy: heals 30 for 11 gold
                    ```
                    """,
                ExpectedOutput = "Best buy: heals 30 for 11 gold",
                MustContain = ["//", ">= 30"],
                MustNotContain = ["heals 30", "11 gold"],
                Hint = "Keep the index of the best so far, starting at -1 for \"none found yet\". A potion becomes the new best if it heals at least 30, and either nothing's been found yet or it's cheaper than the best.",
                Solution = """
                    int[] heals = [20, 35, 50, 30];
                    int[] prices = [8, 15, 30, 11];

                    // set the best to -1, meaning none found yet
                    int best = -1;
                    // for each potion
                    for (int i = 0; i < heals.Length; i++)
                    {
                        // if it heals at least 30, and it's the first found or cheaper than the best, it's the new best
                        if (heals[i] >= 30 && (best == -1 || prices[i] < prices[best]))
                        {
                            best = i;
                        }
                    }
                    // print the best buy
                    Console.WriteLine($"Best buy: heals {heals[best]} for {prices[best]} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.19.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Until it falls, or the arrows run out",
                Prompt = """
                    This plan's "until" has two parts. Turn it into code. It should print:

                    ```text
                    Wolf 38, arrows 3
                    Wolf 26, arrows 2
                    Wolf 14, arrows 1
                    Wolf 2, arrows 0
                    You're out of arrows.
                    ```
                    """,
                StarterCode = """
                    // set the wolf's health to 50 and the arrows to 4
                    // repeat until the wolf's health is 0 or less, or there are no arrows left
                    //     shoot an arrow: take 1 from the arrows and 12 from the wolf's health
                    //     print the wolf's health and the arrows left
                    // if the wolf's health is 0 or less, print that it falls
                    // otherwise, print that you're out of arrows
                    """,
                ExpectedOutput = "Wolf 38, arrows 3\nWolf 26, arrows 2\nWolf 14, arrows 1\nWolf 2, arrows 0\nYou're out of arrows.",
                MustContain = ["while (", "&&"],
                Hint = "\"Until A or B\" keeps going while neither has happened: while the wolf's health is more than 0 and there are arrows left.",
                Solution = """
                    // set the wolf's health to 50 and the arrows to 4
                    int wolfHealth = 50;
                    int arrows = 4;

                    // repeat until the wolf's health is 0 or less, or there are no arrows left
                    while (wolfHealth > 0 && arrows > 0)
                    {
                        // shoot an arrow: take 1 from the arrows and 12 from the wolf's health
                        arrows--;
                        wolfHealth -= 12;
                        // print the wolf's health and the arrows left
                        Console.WriteLine($"Wolf {wolfHealth}, arrows {arrows}");
                    }

                    if (wolfHealth <= 0)
                    {
                        // the wolf's health is 0 or less: it falls
                        Console.WriteLine("The wolf falls.");
                    }
                    else
                    {
                        // otherwise, you're out of arrows
                        Console.WriteLine("You're out of arrows.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Guild dues",
                Prompt = """
                    The guild's members are levels 3, 12, 7, 20 and 15. Members of level 10 or more pay 5 gold in dues, and the rest pay 2. Write the plan as comments, then the code, so it prints the total:

                    ```text
                    Guild dues: 19 gold
                    ```
                    """,
                ExpectedOutput = "Guild dues: 19 gold",
                MustContain = ["//", ">= 10"],
                MustNotContain = ["19"],
                Hint = "\"10 or more\" is >= 10. A running total, with 5 or 2 added for each member, does the rest.",
                Solution = """
                    int[] levels = [3, 12, 7, 20, 15];

                    // set the dues to 0
                    int dues = 0;
                    // for each member
                    foreach (int level in levels)
                    {
                        // if their level is 10 or more, add 5; otherwise add 2
                        dues += level >= 10 ? 5 : 2;
                    }
                    // print the dues
                    Console.WriteLine($"Guild dues: {dues} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.19.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The loot table",
                Prompt = """
                    When an enemy falls, a roll from 1 to 1000 decides its drop. Out of every 1000 rolls, 1 is epic, 14 are rare, 65 uncommon, 220 common, and the other 700 are trade goods. The plan is written; turn it into code. It should print:

                    ```text
                    Roll 1: epic
                    Roll 15: rare
                    Roll 80: uncommon
                    Roll 81: common
                    Roll 300: common
                    Roll 301: goods
                    Roll 999: goods
                    epic 1, rare 1, uncommon 1, common 2, goods 2
                    ```
                    """,
                StarterCode = """
                    // make the array of rolls: 1, 15, 80, 81, 300, 301 and 999
                    // make the array of kinds, rarest first: epic, rare, uncommon, common, goods
                    // make an array of counts, one for each kind, all starting at 0
                    // for each roll
                    //     work out its kind:
                    //         at most 1 is epic
                    //         otherwise, at most 15 is rare
                    //         otherwise, at most 80 is uncommon
                    //         otherwise, at most 300 is common
                    //         otherwise, it's goods
                    //     add 1 to that kind's count
                    //     print the roll and its kind
                    // print each kind with its count, all on one line
                    """,
                ExpectedOutput = "Roll 1: epic\nRoll 15: rare\nRoll 80: uncommon\nRoll 81: common\nRoll 300: common\nRoll 301: goods\nRoll 999: goods\nepic 1, rare 1, uncommon 1, common 2, goods 2",
                MustContain = ["<= 1", "<= 15", "<= 80", "<= 300"],
                Hint = "Work out the kind as an index into the kinds array: a method with a switch expression, whose arms are <= 1 => 0, <= 15 => 1 and so on, fits the plan line for line. Then counts[kind]++ adds to the right count.",
                Solution = """
                    int[] rolls = [1, 15, 80, 81, 300, 301, 999];
                    string[] kinds = ["epic", "rare", "uncommon", "common", "goods"];
                    int[] counts = new int[kinds.Length];

                    foreach (int roll in rolls)
                    {
                        int kind = KindOf(roll);
                        counts[kind]++;
                        Console.WriteLine($"Roll {roll}: {kinds[kind]}");
                    }

                    // print each kind with its count, all on one line
                    string[] parts = new string[kinds.Length];
                    for (int i = 0; i < kinds.Length; i++)
                    {
                        parts[i] = $"{kinds[i]} {counts[i]}";
                    }
                    Console.WriteLine(string.Join(", ", parts));

                    // A roll's kind, as an index into kinds: at most 1 is epic, at most 15 rare, and so on
                    int KindOf(int roll) => roll switch
                    {
                        <= 1 => 0,
                        <= 15 => 1,
                        <= 80 => 2,
                        <= 300 => 3,
                        _ => 4,
                    };
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.19.2.d1",
                Prompt = """
                    The plan is right, but one line of it was turned into the wrong comparison, so a wolf at exactly 15 health fights on when it should flee. Fix it so it prints:

                    ```text
                    Wolf at 10: it flees.
                    Wolf at 15: it flees.
                    Wolf at 20: it fights on.
                    ```
                    """,
                BrokenCode = """
                    int[] wolves = [10, 15, 20];

                    foreach (int health in wolves)
                    {
                        if (health >= 15)
                        {
                            // if its health is more than 15, it fights on
                            Console.WriteLine($"Wolf at {health}: it fights on.");
                        }
                        else
                        {
                            // otherwise, it flees
                            Console.WriteLine($"Wolf at {health}: it flees.");
                        }
                    }
                    """,
                ExpectedOutput = "Wolf at 10: it flees.\nWolf at 15: it flees.\nWolf at 20: it fights on.",
                Hint = "Read the comment, then the condition. Which comparison means \"more than\"?",
                Solution = """
                    int[] wolves = [10, 15, 20];

                    foreach (int health in wolves)
                    {
                        if (health > 15)
                        {
                            // if its health is more than 15, it fights on
                            Console.WriteLine($"Wolf at {health}: it fights on.");
                        }
                        else
                        {
                            // otherwise, it flees
                            Console.WriteLine($"Wolf at {health}: it flees.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is pseudocode?",
                null,
                ["The steps of a program in plain English, written before the code", "C# with the semicolons left out", "Code that runs faster than C#", "A list of the errors in a program"],
                0,
                "Pseudocode is a plan: the steps in order, with loops and decisions indented, but none of C#'s rules. You write it first, then turn it into code."),
            new QuizQuestion(
                "How do you write \"repeat until the troll's health is 0 or less\" in C#?",
                null,
                ["while (trollHealth > 0)", "while (trollHealth <= 0)", "until (trollHealth <= 0)", "while (trollHealth == 0)"],
                0,
                "C# has no until. While keeps going while its condition is true, so it needs the opposite of the until: more than 0."),
            new QuizQuestion(
                "The plan says \"if the hero has at least 5 potions\". Which condition matches?",
                null,
                ["potions >= 5", "potions > 5", "potions <= 5", "potions == 5"],
                0,
                "\"At least 5\" includes 5 itself, so it's >=. potions > 5 would turn away a hero with exactly 5."),
            new QuizQuestion(
                "Why type the plan into the editor as comments?",
                null,
                ["The compiler skips them, and each step's code can go right under its line of the plan", "Comments make the program run faster", "The compiler checks comments for mistakes in the plan", "So the plan is printed when the program runs"],
                0,
                "Comments are skipped by the compiler, so the plan can sit in the code as a guide, and the useful lines can stay as labels."),
            new QuizQuestion(
                "Which is a good line of pseudocode?",
                null,
                ["add the potion's price to the total", "handle the shop", "total += price;", "do the maths"],
                0,
                "It's one action, starts with a verb, and turns into one line of C#. \"Handle the shop\" and \"do the maths\" are too vague, and total += price; is already code."),
        ],
        RecapCards =
        [
            new RecapCard("1.19.2.c1", "What is pseudocode?", "The steps of a program written in plain English first, with the shape of code but none of its rules."),
            new RecapCard("1.19.2.c2", "How do you turn \"repeat until X\" into C#?", "Use while with the opposite of X: \"until the health is 0 or less\" becomes while (health > 0)."),
            new RecapCard("1.19.2.c3", "\"At least 10\" and \"more than 10\": what are they in C#?", "At least 10 is >= 10, which includes 10. More than 10 is > 10, which doesn't."),
        ],
    };

    private static LessonContent FromPlanToCode() => new()
    {
        LessonId = "1.19.3",
        Concept = """
            You have a plan: the problem broken into steps (lesson 1.19.1), written as pseudocode (lesson 1.19.2). Now you turn it into a program that works. The way to do that is in small steps: get something running, then add one piece at a time, and run the program after every change.

            Why? If you type sixty lines and run them for the first time, and the output is wrong, the mistake could be anywhere. If you add five lines and the output goes wrong, the mistake is in those five.

            It's like building a rope bridge. You tie one plank, test it with your weight, and only then reach for the next. Nobody ties all fifty planks and then jumps on.

            **Stubs keep it running.** The top of your program calls each step as a method. Before a step's real code exists, you can write a **stub**: a stand-in method that gives back a fixed answer for now, so the whole program can run before the real code is written. It has the right name, parameters and return type; only the answer is pretend.

            **A fight, running on stubs:**

            ```
            int heroHealth = 30;
            int wolfHealth = 30;
            int round = 1;

            while (heroHealth > 0 && wolfHealth > 0)
            {
                ShowState(round, heroHealth, wolfHealth);
                wolfHealth -= HeroHit(round);
                if (wolfHealth > 0)
                {
                    heroHealth -= WolfBite(round);
                }
                round++;
            }
            Console.WriteLine(heroHealth > 0 ? "The wolf falls." : "You fall.");

            void ShowState(int roundNumber, int hero, int wolf) =>
                Console.WriteLine($"Round {roundNumber}: you {hero}, wolf {wolf}");

            int HeroHit(int roundNumber) => 8;

            int WolfBite(int roundNumber) => 5;
            ```

            ```text
            Round 1: you 30, wolf 30
            Round 2: you 25, wolf 22
            Round 3: you 20, wolf 14
            Round 4: you 15, wolf 6
            The wolf falls.
            ```

            - HeroHit and WolfBite are stubs. They take the round, because the real rules will need it, but for now each gives back a fixed hit.
            - Even so, the whole fight runs. You can check the loop, the state line and the ending before a single real rule exists.

            **Then one stub at a time.** Replace one stub with its real rule, and nothing else. Say the hero lands a heavy blow of 14 on every third round:

            ```
            int HeroHit(int roundNumber) => roundNumber % 3 == 0 ? 14 : 8;
            ```

            Before you run it, work out by hand what should happen: in round 3 the wolf has 14 health, so the heavy blow fells it, and the fight ends a round sooner. Then run it and check. Only when it's right do you move on to WolfBite.

            **From plan to code, step by step:**

            1. Type the plan as comments.
            2. Turn the top of the plan into code that calls a method for each step, with names you choose now.
            3. Write each method as a stub. Now the program compiles and runs.
            4. Replace one stub at a time with its real code. Run after each, and compare the output with what you worked out by hand.
            5. Check with values you choose on purpose, including the edges: 0, exactly the limit, and one past it.

            Pick stub answers that let the program finish. A stub hit of 0 means the wolf never loses health, so the fight never ends.

            **Errors you'll meet on the way:**

            - Calling a step you haven't written yet: **CS0103**, The name 'WolfBite' does not exist in the current context. Read it as a to-do list, and write the stub.
            - A method with a return type but nothing in its body yet: **CS0161**, not all code paths return a value. Give it a return, and it's a stub.
            - A stub you forgot to replace runs without any error at all. Nothing warns you, so keep track of which stubs are left.
            """,
        UnderTheHood = """
            **Why small steps find bugs fast.** When a program worked a minute ago and doesn't now, the bug is almost certainly in what changed. Small changes keep that search tiny. Big changes turn it into a hunt through the whole program.

            **Stubs in real code.** Professional programmers write stubs too. A common kind stops the program with a message saying the step isn't written yet, so a forgotten stub can't hide; unit 4.1 shows how a program stops itself like that. While you're learning, a stub that gives back a fixed answer is friendlier, because the rest of the program keeps running.

            **Top-down and bottom-up.** Starting from the main flow and filling in stubs is working top-down. Starting from small pieces you can check on their own, such as a method that keeps health between 0 and its maximum, and building upwards, is working bottom-up. Most programmers mix the two: sketch the flow top-down, then build and check the pieces one at a time.

            **Checks you choose.** A check only tells you something if you know the answer before you run it. That's why you work it out by hand first, with numbers small enough to do in your head. The edges are where mistakes hide: a price exactly equal to the gold, a list with one item, a fight that ends in the first round. Unit 4.4 turns checks like these into tests that run by themselves.
            """,
        Words =
        [
            new GlossaryWord("stub", "A stand-in method that gives back a fixed answer for now, so the whole program can run before the real code is written."),
        ],
        Examples =
        [
            new WorkedExample(
                "A shop on a stub",
                """
                int gold = 40;

                ShowGold(gold);
                int price = PriceOf("rope");
                if (gold >= price)
                {
                    gold -= price;
                    Console.WriteLine($"You buy the rope for {price} gold.");
                }
                ShowGold(gold);

                void ShowGold(int amount) => Console.WriteLine($"Gold: {amount}");

                // A stub: everything costs 10 until the price list is written
                int PriceOf(string item) => 10;
                """,
                """
                The shop's flow is finished, but the price list isn't, so PriceOf is a stub. It prints:

                ```text
                Gold: 40
                You buy the rope for 10 gold.
                Gold: 30
                ```

                The buying, the check and the gold all work already, and you can test them now, with a price you know.

                **Try this:** replace the stub with a real price list: `int PriceOf(string item) => item switch { "rope" => 6, "lantern" => 15, _ => 10 };`. Work out what it should print before you run it.
                """),
            new WorkedExample(
                "One stub at a time",
                """
                int heroHealth = 30;
                int wolfHealth = 30;
                int round = 1;

                while (heroHealth > 0 && wolfHealth > 0)
                {
                    ShowState(round, heroHealth, wolfHealth);
                    wolfHealth -= HeroHit(round);
                    if (wolfHealth > 0)
                    {
                        heroHealth -= WolfBite(round);
                    }
                    round++;
                }
                Console.WriteLine(heroHealth > 0 ? "The wolf falls." : "You fall.");

                void ShowState(int roundNumber, int hero, int wolf) =>
                    Console.WriteLine($"Round {roundNumber}: you {hero}, wolf {wolf}");

                // Real rule: a heavy blow of 14 on every third round
                int HeroHit(int roundNumber) => roundNumber % 3 == 0 ? 14 : 8;

                // Real rule: the wolf winds up, then bites for 9 on every second round
                int WolfBite(int roundNumber) => roundNumber % 2 == 0 ? 9 : 4;
                """,
                """
                This is the fight from the Concept, with both stubs replaced, one at a time. It prints:

                ```text
                Round 1: you 30, wolf 30
                Round 2: you 26, wolf 22
                Round 3: you 17, wolf 14
                The wolf falls.
                ```

                Check it by hand. Round 1: the hero hits for 8 and the wolf bites for 4. Round 2: 8 again, and the wound-up bite of 9. Round 3: the heavy blow of 14 meets a wolf with exactly 14 health, so it falls before it can bite.

                **Try this:** start the wolf at 40. Work out each round on paper first, then run it and compare.
                """),
            new WorkedExample(
                "Checking the edges",
                """
                CheckPrice(9);
                CheckPrice(10);
                CheckPrice(11);

                void CheckPrice(int price)
                {
                    string answer = CanAfford(10, price) ? "buys it" : "can't buy it";
                    Console.WriteLine($"10 gold, price {price}: {answer}");
                }

                bool CanAfford(int gold, int cost) => gold >= cost;
                """,
                """
                A hero with 10 gold, and three prices chosen on purpose: one below the gold, exactly equal to it, and one above. It prints:

                ```text
                10 gold, price 9: buys it
                10 gold, price 10: buys it
                10 gold, price 11: can't buy it
                ```

                Prices like 2 or 50 would pass with almost any rule. Only the edge, a price exactly equal to the gold, shows whether the rule says `>=` or `>`.

                **Try this:** change `>=` to `>` in CanAfford. Only the middle line changes, which is why the middle line is there.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 20;
                health -= Damage();
                Console.WriteLine(health);

                int Damage() => 0;
                """,
                "Damage is a stub, waiting for its real rule. What does this print?",
                ["20", "0", "Nothing: Damage isn't finished yet", "-20"],
                0,
                "A stub is a real method that gives back its fixed answer. 20 minus 0 is 20."),
            new PredictQuestion(
                """
                int gold = 100;
                int days = 0;
                while (gold > 0)
                {
                    gold -= DailyCost(days);
                    days++;
                }
                Console.WriteLine(days);

                int DailyCost(int day) => 30;
                """,
                "DailyCost is a stub. What does this print?",
                ["4", "3", "100", "Nothing: the loop never stops"],
                0,
                "The stub gives back 30 every day, so the gold goes 100, 70, 40, 10 and then -20. That's 4 days. A stub of 0 would have made the loop run forever."),
            new PredictQuestion(
                """
                Console.WriteLine(CanEnter(5));
                Console.WriteLine(CanEnter(10));

                bool CanEnter(int level) => level > 5 && level <= 10;
                """,
                "The rule is \"from level 5 to 10\". What does this check print?",
                ["False, then True", "True, then True", "True, then False", "False, then False"],
                0,
                "5 > 5 is false, so level 5 is turned away. Checking the edge caught the bug: the rule needs level >= 5."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.19.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Stub it out",
                Prompt = """
                    The main flow is written, but HeroHit isn't, so the compiler reports **CS0103**: The name 'HeroHit' does not exist in the current context. Write `int HeroHit(int roundNumber)` at the bottom as a stub that always gives back 10, so the whole program runs:

                    ```text
                    Round 1: you hit for 10, the wolf has 20 left
                    Round 2: you hit for 10, the wolf has 10 left
                    Round 3: you hit for 10, the wolf has 0 left
                    ```
                    """,
                StarterCode = """
                    int wolfHealth = 30;
                    int round = 1;

                    while (wolfHealth > 0)
                    {
                        int hit = HeroHit(round);
                        wolfHealth -= hit;
                        Console.WriteLine($"Round {round}: you hit for {hit}, the wolf has {wolfHealth} left");
                        round++;
                    }
                    """,
                ExpectedOutput = "Round 1: you hit for 10, the wolf has 20 left\nRound 2: you hit for 10, the wolf has 10 left\nRound 3: you hit for 10, the wolf has 0 left",
                MustContain = ["int HeroHit(int "],
                Hint = "A stub is one line: the return type, the name, the parameter in brackets, then => and the fixed answer.",
                Solution = """
                    int wolfHealth = 30;
                    int round = 1;

                    while (wolfHealth > 0)
                    {
                        int hit = HeroHit(round);
                        wolfHealth -= hit;
                        Console.WriteLine($"Round {round}: you hit for {hit}, the wolf has {wolfHealth} left");
                        round++;
                    }

                    int HeroHit(int roundNumber) => 10;
                    """,
            },
            new Exercise
            {
                Id = "1.19.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Replace the stub",
                Prompt = """
                    Now give HeroHit its real rule: 8 damage, but 14 on every third round. Change only HeroHit. Work out the output by hand first, then check it matches:

                    ```text
                    Round 1: you hit for 8, the wolf has 22 left
                    Round 2: you hit for 8, the wolf has 14 left
                    Round 3: you hit for 14, the wolf has 0 left
                    ```
                    """,
                StarterCode = """
                    int wolfHealth = 30;
                    int round = 1;

                    while (wolfHealth > 0)
                    {
                        int hit = HeroHit(round);
                        wolfHealth -= hit;
                        Console.WriteLine($"Round {round}: you hit for {hit}, the wolf has {wolfHealth} left");
                        round++;
                    }

                    int HeroHit(int roundNumber) => 10;
                    """,
                ExpectedOutput = "Round 1: you hit for 8, the wolf has 22 left\nRound 2: you hit for 8, the wolf has 14 left\nRound 3: you hit for 14, the wolf has 0 left",
                MustContain = ["% 3"],
                Hint = "Every third round is a round whose remainder after dividing by 3 is 0. The conditional operator ?: picks 14 or 8.",
                Solution = """
                    int wolfHealth = 30;
                    int round = 1;

                    while (wolfHealth > 0)
                    {
                        int hit = HeroHit(round);
                        wolfHealth -= hit;
                        Console.WriteLine($"Round {round}: you hit for {hit}, the wolf has {wolfHealth} left");
                        round++;
                    }

                    int HeroHit(int roundNumber) => roundNumber % 3 == 0 ? 14 : 8;
                    """,
            },
            new Exercise
            {
                Id = "1.19.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A flow on stubs",
                Prompt = """
                    Write a program whose top is three steps: show the title with `ShowTitle()`, get the starting gold from `StartingGold()`, and show it with `ShowGold(int amount)`. The rules for starting gold aren't decided yet, so StartingGold is a stub that gives back 25. It should print:

                    ```text
                    EMBERFALL
                    You start with 25 gold.
                    ```
                    """,
                ExpectedOutput = "EMBERFALL\nYou start with 25 gold.",
                MustContain = ["void ShowTitle()", "int StartingGold()", "void ShowGold(int "],
                MustNotContain = ["25 gold"],
                Hint = "The top is three lines: ShowTitle();, then int gold = StartingGold();, then ShowGold(gold);. The three methods go at the bottom.",
                Solution = """
                    ShowTitle();
                    int gold = StartingGold();
                    ShowGold(gold);

                    void ShowTitle() => Console.WriteLine("EMBERFALL");

                    // A stub until the rules for starting gold are decided
                    int StartingGold() => 25;

                    void ShowGold(int amount) => Console.WriteLine($"You start with {amount} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.19.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Check the edges",
                Prompt = """
                    The arena lets in heroes from level 5 to level 10, both included. Write `bool CanEnter(int level)`, then check it at the edges: one level each side of each end. Print the answer for levels 4, 5, 10 and 11:

                    ```text
                    Level 4: False
                    Level 5: True
                    Level 10: True
                    Level 11: False
                    ```
                    """,
                ExpectedOutput = "Level 4: False\nLevel 5: True\nLevel 10: True\nLevel 11: False",
                MustContain = ["bool CanEnter(int "],
                MustNotContain = ["True\"", "False\""],
                Hint = "Put the four levels in an array and loop over it. A bool in $\"...\" prints as True or False.",
                Solution = """
                    int[] levels = [4, 5, 10, 11];
                    foreach (int level in levels)
                    {
                        Console.WriteLine($"Level {level}: {CanEnter(level)}");
                    }

                    bool CanEnter(int heroLevel) => heroLevel >= 5 && heroLevel <= 10;
                    """,
            },
            new Exercise
            {
                Id = "1.19.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a fight on stubs",
                Prompt = """
                    Without looking back, write a fight between a hero with 30 health and a goblin with 18. Each round, show the state with `ShowState`, the hero hits with `HeroHit`, and if the goblin is still standing, it hits back with `GoblinHit`. Write HeroHit and GoblinHit as stubs that give back 7 and 4. When one of them falls, say who won:

                    ```text
                    Round 1: you 30, goblin 18
                    Round 2: you 26, goblin 11
                    Round 3: you 22, goblin 4
                    The goblin falls.
                    ```
                    """,
                ExpectedOutput = "Round 1: you 30, goblin 18\nRound 2: you 26, goblin 11\nRound 3: you 22, goblin 4\nThe goblin falls.",
                MustContain = ["void ShowState(", "int HeroHit(", "int GoblinHit("],
                Hint = "Loop while both have health left. Inside: show the state, take the hero's hit off the goblin, then, only if the goblin still stands, take its hit off the hero. Count the rounds.",
                Solution = """
                    int heroHealth = 30;
                    int goblinHealth = 18;
                    int round = 1;

                    while (heroHealth > 0 && goblinHealth > 0)
                    {
                        ShowState(round, heroHealth, goblinHealth);
                        goblinHealth -= HeroHit(round);
                        if (goblinHealth > 0)
                        {
                            heroHealth -= GoblinHit(round);
                        }
                        round++;
                    }
                    Console.WriteLine(heroHealth > 0 ? "The goblin falls." : "You fall.");

                    void ShowState(int roundNumber, int hero, int goblin) =>
                        Console.WriteLine($"Round {roundNumber}: you {hero}, goblin {goblin}");

                    int HeroHit(int roundNumber) => 7;

                    int GoblinHit(int roundNumber) => 4;
                    """,
            },
            new Exercise
            {
                Id = "1.19.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Real rules, one at a time",
                Prompt = """
                    Replace the stubs with the real rules, one at a time, running after each:

                    - The hero hits for 7, plus 3 more on even rounds.
                    - The goblin hits for 4, but for 6 once its own health is below 10. It needs its health for that, so give GoblinHit an `int goblin` parameter instead of the round, and change the call to match.

                    Work out each round by hand first. It should print:

                    ```text
                    Round 1: you 30, goblin 18
                    Round 2: you 26, goblin 11
                    Round 3: you 20, goblin 1
                    The goblin falls.
                    ```
                    """,
                StarterCode = """
                    int heroHealth = 30;
                    int goblinHealth = 18;
                    int round = 1;

                    while (heroHealth > 0 && goblinHealth > 0)
                    {
                        ShowState(round, heroHealth, goblinHealth);
                        goblinHealth -= HeroHit(round);
                        if (goblinHealth > 0)
                        {
                            heroHealth -= GoblinHit(round);
                        }
                        round++;
                    }
                    Console.WriteLine(heroHealth > 0 ? "The goblin falls." : "You fall.");

                    void ShowState(int roundNumber, int hero, int goblin) =>
                        Console.WriteLine($"Round {roundNumber}: you {hero}, goblin {goblin}");

                    int HeroHit(int roundNumber) => 7;

                    int GoblinHit(int roundNumber) => 4;
                    """,
                ExpectedOutput = "Round 1: you 30, goblin 18\nRound 2: you 26, goblin 11\nRound 3: you 20, goblin 1\nThe goblin falls.",
                MustContain = ["% 2", "< 10"],
                Hint = "An even round has a remainder of 0 after dividing by 2. The goblin's hit is worked out after the hero's, so the call passes goblinHealth as it is by then.",
                Solution = """
                    int heroHealth = 30;
                    int goblinHealth = 18;
                    int round = 1;

                    while (heroHealth > 0 && goblinHealth > 0)
                    {
                        ShowState(round, heroHealth, goblinHealth);
                        goblinHealth -= HeroHit(round);
                        if (goblinHealth > 0)
                        {
                            heroHealth -= GoblinHit(goblinHealth);
                        }
                        round++;
                    }
                    Console.WriteLine(heroHealth > 0 ? "The goblin falls." : "You fall.");

                    void ShowState(int roundNumber, int hero, int goblin) =>
                        Console.WriteLine($"Round {roundNumber}: you {hero}, goblin {goblin}");

                    // 7, plus 3 more on even rounds
                    int HeroHit(int roundNumber) => roundNumber % 2 == 0 ? 10 : 7;

                    // 4, or 6 once the goblin is below 10 health
                    int GoblinHit(int goblin) => goblin < 10 ? 6 : 4;
                    """,
            },
            new Exercise
            {
                Id = "1.19.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Bundles of potions",
                Prompt = """
                    The alchemist only sells potions in bundles of 5. Write `int BundlesNeeded(int potions)`, which gives back how many bundles to buy to get at least that many potions. Check it at the edges, for 0, 1, 5, 6 and 10 potions:

                    ```text
                    Potions 0: bundles 0
                    Potions 1: bundles 1
                    Potions 5: bundles 1
                    Potions 6: bundles 2
                    Potions 10: bundles 2
                    ```
                    """,
                ExpectedOutput = "Potions 0: bundles 0\nPotions 1: bundles 1\nPotions 5: bundles 1\nPotions 6: bundles 2\nPotions 10: bundles 2",
                MustContain = ["int BundlesNeeded(int "],
                MustNotContain = ["bundles 1", "bundles 2"],
                Hint = "Integer division gives the full bundles. If there's a remainder, those potions need one more bundle.",
                Solution = """
                    int[] wanted = [0, 1, 5, 6, 10];
                    foreach (int potions in wanted)
                    {
                        Console.WriteLine($"Potions {potions}: bundles {BundlesNeeded(potions)}");
                    }

                    int BundlesNeeded(int count)
                    {
                        int bundles = count / 5;
                        if (count % 5 > 0)
                        {
                            bundles++;
                        }
                        return bundles;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The caravan",
                Prompt = """
                    Build this plan into a program, a step at a time: the methods as stubs first, then their real code, running after each. A caravan sets out with some food and needs to reach day 6:

                    ```text
                    for a trip, given the starting food:
                        set the food, and the day to 1
                        repeat until the food runs out or the caravan reaches day 6
                            show the day and the food
                            take the day's food: 2, or 3 on a rainy day (every third day)
                            add 1 to the day
                        if the caravan reached day 6, say it arrives, with the food left
                        otherwise, say which day the food ran out
                    ```

                    Write it as three methods: `void Trip(int startingFood)`, `void ShowDay(int day, int food)` and `int FoodFor(int day)`. Then run a trip with 12 food, a blank line, and a trip with 8:

                    ```text
                    Day 1: food 12
                    Day 2: food 10
                    Day 3: food 8
                    Day 4: food 5
                    Day 5: food 3
                    The caravan arrives with 1 food left.

                    Day 1: food 8
                    Day 2: food 6
                    Day 3: food 4
                    Day 4: food 1
                    The food runs out on day 4.
                    ```
                    """,
                ExpectedOutput = "Day 1: food 12\nDay 2: food 10\nDay 3: food 8\nDay 4: food 5\nDay 5: food 3\nThe caravan arrives with 1 food left.\n\nDay 1: food 8\nDay 2: food 6\nDay 3: food 4\nDay 4: food 1\nThe food runs out on day 4.",
                MustContain = ["void Trip(int ", "void ShowDay(int ", "int FoodFor(int ", "% 3"],
                Hint = "\"Until the food runs out or day 6\" is while (food > 0 && day < 6). After the loop, the day has already moved on by one, so the food ran out on day - 1.",
                Solution = """
                    Trip(12);
                    Console.WriteLine();
                    Trip(8);

                    void Trip(int startingFood)
                    {
                        int food = startingFood;
                        int day = 1;
                        while (food > 0 && day < 6)
                        {
                            ShowDay(day, food);
                            food -= FoodFor(day);
                            day++;
                        }

                        if (day == 6)
                        {
                            Console.WriteLine($"The caravan arrives with {food} food left.");
                        }
                        else
                        {
                            Console.WriteLine($"The food runs out on day {day - 1}.");
                        }
                    }

                    void ShowDay(int day, int food) => Console.WriteLine($"Day {day}: food {food}");

                    // 2 food a day, or 3 on a rainy day, which is every third day
                    int FoodFor(int day) => day % 3 == 0 ? 3 : 2;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.19.3.d1",
                Prompt = """
                    Damage should be twice the hero's might, plus 3, but every hero hits for 10 whatever their might. The program runs without an error, so the compiler can't help: one stub was never replaced. Fix it so it prints:

                    ```text
                    Might 4: hits for 11
                    Might 6: hits for 15
                    Might 10: hits for 23
                    ```
                    """,
                BrokenCode = """
                    int[] mights = [4, 6, 10];

                    foreach (int might in mights)
                    {
                        Console.WriteLine($"Might {might}: hits for {Damage(might)}");
                    }

                    // The rule: twice the hero's might, plus 3
                    int Damage(int heroMight) => 10;
                    """,
                ExpectedOutput = "Might 4: hits for 11\nMight 6: hits for 15\nMight 10: hits for 23",
                Hint = "Which method gives back the same answer whatever it's given? Turn its comment into code.",
                Solution = """
                    int[] mights = [4, 6, 10];

                    foreach (int might in mights)
                    {
                        Console.WriteLine($"Might {might}: hits for {Damage(might)}");
                    }

                    // The rule: twice the hero's might, plus 3
                    int Damage(int heroMight) => heroMight * 2 + 3;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a stub?",
                null,
                ["A stand-in method that gives back a fixed answer, so the program runs before the real code exists", "A method that has an error in it", "A comment that says what a method should do", "The first line of a method"],
                0,
                "A stub has the right name, parameters and return type, so everything that calls it works. Only its answer is pretend, until you replace it."),
            new QuizQuestion(
                "Why run the program after every small change?",
                null,
                ["If something breaks, the mistake is almost certainly in what you just changed", "The compiler needs to see each change on its own", "Programs run faster when they're built in pieces", "Running it saves your work"],
                0,
                "Small changes keep the search for a mistake small. If you change five lines and it breaks, look at those five."),
            new QuizQuestion(
                "While building from a plan, the compiler reports CS0103: The name 'ShowMap' does not exist in the current context. What does it usually mean?",
                null,
                ["You've called a step you haven't written yet: write it, or a stub for it", "ShowMap is a keyword and can't be used", "The plan's comments are wrong", "The program has run out of memory"],
                0,
                "CS0103 means the name doesn't exist. When you build top-down, that's a step on your to-do list."),
            new QuizQuestion(
                "A rule lets in heroes \"from level 5 to 10\". Which levels make the best checks?",
                null,
                ["4, 5, 10 and 11", "6, 7 and 8", "1 and 100", "Just 7"],
                0,
                "Mistakes like > for >= only show right at the edges, so check each end and one past it."),
            new QuizQuestion(
                "Your stub for the hero's hit gives back 0, and the fight never ends. Why?",
                null,
                ["No hit ever lowers the wolf's health, so the loop's condition stays true", "Stubs always make loops run forever", "0 isn't a real number in C#", "The compiler can't run a program with stubs"],
                0,
                "The loop runs while the wolf's health is above 0, and a hit of 0 never changes it. Pick stub answers that let the program finish."),
        ],
        RecapCards =
        [
            new RecapCard("1.19.3.c1", "What is a stub?", "A stand-in method with the right name, parameters and return type that gives back a fixed answer for now."),
            new RecapCard("1.19.3.c2", "How do you go from a plan to working code?", "Call each step as a method, write stubs so it runs, then replace one stub at a time, running and checking after each."),
            new RecapCard("1.19.3.c3", "Which values make good checks?", "Ones you can work out by hand first, including the edges: 0, exactly the limit, and one past it."),
        ],
    };

    private static LessonContent WritingReadableCode() => new()
    {
        LessonId = "1.19.4",
        Concept = """
            A program is read far more often than it's written: by you next week, by you again while you hunt for a bug, and by anyone who helps you. The compiler doesn't care how code reads, as long as it follows the rules. People do. Code that's easy to read is quicker to fix and safer to change.

            Think of a map. One with every road labelled gets you to the next town. One with the same roads and no labels holds exactly the same information, and you'll still take the wrong turn.

            **Two programs that do the same thing.** Both work out a hero's maximum health with Emberfall's formula: 50, plus 14 for each level, plus 10 for each point of Vigour.

            ```
            int l = 7;
            int v = 3;
            int h = 50 + l * 14 + v * 10;
            Console.WriteLine(h);
            ```

            ```
            const int BaseHealth = 50;
            const int HealthPerLevel = 14;
            const int HealthPerVigour = 10;

            int level = 7;
            int vigour = 3;
            int maxHealth = BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
            Console.WriteLine(maxHealth);
            ```

            Both print 178. Only the second one tells you what every name and number means.

            **Habits that make code readable:**

            1. Names that say what a thing is: `maxHealth`, not `h`. A bool's name is a yes-or-no question, such as `isPoisoned`, `hasKey` or `canAfford`. A method that does a job is named for it, usually starting with a verb, such as `DrinkPotion`; one that hands back a value can be named for the value, such as `MaxHealth`. Lesson 1.18.8 has the naming conventions.
            2. Name your numbers. A **magic number** is a number in code with no name to say what it means, such as the 14 in `level * 14`. Give it a name with const (lesson 1.10.9), and changing the rule later means changing one line.
            3. Give the parts of a long condition their own names. `bool isLowOnHealth = health < maxHealth / 4;` turns a puzzle into a sentence.
            4. Say it plainly. Write `if (hasKey)`, not `if (hasKey == true)`. A method that answers yes or no can return its condition: `return gold >= price;`.
            5. Keep nesting shallow. Deal with the special cases first, with guard clauses (lesson 1.12.5), so the main path reads straight down the page.
            6. Comments say why, not what. `// Rent is due even on market days` helps. `// subtract 15` only repeats the code.

            **Refactoring.** You won't always write code this way the first time, and you don't need to. **Refactoring** is improving how code is written without changing what it does. You did it in lesson 1.7.11, when the training yard was rebuilt from methods, and in the project at the end of unit 1.18, when you tidied a messy program. There's one rule: the output must be exactly the same before and after.

            **How to refactor:**

            1. Run the program and keep its output.
            2. Make one small improvement, such as one better name or one named number.
            3. Run it again, and check the output hasn't changed at all.
            4. Repeat.

            **Tools that help.** Sharpen's editor has Rename everywhere, which changes a name at every place it's used, so a better name is never much work. It also has Tidy my code, which fixes the spaces and indentation.

            **Common mistakes:**

            - Renaming a variable in one place but not everywhere: **CS0103**, The name 'h' does not exist in the current context. Rename everywhere avoids it.
            - Trying to change a constant: **CS0131**, The left-hand side of an assignment must be a variable, property or indexer. If a value needs to change, it isn't a constant.
            - A refactor that changes the output, such as `>` where there was `>=`. No error warns you; only running it and comparing the output does.
            """,
        UnderTheHood = """
            **Readable costs nothing when it runs.** The compiler puts a constant's value straight into every place it's used, so `level * HealthPerLevel` and `level * 14` turn into exactly the same IL. The names of local variables aren't needed to run the program at all. An explaining variable costs next to nothing. At this size there's no choice to make between clear and fast.

            **Why magic numbers breed bugs.** The same number often turns up in several places. When the rule changes, you have to find every 14 that means "health per level", and leave alone the 14 that means "days in a fortnight". A named constant leaves one place to change, and its name tells the two 14s apart.

            **Returning the condition is the same method.** A comparison such as `gold >= price` already gives a bool. The long version, with if, return true and return false, works out that same bool and then picks a branch to hand back the same answer. Both do the same thing; one is quicker to read.

            **Why refactor in small steps.** It's the same reason as in lesson 1.19.3: if the output changes, the change you just made is the cause. A change to what a program does isn't a refactor at all: it's a bug fix, or a new bug.
            """,
        Words =
        [
            new GlossaryWord("magic number", "A number in code with no name to say what it means, such as the 14 in level * 14."),
        ],
        Examples =
        [
            new WorkedExample(
                "Name the numbers",
                """
                const int BaseHealth = 50;
                const int HealthPerLevel = 14;
                const int HealthPerVigour = 10;

                int level = 7;
                int vigour = 3;
                int maxHealth = BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                Console.WriteLine($"Max health: {maxHealth}");
                """,
                """
                This prints `Max health: 178`, exactly what `int h = 50 + l * 14 + v * 10;` printed. That's what makes it a refactor.

                - Every number in the formula has a name, so the formula reads like the rule: base health, plus health per level times the level, plus health per point of Vigour times the Vigour.
                - The variables are named for what they hold, in camelCase, and the constants in PascalCase, so you can tell them apart at a glance.

                **Try this:** the designers decide each level should give 15 health. Change one line, and run it: 185.
                """),
            new WorkedExample(
                "Names that answer questions",
                """
                const int SwordPrice = 30;

                int health = 20;
                int maxHealth = 90;
                int potions = 2;
                int gold = 35;

                bool isLowOnHealth = health < maxHealth / 4;
                bool hasPotion = potions > 0;
                if (isLowOnHealth && hasPotion)
                {
                    Console.WriteLine("Drink a potion!");
                }
                Console.WriteLine($"Can buy the sword: {CanAfford(gold, SwordPrice)}");

                bool CanAfford(int purse, int price) => purse >= price;
                """,
                """
                It prints `Drink a potion!` and then `Can buy the sword: True`.

                - Before, the if was `if (health < maxHealth / 4 && potions > 0 == true)`. Now each part has a name that's a yes-or-no question, and the if reads like a sentence: if low on health and has a potion.
                - Before, CanAfford was a whole block of if, return true and return false. Now it returns its condition, in one line.

                **Try this:** set `potions` to 0. The names tell you, before you run it, that the first line won't print.
                """),
            new WorkedExample(
                "Flatten it with guard clauses",
                """
                const int MinLevel = 5;

                Console.WriteLine(GateAnswer(3, true));
                Console.WriteLine(GateAnswer(8, false));
                Console.WriteLine(GateAnswer(8, true));

                string GateAnswer(int level, bool hasPass)
                {
                    if (level < MinLevel)
                    {
                        return "Too young for the road.";
                    }
                    if (!hasPass)
                    {
                        return "No pass, no entry.";
                    }
                    return "The gate opens.";
                }
                """,
                """
                It prints `Too young for the road.`, `No pass, no entry.` and `The gate opens.`. Before the refactor, GateAnswer looked like this, and printed exactly the same:

                ```
                string GateAnswer(int level, bool hasPass)
                {
                    if (level >= 5)
                    {
                        if (hasPass == true)
                        {
                            return "The gate opens.";
                        }
                        else
                        {
                            return "No pass, no entry.";
                        }
                    }
                    else
                    {
                        return "Too young for the road.";
                    }
                }
                ```

                The old one makes you hold two conditions in your head to find the happy ending, buried in the middle. The new one deals with each problem first and leaves early, so the last line is the main path. Each condition was flipped exactly: the opposite of `level >= 5` is `level < 5`.

                **Try this:** add a third rule, "No entry after dark", with a `bool isNight` parameter. In the new version, it's one more guard.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(IsBoss(20));
                Console.WriteLine(IsBoss(19));

                bool IsBoss(int level)
                {
                    if (level >= 20)
                    {
                        return true;
                    }
                    return false;
                }
                """,
                "Which one-line method does exactly the same as IsBoss, for every level?",
                ["bool IsBoss(int level) => level >= 20;", "bool IsBoss(int level) => level > 20;", "bool IsBoss(int level) => level == 20;", "bool IsBoss(int level) => true;"],
                0,
                "level >= 20 is already the true or false that IsBoss hands back. level > 20 differs at 20, and level == 20 differs at 21 and above."),
            new PredictQuestion(
                """
                const int BagSize = 5;
                int potions = 5;
                bool isBagFull = potions > BagSize;
                Console.WriteLine(isBagFull);
                """,
                "Before the refactor, the third line was bool isBagFull = potions >= 5;. What does it print now?",
                ["False, so the refactor changed what the program does", "True, the same as before", "Nothing: a constant can't be used in a comparison", "5"],
                0,
                "Before, 5 >= 5 was True. Now 5 > 5 is False. Naming the number was good, but the comparison changed with it, so this is a new bug, not a refactor."),
            new PredictQuestion(
                """
                int health = 30;
                int maxHealth = 100;
                bool isLowOnHealth = health < maxHealth / 4;
                Console.WriteLine(isLowOnHealth ? "Retreat!" : "Fight on!");
                """,
                "What does this print?",
                ["Fight on!", "Retreat!", "True", "False"],
                0,
                "A quarter of 100 is 25, and 30 < 25 is false, so isLowOnHealth is false and ?: picks the second value."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.19.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Name the numbers",
                Prompt = """
                    Write a program for Emberfall's health formula, with no magic numbers: 50, plus 14 for each level, plus 10 for each point of Vigour. Use constants called `BaseHealth`, `HealthPerLevel` and `HealthPerVigour`, and print the maximum health of a level 12 hero with 5 Vigour:

                    ```text
                    Max health at level 12: 268
                    ```
                    """,
                ExpectedOutput = "Max health at level 12: 268",
                MustContain = ["const int BaseHealth", "const int HealthPerLevel", "const int HealthPerVigour"],
                MustNotContain = ["* 14", "* 10", "268"],
                Hint = "Three const lines first, then the level and Vigour as variables, then the formula using the names instead of the numbers.",
                Solution = """
                    const int BaseHealth = 50;
                    const int HealthPerLevel = 14;
                    const int HealthPerVigour = 10;

                    int level = 12;
                    int vigour = 5;
                    int maxHealth = BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    Console.WriteLine($"Max health at level {level}: {maxHealth}");
                    """,
            },
            new Exercise
            {
                Id = "1.19.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Better names",
                Prompt = "This program works, but `a`, `b` and `c` say nothing about what they hold. Rename them `pricePerBundle`, `bundles` and `cost`, without changing what it prints: `3 bundles of arrows cost 36 gold.`. Rename everywhere in the editor can do each one for you.",
                StarterCode = """
                    int a = 12;
                    int b = 3;
                    int c = a * b;
                    Console.WriteLine($"{b} bundles of arrows cost {c} gold.");
                    """,
                ExpectedOutput = "3 bundles of arrows cost 36 gold.",
                MustContain = ["int pricePerBundle", "int bundles", "int cost"],
                MustNotContain = ["int a ", "int b ", "int c "],
                Hint = "Each name appears more than once. Change every place it's used, or the compiler reports CS0103 for the old name.",
                Solution = """
                    int pricePerBundle = 12;
                    int bundles = 3;
                    int cost = pricePerBundle * bundles;
                    Console.WriteLine($"{bundles} bundles of arrows cost {cost} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.19.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Return the answer",
                Prompt = "CanAfford takes a whole block of code to hand back a comparison it already has. Refactor it into one line with `=>` that returns the condition directly. It must still print `True` and then `False`.",
                StarterCode = """
                    Console.WriteLine(CanAfford(50, 35));
                    Console.WriteLine(CanAfford(20, 35));

                    bool CanAfford(int gold, int price)
                    {
                        if (gold >= price)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    """,
                ExpectedOutput = "True\nFalse",
                MustContain = ["bool CanAfford(int gold, int price) =>"],
                MustNotContain = ["return true", "return false"],
                Hint = "gold >= price is already true or false. That's the whole answer.",
                Solution = """
                    Console.WriteLine(CanAfford(50, 35));
                    Console.WriteLine(CanAfford(20, 35));

                    bool CanAfford(int gold, int price) => gold >= price;
                    """,
            },
            new Exercise
            {
                Id = "1.19.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: say it with names",
                Prompt = """
                    Without looking back, write a program with `int health = 18;`, `int maxHealth = 80;` and `int potions = 0;`. Give each part of the warning its own bool: `isLowOnHealth`, which is true when health is below a quarter of the maximum, and `hasPotion`. Print both, and then print `Retreat to town!` only when the hero is low on health and has no potion:

                    ```text
                    Low on health: True
                    Has a potion: False
                    Retreat to town!
                    ```
                    """,
                ExpectedOutput = "Low on health: True\nHas a potion: False\nRetreat to town!",
                MustContain = ["bool isLowOnHealth", "bool hasPotion"],
                MustNotContain = ["== true", "== false"],
                Hint = "A quarter of the maximum is maxHealth / 4. The if needs isLowOnHealth and not hasPotion: && and !.",
                Solution = """
                    int health = 18;
                    int maxHealth = 80;
                    int potions = 0;

                    bool isLowOnHealth = health < maxHealth / 4;
                    bool hasPotion = potions > 0;
                    Console.WriteLine($"Low on health: {isLowOnHealth}");
                    Console.WriteLine($"Has a potion: {hasPotion}");
                    if (isLowOnHealth && !hasPotion)
                    {
                        Console.WriteLine("Retreat to town!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Flatten the nesting",
                Prompt = """
                    Refactor Enter with guard clauses: check each problem first and return early, so no else is left and the last line is the main answer. Flip each condition exactly. The output must not change:

                    ```text
                    Come back at level 5.
                    The crypt is locked.
                    Don't go alone.
                    You enter the crypt.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Enter(3, true, 2));
                    Console.WriteLine(Enter(9, false, 2));
                    Console.WriteLine(Enter(9, true, 0));
                    Console.WriteLine(Enter(9, true, 2));

                    string Enter(int level, bool hasKey, int companions)
                    {
                        if (level >= 5)
                        {
                            if (hasKey)
                            {
                                if (companions > 0)
                                {
                                    return "You enter the crypt.";
                                }
                                else
                                {
                                    return "Don't go alone.";
                                }
                            }
                            else
                            {
                                return "The crypt is locked.";
                            }
                        }
                        else
                        {
                            return "Come back at level 5.";
                        }
                    }
                    """,
                ExpectedOutput = "Come back at level 5.\nThe crypt is locked.\nDon't go alone.\nYou enter the crypt.",
                MustContain = ["string Enter(int level, bool hasKey, int companions)"],
                MustNotContain = ["else"],
                Hint = "The first guard is the opposite of level >= 5, which is level < 5. The opposite of hasKey is !hasKey, and the opposite of companions > 0 is companions <= 0.",
                Solution = """
                    Console.WriteLine(Enter(3, true, 2));
                    Console.WriteLine(Enter(9, false, 2));
                    Console.WriteLine(Enter(9, true, 0));
                    Console.WriteLine(Enter(9, true, 2));

                    string Enter(int level, bool hasKey, int companions)
                    {
                        if (level < 5)
                        {
                            return "Come back at level 5.";
                        }
                        if (!hasKey)
                        {
                            return "The crypt is locked.";
                        }
                        if (companions <= 0)
                        {
                            return "Don't go alone.";
                        }
                        return "You enter the crypt.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Readable from the start",
                Prompt = """
                    At the inn, a night costs 1 gold, a meal 2 gold and a hot bath 3 gold. Write a program with a constant for each price, `NightPrice`, `MealPrice` and `BathPrice`, and a method `int Bill(int nights, int meals, int baths)`. Call it with named arguments, so the call says what each number is, and print the bill for 3 nights, 4 meals and 1 bath:

                    ```text
                    Your bill: 14 gold
                    ```
                    """,
                ExpectedOutput = "Your bill: 14 gold",
                MustContain = ["const int NightPrice", "const int MealPrice", "const int BathPrice", "int Bill(int ", "nights: "],
                MustNotContain = ["14"],
                Hint = "Bill multiplies each count by its price and adds them up. A call with named arguments looks like Bill(nights: 3, meals: 4, baths: 1).",
                Solution = """
                    const int NightPrice = 1;
                    const int MealPrice = 2;
                    const int BathPrice = 3;

                    int bill = Bill(nights: 3, meals: 4, baths: 1);
                    Console.WriteLine($"Your bill: {bill} gold");

                    int Bill(int nights, int meals, int baths) =>
                        nights * NightPrice + meals * MealPrice + baths * BathPrice;
                    """,
            },
            new Exercise
            {
                Id = "1.19.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Write the readable version",
                Prompt = """
                    Here is a messy program. Don't copy it: write a readable version from an empty file that prints exactly the same.

                    ```
                    int x = 3;
                    int y = 0;
                    for (int i = 0; i < x; i++)
                    {
                        y = y + 15;
                    }
                    if (y > 40 == true)
                    {
                        Console.WriteLine("Too heavy: " + y);
                    }
                    else
                    {
                        Console.WriteLine("Fine: " + y);
                    }
                    ```

                    The 3 is how many swords the hero carries, each sword weighs 15, and 40 is the most the hero can carry. Use `const int WeightPerSword = 15;` and `const int MaxLoad = 40;`, call the count `swords` and the total `load`, work out the load with one multiplication instead of the loop, and leave out the `== true`. It should print:

                    ```text
                    Too heavy: 45
                    ```
                    """,
                ExpectedOutput = "Too heavy: 45",
                MustContain = ["const int WeightPerSword", "const int MaxLoad", "int swords", "int load"],
                MustNotContain = ["== true", "for (", "45"],
                Hint = "The loop adds 15 three times, which is 3 * 15. The if compares the load with MaxLoad, and $\"...\" builds each message.",
                Solution = """
                    const int WeightPerSword = 15;
                    const int MaxLoad = 40;

                    int swords = 3;
                    int load = swords * WeightPerSword;
                    if (load > MaxLoad)
                    {
                        Console.WriteLine($"Too heavy: {load}");
                    }
                    else
                    {
                        Console.WriteLine($"Fine: {load}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Clean up the potion seller",
                Prompt = """
                    This program buys potions in order while the gold lasts. It works, and it prints `Bought 3 potions, 51 gold left.`, but it's hard to read. Refactor it one step at a time, running after each, without changing what it prints:

                    - Rename `g`, `p` and `n` to `gold`, `prices` and `bought`.
                    - Use foreach, because the index is only used to read each price.
                    - Move the check into `bool CanAfford(int purse, int cost)`, which returns its condition directly, and leave out the `== true`.
                    - Build the message with $"..." instead of +.
                    """,
                StarterCode = """
                    int g = 100;
                    int[] p = [12, 30, 7, 55];
                    int n = 0;
                    for (int i = 0; i < p.Length; i++)
                    {
                        if (g >= p[i] == true)
                        {
                            g = g - p[i];
                            n++;
                        }
                    }
                    Console.WriteLine("Bought " + n + " potions, " + g + " gold left.");
                    """,
                ExpectedOutput = "Bought 3 potions, 51 gold left.",
                MustContain = ["int gold", "int[] prices", "int bought", "foreach", "bool CanAfford(int "],
                MustNotContain = ["int g ", "int[] p ", "int n ", "== true", "\" + "],
                Hint = "Do one change, run, check the output, then do the next. In the foreach, each price is its own variable, so p[i] becomes price, and g = g - price becomes gold -= price.",
                Solution = """
                    int gold = 100;
                    int[] prices = [12, 30, 7, 55];
                    int bought = 0;

                    foreach (int price in prices)
                    {
                        if (CanAfford(gold, price))
                        {
                            gold -= price;
                            bought++;
                        }
                    }
                    Console.WriteLine($"Bought {bought} potions, {gold} gold left.");

                    bool CanAfford(int purse, int cost) => purse >= cost;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.19.4.d1",
                Prompt = """
                    Someone refactored CanJoinGuild to use a constant. Before, it was `bool CanJoinGuild(int level) => level >= 10;`, and the program printed the output below. Now a level 10 hero can't join. A refactor must never change what a program does, so find what changed and fix it:

                    ```text
                    Level 9: False
                    Level 10: True
                    Level 11: True
                    ```
                    """,
                BrokenCode = """
                    const int MinLevel = 10;

                    int[] levels = [9, 10, 11];
                    foreach (int level in levels)
                    {
                        Console.WriteLine($"Level {level}: {CanJoinGuild(level)}");
                    }

                    bool CanJoinGuild(int heroLevel) => heroLevel > MinLevel;
                    """,
                ExpectedOutput = "Level 9: False\nLevel 10: True\nLevel 11: True",
                Hint = "Compare the new condition with the old one, symbol by symbol. The constant is right; something next to it isn't.",
                Solution = """
                    const int MinLevel = 10;

                    int[] levels = [9, 10, 11];
                    foreach (int level in levels)
                    {
                        Console.WriteLine($"Level {level}: {CanJoinGuild(level)}");
                    }

                    bool CanJoinGuild(int heroLevel) => heroLevel >= MinLevel;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is refactoring?",
                null,
                ["Improving how code is written without changing what it does", "Adding a new feature to a program", "Fixing a bug so the output changes", "Deleting comments to make a program faster"],
                0,
                "A refactor makes code clearer or better shaped, and the output stays exactly the same. If the output changes, it's a bug fix or a new bug."),
            new QuizQuestion(
                "What is a magic number?",
                null,
                ["A number in code with no name to say what it means", "A number that changes while the program runs", "A random number", "A number the compiler works out for you"],
                0,
                "In level * 14, the 14 is a magic number: nothing says it's health per level. A constant gives it a name."),
            new QuizQuestion(
                "Which is the clearest name for a bool that's true when the hero carries the key?",
                null,
                ["hasKey", "key", "k", "keyCheck"],
                0,
                "A bool's name reads best as a yes-or-no question. if (hasKey) reads like a sentence."),
            new QuizQuestion(
                "How do you check that a refactor worked?",
                null,
                ["Run it and compare the output with the output from before", "Check that the program is shorter", "Check that there are no warnings", "Ask the compiler whether anything changed"],
                0,
                "A refactor's one rule is that the output doesn't change. The compiler can't know what you meant, so comparing the output is the check."),
            new QuizQuestion(
                "Which comment is the most useful?",
                null,
                ["// The ferry doesn't run at night, so travel waits until morning", "// add 1 to day", "// a loop", "// this is the code"],
                0,
                "A good comment says why, which the code can't. The others only repeat what the code already says, or nothing at all."),
        ],
        RecapCards =
        [
            new RecapCard("1.19.4.c1", "What is refactoring?", "Improving how code is written without changing what it does. The output must be exactly the same before and after."),
            new RecapCard("1.19.4.c2", "How do you get rid of a magic number?", "Give it a name with const, such as const int HealthPerLevel = 14;, and use the name instead."),
            new RecapCard("1.19.4.c3", "How should a method that answers yes or no hand back its answer?", "By returning its condition directly, such as => gold >= price;, not with if, return true and return false."),
        ],
    };

    private static LessonContent CommonBeginnerMistakes() => new()
    {
        LessonId = "1.19.5",
        Concept = """
            Some mistakes are made by nearly everyone learning to program, and still made now and then by people who've programmed for years. Most of them run without an error, so the compiler can't help, and they give answers that are almost right. Learn their shapes, and you'll spot them in seconds instead of hunting for an hour.

            The most common of all is the **off-by-one error**: a bug where a loop or index goes one step too far or stops one step short. In a game, it's the last wolf in the pack that never attacks, the shop that lists every item but the first, or the reward that pays for four quests out of five.

            Think of a fence 10 metres long, with a post every metre. How many posts? Not 10, but 11, because there's one at each end. Counting the gaps and counting the posts give different answers, and off-by-one errors live in that difference.

            **An off-by-one error:**

            ```
            string[] party = ["Ayla", "Bram", "Cole"];
            for (int i = 0; i <= party.Length; i++)
            {
                Console.WriteLine(party[i]);
            }
            ```

            It prints the three names, and then stops:

            ```text
            IndexOutOfRangeException: Index was outside the bounds of the array.
            ```

            The names are at indexes 0, 1 and 2. `i <= party.Length` lets i reach 3, and there's no element at index 3. The fix is `i < party.Length`.

            **Where off-by-one errors hide:**

            - `<=` where `<` was meant, or the other way round. An array's indexes run from 0 to `Length - 1`, so a loop over one uses `i < array.Length`.
            - Starting at 1 instead of 0, which skips the first element.
            - Counting a range: levels 3 to 7 are 5 levels, `7 - 3 + 1`, not 4.
            - "From 1 to 5" written as `i < 5`, which stops at 4.

            **How to avoid them:**

            1. When you need every element, use foreach. It can't go one too far.
            2. For a counting loop, say the first and last values out loud, then check the code gives exactly those.
            3. Check each **edge case**: a value right at a limit, such as 0, the last index, or a price exactly equal to the gold, where mistakes like to hide. Trace the first and the last trip round a loop, as in lesson 1.6.1.

            **The other usual suspects.** These all run without an error, and you've met each of them before:

            - Integer division: `7 / 2` is 3 (lesson 1.10.1). For an average, make one side a double first: `(double)total / count`.
            - A string method's answer thrown away: `name.ToUpper();` on its own changes nothing, because strings never change (lesson 1.9.6). Keep the answer: `name = name.ToUpper();`.
            - Text plus numbers: `"Gold: " + 2 + 3` gives `Gold: 23`, because once there's text on the left, + joins text. Put the sum inside $"..." instead: `$"Gold: {2 + 3}"`.
            - Capitals: `"Sword" == "sword"` is false. When capitals shouldn't matter, compare the ToLower of both, or use StringComparison.OrdinalIgnoreCase (lesson 1.9.7).
            - A total that starts again: declared inside a loop, it's set back to 0 on every trip. Declare it before the loop.
            - A `;` straight after `if (...)`. The if then controls nothing, and the block under it always runs. The compiler only warns: **CS0642**, Possible mistaken empty statement.

            **The habit.** When the output is almost right, run down this list before anything else. Most of the time, the answer is on it.
            """,
        UnderTheHood = """
            **Why indexes start at 0.** An index says how far an element is from the start of the array. The first element is no distance from the start, so its index is 0, and the last element of an array of 3 is 2 steps along. That's why Length is always one more than the last index, and why `<=` with Length goes one too far.

            **Why the crash is a good thing.** The runtime checks every index against the array's length, and a bad one stops the program with an IndexOutOfRangeException at the exact line. Some older languages don't check, and quietly read whatever happens to be in memory after the array. A crash at the right line is much easier to fix than a wrong answer that turns up somewhere else.

            **Why "Gold: " + 2 + 3 joins.** The + operator works from left to right. First `"Gold: " + 2`, which has text on the left, so the 2 is joined on to make `Gold: 2`. Then that text plus 3 joins again. In `2 + 3 + " gold"`, the first + adds two ints before any text appears, so it's `5 gold`.

            **Why edges.** A loop that's wrong by one is right everywhere except at its first or its last trip. Values in the middle can't show the mistake; only the edges can.
            """,
        Words =
        [
            new GlossaryWord("edge case", "A value right at a limit, such as 0, the last index or a price exactly equal to the gold, where mistakes like to hide."),
        ],
        Examples =
        [
            new WorkedExample(
                "One too far, fixed",
                """
                string[] party = ["Ayla", "Bram", "Cole"];

                for (int i = 0; i < party.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {party[i]}");
                }
                Console.WriteLine($"Last in line: {party[party.Length - 1]}");
                """,
                """
                It prints:

                ```text
                1. Ayla
                2. Bram
                3. Cole
                Last in line: Cole
                ```

                - The loop runs while `i < party.Length`, so i is 0, 1 and 2, exactly the indexes the party has.
                - People count from 1, so the number shown is `i + 1`. The index itself stays at 0, 1 and 2.
                - The last element is at `party.Length - 1`, which is 2.

                **Try this:** change `<` to `<=` and run it. You'll see the three lines, then the IndexOutOfRangeException at i = 3.
                """),
            new WorkedExample(
                "Counting fenceposts",
                """
                int first = 3;
                int last = 7;
                int count = last - first + 1;
                Console.WriteLine($"Levels {first} to {last}: {count} levels");

                for (int level = first; level <= last; level++)
                {
                    Console.WriteLine($"Level {level}");
                }
                """,
                """
                It prints `Levels 3 to 7: 5 levels`, and then the five levels, `Level 3` to `Level 7`, one on each line.

                `last - first` is 4: that counts the gaps between the levels. The `+ 1` counts the posts, because both ends are included. The loop agrees: it starts at `first` and keeps going while `level <= last`, so 7 is printed too.

                **Try this:** change `<=` to `<`. Now the loop prints four levels while the count says five. When two ways of counting disagree, one of them is off by one.
                """),
            new WorkedExample(
                "Three suspects, caught",
                """
                int[] hits = [7, 8, 8];
                int total = 0;
                foreach (int hit in hits)
                {
                    total += hit;
                }
                double average = (double)total / hits.Length;

                string foe = "wolf";
                foe = foe.ToUpper();
                Console.WriteLine($"{foe}: average hit {average:F2}, from {hits.Length} hits");
                """,
                """
                It prints `WOLF: average hit 7.67, from 3 hits`. Three of the usual suspects would each have broken it:

                - Setting `total = 0;` inside the foreach would start the total again on every trip, so it would end up as just the last hit, 8.
                - Without `(double)`, 23 / 3 would be integer division, and the average would be 7.00.
                - Without `foe = `, ToUpper would make a capital copy and throw it away, and it would print `wolf`.

                **Try this:** make each mistake on purpose, one at a time, and look at what it does to the output. Knowing a mistake by its effect is half of fixing it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                for (int day = 1; day < 5; day++)
                {
                    Console.Write(day);
                }
                """,
                "The plan says \"for each day from 1 to 5\". What does this print?",
                ["1234", "12345", "01234", "2345"],
                0,
                "day < 5 stops before 5, so day 5 never happens. \"From 1 to 5\" needs day <= 5."),
            new PredictQuestion(
                """
                Console.WriteLine("Level " + 1 + 1);
                """,
                "What does this print?",
                ["Level 11", "Level 2", "Level 1 1", "Nothing: it's an error"],
                0,
                "\"Level \" + 1 is text, Level 1, and adding 1 to text joins another 1 on the end."),
            new PredictQuestion(
                """
                int[] gold = [5, 10, 15];
                int total = 0;
                for (int i = 1; i < gold.Length; i++)
                {
                    total += gold[i];
                }
                Console.WriteLine(total);
                """,
                "What does this print?",
                ["25", "30", "15", "Nothing: it stops with an IndexOutOfRangeException"],
                0,
                "The loop starts at index 1, so it skips the first element, 5. It adds 10 and 15, which is 25."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.19.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Rounds 1 to 5",
                Prompt = """
                    Write a for loop whose counter goes from 1 to 5, both included, and prints:

                    ```text
                    Round 1 of 5
                    Round 2 of 5
                    Round 3 of 5
                    Round 4 of 5
                    Round 5 of 5
                    ```
                    """,
                ExpectedOutput = "Round 1 of 5\nRound 2 of 5\nRound 3 of 5\nRound 4 of 5\nRound 5 of 5",
                MustContain = ["for ("],
                MustNotContain = ["Round 2", "Round 3"],
                Hint = "Say the first and last values out loud: 1 and 5. So the counter starts at 1, and the loop keeps going while it's at most 5.",
                Solution = """
                    int rounds = 5;
                    for (int round = 1; round <= rounds; round++)
                    {
                        Console.WriteLine($"Round {round} of {rounds}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.5.e2",
                Tier = ExerciseTier.Core,
                Title = "One too far",
                Prompt = """
                    This program prints three lines and then stops with `IndexOutOfRangeException: Index was outside the bounds of the array.` Fix the off-by-one error, so it prints:

                    ```text
                    You find a pelt.
                    You find a fang.
                    You find a claw.
                    ```
                    """,
                StarterCode = """
                    string[] loot = ["pelt", "fang", "claw"];
                    for (int i = 0; i <= loot.Length; i++)
                    {
                        Console.WriteLine($"You find a {loot[i]}.");
                    }
                    """,
                ExpectedOutput = "You find a pelt.\nYou find a fang.\nYou find a claw.",
                MustNotContain = ["<="],
                Hint = "The loot's indexes are 0, 1 and 2. What's the biggest value i reaches, and is there an element there?",
                Solution = """
                    string[] loot = ["pelt", "fang", "claw"];
                    for (int i = 0; i < loot.Length; i++)
                    {
                        Console.WriteLine($"You find a {loot[i]}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Number the roster",
                Prompt = """
                    Make an array of the names Ayla, Bram, Cole and Dara. Use a for loop over its indexes to print each name with a number counting from 1, then print the last name, finding its index with Length:

                    ```text
                    1. Ayla
                    2. Bram
                    3. Cole
                    4. Dara
                    Last: Dara
                    ```
                    """,
                ExpectedOutput = "1. Ayla\n2. Bram\n3. Cole\n4. Dara\nLast: Dara",
                MustContain = ["for (", "Length - 1"],
                MustNotContain = ["2. ", "Last: Dara"],
                Hint = "The index starts at 0, but people count from 1, so print i + 1. The last index is always one less than the Length.",
                Solution = """
                    string[] roster = ["Ayla", "Bram", "Cole", "Dara"];

                    for (int i = 0; i < roster.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {roster[i]}");
                    }
                    Console.WriteLine($"Last: {roster[roster.Length - 1]}");
                    """,
            },
            new Exercise
            {
                Id = "1.19.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: count the fenceposts",
                Prompt = """
                    Without looking back, write `int CountBetween(int first, int last)`, which gives back how many whole numbers there are from first to last, both included. Use it to print:

                    ```text
                    Levels 3 to 7: 5
                    Days 1 to 30: 30
                    Floors 4 to 4: 1
                    ```
                    """,
                ExpectedOutput = "Levels 3 to 7: 5\nDays 1 to 30: 30\nFloors 4 to 4: 1",
                MustContain = ["int CountBetween(int "],
                MustNotContain = [": 5\"", ": 30\"", ": 1\""],
                Hint = "last - first counts the gaps between the numbers. Both ends are included, so there's one more number than gaps.",
                Solution = """
                    Console.WriteLine($"Levels 3 to 7: {CountBetween(3, 7)}");
                    Console.WriteLine($"Days 1 to 30: {CountBetween(1, 30)}");
                    Console.WriteLine($"Floors 4 to 4: {CountBetween(4, 4)}");

                    int CountBetween(int first, int last) => last - first + 1;
                    """,
            },
            new Exercise
            {
                Id = "1.19.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The missing fraction",
                Prompt = """
                    The hits add up to 39, and there are 4 of them, so the average should be 9.75. This program prints `Average hit: 9.00`. Find the usual suspect and fix it, so it prints:

                    ```text
                    Average hit: 9.75
                    ```
                    """,
                StarterCode = """
                    int[] hits = [9, 12, 10, 8];
                    int total = 0;
                    foreach (int hit in hits)
                    {
                        total += hit;
                    }
                    double average = total / hits.Length;
                    Console.WriteLine($"Average hit: {average:F2}");
                    """,
                ExpectedOutput = "Average hit: 9.75",
                MustContain = ["(double)"],
                Hint = "Both sides of the / are ints, so the fraction is thrown away before the answer reaches the double. Make one side a double first.",
                Solution = """
                    int[] hits = [9, 12, 10, 8];
                    int total = 0;
                    foreach (int hit in hits)
                    {
                        total += hit;
                    }
                    double average = (double)total / hits.Length;
                    Console.WriteLine($"Average hit: {average:F2}");
                    """,
            },
            new Exercise
            {
                Id = "1.19.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Capitals don't count",
                Prompt = """
                    Write a program that reads three commands, one at a time, printing `Command?` before each. It answers `You attack!` for attack, typed with any mix of capitals, and `Unknown command.` for anything else. If you type `ATTACK`, `Attack` and `flee`, it prints:

                    ```text
                    Command?
                    You attack!
                    Command?
                    You attack!
                    Command?
                    Unknown command.
                    ```
                    """,
                Input = ["ATTACK", "Attack", "flee"],
                ExpectedOutput = "Command?\nYou attack!\nCommand?\nYou attack!\nCommand?\nUnknown command.",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["\"ATTACK\"", "\"Attack\""],
                Hint = "Don't check every way of writing it. Turn what was typed into lower case, then compare it with \"attack\".",
                Solution = """
                    const int Commands = 3;

                    for (int turn = 1; turn <= Commands; turn++)
                    {
                        Console.WriteLine("Command?");
                        string typed = Console.ReadLine() ?? "";
                        if (typed.ToLower() == "attack")
                        {
                            Console.WriteLine("You attack!");
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two suspects",
                Prompt = """
                    This report has two of the usual suspects in it: Ayla is missing, and the fair share has lost its fraction. Fix both, so it prints:

                    ```text
                    Ayla: 12 gold
                    Bram: 7 gold
                    Cole: 21 gold
                    Party total: 40
                    Fair share: 13.3
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int[] gold = [12, 7, 21];

                    int total = 0;
                    for (int i = 1; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i]}: {gold[i]} gold");
                        total += gold[i];
                    }
                    double share = total / party.Length;
                    Console.WriteLine($"Party total: {total}");
                    Console.WriteLine($"Fair share: {share:F1}");
                    """,
                ExpectedOutput = "Ayla: 12 gold\nBram: 7 gold\nCole: 21 gold\nParty total: 40\nFair share: 13.3",
                MustContain = ["(double)"],
                Hint = "Where does the loop start, and where is Ayla? Then look at the division: what type are both of its sides?",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int[] gold = [12, 7, 21];

                    int total = 0;
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i]}: {gold[i]} gold");
                        total += gold[i];
                    }
                    double share = (double)total / party.Length;
                    Console.WriteLine($"Party total: {total}");
                    Console.WriteLine($"Fair share: {share:F1}");
                    """,
            },
            new Exercise
            {
                Id = "1.19.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The latest entries",
                Prompt = """
                    A game's log keeps everything that happened, oldest first. Write `void ShowLatest(string[] log, int count)`, which prints a heading and then the last `count` entries, oldest first, or every entry if the log is shorter than that. Use it on these two logs, with a count of 3:

                    ```
                    string[] longLog = ["You wake.", "You eat.", "You walk north.", "A wolf appears.", "You win."];
                    string[] shortLog = ["You wake.", "You eat."];
                    ```

                    It should print:

                    ```text
                    -- Latest --
                    You walk north.
                    A wolf appears.
                    You win.
                    -- Latest --
                    You wake.
                    You eat.
                    ```
                    """,
                ExpectedOutput = "-- Latest --\nYou walk north.\nA wolf appears.\nYou win.\n-- Latest --\nYou wake.\nYou eat.",
                MustContain = ["void ShowLatest(string[] "],
                MustNotContain = ["WriteLine(\"You", "WriteLine(\"A wolf"],
                Hint = "The first entry to show is at log.Length - count. For the short log that's below 0, which is an edge case: Math.Max can keep it from going under 0.",
                Solution = """
                    string[] longLog = ["You wake.", "You eat.", "You walk north.", "A wolf appears.", "You win."];
                    string[] shortLog = ["You wake.", "You eat."];

                    ShowLatest(longLog, 3);
                    ShowLatest(shortLog, 3);

                    void ShowLatest(string[] log, int count)
                    {
                        Console.WriteLine("-- Latest --");
                        int start = Math.Max(0, log.Length - count);
                        for (int i = start; i < log.Length; i++)
                        {
                            Console.WriteLine(log[i]);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.19.5.d1",
                Prompt = """
                    This should say who's still standing, but after two lines it stops with `IndexOutOfRangeException: Index was outside the bounds of the array.` Fix it so it prints:

                    ```text
                    Ayla is standing.
                    Cole is standing.
                    ```
                    """,
                BrokenCode = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] health = [30, 0, 12];

                    for (int i = 0; i <= names.Length; i++)
                    {
                        if (health[i] > 0)
                        {
                            Console.WriteLine($"{names[i]} is standing.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla is standing.\nCole is standing.",
                Hint = "Trace the last trip round the loop. What is i, and is there an element at that index?",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] health = [30, 0, 12];

                    for (int i = 0; i < names.Length; i++)
                    {
                        if (health[i] > 0)
                        {
                            Console.WriteLine($"{names[i]} is standing.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.19.5.d2",
                Prompt = """
                    The hero has 2 potions and 3 elixirs, but this prints `Bottles: 23`. Fix it so it prints:

                    ```text
                    Bottles: 5
                    ```
                    """,
                BrokenCode = """
                    int potions = 2;
                    int elixirs = 3;
                    Console.WriteLine("Bottles: " + potions + elixirs);
                    """,
                ExpectedOutput = "Bottles: 5",
                Hint = "The + works from left to right, and once there's text on the left, it joins. How can you make the sum happen on its own?",
                Solution = """
                    int potions = 2;
                    int elixirs = 3;
                    Console.WriteLine($"Bottles: {potions + elixirs}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an off-by-one error?",
                null,
                ["A bug where a loop or index goes one step too far or stops one step short", "An error code that's one number away from the right one", "A loop that runs forever", "A missing semicolon on the first line"],
                0,
                "Off-by-one errors are the most common bug there is: <= where < was meant, starting at 1 instead of 0, or counting the gaps instead of the posts."),
            new QuizQuestion(
                "An array has a Length of 4. What's the index of its last element?",
                null,
                ["3", "4", "5", "0"],
                0,
                "Indexes start at 0, so 4 elements are at 0, 1, 2 and 3. The last index is always Length - 1."),
            new QuizQuestion(
                "What does name.ToUpper(); on a line of its own do to name?",
                "string name = \"ayla\";\nname.ToUpper();",
                ["Nothing: it makes an upper-case copy and throws it away", "It makes name upper case", "It's an error", "It prints AYLA"],
                0,
                "Strings never change. ToUpper hands back a new string, so you have to keep it: name = name.ToUpper();."),
            new QuizQuestion(
                "Which loop goes through every element of items with no chance of going one too far?",
                null,
                ["foreach (string item in items)", "for (int i = 0; i <= items.Length; i++)", "for (int i = 1; i < items.Length; i++)", "for (int i = 1; i <= items.Length; i++)"],
                0,
                "foreach hands you each element in turn and stops by itself. The others go one too far, skip the first element, or both."),
            new QuizQuestion(
                "Why check edge cases?",
                null,
                ["An off-by-one mistake only shows at a limit, so values in the middle can't catch it", "Edge cases run faster", "The compiler needs them to check the code", "Values in the middle are never used"],
                0,
                "A loop or comparison that's wrong by one is right everywhere except at its edges, so that's where to look."),
        ],
        RecapCards =
        [
            new RecapCard("1.19.5.c1", "What is an off-by-one error?", "A bug where a loop or index goes one step too far or stops one step short, such as i <= array.Length."),
            new RecapCard("1.19.5.c2", "What are an array's first and last indexes?", "0 and Length - 1."),
            new RecapCard("1.19.5.c3", "How many whole numbers are there from 3 to 7, both included?", "5: last - first + 1."),
            new RecapCard("1.19.5.c4", "What is an edge case?", "A value right at a limit, such as 0, the last index, or a price exactly equal to the gold. Mistakes like to hide there."),
        ],
    };

    private static LessonContent ProjectMiniAdventure() => new()
    {
        LessonId = "1.19.6",
        Concept = """
            **What you'll build:** the Old Watchtower, a tiny text adventure, planned and built from an empty file. The hero wakes in a cell at the top of a watchtower and has to escape. There are four rooms in a row, from west to east: the cell, the guard room, the stairway and the courtyard. A key hangs in the guard room, and the gate between the stairway and the courtyard is locked.

            The player types commands, in any mix of capitals:

            - `east` and `west` move one room. The ends of the tower are walls.
            - `take` picks up the key, in the guard room.
            - `look` describes the room again, `map` shows where the hero is, and `help` lists the commands.
            - `quit` gives up. Anything else gets `You can't do that here.`

            Walking through the gate into the courtyard wins the game. However it ends, the program says how many moves the hero made.

            **A sample run.** If you type `help`, `west`, `east`, `east`, `east`, `take`, `west`, `take`, `look`, `map`, `dance`, `east` and `east`, it prints:

            ```text
            THE OLD WATCHTOWER
            == Cell ==
            A damp cell. The door to the east hangs open.
            What now?
            Try: look, east, west, take, map, help or quit.
            What now?
            You can't go that way.
            What now?
            == Guard room ==
            A table, a cold lamp and an empty chair.
            A rusty key hangs on a hook.
            What now?
            == Stairway ==
            Stone steps wind down to a heavy gate in the east.
            What now?
            The gate is locked.
            What now?
            There's nothing to take.
            What now?
            == Guard room ==
            A table, a cold lamp and an empty chair.
            A rusty key hangs on a hook.
            What now?
            You take the rusty key.
            What now?
            == Guard room ==
            A table, a cold lamp and an empty chair.
            What now?
            Cell - [Guard room] - Stairway - Courtyard
            What now?
            You can't do that here.
            What now?
            == Stairway ==
            Stone steps wind down to a heavy gate in the east.
            What now?
            The key turns, and the gate swings open.
            == Courtyard ==
            Cold night air, and the open road beyond the wall.
            You're free!
            Moves: 5
            ```

            **The plan.** You'll build it in eight steps, running it after each one:

            1. Write the plan as comments. Then make the rooms, two arrays and a Describe method, and show the first room.
            2. Add the command loop, with look, quit and an answer for anything else.
            3. Walk east and west, with IsInside to stop at the walls.
            4. Hang the key in the guard room, and add take.
            5. Lock the gate.
            6. End the game in the courtyard.
            7. Count the moves, and add help.
            8. Add the map.

            Each step starts from your code for the step before. Every step uses this unit and earlier ones, and nothing new: the plan breaks the game down (lesson 1.19.1) and sits at the top as comments (lesson 1.19.2), each step is built and checked before the next (lesson 1.19.3), the names say what things are (lesson 1.19.4), and the walls are edges to check (lesson 1.19.5).
            """,
        UnderTheHood = """
            **Plan before typing.** The four plan lines at the top of step 1 are the whole game in English. Every later step fills in part of one of them, so when you're not sure where a piece of code belongs, the plan tells you.

            **Data first.** The rooms come first, because everything else reads them. Two arrays with the same indexes hold each room's name and description, so a room is just a number, and moving is adding or taking 1. Changing the tower means changing the arrays, not the code.

            **The smallest thing that runs.** Step 1 only shows one room, and step 2's loop can only look and quit. Each is a whole program you can run and check. From then on, every step adds one feature, and if the output goes wrong, the new code is where to look.

            **A loop that reads like a list.** Each command gets an if that does its job and then continue, which goes straight back to the top for the next command. Moving comes last, guarded the same way: not a direction, off the map, the locked gate. The main path, actually moving, sits at the bottom with nothing nested around it.

            **Test the bad input too.** The checks walk into walls, try the gate without the key, take twice and type words the game doesn't know, as well as playing well. The edges are checked on purpose: the first room, the last one, and the gate just before it. And if the input runs out, `?? "quit"` ends the game instead of asking forever.
            """,
        Examples =
        [
            new WorkedExample(
                "The market",
                """
                const int BreadPrice = 2;

                int gold = 5;
                string[] commands = ["look", "buy", "buy", "buy", "leave"];

                foreach (string command in commands)
                {
                    Console.WriteLine($"> {command}");
                    if (command == "leave")
                    {
                        break;
                    }
                    if (command == "look")
                    {
                        Console.WriteLine($"Stalls of bread and cheese. Bread is {BreadPrice} gold.");
                        continue;
                    }
                    if (command != "buy")
                    {
                        Console.WriteLine("You can't do that here.");
                        continue;
                    }
                    if (gold < BreadPrice)
                    {
                        Console.WriteLine("You can't afford any bread.");
                        continue;
                    }

                    gold -= BreadPrice;
                    Console.WriteLine("You buy a loaf.");
                }
                Console.WriteLine($"Gold left: {gold}");
                """,
                """
                A smaller program with the project's shape: commands, one at a time, each handled by an if that ends with continue or break. It prints:

                ```text
                > look
                Stalls of bread and cheese. Bread is 2 gold.
                > buy
                You buy a loaf.
                > buy
                You buy a loaf.
                > buy
                You can't afford any bread.
                > leave
                Gold left: 1
                ```

                The commands come from an array, so it runs the same way every time; in the project they come from the player. Buying is the main path, so it sits at the bottom, after the guards: not a command it knows, not enough gold.

                **Try this:** put `"dance"` in the array, before `"leave"`, and predict the line it prints.
                """),
            new WorkedExample(
                "The locked chest",
                """
                bool hasKey = false;
                string[] actions = ["open", "search", "search", "open"];

                foreach (string action in actions)
                {
                    Console.WriteLine($"> {action}");
                    if (action == "search")
                    {
                        Console.WriteLine(hasKey ? "You find nothing else." : "Under the straw, you find a small key.");
                        hasKey = true;
                        continue;
                    }
                    if (!hasKey)
                    {
                        Console.WriteLine("The chest is locked.");
                        continue;
                    }

                    Console.WriteLine("The key turns. Inside the chest: 20 gold.");
                }
                """,
                """
                One bool remembers something that happened earlier, and changes what later actions do. It prints:

                ```text
                > open
                The chest is locked.
                > search
                Under the straw, you find a small key.
                > search
                You find nothing else.
                > open
                The key turns. Inside the chest: 20 gold.
                ```

                The first open is turned away, because hasKey is still false. The first search finds the key and sets hasKey, so the second search finds nothing, and the last open works.

                **Try this:** swap the first two actions. With the key found first, which lines change?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(IsInside(0, 4));
                Console.WriteLine(IsInside(4, 4));

                bool IsInside(int index, int count) => index >= 0 && index < count;
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "False, then True"],
                0,
                "An array of 4 elements has indexes 0 to 3. 0 is the first edge and is inside; 4 is one past the last, so it isn't."),
            new PredictQuestion(
                """
                string command = Console.ReadLine() ?? "quit";
                Console.WriteLine(command);
                """,
                "There's no input left, so ReadLine gives back null. What does this print?",
                ["quit", "null", "Nothing: the program stops with an error", "An empty line"],
                0,
                "?? gives the value on its right when the one on its left is null, so command is \"quit\". That's how the game ends when the input runs out."),
            new PredictQuestion(
                """
                string[] commands = ["look", "jump", "quit", "look"];

                foreach (string command in commands)
                {
                    if (command == "quit")
                    {
                        break;
                    }
                    if (command == "look")
                    {
                        Console.WriteLine("You look around.");
                        continue;
                    }
                    Console.WriteLine("You can't do that here.");
                }
                """,
                "What does this print?",
                ["You look around., then You can't do that here.", "You look around. twice, with You can't do that here. between", "You look around., then You can't do that here. twice", "Only You look around."],
                0,
                "look prints and continue skips to the next command. jump matches nothing, so it reaches the last line. quit breaks out of the loop, so the second look never runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.19.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the rooms",
                Prompt = """
                    Without looking back at the examples, start the Old Watchtower from an empty file. First type the plan as comments:

                    ```
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.
                    ```

                    Then make the rooms. `string[] names` holds Cell, Guard room, Stairway and Courtyard. `string[] descriptions` holds, at the same indexes:

                    ```text
                    A damp cell. The door to the east hangs open.
                    A table, a cold lamp and an empty chair.
                    Stone steps wind down to a heavy gate in the east.
                    Cold night air, and the open road beyond the wall.
                    ```

                    Make `const int Cell = 0;` and a variable `room` that starts there. Write `void Describe(string[] roomNames, string[] roomTexts, int place)`, which prints a room's name between `==` signs, and then its description. Print the title and describe the room the hero starts in:

                    ```text
                    THE OLD WATCHTOWER
                    == Cell ==
                    A damp cell. The door to the east hangs open.
                    ```
                    """,
                ExpectedOutput = "THE OLD WATCHTOWER\n== Cell ==\nA damp cell. The door to the east hangs open.",
                MustContain = ["//", "string[] names", "string[] descriptions", "void Describe(string[] "],
                MustNotContain = ["\"== Cell ==\""],
                Hint = "The same index picks a room's name and its description, so Describe prints roomNames[place] between the == signs, then roomTexts[place].",
                Solution = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room);

                    void Describe(string[] roomNames, string[] roomTexts, int place)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the command loop",
                Prompt = """
                    Add the game loop under the first description. Each time round, print `What now?` and read a command, trimmed and in lower case, with `?? "quit"` so the game ends if the input runs out. Then:

                    - `quit` prints `You sit down and wait for morning.` and leaves the loop with break.
                    - `look` describes the room again, and continue goes back for the next command.
                    - Anything else gets `You can't do that here.`

                    If you type `LOOK`, `jump` and `quit`, it prints:

                    ```text
                    THE OLD WATCHTOWER
                    == Cell ==
                    A damp cell. The door to the east hangs open.
                    What now?
                    == Cell ==
                    A damp cell. The door to the east hangs open.
                    What now?
                    You can't do that here.
                    What now?
                    You sit down and wait for morning.
                    ```
                    """,
                StarterCode = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room);

                    void Describe(string[] roomNames, string[] roomTexts, int place)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                    }
                    """,
                Input = ["LOOK", "jump", "quit"],
                ExpectedOutput = "THE OLD WATCHTOWER\n== Cell ==\nA damp cell. The door to the east hangs open.\nWhat now?\n== Cell ==\nA damp cell. The door to the east hangs open.\nWhat now?\nYou can't do that here.\nWhat now?\nYou sit down and wait for morning.",
                MustContain = ["while (", "?? \"quit\"", "ToLower()"],
                Hint = "while (true) repeats until a break. Read with (Console.ReadLine() ?? \"quit\").Trim().ToLower(), then one if for quit and one for look, each ending with break or continue.",
                Solution = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room);
                            continue;
                        }

                        Console.WriteLine("You can't do that here.");
                    }

                    void Describe(string[] roomNames, string[] roomTexts, int place)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.19.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: east and west",
                Prompt = """
                    Add walking. A command that isn't east or west still gets `You can't do that here.`. For east or west, work out the target room: one more than the hero's room for east, one less for west. Write `bool IsInside(int index, int count)`, which is true when an index is inside an array of that many elements, and use it to stop at the walls with `You can't go that way.`. Otherwise, move into the target room and describe it.

                    If you type `west`, `east`, `east`, `west` and `quit`, it prints:

                    ```text
                    THE OLD WATCHTOWER
                    == Cell ==
                    A damp cell. The door to the east hangs open.
                    What now?
                    You can't go that way.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    What now?
                    == Stairway ==
                    Stone steps wind down to a heavy gate in the east.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    What now?
                    You sit down and wait for morning.
                    ```
                    """,
                StarterCode = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room);
                            continue;
                        }

                        Console.WriteLine("You can't do that here.");
                    }

                    void Describe(string[] roomNames, string[] roomTexts, int place)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                    }
                    """,
                Input = ["west", "east", "east", "west", "quit"],
                ExpectedOutput = "THE OLD WATCHTOWER\n== Cell ==\nA damp cell. The door to the east hangs open.\nWhat now?\nYou can't go that way.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nWhat now?\n== Stairway ==\nStone steps wind down to a heavy gate in the east.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nWhat now?\nYou sit down and wait for morning.",
                MustContain = ["bool IsInside(int "],
                Hint = "Turn the last line of the loop into a guard: if the command isn't east and isn't west, answer and continue. An index is inside when it's at least 0 and less than the count.",
                Solution = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room);
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }

                        room = target;
                        Describe(names, descriptions, room);
                    }

                    void Describe(string[] roomNames, string[] roomTexts, int place)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
            },
            new Exercise
            {
                Id = "1.19.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the key",
                Prompt = """
                    Hang a key in the guard room. Add `const int GuardRoom = 1;` and `bool hasKey = false;`. Give Describe a fourth parameter, `bool keyTaken`, so that in the guard room it adds `A rusty key hangs on a hook.` while the key is still there, and pass hasKey in every call. Then add `take`: in the guard room, if the key is there, the hero takes it with `You take the rusty key.`. Anywhere else, or once it's taken, `take` gets `There's nothing to take.`.

                    If you type `take`, `east`, `take`, `take`, `look` and `quit`, it prints:

                    ```text
                    THE OLD WATCHTOWER
                    == Cell ==
                    A damp cell. The door to the east hangs open.
                    What now?
                    There's nothing to take.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    A rusty key hangs on a hook.
                    What now?
                    You take the rusty key.
                    What now?
                    There's nothing to take.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    What now?
                    You sit down and wait for morning.
                    ```
                    """,
                StarterCode = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room);
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }

                        room = target;
                        Describe(names, descriptions, room);
                    }

                    void Describe(string[] roomNames, string[] roomTexts, int place)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
                Input = ["take", "east", "take", "take", "look", "quit"],
                ExpectedOutput = "THE OLD WATCHTOWER\n== Cell ==\nA damp cell. The door to the east hangs open.\nWhat now?\nThere's nothing to take.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nA rusty key hangs on a hook.\nWhat now?\nYou take the rusty key.\nWhat now?\nThere's nothing to take.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nWhat now?\nYou sit down and wait for morning.",
                MustContain = ["const int GuardRoom", "bool hasKey"],
                Hint = "The key is there when the hero is in the guard room and hasn't taken it yet: room == GuardRoom && !hasKey. Put the take command's if after look, ending with continue.",
                Solution = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;
                    const int GuardRoom = 1;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;
                    bool hasKey = false;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room, hasKey);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room, hasKey);
                            continue;
                        }
                        if (command == "take")
                        {
                            if (room == GuardRoom && !hasKey)
                            {
                                hasKey = true;
                                Console.WriteLine("You take the rusty key.");
                            }
                            else
                            {
                                Console.WriteLine("There's nothing to take.");
                            }
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }

                        room = target;
                        Describe(names, descriptions, room, hasKey);
                    }

                    void Describe(string[] roomNames, string[] roomTexts, int place, bool keyTaken)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                        if (place == GuardRoom && !keyTaken)
                        {
                            Console.WriteLine("A rusty key hangs on a hook.");
                        }
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
            },
            new Exercise
            {
                Id = "1.19.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the locked gate",
                Prompt = """
                    Lock the gate between the stairway and the courtyard. Add `const int Courtyard = 3;`. When the target is the courtyard: without the key, print `The gate is locked.` and go back for the next command; with it, print `The key turns, and the gate swings open.` and walk through.

                    If you type `east`, `east`, `east`, `west`, `take`, `east`, `east` and `quit`, it prints:

                    ```text
                    THE OLD WATCHTOWER
                    == Cell ==
                    A damp cell. The door to the east hangs open.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    A rusty key hangs on a hook.
                    What now?
                    == Stairway ==
                    Stone steps wind down to a heavy gate in the east.
                    What now?
                    The gate is locked.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    A rusty key hangs on a hook.
                    What now?
                    You take the rusty key.
                    What now?
                    == Stairway ==
                    Stone steps wind down to a heavy gate in the east.
                    What now?
                    The key turns, and the gate swings open.
                    == Courtyard ==
                    Cold night air, and the open road beyond the wall.
                    What now?
                    You sit down and wait for morning.
                    ```
                    """,
                StarterCode = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;
                    const int GuardRoom = 1;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;
                    bool hasKey = false;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room, hasKey);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room, hasKey);
                            continue;
                        }
                        if (command == "take")
                        {
                            if (room == GuardRoom && !hasKey)
                            {
                                hasKey = true;
                                Console.WriteLine("You take the rusty key.");
                            }
                            else
                            {
                                Console.WriteLine("There's nothing to take.");
                            }
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }

                        room = target;
                        Describe(names, descriptions, room, hasKey);
                    }

                    void Describe(string[] roomNames, string[] roomTexts, int place, bool keyTaken)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                        if (place == GuardRoom && !keyTaken)
                        {
                            Console.WriteLine("A rusty key hangs on a hook.");
                        }
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
                Input = ["east", "east", "east", "west", "take", "east", "east", "quit"],
                ExpectedOutput = "THE OLD WATCHTOWER\n== Cell ==\nA damp cell. The door to the east hangs open.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nA rusty key hangs on a hook.\nWhat now?\n== Stairway ==\nStone steps wind down to a heavy gate in the east.\nWhat now?\nThe gate is locked.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nA rusty key hangs on a hook.\nWhat now?\nYou take the rusty key.\nWhat now?\n== Stairway ==\nStone steps wind down to a heavy gate in the east.\nWhat now?\nThe key turns, and the gate swings open.\n== Courtyard ==\nCold night air, and the open road beyond the wall.\nWhat now?\nYou sit down and wait for morning.",
                MustContain = ["const int Courtyard"],
                Hint = "The gate check goes after the wall check and before the move. Inside if (target == Courtyard), a guard for !hasKey answers and continues; past it, the gate opens.",
                Solution = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;
                    const int GuardRoom = 1;
                    const int Courtyard = 3;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;
                    bool hasKey = false;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room, hasKey);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room, hasKey);
                            continue;
                        }
                        if (command == "take")
                        {
                            if (room == GuardRoom && !hasKey)
                            {
                                hasKey = true;
                                Console.WriteLine("You take the rusty key.");
                            }
                            else
                            {
                                Console.WriteLine("There's nothing to take.");
                            }
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }
                        if (target == Courtyard)
                        {
                            if (!hasKey)
                            {
                                Console.WriteLine("The gate is locked.");
                                continue;
                            }
                            Console.WriteLine("The key turns, and the gate swings open.");
                        }

                        room = target;
                        Describe(names, descriptions, room, hasKey);
                    }

                    void Describe(string[] roomNames, string[] roomTexts, int place, bool keyTaken)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                        if (place == GuardRoom && !keyTaken)
                        {
                            Console.WriteLine("A rusty key hangs on a hook.");
                        }
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
            },
            new Exercise
            {
                Id = "1.19.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: free",
                Prompt = """
                    Reaching the courtyard should end the game. After describing the room the hero walks into, if it's the courtyard, print `You're free!` and leave the loop.

                    If you type the same commands as in step 5, but without the quit at the end, it prints:

                    ```text
                    THE OLD WATCHTOWER
                    == Cell ==
                    A damp cell. The door to the east hangs open.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    A rusty key hangs on a hook.
                    What now?
                    == Stairway ==
                    Stone steps wind down to a heavy gate in the east.
                    What now?
                    The gate is locked.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    A rusty key hangs on a hook.
                    What now?
                    You take the rusty key.
                    What now?
                    == Stairway ==
                    Stone steps wind down to a heavy gate in the east.
                    What now?
                    The key turns, and the gate swings open.
                    == Courtyard ==
                    Cold night air, and the open road beyond the wall.
                    You're free!
                    ```
                    """,
                StarterCode = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;
                    const int GuardRoom = 1;
                    const int Courtyard = 3;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;
                    bool hasKey = false;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room, hasKey);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room, hasKey);
                            continue;
                        }
                        if (command == "take")
                        {
                            if (room == GuardRoom && !hasKey)
                            {
                                hasKey = true;
                                Console.WriteLine("You take the rusty key.");
                            }
                            else
                            {
                                Console.WriteLine("There's nothing to take.");
                            }
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }
                        if (target == Courtyard)
                        {
                            if (!hasKey)
                            {
                                Console.WriteLine("The gate is locked.");
                                continue;
                            }
                            Console.WriteLine("The key turns, and the gate swings open.");
                        }

                        room = target;
                        Describe(names, descriptions, room, hasKey);
                    }

                    void Describe(string[] roomNames, string[] roomTexts, int place, bool keyTaken)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                        if (place == GuardRoom && !keyTaken)
                        {
                            Console.WriteLine("A rusty key hangs on a hook.");
                        }
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
                Input = ["east", "east", "east", "west", "take", "east", "east"],
                ExpectedOutput = "THE OLD WATCHTOWER\n== Cell ==\nA damp cell. The door to the east hangs open.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nA rusty key hangs on a hook.\nWhat now?\n== Stairway ==\nStone steps wind down to a heavy gate in the east.\nWhat now?\nThe gate is locked.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nA rusty key hangs on a hook.\nWhat now?\nYou take the rusty key.\nWhat now?\n== Stairway ==\nStone steps wind down to a heavy gate in the east.\nWhat now?\nThe key turns, and the gate swings open.\n== Courtyard ==\nCold night air, and the open road beyond the wall.\nYou're free!",
                Hint = "It's one if at the very bottom of the loop, after Describe: if the room is now the courtyard, print and break.",
                Solution = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;
                    const int GuardRoom = 1;
                    const int Courtyard = 3;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;
                    bool hasKey = false;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room, hasKey);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room, hasKey);
                            continue;
                        }
                        if (command == "take")
                        {
                            if (room == GuardRoom && !hasKey)
                            {
                                hasKey = true;
                                Console.WriteLine("You take the rusty key.");
                            }
                            else
                            {
                                Console.WriteLine("There's nothing to take.");
                            }
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }
                        if (target == Courtyard)
                        {
                            if (!hasKey)
                            {
                                Console.WriteLine("The gate is locked.");
                                continue;
                            }
                            Console.WriteLine("The key turns, and the gate swings open.");
                        }

                        room = target;
                        Describe(names, descriptions, room, hasKey);
                        if (room == Courtyard)
                        {
                            Console.WriteLine("You're free!");
                            break;
                        }
                    }

                    void Describe(string[] roomNames, string[] roomTexts, int place, bool keyTaken)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                        if (place == GuardRoom && !keyTaken)
                        {
                            Console.WriteLine("A rusty key hangs on a hook.");
                        }
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
            },
            new Exercise
            {
                Id = "1.19.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: moves and help",
                Prompt = """
                    Count the moves: a variable `moves`, starting at 0, that goes up by 1 each time the hero walks into another room, printed after the loop as `Moves: 2`, however the game ends. Then add `help`, which prints `Try: look, east, west, take, help or quit.`.

                    If you type `help`, `east`, `west` and `quit`, it prints:

                    ```text
                    THE OLD WATCHTOWER
                    == Cell ==
                    A damp cell. The door to the east hangs open.
                    What now?
                    Try: look, east, west, take, help or quit.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    A rusty key hangs on a hook.
                    What now?
                    == Cell ==
                    A damp cell. The door to the east hangs open.
                    What now?
                    You sit down and wait for morning.
                    Moves: 2
                    ```
                    """,
                StarterCode = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;
                    const int GuardRoom = 1;
                    const int Courtyard = 3;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;
                    bool hasKey = false;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room, hasKey);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room, hasKey);
                            continue;
                        }
                        if (command == "take")
                        {
                            if (room == GuardRoom && !hasKey)
                            {
                                hasKey = true;
                                Console.WriteLine("You take the rusty key.");
                            }
                            else
                            {
                                Console.WriteLine("There's nothing to take.");
                            }
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }
                        if (target == Courtyard)
                        {
                            if (!hasKey)
                            {
                                Console.WriteLine("The gate is locked.");
                                continue;
                            }
                            Console.WriteLine("The key turns, and the gate swings open.");
                        }

                        room = target;
                        Describe(names, descriptions, room, hasKey);
                        if (room == Courtyard)
                        {
                            Console.WriteLine("You're free!");
                            break;
                        }
                    }

                    void Describe(string[] roomNames, string[] roomTexts, int place, bool keyTaken)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                        if (place == GuardRoom && !keyTaken)
                        {
                            Console.WriteLine("A rusty key hangs on a hook.");
                        }
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
                Input = ["help", "east", "west", "quit"],
                ExpectedOutput = "THE OLD WATCHTOWER\n== Cell ==\nA damp cell. The door to the east hangs open.\nWhat now?\nTry: look, east, west, take, help or quit.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nA rusty key hangs on a hook.\nWhat now?\n== Cell ==\nA damp cell. The door to the east hangs open.\nWhat now?\nYou sit down and wait for morning.\nMoves: 2",
                MustContain = ["int moves"],
                Hint = "A move happens in one place only: where room = target. Add 1 there. The loop ends with break whichever way the game ends, so print the moves after it.",
                Solution = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;
                    const int GuardRoom = 1;
                    const int Courtyard = 3;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;
                    bool hasKey = false;
                    int moves = 0;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room, hasKey);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room, hasKey);
                            continue;
                        }
                        if (command == "help")
                        {
                            Console.WriteLine("Try: look, east, west, take, help or quit.");
                            continue;
                        }
                        if (command == "take")
                        {
                            if (room == GuardRoom && !hasKey)
                            {
                                hasKey = true;
                                Console.WriteLine("You take the rusty key.");
                            }
                            else
                            {
                                Console.WriteLine("There's nothing to take.");
                            }
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }
                        if (target == Courtyard)
                        {
                            if (!hasKey)
                            {
                                Console.WriteLine("The gate is locked.");
                                continue;
                            }
                            Console.WriteLine("The key turns, and the gate swings open.");
                        }

                        room = target;
                        moves++;
                        Describe(names, descriptions, room, hasKey);
                        if (room == Courtyard)
                        {
                            Console.WriteLine("You're free!");
                            break;
                        }
                    }

                    Console.WriteLine($"Moves: {moves}");

                    void Describe(string[] roomNames, string[] roomTexts, int place, bool keyTaken)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                        if (place == GuardRoom && !keyTaken)
                        {
                            Console.WriteLine("A rusty key hangs on a hook.");
                        }
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
            },
            new Exercise
            {
                Id = "1.19.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the map",
                Prompt = """
                    Add `map`, which shows every room on one line, with ` - ` between them and the hero's room in square brackets, such as `Cell - [Guard room] - Stairway - Courtyard`. Write it as `void ShowMap(string[] roomNames, int place)`, which makes a copy of the names, marks the hero's room in the copy, and joins them. Add map to the help line too: `Try: look, east, west, take, map, help or quit.`.

                    That finishes the game. With the commands from the sample run, `help`, `west`, `east`, `east`, `east`, `take`, `west`, `take`, `look`, `map`, `dance`, `east` and `east`, it prints:

                    ```text
                    THE OLD WATCHTOWER
                    == Cell ==
                    A damp cell. The door to the east hangs open.
                    What now?
                    Try: look, east, west, take, map, help or quit.
                    What now?
                    You can't go that way.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    A rusty key hangs on a hook.
                    What now?
                    == Stairway ==
                    Stone steps wind down to a heavy gate in the east.
                    What now?
                    The gate is locked.
                    What now?
                    There's nothing to take.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    A rusty key hangs on a hook.
                    What now?
                    You take the rusty key.
                    What now?
                    == Guard room ==
                    A table, a cold lamp and an empty chair.
                    What now?
                    Cell - [Guard room] - Stairway - Courtyard
                    What now?
                    You can't do that here.
                    What now?
                    == Stairway ==
                    Stone steps wind down to a heavy gate in the east.
                    What now?
                    The key turns, and the gate swings open.
                    == Courtyard ==
                    Cold night air, and the open road beyond the wall.
                    You're free!
                    Moves: 5
                    ```
                    """,
                StarterCode = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;
                    const int GuardRoom = 1;
                    const int Courtyard = 3;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;
                    bool hasKey = false;
                    int moves = 0;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room, hasKey);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room, hasKey);
                            continue;
                        }
                        if (command == "help")
                        {
                            Console.WriteLine("Try: look, east, west, take, help or quit.");
                            continue;
                        }
                        if (command == "take")
                        {
                            if (room == GuardRoom && !hasKey)
                            {
                                hasKey = true;
                                Console.WriteLine("You take the rusty key.");
                            }
                            else
                            {
                                Console.WriteLine("There's nothing to take.");
                            }
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }
                        if (target == Courtyard)
                        {
                            if (!hasKey)
                            {
                                Console.WriteLine("The gate is locked.");
                                continue;
                            }
                            Console.WriteLine("The key turns, and the gate swings open.");
                        }

                        room = target;
                        moves++;
                        Describe(names, descriptions, room, hasKey);
                        if (room == Courtyard)
                        {
                            Console.WriteLine("You're free!");
                            break;
                        }
                    }

                    Console.WriteLine($"Moves: {moves}");

                    void Describe(string[] roomNames, string[] roomTexts, int place, bool keyTaken)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                        if (place == GuardRoom && !keyTaken)
                        {
                            Console.WriteLine("A rusty key hangs on a hook.");
                        }
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
                Input = ["help", "west", "east", "east", "east", "take", "west", "take", "look", "map", "dance", "east", "east"],
                ExpectedOutput = "THE OLD WATCHTOWER\n== Cell ==\nA damp cell. The door to the east hangs open.\nWhat now?\nTry: look, east, west, take, map, help or quit.\nWhat now?\nYou can't go that way.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nA rusty key hangs on a hook.\nWhat now?\n== Stairway ==\nStone steps wind down to a heavy gate in the east.\nWhat now?\nThe gate is locked.\nWhat now?\nThere's nothing to take.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nA rusty key hangs on a hook.\nWhat now?\nYou take the rusty key.\nWhat now?\n== Guard room ==\nA table, a cold lamp and an empty chair.\nWhat now?\nCell - [Guard room] - Stairway - Courtyard\nWhat now?\nYou can't do that here.\nWhat now?\n== Stairway ==\nStone steps wind down to a heavy gate in the east.\nWhat now?\nThe key turns, and the gate swings open.\n== Courtyard ==\nCold night air, and the open road beyond the wall.\nYou're free!\nMoves: 5",
                MustContain = ["void ShowMap(string[] ", "string.Join("],
                Hint = "[.. roomNames] makes a copy. Marking the array you're given would change names itself, because both refer to the same array, and the next look would print [Guard room]. string.Join(\" - \", marked) puts the separators in.",
                Solution = """
                    // The Old Watchtower: escape from the cell to the courtyard.
                    // 1. Set up the rooms, from west to east, and start in the cell.
                    // 2. Describe the room the hero is in.
                    // 3. Repeat until the hero escapes or quits: ask for a command, and do it.
                    // 4. Say how many moves it took.

                    const int Cell = 0;
                    const int GuardRoom = 1;
                    const int Courtyard = 3;

                    string[] names = ["Cell", "Guard room", "Stairway", "Courtyard"];
                    string[] descriptions =
                    [
                        "A damp cell. The door to the east hangs open.",
                        "A table, a cold lamp and an empty chair.",
                        "Stone steps wind down to a heavy gate in the east.",
                        "Cold night air, and the open road beyond the wall.",
                    ];
                    int room = Cell;
                    bool hasKey = false;
                    int moves = 0;

                    Console.WriteLine("THE OLD WATCHTOWER");
                    Describe(names, descriptions, room, hasKey);

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();

                        if (command == "quit")
                        {
                            Console.WriteLine("You sit down and wait for morning.");
                            break;
                        }
                        if (command == "look")
                        {
                            Describe(names, descriptions, room, hasKey);
                            continue;
                        }
                        if (command == "help")
                        {
                            Console.WriteLine("Try: look, east, west, take, map, help or quit.");
                            continue;
                        }
                        if (command == "map")
                        {
                            ShowMap(names, room);
                            continue;
                        }
                        if (command == "take")
                        {
                            if (room == GuardRoom && !hasKey)
                            {
                                hasKey = true;
                                Console.WriteLine("You take the rusty key.");
                            }
                            else
                            {
                                Console.WriteLine("There's nothing to take.");
                            }
                            continue;
                        }
                        if (command != "east" && command != "west")
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int target = command == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, names.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }
                        if (target == Courtyard)
                        {
                            if (!hasKey)
                            {
                                Console.WriteLine("The gate is locked.");
                                continue;
                            }
                            Console.WriteLine("The key turns, and the gate swings open.");
                        }

                        room = target;
                        moves++;
                        Describe(names, descriptions, room, hasKey);
                        if (room == Courtyard)
                        {
                            Console.WriteLine("You're free!");
                            break;
                        }
                    }

                    Console.WriteLine($"Moves: {moves}");

                    void Describe(string[] roomNames, string[] roomTexts, int place, bool keyTaken)
                    {
                        Console.WriteLine($"== {roomNames[place]} ==");
                        Console.WriteLine(roomTexts[place]);
                        if (place == GuardRoom && !keyTaken)
                        {
                            Console.WriteLine("A rusty key hangs on a hook.");
                        }
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;

                    void ShowMap(string[] roomNames, int place)
                    {
                        string[] marked = [.. roomNames];
                        marked[place] = $"[{marked[place]}]";
                        Console.WriteLine(string.Join(" - ", marked));
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.19.6.d1",
                Prompt = """
                    This corridor should stop at the Tower, its east end, but on the third move the program stops with `IndexOutOfRangeException: Index was outside the bounds of the array.` Fix it so it prints:

                    ```text
                    You walk into the Library.
                    You walk into the Tower.
                    You can't go that way.
                    You walk into the Library.
                    ```
                    """,
                BrokenCode = """
                    string[] rooms = ["Hall", "Library", "Tower"];
                    string[] moves = ["east", "east", "east", "west"];
                    int room = 0;

                    foreach (string move in moves)
                    {
                        int target = move == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, rooms.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }
                        room = target;
                        Console.WriteLine($"You walk into the {rooms[room]}.");
                    }

                    bool IsInside(int index, int count) => index >= 0 && index <= count;
                    """,
                ExpectedOutput = "You walk into the Library.\nYou walk into the Tower.\nYou can't go that way.\nYou walk into the Library.",
                Hint = "Check IsInside at the edge: there are 3 rooms, at indexes 0, 1 and 2. What does IsInside(3, 3) give back?",
                Solution = """
                    string[] rooms = ["Hall", "Library", "Tower"];
                    string[] moves = ["east", "east", "east", "west"];
                    int room = 0;

                    foreach (string move in moves)
                    {
                        int target = move == "east" ? room + 1 : room - 1;
                        if (!IsInside(target, rooms.Length))
                        {
                            Console.WriteLine("You can't go that way.");
                            continue;
                        }
                        room = target;
                        Console.WriteLine($"You walk into the {rooms[room]}.");
                    }

                    bool IsInside(int index, int count) => index >= 0 && index < count;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does each step of the project start from your code for the step before?",
                null,
                ["So you add one piece at a time, and a new mistake can only be in the new piece", "Because the compiler can only check small programs", "So the program runs faster", "Because code can't be deleted once it runs"],
                0,
                "Building a step at a time keeps every version runnable and checkable. When the output goes wrong, the step you just added is where to look."),
            new QuizQuestion(
                "Why does the game read commands with Console.ReadLine() ?? \"quit\"?",
                null,
                ["If the input runs out, ReadLine gives back null, and the game quits instead of asking forever", "So the player can't type quit", "To turn the command into lower case", "Because ReadLine always gives back null"],
                0,
                "?? swaps the null for \"quit\", so running out of input ends the game the same way typing quit does."),
            new QuizQuestion(
                "In the game loop, what does continue do after a command has been handled?",
                null,
                ["Skips the rest of this trip round the loop, and goes back to ask for the next command", "Ends the game", "Runs the same command again", "Moves the hero east"],
                0,
                "continue jumps to the next trip round the loop, so each command's if can finish its job and leave the rest of the loop alone."),
            new QuizQuestion(
                "Which values make the best checks of IsInside(index, 4)?",
                null,
                ["-1, 0, 3 and 4", "1, 2 and 3", "0 and 100", "Just 2"],
                0,
                "The edges of an array of 4 are 0 and 3. Checking each one and one past it, -1 and 4, catches a wrong < or <=."),
            new QuizQuestion(
                "Why does ShowMap mark a copy of the room names, not the array it's given?",
                null,
                ["The array it's given is names itself, so marking it would change the names for the rest of the game", "Arrays can't be changed after they're made", "string.Join only works on copies", "A copy is quicker to print"],
                0,
                "Passing an array passes a reference to the same array (lesson 1.15.5). Marking it would leave [Guard room] in names, and the next look would print it."),
        ],
        RecapCards =
        [
            new RecapCard("1.19.6.c1", "How do you build a program from a plan?", "Type the plan as comments, get the smallest part running, then add one step at a time, running and checking after each."),
            new RecapCard("1.19.6.c2", "How does the adventure keep track of its rooms?", "Two arrays with the same indexes, one for names and one for descriptions. A room is an index, so moving is adding or taking 1."),
            new RecapCard("1.19.6.c3", "What are the ways the game loop can end?", "Typing quit, reaching the courtyard, or running out of input, which ReadLine's null turns into quit. Each one leaves with break."),
        ],
    };
}
