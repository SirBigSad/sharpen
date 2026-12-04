namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.15, Problem solving: breaking problems down, planning them, reading code as the computer runs it, debugging, and writing code people can read.</summary>
internal static class Unit_1_15
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        BreakingProblemsDown(),
        Pseudocode(),
        TracingCodeByHand(),
        RubberDuckDebugging(),
        Breakpoints(),
        SteppingAndWatchingVariables(),
        WritingReadableCode(),
        CommonBeginnerMistakes(),
    ];

    private static LessonContent BreakingProblemsDown() => new()
    {
        LessonId = "1.15.1",
        Concept = """
            "Make a game" is too big to write. So is "make a fight". But "print the hero's health" is one line. Programming is mostly the skill of turning a big problem into small ones you already know how to solve. That skill is called **decomposition**.

            Think of cooking a feast. Nobody "makes dinner" in one step: you peel, chop, boil and plate, and each of those is simple. The recipe is the big problem, broken into steps a cook can do without thinking.

            **How to break a problem down:**

            1. **Say it in one sentence**, with what goes in and what comes out: "Given the hero's gold and a price, buy the potions if they can afford them."
            2. **List the steps** the program takes, in order, each starting with a verb: work out, check, pay, print.
            3. **Split again** any step you couldn't write in a few lines. Stop when every step is obvious.
            4. **Give steps their own methods**, with names that say what they do (unit 1.9). The top of your program then reads like your list.
            5. **Build one piece at a time**, running the program after each, starting with the simplest version that runs.

            **Top-down.** Write the main flow first, calling methods that don't exist yet. Every **CS0103** error is now an item on a to-do list: a step still to write. Then write each method.

            **Stubs.** A **stub** is a placeholder method that returns a fixed answer, such as `int WolfBite() => 5;`. With stubs, the whole program runs on day one, and you replace one stub at a time with the real rule, running the program after each.

            **What to look for:**

            - **Inputs and outputs.** What does each piece need, and what does it hand back? Those are its parameters and its return type.
            - **Repetition.** "For each foe" or "until someone falls" is a loop.
            - **Decisions.** "If the wolf is winding up" is an `if` or a `switch`.
            - **Values that travel together.** A tuple, or from unit 2.1, a class.

            **Signs a piece is still too big:** you need the word "and" to say what it does, it runs past a screen of code, or its loops and ifs are nested three deep.

            Emberfall's prototype, one fight and one conversation, breaks down the same way. "Run a fight" becomes: set up both sides, repeat a round until someone falls, then say who won. "Run a round" becomes: show the state line, choose an action, resolve it, let the enemy act. Each of those is a few lines.

            **Errors you'll meet on the way:**

            - **CS0103**: The name 'ShowState' does not exist in the current context. A step you've called but haven't written yet.
            - **CS0161**: not all code paths return a value. A stub with an empty body; give it a `return`.
            """,
        UnderTheHood = """
            **Why it works for people.** Psychologists find that people can hold only a few things in mind at once, often put at about four. A 60-line block asks you to juggle all of it. A method with a good name is one thing: once `TickDamage` works, you can use it without remembering how.

            **What it costs the computer.** Almost nothing. A method call is a handful of instructions, and the JIT often inlines small methods, copying them straight into the code that calls them (lesson 1.9.1), so no call is left at all. Write for the reader; the runtime takes care of the speed.

            **Stubs in real code.** Professionals write stubs too, usually as `throw new NotImplementedException();`, which stops the program with a clear message if the unfinished step is ever reached. You'll meet `throw` in unit 4.1. While learning, a stub that returns a fixed value is friendlier, because the program keeps running.

            **Testing the pieces.** Small methods with clear inputs and outputs are easy to check one at a time: call `HealthAfterRest(31, 90, 3)` and see whether it gives 90. Unit 4.4 turns checks like that into automatic tests that run every time you change the code.

            **Top-down and bottom-up.** Top-down starts from the main flow. **Bottom-up** starts from small, sure pieces, such as a method that keeps health between 0 and the maximum, and builds upwards. Real programmers mix the two: sketch the flow top-down, then build and test the pieces bottom-up.
            """,
        Examples =
        [
            new WorkedExample(
                "From one sentence to a program",
                """
                int gold = 50;
                int price = 12;
                int count = 3;

                int cost = TotalCost(price, count);
                if (CanAfford(gold, cost))
                {
                    gold -= cost;
                    Console.WriteLine($"Bought {count} potions for {cost} gold. {gold} gold left.");
                }
                else
                {
                    Console.WriteLine("Not enough gold.");
                }

                int TotalCost(int price, int count) => price * count;

                bool CanAfford(int gold, int cost) => gold >= cost;
                """,
                """
                The sentence was: given the hero's gold and a price, buy the potions if they can afford them. The steps were: work out the cost, check it, pay, print.

                - Each step that's a rule got a method with a verb for a name, so the main flow reads like the list.
                - Paying and printing were one line each, so they stayed where they were.
                - It prints `Bought 3 potions for 36 gold. 14 gold left.`

                Change `count` to 5. The cost is 60, `CanAfford` says no, and the other branch runs.
                """),
            new WorkedExample(
                "Top-down, with stubs",
                """
                int heroHealth = 30;
                int wolfHealth = 20;
                int round = 1;

                while (heroHealth > 0 && wolfHealth > 0)
                {
                    ShowState(round, heroHealth, wolfHealth);
                    wolfHealth -= HeroAttack(round);
                    if (wolfHealth > 0)
                    {
                        heroHealth -= WolfAttack(round);
                    }
                    round++;
                }
                Console.WriteLine(heroHealth > 0 ? "The wolf falls." : "You fall.");

                void ShowState(int round, int heroHealth, int wolfHealth) =>
                    Console.WriteLine($"Round {round} | You {heroHealth} | Wolf {wolfHealth}");

                int HeroAttack(int round) => 8;

                int WolfAttack(int round) => 5;
                """,
                """
                The main flow was written first: repeat a round until someone falls, then say who won.

                - `HeroAttack` and `WolfAttack` are stubs. They take the round, because the real rules will need it, but for now they return fixed hits.
                - Even so, the whole fight runs: three state lines, from `Round 1 | You 30 | Wolf 20` to `Round 3 | You 20 | Wolf 4`, then `The wolf falls.`

                Replace one stub with a real rule, such as a heavy blow every third round: `round % 3 == 0 ? 14 : 8`. Nothing else has to change.
                """),
            new WorkedExample(
                "Splitting a step that's too big",
                """
                string[] names = ["Ayla", "Al", "Bram Bold", "Cora7", "dain"];

                foreach (string name in names)
                {
                    Console.WriteLine($"{name}: {Verdict(name)}");
                }

                string Verdict(string name)
                {
                    if (!HasGoodLength(name))
                    {
                        return "must be 3 to 12 letters";
                    }
                    if (!IsAllLetters(name))
                    {
                        return "letters only";
                    }
                    if (!char.IsUpper(name[0]))
                    {
                        return "must start with a capital";
                    }
                    return "ok";
                }

                bool HasGoodLength(string name) => name.Length >= 3 && name.Length <= 12;

                bool IsAllLetters(string name)
                {
                    foreach (char c in name)
                    {
                        if (!char.IsLetter(c))
                        {
                            return false;
                        }
                    }
                    return true;
                }
                """,
                """
                "Check a hero's name" was too big for one condition, so it split into three rules, each with its own method.

                - `Ayla: ok` passes all three.
                - `Al: must be 3 to 12 letters`.
                - `Bram Bold: letters only`, because a space isn't a letter, and `Cora7: letters only` too.
                - `dain: must start with a capital`.

                `Verdict` reads like the rules themselves, with guard clauses from lesson 1.7.8. Adding a fourth rule means one new method and one new `if`.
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
                ["20", "0", "Nothing: Damage isn't finished", "-20"],
                0,
                "A stub is a real method that returns its fixed answer. 20 minus 0 is 20."),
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
                ["ABC", "ACB", "CBA", "BCA"],
                0,
                "Methods run when they're called, in the order of the calls. The order they're declared in doesn't matter."),
            new PredictQuestion(
                """
                Console.WriteLine(Describe(3));

                string Describe(int foes) => foes switch
                {
                    0 => "The road is clear.",
                    1 => "A lone wolf watches you.",
                    _ => $"{Count(foes)} shapes circle you.",
                };

                string Count(int n) => n == 3 ? "Three" : "Many";
                """,
                "What does this print?",
                ["Three shapes circle you.", "Many shapes circle you.", "A lone wolf watches you.", "3 shapes circle you."],
                0,
                "3 matches neither 0 nor 1, so the _ arm runs. It calls Count(3), which gives Three."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Stub it out",
                Prompt = """
                    The main flow is written, but `HeroHit` isn't, so the compiler reports CS0103. Write `int HeroHit(int round)` as a stub that always returns 10, so the whole program runs. It should print:

                    ```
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

                    // Write the HeroHit stub here.
                    """,
                ExpectedOutput = "Round 1: you hit for 10, the wolf has 20 left\nRound 2: you hit for 10, the wolf has 10 left\nRound 3: you hit for 10, the wolf has 0 left",
                MustContain = ["int HeroHit(int round)"],
                Hint = "One line at the bottom: a method that takes the round and returns 10, whatever the round is. The real rule can come later.",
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

                    int HeroHit(int round) => 10;
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Fill in the stubs",
                Prompt = """
                    The inn's main flow works, but its three stubs give fixed answers. Replace each with the real rule: a night costs 2 gold (1 for the room and 1 for a hot meal); you can afford it if your gold is at least the cost; and each night heals 25 health, but never above the maximum. The program should print:

                    ```
                    Ayla rests 3 nights for 6 gold. Health 90/90, gold 1.
                    Bram can't afford 2 nights.
                    Cora rests 2 nights for 4 gold. Health 55/60, gold 6.
                    ```
                    """,
                StarterCode = """
                    Stay("Ayla", 7, 31, 90, 3);
                    Stay("Bram", 3, 50, 70, 2);
                    Stay("Cora", 10, 5, 60, 2);

                    void Stay(string name, int gold, int health, int maxHealth, int nights)
                    {
                        int cost = RoomCost(nights);
                        if (!CanAfford(gold, cost))
                        {
                            Console.WriteLine($"{name} can't afford {nights} nights.");
                            return;
                        }
                        gold -= cost;
                        health = HealthAfterRest(health, maxHealth, nights);
                        Console.WriteLine($"{name} rests {nights} nights for {cost} gold. Health {health}/{maxHealth}, gold {gold}.");
                    }

                    // Stubs: replace each fixed answer with the real rule.
                    int RoomCost(int nights) => 0;

                    bool CanAfford(int gold, int cost) => true;

                    int HealthAfterRest(int health, int maxHealth, int nights) => health;
                    """,
                ExpectedOutput = "Ayla rests 3 nights for 6 gold. Health 90/90, gold 1.\nBram can't afford 2 nights.\nCora rests 2 nights for 4 gold. Health 55/60, gold 6.",
                MustContain = ["int RoomCost(int nights)", "bool CanAfford(int gold, int cost)", "int HealthAfterRest(int health, int maxHealth, int nights)"],
                Hint = "Each stub becomes a one-line rule. For the healing, add 25 for each night, then Math.Min keeps it from passing the maximum.",
                Solution = """
                    Stay("Ayla", 7, 31, 90, 3);
                    Stay("Bram", 3, 50, 70, 2);
                    Stay("Cora", 10, 5, 60, 2);

                    void Stay(string name, int gold, int health, int maxHealth, int nights)
                    {
                        int cost = RoomCost(nights);
                        if (!CanAfford(gold, cost))
                        {
                            Console.WriteLine($"{name} can't afford {nights} nights.");
                            return;
                        }
                        gold -= cost;
                        health = HealthAfterRest(health, maxHealth, nights);
                        Console.WriteLine($"{name} rests {nights} nights for {cost} gold. Health {health}/{maxHealth}, gold {gold}.");
                    }

                    int RoomCost(int nights) => nights * 2;

                    bool CanAfford(int gold, int cost) => gold >= cost;

                    int HealthAfterRest(int health, int maxHealth, int nights) => Math.Min(maxHealth, health + nights * 25);
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Name the steps",
                Prompt = "This works, but it's one block doing three jobs. Move each job into its own method, `int QuestXp(int level, int questLevel, int baseXp)`, `int GoldFor(int xp)` and `void PrintReward(int xp, int gold)`, so the main flow is three short lines. The output stays `Reward: 320 XP and 8 gold`.",
                StarterCode = """
                    int level = 6;
                    int questLevel = 5;
                    int baseXp = 400;

                    // Work out the XP: each level the hero is above the quest takes 20% off.
                    int difference = level - questLevel;
                    int xp = baseXp;
                    if (difference > 0)
                    {
                        xp = baseXp * (100 - difference * 20) / 100;
                    }

                    // Work out the gold: one gold for every 40 XP.
                    int gold = xp / 40;

                    // Print the reward.
                    Console.WriteLine($"Reward: {xp} XP and {gold} gold");
                    """,
                ExpectedOutput = "Reward: 320 XP and 8 gold",
                MustContain = ["int QuestXp(int level, int questLevel, int baseXp)", "int GoldFor(int xp)", "void PrintReward(int xp, int gold)"],
                Hint = "Each comment names a step, and each step becomes a method. The main flow ends up as: int xp = QuestXp(level, questLevel, baseXp); then the gold, then PrintReward(xp, gold);",
                Solution = """
                    int level = 6;
                    int questLevel = 5;
                    int baseXp = 400;

                    int xp = QuestXp(level, questLevel, baseXp);
                    int gold = GoldFor(xp);
                    PrintReward(xp, gold);

                    int QuestXp(int level, int questLevel, int baseXp)
                    {
                        int difference = level - questLevel;
                        if (difference <= 0)
                        {
                            return baseXp;
                        }
                        return baseXp * (100 - difference * 20) / 100;
                    }

                    int GoldFor(int xp) => xp / 40;

                    void PrintReward(int xp, int gold) => Console.WriteLine($"Reward: {xp} XP and {gold} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Write the main flow",
                Prompt = "The three steps are written as methods. Write the main flow that uses them: roll the damage from `might` and `weapon`, take the `armour` off, and report it against `\"the bandit\"`. The program should print `Your axe bites the bandit for 14 damage.`",
                StarterCode = """
                    int might = 8;
                    int weapon = 12;
                    int armour = 6;

                    // Use the three methods to work out the damage to the bandit, and report it.

                    int RollDamage(int might, int weapon) => might + weapon;

                    int AfterArmour(int damage, int armour) => Math.Max(1, damage - armour);

                    void Report(string target, int damage) => Console.WriteLine($"Your axe bites {target} for {damage} damage.");
                    """,
                ExpectedOutput = "Your axe bites the bandit for 14 damage.",
                MustContain = ["RollDamage(might, weapon)", "AfterArmour(", "Report(\"the bandit\""],
                MustNotContain = ["14"],
                Hint = "Three lines, in the order of the steps: int damage = RollDamage(might, weapon); then pass damage through AfterArmour, then hand it to Report.",
                Solution = """
                    int might = 8;
                    int weapon = 12;
                    int armour = 6;

                    int damage = RollDamage(might, weapon);
                    damage = AfterArmour(damage, armour);
                    Report("the bandit", damage);

                    int RollDamage(int might, int weapon) => might + weapon;

                    int AfterArmour(int damage, int armour) => Math.Max(1, damage - armour);

                    void Report(string target, int damage) => Console.WriteLine($"Your axe bites {target} for {damage} damage.");
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The vendor's purse",
                Prompt = """
                    A vendor buys loot at a quarter of its value, rounded down, but her purse holds only 50 gold today. Break the problem into `int OfferFor(int value)` and `bool CanBuy(int purse, int offer)`, then sell the items in order: when she can pay, take the gold from her purse; when she can't, keep the item. Finish with what you earned. The program should print:

                    ```
                    Sold Wolf pelt for 4 gold
                    Sold Emberglass ring for 30 gold
                    Sold Iron dagger for 6 gold
                    Kept Moonleaf: she can't pay 25 gold
                    Earned 40 gold. Her purse has 10 left.
                    ```
                    """,
                StarterCode = """
                    (string Name, int Value)[] loot = [("Wolf pelt", 16), ("Emberglass ring", 120), ("Iron dagger", 24), ("Moonleaf", 100)];
                    int purse = 50;

                    // Sell each item if she can pay for it, then print what you earned.

                    // Write OfferFor and CanBuy here.
                    """,
                ExpectedOutput = "Sold Wolf pelt for 4 gold\nSold Emberglass ring for 30 gold\nSold Iron dagger for 6 gold\nKept Moonleaf: she can't pay 25 gold\nEarned 40 gold. Her purse has 10 left.",
                MustContain = ["int OfferFor(int value)", "bool CanBuy(int purse, int offer)"],
                MustNotContain = ["40 gold", "10 left"],
                Hint = "Integer division rounds down, so the offer is value / 4. In the loop, unpack each item, work out the offer, and use CanBuy to choose between selling and keeping. Keep a running total of what you earned.",
                Solution = """
                    (string Name, int Value)[] loot = [("Wolf pelt", 16), ("Emberglass ring", 120), ("Iron dagger", 24), ("Moonleaf", 100)];
                    int purse = 50;
                    int earned = 0;

                    foreach (var (name, value) in loot)
                    {
                        int offer = OfferFor(value);
                        if (CanBuy(purse, offer))
                        {
                            purse -= offer;
                            earned += offer;
                            Console.WriteLine($"Sold {name} for {offer} gold");
                        }
                        else
                        {
                            Console.WriteLine($"Kept {name}: she can't pay {offer} gold");
                        }
                    }
                    Console.WriteLine($"Earned {earned} gold. Her purse has {purse} left.");

                    int OfferFor(int value) => value / 4;

                    bool CanBuy(int purse, int offer) => offer <= purse;
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Untangle the attack",
                Prompt = """
                    This works, but it's one tangled block, and it checks for a 20 in two places. Break it into `bool Hits(int roll, int needed)`, `bool IsCritical(int roll)`, `int DamageFor(int roll, int baseDamage)` (double on a critical) and `int AfterArmour(int damage, int armour)` (never below 1), and make the loop use them. The output stays the same:

                    ```
                    Roll 4: miss
                    Roll 13: hit for 9
                    Roll 20: critical hit for 21
                    Roll 11: hit for 9
                    ```
                    """,
                StarterCode = """
                    int[] rolls = [4, 13, 20, 11];
                    int needed = 10;
                    int baseDamage = 12;
                    int armour = 3;

                    foreach (int roll in rolls)
                    {
                        if (roll >= needed)
                        {
                            int damage = baseDamage;
                            if (roll == 20)
                            {
                                damage = baseDamage * 2;
                            }
                            damage -= armour;
                            if (damage < 1)
                            {
                                damage = 1;
                            }
                            if (roll == 20)
                            {
                                Console.WriteLine($"Roll {roll}: critical hit for {damage}");
                            }
                            else
                            {
                                Console.WriteLine($"Roll {roll}: hit for {damage}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Roll {roll}: miss");
                        }
                    }
                    """,
                ExpectedOutput = "Roll 4: miss\nRoll 13: hit for 9\nRoll 20: critical hit for 21\nRoll 11: hit for 9",
                MustContain = ["bool Hits(int roll, int needed)", "bool IsCritical(int roll)", "int DamageFor(int roll, int baseDamage)", "int AfterArmour(int damage, int armour)"],
                Hint = "Handle the miss first with a guard and continue (lesson 1.8.5). Then the damage is AfterArmour(DamageFor(roll, baseDamage), armour), and IsCritical picks the words. Both places that asked about 20 now ask IsCritical.",
                Solution = """
                    int[] rolls = [4, 13, 20, 11];
                    int needed = 10;
                    int baseDamage = 12;
                    int armour = 3;

                    foreach (int roll in rolls)
                    {
                        if (!Hits(roll, needed))
                        {
                            Console.WriteLine($"Roll {roll}: miss");
                            continue;
                        }
                        int damage = AfterArmour(DamageFor(roll, baseDamage), armour);
                        string kind = IsCritical(roll) ? "critical hit" : "hit";
                        Console.WriteLine($"Roll {roll}: {kind} for {damage}");
                    }

                    bool Hits(int roll, int needed) => roll >= needed;

                    bool IsCritical(int roll) => roll == 20;

                    int DamageFor(int roll, int baseDamage) => IsCritical(roll) ? baseDamage * 2 : baseDamage;

                    int AfterArmour(int damage, int armour) => Math.Max(1, damage - armour);
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Level from XP",
                Prompt = """
                    Emberfall needs 165 XP to leave level 1, and each level after needs 10% more, rounded down: `need * 110 / 100`. Break the problem in two: `int XpToNext(int level)`, the XP needed to leave a level, and `(int Level, int Left) LevelFor(int xp)`, which starts at level 1 and spends XP on levels while there's enough. The program should print:

                    ```
                    0 XP: level 1, 0/165 towards level 2
                    165 XP: level 2, 0/181 towards level 3
                    700 XP: level 4, 155/218 towards level 5
                    1000 XP: level 5, 237/239 towards level 6
                    ```
                    """,
                StarterCode = """
                    int[] totals = [0, 165, 700, 1000];

                    foreach (int total in totals)
                    {
                        var (level, left) = LevelFor(total);
                        Console.WriteLine($"{total} XP: level {level}, {left}/{XpToNext(level)} towards level {level + 1}");
                    }

                    // Write XpToNext and LevelFor here.
                    """,
                ExpectedOutput = "0 XP: level 1, 0/165 towards level 2\n165 XP: level 2, 0/181 towards level 3\n700 XP: level 4, 155/218 towards level 5\n1000 XP: level 5, 237/239 towards level 6",
                MustContain = ["int XpToNext(int level)", "(int Level, int Left) LevelFor(int xp)"],
                MustNotContain = ["181", "199", "218", "239"],
                Hint = "XpToNext starts at 165 and grows it once for every level above 1. LevelFor keeps a level and the XP left: while the XP left covers XpToNext(level), spend it and go up a level. Then return both.",
                Solution = """
                    int[] totals = [0, 165, 700, 1000];

                    foreach (int total in totals)
                    {
                        var (level, left) = LevelFor(total);
                        Console.WriteLine($"{total} XP: level {level}, {left}/{XpToNext(level)} towards level {level + 1}");
                    }

                    int XpToNext(int level)
                    {
                        int need = 165;
                        for (int i = 1; i < level; i++)
                        {
                            need = need * 110 / 100;
                        }
                        return need;
                    }

                    (int Level, int Left) LevelFor(int xp)
                    {
                        int reached = 1;
                        int remaining = xp;
                        while (remaining >= XpToNext(reached))
                        {
                            remaining -= XpToNext(reached);
                            reached++;
                        }
                        return (reached, remaining);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "One fight, broken down",
                Prompt = """
                    Build Emberfall's first fight from small pieces. You have 60 health and hit for 12; the wolf has 45. Every third round the wolf lunges; otherwise it bites. Each round:

                    1. Print the state line, such as `Round 1 | You 60/60 | Wolf 45/45 | The wolf bares its teeth.` Before a lunge, the wolf `crouches, ready to spring.`
                    2. If the wolf is about to lunge, you raise your shield; otherwise you strike for 12.
                    3. If the wolf still stands, it bites for 6, or lunges for 18, halved when your shield is up.

                    Repeat until one of you falls, then say who won. Declare `enum Intent` with `Bite` and `Lunge`, and write `Intent WolfIntent(int round)`, `string Tell(Intent intent)` and `int WolfDamage(Intent intent, bool defending)`. The program should print:

                    ```
                    Round 1 | You 60/60 | Wolf 45/45 | The wolf bares its teeth.
                    You strike for 12.
                    The wolf bites for 6.
                    Round 2 | You 54/60 | Wolf 33/45 | The wolf bares its teeth.
                    You strike for 12.
                    The wolf bites for 6.
                    Round 3 | You 48/60 | Wolf 21/45 | The wolf crouches, ready to spring.
                    You raise your shield.
                    The wolf lunges for 9.
                    Round 4 | You 39/60 | Wolf 21/45 | The wolf bares its teeth.
                    You strike for 12.
                    The wolf bites for 6.
                    Round 5 | You 33/60 | Wolf 9/45 | The wolf bares its teeth.
                    You strike for 12.
                    The wolf falls in 5 rounds.
                    ```
                    """,
                StarterCode = """
                    int maxHero = 60;
                    int maxWolf = 45;
                    int hero = maxHero;
                    int wolf = maxWolf;
                    int heroHit = 12;

                    // Fight round by round until one of you falls, then say who won.

                    // Write WolfIntent, Tell and WolfDamage here, then declare the Intent enum.
                    """,
                ExpectedOutput = "Round 1 | You 60/60 | Wolf 45/45 | The wolf bares its teeth.\nYou strike for 12.\nThe wolf bites for 6.\nRound 2 | You 54/60 | Wolf 33/45 | The wolf bares its teeth.\nYou strike for 12.\nThe wolf bites for 6.\nRound 3 | You 48/60 | Wolf 21/45 | The wolf crouches, ready to spring.\nYou raise your shield.\nThe wolf lunges for 9.\nRound 4 | You 39/60 | Wolf 21/45 | The wolf bares its teeth.\nYou strike for 12.\nThe wolf bites for 6.\nRound 5 | You 33/60 | Wolf 9/45 | The wolf bares its teeth.\nYou strike for 12.\nThe wolf falls in 5 rounds.",
                MustContain = ["enum Intent", "Intent WolfIntent(int round)", "string Tell(Intent intent)", "int WolfDamage(Intent intent, bool defending)"],
                MustNotContain = ["54/60", "33/60", "for 9."],
                Hint = "Write the main flow first: a while loop that runs while both of you are above 0, counting rounds. Every third round is round % 3 == 0. The shield is up exactly when the wolf's intent is Lunge, and WolfDamage halves the lunge with / 2 when defending.",
                Solution = """
                    int maxHero = 60;
                    int maxWolf = 45;
                    int hero = maxHero;
                    int wolf = maxWolf;
                    int heroHit = 12;
                    int round = 0;

                    while (hero > 0 && wolf > 0)
                    {
                        round++;
                        Intent intent = WolfIntent(round);
                        Console.WriteLine($"Round {round} | You {hero}/{maxHero} | Wolf {wolf}/{maxWolf} | The wolf {Tell(intent)}");

                        bool defending = intent == Intent.Lunge;
                        if (defending)
                        {
                            Console.WriteLine("You raise your shield.");
                        }
                        else
                        {
                            wolf -= heroHit;
                            Console.WriteLine($"You strike for {heroHit}.");
                        }

                        if (wolf > 0)
                        {
                            int damage = WolfDamage(intent, defending);
                            hero -= damage;
                            string verb = intent == Intent.Lunge ? "lunges" : "bites";
                            Console.WriteLine($"The wolf {verb} for {damage}.");
                        }
                    }

                    Console.WriteLine(wolf <= 0 ? $"The wolf falls in {round} rounds." : "You fall.");

                    Intent WolfIntent(int round) => round % 3 == 0 ? Intent.Lunge : Intent.Bite;

                    string Tell(Intent intent) => intent switch
                    {
                        Intent.Lunge => "crouches, ready to spring.",
                        _ => "bares its teeth.",
                    };

                    int WolfDamage(Intent intent, bool defending)
                    {
                        int full = intent == Intent.Lunge ? 18 : 6;
                        return defending ? full / 2 : full;
                    }

                    enum Intent
                    {
                        Bite,
                        Lunge,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.1.d1",
                Prompt = "You want the main flow to run before the damage rule is decided. The compiler says **CS0161**: not all code paths return a value. Make `Damage` a stub that returns 5 for now, so the program prints `The bandit takes 5 damage.`",
                BrokenCode = """
                    int taken = Damage(8, 3);
                    Console.WriteLine($"The bandit takes {taken} damage.");

                    int Damage(int might, int armour)
                    {
                        // The real rule comes later.
                    }
                    """,
                ExpectedOutput = "The bandit takes 5 damage.",
                Hint = "A method with a return type must return something on every path, even while it's a placeholder.",
                Solution = """
                    int taken = Damage(8, 3);
                    Console.WriteLine($"The bandit takes {taken} damage.");

                    int Damage(int might, int armour)
                    {
                        // The real rule comes later.
                        return 5;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.1.d2",
                Prompt = "The main flow calls a step that hasn't been written. The compiler says **CS0103**: The name 'XpForKill' does not exist in the current context. Write it: a kill is worth 12 XP for each of the foe's levels. The program should print `Wolf (level 3): 36 XP` and `Bandit (level 5): 60 XP`.",
                BrokenCode = """
                    (string Name, int Level)[] kills = [("Wolf", 3), ("Bandit", 5)];

                    foreach (var (name, level) in kills)
                    {
                        Console.WriteLine($"{name} (level {level}): {XpForKill(level)} XP");
                    }
                    """,
                ExpectedOutput = "Wolf (level 3): 36 XP\nBandit (level 5): 60 XP",
                Hint = "CS0103 is a to-do item: add int XpForKill(int level) at the bottom of the file.",
                Solution = """
                    (string Name, int Level)[] kills = [("Wolf", 3), ("Bandit", 5)];

                    foreach (var (name, level) in kills)
                    {
                        Console.WriteLine($"{name} (level {level}): {XpForKill(level)} XP");
                    }

                    int XpForKill(int level) => level * 12;
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.1.d3",
                Prompt = "A critical hit doubles the damage, and then armour takes its share. This should print `Critical hit for 18`, but the steps run in the wrong order and it prints `Critical hit for 12`.",
                BrokenCode = """
                    int damage = 12;
                    int armour = 6;

                    damage = AfterArmour(damage, armour);
                    damage = Doubled(damage);
                    Console.WriteLine($"Critical hit for {damage}");

                    int Doubled(int value) => value * 2;

                    int AfterArmour(int value, int armour) => Math.Max(1, value - armour);
                    """,
                ExpectedOutput = "Critical hit for 18",
                Hint = "Read the rule again: double first, then armour. Each step is right; the order isn't.",
                Solution = """
                    int damage = 12;
                    int armour = 6;

                    damage = Doubled(damage);
                    damage = AfterArmour(damage, armour);
                    Console.WriteLine($"Critical hit for {damage}");

                    int Doubled(int value) => value * 2;

                    int AfterArmour(int value, int armour) => Math.Max(1, value - armour);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is decomposition?",
                null,
                ["Splitting a problem into smaller problems until each is easy to solve", "Deleting code you don't need", "Making a program run faster", "Turning C# into IL"],
                0,
                "Big problems become a list of small steps, and each step becomes a few lines or a method."),
            new QuizQuestion(
                "What's a stub?",
                null,
                ["A placeholder method that returns a fixed answer until the real rule is written", "A method with no parameters", "A broken method the compiler skips", "The first line of a program"],
                0,
                "Stubs let the whole program run early. You replace them one at a time."),
            new QuizQuestion(
                "What does top-down design start with?",
                null,
                ["The main flow, calling methods you'll write next", "The smallest helper methods", "The variable names", "The error messages"],
                0,
                "The main flow comes first, and each CS0103 tells you a step still to write. Bottom-up starts from the small pieces instead."),
            new QuizQuestion(
                "Which is a sign that a method is doing too much?",
                null,
                ["You need the word \"and\" to say what it does", "It has a return value", "It's called from a loop", "Its name starts with a verb"],
                0,
                "\"Works out the cost and prints the receipt\" is two jobs, so it's two methods."),
            new QuizQuestion(
                "What's a good first step with a new problem?",
                null,
                ["Say in one sentence what goes in and what comes out", "Start typing code at the top of the file", "Choose all the variable names", "Write the error messages"],
                0,
                "The sentence tells you the inputs, the output and the goal. The steps come from there."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.1.c1", "What is decomposition?", "Breaking a problem into smaller problems, and those into smaller ones, until each step is a few lines you know how to write."),
            new RecapCard("1.15.1.c2", "What is a stub, and why write one?", "A placeholder method that returns a fixed answer. With stubs, the whole program runs early, and you replace them one at a time."),
            new RecapCard("1.15.1.c3", "What does top-down design mean?", "Write the main flow first, calling methods that don't exist yet, then write each method. Each CS0103 is a step still to do."),
            new RecapCard("1.15.1.c4", "How do you know a step is small enough?", "You can say what it does without \"and\", and write it in a few lines without deep nesting."),
        ],
    };

    private static LessonContent Pseudocode() => new()
    {
        LessonId = "1.15.2",
        Concept = """
            **Pseudocode** is a program written in plain English before it's written in C#. It has the shape of code, with steps in order and indented loops and decisions, but none of the grammar: no semicolons, no types and no compiler.

            ```
            set total to 0
            for each item in the bag
                if the item is rare or better
                    add its value to total
            print total
            ```

            Think of a battle plan scratched in the dirt with a stick before the fight. It's rough and quick, and it catches the bad ideas while they're still cheap to change. Nobody argues about spelling in a plan in the dirt.

            **Why bother?** Writing code makes you think about two things at once: *what* should happen, and *how* to say it in C#. Pseudocode separates them. You get the steps right first, then translate, and mistakes in your thinking show up before syntax errors bury them.

            **How to write it:**

            - One action per line, starting with a verb: set, read, add, print, return.
            - Indent the steps that belong inside a loop or a decision.
            - Name the things you keep track of: "the total", "the best so far", "rounds".
            - Stop adding detail when each line would become one or two lines of C#.

            There's no official pseudocode. Write it however reads clearly, and be consistent.

            **Translating.** Most lines map straight onto something you know:

            - "for each item in the bag" is `foreach`.
            - "repeat until the wolf falls" is `while`, with the condition flipped: `while (wolfHealth > 0)`.
            - "if ... otherwise if ... otherwise" is `if`, `else if` and `else`.
            - "the best so far" is a variable updated in a loop (lesson 1.8.9).
            - "stop when you find it" is `break` or `return`.

            Words for comparisons need the most care:

            - "at least 5" is `>= 5`, and "more than 5" is `> 5`.
            - "at most 5" is `<= 5`, and "fewer than 5" is `< 5`.
            - "from 5 to 10", including both, is `>= 5 && <= 10`.

            **Keep it as comments.** Write the pseudocode as `//` comments, then put the code under each line. Afterwards, keep the comments that name a step or explain why, and delete the ones that only repeat the code.

            **Check it before you code it.** Walk through the plan with a tiny example: two items, a wolf with 10 health. If the plan is wrong, it's wrong in English too. The next lesson turns that walk-through into a skill: tracing.

            **Common mistakes:**

            - Too vague: "handle the fight" isn't a step yet. Split it.
            - Too detailed: C# with the semicolons missing. You've skipped the thinking.
            - "More than" turned into `>=`. The plan was right; the translation wasn't.
            - "Repeat until" translated as `while (wolfHealth <= 0)`, which never runs.
            - Forgotten edges: an empty bag, a tie, a value exactly on the boundary.
            """,
        UnderTheHood = """
            **The compiler never sees it.** Comments are trivia to the compiler (lesson 1.2.1), so pseudocode left in comments costs nothing at run time and isn't even in the compiled program. Left *out* of comments, it's another story: the compiler tries to read English as C# and reports a pile of syntax errors.

            **Patterns, not words.** Behind most pseudocode lines is one of a few patterns you already know: the counter, the running total, the search for the best, the loop that stops at a condition. Spotting the pattern is what makes translating fast. "Find the cheapest potion that heals at least 30" is a search with a filter: a best-so-far variable, a loop, and an `if` with two conditions.

            **"Until" flips the condition.** C# has no `until`. `while` keeps going *while* its condition is true, so "repeat until full" becomes `while (!full)`, or better, `while (health < maxHealth)`. Flipping a condition flips each comparison and swaps `&&` with `||` (De Morgan's laws, lesson 1.4.7): "until the wolf falls or you flee" becomes `while (wolfHealth > 0 && !fled)`.

            **Check first, or act first?** "Repeat until" usually means check first, which is `while`. If the plan says "do this, then check", that's `do`-`while` (lesson 1.8.2), which always runs at least once.

            **How algorithms are shared.** Textbooks and articles describe algorithms in pseudocode because it works for every language. When you look up how to do something, such as a sort or a path through a maze, you'll often find pseudocode to translate.
            """,
        Examples =
        [
            new WorkedExample(
                "From pseudocode to C#",
                """
                (string Name, Rarity Rarity, int Value)[] bag =
                [
                    ("Wolf pelt", Rarity.Common, 4),
                    ("Emberglass ring", Rarity.Rare, 120),
                    ("Moonleaf", Rarity.Uncommon, 25),
                    ("Stormglass vial", Rarity.Epic, 300),
                ];

                // set the total to 0
                int total = 0;

                // for each item in the bag
                foreach (var item in bag)
                {
                    // if the item is rare or better, add its value to the total
                    if (item.Rarity >= Rarity.Rare)
                    {
                        total += item.Value;
                    }
                }

                // print the total
                Console.WriteLine($"Rare or better is worth {total} gold");

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                    Legendary,
                }
                """,
                """
                Each line of the plan became a comment, with its code underneath.

                - "set the total to 0" is a declaration.
                - "for each item in the bag" is a `foreach`.
                - "rare or better" is `>= Rarity.Rare`, because enums compare in order (lesson 1.14.1).
                - The ring and the vial count: `Rare or better is worth 420 gold`.

                Now the code works, comments like "set the total to 0" only repeat it. In real code you'd keep the one that names the rule and delete the rest.
                """),
            new WorkedExample(
                "Repeat until",
                """
                // set hours to 0
                // repeat until health is full
                //     heal 15, but not past the maximum
                //     add 1 to hours
                // print how long it took
                int health = 22;
                int maxHealth = 90;
                int hours = 0;

                while (health < maxHealth)
                {
                    health = Math.Min(maxHealth, health + 15);
                    hours++;
                }
                Console.WriteLine($"Rested {hours} hours: {health}/{maxHealth}");
                """,
                """
                "Until health is full" became "while health is below the maximum": the same condition, flipped.

                - Health goes 37, 52, 67, 82, and then 97 is capped to 90 by `Math.Min`.
                - That's five rests: `Rested 5 hours: 90/90`.

                Translate it as `while (health == maxHealth)` by mistake and the loop never runs, because 22 isn't 90.
                """),
            new WorkedExample(
                "Words into operators",
                """
                int level = 10;
                int gold = 50;
                int questLevel = 12;
                int freeSlots = 0;

                // "at least level 10"
                Console.WriteLine($"At least level 10: {level >= 10}");
                // "more than 50 gold"
                Console.WriteLine($"More than 50 gold: {gold > 50}");
                // "the quest is at most 2 levels above you"
                Console.WriteLine($"At most 2 levels above: {questLevel - level <= 2}");
                // "fewer than 1 free slot", so the bag is full
                Console.WriteLine($"Bag full: {freeSlots < 1}");
                """,
                """
                Each English phrase has exactly one operator.

                - "At least" includes the number: 10 is at least 10, so `True`.
                - "More than" doesn't: 50 isn't more than 50, so `False`.
                - "At most" includes it: 2 levels above is fine, so `True`.
                - "Fewer than 1" means 0: `True`.

                The boundary values are where translations go wrong, so they're worth testing on purpose.
                """),
            new WorkedExample(
                "Otherwise if",
                """
                // for each time
                //     if the dungeon took at most 45 minutes, the chest is gold
                //     otherwise, if it took at most 90 minutes, the chest is silver
                //     otherwise, the chest is bronze
                int[] times = [38, 45, 72, 120];

                foreach (int minutes in times)
                {
                    string chest;
                    if (minutes <= 45)
                    {
                        chest = "gold";
                    }
                    else if (minutes <= 90)
                    {
                        chest = "silver";
                    }
                    else
                    {
                        chest = "bronze";
                    }
                    Console.WriteLine($"{minutes} minutes: {chest} chest");
                }
                """,
                """
                Emberfall's dungeons take 45 to 90 minutes, so this plan rewards a quick run.

                - `38 minutes: gold chest`, and `45 minutes: gold chest` too, because "at most" includes 45.
                - `72 minutes: silver chest`: the first test fails, the second passes.
                - `120 minutes: bronze chest`.

                The order matters. Test "at most 90" first, and a 38-minute run would get silver.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // repeat until health is at least 50: heal 20
                int health = 15;
                while (health < 50)
                {
                    health += 20;
                }
                Console.WriteLine(health);
                """,
                "What does this print?",
                ["55", "50", "35", "75"],
                0,
                "15 becomes 35, which is still below 50, then 55. The loop only checks between heals, so it can pass 50."),
            new PredictQuestion(
                """
                int gold = 10;
                // if the hero has more than 10 gold, buy a potion
                if (gold >= 10)
                {
                    Console.WriteLine("Buy");
                }
                else
                {
                    Console.WriteLine("Wait");
                }
                """,
                "What does this print, and does it follow the plan?",
                ["Buy, which breaks the plan: 10 isn't more than 10", "Wait, which follows the plan", "Buy, which follows the plan", "Wait, which breaks the plan"],
                0,
                "\"More than 10\" is > 10. The code used >=, so exactly 10 gold buys a potion it shouldn't."),
            new PredictQuestion(
                """
                // repeat until the wolf falls: hit it for 10
                int wolf = 30;
                int rounds = 0;
                while (wolf <= 0)
                {
                    wolf -= 10;
                    rounds++;
                }
                Console.WriteLine(rounds);
                """,
                "What does this print?",
                ["0", "3", "4", "It never stops"],
                0,
                "The condition wasn't flipped. The wolf starts above 0, so wolf <= 0 is false and the loop never runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the wolves",
                Prompt = "Translate the plan in the comments into C#, line by line, so the program prints `Wolves: 3`.",
                StarterCode = """
                    string[] foes = ["Wolf", "Bandit", "Wolf", "Ghoul", "Wolf"];

                    // set count to 0
                    // for each foe in foes
                    //     if the foe is a wolf, add 1 to count
                    // print "Wolves: " and the count
                    """,
                ExpectedOutput = "Wolves: 3",
                MustContain = ["foreach"],
                MustNotContain = ["Wolves: 3"],
                Hint = "Put each line's code under its comment: an int, a foreach, an if comparing with \"Wolf\", and a WriteLine after the loop.",
                Solution = """
                    string[] foes = ["Wolf", "Bandit", "Wolf", "Ghoul", "Wolf"];

                    // set count to 0
                    int count = 0;
                    // for each foe in foes
                    foreach (string foe in foes)
                    {
                        // if the foe is a wolf, add 1 to count
                        if (foe == "Wolf")
                        {
                            count++;
                        }
                    }
                    // print "Wolves: " and the count
                    Console.WriteLine($"Wolves: {count}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Until the wolf falls",
                Prompt = "Translate the plan in the comments into C#. \"Repeat until\" needs its condition flipped. The program should print `Defeated in 5 rounds`.",
                StarterCode = """
                    int wolfHealth = 40;
                    int hit = 9;

                    // set rounds to 0
                    // repeat until the wolf's health is 0 or less
                    //     take hit from the wolf's health
                    //     add 1 to rounds
                    // print "Defeated in N rounds"
                    """,
                ExpectedOutput = "Defeated in 5 rounds",
                MustContain = ["while ("],
                MustNotContain = ["5 rounds"],
                Hint = "\"Until the health is 0 or less\" is \"while the health is above 0\": while (wolfHealth > 0).",
                Solution = """
                    int wolfHealth = 40;
                    int hit = 9;

                    // set rounds to 0
                    int rounds = 0;
                    // repeat until the wolf's health is 0 or less
                    while (wolfHealth > 0)
                    {
                        // take hit from the wolf's health
                        wolfHealth -= hit;
                        // add 1 to rounds
                        rounds++;
                    }
                    // print "Defeated in N rounds"
                    Console.WriteLine($"Defeated in {rounds} rounds");
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Who can take the quest?",
                Prompt = """
                    Replace the stub with the rule in the comments, translating each phrase into the right operator. The program should print:

                    ```
                    Ayla: yes
                    Bram: no
                    Cora: no
                    Dain: yes
                    Esk: no
                    ```
                    """,
                StarterCode = """
                    (string Name, int Level, int ActiveQuests)[] heroes = [("Ayla", 5, 2), ("Bram", 11, 0), ("Cora", 7, 3), ("Dain", 10, 0), ("Esk", 4, 1)];

                    foreach (var (name, level, active) in heroes)
                    {
                        string answer = CanTake(level, active) ? "yes" : "no";
                        Console.WriteLine($"{name}: {answer}");
                    }

                    // the hero can take the quest when
                    //     their level is from 5 to 10, including both
                    //     and they have fewer than 3 active quests
                    bool CanTake(int level, int activeQuests) => false;
                    """,
                ExpectedOutput = "Ayla: yes\nBram: no\nCora: no\nDain: yes\nEsk: no",
                MustContain = ["bool CanTake(int level, int activeQuests)"],
                MustNotContain = ["=> false", "name =="],
                Hint = "\"From 5 to 10, including both\" needs >= and <=. \"Fewer than 3\" is < 3. Join all three tests with &&.",
                Solution = """
                    (string Name, int Level, int ActiveQuests)[] heroes = [("Ayla", 5, 2), ("Bram", 11, 0), ("Cora", 7, 3), ("Dain", 10, 0), ("Esk", 4, 1)];

                    foreach (var (name, level, active) in heroes)
                    {
                        string answer = CanTake(level, active) ? "yes" : "no";
                        Console.WriteLine($"{name}: {answer}");
                    }

                    // the hero can take the quest when
                    //     their level is from 5 to 10, including both
                    //     and they have fewer than 3 active quests
                    bool CanTake(int level, int activeQuests) => level >= 5 && level <= 10 && activeQuests < 3;
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e4",
                Tier = ExerciseTier.Core,
                Title = "How dangerous?",
                Prompt = """
                    Translate the plan in the comments, with `else if` for each "otherwise, if". Watch the boundaries. The program should print:

                    ```
                    Level 13: deadly
                    Level 12: a fair fight
                    Level 8: a fair fight
                    Level 7: easy
                    Level 5: easy
                    Level 4: trivial
                    ```
                    """,
                StarterCode = """
                    int heroLevel = 10;
                    int[] foeLevels = [13, 12, 8, 7, 5, 4];

                    // for each foe level
                    //     set the gap to the foe's level minus yours
                    //     if the gap is more than 2, the foe is "deadly"
                    //     otherwise, if the gap is at least -2, the foe is "a fair fight"
                    //     otherwise, if the gap is at least -5, the foe is "easy"
                    //     otherwise, the foe is "trivial"
                    //     print the level and the label
                    """,
                ExpectedOutput = "Level 13: deadly\nLevel 12: a fair fight\nLevel 8: a fair fight\nLevel 7: easy\nLevel 5: easy\nLevel 4: trivial",
                MustContain = ["else if"],
                MustNotContain = ["Level 13:", "Level 4:"],
                Hint = "\"More than 2\" is > 2, and \"at least -2\" is >= -2. Declare string label; before the if, assign it in every branch, and print it after.",
                Solution = """
                    int heroLevel = 10;
                    int[] foeLevels = [13, 12, 8, 7, 5, 4];

                    foreach (int foeLevel in foeLevels)
                    {
                        int gap = foeLevel - heroLevel;
                        string label;
                        if (gap > 2)
                        {
                            label = "deadly";
                        }
                        else if (gap >= -2)
                        {
                            label = "a fair fight";
                        }
                        else if (gap >= -5)
                        {
                            label = "easy";
                        }
                        else
                        {
                            label = "trivial";
                        }
                        Console.WriteLine($"Level {foeLevel}: {label}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The cheapest strong potion",
                Prompt = """
                    Replace the body of `Cheapest` with the plan in its comments: a best-so-far search with a filter. The program should print:

                    ```
                    At least 10: Minor draught for 3 gold
                    At least 30: Troll's broth for 7 gold
                    At least 100: nothing is strong enough
                    ```
                    """,
                StarterCode = """
                    (string Name, int Heals, int Price)[] shop = [("Minor draught", 15, 3), ("Healing draught", 30, 8), ("Troll's broth", 45, 7), ("Elixir", 90, 25)];
                    int[] needs = [10, 30, 100];

                    foreach (int needed in needs)
                    {
                        Console.WriteLine($"At least {needed}: {Cheapest(shop, needed)}");
                    }

                    // set the best price to the largest int, and the best name to nothing
                    // for each potion in the shop
                    //     if it heals at least what's needed and costs less than the best price
                    //         remember its name and price as the best
                    // if nothing was found, return "nothing is strong enough"
                    // otherwise, return "NAME for PRICE gold"
                    string Cheapest((string Name, int Heals, int Price)[] shop, int needed)
                    {
                        return "";
                    }
                    """,
                ExpectedOutput = "At least 10: Minor draught for 3 gold\nAt least 30: Troll's broth for 7 gold\nAt least 100: nothing is strong enough",
                MustContain = ["string Cheapest((string Name, int Heals, int Price)[] shop, int needed)", "int.MaxValue"],
                MustNotContain = ["for 7 gold", "for 3 gold"],
                Hint = "Start with int bestPrice = int.MaxValue; and string bestName = \"\";. If bestPrice is still int.MaxValue after the loop, nothing qualified.",
                Solution = """
                    (string Name, int Heals, int Price)[] shop = [("Minor draught", 15, 3), ("Healing draught", 30, 8), ("Troll's broth", 45, 7), ("Elixir", 90, 25)];
                    int[] needs = [10, 30, 100];

                    foreach (int needed in needs)
                    {
                        Console.WriteLine($"At least {needed}: {Cheapest(shop, needed)}");
                    }

                    string Cheapest((string Name, int Heals, int Price)[] shop, int needed)
                    {
                        string bestName = "";
                        int bestPrice = int.MaxValue;
                        foreach (var (name, heals, price) in shop)
                        {
                            if (heals >= needed && price < bestPrice)
                            {
                                bestName = name;
                                bestPrice = price;
                            }
                        }

                        if (bestPrice == int.MaxValue)
                        {
                            return "nothing is strong enough";
                        }
                        return $"{bestName} for {bestPrice} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Guild prices",
                Prompt = """
                    Replace the stub with the plan in the comments. Take percentages off with whole numbers, rounding down: 20% off is `total * 80 / 100`. The program should print:

                    ```
                    Friendly
                    Arrows x40: 36 gold
                    Healing draught x15: 103 gold
                    Lantern x2: 16 gold
                    Honoured
                    Arrows x40: 32 gold
                    Healing draught x15: 96 gold
                    Lantern x2: 14 gold
                    ```
                    """,
                StarterCode = """
                    (string Item, int Price, int Count)[] orders = [("Arrows", 1, 40), ("Healing draught", 8, 15), ("Lantern", 9, 2)];
                    Standing[] standings = [Standing.Friendly, Standing.Honoured];

                    foreach (Standing standing in standings)
                    {
                        Console.WriteLine(standing);
                        foreach (var (item, price, count) in orders)
                        {
                            Console.WriteLine($"{item} x{count}: {OrderPrice(price, count, standing)} gold");
                        }
                    }

                    // set the total to the price times the count
                    // if the hero is Honoured, take 20% off
                    // otherwise, if the hero is Friendly, take 10% off
                    // if the total is more than 100, take 5 more off
                    // return the total
                    int OrderPrice(int price, int count, Standing standing) => price * count;

                    enum Standing
                    {
                        Neutral,
                        Friendly,
                        Honoured,
                    }
                    """,
                ExpectedOutput = "Friendly\nArrows x40: 36 gold\nHealing draught x15: 103 gold\nLantern x2: 16 gold\nHonoured\nArrows x40: 32 gold\nHealing draught x15: 96 gold\nLantern x2: 14 gold",
                MustContain = ["int OrderPrice(int price, int count, Standing standing)", "else if"],
                MustNotContain = ["103", "96"],
                Hint = "OrderPrice needs a body in braces now. The last if is separate from the first two: it runs whatever the standing, after the discount.",
                Solution = """
                    (string Item, int Price, int Count)[] orders = [("Arrows", 1, 40), ("Healing draught", 8, 15), ("Lantern", 9, 2)];
                    Standing[] standings = [Standing.Friendly, Standing.Honoured];

                    foreach (Standing standing in standings)
                    {
                        Console.WriteLine(standing);
                        foreach (var (item, price, count) in orders)
                        {
                            Console.WriteLine($"{item} x{count}: {OrderPrice(price, count, standing)} gold");
                        }
                    }

                    int OrderPrice(int price, int count, Standing standing)
                    {
                        int total = price * count;
                        if (standing == Standing.Honoured)
                        {
                            total = total * 80 / 100;
                        }
                        else if (standing == Standing.Friendly)
                        {
                            total = total * 90 / 100;
                        }

                        if (total > 100)
                        {
                            total -= 5;
                        }
                        return total;
                    }

                    enum Standing
                    {
                        Neutral,
                        Friendly,
                        Honoured,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Your own plan",
                Prompt = "This time, write the plan yourself, as comments, before any code. A hit is a roll of 10 or more. Find the longest run of hits in a row, and print `Longest streak: 3 hits`. You'll need two counts: the current streak and the longest so far.",
                StarterCode = """
                    int[] rolls = [12, 15, 3, 11, 14, 18, 2, 19];

                    // Write your plan here as comments, then the code under each line.
                    """,
                ExpectedOutput = "Longest streak: 3 hits",
                MustNotContain = ["Longest streak: 3"],
                Hint = "On a hit, the current streak grows by 1, and the longest is the bigger of itself and the current streak. On a miss, the current streak goes back to 0.",
                Solution = """
                    int[] rolls = [12, 15, 3, 11, 14, 18, 2, 19];

                    // set the current streak and the longest streak to 0
                    int current = 0;
                    int longest = 0;
                    // for each roll
                    foreach (int roll in rolls)
                    {
                        // if it's a hit, add 1 to the current streak, and keep the longest so far
                        if (roll >= 10)
                        {
                            current++;
                            longest = Math.Max(longest, current);
                        }
                        else
                        {
                            // otherwise the streak is broken: start again from 0
                            current = 0;
                        }
                    }
                    // print the longest streak
                    Console.WriteLine($"Longest streak: {longest} hits");
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The pity timer",
                Prompt = """
                    Emberfall promises that bad luck runs out: after a long enough dry spell with no rare drop, the next drop is upgraded to Rare. The real rule waits 90 kills; this test waits 3. Translate the plan in the comments, including `(Rarity Drop, bool Upgraded) ApplyPity(Rarity roll, int streak, int limit)`, which returns the drop and whether it was upgraded. The program should print:

                    ```
                    Kill 1: Common
                    Kill 2: Uncommon
                    Kill 3: Common
                    Kill 4: Rare (upgraded)
                    Kill 5: Rare
                    Kill 6: Common
                    Kill 7: Common
                    Kill 8: Common
                    Kill 9: Rare (upgraded)
                    Kill 10: Epic
                    Rare or better: 4 of 10
                    ```
                    """,
                StarterCode = """
                    Rarity[] rolled = [Rarity.Common, Rarity.Uncommon, Rarity.Common, Rarity.Common, Rarity.Rare, Rarity.Common, Rarity.Common, Rarity.Common, Rarity.Common, Rarity.Epic];
                    int pityLimit = 3;

                    // set the dry streak and the good drops to 0
                    // for each kill, numbered from 1
                    //     apply the pity rule to the rolled drop
                    //     if the drop is Rare or better
                    //         set the dry streak to 0, and add 1 to the good drops
                    //     otherwise
                    //         add 1 to the dry streak
                    //     print "Kill N: DROP", adding " (upgraded)" if the pity rule upgraded it
                    // print "Rare or better: GOOD of KILLS"

                    // the pity rule: if the dry streak has reached the limit and the drop is worse than Rare,
                    // the drop becomes Rare and is marked as upgraded; otherwise it stays as it was

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Kill 1: Common\nKill 2: Uncommon\nKill 3: Common\nKill 4: Rare (upgraded)\nKill 5: Rare\nKill 6: Common\nKill 7: Common\nKill 8: Common\nKill 9: Rare (upgraded)\nKill 10: Epic\nRare or better: 4 of 10",
                MustContain = ["(Rarity Drop, bool Upgraded) ApplyPity(Rarity roll, int streak, int limit)"],
                MustNotContain = ["4 of 10", "Kill 4"],
                Hint = "\"Has reached\" is >=, and \"worse than Rare\" is < Rarity.Rare. In the loop, var (drop, upgraded) = ApplyPity(rolled[i], dryStreak, pityLimit); then update the streak from drop, not from the roll.",
                Solution = """
                    Rarity[] rolled = [Rarity.Common, Rarity.Uncommon, Rarity.Common, Rarity.Common, Rarity.Rare, Rarity.Common, Rarity.Common, Rarity.Common, Rarity.Common, Rarity.Epic];
                    int pityLimit = 3;

                    int dryStreak = 0;
                    int good = 0;
                    for (int i = 0; i < rolled.Length; i++)
                    {
                        var (drop, upgraded) = ApplyPity(rolled[i], dryStreak, pityLimit);
                        if (drop >= Rarity.Rare)
                        {
                            dryStreak = 0;
                            good++;
                        }
                        else
                        {
                            dryStreak++;
                        }
                        string note = upgraded ? " (upgraded)" : "";
                        Console.WriteLine($"Kill {i + 1}: {drop}{note}");
                    }
                    Console.WriteLine($"Rare or better: {good} of {rolled.Length}");

                    // the pity rule: if the dry streak has reached the limit and the drop is worse than Rare,
                    // the drop becomes Rare and is marked as upgraded; otherwise it stays as it was
                    (Rarity Drop, bool Upgraded) ApplyPity(Rarity roll, int streak, int limit)
                    {
                        if (streak >= limit && roll < Rarity.Rare)
                        {
                            return (Rarity.Rare, true);
                        }
                        return (roll, false);
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.2.d1",
                Prompt = "The plan says: if the hero has more than 10 gold, buy a potion; otherwise, say there isn't enough. With exactly 10 gold, this should print `Not enough gold for a potion.`, but it buys one.",
                BrokenCode = """
                    int gold = 10;

                    // if the hero has more than 10 gold, buy a potion
                    if (gold >= 10)
                    {
                        Console.WriteLine("Bought a potion.");
                    }
                    else
                    {
                        Console.WriteLine("Not enough gold for a potion.");
                    }
                    """,
                ExpectedOutput = "Not enough gold for a potion.",
                Hint = "Is 10 more than 10? Which operator says \"more than\" and leaves the number itself out?",
                Solution = """
                    int gold = 10;

                    // if the hero has more than 10 gold, buy a potion
                    if (gold > 10)
                    {
                        Console.WriteLine("Bought a potion.");
                    }
                    else
                    {
                        Console.WriteLine("Not enough gold for a potion.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.2.d2",
                Prompt = "The plan says: repeat until the wolf falls, hitting it for 12 each round. This should print `Defeated in 4 rounds`, but it prints `Defeated in 0 rounds`.",
                BrokenCode = """
                    int wolfHealth = 45;
                    int rounds = 0;

                    // repeat until the wolf's health is 0 or less
                    while (wolfHealth <= 0)
                    {
                        wolfHealth -= 12;
                        rounds++;
                    }
                    Console.WriteLine($"Defeated in {rounds} rounds");
                    """,
                ExpectedOutput = "Defeated in 4 rounds",
                Hint = "while runs as long as its condition is true. \"Until it's 0 or less\" means \"while it's above 0\".",
                Solution = """
                    int wolfHealth = 45;
                    int rounds = 0;

                    // repeat until the wolf's health is 0 or less
                    while (wolfHealth > 0)
                    {
                        wolfHealth -= 12;
                        rounds++;
                    }
                    Console.WriteLine($"Defeated in {rounds} rounds");
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.2.d3",
                Prompt = "The plan prints the total once, after the loop. This should print only `Total healing: 45`, but it prints a line for every potion.",
                BrokenCode = """
                    int[] potions = [15, 20, 10];

                    // set the total to 0
                    // for each potion, add its healing to the total
                    // print the total
                    int total = 0;
                    foreach (int healing in potions)
                    {
                        total += healing;
                        Console.WriteLine($"Total healing: {total}");
                    }
                    """,
                ExpectedOutput = "Total healing: 45",
                Hint = "In the plan, \"print the total\" isn't indented under the \"for each\". Where does that put it in the code?",
                Solution = """
                    int[] potions = [15, 20, 10];

                    // set the total to 0
                    // for each potion, add its healing to the total
                    // print the total
                    int total = 0;
                    foreach (int healing in potions)
                    {
                        total += healing;
                    }
                    Console.WriteLine($"Total healing: {total}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is pseudocode?",
                null,
                ["The steps of a program in plain English, shaped like code, written before the C#", "C# with the errors left in", "A language the compiler understands", "Comments that explain every line of finished code"],
                0,
                "It's a plan for people. The compiler never reads it, and there's no official grammar."),
            new QuizQuestion(
                "How do you write \"at least 5\" in C#?",
                null,
                [">= 5", "> 5", "<= 5", "== 5"],
                0,
                "\"At least 5\" includes 5 itself, so it needs the =."),
            new QuizQuestion(
                "How do you translate \"repeat until the wolf's health is 0 or less\"?",
                null,
                ["while (wolfHealth > 0)", "while (wolfHealth <= 0)", "while (wolfHealth == 0)", "until (wolfHealth <= 0)"],
                0,
                "C# has no until. while keeps going while its condition is true, so flip the condition."),
            new QuizQuestion(
                "How detailed should pseudocode be?",
                null,
                ["Each line should become one or two lines of C#", "One line for the whole program", "As detailed as C#, with types and semicolons", "Only the hard parts need writing down"],
                0,
                "Vaguer than that, and the steps still hide decisions. More detailed, and it's just C# without the checking."),
            new QuizQuestion(
                "How do you write \"from 5 to 10, including both\"?",
                null,
                ["level >= 5 && level <= 10", "level > 5 && level < 10", "level >= 5 || level <= 10", "5 <= level <= 10"],
                0,
                "Both ends are included, so both comparisons have =. C# can't chain comparisons like 5 <= level <= 10, and || would let every level through."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.2.c1", "What is pseudocode for?", "Planning the steps in plain English before writing C#, so you get the logic right before worrying about the grammar."),
            new RecapCard("1.15.2.c2", "How do you translate \"repeat until X\"?", "Flip the condition: while (!X), or the opposite comparison, such as while (wolfHealth > 0) for \"until the wolf falls\"."),
            new RecapCard("1.15.2.c3", "Which operators match \"at least\", \"more than\", \"at most\" and \"fewer than\"?", ">=, >, <= and <. \"At least\" and \"at most\" include the number itself."),
            new RecapCard("1.15.2.c4", "What happens to pseudocode comments once the code works?", "Keep the ones that name a step or explain why. Delete the ones that only repeat what the code says."),
        ],
    };

    private static LessonContent TracingCodeByHand() => new()
    {
        LessonId = "1.15.3",
        Concept = """
            **Tracing** means running code in your head, or on paper, one line at a time, writing down every variable's value as it changes. You play the computer. You've done it in every Predict step of this course; this lesson turns it into a method you can rely on.

            Think of a referee reviewing a replay frame by frame. At full speed, the foul is a blur. Slowed down, with a pencil mark at each frame, it's clear who touched the ball last.

            **The trace table.** Draw a column for each variable, and one for the output. Every time a variable changes, write its new value in a new row:

            ```
            int total = 0;
            for (int i = 1; i <= 3; i++)
            {
                total += i;
            }
            ```

            ```
            i    total   note
            -    0
            1    1
            2    3
            3    6
            4    6       4 <= 3 is false: the loop ends
            ```

            **The rules:**

            1. Start at the top, with each variable's first value.
            2. Do exactly what the line says, not what you think it should do. That's where bugs hide.
            3. For a loop, check the condition before every pass, including the last check that ends it.
            4. For a method call, trace into the method with the argument values, then come back with its return value: the call stack of lesson 1.10.3.
            5. Write output exactly, character for character.

            **Where people slip:**

            - Integer division: `7 / 2` is 3 (lesson 1.4.2).
            - `i++` gives the old value and `++i` the new one (lesson 1.4.5).
            - Strings never change: `name.ToUpper();` on its own does nothing (lesson 1.12.1).
            - Arrays are shared but tuples are copied (lessons 1.11.9 and 1.14.4).
            - `&&` and `||` skip their right side when the left decides (lesson 1.4.7).

            **Let the computer trace.** A temporary `Console.WriteLine($"i={i} total={total}");` inside a loop prints a row of the trace table on every pass. Where the printed trace and your hand trace first disagree is the line you misunderstood. Delete the trace lines afterwards. Lessons 1.15.5 and 1.15.6 show breakpoints, which do the same without editing your code.

            **Small inputs.** Trace with the smallest input that still goes through every path: two items, not two hundred. Then trace the edges: zero, one, and the exact boundary.

            **Common errors:**

            - No compiler error points at a tracing mistake. The code compiles and does something you didn't expect, which is exactly why the skill matters.
            - Trace lines left in the finished program, so the output no longer matches what was asked.
            """,
        UnderTheHood = """
            **The computer keeps the same table.** Each method call gets a frame on the call stack, with a slot for every local variable (lesson 1.10.3). A statement reads some slots and writes others. Your trace table is that frame on paper, one row per change.

            **Left to right, always.** C# evaluates the operands of an expression from left to right, and then applies the operators in precedence order. So `int b = a++ + a;` with `a` at 5 reads 5 for `a++`, bumps `a` to 6, then reads 6: `b` is 11. Some languages, such as C, leave that order up to the compiler. C# doesn't, so a careful trace always matches the real run.

            **When a for loop does what.** A `for` loop runs its condition before every pass, and its update (`i++`) after every pass, before the next check. That's why `i` ends one past the last value used: 4 in the table above.

            **What a debugger does.** Sharpen's debugger (lesson 1.15.5) runs a copy of your program with a hidden check before every statement. When it stops, it hands over every variable that has a value at that point, which is exactly one row of your trace table, filled in for you.

            **Why tracing beats reading.** When you read code, your brain fills in what it expects, the same way you can read a sentence with a word missing. Tracing makes you look at what's actually written, one piece at a time, which is the only way the computer ever reads it.
            """,
        Examples =
        [
            new WorkedExample(
                "A trace table",
                """
                int total = 0;
                for (int i = 1; i <= 4; i++)
                {
                    total += i * 2;
                }
                Console.WriteLine(total);
                """,
                """
                Here's the trace, one row per pass:

                ```
                i    total   note
                -    0
                1    2       total + 1 * 2
                2    6       total + 2 * 2
                3    12      total + 3 * 2
                4    20      total + 4 * 2
                5    20      5 <= 4 is false: the loop ends
                ```

                The last row has no output and no change to `total`, but it explains why the loop stopped. The program prints `20`.

                Change the condition to `i < 4` and trace it again before you run it. The table loses a row, and the answer is 12.
                """),
            new WorkedExample(
                "Printing the trace",
                """
                int gold = 100;
                int[] prices = [30, 45, 40];

                foreach (int price in prices)
                {
                    if (price <= gold)
                    {
                        gold -= price;
                    }
                    Console.WriteLine($"price={price} gold={gold}");
                }
                """,
                """
                The `WriteLine` inside the loop prints one row of the trace table on each pass.

                - `price=30 gold=70`: affordable, so it's paid.
                - `price=45 gold=25`: still affordable.
                - `price=40 gold=25`: 40 is more than 25, so nothing is bought and gold stays put.

                In a real program, a line like this is temporary: once you've seen what you needed, delete it.
                """),
            new WorkedExample(
                "Tracing into a method",
                """
                int health = 50;
                health = Heal(health, 30);
                health = Heal(health, 30);
                Console.WriteLine(health);

                int Heal(int current, int amount)
                {
                    int result = current + amount;
                    if (result > 90)
                    {
                        result = 90;
                    }
                    return result;
                }
                """,
                """
                Each call gets its own little table, then hands back one value.

                - First call: `current` is 50 and `amount` is 30, so `result` is 80. It isn't over 90, so `Heal` returns 80, and `health` becomes 80.
                - Second call: `current` is 80, so `result` is 110. That's over 90, so it becomes 90, and `health` becomes 90.
                - It prints `90`.

                The method's variables start fresh on every call. Nothing from the first call's `result` is left over.
                """),
            new WorkedExample(
                "Where tracing pays off",
                """
                int[] hits = [7, 8, 8];
                int total = 0;
                foreach (int hit in hits)
                {
                    total += hit;
                }
                double average = total / hits.Length;
                Console.WriteLine(average);
                """,
                """
                At a glance, the average of 7, 8 and 8 is about 7.67. A trace tells a different story:

                - `total` goes 7, 15, 23.
                - `total / hits.Length` is 23 / 3. Both are ints, so it's integer division: 7.
                - Only then is 7 stored in the double, so it prints `7`.

                The trace points at the exact line. Cast first, `(double)total / hits.Length`, and the fraction survives.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int x = 3;
                int y = x;
                x = x + 4;
                y = y * 2;
                Console.WriteLine($"{x} {y}");
                """,
                "Trace it. What does this print?",
                ["7 6", "7 14", "3 6", "7 7"],
                0,
                "y copies x's value, 3, at that moment. Changing x afterwards doesn't touch y, so x is 7 and y is 6."),
            new PredictQuestion(
                """
                int count = 0;
                for (int i = 10; i > 0; i -= 3)
                {
                    count++;
                }
                Console.WriteLine(count);
                """,
                "Trace it. What does this print?",
                ["4", "3", "10", "5"],
                0,
                "i takes the values 10, 7, 4 and 1, so the body runs four times. Then i is -2, and -2 > 0 is false."),
            new PredictQuestion(
                """
                int a = 5;
                int b = a++ + a;
                Console.WriteLine($"{a} {b}");
                """,
                "Trace it. What does this print?",
                ["6 11", "6 10", "5 10", "6 12"],
                0,
                "Operands run left to right: a++ gives 5 and makes a 6, then a gives 6. So b is 11, and a ends as 6."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Trace and answer",
                Prompt = """
                    Trace this by hand, without running it, and print the value of `gold` after the loop.

                    ```
                    int gold = 10;
                    for (int day = 1; day <= 4; day++)
                    {
                        gold += day * 3;
                    }
                    ```
                    """,
                StarterCode = "// Trace the code by hand, then print the final value of gold.\n",
                ExpectedOutput = "40",
                MustNotContain = ["for (", "+="],
                Hint = "Make a table with day and gold. Each day adds 3, 6, 9 and then 12.",
                Solution = "Console.WriteLine(40);",
            },
            new Exercise
            {
                Id = "1.15.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Print the trace",
                Prompt = """
                    Add one line inside the loop so it prints a row of the trace on every pass, in the form `hit=14 health=76`. The program should print:

                    ```
                    hit=14 health=76
                    hit=9 health=67
                    hit=22 health=45
                    Final: 45
                    ```
                    """,
                StarterCode = """
                    int health = 90;
                    int[] hits = [14, 9, 22];

                    foreach (int hit in hits)
                    {
                        health -= hit;
                    }
                    Console.WriteLine($"Final: {health}");
                    """,
                ExpectedOutput = "hit=14 health=76\nhit=9 health=67\nhit=22 health=45\nFinal: 45",
                MustContain = ["$\"hit={hit} health={health}\""],
                MustNotContain = ["76", "67"],
                Hint = "The row should show health after the hit, so the new line goes after health -= hit;.",
                Solution = """
                    int health = 90;
                    int[] hits = [14, 9, 22];

                    foreach (int hit in hits)
                    {
                        health -= hit;
                        Console.WriteLine($"hit={hit} health={health}");
                    }
                    Console.WriteLine($"Final: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Inside out",
                Prompt = """
                    Trace the calls by hand, innermost first, and print the final value of `x`.

                    ```
                    int x = 4;
                    x = Double(AddThree(x));
                    x = AddThree(Double(x));

                    int Double(int n) => n * 2;
                    int AddThree(int n) => n + 3;
                    ```
                    """,
                StarterCode = "// Trace the calls by hand, then print the final value of x.\n",
                ExpectedOutput = "31",
                MustNotContain = ["Double(", "AddThree("],
                Hint = "Arguments are worked out before the call that receives them. AddThree(4) runs first and gives 7.",
                Solution = "Console.WriteLine(31);",
            },
            new Exercise
            {
                Id = "1.15.3.e4",
                Tier = ExerciseTier.Core,
                Title = "What does it print?",
                Prompt = """
                    Trace this by hand and print exactly what it prints, with one `Console.WriteLine` per line.

                    ```
                    for (int round = 1; round <= 5; round++)
                    {
                        if (round % 2 == 0)
                        {
                            Console.WriteLine($"{round}: defend");
                        }
                        else if (round == 5)
                        {
                            Console.WriteLine($"{round}: finish");
                        }
                        else
                        {
                            Console.WriteLine($"{round}: attack");
                        }
                    }
                    ```
                    """,
                StarterCode = "// Trace the loop by hand, then print its five lines.\n",
                ExpectedOutput = "1: attack\n2: defend\n3: attack\n4: defend\n5: finish",
                MustNotContain = ["for (", "while", "%"],
                Hint = "Even rounds defend. Of the odd rounds, only 5 matches the second test; the rest fall through to the else.",
                Solution = """
                    Console.WriteLine("1: attack");
                    Console.WriteLine("2: defend");
                    Console.WriteLine("3: attack");
                    Console.WriteLine("4: defend");
                    Console.WriteLine("5: finish");
                    """,
            },
            new Exercise
            {
                Id = "1.15.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Nested loops",
                Prompt = """
                    Trace by hand and print the final value of `count`. Write a row for each pass of the inner loop: notice where `col` starts.

                    ```
                    int count = 0;
                    for (int row = 1; row <= 3; row++)
                    {
                        for (int col = row; col <= 3; col++)
                        {
                            count += row * col;
                        }
                    }
                    ```
                    """,
                StarterCode = "// Trace the nested loops by hand, then print the final value of count.\n",
                ExpectedOutput = "25",
                MustNotContain = ["for (", "while"],
                Hint = "Row 1 visits columns 1, 2 and 3. Row 2 starts at column 2, and row 3 at column 3. That's six rows in your table.",
                Solution = "Console.WriteLine(25);",
            },
            new Exercise
            {
                Id = "1.15.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Trace the swaps",
                Prompt = """
                    Trace the swaps by hand and print the final order as one line, with the names separated by `, `.

                    ```
                    string[] order = ["Ayla", "Bram", "Cora", "Dain"];
                    for (int i = 0; i < order.Length - 1; i += 2)
                    {
                        (order[i], order[i + 1]) = (order[i + 1], order[i]);
                    }
                    (order[0], order[3]) = (order[3], order[0]);
                    ```
                    """,
                StarterCode = "// Trace the swaps by hand, then print the final order.\n",
                ExpectedOutput = "Cora, Ayla, Dain, Bram",
                MustNotContain = ["for (", ") = ("],
                Hint = "i is 0 and then 2: i += 2 skips a place. After the loop, the first and last swap once more.",
                Solution = "Console.WriteLine(\"Cora, Ayla, Dain, Bram\");",
            },
            new Exercise
            {
                Id = "1.15.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Where did the fraction go?",
                Prompt = "The average hit should be `9.75`, but this prints `Average hit: 9.00`. Trace it, or add a trace line, to find where the fraction disappears, then fix it with a cast so the program prints `Average hit: 9.75`.",
                StarterCode = """
                    int[] hits = [12, 9, 10, 8];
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
                MustNotContain = ["9.75"],
                Hint = "total is 39 and hits.Length is 4. What's 39 / 4 when both are ints? Cast one of them to double before dividing.",
                Solution = """
                    int[] hits = [12, 9, 10, 8];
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
                Id = "1.15.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Trace the recursion",
                Prompt = """
                    Make the program print its own trace of a recursive method. Give `Steps` a second parameter, `int depth`, and pass `depth + 1` in each recursive call. At the start of each call, print `Steps(N)`, indented by two spaces for each level of depth. Just before returning, print `Steps(N) = RESULT` with the same indent. Start it with `Steps(5, 0);`. The program should print:

                    ```
                    Steps(5)
                      Steps(16)
                        Steps(8)
                          Steps(4)
                            Steps(2)
                              Steps(1)
                              Steps(1) = 0
                            Steps(2) = 1
                          Steps(4) = 2
                        Steps(8) = 3
                      Steps(16) = 4
                    Steps(5) = 5
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Steps(5));

                    int Steps(int n)
                    {
                        if (n <= 1)
                        {
                            return 0;
                        }
                        if (n % 2 == 0)
                        {
                            return 1 + Steps(n / 2);
                        }
                        return 1 + Steps(n * 3 + 1);
                    }
                    """,
                ExpectedOutput = "Steps(5)\n  Steps(16)\n    Steps(8)\n      Steps(4)\n        Steps(2)\n          Steps(1)\n          Steps(1) = 0\n        Steps(2) = 1\n      Steps(4) = 2\n    Steps(8) = 3\n  Steps(16) = 4\nSteps(5) = 5",
                MustContain = ["int depth", "depth + 1"],
                MustNotContain = ["\"Steps(16", "= 4\""],
                Hint = "Make the indent once at the top of the method with \"\".PadLeft(depth * 2) (lesson 1.12.5). To print after the recursive call but before returning, store the answer in a variable first: int result; then an if / else if / else that sets it.",
                Solution = """
                    Steps(5, 0);

                    int Steps(int n, int depth)
                    {
                        string indent = "".PadLeft(depth * 2);
                        Console.WriteLine($"{indent}Steps({n})");

                        int result;
                        if (n <= 1)
                        {
                            result = 0;
                        }
                        else if (n % 2 == 0)
                        {
                            result = 1 + Steps(n / 2, depth + 1);
                        }
                        else
                        {
                            result = 1 + Steps(n * 3 + 1, depth + 1);
                        }

                        Console.WriteLine($"{indent}Steps({n}) = {result}");
                        return result;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.3.d1",
                Prompt = "Should print `Round 1` to `Round 5`, but stops at `Round 4`. Trace the loop's condition on each pass to see why.",
                BrokenCode = """
                    for (int round = 1; round < 5; round++)
                    {
                        Console.WriteLine($"Round {round}");
                    }
                    """,
                ExpectedOutput = "Round 1\nRound 2\nRound 3\nRound 4\nRound 5",
                Hint = "When round is 5, is round < 5 true? The loop needs to include 5.",
                Solution = """
                    for (int round = 1; round <= 5; round++)
                    {
                        Console.WriteLine($"Round {round}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.3.d2",
                Prompt = "Should print the boss's title in capitals, `THE EMBER KING`, but prints it unchanged. Trace what `title` holds after line 2.",
                BrokenCode = """
                    string title = "the ember king";
                    title.ToUpper();
                    Console.WriteLine(title);
                    """,
                ExpectedOutput = "THE EMBER KING",
                Hint = "Strings never change. ToUpper hands back a new string, and this line throws it away.",
                Solution = """
                    string title = "the ember king";
                    title = title.ToUpper();
                    Console.WriteLine(title);
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.3.d3",
                Prompt = "Should print a running total, `12`, `21` and `36`, but prints each hit on its own. A trace table shows `total` going back to 0 on every pass.",
                BrokenCode = """
                    int[] hits = [12, 9, 15];

                    foreach (int hit in hits)
                    {
                        int total = 0;
                        total += hit;
                        Console.WriteLine(total);
                    }
                    """,
                ExpectedOutput = "12\n21\n36",
                Hint = "A variable declared inside the loop is made new on every pass. Where should the total start, so it starts only once?",
                Solution = """
                    int[] hits = [12, 9, 15];

                    int total = 0;
                    foreach (int hit in hits)
                    {
                        total += hit;
                        Console.WriteLine(total);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a trace table?",
                null,
                ["A column for each variable and a row for each change, filled in as you run code by hand", "A list of the program's errors", "The program's output", "A table the compiler builds from your code"],
                0,
                "It's the paper version of what the computer keeps in memory as your code runs."),
            new QuizQuestion(
                "When is a for loop's condition checked?",
                null,
                ["Before every pass, including the last check that ends the loop", "Only before the first pass", "After the body, before the update", "Only when the body changes the variable"],
                0,
                "The condition runs before each pass, and the update after each pass. The final failed check is what ends the loop."),
            new QuizQuestion(
                "With `int a = 5;`, what is `b` after `int b = a++ + a;`?",
                null,
                ["11", "10", "12", "It depends on the compiler"],
                0,
                "C# always evaluates left to right: a++ gives 5 and makes a 6, then a gives 6."),
            new QuizQuestion(
                "Your trace and the real output disagree. What does that tell you?",
                null,
                ["The first row where they differ is where your idea of the code is wrong", "The compiler has a bug", "That code can't be traced", "The output is wrong and should be ignored"],
                0,
                "The computer did exactly what the code says. The first difference points at the line you misread."),
            new QuizQuestion(
                "What's the quickest way to make the computer print a trace?",
                null,
                ["A temporary Console.WriteLine of the variables inside the loop", "More comments", "Renaming the variables", "Running the program twice"],
                0,
                "Each pass prints one row of the table. Delete the line once you've found the problem."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.3.c1", "What is tracing?", "Running code by hand, one line at a time, writing down each variable's value as it changes, so you see what the code really does."),
            new RecapCard("1.15.3.c2", "How do you trace a method call?", "Trace into the method with the argument values, work out its return value, then come back and carry on with that value."),
            new RecapCard("1.15.3.c3", "How do you make a program print its own trace?", "Add a temporary line such as Console.WriteLine($\"i={i} total={total}\"); inside the loop, and delete it when you're done."),
            new RecapCard("1.15.3.c4", "In what order does C# evaluate an expression's operands?", "Always left to right, then the operators apply by precedence. So int b = a++ + a; with a at 5 gives 11."),
        ],
    };

    private static LessonContent RubberDuckDebugging() => new()
    {
        LessonId = "1.15.4",
        Concept = """
            Sometimes a program compiles, runs, and does the wrong thing, and staring at it doesn't help. **Rubber-duck debugging** is the cure: explain the program, one line at a time, out loud, to a listener who knows nothing about it. A rubber duck on your desk will do. The name comes from a story in the book The Pragmatic Programmer, about a programmer who kept a duck for exactly this job.

            **Why it works.** When you read your own code silently, you read what you meant to write and skim the rest. Explaining forces you to say what each line really does, slowly enough for a listener who can't fill in the gaps. The bug often turns up mid-sentence: "then it adds the bonus... no, it doesn't."

            It's like reading a letter aloud before you send it. Silently, you see the words you intended. Aloud, you hear the missing "not".

            **The method:**

            1. **Say what should happen, and what happens instead.** Exactly: "It should print 150 XP. It prints 120." "It's broken" gives the duck nothing to work with.
            2. **Start at the top**, even when you're sure the bug is further down.
            3. **For every line, say what it does, with the real values:** "gold starts at 46. The loop runs while gold minus 12 is more than 10..."
            4. **Don't skip the easy lines.** The line you're sure about is the one you've stopped reading, which is where bugs hide.
            5. **Stop at the first mismatch.** When what you say and what the code says differ, you've found it. If you can't explain a line at all, that's a finding too: trace it (lesson 1.15.3) until you can.

            **No duck?** Write the explanation as comments, or type it as a question to a friend. Programmers very often solve the problem while typing the question, and never send it.

            **The compiler's own duck.** Some mistakes are so common that the compiler warns about them. Warnings don't stop a program running, so they're easy to miss. Read them in the Problems tab:

            - **CS0642**: Possible mistaken empty statement. A `;` straight after `if (...)` ends the `if`, so the block below always runs.
            - **CS1717**: Assignment made to same variable, as in `gold = gold;`.
            - **CS0665**: Assignment in conditional expression is always constant. `if (isBoss = true)` sets `isBoss` instead of testing it.
            - **CS0162**: Unreachable code detected. A line after a `return` or `break` that can never run.
            - **CS0219**: a variable is assigned but its value is never used. Often it's a value you meant to add in.
            """,
        UnderTheHood = """
            **Why explaining finds bugs.** Learning researchers call it the **self-explanation effect**: people who explain something to themselves, step by step, understand it better than people who only read it. Debugging works the same way. Reading, your brain predicts what comes next and skims whatever matches. Explaining, you have to produce each step yourself, and a step you can't produce is a gap in your understanding, which is exactly where bugs live.

            **Why the listener should know nothing.** An expert nods along and fills in the gaps for you. A duck can't, so you have to say everything. That's also why explaining something to a beginner is a good test of whether you really understand it.

            **How the compiler spots those mistakes.** After checking that your code is legal C#, the compiler runs **flow analysis**: it works out which statements can be reached, and which variables are written and read. That's how it knows a line after `return` can never run (CS0162), and that a variable was given a constant and never read (CS0219). Other warnings are simple checks on the shape of the code: an empty statement straight after an `if` (CS0642), or the same variable on both sides of `=` (CS1717).

            **Warnings in real projects.** Professional teams often turn on a project setting called **TreatWarningsAsErrors**, so a warning stops the build just like an error. A warning you've read and decided is harmless can be switched off in the code, but hiding warnings you haven't understood is how bugs survive.

            **What no tool can do.** No warning covers a rule that only exists in your head, like "over 10" when the code says `>= 10`. The compiler can't know what you meant. Only an explanation that compares the plan with the code can catch that.
            """,
        Examples =
        [
            new WorkedExample(
                "A conversation with the duck",
                """
                int[] hits = [14, 9, 22, 10, 17];
                int bigHits = 0;

                foreach (int hit in hits)
                {
                    if (hit >= 10)
                    {
                        bigHits++;
                    }
                }
                Console.WriteLine($"Hits over 10: {bigHits}");
                """,
                """
                It should count the hits over 10, which is 3 (14, 22 and 17). It prints `Hits over 10: 4`. Here's the explanation, line by line:

                - "hits holds 14, 9, 22, 10 and 17. bigHits starts at 0."
                - "For each hit, if the hit is 10 or more... wait. I said over 10. 10 isn't over 10."

                The bug turned up in the middle of a sentence, because `>=` said aloud ("10 or more") sounds different from the plan ("over 10").

                Change `>=` to `>` and run it again: `Hits over 10: 3`.
                """),
            new WorkedExample(
                "Say the values, not just the names",
                """
                int health = 45;
                int maxHealth = 90;
                int percent = health / maxHealth * 100;
                Console.WriteLine($"Health: {percent}%");
                """,
                """
                It should print `Health: 50%`. It prints `Health: 0%`.

                - "health is 45, maxHealth is 90."
                - "percent is health divided by maxHealth... 45 divided by 90. Both are ints, so that's integer division, which is 0. Then 0 times 100 is 0."

                "Health divided by max health, times a hundred" sounds right. "45 divided by 90 is 0" doesn't. Saying the real numbers is what found it.

                Multiply first: `health * 100 / maxHealth` is 4500 / 90, which is 50.
                """),
            new WorkedExample(
                "Let the compiler be the first duck",
                """
                int gold = 8;
                if (gold >= 10);
                {
                    Console.WriteLine("You buy the map.");
                }
                Console.WriteLine($"Gold: {gold}");
                """,
                """
                The hero has 8 gold, so they shouldn't buy anything, but it prints `You buy the map.` and then `Gold: 8`.

                - "gold is 8."
                - "If gold is at least 10... semicolon." The `;` is an empty statement, so the `if` controls nothing at all.
                - The block below is just a plain block (lesson 1.2.2), and it always runs.

                The compiler noticed before you did: the Problems tab shows the warning CS0642, possible mistaken empty statement. Delete the `;` after the `if` and only `Gold: 8` prints.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int lives = 3;
                if (lives == 0);
                {
                    Console.WriteLine("Game over");
                }
                Console.WriteLine($"Lives: {lives}");
                """,
                "What does this print?",
                ["Game over, then Lives: 3", "Only Lives: 3", "Nothing, because CS0642 stops it compiling", "Only Game over"],
                0,
                "The ; ends the if, so it controls an empty statement. CS0642 is only a warning, so the program runs, and the block below always runs."),
            new PredictQuestion(
                """
                int[] scores = [5, 3, 9];
                int best = scores[0];
                for (int i = 1; i < scores.Length; i++)
                {
                    if (scores[i] > best)
                    {
                        best = scores[1];
                    }
                }
                Console.WriteLine(best);
                """,
                "Explain each line to yourself as you go. What does this print?",
                ["3", "9", "5", "1"],
                0,
                "When i is 1, 3 isn't more than 5. When i is 2, 9 is, so best becomes... scores[1], which is 3. Saying \"best becomes scores one\" aloud gives it away: it should be scores[i]."),
            new PredictQuestion(
                """
                Console.WriteLine(HasPotion(["rope", "potion"]));

                bool HasPotion(string[] bag)
                {
                    foreach (string item in bag)
                    {
                        if (item == "potion")
                        {
                            return true;
                        }
                        return false;
                    }
                    return false;
                }
                """,
                "What does this print?",
                ["False", "True", "Nothing: it's an error", "True, then False"],
                0,
                "Explain the loop: \"look at the first item. If it's a potion, say yes. Otherwise, say no straight away.\" It gives up after the rope and never looks at the potion."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The missing bonus",
                Prompt = "The quest gives 120 XP plus a 30 XP bonus, so this should print `Quest complete: 150 XP`. It prints 120. Explain each line to the duck, and fix the line that doesn't do what you say. (The compiler's warning CS0219 is a clue.)",
                StarterCode = """
                    int baseXp = 120;
                    int bonusXp = 30;
                    int totalXp = baseXp;
                    Console.WriteLine($"Quest complete: {totalXp} XP");
                    """,
                ExpectedOutput = "Quest complete: 150 XP",
                MustNotContain = ["150"],
                Hint = "Say line 3 aloud: \"the total is the base XP\". Is that the whole story? bonusXp is given a value that nothing ever reads.",
                Solution = """
                    int baseXp = 120;
                    int bonusXp = 30;
                    int totalXp = baseXp + bonusXp;
                    Console.WriteLine($"Quest complete: {totalXp} XP");
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Copy and paste",
                Prompt = "Each potion heals 15. Ayla drinks her 2 potions and Bram drinks his 1, so this should print `Ayla: 110` and `Bram: 80`. Bram's line is wrong. Explain the two healing lines to the duck, with the real numbers, and fix it.",
                StarterCode = """
                    int aylaHealth = 80;
                    int bramHealth = 65;
                    int aylaPotions = 2;
                    int bramPotions = 1;

                    aylaHealth += aylaPotions * 15;
                    bramHealth += aylaPotions * 15;

                    Console.WriteLine($"Ayla: {aylaHealth}");
                    Console.WriteLine($"Bram: {bramHealth}");
                    """,
                ExpectedOutput = "Ayla: 110\nBram: 80",
                MustNotContain = ["Bram: 80"],
                Hint = "\"Bram's health goes up by... Ayla's potions times 15.\" The second line was copied from the first, and one name didn't get changed.",
                Solution = """
                    int aylaHealth = 80;
                    int bramHealth = 65;
                    int aylaPotions = 2;
                    int bramPotions = 1;

                    aylaHealth += aylaPotions * 15;
                    bramHealth += bramPotions * 15;

                    Console.WriteLine($"Ayla: {aylaHealth}");
                    Console.WriteLine($"Bram: {bramHealth}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e3",
                Tier = ExerciseTier.Core,
                Title = "What does it hand back?",
                Prompt = "`Heal` adds the healing but never goes above the maximum, so this should print `70` and then `90`. It prints the health it started with. Explain `Heal` to the duck, line by line, all the way to the end.",
                StarterCode = """
                    Console.WriteLine(Heal(40, 30, 90));
                    Console.WriteLine(Heal(75, 30, 90));

                    int Heal(int health, int amount, int maxHealth)
                    {
                        int healed = health + amount;
                        if (healed > maxHealth)
                        {
                            healed = maxHealth;
                        }
                        return health;
                    }
                    """,
                ExpectedOutput = "70\n90",
                Hint = "Every line before the last one is right. Say the last line aloud: which value does it hand back?",
                Solution = """
                    Console.WriteLine(Heal(40, 30, 90));
                    Console.WriteLine(Heal(75, 30, 90));

                    int Heal(int health, int amount, int maxHealth)
                    {
                        int healed = health + amount;
                        if (healed > maxHealth)
                        {
                            healed = maxHealth;
                        }
                        return healed;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Adding up the loot",
                Prompt = "The four chests hold 12, 30, 7 and 51 gold, so this should print `Total: 100`. It prints `Total: 51`. Explain the loop to the duck, one pass at a time, saying the value of `total` after each.",
                StarterCode = """
                    int[] chests = [12, 30, 7, 51];
                    int total = 0;
                    foreach (int gold in chests)
                    {
                        total = gold;
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
                ExpectedOutput = "Total: 100",
                MustNotContain = ["100"],
                Hint = "\"After the first chest, total is 12. After the second, total is... 30.\" Should the second chest replace the first, or add to it?",
                Solution = """
                    int[] chests = [12, 30, 7, 51];
                    int total = 0;
                    foreach (int gold in chests)
                    {
                        total += gold;
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Every hero against every foe",
                Prompt = """
                    The arena pairs every hero with every foe. It should print:

                    ```
                    Ayla vs Wolf
                    Ayla vs Boar
                    Ayla vs Bat
                    Bram vs Wolf
                    Bram vs Boar
                    Bram vs Bat
                    ```

                    Explain the inner loop to the duck, saying which counter picks the foe.
                    """,
                StarterCode = """
                    string[] heroes = ["Ayla", "Bram"];
                    string[] foes = ["Wolf", "Boar", "Bat"];

                    for (int i = 0; i < heroes.Length; i++)
                    {
                        for (int j = 0; j < foes.Length; j++)
                        {
                            Console.WriteLine($"{heroes[i]} vs {foes[i]}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla vs Wolf\nAyla vs Boar\nAyla vs Bat\nBram vs Wolf\nBram vs Boar\nBram vs Bat",
                Hint = "\"For each foe j, print hero i against foe... i.\" Which counter changes on every pass of the inner loop?",
                Solution = """
                    string[] heroes = ["Ayla", "Bram"];
                    string[] foes = ["Wolf", "Boar", "Bat"];

                    for (int i = 0; i < heroes.Length; i++)
                    {
                        for (int j = 0; j < foes.Length; j++)
                        {
                            Console.WriteLine($"{heroes[i]} vs {foes[j]}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Who hits whom?",
                Prompt = "Damage is the attack minus the armour, but at least 1. The hero's 18 attack against the wolf's 4 armour should do 14, and the wolf's 9 attack against the hero's 6 armour should do 3. It prints 1 both times. Say each call aloud, matching every argument to its parameter, and fix the calls (not the method).",
                StarterCode = """
                    int heroAttack = 18;
                    int heroArmour = 6;
                    int wolfAttack = 9;
                    int wolfArmour = 4;

                    Console.WriteLine($"You hit the wolf for {Damage(wolfArmour, heroAttack)}.");
                    Console.WriteLine($"The wolf bites you for {Damage(heroArmour, wolfAttack)}.");

                    int Damage(int attack, int armour) => Math.Max(1, attack - armour);
                    """,
                ExpectedOutput = "You hit the wolf for 14.\nThe wolf bites you for 3.",
                MustContain = ["int Damage(int attack, int armour) => Math.Max(1, attack - armour);"],
                MustNotContain = ["for 14", "for 3."],
                Hint = "\"Damage with attack wolfArmour and armour heroAttack.\" Arguments are matched to parameters by position. Named arguments (lesson 1.9.7), like Damage(attack: heroAttack, armour: wolfArmour), make the order impossible to get wrong.",
                Solution = """
                    int heroAttack = 18;
                    int heroArmour = 6;
                    int wolfAttack = 9;
                    int wolfArmour = 4;

                    Console.WriteLine($"You hit the wolf for {Damage(heroAttack, wolfArmour)}.");
                    Console.WriteLine($"The wolf bites you for {Damage(wolfAttack, heroArmour)}.");

                    int Damage(int attack, int armour) => Math.Max(1, attack - armour);
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Roll call",
                Prompt = """
                    The party list should be numbered from 1, with every member in it:

                    ```
                    1. Ayla
                    2. Bram
                    3. Cora
                    ```

                    Explain the loop to the duck, saying which name is printed first, and fix it so each name gets the right number.
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cora"];
                    for (int i = 1; i < party.Length; i++)
                    {
                        Console.WriteLine($"{i}. {party[i]}");
                    }
                    """,
                ExpectedOutput = "1. Ayla\n2. Bram\n3. Cora",
                MustContain = ["party[i]"],
                Hint = "\"i starts at 1, so the first name printed is party[1]... that's Bram.\" Start the loop where the array starts, and print a number one more than the index.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cora"];
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {party[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The potion seller",
                Prompt = """
                    The hero buys potions at 12 gold each, one at a time, as long as they'll still have at least 10 gold left for the inn. Starting with 46 gold, it should print:

                    ```
                    Potion 1: 34 gold left
                    Potion 2: 22 gold left
                    Potion 3: 10 gold left
                    Bought 3 potions.
                    ```

                    There are three separate mistakes, and fixing one reveals the next. Explain every line to the duck, with the values, after each fix.
                    """,
                StarterCode = """
                    int gold = 46;
                    int price = 12;
                    int potions = 0;

                    // Buy potions one at a time, while the hero will still have at least 10 gold left for the inn.
                    while (gold - price > 10)
                    {
                        potions = 1;
                        gold -= potions * price;
                        Console.WriteLine($"Potion {potions}: {gold} gold left");
                    }
                    Console.WriteLine($"Bought {potions} potions.");
                    """,
                ExpectedOutput = "Potion 1: 34 gold left\nPotion 2: 22 gold left\nPotion 3: 10 gold left\nBought 3 potions.",
                MustNotContain = ["Bought 3", "34 gold"],
                Hint = "Check the condition against the comment: does \"at least 10\" include 10? Then say what potions becomes on each pass. Once it counts properly, say what gold -= potions * price takes away on the second pass.",
                Solution = """
                    int gold = 46;
                    int price = 12;
                    int potions = 0;

                    // Buy potions one at a time, while the hero will still have at least 10 gold left for the inn.
                    while (gold - price >= 10)
                    {
                        potions++;
                        gold -= price;
                        Console.WriteLine($"Potion {potions}: {gold} gold left");
                    }
                    Console.WriteLine($"Bought {potions} potions.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.4.d1",
                Prompt = "This isn't a boss fight, so it should print `The usual battle theme plays.`, but it plays the boss music. The compiler warns **CS0665**: Assignment in conditional expression is always constant; did you mean to use == instead of = ? Say the condition aloud.",
                BrokenCode = """
                    bool isBoss = false;
                    if (isBoss = true)
                    {
                        Console.WriteLine("Boss music plays.");
                    }
                    else
                    {
                        Console.WriteLine("The usual battle theme plays.");
                    }
                    """,
                ExpectedOutput = "The usual battle theme plays.",
                Hint = "\"If isBoss becomes true...\" A single = sets the variable. A bool is already true or false, so you can test it on its own.",
                Solution = """
                    bool isBoss = false;
                    if (isBoss)
                    {
                        Console.WriteLine("Boss music plays.");
                    }
                    else
                    {
                        Console.WriteLine("The usual battle theme plays.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.4.d2",
                Prompt = "Each kill is worth 5 gold, and finishing the quest adds 10, so 3 kills should give `25`. It prints `15`, and the compiler warns **CS0162**: Unreachable code detected. Explain `Reward` to the duck in the order it actually runs.",
                BrokenCode = """
                    Console.WriteLine(Reward(3));

                    int Reward(int kills)
                    {
                        int gold = kills * 5;
                        return gold;
                        gold += 10; // the bonus for finishing the quest
                    }
                    """,
                ExpectedOutput = "25",
                Hint = "\"Work out the gold, hand it back... and then add the bonus.\" Once a method has returned, nothing after the return runs.",
                Solution = """
                    Console.WriteLine(Reward(3));

                    int Reward(int kills)
                    {
                        int gold = kills * 5;
                        gold += 10; // the bonus for finishing the quest
                        return gold;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.4.d3",
                Prompt = "The quest pays 25 gold, so this should print `Gold after the quest: 65`. It prints 40, and the compiler warns **CS1717**: Assignment made to same variable; did you mean to assign something else?",
                BrokenCode = """
                    int gold = 40;
                    int reward = 25;
                    gold = gold;
                    Console.WriteLine($"Gold after the quest: {gold}");
                    """,
                ExpectedOutput = "Gold after the quest: 65",
                Hint = "\"gold becomes gold.\" Where was the reward meant to go?",
                Solution = """
                    int gold = 40;
                    int reward = 25;
                    gold += reward;
                    Console.WriteLine($"Gold after the quest: {gold}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is rubber-duck debugging?",
                null,
                ["Explaining your code line by line, out loud, to a listener who knows nothing about it", "Deleting code until the bug goes away", "Asking a more experienced programmer to fix it", "Running the program again and again until it works"],
                0,
                "The listener can be a duck, a friend or a comment. What matters is that you say what every line really does."),
            new QuizQuestion(
                "What should you say before you start explaining the lines?",
                null,
                ["What should happen, and exactly what happens instead", "Which line you think is wrong", "How long you've been stuck", "Nothing: just start reading"],
                0,
                "\"It should print 150, it prints 120\" gives every later sentence something to be checked against."),
            new QuizQuestion(
                "Which lines can you safely skip while explaining?",
                null,
                ["None of them", "The ones you're sure about", "Short lines", "Lines you wrote yourself"],
                0,
                "The line you're sure about is the one you've stopped reading, and that's where bugs hide."),
            new QuizQuestion(
                "Why does explaining find bugs that reading misses?",
                null,
                ["You have to say what each line really does, instead of skimming over what you meant", "Speaking makes the computer run the code differently", "It gives the compiler more time to check", "Ducks are good at C#"],
                0,
                "Silent reading fills gaps with what you expect. Explaining makes you produce every step, so a wrong step stands out."),
            new QuizQuestion(
                "What does warning CS0642 point at?",
                "if (gold >= 10);\n{\n    Console.WriteLine(\"You buy the map.\");\n}",
                ["The ; after the if, which makes an empty statement, so the block always runs", "A missing semicolon", "A variable that's never used", "Code that can never run"],
                0,
                "The if controls the empty statement ;. The block below it is just a block, and it runs every time."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.4.c1", "What is rubber-duck debugging?", "Explaining your program line by line, out loud, to a listener who knows nothing about it. The bug shows up where what you say and what the code says differ."),
            new RecapCard("1.15.4.c2", "What do you state before explaining?", "What should happen and exactly what happens instead, such as \"It should print 150 XP. It prints 120.\""),
            new RecapCard("1.15.4.c3", "What does it mean when you can't explain a line?", "You don't fully understand it yet. Trace it until you can: that's often where the bug is."),
            new RecapCard("1.15.4.c4", "Which warnings catch bugs a duck would?", "CS0642 (; after if), CS1717 (x = x), CS0665 (= inside a condition), CS0162 (code that can't run) and CS0219 (a value that's never used)."),
        ],
    };

    private static LessonContent Breakpoints() => new()
    {
        LessonId = "1.15.5",
        Concept = """
            Tracing by hand (lesson 1.15.3) works, but it's slow, and you can trace something the computer never does. A **debugger** pauses the real program while it runs and shows you every variable. You tell it where to pause with a **breakpoint**: a mark on a line that means "stop just before this line runs".

            Think of a film you can pause, except you choose the moment in advance: "pause right before the wolf bites". When it pauses, everything is on screen exactly as it is.

            **Setting a breakpoint in Sharpen:**

            - On a phone, tap the line's number. A red dot appears beside it; tap again to remove it. The Actions menu (tap the file's name at the top) also has Breakpoint on this line, and Clear all breakpoints.
            - On Windows, click the line number, or press F9 on the line.

            Then tap Run as usual. When a project has any breakpoints, Run runs it under the debugger.

            **When it stops**, the Debug panel shows where (`Stopped at Program.cs, line 6`), the line that's about to run, the buttons to go on, and the **variables list**: every variable that has a value at that point, with its value. Text is shown in quotes, and an array by its first few items, such as `[14, 9, 22]`. You'll also see `args`, which every top-level program has (lesson 1.2.4); in Sharpen it's always empty, `[]`.

            **Continue** runs on until a breakpoint is reached again, or to the end if none is. The other buttons go one line at a time, which is the next lesson.

            **The rules:**

            1. **It stops before the line runs.** A breakpoint on `health -= hit;` shows `health` before the hit.
            2. **Only lines where a statement starts can stop.** Blank lines, comments, lines holding only `{`, `}` or `else`, and a method's first line never stop. Nor does a method written with `=>`, which has no statement inside.
            3. **A breakpoint inside a loop stops on every pass.** One on the loop's own first line, the `for`, `foreach` or `while`, stops once, as the loop is about to start.
            4. **Breakpoints work in your projects**, such as the Scratchpad on the Home screen, not in lesson exercises. To debug an exercise, copy its code into the Scratchpad.
            5. **They last while Sharpen is open**, and move with their lines when you add or delete lines above them.

            **Where to put one.** On the first line you're unsure about, or just before the line where things go wrong. If you can't tell where that is, put one halfway: if the values there are already wrong, the bug is above it; if they're right, it's below. Move the breakpoint and repeat.

            **Stopping on one pass.** A breakpoint in a loop that runs 500 times stops 500 times. To stop only on the pass you care about, add a temporary **stop spot**: an `if` with a line inside, such as `if (day == 37)` around a `Console.WriteLine`, and put the breakpoint on the line inside. Full debuggers build this in as conditional breakpoints (lesson 4.3.2).

            **Errors:** a program with a compile error never runs, so no breakpoint can stop it: fix the errors first. When a program crashes, say with **IndexOutOfRangeException**, put a breakpoint on the line that crashed. It stops just before, so you can see the index that's about to go wrong.
            """,
        UnderTheHood = """
            **How Sharpen's debugger works.** When your project has breakpoints, Sharpen compiles a copy of your code with a hidden check in front of every statement, placed on the same line so the line numbers never change. Each check asks: is there a breakpoint here, or is someone stepping? If not, the program carries straight on. If so, the check hands over every variable that has a value at that point, and the program waits, on its own thread, until you press a button. The app keeps running meanwhile, which is why you can scroll and read while the program is paused.

            **"Has a value" is a rule you already know.** The compiler tracks which variables are **definitely assigned** at each point; it's the rule behind CS0165, use of an unassigned variable. The debugger uses the same analysis to choose which variables to list, so a variable declared further down, or declared but not yet given a value, isn't shown.

            **That's why only statements can stop.** The checks go in front of statements, so a line holding only a brace, a comment or a method's first line has nowhere to put one. A loop's first line holds the loop statement itself, which starts once; the statements in its body run on every pass.

            **How full debuggers do it.** Visual Studio, VS Code and Rider don't rewrite your code. They ask the .NET runtime to pause the real program at the machine instructions for the line. The **.pdb** file the compiler writes alongside a program (lesson 1.2.7) maps each line to its instructions and keeps the local variables' names. To you it looks the same: the program pauses before the line, and every value is on show.

            **Debugging costs speed.** Every one of those checks runs, even when nothing stops. That's why Sharpen only debugs a run when you've set a breakpoint.
            """,
        Examples =
        [
            new WorkedExample(
                "A breakpoint in a loop",
                """
                int health = 90;
                int[] hits = [14, 9, 22];

                foreach (int hit in hits)
                {
                    health -= hit;
                }
                Console.WriteLine($"Health: {health}");
                """,
                """
                Copy this into the Scratchpad, tap the number 6 to put a breakpoint on `health -= hit;`, and Run.

                - **First stop:** `health` is 90, `hits` is `[14, 9, 22]` and `hit` is 14. Health is still 90 because line 6 hasn't run yet.
                - **Continue:** it stops on line 6 again, on the next pass. `health` is 76 and `hit` is 9.
                - **Continue:** `health` is 67 and `hit` is 22.
                - **Continue:** no breakpoint is reached again, so the program finishes and prints `Health: 45`.

                Each stop is one row of the trace table from lesson 1.15.3, filled in for you. Try moving the breakpoint to line 4, the `foreach` line: it stops only once.
                """),
            new WorkedExample(
                "One stop, one clue",
                """
                int questXp = 400;
                int heroLevel = 6;
                int questLevel = 5;

                int penalty = (heroLevel - questLevel) * 20;
                int xp = questXp - penalty;
                Console.WriteLine($"You earn {xp} XP.");
                """,
                """
                The rule is: each level the hero is above the quest takes 20% off the XP. That's 320 XP here, but it prints `You earn 380 XP.`

                Put a breakpoint on line 6 and Run. The variables list shows `penalty` as 20. Twenty what? The rule meant 20 percent of 400, which is 80 XP, but the code takes away 20 XP. One stop showed the value, and the value showed the misunderstanding.

                Change line 6 to `int xp = questXp * (100 - penalty) / 100;` and it prints `You earn 320 XP.`
                """),
            new WorkedExample(
                "A stop spot for one pass",
                """
                int gold = 0;
                for (int day = 1; day <= 30; day++)
                {
                    gold += day % 7 == 0 ? 25 : 3;
                    if (day == 14)
                    {
                        Console.WriteLine($"Day 14: {gold} gold");
                    }
                }
                Console.WriteLine($"After 30 days: {gold} gold");
                """,
                """
                The shop earns 3 gold a day, and 25 on market day, every seventh day. You want to see the gold on day 14 only.

                - A breakpoint on line 4 would stop 30 times.
                - Lines 5 to 8 are a stop spot. A breakpoint on line 7 stops once, on day 14, with `day` 14 and `gold` 86 in the variables list.

                It prints `Day 14: 86 gold` and `After 30 days: 178 gold`. In real code, delete a stop spot once you've seen what you needed.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 50;
                int price = 12;
                gold -= price;
                Console.WriteLine(gold);
                """,
                "A breakpoint is on line 3. When the program stops, what does the variables list show for gold?",
                ["50", "38", "12", "Nothing: gold isn't listed until line 3 runs"],
                0,
                "A breakpoint stops just before its line runs, so the subtraction hasn't happened yet. gold already has a value from line 1, so it's listed."),
            new PredictQuestion(
                """
                int total = 0;
                for (int i = 0; i < 5; i++)
                {
                    total += i;
                }
                Console.WriteLine(total);
                """,
                "A breakpoint is on line 4. Pressing Continue each time, how many times does the program stop?",
                ["5", "1", "6", "0"],
                0,
                "Line 4 runs once per pass, for i from 0 to 4, so it stops five times. The sixth check of the condition fails and the body doesn't run."),
            new PredictQuestion(
                """
                int total = 0;
                for (int i = 0; i < 5; i++)
                {
                    total += i;
                }
                Console.WriteLine(total);
                """,
                "Now the breakpoint is on line 2, the for line. How many times does it stop?",
                ["1", "5", "6", "0"],
                0,
                "The for line holds the loop statement itself, which starts once. To stop on every pass, the breakpoint goes on a line inside the body."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the variables list",
                Prompt = """
                    Copy this program into the Scratchpad, put a breakpoint on line 7 and Run. Press Continue until it stops for the **third** time. Print what the variables list shows for `i` and `gold` at that stop, in the form `i=0 gold=100`.

                    ```
                    int gold = 100;
                    string[] items = ["rope", "lantern", "map"];
                    int[] prices = [15, 40, 25];

                    for (int i = 0; i < items.Length; i++)
                    {
                        gold -= prices[i];
                    }
                    Console.WriteLine($"Gold left: {gold}");
                    ```
                    """,
                StarterCode = "// Print i and gold as they are at the third stop on line 7.\n",
                ExpectedOutput = "i=2 gold=45",
                MustNotContain = ["for (", "-="],
                Hint = "The third stop is on the third pass, so i is 2. Line 7 hasn't run yet on that pass, so only the rope and the lantern have been paid for.",
                Solution = "Console.WriteLine(\"i=2 gold=45\");",
            },
            new Exercise
            {
                Id = "1.15.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Count the stops",
                Prompt = """
                    This program has breakpoints on lines 6 and 8. Pressing Continue each time, how many times does it stop in all? Print the number.

                    ```
                    int[] hits = [12, 0, 7, 0, 15];
                    int misses = 0;

                    foreach (int hit in hits)
                    {
                        if (hit == 0)
                        {
                            misses++;
                        }
                    }
                    Console.WriteLine($"Misses: {misses}");
                    ```
                    """,
                StarterCode = "// Print how many times the program stops at lines 6 and 8 together.\n",
                ExpectedOutput = "7",
                MustNotContain = ["foreach", "++"],
                Hint = "Line 6 is reached on every pass. Line 8 is only reached when the if is true. Count each, then add them.",
                Solution = "Console.WriteLine(7);",
            },
            new Exercise
            {
                Id = "1.15.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Lines that never stop",
                Prompt = """
                    This program has breakpoints on lines 1, 4, 5, 6 and 7. Print how many times it stops in all, and the line number of the first stop, as:

                    ```
                    Stops: 0
                    First stop: line 0
                    ```

                    Here's the program:

                    ```
                    // Poison ticks for three rounds.
                    int health = 60;

                    for (int round = 1; round <= 3; round++)
                    {
                        health -= 8;
                    }

                    Console.WriteLine($"Health: {health}");
                    ```
                    """,
                StarterCode = "// Print how many times it stops, then the line of the first stop.\n",
                ExpectedOutput = "Stops: 4\nFirst stop: line 4",
                MustNotContain = ["for (", "-="],
                Hint = "A comment and a line with only a brace hold no statement, so they never stop. The for line starts the loop once; the line inside the loop runs on every pass.",
                Solution = """
                    Console.WriteLine("Stops: 4");
                    Console.WriteLine("First stop: line 4");
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Make a stop spot",
                Prompt = """
                    You only care what happens in round 6. Add a stop spot inside the loop, straight after the damage line: `if (round == 6)`, with a line inside that prints `Round 6: health N`. In the Scratchpad, a breakpoint on that line would stop just once. The program should print:

                    ```
                    Round 6: health 78
                    Health after 10 rounds: 10
                    ```
                    """,
                StarterCode = """
                    int health = 120;
                    for (int round = 1; round <= 10; round++)
                    {
                        health -= round * 2;
                    }
                    Console.WriteLine($"Health after 10 rounds: {health}");
                    """,
                ExpectedOutput = "Round 6: health 78\nHealth after 10 rounds: 10",
                MustContain = ["if (round == 6)"],
                MustNotContain = ["78"],
                Hint = "The if goes inside the loop's braces, after health -= round * 2;, so the health it prints already includes round 6's damage.",
                Solution = """
                    int health = 120;
                    for (int round = 1; round <= 10; round++)
                    {
                        health -= round * 2;
                        if (round == 6)
                        {
                            Console.WriteLine($"Round {round}: health {health}");
                        }
                    }
                    Console.WriteLine($"Health after 10 rounds: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The clue at the first stop",
                Prompt = "Every price in the shop gets 25% off, so the four items should cost `Total after discount: 72`. It prints -4. In the Scratchpad, put a breakpoint on line 8 and look at `discounted` at the first stop: it's -13 for a 12 gold item. Work out what line 7 is really doing, and fix it.",
                StarterCode = """
                    int[] prices = [12, 32, 8, 44];
                    int discountPercent = 25;
                    int total = 0;

                    foreach (int price in prices)
                    {
                        int discounted = price - discountPercent;
                        total += discounted;
                    }
                    Console.WriteLine($"Total after discount: {total}");
                    """,
                ExpectedOutput = "Total after discount: 72",
                MustContain = ["discountPercent"],
                MustNotContain = ["72"],
                Hint = "12 minus 25 is -13: line 7 takes away 25 gold, not 25 percent. 25% off leaves 75% of the price: multiply by (100 - discountPercent), then divide by 100.",
                Solution = """
                    int[] prices = [12, 32, 8, 44];
                    int discountPercent = 25;
                    int total = 0;

                    foreach (int price in prices)
                    {
                        int discounted = price * (100 - discountPercent) / 100;
                        total += discounted;
                    }
                    Console.WriteLine($"Total after discount: {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Stopping inside a method",
                Prompt = """
                    A breakpoint inside a method stops every time the method is called. This program has a breakpoint on line 10. What is `healed` at each of the three stops? Print the three values on one line, separated by spaces.

                    ```
                    int health = 30;
                    health = Heal(health, 25);
                    health = Heal(health, 25);
                    health = Heal(health, 25);
                    Console.WriteLine(health);

                    int Heal(int current, int amount)
                    {
                        int healed = Math.Min(current + amount, 90);
                        return healed;
                    }
                    ```
                    """,
                StarterCode = "// Print healed at each of the three stops on line 10, separated by spaces.\n",
                ExpectedOutput = "55 80 90",
                MustNotContain = ["Heal(", "Math.Min"],
                Hint = "Each call passes in the health the last call handed back. Line 9 has already run at each stop, and it never goes above 90.",
                Solution = "Console.WriteLine(\"55 80 90\");",
            },
            new Exercise
            {
                Id = "1.15.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Halve the search",
                Prompt = """
                    This should print `XP: 370`, but prints a huge number. Here's what each variable should be:

                    ```
                    levelGap        2
                    penaltyPercent  40
                    afterPenalty    240
                    restedXp        120
                    withRested      360
                    total           370
                    ```

                    In the Scratchpad, put a breakpoint halfway, on line 11, and compare the list with the table. If the values above it are already wrong, move the breakpoint up and run again. When you've found the first wrong value, fix its line.
                    """,
                StarterCode = """
                    int baseXp = 400;
                    int heroLevel = 7;
                    int questLevel = 5;
                    int restedPercent = 50;
                    int partyBonus = 10;

                    int levelGap = heroLevel - questLevel;
                    int penaltyPercent = levelGap * 20;
                    int afterPenalty = baseXp * (100 - penaltyPercent / 100);
                    int restedXp = afterPenalty * restedPercent / 100;
                    int withRested = afterPenalty + restedXp;
                    int total = withRested + partyBonus;
                    Console.WriteLine($"XP: {total}");
                    """,
                ExpectedOutput = "XP: 370",
                MustNotContain = ["370"],
                Hint = "At line 11, afterPenalty is 40000 instead of 240, so the bug is above. At line 9, penaltyPercent is a correct 40, so line 9 itself is wrong. Look at what the brackets group: penaltyPercent / 100 is worked out first.",
                Solution = """
                    int baseXp = 400;
                    int heroLevel = 7;
                    int questLevel = 5;
                    int restedPercent = 50;
                    int partyBonus = 10;

                    int levelGap = heroLevel - questLevel;
                    int penaltyPercent = levelGap * 20;
                    int afterPenalty = baseXp * (100 - penaltyPercent) / 100;
                    int restedXp = afterPenalty * restedPercent / 100;
                    int withRested = afterPenalty + restedXp;
                    int total = withRested + partyBonus;
                    Console.WriteLine($"XP: {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rent day",
                Prompt = """
                    The shop earns 6 gold a day, or triple on market day, every tenth day. Every seventh day, 15 gold of rent is paid as well as that day's income. After 40 days the shop should have 213 gold, but this says 183.

                    In the Scratchpad, put a breakpoint inside the rent `if` and watch `income` and `gold` at each stop to see what goes wrong. Then fix it, and add a line inside the rent `if`, after paying, so the program prints a ledger line on each rent day:

                    ```
                    Day 7: paid 15 rent, 27 gold left
                    Day 14: paid 15 rent, 66 gold left
                    Day 21: paid 15 rent, 105 gold left
                    Day 28: paid 15 rent, 132 gold left
                    Day 35: paid 15 rent, 171 gold left
                    Gold after 40 days: 213
                    ```
                    """,
                StarterCode = """
                    int gold = 0;
                    for (int day = 1; day <= 40; day++)
                    {
                        int income = 6;
                        if (day % 10 == 0)
                        {
                            income = 6 * 3;   // market day: triple income
                        }
                        if (day % 7 == 0)
                        {
                            income = -15;     // rent day
                        }
                        gold += income;
                    }
                    Console.WriteLine($"Gold after 40 days: {gold}");
                    """,
                ExpectedOutput = "Day 7: paid 15 rent, 27 gold left\nDay 14: paid 15 rent, 66 gold left\nDay 21: paid 15 rent, 105 gold left\nDay 28: paid 15 rent, 132 gold left\nDay 35: paid 15 rent, 171 gold left\nGold after 40 days: 213",
                MustContain = ["day % 7 == 0"],
                MustNotContain = ["213", "171"],
                Hint = "On day 7, the stop shows income about to become -15: the day's 6 gold of income is thrown away. Add the income to gold first, then take the rent off gold inside the rent if, and print the ledger line there.",
                Solution = """
                    int gold = 0;
                    for (int day = 1; day <= 40; day++)
                    {
                        int income = 6;
                        if (day % 10 == 0)
                        {
                            income = 6 * 3;   // market day: triple income
                        }
                        gold += income;
                        if (day % 7 == 0)
                        {
                            gold -= 15;       // rent day
                            Console.WriteLine($"Day {day}: paid 15 rent, {gold} gold left");
                        }
                    }
                    Console.WriteLine($"Gold after 40 days: {gold}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.5.d1",
                Prompt = "The four items cost 15, 40, 25 and 10, so this should print `Total: 90`. It prints 80. A breakpoint on line 6 only stops three times. Why not four?",
                BrokenCode = """
                    int[] prices = [15, 40, 25, 10];
                    int total = 0;

                    for (int i = 0; i < prices.Length - 1; i++)
                    {
                        total += prices[i];
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
                ExpectedOutput = "Total: 90",
                Hint = "At the third stop, i is 2. What would i be on a fourth pass, and does the condition allow it?",
                Solution = """
                    int[] prices = [15, 40, 25, 10];
                    int total = 0;

                    for (int i = 0; i < prices.Length; i++)
                    {
                        total += prices[i];
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.5.d2",
                Prompt = "Should print the three names. It prints them, then crashes with `System.IndexOutOfRangeException: Index was outside the bounds of the array.` A breakpoint on line 5 shows `i` as 3 at the last stop, but the array only has indexes 0 to 2.",
                BrokenCode = """
                    string[] party = ["Ayla", "Bram", "Cora"];

                    for (int i = 0; i <= party.Length; i++)
                    {
                        Console.WriteLine(party[i]);
                    }
                    """,
                ExpectedOutput = "Ayla\nBram\nCora",
                Hint = "party.Length is 3, and <= lets i reach 3. Which comparison stops the loop one earlier?",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cora"];

                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine(party[i]);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does a breakpoint pause the program?",
                null,
                ["Just before its line runs", "Just after its line runs", "When the program finishes", "Only when the line causes an error"],
                0,
                "That's why the variables list shows the values from before the line, ready for you to predict what it will do."),
            new QuizQuestion(
                "How do you set a breakpoint on a phone in Sharpen?",
                null,
                ["Tap the line's number", "Type the word breakpoint above the line", "Long-press the Run button", "Add a comment to the line"],
                0,
                "A red dot appears by the number. Tap it again to take the breakpoint off."),
            new QuizQuestion(
                "A breakpoint is on a line inside a loop that runs 10 times. How many times does the program stop there?",
                null,
                ["10", "1", "11", "It depends on the line's length"],
                0,
                "The line runs on every pass, and it stops every time the line is about to run."),
            new QuizQuestion(
                "Which of these lines can never stop at a breakpoint?",
                null,
                ["A line holding only }", "health -= 5;", "Console.WriteLine(gold);", "if (gold > 10)"],
                0,
                "Only lines where a statement starts can stop. A closing brace isn't a statement."),
            new QuizQuestion(
                "What does Continue do?",
                null,
                ["Runs on until a breakpoint is reached again, or to the end", "Runs just the next line", "Stops the program", "Starts the program again from the top"],
                0,
                "With no more breakpoints ahead, Continue lets the program finish."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.5.c1", "What is a breakpoint?", "A mark on a line where the debugger pauses the program, just before that line runs, so you can see every variable's value."),
            new RecapCard("1.15.5.c2", "What does the variables list show at a stop?", "Every variable that has a value at that point, with its value as it is before the stopped line runs."),
            new RecapCard("1.15.5.c3", "How do you stop on just one pass of a loop?", "Add a temporary stop spot, such as if (round == 6) around a Console.WriteLine, and put the breakpoint on the line inside it."),
            new RecapCard("1.15.5.c4", "Where do breakpoints work in Sharpen?", "In projects, such as the Scratchpad, not in lesson exercises. Copy an exercise's code into the Scratchpad to debug it."),
        ],
    };

    private static LessonContent SteppingAndWatchingVariables() => new()
    {
        LessonId = "1.15.6",
        Concept = """
            A breakpoint gets you to the right place. **Stepping** takes you on from there one statement at a time, so you can watch the program work. **Watching variables** means checking the variables list after every step, to see exactly which line changes what.

            It's like following a recipe one step at a time and looking in the pan after each one. If the sauce burns, you know which step did it.

            **The four buttons** (with their keys on Windows):

            - **Step over** (F10): run the line you're stopped on, then stop at the next one. If the line calls one of your methods, the whole method runs without stopping, unless there's a breakpoint inside it.
            - **Step into** (F11): stop at the very next statement that runs, even if it's inside a method this line calls. Use it to follow a call into your own method.
            - **Step out** (Shift+F11): run the rest of the method you're in, and stop back in the code that called it, at the next statement there.
            - **Continue** (F5): run on to the next breakpoint, or to the end.

            **What each step shows.** After every step, the Debug panel shows the new line, and the variables list updates. A variable joins the list once it has a value. When you step into a method, its parameters are listed straight away, with the values the call passed in.

            **Stepping through loops.** Step over from the last line of a loop's body goes back to the first line of the body for the next pass, or on past the loop once it's finished. Sharpen doesn't stop on the loop's own first line each time, so watch the counter in the list instead.

            **What you can't step into.** Sharpen only stops in your own code. Step into on a line that calls `Console.WriteLine` or `Math.Max` acts just like Step over. A method written with `=>` has no statement inside to stop at, so stepping goes straight past it.

            **The habit that makes it work: predict, then step.** Before each press, say what you expect: "gold will be 35". Then look. The first time the list disagrees with you, you've found the line you misunderstood. It's tracing (lesson 1.15.3), with the computer marking your answers.

            **Choosing a button:**

            - Step over lines you trust.
            - Step into calls you suspect.
            - Step out as soon as you've seen enough of a method.
            - When there are too many steps ahead, put a breakpoint further on and press Continue.

            **Common slips.** Pressing Step over on a call you meant to look inside: the method has already run, so run the program again and use Step into. Stepping through every pass of a long loop: use a stop spot (lesson 1.15.5) to jump to the pass you care about.
            """,
        UnderTheHood = """
            **How each button decides where to stop.** The hidden check before every statement (lesson 1.15.5) can measure how deep the call stack is: how many method calls are still waiting to finish (lesson 1.10.3). When you press a button, Sharpen remembers the depth where you're stopped, then lets the program run until a check matches:

            - **Step into:** the very next check, at any depth.
            - **Step over:** the next check that's no deeper than now. A call from this line goes deeper, so it runs without stopping. Finishing the current method makes the stack shallower, so Step over on a method's last line stops back in its caller.
            - **Step out:** the next check that's shallower than now, which can only happen once the current method has returned.

            A breakpoint beats all three: if a breakpoint's line comes up first, the program stops there.

            **Why library code is skipped.** `Console.WriteLine` was compiled long before your program, without any checks, so there's nowhere inside it to stop. Full debuggers can step into library code when they have its symbols, but you rarely want to: the bug is almost always in your own code. Visual Studio calls this setting Just My Code.

            **Looking doesn't change anything.** To fill the list, Sharpen reads each variable's value and turns it into text: numbers as numbers, text in quotes, an array by its first five items. Reading a value never changes it, so you can stop and look as often as you like without changing what the program does.

            **Why the stops are always between statements.** A statement such as `total += Damage(hit, armour);` does several things: call `Damage`, add, store. Sharpen can stop before the statement, or inside `Damage`, but not halfway through the addition. That's why Step out lands on the statement after the call, with the call's result already stored.
            """,
        Examples =
        [
            new WorkedExample(
                "Stepping over, line by line",
                """
                int gold = 20;
                gold += 15;
                gold -= 8;
                gold *= 2;
                Console.WriteLine(gold);
                """,
                """
                Put a breakpoint on line 2 and Run. Then press Step over, predicting `gold` before each press:

                ```
                stopped at   gold   predict before the next press
                line 2       20     20 + 15 = 35
                line 3       35     35 - 8 = 27
                line 4       27     27 * 2 = 54
                line 5       54     prints 54
                ```

                Each press runs one line, and the list shows its effect. The value shown is always from before the line you're stopped on. Press Step over once more and the program prints `54` and ends.
                """),
            new WorkedExample(
                "Into a method and back out",
                """
                int health = 40;
                health = Heal(health, 30);
                health = Heal(health, 30);
                Console.WriteLine(health);

                int Heal(int current, int amount)
                {
                    int result = current + amount;
                    if (result > 90)
                    {
                        result = 90;
                    }
                    return result;
                }
                """,
                """
                Put a breakpoint on line 2 and Run.

                1. Stopped at line 2, `health` is 40. Press **Step into**.
                2. Now you're at line 8, inside `Heal`. The list shows `current` 40 and `amount` 30. `result` isn't listed: it has no value yet.
                3. **Step over**: line 9, with `result` 70.
                4. **Step over**: line 13. Line 11 was skipped, because 70 isn't over 90.
                5. **Step over**: back at line 3, in the caller, with `health` now 70.
                6. **Step over** again: this time `Heal` runs without stopping, and you land on line 4 with `health` 90.

                At step 3 you could have pressed **Step out** instead: the rest of `Heal` runs, and you stop at line 3 with `health` 70. The program prints `90`.
                """),
            new WorkedExample(
                "Watching a loop",
                """
                int[] hits = [8, 12, 5];
                int total = 0;
                int biggest = 0;

                foreach (int hit in hits)
                {
                    total += hit;
                    if (hit > biggest)
                    {
                        biggest = hit;
                    }
                }
                Console.WriteLine($"Total {total}, biggest {biggest}");
                """,
                """
                Put a breakpoint on line 7, Run, and keep pressing Step over. These are the stops:

                ```
                line   hit   total   biggest
                7      8     0       0
                8      8     8       0
                10     8     8       0
                7      12    8       8
                8      12    20      8
                10     12    20      8
                7      5     20      12
                8      5     25      12
                13     -     25      12
                ```

                - After line 10, Step over goes back to line 7 for the next pass.
                - On the last pass, 5 isn't bigger than 12, so line 10 is skipped and the loop ends: the next stop is line 13.
                - At line 13 `hit` has gone from the list, because it only exists inside the loop.

                It prints `Total 25, biggest 12`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 10;
                gold += 5;
                gold *= 3;
                gold -= 1;
                Console.WriteLine(gold);
                """,
                "Stopped at line 2, you press Step over twice. What does the variables list show for gold now?",
                ["45", "15", "44", "10"],
                0,
                "The first press runs line 2 (15) and stops at line 3. The second runs line 3 (45) and stops at line 4. Line 4 hasn't run yet."),
            new PredictQuestion(
                """
                int damage = Roll(6);
                Console.WriteLine(damage);

                int Roll(int sides)
                {
                    int result = sides / 2 + 1;
                    return result;
                }
                """,
                "Stopped at line 1, you press Step into. Which line does it stop at?",
                ["Line 6", "Line 2", "Line 4", "Line 7"],
                0,
                "Step into follows the call into Roll. Line 4 is the method's first line, which holds no statement, so the first stop is line 6."),
            new PredictQuestion(
                """
                int damage = Roll(6);
                Console.WriteLine(damage);

                int Roll(int sides)
                {
                    int result = sides / 2 + 1;
                    return result;
                }
                """,
                "Now you're stopped at line 6, and you press Step out. Where does it stop?",
                ["Line 2, with damage 4", "Line 7, with result 4", "Line 1, with damage not listed yet", "Line 2, with damage 0"],
                0,
                "Step out runs the rest of Roll, which returns 6 / 2 + 1, then finishes line 1 by storing it. The next stop is line 2, with damage 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step over three times",
                Prompt = """
                    Stopped at a breakpoint on line 2, you press Step over three times. Which line are you stopped at now, and what is `xp`? Print it as `Line 0: xp=0`.

                    ```
                    int xp = 120;
                    xp += 45;
                    xp *= 2;
                    xp -= 30;
                    xp /= 4;
                    Console.WriteLine(xp);
                    ```
                    """,
                StarterCode = "// Print the line you're stopped at and the value of xp.\n",
                ExpectedOutput = "Line 5: xp=300",
                MustNotContain = ["+=", "*="],
                Hint = "Each press runs one line and moves to the next. Three presses run lines 2, 3 and 4, and the line you stop at hasn't run yet.",
                Solution = "Console.WriteLine(\"Line 5: xp=300\");",
            },
            new Exercise
            {
                Id = "1.15.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Over or into?",
                Prompt = """
                    You're stopped at line 2. Which line would you stop at next if you pressed Step over? And if you pressed Step into instead? Print:

                    ```
                    Over: line 0
                    Into: line 0
                    ```

                    Here's the program:

                    ```
                    int health = 50;
                    health = Rest(health);
                    Console.WriteLine(health);

                    int Rest(int current)
                    {
                        int healed = current + 20;
                        return Math.Min(healed, 90);
                    }
                    ```
                    """,
                StarterCode = "// Print where Step over and Step into would each stop.\n",
                ExpectedOutput = "Over: line 3\nInto: line 7",
                MustNotContain = ["Rest("],
                Hint = "Step over runs the whole of Rest and stops at the next line in the same place. Step into stops at the first statement inside Rest; the method's first line isn't a statement.",
                Solution = """
                    Console.WriteLine("Over: line 3");
                    Console.WriteLine("Into: line 7");
                    """,
            },
            new Exercise
            {
                Id = "1.15.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Who's on the list?",
                Prompt = """
                    You're stopped at a breakpoint on line 4. Print the names of the variables in the variables list, one per line, in the order they appear: parameters first (top-level programs have `args`), then the others in the order they were declared.

                    ```
                    int gold = 30;
                    int price = 12;
                    int left = gold - price;
                    string message = $"{left} gold left";
                    Console.WriteLine(message);
                    ```
                    """,
                StarterCode = "// Print the variable names in the list at line 4, one per line.\n",
                ExpectedOutput = "args\ngold\nprice\nleft",
                Hint = "Line 4 hasn't run yet, so one variable has no value. Only variables with a value are listed.",
                Solution = """
                    Console.WriteLine("args");
                    Console.WriteLine("gold");
                    Console.WriteLine("price");
                    Console.WriteLine("left");
                    """,
            },
            new Exercise
            {
                Id = "1.15.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Step out early",
                Prompt = """
                    You're stopped at line 9, on the first pass of the loop, and you've seen enough. You press Step out. Which line do you stop at, and what does the list show for `gold`? Print it as `Line 0: gold=0`.

                    ```
                    int gold = 100;
                    gold = Shop(gold, 3);
                    Console.WriteLine($"Gold: {gold}");

                    int Shop(int purse, int potions)
                    {
                        for (int i = 0; i < potions; i++)
                        {
                            purse -= 12;
                        }
                        return purse;
                    }
                    ```
                    """,
                StarterCode = "// Print where Step out stops, and gold there.\n",
                ExpectedOutput = "Line 3: gold=64",
                MustNotContain = ["Shop(", "-="],
                Hint = "Step out runs the rest of Shop, all three passes, then finishes line 2 by storing what Shop returned. The next statement in the caller is where it stops.",
                Solution = "Console.WriteLine(\"Line 3: gold=64\");",
            },
            new Exercise
            {
                Id = "1.15.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Which branch ran?",
                Prompt = "Arena scores of 90 or more are `Champion`, 50 or more `Contender`, and anything less `Novice`, so this should print `Champion`, `Contender` and `Novice`. It prints `Contender` first. In the Scratchpad, put a breakpoint on line 1, Step into `Rank(95)` and step over: watch which `return` it reaches. Then fix it.",
                StarterCode = """
                    Console.WriteLine(Rank(95));
                    Console.WriteLine(Rank(75));
                    Console.WriteLine(Rank(40));

                    string Rank(int score)
                    {
                        if (score >= 50)
                        {
                            return "Contender";
                        }
                        else if (score >= 90)
                        {
                            return "Champion";
                        }
                        return "Novice";
                    }
                    """,
                ExpectedOutput = "Champion\nContender\nNovice",
                Hint = "With score 95, the first test, score >= 50, is already true, so the second is never reached. Which test has to come first?",
                Solution = """
                    Console.WriteLine(Rank(95));
                    Console.WriteLine(Rank(75));
                    Console.WriteLine(Rank(40));

                    string Rank(int score)
                    {
                        if (score >= 90)
                        {
                            return "Champion";
                        }
                        else if (score >= 50)
                        {
                            return "Contender";
                        }
                        return "Novice";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Watch the swap",
                Prompt = "Bram should take the lead, so this should print `Front: Bram, back: Ayla`. Step over lines 4 and 5 in the Scratchpad and watch both variables: after line 4, nobody holds \"Ayla\" any more. Fix the swap.",
                StarterCode = """
                    string front = "Ayla";
                    string back = "Bram";
                    // Swap who leads the march.
                    front = back;
                    back = front;
                    Console.WriteLine($"Front: {front}, back: {back}");
                    """,
                ExpectedOutput = "Front: Bram, back: Ayla",
                MustNotContain = ["Front: Bram"],
                Hint = "Either keep the old front in a third variable before overwriting it, or swap both at once with a tuple, as in lesson 1.14.6: (front, back) = (back, front);",
                Solution = """
                    string front = "Ayla";
                    string back = "Bram";
                    // Swap who leads the march.
                    (front, back) = (back, front);
                    Console.WriteLine($"Front: {front}, back: {back}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Down the stack",
                Prompt = """
                    This program has a breakpoint on line 5. Pressing Continue each time, what is `n` at each stop? Print the values on one line, separated by spaces, then, on a second line, what the program prints.

                    ```
                    Console.WriteLine(Countdown(3));

                    int Countdown(int n)
                    {
                        if (n == 0)
                        {
                            return 0;
                        }
                        return n + Countdown(n - 1);
                    }
                    ```
                    """,
                StarterCode = "// Print n at each stop, then what the program prints.\n",
                ExpectedOutput = "3 2 1 0\n6",
                MustNotContain = ["Countdown("],
                Hint = "Each call reaches line 5 once, with its own n. The calls go 3, 2, 1, 0, and then the answers are added up on the way back (lesson 1.10.3).",
                Solution = """
                    Console.WriteLine("3 2 1 0");
                    Console.WriteLine(6);
                    """,
            },
            new Exercise
            {
                Id = "1.15.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The armour that never wears",
                Prompt = """
                    Each blow should wear the wolf's armour down by 2. In the Scratchpad, put a breakpoint on line 7 and Step into `Damage` on each pass: `armour` is 10 every time. Work out why, then fix it by moving the wear out of `Damage` and into the loop, so `Damage` only works out the damage. Also print a line for each blow. It should print:

                    ```
                    30 against armour 10: 20 damage
                    18 against armour 8: 10 damage
                    9 against armour 6: 3 damage
                    Total damage: 33
                    ```
                    """,
                StarterCode = """
                    int[] attacks = [30, 18, 9];
                    int armour = 10;
                    int total = 0;

                    foreach (int attack in attacks)
                    {
                        total += Damage(attack, armour);
                    }
                    Console.WriteLine($"Total damage: {total}");

                    int Damage(int attack, int armour)
                    {
                        int damage = attack - armour;
                        if (damage < 1)
                        {
                            damage = 1;
                        }
                        armour -= 2;    // each blow wears the armour down
                        return damage;
                    }
                    """,
                ExpectedOutput = "30 against armour 10: 20 damage\n18 against armour 8: 10 damage\n9 against armour 6: 3 damage\nTotal damage: 33",
                MustContain = ["Damage(attack, armour)"],
                MustNotContain = ["33"],
                Hint = "A parameter is a copy (lesson 1.9.3): Damage wears down its own armour, and the copy is thrown away when it returns. In the loop, store the damage in a variable, print the line, add it to the total, then take 2 off armour.",
                Solution = """
                    int[] attacks = [30, 18, 9];
                    int armour = 10;
                    int total = 0;

                    foreach (int attack in attacks)
                    {
                        int damage = Damage(attack, armour);
                        Console.WriteLine($"{attack} against armour {armour}: {damage} damage");
                        total += damage;
                        armour -= 2;    // each blow wears the armour down
                    }
                    Console.WriteLine($"Total damage: {total}");

                    int Damage(int attack, int armour)
                    {
                        int damage = attack - armour;
                        if (damage < 1)
                        {
                            damage = 1;
                        }
                        return damage;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.6.d1",
                Prompt = "The three potions heal 20, 35 and 15, so this should print `Healing: 70`. It prints `Healing: 15`. Stepping over line 5 shows `total` becoming 20, then 35, then 15: it's replaced on every pass instead of growing. Look closely at the operator.",
                BrokenCode = """
                    int[] potions = [20, 35, 15];
                    int total = 0;
                    foreach (int potion in potions)
                    {
                        total =+ potion;
                    }
                    Console.WriteLine($"Healing: {total}");
                    """,
                ExpectedOutput = "Healing: 70",
                Hint = "=+ is two operators: = and then a plus sign in front of potion, which leaves it unchanged. The add-and-store operator is written the other way round.",
                Solution = """
                    int[] potions = [20, 35, 15];
                    int total = 0;
                    foreach (int potion in potions)
                    {
                        total += potion;
                    }
                    Console.WriteLine($"Healing: {total}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.6.d2",
                Prompt = "The dungeon needs level 10, so a level 12 hero can enter and a level 5 hero can't. This should print `True`, then `False`, but prints them the other way round. Step into the first call: `level` is 12 and `required` is 10, yet it returns False.",
                BrokenCode = """
                    Console.WriteLine(CanEnter(12));
                    Console.WriteLine(CanEnter(5));

                    bool CanEnter(int level)
                    {
                        int required = 10;
                        return required >= level;
                    }
                    """,
                ExpectedOutput = "True\nFalse",
                Hint = "Read the return line with the values from the list: is 10 at least 12? Which side should be at least the other?",
                Solution = """
                    Console.WriteLine(CanEnter(12));
                    Console.WriteLine(CanEnter(5));

                    bool CanEnter(int level)
                    {
                        int required = 10;
                        return level >= required;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Step over do?",
                null,
                ["Runs the line you're stopped on, including any method it calls, and stops at the next line", "Skips the line without running it", "Goes inside the method the line calls", "Runs to the end of the program"],
                0,
                "Step over never skips anything. A call on the line runs in full; it just doesn't stop inside, unless there's a breakpoint there."),
            new QuizQuestion(
                "You're stopped on `health = Heal(health, 30);` and want to see how Heal works. Which button do you press?",
                null,
                ["Step into", "Step over", "Step out", "Continue"],
                0,
                "Step into stops at the first statement inside Heal, with its parameters in the list."),
            new QuizQuestion(
                "You're inside a method and have seen enough. Which button gets you back to the code that called it?",
                null,
                ["Step out", "Step into", "Step over, once", "There's no way back"],
                0,
                "Step out runs the rest of the method and stops at the next statement in the caller."),
            new QuizQuestion(
                "Stopped at a line, you can't see a variable in the list, although it's declared above. Why?",
                null,
                ["It hasn't been given a value yet", "The list only shows numbers", "The debugger has a fault", "Only variables declared on this line are shown"],
                0,
                "Only variables that have a value at that point are listed. Once it's assigned, it appears."),
            new QuizQuestion(
                "What happens when you press Step into on a line that calls Console.WriteLine?",
                null,
                ["The same as Step over: Sharpen only stops in your own code", "It shows the code inside Console.WriteLine", "The program stops with an error", "It skips the line"],
                0,
                "Library code has no checks to stop at, so the line runs and the next stop is your next statement."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.6.c1", "Step over or Step into?", "Step over runs the line, calls and all, and stops at the next line. Step into stops at the very next statement, even inside a method the line calls."),
            new RecapCard("1.15.6.c2", "What does Step out do?", "Runs the rest of the current method and stops back in the code that called it, at the next statement there."),
            new RecapCard("1.15.6.c3", "What should you do before every step?", "Predict what the variables will become, then compare. The first surprise points at the line you misunderstood."),
            new RecapCard("1.15.6.c4", "Why might a variable be missing from the list?", "It hasn't been given a value yet at that point, or it's out of scope, like a loop variable after the loop."),
        ],
    };

    private static LessonContent WritingReadableCode() => new()
    {
        LessonId = "1.15.7",
        Concept = """
            The compiler accepts any mess, as long as it's legal. People don't. **Readable code** is code a person can understand quickly and correctly. It matters because code is read far more often than it's written: by you next month, by anyone who helps you, and by you again while debugging. Everything in this unit, from plans to traces to ducks, is easier when the code reads clearly.

            Think of a spice rack. A cook can make dinner from unlabelled jars, but they'll sniff every one, and sooner or later the cinnamon ends up in the stew.

            You already know the basics: naming (lesson 1.2.7), layout (lesson 1.2.8), comments (lesson 1.2.3) and guard clauses (lesson 1.7.8). These habits build on them:

            1. **Names that say what a thing is or does.** `secondsLeft`, not `t`. Booleans are yes-or-no questions: `isPoisoned`, `hasKey`, `canAfford`. Methods start with a verb: `ApplyPoison`.
            2. **Named constants instead of magic numbers.** A **magic number** is a number in the code with no explanation: why 14? `const int HealthPerLevel = 14;` (lesson 1.3.10) says why, and changing the rule later means changing one line.
            3. **Explaining variables.** Give the parts of a long condition or formula their own names: `bool isLowOnHealth = health < maxHealth / 4;` turns a puzzle into a sentence.
            4. **Plain, positive conditions.** `if (hasKey)`, not `if (hasKey == true)`. `isAlive`, not `isNotDead`. Every extra "not" is a small puzzle for the reader.
            5. **Return the answer directly.** `return gold >= price;` says in one line what an `if` with `return true` and `return false` says in eight.
            6. **Shallow nesting.** Deal with the special cases first, with guard clauses, so the main path reads straight down the page.
            7. **One job per method** (lesson 1.15.1), with a name that says what the job is.
            8. **Comments that say why, not what.** `// Rent is due even on market days` helps. `// subtract 15` repeats the code.

            **Readable isn't the same as short.** Squeezing three steps into one line saves typing and costs reading. If a line makes you pause to understand it, split it.

            **Errors you'll meet** while naming your numbers (all from lesson 1.3.10):

            - **CS0145**: A const field requires a value to be provided.
            - **CS0133**: The expression being assigned must be constant. A constant can't be worked out from a variable.
            - **CS0131**: The left-hand side of an assignment must be a variable, property or indexer, when code tries to change a constant. If a value needs to change, it isn't a constant.
            """,
        UnderTheHood = """
            **Readability costs nothing at run time.** The compiler pastes a constant's value into every place it's used, so `level * HealthPerLevel` and `level * 14` compile to the same instructions. Local variable names don't survive compilation at all (lesson 1.2.7). An explaining variable is a slot the JIT usually keeps in a CPU register, or removes altogether, and small methods are often inlined (lesson 1.15.1). At this level there's no trade-off between clear and fast.

            **`return gold >= price;` is the same program.** A comparison already produces a bool. The long version works out that same bool, branches on it, and returns a constant from each branch. The instructions may differ slightly, but the behaviour is identical, and only one version is quick to read.

            **Why magic numbers breed bugs.** The same number often appears in several places. When the rule changes, you have to find every 14 that means "health per level", and leave alone the 14 that means "days in a fortnight". A named constant removes the hunt: there's one place to change, and the names tell the two 14s apart.

            **Reading time is the real cost.** In his book Clean Code, Robert C. Martin estimated that programmers spend well over ten times as long reading code as writing it. A minute spent making code clear is repaid every time anyone reads it, including every debugging session.

            **Tools that help.** In Sharpen, Rename everywhere changes a name at every place it's used, so a better name is never too much trouble, and Tidy my code fixes the layout. Both are in the Actions menu.
            """,
        Examples =
        [
            new WorkedExample(
                "Magic numbers get names",
                """
                const int BaseHealth = 50;
                const int HealthPerLevel = 14;
                const int HealthPerVigour = 10;

                int level = 8;
                int vigour = 6;

                int maxHealth = BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                Console.WriteLine($"Max health: {maxHealth}");
                """,
                """
                Before, the formula was:

                ```
                int maxHealth = 50 + level * 14 + vigour * 10;
                ```

                It works, but a reader has to guess what 50, 14 and 10 are. With constants, the formula reads as the rule itself: base health, plus health per level, plus health per point of vigour. That's 50 + 112 + 60, so it prints `Max health: 222`.

                The constants are PascalCase (lesson 1.2.7) and sit together at the top, where they're easy to find and tune. Change `HealthPerLevel` to 16 and every use follows.
                """),
            new WorkedExample(
                "Explaining variables and a guard clause",
                """
                int health = 20;
                int maxHealth = 90;
                int potions = 2;
                bool inCombat = true;

                Console.WriteLine(ShouldDrink(health, maxHealth, potions, inCombat) ? "Drink a potion." : "Hold on.");

                bool ShouldDrink(int health, int maxHealth, int potions, bool inCombat)
                {
                    if (potions == 0)
                    {
                        return false;
                    }
                    bool isLowOnHealth = health < maxHealth / 4;
                    return isLowOnHealth && inCombat;
                }
                """,
                """
                Here's the same rule before it was tidied:

                ```
                bool d(int h, int m, int p, bool c)
                {
                    if (p != 0)
                    {
                        if (h < m / 4 && c == true)
                        {
                            return true;
                        }
                    }
                    return false;
                }
                ```

                - The method and its parameters got names that say what they are.
                - The special case, no potions, is handled first with a guard clause, so nothing is nested.
                - `isLowOnHealth` names the formula, so the last line reads as English: low on health and in combat.
                - `c == true` became plain `inCombat`.

                20 is less than 22, and the hero is in combat, so it prints `Drink a potion.`
                """),
            new WorkedExample(
                "Return the answer",
                """
                Console.WriteLine(CanAfford(50, 12, 3));
                Console.WriteLine(CanAfford(30, 12, 3));

                bool CanAfford(int gold, int price, int count) => gold >= price * count;
                """,
                """
                The long way to write this is:

                ```
                if (gold >= price * count)
                {
                    return true;
                }
                else
                {
                    return false;
                }
                ```

                But `gold >= price * count` is already true or false, so return it directly. It prints `True` (50 is at least 36), then `False`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                const int MaxLevel = 60;
                int level = 58;
                level += 5;
                if (level > MaxLevel)
                {
                    level = MaxLevel;
                }
                Console.WriteLine(level);
                """,
                "What does this print?",
                ["60", "63", "58", "Error CS0131"],
                0,
                "58 + 5 is 63, which is over the cap, so level becomes MaxLevel. Reading a constant is fine; only assigning one is CS0131."),
            new PredictQuestion(
                """
                bool isNotReady = false;
                if (!isNotReady)
                {
                    Console.WriteLine("Charge!");
                }
                else
                {
                    Console.WriteLine("Wait.");
                }
                """,
                "What does this print?",
                ["Charge!", "Wait.", "Nothing", "Charge!, then Wait."],
                0,
                "Not not ready means ready, so it charges. If that took a moment to work out, that's the point: isReady would need no working out."),
            new PredictQuestion(
                """
                int gold = 7;
                bool canAfford = gold >= 10;
                Console.WriteLine(canAfford);
                """,
                "What does this print?",
                ["False", "True", "7", "gold >= 10"],
                0,
                "A comparison produces a bool, which you can store in a well-named variable. 7 isn't at least 10."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Name the magic numbers",
                Prompt = "Give the three numbers in the formula names: `const int BaseHealth = 50;`, `const int HealthPerLevel = 14;` and `const int HealthPerVigour = 10;`, declared at the top. Use them in the formula. It should still print `Max health: 308`.",
                StarterCode = """
                    int level = 12;
                    int vigour = 9;
                    int maxHealth = 50 + level * 14 + vigour * 10;
                    Console.WriteLine($"Max health: {maxHealth}");
                    """,
                ExpectedOutput = "Max health: 308",
                MustContain = ["const int BaseHealth = 50;", "const int HealthPerLevel = 14;", "const int HealthPerVigour = 10;"],
                MustNotContain = ["* 14", "* 10", "50 +"],
                Hint = "Declare the three constants above level, then replace each number in the formula with its name.",
                Solution = """
                    const int BaseHealth = 50;
                    const int HealthPerLevel = 14;
                    const int HealthPerVigour = 10;

                    int level = 12;
                    int vigour = 9;
                    int maxHealth = BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                    Console.WriteLine($"Max health: {maxHealth}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Say it with booleans",
                Prompt = "Give each half of the condition a name: `bool isLowOnHealth` for the health test and `bool hasPotion` for the potion test, then write the `if` as `if (isLowOnHealth && hasPotion)`. It should still print `You drink a potion.`",
                StarterCode = """
                    int health = 18;
                    int maxHealth = 80;
                    int potions = 1;

                    if (health < maxHealth / 4 && potions > 0)
                    {
                        Console.WriteLine("You drink a potion.");
                    }
                    else
                    {
                        Console.WriteLine("You fight on.");
                    }
                    """,
                ExpectedOutput = "You drink a potion.",
                MustContain = ["bool isLowOnHealth = ", "bool hasPotion = ", "if (isLowOnHealth && hasPotion)"],
                Hint = "Each half of && is already a bool. Move each into its own variable just above the if.",
                Solution = """
                    int health = 18;
                    int maxHealth = 80;
                    int potions = 1;

                    bool isLowOnHealth = health < maxHealth / 4;
                    bool hasPotion = potions > 0;
                    if (isLowOnHealth && hasPotion)
                    {
                        Console.WriteLine("You drink a potion.");
                    }
                    else
                    {
                        Console.WriteLine("You fight on.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Return the answer",
                Prompt = "`CanAfford` takes eight lines to hand back a comparison. Rewrite it with no `if`, returning the comparison itself. It should still print `True`, then `False`.",
                StarterCode = """
                    Console.WriteLine(CanAfford(40, 35));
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
                MustContain = ["gold >= price"],
                MustNotContain = ["if (", "return true", "return false"],
                Hint = "gold >= price is already true or false. Return it, or make the method expression-bodied with =>.",
                Solution = """
                    Console.WriteLine(CanAfford(40, 35));
                    Console.WriteLine(CanAfford(20, 35));

                    bool CanAfford(int gold, int price) => gold >= price;
                    """,
            },
            new Exercise
            {
                Id = "1.15.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Names that say what",
                Prompt = "Rename `a`, `b` and `c` to `potions`, `price` and `totalCost`, everywhere they're used. It should still print `3 potions at 12 gold cost 36 gold.`",
                StarterCode = """
                    int a = 3;
                    int b = 12;
                    int c = a * b;
                    Console.WriteLine($"{a} potions at {b} gold cost {c} gold.");
                    """,
                ExpectedOutput = "3 potions at 12 gold cost 36 gold.",
                MustContain = ["int potions = 3;", "int price = 12;", "int totalCost = potions * price;"],
                MustNotContain = ["int a ", "int b ", "int c "],
                Hint = "Each name appears in its declaration and again later. In a project, Rename everywhere in the Actions menu does all of them at once.",
                Solution = """
                    int potions = 3;
                    int price = 12;
                    int totalCost = potions * price;
                    Console.WriteLine($"{potions} potions at {price} gold cost {totalCost} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.15.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Flatten the nesting",
                Prompt = "Rewrite `EnterDungeon` with guard clauses: check each reason to turn the hero away first, returning straight away, so the method has no `else` at all and the happy ending is the last line. The output must stay the same.",
                StarterCode = """
                    Console.WriteLine(EnterDungeon(12, true, 3));
                    Console.WriteLine(EnterDungeon(8, true, 3));
                    Console.WriteLine(EnterDungeon(12, false, 3));
                    Console.WriteLine(EnterDungeon(12, true, 0));

                    string EnterDungeon(int level, bool hasKey, int torches)
                    {
                        if (level >= 10)
                        {
                            if (hasKey)
                            {
                                if (torches > 0)
                                {
                                    return "The gate opens.";
                                }
                                else
                                {
                                    return "It's too dark to go on.";
                                }
                            }
                            else
                            {
                                return "The gate is locked.";
                            }
                        }
                        else
                        {
                            return "You must be level 10.";
                        }
                    }
                    """,
                ExpectedOutput = "The gate opens.\nYou must be level 10.\nThe gate is locked.\nIt's too dark to go on.",
                MustNotContain = ["else"],
                Hint = "Flip each test: if (level < 10) return the level message. Then if (!hasKey), then if (torches == 0). Whatever's left must be the gate opening.",
                Solution = """
                    Console.WriteLine(EnterDungeon(12, true, 3));
                    Console.WriteLine(EnterDungeon(8, true, 3));
                    Console.WriteLine(EnterDungeon(12, false, 3));
                    Console.WriteLine(EnterDungeon(12, true, 0));

                    string EnterDungeon(int level, bool hasKey, int torches)
                    {
                        if (level < 10)
                        {
                            return "You must be level 10.";
                        }
                        if (!hasKey)
                        {
                            return "The gate is locked.";
                        }
                        if (torches == 0)
                        {
                            return "It's too dark to go on.";
                        }
                        return "The gate opens.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Plain conditions",
                Prompt = "Rename `isNotDead` to `isAlive` (flipping nothing: the hero is alive), and rewrite both conditions without `== true` or `== false`, as `isAlive && !hasKey` and `isAlive && hasKey`. It should still print `You search for the key.`",
                StarterCode = """
                    bool isNotDead = true;
                    bool hasKey = false;

                    if (isNotDead == true && !(hasKey == true))
                    {
                        Console.WriteLine("You search for the key.");
                    }
                    if (!isNotDead == false && hasKey == true)
                    {
                        Console.WriteLine("You open the vault.");
                    }
                    """,
                ExpectedOutput = "You search for the key.",
                MustContain = ["isAlive && !hasKey", "isAlive && hasKey"],
                MustNotContain = ["== true", "== false", "isNotDead"],
                Hint = "isNotDead == true just means isNotDead, which means isAlive. !isNotDead == false means \"not dead\" too. hasKey == true is just hasKey.",
                Solution = """
                    bool isAlive = true;
                    bool hasKey = false;

                    if (isAlive && !hasKey)
                    {
                        Console.WriteLine("You search for the key.");
                    }
                    if (isAlive && hasKey)
                    {
                        Console.WriteLine("You open the vault.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Unpack the formula",
                Prompt = "The damage formula is crammed into the `WriteLine`. Split it into three named steps, `int raw = might + weapon;`, then `int critical` (raw scaled by the critical percent) and `int damage` (critical minus armour, but at least 1), and print `damage`. It should still print `Damage: 37`.",
                StarterCode = """
                    int might = 12;
                    int weapon = 18;
                    int armour = 8;
                    int critPercent = 150;
                    Console.WriteLine($"Damage: {Math.Max(1, (might + weapon) * critPercent / 100 - armour)}");
                    """,
                ExpectedOutput = "Damage: 37",
                MustContain = ["int raw = might + weapon;", "int critical = ", "int damage = ", "{damage}"],
                MustNotContain = ["37"],
                Hint = "Work from the inside of the expression out: the brackets are raw, raw * critPercent / 100 is critical, and Math.Max(1, critical - armour) is damage.",
                Solution = """
                    int might = 12;
                    int weapon = 18;
                    int armour = 8;
                    int critPercent = 150;

                    int raw = might + weapon;
                    int critical = raw * critPercent / 100;
                    int damage = Math.Max(1, critical - armour);
                    Console.WriteLine($"Damage: {damage}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Clean it all up",
                Prompt = """
                    This works, but nobody could tell what it does. A hero levels up at an inn once their XP reaches their level times 45. Clean it up without changing the output:

                    - Rename `x`, `y` and `z` to `level`, `xp` and `isAtInn`.
                    - Rename `F` to `string LevelUpMessage(int level, int xp, bool isAtInn)`.
                    - Name the 45: `const int XpPerLevel = 45;` at the top.
                    - Add an explaining variable, `int xpNeeded = level * XpPerLevel;`.
                    - Use a guard clause for not being at an inn, so there's no `else` and no `== true` anywhere.
                    """,
                StarterCode = """
                    int x = 7;
                    int y = 340;
                    bool z = true;
                    Console.WriteLine(F(x, y, z));
                    Console.WriteLine(F(x, 120, z));
                    Console.WriteLine(F(x, y, false));

                    string F(int a, int b, bool c)
                    {
                        if (c == true)
                        {
                            if (b >= a * 45)
                            {
                                return "Level up!";
                            }
                            else
                            {
                                return $"{a * 45 - b} XP to go.";
                            }
                        }
                        else
                        {
                            return "Find an inn to train.";
                        }
                    }
                    """,
                ExpectedOutput = "Level up!\n195 XP to go.\nFind an inn to train.",
                MustContain = ["const int XpPerLevel = 45;", "string LevelUpMessage(int level, int xp, bool isAtInn)", "int xpNeeded = level * XpPerLevel;"],
                MustNotContain = ["else", "== true", "* 45", "F("],
                Hint = "Start the method with if (!isAtInn) return the inn message. Then work out xpNeeded once, and use it for both the level-up test and the XP still to go.",
                Solution = """
                    const int XpPerLevel = 45;

                    int level = 7;
                    int xp = 340;
                    bool isAtInn = true;
                    Console.WriteLine(LevelUpMessage(level, xp, isAtInn));
                    Console.WriteLine(LevelUpMessage(level, 120, isAtInn));
                    Console.WriteLine(LevelUpMessage(level, xp, false));

                    string LevelUpMessage(int level, int xp, bool isAtInn)
                    {
                        if (!isAtInn)
                        {
                            return "Find an inn to train.";
                        }
                        int xpNeeded = level * XpPerLevel;
                        if (xp >= xpNeeded)
                        {
                            return "Level up!";
                        }
                        return $"{xpNeeded - xp} XP to go.";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.7.d1",
                Prompt = "Someone renamed `hp` to `health` to make the code clearer, but missed one. The compiler says **CS0103**: The name 'hp' does not exist in the current context. It should print `Health: 95`.",
                BrokenCode = """
                    int health = 70;
                    int potionHealing = 25;
                    health += potionHealing;
                    Console.WriteLine($"Health: {hp}");
                    """,
                ExpectedOutput = "Health: 95",
                Hint = "Renaming by hand is easy to get wrong. Rename everywhere, in a project's Actions menu, changes every use at once.",
                Solution = """
                    int health = 70;
                    int potionHealing = 25;
                    health += potionHealing;
                    Console.WriteLine($"Health: {health}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.7.d2",
                Prompt = "A nested `if` was turned into a guard clause, but now everything's backwards. This should print `Bought it. 20 gold left.`, then `Not enough gold.`",
                BrokenCode = """
                    Console.WriteLine(Buy(50, 30));
                    Console.WriteLine(Buy(20, 30));

                    string Buy(int gold, int price)
                    {
                        if (gold >= price)
                        {
                            return "Not enough gold.";
                        }
                        return $"Bought it. {gold - price} gold left.";
                    }
                    """,
                ExpectedOutput = "Bought it. 20 gold left.\nNot enough gold.",
                Hint = "A guard clause tests for the problem, not the happy case. When you move a branch to the top, flip its condition.",
                Solution = """
                    Console.WriteLine(Buy(50, 30));
                    Console.WriteLine(Buy(20, 30));

                    string Buy(int gold, int price)
                    {
                        if (gold < price)
                        {
                            return "Not enough gold.";
                        }
                        return $"Bought it. {gold - price} gold left.";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.7.d3",
                Prompt = "Buying a bigger bag should raise its size, so this should print `Your bag holds 8 potions.` The compiler says **CS0131**: The left-hand side of an assignment must be a variable, property or indexer. A value that can change isn't a constant.",
                BrokenCode = """
                    const int MaxPotions = 5;
                    bool boughtBiggerBag = true;
                    if (boughtBiggerBag)
                    {
                        MaxPotions = 8;
                    }
                    Console.WriteLine($"Your bag holds {MaxPotions} potions.");
                    """,
                ExpectedOutput = "Your bag holds 8 potions.",
                Hint = "Make it an ordinary int variable. Variables are camelCase, so rename it maxPotions everywhere too.",
                Solution = """
                    int maxPotions = 5;
                    bool boughtBiggerBag = true;
                    if (boughtBiggerBag)
                    {
                        maxPotions = 8;
                    }
                    Console.WriteLine($"Your bag holds {maxPotions} potions.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a magic number?",
                null,
                ["A number in the code with no name or explanation, like 14 in level * 14", "A number the compiler works out for you", "A random number", "A constant with a name"],
                0,
                "Give it a name with const, and the code explains itself and has one place to change."),
            new QuizQuestion(
                "Which condition reads best?",
                null,
                ["if (isAlive)", "if (isAlive == true)", "if (!isDead == true)", "if (!(isAlive == false))"],
                0,
                "They all mean the same, but only the first says it plainly. A bool is already true or false."),
            new QuizQuestion(
                "Which comment is most useful?",
                null,
                ["// Rent is due even on market days, so take it after the income.", "// subtract 15 from gold", "// the loop", "// this is a variable"],
                0,
                "Good comments say why. The code already says what."),
            new QuizQuestion(
                "What does readable code cost when the program runs?",
                null,
                ["Nothing: names and constants disappear when it's compiled", "It runs about twice as slowly", "Each extra variable uses a lot of memory", "Constants are slower than numbers"],
                0,
                "Constants are pasted in as values, local names vanish, and the JIT optimises small variables and methods. Clarity is free."),
            new QuizQuestion(
                "How do you simplify this?",
                "if (gold >= price)\n{\n    return true;\n}\nelse\n{\n    return false;\n}",
                ["return gold >= price;", "return true;", "return gold;", "if (gold >= price) return;"],
                0,
                "The comparison is already the bool you want to hand back."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.7.c1", "What is a magic number, and what's the fix?", "An unexplained number in the code, like 14. Give it a name with a constant, such as const int HealthPerLevel = 14;"),
            new RecapCard("1.15.7.c2", "What is an explaining variable?", "A variable that names part of a long condition or formula, such as bool isLowOnHealth = health < maxHealth / 4;"),
            new RecapCard("1.15.7.c3", "How do you avoid deeply nested ifs?", "Use guard clauses: deal with each special case first and return, so the main path reads straight down."),
            new RecapCard("1.15.7.c4", "What makes a good boolean name?", "A positive yes-or-no question, such as isAlive, hasKey or canAfford, tested plainly: if (hasKey), not if (hasKey == true)."),
        ],
    };

    private static LessonContent CommonBeginnerMistakes() => new()
    {
        LessonId = "1.15.8",
        Concept = """
            Everyone who learns to program makes the same handful of mistakes, and most of your bugs this year will be one of them. This lesson is a field guide: each mistake, what it looks like, and the quick fix. When you're stuck, run down the list before anything else.

            It's a mechanic's first checklist: before taking the engine apart, check there's fuel in the tank.

            **Mistakes the compiler catches.** It names them, so read the message and the line:

            - **Spelling and capitals.** `console.WriteLine` is **CS0103**, and `Console.Writeline` is **CS0117**. C# is case-sensitive.
            - **Missing pieces.** A missing `;` is **CS1002**, and a missing `}` is **CS1513**.
            - **Quotes.** Text goes in double quotes. `'Ayla'` is **CS1012**, too many characters in character literal: single quotes hold exactly one `char`.
            - **The wrong type.** `int gold = "50";` is **CS0029**, and `int half = 7.5;` is **CS0266**, because the fraction would be lost.
            - **`=` where `==` was meant.** `if (level = 10)` is **CS0029**: cannot implicitly convert type 'int' to 'bool'. An `if` needs a bool, and `=` assigns.
            - **No value yet.** **CS0165**: use of unassigned local variable, when some path skips the assignment.
            - **No return on some path.** **CS0161**: not all code paths return a value.
            - **A case that runs into the next.** **CS0163**: control cannot fall through from one case label to another. End each case with `break` or `return`.

            **Mistakes the compiler can't catch.** The program runs and gives the wrong answer:

            - **Off by one.** `i <= items.Length` goes one past the end. Indexes run from 0 to Length - 1.
            - **Integer division.** `7 / 2` is 3. Cast one side to `double` before dividing.
            - **Ignoring a result.** `name.ToUpper();` on its own does nothing. Strings never change, so store what the method hands back.
            - **Text plus numbers.** `"Gold: " + 2 + 3` is `Gold: 23`, because once there's text on the left, `+` joins text. Use interpolation, or brackets around the sum.
            - **Capitals in comparisons.** `"Sword" == "sword"` is false. When case shouldn't matter, compare with `StringComparison.OrdinalIgnoreCase` (lesson 1.12.6).
            - **Resetting inside a loop.** A total declared inside the loop starts again on every pass.
            - **A stray `;`** straight after `if` or `while` (warning CS0642).
            - **A loop that never ends**, because nothing inside it moves towards the exit (lesson 1.8.8).

            **Mistakes that crash.** These are exceptions, which unit 4.1 teaches you to handle:

            - **IndexOutOfRangeException**: an index outside the array.
            - **FormatException**: `int.Parse("ten")`. Use `int.TryParse` for anything a person types (lesson 1.5.3).
            - **DivideByZeroException**: an int divided by 0, such as the average of no hits at all.

            **The habit:** when something goes wrong, first ask "which of these is it?" Most of the time, the answer is on this page, and the tools from this unit, the duck, breakpoints and stepping, will show you which.
            """,
        UnderTheHood = """
            **Why C# rejects `if (level = 10)` when C doesn't.** In C, any number can be a condition, and anything that isn't 0 counts as true, so `if (level = 10)` quietly sets `level` and runs the branch. C#'s designers made every condition require a `bool`, which turns that famous bug into a compile error. The one gap left is a bool variable: `if (isBoss = true)` is still legal, which is why it gets warning CS0665 (lesson 1.15.4).

            **Why `"Gold: " + 2 + 3` is `Gold: 23`.** The `+` operator is **left-associative**: it groups from the left, as `("Gold: " + 2) + 3`. The first `+` has a string on one side, so it joins text, giving `Gold: 2`, and the second does the same with 3. In `2 + 3 + " gold"`, the first `+` adds two ints before any text appears, so it's `5 gold`.

            **Why integer division drops the fraction.** When both sides are ints, C# uses integer division, which throws the fraction away, rounding towards zero: `-7 / 2` is -3. The types decide this, not where the answer is stored: `double d = 7 / 2;` divides as ints first, then stores 3.

            **Why only ints crash on zero.** An int has no way to represent infinity, so dividing an int by a variable that holds 0 throws DivideByZeroException. (With a literal `0`, the compiler stops you first: CS0020, division by constant zero.) Doubles follow the IEEE 754 standard, which has infinity and NaN, "not a number", so `7.0 / 0` quietly gives infinity. That can be worse: the bad value travels on, far from where it was made.

            **Earlier is cheaper.** A compile error is the cheapest bug there is: found in seconds, at the exact line. A crash appears only when that path runs. A wrong answer may never be noticed at all. That's why C# turns so many mistakes into errors, and why its warnings deserve reading.
            """,
        Examples =
        [
            new WorkedExample(
                "Text plus numbers",
                """
                int potions = 2;
                int elixirs = 3;
                Console.WriteLine("Bottles: " + potions + elixirs);
                Console.WriteLine("Bottles: " + (potions + elixirs));
                Console.WriteLine($"Bottles: {potions + elixirs}");
                """,
                """
                It prints `Bottles: 23`, then `Bottles: 5` twice.

                - Line 3 groups from the left: `"Bottles: " + potions` is text, `Bottles: 2`, and adding `elixirs` to text joins another `3`.
                - Line 4's brackets make the sum happen first, while both sides are still ints.
                - Line 5 uses interpolation: the expression inside the braces is worked out on its own, so the sum is a sum.

                Interpolation is the clearest of the three, and the one to reach for.
                """),
            new WorkedExample(
                "Capitals in comparisons",
                """
                string typed = "Sword";
                string stocked = "sword";

                Console.WriteLine(typed == stocked);
                Console.WriteLine(string.Equals(typed, stocked, StringComparison.OrdinalIgnoreCase));
                """,
                """
                A player types `Sword` into the shop, and the shop stocks `sword`.

                - `==` compares every character exactly, and `S` isn't `s`, so it prints `False`.
                - `string.Equals` with `StringComparison.OrdinalIgnoreCase` ignores capitals, so it prints `True`.

                Whenever a person types something you compare with your own text, decide whether capitals should matter. They almost never should.
                """),
            new WorkedExample(
                "Three classic traps, avoided",
                """
                int[] hits = [7, 8, 8];
                int total = 0;
                for (int i = 0; i < hits.Length; i++)
                {
                    total += hits[i];
                }
                double average = (double)total / hits.Length;

                string name = "wolf";
                name = name.ToUpper();
                Console.WriteLine($"{name}: average hit {average:F2}");
                """,
                """
                It prints `WOLF: average hit 7.67`. Three common mistakes would each have broken it:

                - `i <= hits.Length` would crash with IndexOutOfRangeException on the last pass. `<` stops at index 2.
                - Without `(double)`, `23 / 3` would be integer division, and the average would be 7.
                - Without `name = `, `ToUpper` would make a capital copy and throw it away, and it would print `wolf`.

                Try making each mistake on purpose, one at a time, and see what each one looks like. Recognising a mistake by its effect is half of fixing it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Level " + 1 + 1);
                """,
                "What does this print?",
                ["Level 11", "Level 2", "Level 1 1", "An error"],
                0,
                "\"Level \" + 1 is text, and adding 1 to text joins another 1."),
            new PredictQuestion(
                """
                Console.WriteLine(1 + 1 + " levels");
                """,
                "What does this print?",
                ["2 levels", "11 levels", "1 + 1 levels", "An error"],
                0,
                "It groups from the left. 1 + 1 is two ints, so it's 2, and only then is the text joined on."),
            new PredictQuestion(
                """
                int gold = 10;
                int share = gold / 4;
                Console.WriteLine(share * 4);
                """,
                "Four companions split the gold. What does this print?",
                ["8", "10", "10.0", "2.5"],
                0,
                "10 / 4 is integer division, which gives 2. Each share is 2, so 2 gold has gone missing."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Three compile errors",
                Prompt = "The compiler reports **CS1012**, **CS1002** and **CS0103**. Fix all three so it prints `Ayla has 25 gold.`",
                StarterCode = """
                    string name = 'Ayla';
                    int gold = 25
                    console.WriteLine($"{name} has {gold} gold.");
                    """,
                ExpectedOutput = "Ayla has 25 gold.",
                Hint = "Text needs double quotes, every statement ends with ;, and Console starts with a capital C.",
                Solution = """
                    string name = "Ayla";
                    int gold = 25;
                    Console.WriteLine($"{name} has {gold} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.15.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Gold plus gold",
                Prompt = "The chest holds 50 gold and the purse 25, so this should print `Total gold: 75`. It prints `Total gold: 5025`. Fix it so C# adds the numbers.",
                StarterCode = """
                    int chest = 50;
                    int purse = 25;
                    Console.WriteLine("Total gold: " + chest + purse);
                    """,
                ExpectedOutput = "Total gold: 75",
                MustNotContain = ["75"],
                Hint = "Once there's text on the left, + joins text. Put the sum in brackets, or use interpolation: $\"Total gold: {chest + purse}\".",
                Solution = """
                    int chest = 50;
                    int purse = 25;
                    Console.WriteLine($"Total gold: {chest + purse}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.8.e3",
                Tier = ExerciseTier.Core,
                Title = "No value yet",
                Prompt = "A normal hit does 15 damage and a critical hit does 30. The compiler says **CS0165**: Use of unassigned local variable 'damage', because when the hit isn't critical, nothing gives `damage` a value. Give it the normal value from the start, so this prints `Damage: 30`.",
                StarterCode = """
                    int damage;
                    bool isCritical = true;
                    if (isCritical)
                    {
                        damage = 30;
                    }
                    Console.WriteLine($"Damage: {damage}");
                    """,
                ExpectedOutput = "Damage: 30",
                MustContain = ["15"],
                Hint = "Declare it with the normal hit's value: int damage = 15; The if then replaces it when the hit is critical.",
                Solution = """
                    int damage = 15;
                    bool isCritical = true;
                    if (isCritical)
                    {
                        damage = 30;
                    }
                    Console.WriteLine($"Damage: {damage}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Test, don't assign",
                Prompt = "The compiler says **CS0029**: Cannot implicitly convert type 'int' to 'bool'. Fix the condition so this prints `You can choose your first talent.`",
                StarterCode = """
                    int level = 10;
                    if (level = 10)
                    {
                        Console.WriteLine("You can choose your first talent.");
                    }
                    """,
                ExpectedOutput = "You can choose your first talent.",
                MustContain = ["level == 10"],
                Hint = "One = stores a value. Two compare.",
                Solution = """
                    int level = 10;
                    if (level == 10)
                    {
                        Console.WriteLine("You can choose your first talent.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Every path returns",
                Prompt = "More than half health is `Healthy`, more than a fifth is `Wounded`, and anything less is `Near death`. The compiler says **CS0161**: 'Describe(int, int)': not all code paths return a value. Fix it so it prints `Healthy`, `Wounded` and `Near death`.",
                StarterCode = """
                    Console.WriteLine(Describe(80, 90));
                    Console.WriteLine(Describe(40, 90));
                    Console.WriteLine(Describe(10, 90));

                    string Describe(int health, int maxHealth)
                    {
                        if (health * 2 > maxHealth)
                        {
                            return "Healthy";
                        }
                        else if (health * 5 > maxHealth)
                        {
                            return "Wounded";
                        }
                    }
                    """,
                ExpectedOutput = "Healthy\nWounded\nNear death",
                Hint = "When both tests are false, the method reaches its closing brace with nothing to hand back. What should it return then?",
                Solution = """
                    Console.WriteLine(Describe(80, 90));
                    Console.WriteLine(Describe(40, 90));
                    Console.WriteLine(Describe(10, 90));

                    string Describe(int health, int maxHealth)
                    {
                        if (health * 2 > maxHealth)
                        {
                            return "Healthy";
                        }
                        else if (health * 5 > maxHealth)
                        {
                            return "Wounded";
                        }
                        return "Near death";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "No falling through",
                Prompt = "The compiler says **CS0163**: Control cannot fall through from one case label ('case 3:') to another. Fix the `switch` so it prints:\n\n```\n3-star quest: a rare gem\n2-star quest: a silver ring\n1-star quest: a copper coin\n```",
                StarterCode = """
                    for (int stars = 3; stars >= 1; stars--)
                    {
                        Console.WriteLine($"{stars}-star quest: {Reward(stars)}");
                    }

                    string Reward(int stars)
                    {
                        string reward;
                        switch (stars)
                        {
                            case 3:
                                reward = "a rare gem";
                            case 2:
                                reward = "a silver ring";
                                break;
                            default:
                                reward = "a copper coin";
                                break;
                        }
                        return reward;
                    }
                    """,
                ExpectedOutput = "3-star quest: a rare gem\n2-star quest: a silver ring\n1-star quest: a copper coin",
                Hint = "In C#, every case section must end with a jump out, such as break. Look at the end of case 3.",
                Solution = """
                    for (int stars = 3; stars >= 1; stars--)
                    {
                        Console.WriteLine($"{stars}-star quest: {Reward(stars)}");
                    }

                    string Reward(int stars)
                    {
                        string reward;
                        switch (stars)
                        {
                            case 3:
                                reward = "a rare gem";
                                break;
                            case 2:
                                reward = "a silver ring";
                                break;
                            default:
                                reward = "a copper coin";
                                break;
                        }
                        return reward;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Commands in any case",
                Prompt = """
                    The player types three commands: `Attack`, `DEFEND` and `flee`. Commands should work whatever the capitals, so this should print:

                    ```
                    You swing your sword.
                    You raise your shield.
                    You run for the trees.
                    ```

                    Fix it by changing only how `command` is read, so every comparison below still works.
                    """,
                StarterCode = """
                    for (int i = 0; i < 3; i++)
                    {
                        string command = Console.ReadLine() ?? "";
                        if (command == "attack")
                        {
                            Console.WriteLine("You swing your sword.");
                        }
                        else if (command == "defend")
                        {
                            Console.WriteLine("You raise your shield.");
                        }
                        else if (command == "flee")
                        {
                            Console.WriteLine("You run for the trees.");
                        }
                        else
                        {
                            Console.WriteLine($"Unknown command: {command}");
                        }
                    }
                    """,
                Input = ["Attack", "DEFEND", "flee"],
                ExpectedOutput = "You swing your sword.\nYou raise your shield.\nYou run for the trees.",
                MustContain = ["command == \"attack\""],
                Hint = "Turn whatever was typed into lower case as soon as it's read, with ToLowerInvariant (lesson 1.12.7). Then the lower-case comparisons match.",
                Solution = """
                    for (int i = 0; i < 3; i++)
                    {
                        string command = (Console.ReadLine() ?? "").ToLowerInvariant();
                        if (command == "attack")
                        {
                            Console.WriteLine("You swing your sword.");
                        }
                        else if (command == "defend")
                        {
                            Console.WriteLine("You raise your shield.");
                        }
                        else if (command == "flee")
                        {
                            Console.WriteLine("You run for the trees.");
                        }
                        else
                        {
                            Console.WriteLine($"Unknown command: {command}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Five mistakes",
                Prompt = """
                    This party report has five of the mistakes from this lesson: one the compiler catches, one that crashes, and three that just give wrong answers. Fix them all, so it prints:

                    ```
                    Ayla is level 7
                    Bram is level 12
                    Cora is level 9
                    Average level: 9.3
                    Party: THE EMBER WARDENS
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cora"];
                    int[] levels = [7, 12, 9];

                    int total = 0;
                    for (int i = 0; i <= names.Length; i++)
                    {
                        total = levels[i];
                        Console.WriteLine(names[i] + " is level " + levels[i]);
                    }
                    double average = total / names.Length;
                    Console.WriteLine("Average level: " + average.ToString("F1"));
                    string title = "the ember wardens";
                    title.ToUpper();
                    console.WriteLine("Party: " + title);
                    """,
                ExpectedOutput = "Ayla is level 7\nBram is level 12\nCora is level 9\nAverage level: 9.3\nParty: THE EMBER WARDENS",
                MustNotContain = ["9.3", "THE EMBER"],
                Hint = "Fix the compile error first, so it runs. Then the crash: which index doesn't exist? Then check the total after the loop, the division, and what happens to ToUpper's result.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cora"];
                    int[] levels = [7, 12, 9];

                    int total = 0;
                    for (int i = 0; i < names.Length; i++)
                    {
                        total += levels[i];
                        Console.WriteLine(names[i] + " is level " + levels[i]);
                    }
                    double average = (double)total / names.Length;
                    Console.WriteLine("Average level: " + average.ToString("F1"));
                    string title = "the ember wardens";
                    title = title.ToUpper();
                    Console.WriteLine("Party: " + title);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.8.d1",
                Prompt = "Before the first fight there are no hits yet, so this should print `No hits yet.` Instead it crashes with `System.DivideByZeroException: Attempted to divide by zero.` Add a guard for the empty array.",
                BrokenCode = """
                    int[] hits = [];
                    int total = 0;
                    foreach (int hit in hits)
                    {
                        total += hit;
                    }
                    Console.WriteLine($"Average hit: {total / hits.Length}");
                    """,
                ExpectedOutput = "No hits yet.",
                Hint = "hits.Length is 0, and an int can't be divided by 0. Check for the empty array first, and only work out the average in the else.",
                Solution = """
                    int[] hits = [];
                    if (hits.Length == 0)
                    {
                        Console.WriteLine("No hits yet.");
                    }
                    else
                    {
                        int total = 0;
                        foreach (int hit in hits)
                        {
                            total += hit;
                        }
                        Console.WriteLine($"Average hit: {total / hits.Length}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.8.d2",
                Prompt = "The innkeeper's greeting should print `Welcome to the Gilded Kettle, Ayla!`, but it prints `{name}` instead of the name.",
                BrokenCode = """
                    string greeting = "Welcome to the Gilded Kettle, {name}!";
                    string name = "Ayla";
                    greeting.Replace("{name}", name);
                    Console.WriteLine(greeting);
                    """,
                ExpectedOutput = "Welcome to the Gilded Kettle, Ayla!",
                Hint = "Replace hands back a new string. The original never changes. Where does the new one go?",
                Solution = """
                    string greeting = "Welcome to the Gilded Kettle, {name}!";
                    string name = "Ayla";
                    greeting = greeting.Replace("{name}", name);
                    Console.WriteLine(greeting);
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.8.d3",
                Prompt = "The player types `y`, so this should open the chest. The compiler says **CS0019**: Operator '==' cannot be applied to operands of type 'string' and 'char'.",
                BrokenCode = """
                    Console.WriteLine("Open the chest? (y/n)");
                    string answer = Console.ReadLine() ?? "";
                    if (answer == 'y')
                    {
                        Console.WriteLine("You find 30 gold.");
                    }
                    else
                    {
                        Console.WriteLine("You leave it shut.");
                    }
                    """,
                Input = ["y"],
                ExpectedOutput = "Open the chest? (y/n)\nYou find 30 gold.",
                Hint = "ReadLine gives a string, and 'y' is a char. Compare with the string \"y\" instead.",
                Solution = """
                    Console.WriteLine("Open the chest? (y/n)");
                    string answer = Console.ReadLine() ?? "";
                    if (answer == "y")
                    {
                        Console.WriteLine("You find 30 gold.");
                    }
                    else
                    {
                        Console.WriteLine("You leave it shut.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(\"Gold: \" + 2 + 3);",
                ["Gold: 23", "Gold: 5", "Gold: 2 3", "An error"],
                0,
                "+ groups from the left. \"Gold: \" + 2 is text, so the 3 is joined on as text too."),
            new QuizQuestion(
                "Which error means a variable might not have a value yet?",
                null,
                ["CS0165", "CS0103", "CS1002", "CS0161"],
                0,
                "CS0165, use of unassigned local variable, appears when some path reaches the use without assigning it first."),
            new QuizQuestion(
                "What does this print?",
                "string title = \"sword\";\ntitle.ToUpper();\nConsole.WriteLine(title);",
                ["sword", "SWORD", "Sword", "An error"],
                0,
                "ToUpper makes a new string and the code throws it away. title never changes."),
            new QuizQuestion(
                "A loop with `i <= items.Length` crashes. With what?",
                null,
                ["IndexOutOfRangeException", "DivideByZeroException", "FormatException", "CS0165"],
                0,
                "On the last pass, i equals Length, which is one past the last index."),
            new QuizQuestion(
                "Why is `if (level = 10)` an error in C#?",
                null,
                ["level = 10 assigns and gives an int, but an if needs a bool", "10 is too big for an if", "Conditions can't use variables", "It's only a warning"],
                0,
                "C# requires a bool condition, so a mistaken = becomes CS0029 instead of a silent bug."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.8.c1", "Why does \"Gold: \" + 2 + 3 print Gold: 23?", "+ groups from the left, and once one side is text it joins text. Use $\"Gold: {2 + 3}\" or brackets for the sum."),
            new RecapCard("1.15.8.c2", "What do CS0165 and CS0161 mean?", "CS0165: a variable is used before every path has given it a value. CS0161: a method can reach its end without returning a value."),
            new RecapCard("1.15.8.c3", "What does CS0163 mean?", "A switch case runs into the next one. End every case section with break or return."),
            new RecapCard("1.15.8.c4", "A loop crashes with IndexOutOfRangeException. What do you check first?", "The condition: it should be i < array.Length, because indexes run from 0 to Length - 1."),
        ],
    };
}
