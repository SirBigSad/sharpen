namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.15, Problem solving: breaking problems down, planning them, reading code as the computer runs it, and debugging.</summary>
internal static class Unit_1_15
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        BreakingProblemsDown(),
        Pseudocode(),
        TracingCodeByHand(),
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
}
