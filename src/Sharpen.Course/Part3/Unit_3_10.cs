namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 3.10, Functional programming in C#: the habits of functional programming, one idea a lesson. Pure functions
/// whose answers depend only on their parameters; immutable data changed by making new values with with; higher-order
/// functions that take or give back functions; joining functions with a Then of your own; pipelines of steps run one
/// after another; an Option type of your own, written as a union of records as in unit 2.18; Map and Bind to chain
/// options and results; and when the functional style helps and when a plain loop is better, ending with Emberfall's
/// damage pipeline. It's for someone who has finished Parts 1 and 2 and units 3.1 to 3.9. No program relies on a
/// dictionary's order or on randomness, so every program prints the same thing on every run.
/// </summary>
internal static class Unit_3_10
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        PureFunctions(),
        ImmutableDataInPractice(),
        HigherOrderFunctions(),
        FunctionComposition(),
        Pipelines(),
        OptionAValueOrNone(),
        ChainingWithMapAndBind(),
        WhenFunctionalStyleHelps(),
        ProjectTheDamagePipeline(),
    ];

    private static LessonContent PureFunctions() => new()
    {
        LessonId = "3.10.1",
        Concept = """
            Every rule in Emberfall comes down to a calculation: how much damage a blow does, what a sword costs, how much XP a kill is worth. This unit is about writing those the way **functional programming** does: a way of writing programs mostly from pure functions and values that don't change, joined together into bigger functions. C# isn't only a functional language. It mixes styles, and most of what you've written so far is the other kind. This unit teaches its functional habits one at a time, starting with the most important.

            A **pure function** is a function whose result depends only on its parameters, and which changes nothing outside itself. Give it the same arguments and it gives the same answer, every time, with no **side effect** (lesson 2.5.3) anywhere.

            **Why you'd want it.** A damage formula that gave 14 for a blow, and 15 for the same blow a moment later, couldn't be trusted, checked or balanced. A pure one can be called from the combat screen, the shop's preview and a test, in any order and as often as you like, and it always agrees with itself.

            Think of the price board on the inn's wall: a room is 1 gold, a meal 2. Everyone who reads it gets the same price. Asking the innkeeper is different: his price depends on his mood, the hour, and how busy the day has been.

            **The smallest program:**

            ```
            Console.WriteLine(Damage(9, 4));
            Console.WriteLine(Damage(9, 4));
            Console.WriteLine(Damage(3, 10));

            int Damage(int might, int armour) => Math.Max(1, might * 2 - armour);
            ```

            ```text
            14
            14
            1
            ```

            **Piece by piece:**

            - Damage uses nothing but its two parameters, and Math.Max, which is pure too.
            - It changes nothing. It doesn't print, and it doesn't touch any variable outside it. It gives back its answer, and the caller decides what to do with it.
            - Called twice with 9 and 4, it gives 14 both times. It always will.

            **Two tests.** A function is pure when both are true:

            1. The same arguments always give the same answer.
            2. Calling it changes nothing you could see from outside: no output, and no variable, object or list outside it changed.

            **What spoils it.** Reading anything outside that can change, and changing anything outside:

            ```
            int difficulty = 2;

            int FoeHit(int power) => power * difficulty;   // reads a variable that can change
            string Greeting() => DateTime.Now.Hour < 12 ? "Good morning." : "Good evening.";   // reads the clock

            void Strike(Hero hero, int damage)
            {
                hero.Health -= damage;                       // changes the hero it was handed
                Console.WriteLine($"{hero.Name} is hit.");   // prints
            }
            ```

            What the player types with Console.ReadLine, and a roll of the dice, are outside inputs too.

            **Making it pure.** Hand in what it reads, as parameters. Hand back what it would change, and let the caller store it or print it:

            ```
            int FoeHit(int power, int difficulty) => power * difficulty;
            int HealthAfter(int health, int damage) => Math.Max(0, health - damage);
            string HitLine(string name, int damage) => $"{name} takes {damage} damage.";
            ```

            The caller now writes `hero.Health = HealthAfter(hero.Health, 12);` and `Console.WriteLine(HitLine(hero.Name, 12));`. The changing and the printing still happen, but in one place you can see, not hidden inside a rule.

            **A little help.** A static lambda (lesson 3.6.8) can't use the local variables around it, so it can't secretly read one of those: `Func<int, int> hit = static power => power * difficulty;` doesn't compile. Beyond that, the compiler doesn't check purity. It's a habit you keep.

            **The rules:**

            1. A pure function gets everything it needs from its parameters.
            2. It gives back its answer and changes nothing outside itself: no printing, and no changing what it was handed.
            3. The same arguments give the same answer, every time.
            4. To make a function pure, hand in what it reads and hand back what it would change.
            5. Do the printing and the storing in the code that calls it.

            **Common mistakes:**

            - Printing inside a rule. Then every caller gets the line, even one that only wanted the number.
            - Reading a variable from outside that changes. There's no error: the answers just drift.
            - Changing a list or object you were handed, such as `items.Add(item)` inside a method that should give back a fuller bag. The caller's own list changes too. Give back a new list instead: `[.. items, item]`.
            - Calling a pure function on a line of its own: `HealthAfter(40, 12);` changes nothing. Keep its answer.
            - A static lambda that uses an outside variable: **CS8820**, A static anonymous function cannot contain a reference to 'difficulty'.
            """,
        UnderTheHood = """
            **Nothing checks it.** The compiler doesn't know which methods are pure, and no error says "this method prints". Purity is a habit, and a method's name and parameters are how you show it. A method whose name asks a question, such as CanAfford, should answer and do nothing else (lesson 2.5.3).

            **.NET's own.** Math.Max, Math.Round and a string's Trim and Replace are pure. A string is immutable (lesson 1.9.6), so its methods give you a new string and leave the old one alone. Console.WriteLine, Console.ReadLine, and a list's Add and Sort aren't. LINQ's Where and Select never change their source (unit 3.8).

            **Lambdas in queries.** A lambda you hand to Where or Select should be pure. Deferred execution (lesson 3.8.9) runs it when the query is walked, not where it's written, and walking a query twice (lesson 3.9.11) runs it twice. A lambda that counts or prints would do it at a time you didn't expect, and as often as the query is walked.

            **Remembering answers.** Because the same arguments always give the same answer, a pure function's answers can be kept, in a dictionary for example, and looked up next time instead of being worked out again. That's only safe when the function is pure.

            **Inside doesn't count.** A pure function can still use local variables, and change them as it works: nothing outside sees them. Lesson 3.10.8 comes back to this.

            **Tests.** Unit 4.4 writes tests: small programs that check your code. Testing a pure function needs nothing set up first. Call it, and check the answer.
            """,
        Words =
        [
            new GlossaryWord("functional programming", "A way of writing programs mostly from pure functions and values that don't change, joined together into bigger functions."),
        ],
        Examples =
        [
            new WorkedExample(
                "The same blow, the same damage",
                """
                Console.WriteLine($"Ayla's sword on a wolf: {Damage(9, 4)}");
                Console.WriteLine($"The same blow again: {Damage(9, 4)}");
                Console.WriteLine($"Bram's fist on a knight: {Damage(3, 10)}");

                int Damage(int might, int armour) => Math.Max(1, might * 2 - armour);
                """,
                """
                This prints:

                ```text
                Ayla's sword on a wolf: 14
                The same blow again: 14
                Bram's fist on a knight: 1
                ```

                Damage is a pure function. The first line hands it a might of 9 and an armour of 4: 9 × 2 − 4 is 14, and Math.Max(1, 14) is 14. The second line hands it the same two numbers, so it gives back the same 14. Nothing it uses could have changed in between, because it uses nothing but its parameters.

                The third line shows the rule's floor: 3 × 2 − 10 is −4, and Math.Max(1, −4) is 1, so every blow does at least 1 damage.

                Damage prints nothing. Each line at the top decides what to say about the number, and Damage doesn't need to know.

                **Try this:** add a line for Cole, with a might of 12, on a ghoul with an armour of 6. Work out the number before you run it.
                """),
            new WorkedExample(
                "Returning instead of printing",
                """
                Hero ayla = new Hero("Ayla", 40);

                ayla.Health = HealthAfter(ayla.Health, 12);
                Console.WriteLine(HitLine(ayla.Name, 12, ayla.Health));

                ayla.Health = HealthAfter(ayla.Health, 35);
                Console.WriteLine(HitLine(ayla.Name, 35, ayla.Health));

                int HealthAfter(int health, int damage) => Math.Max(0, health - damage);

                string HitLine(string name, int damage, int health) => $"{name} takes {damage} damage. {health} health left.";

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; set; } = health;
                }
                """,
                """
                This prints:

                ```text
                Ayla takes 12 damage. 28 health left.
                Ayla takes 35 damage. 0 health left.
                ```

                A method like Strike, from the Concept, does three jobs at once: it works out the new health, changes the hero, and prints. Here those jobs are pulled apart.

                HealthAfter works out the health after a blow, never below 0. It's handed the health and the damage, and hands back a number: 40 − 12 is 28, and later 28 − 35 is −7, which Math.Max turns into 0.

                HitLine works out the words, and hands them back as a string.

                The top-level code is the only place that changes anything: it stores HealthAfter's answer in ayla.Health, and prints HitLine's line. So when you read a rule, you know it changes nothing, and when you look for what changed the hero, there's one place to look.

                **Try this:** add a third blow of 5. HealthAfter keeps the health at 0, and the line says so.
                """),
            new WorkedExample(
                "A hidden input",
                """
                int difficulty = 1;
                Console.WriteLine($"Wolf bite: {FoeHit(8)}");

                difficulty = 2;
                Console.WriteLine($"Wolf bite: {FoeHit(8)}");

                Console.WriteLine($"On normal: {FoeHitAt(8, 1)}");
                Console.WriteLine($"On hard: {FoeHitAt(8, 2)}");

                int FoeHit(int power) => power * difficulty;

                int FoeHitAt(int power, int hardness) => power * hardness;
                """,
                """
                This prints:

                ```text
                Wolf bite: 8
                Wolf bite: 16
                On normal: 8
                On hard: 16
                ```

                FoeHit is called twice with the same argument, 8, and gives two different answers. It reads difficulty, a variable from outside it, and the top-level code changed that variable between the calls. Nothing in the call `FoeHit(8)` tells you which answer you'll get: you'd have to know what difficulty holds at that moment.

                FoeHitAt is the pure version. The difficulty is a parameter, so each call says exactly what it means. `FoeHitAt(8, 2)` is 16 wherever and whenever it's called.

                The program still has a difficulty setting. It just hands it in, instead of the function reaching out for it.

                **Try this:** add `difficulty = 3;` before the last two lines. FoeHit would now give 24, but FoeHitAt's lines don't change at all.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int bonus = 2;
                Console.WriteLine(Hit(10));
                bonus = 5;
                Console.WriteLine(Hit(10));

                int Hit(int power) => power + bonus;
                """,
                "What does this print?",
                ["12, then 15", "12, then 12", "15, then 15", "It doesn't compile: Hit can't use bonus"],
                0,
                "Hit reads bonus, a variable outside it. A local function can do that (lesson 1.13.6), and it sees the latest value. So the same call, Hit(10), gives 12 the first time and 15 the second. That's why Hit isn't pure."),
            new PredictQuestion(
                """
                List<string> bag = ["rope"];
                List<string> packed = Pack(bag, "torch");
                Console.WriteLine($"{bag.Count} {packed.Count}");

                List<string> Pack(List<string> items, string item)
                {
                    items.Add(item);
                    return items;
                }
                """,
                "What does this print?",
                ["2 2", "1 2", "1 1", "2 1"],
                0,
                "Pack adds to the list it was handed, and hands the same list back. bag and packed are two names for one list (lesson 2.5.2), so both counts are 2. Changing the caller's list is a side effect, so Pack isn't pure."),
            new PredictQuestion(
                """
                List<string> bag = ["rope"];
                List<string> packed = Pack(bag, "torch");
                Console.WriteLine($"{bag.Count} {packed.Count}");

                List<string> Pack(List<string> items, string item) => [.. items, item];
                """,
                "What does this print?",
                ["1 2", "2 2", "1 1", "It doesn't compile: a collection expression can't hold a list"],
                0,
                "The collection expression makes a brand-new list: every item of items, spread in, then the new item. bag is left as it was, with 1 item, and packed has 2. This Pack is pure."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.10.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A pure potion",
                Prompt = """
                    Write a pure function `int Heal(int health, int amount, int max)` that gives back the health after a potion: health plus amount, but never more than max. Use Math.Min.

                    Call it three times, with 30, 25 and 100, then 80, 25 and 100, then 30, 25 and 100 again, and print:

                    ```text
                    Potion at 30: 55
                    Potion at 80: 100
                    Potion at 30 again: 55
                    ```
                    """,
                ExpectedOutput = "Potion at 30: 55\nPotion at 80: 100\nPotion at 30 again: 55",
                MustContain = ["int Heal(int health, int amount, int max)", "Math.Min("],
                MustNotContain = ["30: 55", "80: 100", "again: 55"],
                Hint = "Copy the shape of Damage from the first example: one line with =>. Math.Min(max, health + amount) gives back whichever is smaller.",
                Solution = """
                    Console.WriteLine($"Potion at 30: {Heal(30, 25, 100)}");
                    Console.WriteLine($"Potion at 80: {Heal(80, 25, 100)}");
                    Console.WriteLine($"Potion at 30 again: {Heal(30, 25, 100)}");

                    int Heal(int health, int amount, int max) => Math.Min(max, health + amount);
                    """,
            },
            new Exercise
            {
                Id = "3.10.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Hand back the line",
                Prompt = """
                    Report prints its own line, so code that only wants the text can't have it. Change it into a pure function, `string Report(string name, int gold)`, that gives back the line, and print each line at the top with `Console.WriteLine(Report(...))`. It should still print:

                    ```text
                    Ayla carries 120 gold.
                    Bram carries 45 gold.
                    ```
                    """,
                StarterCode = """
                    Report("Ayla", 120);
                    Report("Bram", 45);

                    void Report(string name, int gold)
                    {
                        Console.WriteLine($"{name} carries {gold} gold.");
                    }
                    """,
                ExpectedOutput = "Ayla carries 120 gold.\nBram carries 45 gold.",
                MustContain = ["string Report(string name, int gold)", "Console.WriteLine(Report("],
                MustNotContain = ["void Report"],
                Hint = "A method that gives back a string can be one line with => and an interpolated string. The WriteLine moves out of Report and into the two calls.",
                Solution = """
                    Console.WriteLine(Report("Ayla", 120));
                    Console.WriteLine(Report("Bram", 45));

                    string Report(string name, int gold) => $"{name} carries {gold} gold.";
                    """,
            },
            new Exercise
            {
                Id = "3.10.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The fletcher's price",
                Prompt = """
                    Write a pure function `int Price(int each, int count)` that gives back each × count, with 10 per cent off when buying 5 or more: `each * count * 9 / 10`, using integer division.

                    Print the price of 1, 5 and 10 arrows at 2 gold each:

                    ```text
                    1 arrow: 2 gold
                    5 arrows: 9 gold
                    10 arrows: 18 gold
                    ```
                    """,
                ExpectedOutput = "1 arrow: 2 gold\n5 arrows: 9 gold\n10 arrows: 18 gold",
                MustContain = ["int Price(int each, int count)"],
                MustNotContain = [": 2 gold", "9 gold", "18 gold"],
                Hint = "The conditional operator (lesson 1.12.1) picks between the two sums: count >= 5 ? each * count * 9 / 10 : each * count. Multiply before you divide, so 90 / 10 is 9.",
                Solution = """
                    Console.WriteLine($"1 arrow: {Price(2, 1)} gold");
                    Console.WriteLine($"5 arrows: {Price(2, 5)} gold");
                    Console.WriteLine($"10 arrows: {Price(2, 10)} gold");

                    int Price(int each, int count) => count >= 5 ? each * count * 9 / 10 : each * count;
                    """,
            },
            new Exercise
            {
                Id = "3.10.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Hand in what it reads",
                Prompt = """
                    Toll reads tollPerHead, a variable outside it, so the same party of 3 gets two different answers. Make Toll pure: give it a second parameter, `int Toll(int heads, int perHead)`, take the tollPerHead variable away, and pass 2 in the first call and 5 in the second. It should still print:

                    ```text
                    Party of 3: 6 gold
                    Party of 3 at night: 15 gold
                    ```
                    """,
                StarterCode = """
                    int tollPerHead = 2;
                    Console.WriteLine($"Party of 3: {Toll(3)} gold");

                    tollPerHead = 5;
                    Console.WriteLine($"Party of 3 at night: {Toll(3)} gold");

                    int Toll(int heads) => heads * tollPerHead;
                    """,
                ExpectedOutput = "Party of 3: 6 gold\nParty of 3 at night: 15 gold",
                MustContain = ["int Toll(int heads, int perHead)"],
                MustNotContain = ["tollPerHead"],
                Hint = "Whatever a function reads from outside becomes a parameter. The first call becomes Toll(3, 2), and the variable has nothing left to do.",
                Solution = """
                    Console.WriteLine($"Party of 3: {Toll(3, 2)} gold");
                    Console.WriteLine($"Party of 3 at night: {Toll(3, 5)} gold");

                    int Toll(int heads, int perHead) => heads * perHead;
                    """,
            },
            new Exercise
            {
                Id = "3.10.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: health in words",
                Prompt = """
                    Without looking back, write a pure function `string HealthWord(int health, int max)` that gives back:

                    - `unhurt` when health is max;
                    - `wounded` when health is at least half of max (`health * 2 >= max`);
                    - `badly hurt` when it's above 0;
                    - `down` otherwise.

                    Then loop over `int[] healths = [90, 60, 20, 0];` with foreach, and print each against a max of 90:

                    ```text
                    90/90: unhurt
                    60/90: wounded
                    20/90: badly hurt
                    0/90: down
                    ```
                    """,
                ExpectedOutput = "90/90: unhurt\n60/90: wounded\n20/90: badly hurt\n0/90: down",
                MustContain = ["string HealthWord(int health, int max)", "foreach ("],
                MustNotContain = ["90/90", "60/90", "20/90"],
                Hint = "Check from the top: full health first, then half or more, then above 0. Each check returns, so the ones below it only run when it didn't match.",
                Solution = """
                    int[] healths = [90, 60, 20, 0];
                    foreach (int left in healths)
                    {
                        Console.WriteLine($"{left}/90: {HealthWord(left, 90)}");
                    }

                    string HealthWord(int health, int max)
                    {
                        if (health == max)
                        {
                            return "unhurt";
                        }

                        if (health * 2 >= max)
                        {
                            return "wounded";
                        }

                        return health > 0 ? "badly hurt" : "down";
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A fuller bag, not a changed one",
                Prompt = """
                    Pack adds the lantern to the list it was handed, so the "before" line shows the lantern too. Make Pack pure: give back a new list, with a collection expression and a spread, and leave the handed-in list alone. It should print:

                    ```text
                    Before: rope, torch
                    After: rope, torch, lantern
                    ```
                    """,
                StarterCode = """
                    List<string> bag = ["rope", "torch"];
                    List<string> packed = Pack(bag, "lantern");

                    Console.WriteLine($"Before: {string.Join(", ", bag)}");
                    Console.WriteLine($"After: {string.Join(", ", packed)}");

                    List<string> Pack(List<string> items, string item)
                    {
                        items.Add(item);
                        return items;
                    }
                    """,
                ExpectedOutput = "Before: rope, torch\nAfter: rope, torch, lantern",
                MustContain = ["List<string> Pack(List<string> items, string item)", "[.."],
                MustNotContain = [".Add("],
                Hint = "A collection expression with a spread makes a brand-new list: [.. items, item] holds every item of items, then the new one. The handed-in list is never touched.",
                Solution = """
                    List<string> bag = ["rope", "torch"];
                    List<string> packed = Pack(bag, "lantern");

                    Console.WriteLine($"Before: {string.Join(", ", bag)}");
                    Console.WriteLine($"After: {string.Join(", ", packed)}");

                    List<string> Pack(List<string> items, string item) => [.. items, item];
                    """,
            },
            new Exercise
            {
                Id = "3.10.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "XP for every foe",
                Prompt = """
                    Write a pure function `int XpFor(int foeLevel, int heroLevel)`: a foe 3 or more levels below the hero is worth foeLevel × 6 XP, and any other foe foeLevel × 12.

                    For a level 5 hero, kept in a const called HeroLevel, use a for loop over foe levels 1 to 5. Print each foe's XP and add it to a total, then print the total:

                    ```text
                    Level 1 foe: 6 XP
                    Level 2 foe: 12 XP
                    Level 3 foe: 36 XP
                    Level 4 foe: 48 XP
                    Level 5 foe: 60 XP
                    Total: 162 XP
                    ```
                    """,
                ExpectedOutput = "Level 1 foe: 6 XP\nLevel 2 foe: 12 XP\nLevel 3 foe: 36 XP\nLevel 4 foe: 48 XP\nLevel 5 foe: 60 XP\nTotal: 162 XP",
                MustContain = ["int XpFor(int foeLevel, int heroLevel)", "for ("],
                MustNotContain = ["162", "36 XP", "60 XP"],
                Hint = "The conditional operator picks the amount: heroLevel - foeLevel >= 3 ? foeLevel * 6 : foeLevel * 12. In the loop, keep XpFor's answer in a variable, print it and add it to the total: the function only answers, and the loop does the adding.",
                Solution = """
                    const int HeroLevel = 5;
                    int total = 0;

                    for (int level = 1; level <= 5; level++)
                    {
                        int xp = XpFor(level, HeroLevel);
                        Console.WriteLine($"Level {level} foe: {xp} XP");
                        total += xp;
                    }

                    Console.WriteLine($"Total: {total} XP");

                    int XpFor(int foeLevel, int heroLevel) => heroLevel - foeLevel >= 3 ? foeLevel * 6 : foeLevel * 12;
                    """,
            },
            new Exercise
            {
                Id = "3.10.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A duel, printed at the top",
                Prompt = """
                    Write two pure functions:

                    - `int HealthAfter(int health, int hit)`, which gives back the health after a hit, never below 0;
                    - `string RoundLine(int number, string attacker, string target, int hit, int health)`, which gives back a line such as `Round 1: Ayla hits Wolf for 9. Wolf: 16 health.`

                    Then, at the top, run a duel. Ayla has 30 health and hits for 9; the Wolf has 25 health and hits for 6; Ayla strikes first in every round. Keep both healths and the round number in variables at the top, and change them and print there, never inside the functions. Stop as soon as one of them reaches 0, printing `The Wolf falls.` or `Ayla falls.`:

                    ```text
                    Round 1: Ayla hits Wolf for 9. Wolf: 16 health.
                    Round 1: Wolf hits Ayla for 6. Ayla: 24 health.
                    Round 2: Ayla hits Wolf for 9. Wolf: 7 health.
                    Round 2: Wolf hits Ayla for 6. Ayla: 18 health.
                    Round 3: Ayla hits Wolf for 9. Wolf: 0 health.
                    The Wolf falls.
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla hits Wolf for 9. Wolf: 16 health.\nRound 1: Wolf hits Ayla for 6. Ayla: 24 health.\nRound 2: Ayla hits Wolf for 9. Wolf: 7 health.\nRound 2: Wolf hits Ayla for 6. Ayla: 18 health.\nRound 3: Ayla hits Wolf for 9. Wolf: 0 health.\nThe Wolf falls.",
                MustContain = ["int HealthAfter(int health, int hit)", "string RoundLine(int number, string attacker, string target, int hit, int health)"],
                MustNotContain = ["16 health", "24 health", "Round 2:", "Round 3:"],
                Hint = "A while (true) loop does one round each time: store HealthAfter's answer in the wolf's health, print RoundLine's line, and break if it's 0; then the same for Ayla; then add 1 to the round.",
                Solution = """
                    int ayla = 30;
                    int wolf = 25;
                    int round = 1;

                    while (true)
                    {
                        wolf = HealthAfter(wolf, 9);
                        Console.WriteLine(RoundLine(round, "Ayla", "Wolf", 9, wolf));
                        if (wolf == 0)
                        {
                            Console.WriteLine("The Wolf falls.");
                            break;
                        }

                        ayla = HealthAfter(ayla, 6);
                        Console.WriteLine(RoundLine(round, "Wolf", "Ayla", 6, ayla));
                        if (ayla == 0)
                        {
                            Console.WriteLine("Ayla falls.");
                            break;
                        }

                        round++;
                    }

                    int HealthAfter(int health, int hit) => Math.Max(0, health - hit);

                    string RoundLine(int number, string attacker, string target, int hit, int health) =>
                        $"Round {number}: {attacker} hits {target} for {hit}. {target}: {health} health.";
                    """,
            },
            new Exercise
            {
                Id = "3.10.1.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Untangle the shop",
                Prompt = """
                    Buy reads gold from outside, changes it and prints, all at once. Replace it with two pure functions:

                    - `int GoldAfter(int purse, int price)`, which gives back the gold left after buying, or the same purse when it's too small;
                    - `string ShopLine(string item, int price, int purse)`, which gives back `You buy the rope.` when the purse is big enough, or a line such as `The tent costs 25. You have 5.` when it isn't.

                    In the loop, print ShopLine's line, then store GoldAfter's answer in gold. The output stays the same:

                    ```text
                    You buy the rope.
                    You buy the lantern.
                    The tent costs 25. You have 5.
                    Gold left: 5
                    ```
                    """,
                StarterCode = """
                    int gold = 20;
                    string[] wanted = ["rope", "lantern", "tent"];
                    int[] prices = [3, 12, 25];

                    for (int i = 0; i < wanted.Length; i++)
                    {
                        Buy(wanted[i], prices[i]);
                    }

                    Console.WriteLine($"Gold left: {gold}");

                    void Buy(string item, int price)
                    {
                        if (gold >= price)
                        {
                            gold -= price;
                            Console.WriteLine($"You buy the {item}.");
                        }
                        else
                        {
                            Console.WriteLine($"The {item} costs {price}. You have {gold}.");
                        }
                    }
                    """,
                ExpectedOutput = "You buy the rope.\nYou buy the lantern.\nThe tent costs 25. You have 5.\nGold left: 5",
                MustContain = ["int GoldAfter(int purse, int price)", "string ShopLine(string item, int price, int purse)", "gold = GoldAfter("],
                MustNotContain = ["void Buy", "gold -="],
                Hint = "ShopLine has to be worked out with the gold from before the purchase, so print its line first, then store GoldAfter's answer in gold. Each function only answers; the loop does the changing and the printing.",
                Solution = """
                    int gold = 20;
                    string[] wanted = ["rope", "lantern", "tent"];
                    int[] prices = [3, 12, 25];

                    for (int i = 0; i < wanted.Length; i++)
                    {
                        Console.WriteLine(ShopLine(wanted[i], prices[i], gold));
                        gold = GoldAfter(gold, prices[i]);
                    }

                    Console.WriteLine($"Gold left: {gold}");

                    int GoldAfter(int purse, int price) => purse >= price ? purse - price : purse;

                    string ShopLine(string item, int price, int purse) =>
                        purse >= price ? $"You buy the {item}." : $"The {item} costs {price}. You have {purse}.";
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.10.1.d1",
                Prompt = """
                    This program should print:

                    ```text
                    You can afford the sword.
                    Gold: 10
                    ```

                    The first line is right, but the second says `Gold: 2`: asking whether you can afford the sword spent the gold. Make CanAfford a pure function, `bool CanAfford(int purse, int price)`, that only answers.
                    """,
                BrokenCode = """
                    int gold = 10;
                    if (CanAfford(8))
                    {
                        Console.WriteLine("You can afford the sword.");
                    }

                    Console.WriteLine($"Gold: {gold}");

                    bool CanAfford(int price)
                    {
                        gold -= price;
                        return gold >= 0;
                    }
                    """,
                ExpectedOutput = "You can afford the sword.\nGold: 10",
                Hint = "A question shouldn't change anything. Hand the gold in as an argument, compare it with the price, and give back the answer: purse >= price.",
                Solution = """
                    int gold = 10;
                    if (CanAfford(gold, 8))
                    {
                        Console.WriteLine("You can afford the sword.");
                    }

                    Console.WriteLine($"Gold: {gold}");

                    bool CanAfford(int purse, int price) => purse >= price;
                    """,
            },
            new DebugDrill
            {
                Id = "3.10.1.d2",
                Prompt = """
                    The wolf's armour is 2 and the ghoul's is 5, so this program should print:

                    ```text
                    Slash the wolf: 16
                    Slash the ghoul: 13
                    ```

                    It prints 13 twice. Damage reads armour from outside, and armour only ever holds the ghoul's. Make Damage pure, with the armour as a second parameter, and take the armour variable away.
                    """,
                BrokenCode = """
                    int armour = 5;
                    Console.WriteLine($"Slash the wolf: {Damage(9)}");
                    Console.WriteLine($"Slash the ghoul: {Damage(9)}");

                    int Damage(int might) => Math.Max(1, might * 2 - armour);
                    """,
                ExpectedOutput = "Slash the wolf: 16\nSlash the ghoul: 13",
                Hint = "Whatever a function reads from outside becomes a parameter: int Damage(int might, int armour). Then each call says which armour it means.",
                Solution = """
                    Console.WriteLine($"Slash the wolf: {Damage(9, 2)}");
                    Console.WriteLine($"Slash the ghoul: {Damage(9, 5)}");

                    int Damage(int might, int armour) => Math.Max(1, might * 2 - armour);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes a function pure?",
                null,
                ["Its result depends only on its parameters, and it changes nothing outside itself", "It's short enough to write on one line with =>", "It has no parameters", "It gives back a value instead of being void"],
                0,
                "A pure function gets everything from its parameters and has no side effects. Being short, or returning a value, doesn't make it pure: a one-line method can still print or read a variable from outside."),
            new QuizQuestion(
                "Is Total pure?",
                "List<int> piles = [12, 5, 30];\nint best = Total(piles);\n\nint Total(List<int> numbers)\n{\n    numbers.Sort();\n    return numbers.Sum();\n}",
                ["No: Sort changes the list it was handed, and the caller can see it", "Yes: the same piles always give the same total", "Yes: it gives back a value", "No: Sum can give a different answer each time"],
                0,
                "The total is always right, but Sort puts the caller's own list in order: piles is changed after the call. Changing what you were handed is a side effect."),
            new QuizQuestion(
                "Which of these is a side effect?",
                null,
                ["Printing a line with Console.WriteLine", "Adding two parameters together", "Giving back a string", "Declaring a local variable inside the function"],
                0,
                "Printing changes something outside the function: the console. Adding, giving back a value and using local variables change nothing anyone outside can see."),
            new QuizQuestion(
                "Why write game rules such as damage as pure functions?",
                null,
                ["The same blow always gives the same number, so the rule can be checked, tested and trusted anywhere", "Pure functions run faster than other methods", "The compiler checks pure functions for mistakes", "They can change the hero's health directly"],
                0,
                "A pure rule always agrees with itself, so the combat screen, a preview and a test can all call it and get the same answer. The compiler doesn't check purity, and a pure function never changes the hero itself."),
            new QuizQuestion(
                "What happens here?",
                "int bonus = 3;\nFunc<int, int> hit = static power => power + bonus;",
                ["It doesn't compile: CS8820, because a static lambda can't use bonus", "hit adds 3 to the power", "hit adds 0, because a static lambda ignores outside variables", "It compiles, with a warning"],
                0,
                "A static lambda can't capture the local variables around it (lesson 3.6.8), so using bonus is error CS8820. That makes it a small help towards purity: it can't secretly read a local variable that changes."),
        ],
        RecapCards =
        [
            new RecapCard("3.10.1.c1", "What is a pure function?", "A function whose result depends only on its parameters, and which changes nothing outside itself."),
            new RecapCard("3.10.1.c2", "What are the two tests of a pure function?", "The same arguments always give the same answer, and calling it changes nothing you could see from outside."),
            new RecapCard("3.10.1.c3", "How do you make an impure function pure?", "Hand in what it reads as parameters, hand back what it would change, and let the caller print or store the answer."),
            new RecapCard("3.10.1.c4", "What is functional programming?", "A way of writing programs mostly from pure functions and values that don't change, joined together into bigger functions."),
        ],
    };

    private static LessonContent ImmutableDataInPractice() => new()
    {
        LessonId = "3.10.2",
        Concept = """
            Lesson 3.10.1's pure functions change nothing outside themselves. So what does a pure Heal do with the hero it's handed? It can't raise her health, because that would change something outside it. Instead, it gives back a new hero with the new health, and leaves the old one exactly as it was. That's the other half of functional programming: data that never changes. You've met every tool for it already: immutable strings (lesson 1.9.6), positional records (lesson 2.12.2), the with expression (lesson 2.12.3) and immutable collections (lesson 3.3.5). This lesson puts them to work on game state.

            Making a changed copy of a value, and leaving the original as it was, is called **nondestructive mutation**. It's what a with expression does: mutation means change, and nondestructive means the old value isn't destroyed.

            **Why you'd want it.** In a fight, a hero changes every turn. If every change makes a new value, every old one is still there to use. The log can say "30 to 80 health", because it has both heroes; a replay can show every turn; the shop can undo a purchase by going back to the visit before it. And no method you hand a hero to can harm her by surprise, because nothing can change her.

            Think of a traveller's journal, written in ink. Each evening you write a new page about where you are now. You never scrub out yesterday's page: it stays, so you can always turn back and read where you were.

            **The smallest program:**

            ```
            Hero ayla = new Hero("Ayla", 30, 90);
            Hero healed = Heal(ayla, 50);

            Console.WriteLine($"Before: {ayla.Health}/{ayla.MaxHealth}");
            Console.WriteLine($"After: {healed.Health}/{healed.MaxHealth}");

            Hero Heal(Hero hero, int amount) => hero with { Health = Math.Min(hero.MaxHealth, hero.Health + amount) };

            record Hero(string Name, int Health, int MaxHealth);
            ```

            ```text
            Before: 30/90
            After: 80/90
            ```

            **Piece by piece:**

            - Hero is a positional record. Its properties are set once, when it's made, so nothing can change ayla's health later.
            - Heal is a pure function. It takes a hero and gives back a new one, made with `hero with { ... }`: a copy with only Health changed. Math.Min (lesson 1.10.3) stops the health at MaxHealth.
            - ayla is untouched. After the call there are two heroes, the old and the new, side by side.

            **Moving on.** To carry on with the new version, store it back in the same variable: `ayla = Heal(ayla, 50);`. The variable now refers to the new hero. That's how state moves on in functional style: each change makes a new value, and a variable keeps track of the latest one.

            **Keeping old versions.** Nothing can ever change an old version, so keeping one is just keeping a reference to it. Add each new state to a List, and you have a history of the fight. Push each state onto a Stack<T> (lesson 3.3.2) before you change it, and Pop gives you undo.

            **Collections inside.** A record that holds a List<string> or an array is only immutable on the outside. A with expression makes a **shallow copy** (lessons 1.15.5 and 2.12.3), so the copy's list is the original's list. Add to one, and the other has it too: your "before" snapshot changes behind your back. Give the record an ImmutableList<string> instead:

            ```
            using System.Collections.Immutable;

            Hero bram = new Hero("Bram", ["rope"]);
            Hero later = bram with { Bag = bram.Bag.Add("torch") };

            record Hero(string Name, ImmutableList<string> Bag);
            ```

            Add gives back a new list, so later gets a new bag, and bram keeps his old one. A read-only view such as IReadOnlyList<string> (lesson 3.4.3) isn't enough: it stops one piece of code changing the list, but the list underneath can still change.

            **The rules:**

            1. Keep game state in positional records, so nothing can set a property later.
            2. Write each change as a pure function that takes the old value and gives back a new one, made with with.
            3. Store what it gives back: `hero = Heal(hero, 20);`.
            4. To keep an old version, keep a reference to it: in a variable, a list or a stack.
            5. Put collections inside records as ImmutableList<T>, and change them inside a with: `hero with { Bag = hero.Bag.Add(item) }`.

            **Common mistakes:**

            - Setting a property: `ayla.Health = 80;` is **CS8852**, Init-only property or indexer 'Hero.Health' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor.
            - `Heal(ayla, 50);` on a line of its own. It compiles and runs, but the new hero is thrown away, and ayla hasn't changed. `bram.Bag.Add("torch");` on its own changes nothing either.
            - A List<T> or an array inside a record. Every copy made with with shares it, so changing it through one changes them all.
            - Leaving out `using System.Collections.Immutable;`: **CS0246**, which says the type or namespace name 'ImmutableList<>' could not be found.
            """,
        UnderTheHood = """
            **What a change costs.** Each with makes a new object on the heap (lesson 2.11.2). For a record with a few numbers and strings, that's a few bytes and a moment's work, and the garbage collector clears away old versions once nothing refers to them. A history list keeps every version alive on purpose, so it costs memory as it grows.

            **Sharing is safe when nothing changes.** A copy made with with doesn't copy the strings inside it: both records refer to the same string objects. That's safe, because strings are immutable too. Sharing only goes wrong with something that can change, like a List. ImmutableList<T> goes further: a new version shares most of its insides with the old one (lesson 3.3.5), so adding to a long bag doesn't copy the whole bag.

            **Comparing states.** Value equality (lesson 2.12.4) lets you ask whether anything changed: `Rest(hero) == hero` is true when resting made no difference. That works for records of plain values, such as numbers and strings. A list inside a record is compared by reference, so two heroes whose bags hold the same items, in different lists, aren't equal.

            **Undo for free.** When game objects change in place, undo means remembering how to reverse every change. With immutable states, undo means keeping the old state, and nothing more. That's why this idea turns up wherever a program needs a history.
            """,
        Words =
        [
            new GlossaryWord("nondestructive mutation", "Making a changed copy of a value and leaving the original as it was, as a with expression does."),
        ],
        Examples =
        [
            new WorkedExample(
                "Healed, and the hero before",
                """
                Hero ayla = new Hero("Ayla", 30, 90);
                Hero healed = Heal(ayla, 50);
                Hero full = Heal(healed, 50);

                Console.WriteLine($"Before: {ayla.Health}/{ayla.MaxHealth}");
                Console.WriteLine($"One potion: {healed.Health}/{healed.MaxHealth}");
                Console.WriteLine($"Two potions: {full.Health}/{full.MaxHealth}");

                Hero Heal(Hero hero, int amount) => hero with { Health = Math.Min(hero.MaxHealth, hero.Health + amount) };

                record Hero(string Name, int Health, int MaxHealth);
                """,
                """
                This prints:

                ```text
                Before: 30/90
                One potion: 80/90
                Two potions: 90/90
                ```

                Hero is a positional record, so once ayla is made, her health is 30 for good. Heal gives back a new hero each time: the first call starts from ayla and gives back one with 80 health, kept in healed; the second starts from healed, and Math.Min stops 130 at the MaxHealth of 90.

                All three heroes exist at the end, each exactly as it was made. That's why the first line can still say 30: nothing ever changed ayla.

                **Try this:** add `ayla.Health = 80;` before the WriteLines. The compiler refuses with CS8852: a positional record's properties can only be set when it's made.
                """),
            new WorkedExample(
                "A history of the fight",
                """
                Fighter wolf = new Fighter("Wolf", 40);
                int[] hits = [12, 9, 15, 7];

                List<Fighter> history = [wolf];
                foreach (int hit in hits)
                {
                    wolf = Hurt(wolf, hit);
                    history.Add(wolf);
                }

                for (int turn = 0; turn < history.Count; turn++)
                {
                    Console.WriteLine($"Turn {turn}: {history[turn].Name} on {history[turn].Health}");
                }

                Fighter Hurt(Fighter fighter, int damage) => fighter with { Health = Math.Max(0, fighter.Health - damage) };

                record Fighter(string Name, int Health);
                """,
                """
                This prints:

                ```text
                Turn 0: Wolf on 40
                Turn 1: Wolf on 28
                Turn 2: Wolf on 19
                Turn 3: Wolf on 4
                Turn 4: Wolf on 0
                ```

                The history starts with the wolf before the fight. On each pass of the loop, Hurt gives back a new wolf with less health, `wolf = Hurt(wolf, hit);` moves the variable on to it, and the new wolf is added to the history.

                The old wolves in the list never change, because nothing can change a record like this. So after the fight, the history still holds every turn as it was: 40, then 28, 19, 4, and finally 0, where Math.Max stops the last hit taking the health below nothing.

                **Try this:** print `history[0].Health` after the loop. The wolf variable has moved on to 0, but the first wolf in the history still has 40.
                """),
            new WorkedExample(
                "A bag nobody can share by mistake",
                """
                using System.Collections.Immutable;

                Hero before = new Hero("Bram", ["rope", "torch"]);
                Hero after = PickUp(before, "lantern");
                after = PickUp(after, "map");

                Console.WriteLine($"Before: {string.Join(", ", before.Bag)}");
                Console.WriteLine($"After: {string.Join(", ", after.Bag)}");

                Hero PickUp(Hero hero, string item) => hero with { Bag = hero.Bag.Add(item) };

                record Hero(string Name, ImmutableList<string> Bag);
                """,
                """
                This prints:

                ```text
                Before: rope, torch
                After: rope, torch, lantern, map
                ```

                The using directive at the top lets the program use ImmutableList by its short name. Bram's bag is an ImmutableList<string>, made from a collection expression.

                PickUp does two copies at once. `hero.Bag.Add(item)` gives back a new bag with the item on the end, and leaves the old bag alone. Then `hero with { Bag = ... }` gives back a new hero holding that new bag. The second call starts from after, so the map goes on after the lantern.

                before still refers to the first Bram, whose bag never changed: rope and torch.

                **Try this:** add `before.Bag.Add("dagger");` on a line of its own, before the WriteLines. It compiles, but no dagger appears anywhere: the new bag was thrown away.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hero ayla = new Hero("Ayla", 30, 90);
                Heal(ayla, 50);
                Console.WriteLine(ayla.Health);

                Hero Heal(Hero hero, int amount) => hero with { Health = Math.Min(hero.MaxHealth, hero.Health + amount) };

                record Hero(string Name, int Health, int MaxHealth);
                """,
                "What does this print?",
                ["30", "80", "90", "It doesn't compile, because the healed hero isn't stored"],
                0,
                "Heal gives back a new hero with 80 health, but nothing stores it, so it's thrown away. ayla is a record that never changes, so she still has 30. The call compiles: C# lets you ignore what a method gives back."),
            new PredictQuestion(
                """
                Pack before = new Pack("Cole", ["rope"]);
                Pack after = before with { Owner = "Bram" };
                after.Items.Add("torch");
                Console.WriteLine(before.Items.Count);

                record Pack(string Owner, List<string> Items);
                """,
                "What does this print?",
                ["2", "1", "0", "It doesn't compile, because Items can't change"],
                0,
                "with makes a shallow copy: after gets a new Owner, but its Items is the same List as before's. Adding the torch through after adds it to the one list both packs share, so before has 2 items too. Items can't be set to another list, but the list itself can still change."),
            new PredictQuestion(
                """
                using System.Collections.Immutable;

                Pack before = new Pack("Cole", ["rope"]);
                Pack after = before with { Items = before.Items.Add("torch") };
                Console.WriteLine($"{before.Items.Count} and {after.Items.Count}");

                record Pack(string Owner, ImmutableList<string> Items);
                """,
                "What does this print?",
                ["1 and 2", "2 and 2", "1 and 1", "It doesn't compile, because Add can't be used inside with"],
                0,
                "ImmutableList's Add gives back a new list with the torch on the end, and the with puts that new list in after. before keeps its own list, which still holds just the rope."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.10.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A potion, and the hero before it",
                Prompt = """
                    Write a program with a record `Hero(string Name, int Health, int MaxHealth)` and a pure function `Hero Heal(Hero hero, int amount)`. Heal gives back a copy of the hero, made with with, whose health has gone up by amount but never past MaxHealth (use Math.Min).

                    Make Bram with 25 of 70 health, heal him by 30 into a new variable, and print both versions:

                    ```text
                    Before: Bram 25/70
                    After: Bram 55/70
                    ```
                    """,
                ExpectedOutput = "Before: Bram 25/70\nAfter: Bram 55/70",
                MustContain = ["record Hero(string Name, int Health, int MaxHealth)", "Hero Heal(Hero hero, int amount)", "with {", "Math.Min("],
                MustNotContain = ["55", "Before: Bram"],
                Hint = "Copy the shape of the first example: Heal is one line, hero with { Health = Math.Min(hero.MaxHealth, hero.Health + amount) }. Print each hero's Name, Health and MaxHealth in an interpolated string.",
                Solution = """
                    Hero bram = new Hero("Bram", 25, 70);
                    Hero healed = Heal(bram, 30);

                    Console.WriteLine($"Before: {bram.Name} {bram.Health}/{bram.MaxHealth}");
                    Console.WriteLine($"After: {healed.Name} {healed.Health}/{healed.MaxHealth}");

                    Hero Heal(Hero hero, int amount) => hero with { Health = Math.Min(hero.MaxHealth, hero.Health + amount) };

                    record Hero(string Name, int Health, int MaxHealth);
                    """,
            },
            new Exercise
            {
                Id = "3.10.2.e2",
                Tier = ExerciseTier.Core,
                Title = "From setters to with",
                Prompt = """
                    In this program, Spend changes the hero it's handed, so the gold Cole had before the purchase is lost. Make Hero a positional record, `record Hero(string Name, int Gold)`, and make Spend a pure function, `Hero Spend(Hero hero, int price)`, that gives back a new hero made with with. Keep the hero before the purchase in a variable called before and the one after in after, and print:

                    ```text
                    Before: Cole has 40 gold.
                    After: Cole has 25 gold.
                    ```
                    """,
                StarterCode = """
                    Hero cole = new Hero { Name = "Cole", Gold = 40 };
                    Spend(cole, 15);
                    Console.WriteLine($"{cole.Name} has {cole.Gold} gold.");

                    void Spend(Hero hero, int price)
                    {
                        hero.Gold -= price;
                    }

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Gold { get; set; }
                    }
                    """,
                ExpectedOutput = "Before: Cole has 40 gold.\nAfter: Cole has 25 gold.",
                MustContain = ["record Hero(string Name, int Gold)", "Hero Spend(Hero hero, int price)", "with {"],
                MustNotContain = ["set;", "-=", "has 25", "has 40"],
                Hint = "A positional record is made with brackets: new Hero(\"Cole\", 40). Spend then needs only one line: hero with { Gold = hero.Gold - price }. Store what it gives back in after.",
                Solution = """
                    Hero before = new Hero("Cole", 40);
                    Hero after = Spend(before, 15);

                    Console.WriteLine($"Before: {before.Name} has {before.Gold} gold.");
                    Console.WriteLine($"After: {after.Name} has {after.Gold} gold.");

                    Hero Spend(Hero hero, int price) => hero with { Gold = hero.Gold - price };

                    record Hero(string Name, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.10.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Hit by hit",
                Prompt = """
                    Write a program with a record `Foe(string Name, int Health)` and a pure function `Foe Hurt(Foe foe, int damage)` that gives back a copy with the damage taken off, never going below 0 (use Math.Max).

                    Start with a Ghoul on 60 health and the hits `[14, 20, 9]`. Keep a `List<Foe> history` that starts with the ghoul before the fight. For each hit, move on to the hurt ghoul and add it to the history. Then print every state in the history:

                    ```text
                    Ghoul: 60
                    Ghoul: 46
                    Ghoul: 26
                    Ghoul: 17
                    ```
                    """,
                ExpectedOutput = "Ghoul: 60\nGhoul: 46\nGhoul: 26\nGhoul: 17",
                MustContain = ["record Foe(string Name, int Health)", "with {", "List<Foe> history", "history.Add("],
                MustNotContain = ["46", "26", "17"],
                Hint = "Start the history with the ghoul: List<Foe> history = [ghoul];. In the loop, ghoul = Hurt(ghoul, hit); then history.Add(ghoul);. A second foreach prints each state.",
                Solution = """
                    Foe ghoul = new Foe("Ghoul", 60);
                    int[] hits = [14, 20, 9];

                    List<Foe> history = [ghoul];
                    foreach (int hit in hits)
                    {
                        ghoul = Hurt(ghoul, hit);
                        history.Add(ghoul);
                    }

                    foreach (Foe state in history)
                    {
                        Console.WriteLine($"{state.Name}: {state.Health}");
                    }

                    Foe Hurt(Foe foe, int damage) => foe with { Health = Math.Max(0, foe.Health - damage) };

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.10.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A bag that grows",
                Prompt = """
                    Write a program that starts with `using System.Collections.Immutable;` and has a record `Hero(string Name, ImmutableList<string> Bag)` and a pure function `Hero PickUp(Hero hero, string item)`, which gives back a copy of the hero with the item added to a new bag.

                    Dara starts with a bow. Keep her in a variable called before, then pick up arrows and then a cloak into a variable called after, and print both bags:

                    ```text
                    Before: bow
                    After: bow, arrows, cloak
                    ```
                    """,
                ExpectedOutput = "Before: bow\nAfter: bow, arrows, cloak",
                MustContain = ["using System.Collections.Immutable;", "ImmutableList<string> Bag", "with {", ".Add("],
                MustNotContain = ["bow, arrows", "arrows, cloak"],
                Hint = "ImmutableList's Add gives back a new list, so it goes inside the with: hero with { Bag = hero.Bag.Add(item) }. The second pick-up starts from after: after = PickUp(after, \"cloak\");.",
                Solution = """
                    using System.Collections.Immutable;

                    Hero before = new Hero("Dara", ["bow"]);
                    Hero after = PickUp(before, "arrows");
                    after = PickUp(after, "cloak");

                    Console.WriteLine($"Before: {string.Join(", ", before.Bag)}");
                    Console.WriteLine($"After: {string.Join(", ", after.Bag)}");

                    Hero PickUp(Hero hero, string item) => hero with { Bag = hero.Bag.Add(item) };

                    record Hero(string Name, ImmutableList<string> Bag);
                    """,
            },
            new Exercise
            {
                Id = "3.10.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the purse",
                Prompt = """
                    Without looking back, write a program with a record `Purse(string Owner, int Gold)` and two pure functions, `Purse Earn(Purse purse, int amount)` and `Purse Spend(Purse purse, int amount)`, each giving back a new purse made with with.

                    Bram's purse starts with 20 gold. He earns 35 from a quest, then spends 12 on a lantern. Keep each version of the purse in a variable of its own, and print all three:

                    ```text
                    Start: 20 gold
                    After the quest: 55 gold
                    After the lantern: 43 gold
                    ```
                    """,
                ExpectedOutput = "Start: 20 gold\nAfter the quest: 55 gold\nAfter the lantern: 43 gold",
                MustContain = ["record Purse(string Owner, int Gold)", "Purse Earn(Purse purse, int amount)", "Purse Spend(Purse purse, int amount)", "with {"],
                MustNotContain = ["55", "43"],
                Hint = "Each function is one line: purse with { Gold = purse.Gold + amount }, and the same with a minus. The spend starts from the purse the quest gave back, not from the first one.",
                Solution = """
                    Purse start = new Purse("Bram", 20);
                    Purse rewarded = Earn(start, 35);
                    Purse bought = Spend(rewarded, 12);

                    Console.WriteLine($"Start: {start.Gold} gold");
                    Console.WriteLine($"After the quest: {rewarded.Gold} gold");
                    Console.WriteLine($"After the lantern: {bought.Gold} gold");

                    Purse Earn(Purse purse, int amount) => purse with { Gold = purse.Gold + amount };

                    Purse Spend(Purse purse, int amount) => purse with { Gold = purse.Gold - amount };

                    record Purse(string Owner, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.10.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The fight in one fold",
                Prompt = """
                    Aggregate (lesson 3.9.7) carries an accumulator from one item to the next, and an accumulator can be a record. Finish this program: fold the hits into the wolf with Aggregate, using the wolf as the seed and Hurt in the lambda, and keep the result in a variable called beaten. The wolf variable itself must stay as it was. Then print:

                    ```text
                    Before the fight: Wolf on 40
                    After the fight: Wolf on 4
                    ```
                    """,
                StarterCode = """
                    Foe wolf = new Foe("Wolf", 40);
                    int[] hits = [12, 9, 15];

                    // Fold the hits into the wolf with Aggregate and Hurt, then print the wolf before and after.

                    Foe Hurt(Foe foe, int damage) => foe with { Health = Math.Max(0, foe.Health - damage) };

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "Before the fight: Wolf on 40\nAfter the fight: Wolf on 4",
                MustContain = [".Aggregate(wolf,", "Hurt("],
                MustNotContain = ["on 4", "foreach ("],
                Hint = "The seed is the wolf, and the lambda's first parameter is the wolf so far: hits.Aggregate(wolf, (state, hit) => Hurt(state, hit)). Each Hurt gives back a new foe, so wolf itself never changes.",
                Solution = """
                    Foe wolf = new Foe("Wolf", 40);
                    int[] hits = [12, 9, 15];

                    Foe beaten = hits.Aggregate(wolf, (state, hit) => Hurt(state, hit));

                    Console.WriteLine($"Before the fight: {wolf.Name} on {wolf.Health}");
                    Console.WriteLine($"After the fight: {beaten.Name} on {beaten.Health}");

                    Foe Hurt(Foe foe, int damage) => foe with { Health = Math.Max(0, foe.Health - damage) };

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.10.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Did resting change anything?",
                Prompt = """
                    Write a program with a record `Hero(string Name, int Health, int MaxHealth)` and a pure function `Hero Rest(Hero hero)` that gives back a copy with full health. Make a party of Ayla, with 40 of 90 health, and Bram, with 70 of 70.

                    For each hero, rest them, and use `==` to compare the rested hero with the hero before (value equality, lesson 2.12.4). If they're equal, resting changed nothing. Print:

                    ```text
                    Ayla rests: 40 to 90.
                    Bram rests: nothing changes.
                    ```
                    """,
                ExpectedOutput = "Ayla rests: 40 to 90.\nBram rests: nothing changes.",
                MustContain = ["record Hero(string Name, int Health, int MaxHealth)", "Hero Rest(Hero hero)", "with {", "=="],
                MustNotContain = ["40 to 90", "Bram rests"],
                Hint = "Rest is one line: hero with { Health = hero.MaxHealth }. Records compare by value, so rested == member is true when every property matches, as it does for Bram, already at full health.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 40, 90), new Hero("Bram", 70, 70)];

                    foreach (Hero member in party)
                    {
                        Hero rested = Rest(member);
                        if (rested == member)
                        {
                            Console.WriteLine($"{member.Name} rests: nothing changes.");
                        }
                        else
                        {
                            Console.WriteLine($"{member.Name} rests: {member.Health} to {rested.Health}.");
                        }
                    }

                    Hero Rest(Hero hero) => hero with { Health = hero.MaxHealth };

                    record Hero(string Name, int Health, int MaxHealth);
                    """,
            },
            new Exercise
            {
                Id = "3.10.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Undo at the shop",
                Prompt = """
                    Write a shop with undo. It starts with `using System.Collections.Immutable;` and keeps the whole visit in one record, `Visit(int Gold, ImmutableList<string> Bag)`, starting with 30 gold and an empty bag. The prices are a `Dictionary<string, int>`: rope 3, lantern 12 and tent 25.

                    Write two methods:

                    - `Visit Buy(Visit current, string item, int cost)`, a pure function that gives back a new visit, made with with, with the cost taken off the gold and the item added to the bag.
                    - `string Describe(Visit current)`, which gives back a line such as `15 gold, bag: lantern, rope`, with `nothing` for an empty bag.

                    Keep the visits you might go back to in a `Stack<Visit>`. Print the starting visit, then read commands in a loop, printing `Command?` before each:

                    - an item the shop sells, which you can afford: push the visit onto the stack, buy it, and print `Bought the ITEM.` and the new visit;
                    - an item you can't afford: `You can't afford the ITEM.`;
                    - an item the shop doesn't sell: `The shop has no ITEM.`;
                    - `undo`: pop the last visit off the stack and print `Undone.` and that visit, or `Nothing to undo.` if the stack is empty;
                    - `done`: print `You leave the shop.` and stop.

                    With the input `lantern`, `rope`, `sword`, `undo`, `tent`, `undo`, `undo` and `done`, it prints:

                    ```text
                    30 gold, bag: nothing
                    Command?
                    Bought the lantern. 18 gold, bag: lantern
                    Command?
                    Bought the rope. 15 gold, bag: lantern, rope
                    Command?
                    The shop has no sword.
                    Command?
                    Undone. 18 gold, bag: lantern
                    Command?
                    You can't afford the tent.
                    Command?
                    Undone. 30 gold, bag: nothing
                    Command?
                    Nothing to undo.
                    Command?
                    You leave the shop.
                    ```
                    """,
                ExpectedOutput = "30 gold, bag: nothing\nCommand?\nBought the lantern. 18 gold, bag: lantern\nCommand?\nBought the rope. 15 gold, bag: lantern, rope\nCommand?\nThe shop has no sword.\nCommand?\nUndone. 18 gold, bag: lantern\nCommand?\nYou can't afford the tent.\nCommand?\nUndone. 30 gold, bag: nothing\nCommand?\nNothing to undo.\nCommand?\nYou leave the shop.",
                Input = ["lantern", "rope", "sword", "undo", "tent", "undo", "undo", "done"],
                MustContain = ["using System.Collections.Immutable;", "ImmutableList<string> Bag", "Stack<Visit>", ".Push(", ".Pop()", "with {", "Visit Buy(Visit current, string item, int cost)"],
                MustNotContain = ["18 gold", "lantern, rope"],
                Hint = "Undo needs no reversing: push the visit before each purchase, and Pop hands it back exactly as it was, bag and all, because nothing can change it. Buy is one with that changes both properties: current with { Gold = current.Gold - cost, Bag = current.Bag.Add(item) }. TryGetValue (lesson 3.2.3) finds the price.",
                Solution = """
                    using System.Collections.Immutable;

                    Dictionary<string, int> prices = new() { ["rope"] = 3, ["lantern"] = 12, ["tent"] = 25 };
                    Visit visit = new Visit(30, []);
                    Stack<Visit> earlier = new();

                    Console.WriteLine(Describe(visit));
                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "done";
                        if (command == "done")
                        {
                            Console.WriteLine("You leave the shop.");
                            break;
                        }

                        if (command == "undo")
                        {
                            if (earlier.Count == 0)
                            {
                                Console.WriteLine("Nothing to undo.");
                            }
                            else
                            {
                                visit = earlier.Pop();
                                Console.WriteLine($"Undone. {Describe(visit)}");
                            }
                        }
                        else if (!prices.TryGetValue(command, out int price))
                        {
                            Console.WriteLine($"The shop has no {command}.");
                        }
                        else if (price > visit.Gold)
                        {
                            Console.WriteLine($"You can't afford the {command}.");
                        }
                        else
                        {
                            earlier.Push(visit);
                            visit = Buy(visit, command, price);
                            Console.WriteLine($"Bought the {command}. {Describe(visit)}");
                        }
                    }

                    Visit Buy(Visit current, string item, int cost) => current with { Gold = current.Gold - cost, Bag = current.Bag.Add(item) };

                    string Describe(Visit current)
                    {
                        string bag = current.Bag.Count == 0 ? "nothing" : string.Join(", ", current.Bag);
                        return $"{current.Gold} gold, bag: {bag}";
                    }

                    record Visit(int Gold, ImmutableList<string> Bag);
                    """,
            },
            new Exercise
            {
                Id = "3.10.2.e9",
                Tier = ExerciseTier.Challenge,
                Title = "A replay of the duel",
                Prompt = """
                    This duel changes one Fight object in place, so once it's over, nobody can say how it went. Rewrite it in functional style:

                    - Make Fight a positional record, `record Fight(int HeroHealth, int FoeHealth)`.
                    - Write a pure function `Fight Exchange(Fight fight, int heroHit, int foeHit)` that gives back the next state, made with with: Ayla's hit comes off the bandit's health and the bandit's hit off hers, neither going below 0.
                    - Keep every state in a `List<Fight> history`, starting with the one before the first blow. Each blow in the array is (Ayla's hit, the bandit's hit).
                    - Print a numbered replay from the history, then a summary worked out from `history[0]` and `history[^1]`.

                    It should print:

                    ```text
                    Round 0: Ayla 90, Bandit 60
                    Round 1: Ayla 83, Bandit 42
                    Round 2: Ayla 74, Bandit 21
                    Round 3: Ayla 68, Bandit 5
                    Ayla lost 22 health; the Bandit lost 55.
                    ```
                    """,
                StarterCode = """
                    Fight fight = new Fight { HeroHealth = 90, FoeHealth = 60 };
                    (int Hero, int Foe)[] blows = [(18, 7), (21, 9), (16, 6)];

                    foreach ((int Hero, int Foe) blow in blows)
                    {
                        fight.FoeHealth -= blow.Hero;
                        fight.HeroHealth -= blow.Foe;
                        Console.WriteLine($"Ayla {fight.HeroHealth}, Bandit {fight.FoeHealth}");
                    }

                    class Fight
                    {
                        public int HeroHealth { get; set; }
                        public int FoeHealth { get; set; }
                    }
                    """,
                ExpectedOutput = "Round 0: Ayla 90, Bandit 60\nRound 1: Ayla 83, Bandit 42\nRound 2: Ayla 74, Bandit 21\nRound 3: Ayla 68, Bandit 5\nAyla lost 22 health; the Bandit lost 55.",
                MustContain = ["record Fight(int HeroHealth, int FoeHealth)", "Fight Exchange(Fight fight, int heroHit, int foeHit)", "with {", "List<Fight> history", "history[0]", "history[^1]"],
                MustNotContain = ["set;", "-=", "lost 22", "lost 55"],
                Hint = "Give the top-level variable a name of its own, such as state, so it's easy to tell apart from Exchange's parameter. Unpack each blow with foreach (var (dealt, taken) in blows), then state = Exchange(state, dealt, taken); and history.Add(state);. The first state is still in history[0] after the fight, because nothing changed it.",
                Solution = """
                    Fight state = new Fight(90, 60);
                    (int Hero, int Foe)[] blows = [(18, 7), (21, 9), (16, 6)];

                    List<Fight> history = [state];
                    foreach (var (dealt, taken) in blows)
                    {
                        state = Exchange(state, dealt, taken);
                        history.Add(state);
                    }

                    for (int round = 0; round < history.Count; round++)
                    {
                        Console.WriteLine($"Round {round}: Ayla {history[round].HeroHealth}, Bandit {history[round].FoeHealth}");
                    }

                    Fight first = history[0];
                    Fight last = history[^1];
                    Console.WriteLine($"Ayla lost {first.HeroHealth - last.HeroHealth} health; the Bandit lost {first.FoeHealth - last.FoeHealth}.");

                    Fight Exchange(Fight fight, int heroHit, int foeHit) =>
                        fight with { HeroHealth = Math.Max(0, fight.HeroHealth - foeHit), FoeHealth = Math.Max(0, fight.FoeHealth - heroHit) };

                    record Fight(int HeroHealth, int FoeHealth);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.10.2.d1",
                Prompt = """
                    Ayla picks up a silver key inside the crypt, so this program should print:

                    ```text
                    At the gate: rope, torch
                    Inside: rope, torch, silver key
                    ```

                    But the bag at the gate shows the silver key too. Make Bag an ImmutableList<string>, and make PickUp give back a copy with a new bag.
                    """,
                BrokenCode = """
                    Hero atGate = new Hero("Ayla", ["rope", "torch"]);
                    Hero inside = PickUp(atGate, "silver key");

                    Console.WriteLine($"At the gate: {string.Join(", ", atGate.Bag)}");
                    Console.WriteLine($"Inside: {string.Join(", ", inside.Bag)}");

                    Hero PickUp(Hero hero, string item)
                    {
                        Hero copy = hero with { };
                        copy.Bag.Add(item);
                        return copy;
                    }

                    record Hero(string Name, List<string> Bag);
                    """,
                ExpectedOutput = "At the gate: rope, torch\nInside: rope, torch, silver key",
                Hint = "with makes a shallow copy, so copy.Bag is the very same List as hero.Bag, and adding to it adds to both. With using System.Collections.Immutable; at the top and an ImmutableList<string> Bag, PickUp becomes hero with { Bag = hero.Bag.Add(item) }.",
                Solution = """
                    using System.Collections.Immutable;

                    Hero atGate = new Hero("Ayla", ["rope", "torch"]);
                    Hero inside = PickUp(atGate, "silver key");

                    Console.WriteLine($"At the gate: {string.Join(", ", atGate.Bag)}");
                    Console.WriteLine($"Inside: {string.Join(", ", inside.Bag)}");

                    Hero PickUp(Hero hero, string item) => hero with { Bag = hero.Bag.Add(item) };

                    record Hero(string Name, ImmutableList<string> Bag);
                    """,
            },
            new DebugDrill
            {
                Id = "3.10.2.d2",
                Prompt = "Bram drinks three potions, so this program should print `Bram: 70/70`. It prints `Bram: 20/70` instead. Fix it.",
                BrokenCode = """
                    Hero bram = new Hero("Bram", 20, 70);
                    string[] potions = ["minor", "minor", "greater"];

                    foreach (string potion in potions)
                    {
                        int healing = potion == "greater" ? 40 : 15;
                        Heal(bram, healing);
                    }

                    Console.WriteLine($"{bram.Name}: {bram.Health}/{bram.MaxHealth}");

                    Hero Heal(Hero hero, int amount) => hero with { Health = Math.Min(hero.MaxHealth, hero.Health + amount) };

                    record Hero(string Name, int Health, int MaxHealth);
                    """,
                ExpectedOutput = "Bram: 70/70",
                Hint = "Heal gives back a new hero, and a record like Bram never changes. Where does the new hero go after each potion?",
                Solution = """
                    Hero bram = new Hero("Bram", 20, 70);
                    string[] potions = ["minor", "minor", "greater"];

                    foreach (string potion in potions)
                    {
                        int healing = potion == "greater" ? 40 : 15;
                        bram = Heal(bram, healing);
                    }

                    Console.WriteLine($"{bram.Name}: {bram.Health}/{bram.MaxHealth}");

                    Hero Heal(Hero hero, int amount) => hero with { Health = Math.Min(hero.MaxHealth, hero.Health + amount) };

                    record Hero(string Name, int Health, int MaxHealth);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to treat game state as immutable?",
                null,
                ["Each change makes a new value, and the old one stays exactly as it was", "No variable can ever be given a new value", "Every value is stored in a const", "Only a hero's name can change; the rest is fixed"],
                0,
                "The game still moves on, but by making new values: a hurt wolf is a new record, and the wolf before the hit is still there, unchanged."),
            new QuizQuestion(
                "What is nondestructive mutation?",
                null,
                ["Making a changed copy of a value and leaving the original as it was", "Changing a value in a way that can't cause an error", "Changing a value, then changing it back", "Deleting the old value once the new one is made"],
                0,
                "Mutation means change, and nondestructive means the old value isn't destroyed. A with expression does exactly this."),
            new QuizQuestion(
                "Why does adding the rope to after.Items also add it to before.Items?",
                "Pack after = before with { Owner = \"Bram\" };\nafter.Items.Add(\"rope\");\n\nrecord Pack(string Owner, List<string> Items);",
                ["with makes a shallow copy, so both packs share one List", "with only copies the first property", "Records always share all of their data", "Add changes every list of strings in the program"],
                0,
                "with copies each property as it is, and a List is copied as a reference to the same list. Use an ImmutableList, whose Add gives back a new list."),
            new QuizQuestion(
                "How do you move on to the healed hero, so the code after it sees the new health?",
                null,
                ["Store what Heal gives back: hero = Heal(hero, 20);", "Call Heal(hero, 20); on a line of its own", "Set hero.Health = 20 after calling Heal", "Make Health a const"],
                0,
                "Heal can't change the record it's handed, so it gives back a new one. On its own line, that new hero is thrown away; setting Health is CS8852."),
            new QuizQuestion(
                "Which type for a record's bag keeps the whole record immutable?",
                null,
                ["ImmutableList<string>", "List<string>", "string[]", "IReadOnlyList<string>"],
                0,
                "A List or an array can still be changed, and copies made with with share it. IReadOnlyList is only a read-only view: the list underneath can still change. An ImmutableList can never change."),
        ],
        RecapCards =
        [
            new RecapCard("3.10.2.c1", "What is nondestructive mutation?", "Making a changed copy of a value and leaving the original as it was, as a with expression does: hero with { Health = 80 }."),
            new RecapCard("3.10.2.c2", "How does a pure function change a record?", "It doesn't: it gives back a new record made with with, and the caller stores it, as in hero = Heal(hero, 20);."),
            new RecapCard("3.10.2.c3", "Why isn't a record that holds a List<T> fully immutable?", "with copies the reference, so the copy and the original share one list. Use ImmutableList<T>, whose Add gives back a new list."),
            new RecapCard("3.10.2.c4", "How do you keep a history of states, or undo?", "Keep references to the old records, in a List or a Stack<T>. Nothing can change them, so each stays exactly as it was."),
        ],
    };

    private static LessonContent HigherOrderFunctions() => new()
    {
        LessonId = "3.10.3",
        Concept = """
            A **higher-order function** is a function that takes a function as a parameter, or gives one back. You've already written both kinds. Lesson 3.5.6's Count took a Predicate<int> and called it for every roll. Lesson 3.6.6's Empower gave back a lambda that remembered its bonus. And every LINQ method that takes a lambda, such as Where and Select, is a higher-order function. This lesson gives the idea its name, and uses it to write small tools that work with any function at all.

            It works because C# treats functions as values. A **first-class function** is a function treated like any other value: kept in a variable, handed to a method or given back by one. Delegates (unit 3.5) are what make C#'s functions first-class: a Func<int, int> can be stored, passed and returned just like an int.

            **Why you'd want it.** Emberfall is full of small changes to a number: a potion heals 10, a war cry adds 9 to Might, poison takes 4 from health every turn. Some jobs don't care which change it is: do it twice, do it five times, make a stronger copy of it, turn a test the other way round. Write each job once, as a higher-order function, and it works with every change, even ones you haven't written yet.

            Think of a drill sergeant. Hand him any exercise, press-ups or squats, and he'll have you do it twice: he only needs to know how to say "again". Or think of a smith who forges tools to order: tell her the size, and she hands you back a tool.

            **The smallest program:**

            ```
            Func<int, int> heal = health => health + 10;
            Func<int, int> healTwice = Twice(heal);

            Console.WriteLine(healTwice(50));

            Func<T, T> Twice<T>(Func<T, T> step) => value => step(step(value));
            ```

            ```text
            70
            ```

            **Piece by piece:**

            - `Func<T, T> step` is Twice's parameter: a function that takes a T and gives back a T. That's the "takes a function" half.
            - The return type, `Func<T, T>`, is the "gives one back" half. Twice does both.
            - `value => step(step(value))` is the function it gives back: a lambda that runs step on value, then runs step again on the answer. It captures step, so it's a **closure** (lesson 3.6.6), and it still has step after Twice has finished.
            - `<T>` makes Twice a **generic method** (lesson 2.13.2). heal is a Func<int, int>, so here T is int. Handed a Func<string, string>, the same Twice works on text.
            - Calling Twice heals nobody: it only builds a new function. `healTwice(50)` runs it: heal turns 50 into 60, then 60 into 70.

            **Reading a signature.** A Func among the parameters means the method takes a function; a Func as the return type means it gives one back.

            **Two more tools.** A function factory gives back a new function each time it's called:

            ```
            Func<int, int> Plus(int bonus) => stat => stat + bonus;
            ```

            `Plus(5)` is a function that adds 5, and `Plus(20)` is one that adds 20, each with a bonus of its own. And Not takes a test and gives back its opposite:

            ```
            Func<T, bool> Not<T>(Func<T, bool> test) => item => !test(item);
            ```

            With `standing` a Func<Foe, bool>, `foes.Where(Not(standing))` gives the fallen.

            **Keep them pure.** Twice, Plus and Not change nothing and print nothing: they only make functions, and what they make is a **pure function** whenever its parts are (lesson 3.10.1). That's what lets you combine them any way you like.

            **The rules:**

            1. A function that takes a function, or gives one back, is a higher-order function.
            2. To take one, give a parameter a delegate type: a Func, an Action or a Predicate. To give one back, make the return type a Func or an Action, and return a lambda.
            3. A lambda you give back can use the parameters around it. It captures them, and keeps them after the method has finished.
            4. Make the tool generic when it doesn't care what type of value the function works on.
            5. Building a function runs nothing. Call what you get back.

            **Common mistakes:**

            - Calling the function instead of handing it over: `Twice<int>(heal(10))` hands Twice the number 20. That's **CS1503**, Argument 1: cannot convert from 'int' to 'System.Func<int, int>'. Pass heal, without brackets.
            - Forgetting to call what you got back. `Console.WriteLine(Plus(5));` compiles, but it prints the name of a .NET type instead of a number, because it prints the function itself. Call it: `Plus(5)(30)` is 35.
            - Leaving nothing to work T out from: `Twice(health => health + 10)` is **CS0411**: the type arguments can't be inferred from the usage. The lambda's parameter has no type, so nothing says what T is. Write `Twice<int>(health => health + 10)`, give the parameter a type, as in `Twice((int health) => health + 10)`, or pass a Func<int, int> variable, as the smallest program does.
            - Capturing a variable that changes later: `stat => stat + bonus` changes when bonus does (lesson 3.6.7). A factory's parameter is a new variable for every call, so each function it makes keeps its own value.
            """,
        UnderTheHood = """
            **Functions are objects.** A Func is a delegate, and a delegate is an object on the heap (unit 3.5). Passing one to Twice passes a reference, as with any other object, and the lambda Twice gives back keeps that reference. None of heal's code is copied.

            **Every call makes a new one.** Each call to Plus runs its body afresh, so the compiler makes a new hidden object to hold that call's bonus (lesson 3.6.6), and a new delegate that uses it. `Plus(5)` and `Plus(20)` are two separate objects that share one piece of code, each with its own bonus. That's why a factory's functions never get in each other's way.

            **Where you've met them.** .NET declares Where as `public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)` (lesson 3.9.10). It takes a function, so it's higher-order. So are Select, OrderBy and Aggregate, a List's Find and RemoveAll, and the Count you wrote in lesson 3.5.6.

            **The names.** "Higher-order" comes from mathematics: an ordinary function works on values, and a higher-order one works on functions, one level up. "First-class" means functions have the same rights as any other value. C# has had delegates from the start, and lambdas (lesson 3.6.1) made them short to write.
            """,
        Words =
        [
            new GlossaryWord("first-class function", "A function treated like any other value: kept in a variable, handed to a method or given back by one. Delegates make C#'s functions first-class."),
        ],
        Examples =
        [
            new WorkedExample(
                "Twice, for anything",
                """
                Func<int, int> heal = health => health + 10;
                Func<string, string> shout = line => line + "!";

                Func<int, int> healTwice = Twice(heal);
                Func<string, string> shoutTwice = Twice(shout);

                Console.WriteLine(healTwice(50));
                Console.WriteLine(shoutTwice("Charge"));
                Console.WriteLine(Twice(healTwice)(50));

                Func<T, T> Twice<T>(Func<T, T> step) => value => step(step(value));
                """,
                """
                This prints:

                ```text
                70
                Charge!!
                90
                ```

                heal and shout are two ordinary functions in variables: one adds 10 to a health, the other adds an exclamation mark to a line.

                `Twice(heal)` builds a new function, healTwice, without healing anything. heal is a Func<int, int>, so C# works out that T is int. `Twice(shout)` uses the very same Twice with T as string, because shout is a Func<string, string>.

                healTwice(50) runs heal twice: 50, 60, 70. shoutTwice("Charge") runs shout twice: Charge!, then Charge!!.

                The last line hands Twice a function Twice made itself. `Twice(healTwice)` runs healTwice twice, which runs heal four times, and the `(50)` straight after calls it at once: 50 becomes 90.

                **Try this:** add `Func<int, int> poison = health => health - 4;` and print `Twice(Twice(poison))(40)`. Work it out first: four doses.
                """),
            new WorkedExample(
                "Buffs from a factory",
                """
                int might = 10;

                List<(string Name, Func<int, int> Apply)> buffs =
                [
                    ("Ring of the bear", Plus(5)),
                    ("War cry", Plus(12)),
                    ("Berserk", Times(2))
                ];

                foreach (var (name, apply) in buffs)
                {
                    Console.WriteLine($"{name}: might {might} becomes {apply(might)}");
                }

                Func<int, int> Plus(int bonus) => stat => stat + bonus;

                Func<int, int> Times(int factor) => stat => stat * factor;
                """,
                """
                This prints:

                ```text
                Ring of the bear: might 10 becomes 15
                War cry: might 10 becomes 22
                Berserk: might 10 becomes 20
                ```

                Plus and Times are function factories: each call gives back a new function. `Plus(5)` makes a function that adds 5, and `Plus(12)` a separate one that adds 12. Each lambda captures the bonus of its own call, so the two never mix.

                The buffs live in a list of tuples (lesson 1.16.5), each a name and a Func<int, int>. The foreach takes each tuple apart into name and apply, and `apply(might)` calls whichever function that buff holds. The loop never needs to know which kind of buff it is.

                Without the factories, each buff would be a lambda of its own: `stat => stat + 5`, `stat => stat + 12`. The factory says the rule once, and each call only says the number.

                **Try this:** add `("Frenzy", Times(3))` to the list, and work out its line before you run it.
                """),
            new WorkedExample(
                "Turning a test round",
                """
                List<Foe> foes = [new Foe("Wolf", 0), new Foe("Bandit", 14), new Foe("Ghoul", 30), new Foe("Rat swarm", 0)];

                Func<Foe, bool> standing = foe => foe.Health > 0;
                Func<Foe, bool> fallen = Not(standing);

                IEnumerable<string> up = foes.Where(standing).Select(foe => foe.Name);
                IEnumerable<string> down = foes.Where(fallen).Select(foe => foe.Name);

                Console.WriteLine($"Standing: {string.Join(", ", up)}");
                Console.WriteLine($"Fallen: {string.Join(", ", down)}");

                Func<T, bool> Not<T>(Func<T, bool> test) => item => !test(item);

                record Foe(string Name, int Health);
                """,
                """
                This prints:

                ```text
                Standing: Bandit, Ghoul
                Fallen: Wolf, Rat swarm
                ```

                standing is a test, written once. `Not(standing)` takes that test and gives back a new one that answers the other way round: the lambda `item => !test(item)` calls standing and turns its answer over with `!`.

                Where is a higher-order function too: it takes a test. It's handed standing for the first line and fallen for the second, and neither line repeats the rule about health. If "standing" ever changes, say to `foe.Health > 5`, fallen changes with it.

                Not is generic, so T is worked out from standing: a Func<Foe, bool> makes T a Foe.

                **Try this:** make `Func<Foe, bool> stillUp = Not(fallen);` and print the names it keeps. Turning a test round twice gives you the test you started with.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Func<int, int> addThree = number => number + 3;
                Func<int, int> twice = Twice(addThree);
                Console.WriteLine(twice(10));

                Func<T, T> Twice<T>(Func<T, T> step) => value => step(step(value));
                """,
                "What does this print?",
                ["16", "13", "26", "It doesn't compile: Twice can't work out what T is"],
                0,
                "twice runs addThree two times: 10 becomes 13, and 13 becomes 16. T is worked out from addThree, which is a Func<int, int>, so it compiles."),
            new PredictQuestion(
                """
                Func<int, int> small = Plus(2);
                Func<int, int> big = Plus(20);
                Console.WriteLine($"{small(5)} {big(5)} {small(big(5))}");

                Func<int, int> Plus(int bonus) => stat => stat + bonus;
                """,
                "What does this print?",
                ["7 25 27", "7 25 25", "22 22 22", "7 25 47"],
                0,
                "Each call to Plus has its own bonus, kept by the lambda it gives back: small adds 2 and big adds 20. small(big(5)) adds 20, then 2: 27. The later call to Plus doesn't change the earlier function."),
            new PredictQuestion(
                """
                int calls = 0;
                Func<int, int> heal = health =>
                {
                    calls++;
                    return health + 10;
                };

                Func<int, int> healTwice = Twice(heal);
                Console.WriteLine(calls);
                Console.WriteLine(healTwice(50));
                Console.WriteLine(calls);

                Func<T, T> Twice<T>(Func<T, T> step) => value => step(step(value));
                """,
                "What does this print?",
                ["0, then 70, then 2", "2, then 70, then 2", "0, then 70, then 1", "2, then 70, then 4"],
                0,
                "Twice(heal) only builds a function, so heal hasn't run yet and calls is 0. healTwice(50) runs heal twice, giving 70 and counting 2 calls."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.10.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Twice, from scratch",
                Prompt = """
                    Write a generic method `Func<T, T> Twice<T>(Func<T, T> step)` that gives back a function running step twice. Use it with these two functions:

                    ```
                    Func<int, int> heal = health => health + 15;
                    Func<string, string> title = name => name + " the Brave";
                    ```

                    Make `healTwice` and `titleTwice` with Twice, then print healTwice for a health of 40, and titleTwice for "Ayla":

                    ```text
                    Health: 70
                    Ayla the Brave the Brave
                    ```
                    """,
                ExpectedOutput = "Health: 70\nAyla the Brave the Brave",
                MustContain = ["Func<T, T> Twice<T>(Func<T, T> step)", "Twice(heal)", "Twice(title)"],
                MustNotContain = ["70", "the Brave the Brave"],
                Hint = "Copy the shape of the smallest program: Twice gives back value => step(step(value)). heal is a Func<int, int>, so Twice(heal) works out T as int by itself, and Twice(title) works it out as string.",
                Solution = """
                    Func<int, int> heal = health => health + 15;
                    Func<string, string> title = name => name + " the Brave";

                    Func<int, int> healTwice = Twice(heal);
                    Func<string, string> titleTwice = Twice(title);

                    Console.WriteLine($"Health: {healTwice(40)}");
                    Console.WriteLine(titleTwice("Ayla"));

                    Func<T, T> Twice<T>(Func<T, T> step) => value => step(step(value));
                    """,
            },
            new Exercise
            {
                Id = "3.10.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A factory for bonuses",
                Prompt = """
                    Write a method `Func<int, int> Plus(int bonus)` that gives back a function adding bonus to the stat it's handed. Make a `ring` with `Plus(3)` and a `banner` with `Plus(8)`. With a variable `might` of 12, print might with the ring, with the banner, and with both (the banner's function called on the ring's answer):

                    ```text
                    With the ring: 15
                    With the banner: 20
                    With both: 23
                    ```
                    """,
                ExpectedOutput = "With the ring: 15\nWith the banner: 20\nWith both: 23",
                MustContain = ["Func<int, int> Plus(int bonus)", "Plus(3)", "Plus(8)"],
                MustNotContain = ["15", "20", "23"],
                Hint = "Plus gives back a lambda that uses its bonus: Func<int, int> Plus(int bonus) => stat => stat + bonus;. Then ring(might) is might with the ring, and banner(ring(might)) is both.",
                Solution = """
                    int might = 12;

                    Func<int, int> ring = Plus(3);
                    Func<int, int> banner = Plus(8);

                    Console.WriteLine($"With the ring: {ring(might)}");
                    Console.WriteLine($"With the banner: {banner(might)}");
                    Console.WriteLine($"With both: {banner(ring(might))}");

                    Func<int, int> Plus(int bonus) => stat => stat + bonus;
                    """,
            },
            new Exercise
            {
                Id = "3.10.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Turn the test round",
                Prompt = """
                    This program prints the quests that are done. Write the generic method `Func<T, bool> Not<T>(Func<T, bool> test)`, which gives back the opposite test, and use `Not(done)` with Where to print the open quests as well. Don't write a second test by hand. It should print:

                    ```text
                    Done: Wolves at the mill, Herbs for the healer
                    Open: The drowned bell, The lost lantern
                    ```
                    """,
                StarterCode = """
                    List<Quest> board =
                    [
                        new Quest("Wolves at the mill", true),
                        new Quest("The drowned bell", false),
                        new Quest("Herbs for the healer", true),
                        new Quest("The lost lantern", false)
                    ];

                    Func<Quest, bool> done = quest => quest.Done;

                    IEnumerable<string> finished = board.Where(done).Select(quest => quest.Title);
                    Console.WriteLine($"Done: {string.Join(", ", finished)}");

                    // Write Not<T> below the statements, and use Not(done) to print the open quests.

                    record Quest(string Title, bool Done);
                    """,
                ExpectedOutput = "Done: Wolves at the mill, Herbs for the healer\nOpen: The drowned bell, The lost lantern",
                MustContain = ["Func<T, bool> Not<T>(Func<T, bool> test)", "Not(done)"],
                MustNotContain = ["!quest.Done", "quest.Done == false", "The drowned bell, The lost"],
                Hint = "Not gives back a lambda that calls the test it was handed and turns the answer over: item => !test(item). Then board.Where(Not(done)) keeps the quests that aren't done.",
                Solution = """
                    List<Quest> board =
                    [
                        new Quest("Wolves at the mill", true),
                        new Quest("The drowned bell", false),
                        new Quest("Herbs for the healer", true),
                        new Quest("The lost lantern", false)
                    ];

                    Func<Quest, bool> done = quest => quest.Done;

                    IEnumerable<string> finished = board.Where(done).Select(quest => quest.Title);
                    IEnumerable<string> open = board.Where(Not(done)).Select(quest => quest.Title);
                    Console.WriteLine($"Done: {string.Join(", ", finished)}");
                    Console.WriteLine($"Open: {string.Join(", ", open)}");

                    Func<T, bool> Not<T>(Func<T, bool> test) => item => !test(item);

                    record Quest(string Title, bool Done);
                    """,
            },
            new Exercise
            {
                Id = "3.10.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Again and again",
                Prompt = """
                    Write a generic method `T Repeat<T>(int times, T start, Func<T, T> step)` that runs step on start, then on the answer, and so on, times times in all, with a for loop, and gives back the last answer. Use it with these two functions:

                    ```
                    Func<int, int> poison = health => health - 4;
                    Func<string, string> laugh = sound => sound + "ha";
                    ```

                    Call `Repeat(5, 60, poison)` and `Repeat(3, "Ha", laugh)`, and print:

                    ```text
                    After 5 ticks of poison: 40
                    Hahahaha
                    ```
                    """,
                ExpectedOutput = "After 5 ticks of poison: 40\nHahahaha",
                MustContain = ["T Repeat<T>(int times, T start, Func<T, T> step)", "Repeat(5, 60, poison)", "Repeat(3, \"Ha\", laugh)", "for ("],
                MustNotContain = ["40", "Hahahaha"],
                Hint = "Keep the answer so far in a local variable, T value = start;, and in the loop write value = step(value);. Here C# works out T from start, so the calls need no <int> or <string>.",
                Solution = """
                    Func<int, int> poison = health => health - 4;
                    Func<string, string> laugh = sound => sound + "ha";

                    Console.WriteLine($"After 5 ticks of poison: {Repeat(5, 60, poison)}");
                    Console.WriteLine(Repeat(3, "Ha", laugh));

                    T Repeat<T>(int times, T start, Func<T, T> step)
                    {
                        T value = start;
                        for (int i = 0; i < times; i++)
                        {
                            value = step(value);
                        }

                        return value;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: ready or not",
                Prompt = """
                    Without looking back, write a program with a record `Hero(string Name, int Level)` and this party:

                    ```
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5), new Hero("Dara", 2)];
                    ```

                    Write two higher-order functions: a factory `Func<Hero, bool> AtLeast(int level)`, which gives back a test for heroes of that level or more, and the generic `Func<T, bool> Not<T>(Func<T, bool> test)`. Make `ready` with `AtLeast(5)`, and print the names Where keeps for ready and for `Not(ready)`:

                    ```text
                    Ready for the crypt: Ayla, Cole
                    Still training: Bram, Dara
                    ```
                    """,
                ExpectedOutput = "Ready for the crypt: Ayla, Cole\nStill training: Bram, Dara",
                MustContain = ["Func<Hero, bool> AtLeast(int level)", "Func<T, bool> Not<T>(Func<T, bool> test)", "Not(ready)"],
                MustNotContain = ["Ayla, Cole", "Bram, Dara", "< 5", "< level"],
                Hint = "AtLeast gives back a lambda that uses its level: hero => hero.Level >= level. Not gives back item => !test(item). Then party.Where(Not(ready)) keeps the rest.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5), new Hero("Dara", 2)];

                    Func<Hero, bool> ready = AtLeast(5);
                    IEnumerable<string> crypt = party.Where(ready).Select(hero => hero.Name);
                    IEnumerable<string> training = party.Where(Not(ready)).Select(hero => hero.Name);

                    Console.WriteLine($"Ready for the crypt: {string.Join(", ", crypt)}");
                    Console.WriteLine($"Still training: {string.Join(", ", training)}");

                    Func<Hero, bool> AtLeast(int level) => hero => hero.Level >= level;

                    Func<T, bool> Not<T>(Func<T, bool> test) => item => !test(item);

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.10.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Buffs from factories",
                Prompt = """
                    Every buff in this program is a lambda of its own, and the rules repeat. Write two factories, `Func<int, int> Plus(int bonus)` and `Func<int, int> Times(int factor)`, and make all four buffs with them. Then add a fifth buff, a Blessing made with `Plus(6)`. It should print:

                    ```text
                    Ring of the bear: might 10 becomes 14
                    War cry: might 10 becomes 19
                    Giant's draught: might 10 becomes 20
                    Berserk: might 10 becomes 30
                    Blessing: might 10 becomes 16
                    ```
                    """,
                StarterCode = """
                    int might = 10;

                    List<(string Name, Func<int, int> Apply)> buffs =
                    [
                        ("Ring of the bear", stat => stat + 4),
                        ("War cry", stat => stat + 9),
                        ("Giant's draught", stat => stat * 2),
                        ("Berserk", stat => stat * 3)
                    ];

                    foreach (var (name, apply) in buffs)
                    {
                        Console.WriteLine($"{name}: might {might} becomes {apply(might)}");
                    }
                    """,
                ExpectedOutput = "Ring of the bear: might 10 becomes 14\nWar cry: might 10 becomes 19\nGiant's draught: might 10 becomes 20\nBerserk: might 10 becomes 30\nBlessing: might 10 becomes 16",
                MustContain = ["Func<int, int> Plus(int bonus)", "Func<int, int> Times(int factor)", "Plus(6)", "Times(3)"],
                MustNotContain = ["stat + 4", "stat + 9", "stat * 2", "stat * 3"],
                Hint = "Each factory gives back the rule with a parameter in place of the number: Func<int, int> Plus(int bonus) => stat => stat + bonus;. Then the list holds (\"War cry\", Plus(9)) and so on.",
                Solution = """
                    int might = 10;

                    List<(string Name, Func<int, int> Apply)> buffs =
                    [
                        ("Ring of the bear", Plus(4)),
                        ("War cry", Plus(9)),
                        ("Giant's draught", Times(2)),
                        ("Berserk", Times(3)),
                        ("Blessing", Plus(6))
                    ];

                    foreach (var (name, apply) in buffs)
                    {
                        Console.WriteLine($"{name}: might {might} becomes {apply(might)}");
                    }

                    Func<int, int> Plus(int bonus) => stat => stat + bonus;

                    Func<int, int> Times(int factor) => stat => stat * factor;
                    """,
            },
            new Exercise
            {
                Id = "3.10.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A potion that knows its limit",
                Prompt = """
                    Write a method `Func<int, int> Capped(Func<int, int> step, int max)` that takes a function and a maximum, and gives back a function that runs step and never gives back more than max (use Math.Min). Write the generic Twice from this lesson as well. Then, with this potion:

                    ```
                    Func<int, int> potion = health => health + 30;
                    ```

                    make `safePotion` with `Capped(potion, 100)` and `twoPotions` with `Capped(Twice(potion), 100)`. Print safePotion for the healths 50, 80 and 100, taken from an array with foreach, then twoPotions for 30 and for 60:

                    ```text
                    Potion at 50: 80
                    Potion at 80: 100
                    Potion at 100: 100
                    Two potions at 30: 90
                    Two potions at 60: 100
                    ```
                    """,
                ExpectedOutput = "Potion at 50: 80\nPotion at 80: 100\nPotion at 100: 100\nTwo potions at 30: 90\nTwo potions at 60: 100",
                MustContain = ["Func<int, int> Capped(Func<int, int> step, int max)", "Func<T, T> Twice<T>(Func<T, T> step)", "Capped(Twice(potion), 100)", "Math.Min(", "foreach ("],
                MustNotContain = ["at 50: 80", "at 80: 100", ": 90"],
                Hint = "Capped both takes a function and gives one back: health => Math.Min(max, step(health)). Twice(potion) is itself a Func<int, int>, so it can go straight into Capped.",
                Solution = """
                    Func<int, int> potion = health => health + 30;
                    Func<int, int> safePotion = Capped(potion, 100);
                    Func<int, int> twoPotions = Capped(Twice(potion), 100);

                    int[] starts = [50, 80, 100];
                    foreach (int start in starts)
                    {
                        Console.WriteLine($"Potion at {start}: {safePotion(start)}");
                    }

                    Console.WriteLine($"Two potions at 30: {twoPotions(30)}");
                    Console.WriteLine($"Two potions at 60: {twoPotions(60)}");

                    Func<int, int> Capped(Func<int, int> step, int max) => health => Math.Min(max, step(health));

                    Func<T, T> Twice<T>(Func<T, T> step) => value => step(step(value));
                    """,
            },
            new Exercise
            {
                Id = "3.10.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The hunting board",
                Prompt = """
                    The hunters' lodge posts which beasts a level 4 hunter can take on. Write a program with a record `Monster(string Name, string Family, int Level)` and this bestiary:

                    ```
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1),
                        new Monster("Wolf", "Beast", 2),
                        new Monster("Bandit", "Humanoid", 4),
                        new Monster("Ghoul", "Undead", 5),
                        new Monster("Cave bear", "Beast", 6),
                        new Monster("Ash wraith", "Spirit", 7),
                        new Monster("Grave knight", "Undead", 9)
                    ];
                    ```

                    Write these higher-order functions:

                    - a factory `Func<Monster, bool> UpToLevel(int level)`, a test for monsters of that level or lower;
                    - the generic `Func<T, bool> Not<T>(Func<T, bool> test)`;
                    - the generic `Func<T, bool> Both<T>(Func<T, bool> first, Func<T, bool> second)`, a test that passes only when both tests pass.

                    Make `beast`, a test for the Beast family, and `safe` with `UpToLevel(4)`. Then write a method `void Show(string label, List<Monster> monsters, Func<Monster, bool> test)` that prints the label and the names of the monsters that pass the test, and call it with `Both(beast, safe)`, `Both(Not(beast), safe)` and `Not(safe)`:

                    ```text
                    Beasts you can hunt: Rat swarm, Wolf
                    Others you can face: Bandit
                    Too strong for now: Ghoul, Cave bear, Ash wraith, Grave knight
                    ```
                    """,
                ExpectedOutput = "Beasts you can hunt: Rat swarm, Wolf\nOthers you can face: Bandit\nToo strong for now: Ghoul, Cave bear, Ash wraith, Grave knight",
                MustContain = ["Func<Monster, bool> UpToLevel(int level)", "Func<T, bool> Not<T>(Func<T, bool> test)", "Func<T, bool> Both<T>(Func<T, bool> first, Func<T, bool> second)", "Both(Not(beast), safe)", "Not(safe)"],
                MustNotContain = ["Rat swarm, Wolf", "Ghoul, Cave bear", "<= 4", "!= \"Beast\""],
                Hint = "Both gives back item => first(item) && second(item). Every test is a Func<Monster, bool>, so Show can hand any of them to Where: monsters.Where(test).Select(monster => monster.Name).",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1),
                        new Monster("Wolf", "Beast", 2),
                        new Monster("Bandit", "Humanoid", 4),
                        new Monster("Ghoul", "Undead", 5),
                        new Monster("Cave bear", "Beast", 6),
                        new Monster("Ash wraith", "Spirit", 7),
                        new Monster("Grave knight", "Undead", 9)
                    ];

                    Func<Monster, bool> beast = monster => monster.Family == "Beast";
                    Func<Monster, bool> safe = UpToLevel(4);

                    Show("Beasts you can hunt", bestiary, Both(beast, safe));
                    Show("Others you can face", bestiary, Both(Not(beast), safe));
                    Show("Too strong for now", bestiary, Not(safe));

                    void Show(string label, List<Monster> monsters, Func<Monster, bool> test)
                    {
                        IEnumerable<string> names = monsters.Where(test).Select(monster => monster.Name);
                        Console.WriteLine($"{label}: {string.Join(", ", names)}");
                    }

                    Func<Monster, bool> UpToLevel(int level) => monster => monster.Level <= level;

                    Func<T, bool> Not<T>(Func<T, bool> test) => item => !test(item);

                    Func<T, bool> Both<T>(Func<T, bool> first, Func<T, bool> second) => item => first(item) && second(item);

                    record Monster(string Name, string Family, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.10.3.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Spell modifiers",
                Prompt = """
                    In Emberfall, a spell turns the caster's power into damage, so it's a Func<int, int>. A modifier is a higher-order function: it takes a spell and gives back a stronger spell. Write a program with `const int Lore = 10;` and these two spells:

                    ```
                    Func<int, int> spark = power => power + 8;
                    Func<int, int> frostbite = power => power * 2;
                    ```

                    Write two modifiers:

                    - `Func<int, int> Empowered(Func<int, int> spell)`, which gives back a spell that casts spell and adds 6 to its damage;
                    - `Func<int, int> Focused(Func<int, int> spell)`, which gives back a spell that casts spell with 4 more power.

                    Put the spells in a `List<(string Name, Func<int, int> Spell)>` called spellbook, named "Spark" and "Frostbite". For each one, print its damage at Lore, then the damage of its empowered, focused, and empowered focused forms, using `Empowered(Focused(...))` for the last:

                    ```text
                    Spark: 18
                    Empowered spark: 24
                    Focused spark: 22
                    Empowered focused spark: 28
                    Frostbite: 20
                    Empowered frostbite: 26
                    Focused frostbite: 28
                    Empowered focused frostbite: 34
                    ```
                    """,
                ExpectedOutput = "Spark: 18\nEmpowered spark: 24\nFocused spark: 22\nEmpowered focused spark: 28\nFrostbite: 20\nEmpowered frostbite: 26\nFocused frostbite: 28\nEmpowered focused frostbite: 34",
                MustContain = ["Func<int, int> Empowered(Func<int, int> spell)", "Func<int, int> Focused(Func<int, int> spell)", "Empowered(Focused(", "List<(string Name, Func<int, int> Spell)> spellbook"],
                MustNotContain = ["24", "28", "34"],
                Hint = "Each modifier gives back a lambda that calls the spell it was handed: power => spell(power) + 6 adds to the damage, and power => spell(power + 4) adds to the power. For the names in lower case, use ToLower.",
                Solution = """
                    const int Lore = 10;

                    Func<int, int> spark = power => power + 8;
                    Func<int, int> frostbite = power => power * 2;

                    List<(string Name, Func<int, int> Spell)> spellbook = [("Spark", spark), ("Frostbite", frostbite)];

                    foreach (var (name, cast) in spellbook)
                    {
                        string lower = name.ToLower();
                        Console.WriteLine($"{name}: {cast(Lore)}");
                        Console.WriteLine($"Empowered {lower}: {Empowered(cast)(Lore)}");
                        Console.WriteLine($"Focused {lower}: {Focused(cast)(Lore)}");
                        Console.WriteLine($"Empowered focused {lower}: {Empowered(Focused(cast))(Lore)}");
                    }

                    Func<int, int> Empowered(Func<int, int> spell) => power => spell(power) + 6;

                    Func<int, int> Focused(Func<int, int> spell) => power => spell(power + 4);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.10.3.d1",
                Prompt = """
                    This program should print `70`, but it doesn't compile: error **CS1503**, Argument 1: cannot convert from 'int' to 'System.Func<int, int>'. Fix the call to Twice.
                    """,
                BrokenCode = """
                    Func<int, int> heal = health => health + 10;
                    Func<int, int> healTwice = Twice<int>(heal(10));

                    Console.WriteLine(healTwice(50));

                    Func<T, T> Twice<T>(Func<T, T> step) => value => step(step(value));
                    """,
                ExpectedOutput = "70",
                Hint = "heal(10) calls heal there and then, and hands Twice its answer, the number 20. Twice wants the function itself, so pass its name without brackets.",
                Solution = """
                    Func<int, int> heal = health => health + 10;
                    Func<int, int> healTwice = Twice<int>(heal);

                    Console.WriteLine(healTwice(50));

                    Func<T, T> Twice<T>(Func<T, T> step) => value => step(step(value));
                    """,
            },
            new DebugDrill
            {
                Id = "3.10.3.d2",
                Prompt = """
                    The ring should add 5 to a stat and the banner 50, so this program should print:

                    ```text
                    Ring: 15
                    Banner: 60
                    ```

                    It prints `Ring: 60` instead. Fix it by writing a factory, `Func<int, int> Plus(int bonus)`, and making both buffs with it.
                    """,
                BrokenCode = """
                    int bonus = 5;
                    Func<int, int> ring = stat => stat + bonus;

                    bonus = 50;
                    Func<int, int> banner = stat => stat + bonus;

                    Console.WriteLine($"Ring: {ring(10)}");
                    Console.WriteLine($"Banner: {banner(10)}");
                    """,
                ExpectedOutput = "Ring: 15\nBanner: 60",
                Hint = "Both lambdas capture the same variable, bonus, and see its latest value: 50. A factory's parameter is a new variable for every call, so Plus(5) and Plus(50) each keep their own.",
                Solution = """
                    Func<int, int> ring = Plus(5);
                    Func<int, int> banner = Plus(50);

                    Console.WriteLine($"Ring: {ring(10)}");
                    Console.WriteLine($"Banner: {banner(10)}");

                    Func<int, int> Plus(int bonus) => stat => stat + bonus;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes a function a higher-order function?",
                null,
                ["It takes a function as a parameter, or gives one back", "It's generic, with a type parameter such as T", "It's called more than once", "It's written as a lambda"],
                0,
                "Higher-order means it works on functions: it's handed one, gives one back, or both. Twice does both; Where takes one."),
            new QuizQuestion(
                "What does Plus give back?",
                "Func<int, int> Plus(int bonus) => stat => stat + bonus;",
                ["A function that adds bonus to whatever stat it's handed", "An int: the stat plus the bonus", "The bonus, kept for later", "Nothing: a method with two arrows doesn't compile"],
                0,
                "Its return type is a Func<int, int>, and everything after the first arrow is that function: the lambda stat => stat + bonus, which keeps its own bonus."),
            new QuizQuestion(
                "Why is this line error CS0411?",
                "Func<int, int> healTwice = Twice(health => health + 10);",
                ["Nothing says what T is: the lambda's parameter has no type, and the variable the result goes into doesn't count", "Twice can't take a lambda, only a method", "A lambda handed to a method must have braces", "Twice gives back a function, which can't go in a variable"],
                0,
                "C# works T out from the arguments only. A lambda with an untyped parameter gives it nothing to go on. Write Twice<int>(...), type the parameter, or pass a Func<int, int> variable."),
            new QuizQuestion(
                "heal adds 10 to a health. What happens to anyone's health when this line runs?",
                "Func<int, int> healTwice = Twice(heal);",
                ["Nothing: Twice only builds a new function, and heal runs when that function is called", "It goes up by 20", "It goes up by 10, and the second heal waits", "It doesn't compile without a health to heal"],
                0,
                "Building a function runs nothing. heal runs twice each time healTwice is called, and not before."),
            new QuizQuestion(
                "Which of these is a higher-order function?",
                null,
                ["Where, because it takes a test as a lambda", "ToList, because it makes a list", "Count() with no arguments, because it walks the sequence", "string.Join, because it joins strings"],
                0,
                "Where's parameter is a Func<T, bool>, so it takes a function. The others take only values."),
        ],
        RecapCards =
        [
            new RecapCard("3.10.3.c1", "What is a higher-order function?", "A function that takes a function as a parameter, or gives one back, such as Where, or Twice."),
            new RecapCard("3.10.3.c2", "How do you write a method that gives back a function?", "Make its return type a Func and give back a lambda: Func<int, int> Plus(int bonus) => stat => stat + bonus;."),
            new RecapCard("3.10.3.c3", "Why don't Plus(5) and Plus(20) get in each other's way?", "Each call has its own bonus parameter, and the lambda it gives back captures that one, so each function keeps its own value."),
            new RecapCard("3.10.3.c4", "Why is Twice(x => x + 1) CS0411, and how do you fix it?", "Nothing says what T is. Write Twice<int>(...), give the parameter a type, or pass a typed Func variable."),
            new RecapCard("3.10.3.c5", "What does it mean that C#'s functions are first-class?", "They're values like any other: delegates can be kept in variables, handed to methods and given back by them."),
        ],
    };

    private static LessonContent FunctionComposition() => new()
    {
        LessonId = "3.10.4",
        Concept = """
            **Function composition** is joining two functions into one that runs the first, then runs the second on its result. Of the functions that take functions and give them back (lesson 3.10.3), it's the one you'll reach for most.

            **Why you'd want it.** Game rules come in small pieces. A potion heals 30 health, and health can't go over 100. A blow loses some force to armour, and the log turns the number into a line. Each piece is a small pure function (lesson 3.10.1), easy to check on its own. But a potion is always "heal, then cap", and you want that as one function, to keep in a variable or put in a list of potions.

            Think of a mill. The grinder turns grain into rough meal, and the sifter turns meal into flour. Bolt the sifter under the grinder's spout, and you have one machine: grain in, flour out.

            **By hand.** A lambda can join two functions:

            ```
            Func<int, int> heal = health => health + 30;
            Func<int, int> cap = health => Math.Min(health, 100);
            Func<int, int> drink = health => cap(heal(health));

            Console.WriteLine(drink(50));
            Console.WriteLine(drink(90));
            ```

            ```text
            80
            100
            ```

            drink hands its health to heal, and heal's answer to cap. Read `cap(heal(health))` from the inside out: heal runs first, though it's written second.

            **A tool for it.** Joining is so common that it's worth writing once, as a generic **extension method** on Func, in the way lesson 3.9.10 wrote LINQ methods:

            ```
            Func<int, int> drink = heal.Then(cap);

            static class FuncExtensions
            {
                public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                    value => second(first(value));
            }
            ```

            **Piece by piece:**

            - FuncExtensions is a static class at the bottom of the file, like any class of extension methods.
            - Then has three type parameters. T1 is what the first function takes, and T2 is what it gives back. T3 is what the second function gives back. The second takes a T2, so what comes out of the first is exactly what goes into the second.
            - `this Func<T1, T2> first` makes Then an extension method on every Func with one parameter, so you call it with a dot: `heal.Then(cap)`.
            - It gives back a `Func<T1, T3>`: a new function that takes what the first takes, and gives back what the second gives back.
            - The body is one lambda, `value => second(first(value))`: the join by hand, written once for every type.

            `heal.Then(cap)` reads in the order things happen: heal, then cap. That's why it's called Then.

            **The types must line up.** The first's result is the second's parameter. Joining a Func<int, int> to a Func<int, string> gives a Func<int, string>: a number in, a line of text out. The other way round doesn't compile: the second would want an int, and the first gives back a string.

            **The order matters.** "Add 10, then double" turns 5 into 30; "double, then add 10" turns it into 20. `addTen.Then(doubled)` and `doubled.Then(addTen)` are different functions.

            **Nothing runs yet.** Then builds a function and calls nothing. heal and cap run when you call drink, and every time you call it.

            **Joining a whole list.** Aggregate (lesson 3.9.7) joins any number of steps, in order: `steps.Aggregate(identity, (all, next) => all.Then(next))`. The seed is an **identity function**: a function that gives back exactly what it's handed, such as `value => value`. Joining it to another function changes nothing, so it's the place to start, as 0 is for a sum. An empty list gives back the seed itself; without a seed, an empty list would stop the program with an InvalidOperationException.

            **The rules:**

            1. `first.Then(second)` gives back a new function that runs first, then runs second on its result.
            2. The first's result type must be the second's parameter type. The joined function takes the first's parameter and gives back the second's result.
            3. Order matters: `a.Then(b)` runs a first.
            4. Joining runs nothing. The joined function runs both every time it's called.
            5. Call Then on a Func variable. What you join to it can be a variable, a lambda or a method's name.
            6. To join a list, use Aggregate with an identity function as the seed.

            **Common mistakes:**

            - The wrong order: `cap.Then(heal)` caps first and heals afterwards, so health goes over 100. It compiles; only the numbers are wrong.
            - The wrong type for the result: `Func<int, int> strike = armour.Then(describe);`, when describe gives back a string, is **CS0029**, Cannot implicitly convert type 'System.Func<int, string>' to 'System.Func<int, int>'. A joined function gives back what the second one gives back.
            - Calling Then straight on a lambda, such as `(health => health + 30).Then(cap)`, or on a method's name. It doesn't compile: keep the first function in a Func variable.
            - Printing the joined function instead of calling it: `Console.WriteLine(drink);` prints the name of a .NET type, not a number. Write `drink(50)`.
            """,
        UnderTheHood = """
            **A closure holds the pair.** Then's lambda uses first and second, which aren't its own parameters, so it captures them: it's a **closure** (lesson 3.6.6). Each call to Then makes a new delegate holding its own pair. Only references are kept, so joining copies no code and costs very little.

            **One call becomes three.** Calling drink(50) calls Then's lambda, which calls heal and then cap. Joining a list of five steps with Aggregate makes lambdas inside lambdas, five deep, and one call goes through them all. For game rules, the cost is far too small to notice.

            **Pure in, pure out.** If both functions are pure (lesson 3.10.1), the joined one is too: the same argument gives the same answer, and nothing outside changes. That's why composition suits functional programming so well: small pieces you can check one at a time, joined into bigger ones you can trust.

            **The mathematicians' way round.** In maths, joining is written g ∘ f and said "g after f": f runs first. That's the opposite order to Then, which is written in the order things happen. If you meet a method called Compose in someone else's code, check which of its two functions it runs first.
            """,
        Words =
        [
            new GlossaryWord("identity function", "A function that gives back exactly what it's handed, such as x => x. Joining it to another function changes nothing."),
        ],
        Examples =
        [
            new WorkedExample(
                "Heal, then cap",
                """
                Func<int, int> heal = health => health + 30;
                Func<int, int> cap = health => Math.Min(health, 100);

                Func<int, int> byHand = health => cap(heal(health));
                Func<int, int> joined = heal.Then(cap);

                Console.WriteLine($"By hand: {byHand(50)} and {byHand(90)}");
                Console.WriteLine($"With Then: {joined(50)} and {joined(90)}");

                static class FuncExtensions
                {
                    public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                        value => second(first(value));
                }
                """,
                """
                This prints:

                ```text
                By hand: 80 and 100
                With Then: 80 and 100
                ```

                heal and cap are two small pure functions. byHand joins them with a lambda of its own: it calls heal, and hands the answer to cap. joined does exactly the same, made by Then.

                In `heal.Then(cap)`, heal is first and cap is second. Both are Func<int, int>, so T1, T2 and T3 are all int, and joined is a Func<int, int> too. Calling joined(90) runs heal, which gives 120, then cap, which gives 100.

                No healing happens on the line that makes joined. The two WriteLines are where heal and cap run: twice each for byHand, and twice each for joined.

                **Try this:** make a second potion, `cap.Then(heal)`, and print it for 90. Capping first lets the health reach 120.
                """),
            new WorkedExample(
                "From a number to a line",
                """
                Func<int, int> armour = damage => Math.Max(1, damage - 6);
                Func<int, string> describe = damage => damage >= 20
                    ? $"A crushing blow: {damage} damage."
                    : $"A hit: {damage} damage.";

                Func<int, string> blowToLine = armour.Then(describe);

                Console.WriteLine(blowToLine(30));
                Console.WriteLine(blowToLine(14));
                Console.WriteLine(blowToLine(4));

                static class FuncExtensions
                {
                    public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                        value => second(first(value));
                }
                """,
                """
                This prints:

                ```text
                A crushing blow: 24 damage.
                A hit: 8 damage.
                A hit: 1 damage.
                ```

                The type changes along the way. armour takes an int and gives back an int: the damage after 6 points of armour, but never less than 1. describe takes that int and gives back a string.

                So in `armour.Then(describe)`, T1 is int, T2 is int and T3 is string, and blowToLine is a Func<int, string>: a number in, a line of the combat log out. A blow of 30 loses 6 to armour, and 24 is a crushing blow. A blow of 4 would drop to -2, so Math.Max keeps it at 1.

                **Try this:** write `describe.Then(armour)` instead. It doesn't compile: describe gives back a string, and armour wants an int.
                """),
            new WorkedExample(
                "Blessings joined into one",
                """
                List<Func<int, int>> blessings =
                [
                    might => might + 2,
                    might => might * 2,
                    might => Math.Min(might, 30)
                ];

                Func<int, int> identity = might => might;
                Func<int, int> blessed = blessings.Aggregate(identity, (all, next) => all.Then(next));

                Console.WriteLine($"Might 8 becomes {blessed(8)}");
                Console.WriteLine($"Might 14 becomes {blessed(14)}");

                List<Func<int, int>> none = [];
                Func<int, int> unchanged = none.Aggregate(identity, (all, next) => all.Then(next));
                Console.WriteLine($"No blessings: might 8 stays {unchanged(8)}");

                static class FuncExtensions
                {
                    public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                        value => second(first(value));
                }
                """,
                """
                This prints:

                ```text
                Might 8 becomes 20
                Might 14 becomes 30
                No blessings: might 8 stays 8
                ```

                The shrine's three blessings are a list of Func<int, int>: add 2, double, and cap at 30. Aggregate starts its accumulator at identity, a function that changes nothing, and joins each blessing onto the end with Then. The result is one function that runs all three, in the list's order.

                Might 8 becomes 10, then 20, and stays under the cap. Might 14 becomes 16, then 32, and the cap brings it down to 30.

                An empty list leaves Aggregate nothing to join, so it gives back the seed: identity itself. Might 8 stays 8, and nothing stops the program.

                **Try this:** move the cap to the front of the list, and work out what might 14 becomes before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Func<int, int> addTen = gold => gold + 10;
                Func<int, int> doubled = gold => gold * 2;

                Func<int, int> first = addTen.Then(doubled);
                Func<int, int> second = doubled.Then(addTen);

                Console.WriteLine($"{first(5)} {second(5)}");
                """,
                "With the lesson's Then, what does this print?",
                ["30 20", "20 30", "30 30", "20 20"],
                0,
                "first adds 10 and then doubles: 5 + 10 is 15, and 15 × 2 is 30. second doubles and then adds 10: 5 × 2 is 10, and 10 + 10 is 20. The same two functions, joined in a different order, are different functions."),
            new PredictQuestion(
                """
                Func<int, string> name = level => $"level {level}";
                Func<string, string> shout = text => text.ToUpper() + "!";

                Func<int, string> herald = name.Then(shout);
                Console.WriteLine(herald(7));
                """,
                "With the lesson's Then, what does this print?",
                ["LEVEL 7!", "level 7!", "LEVEL 7", "It doesn't compile: name gives back a string"],
                0,
                "name turns 7 into \"level 7\", and shout takes a string, so the types line up: herald is a Func<int, string>. shout then turns \"level 7\" into \"LEVEL 7!\"."),
            new PredictQuestion(
                """
                List<Func<int, int>> steps = [damage => damage - 3, damage => damage * 2];
                Func<int, int> identity = damage => damage;

                Func<int, int> joined = steps.Aggregate(identity, (all, next) => all.Then(next));
                Console.WriteLine(joined(10));
                """,
                "With the lesson's Then, what does this print?",
                ["14", "17", "10", "20"],
                0,
                "Aggregate starts from identity and joins the steps in the list's order, so joined takes 3 off first and doubles after: 10 − 3 is 7, and 7 × 2 is 14. Doubling first would give 17."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.10.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Join two by hand",
                Prompt = """
                    Write a program with two lambdas, each a `Func<int, int>`: `sharpen`, which adds 4 to the damage it's handed, and `armour`, which takes 3 off it. Then, without Then, join them by hand into a third `Func<int, int>` called `strike`, which sharpens first and takes the armour off afterwards. Print strike's damage for blows of 10 and 20:

                    ```text
                    Strike 10: 11
                    Strike 20: 21
                    ```
                    """,
                ExpectedOutput = "Strike 10: 11\nStrike 20: 21",
                MustContain = ["Func<int, int> strike", "armour(sharpen("],
                MustNotContain = [".Then(", ": 11", ": 21"],
                Hint = "strike is a lambda that calls one function inside the other: damage => armour(sharpen(damage)). The inner call runs first.",
                Solution = """
                    Func<int, int> sharpen = damage => damage + 4;
                    Func<int, int> armour = damage => damage - 3;
                    Func<int, int> strike = damage => armour(sharpen(damage));

                    Console.WriteLine($"Strike 10: {strike(10)}");
                    Console.WriteLine($"Strike 20: {strike(20)}");
                    """,
            },
            new Exercise
            {
                Id = "3.10.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Write Then",
                Prompt = """
                    Write the static class `FuncExtensions` with the extension method `Then` from the lesson, and use it. Make two `Func<int, int>` lambdas: `brew`, which adds 25 to the health it's handed, and `cap`, which keeps health at 60 or below with Math.Min. Join them with `brew.Then(cap)` into a `Func<int, int>` called `drink`, and print:

                    ```text
                    At 20 health: 45
                    At 50 health: 60
                    ```
                    """,
                ExpectedOutput = "At 20 health: 45\nAt 50 health: 60",
                MustContain = ["static class FuncExtensions", "Then<T1, T2, T3>", "brew.Then(cap)"],
                MustNotContain = ["health: 45", "health: 60"],
                Hint = "Then takes this Func<T1, T2> first and Func<T2, T3> second, and gives back a Func<T1, T3>: the lambda value => second(first(value)). The class goes at the bottom of the file.",
                Solution = """
                    Func<int, int> brew = health => health + 25;
                    Func<int, int> cap = health => Math.Min(health, 60);
                    Func<int, int> drink = brew.Then(cap);

                    Console.WriteLine($"At 20 health: {drink(20)}");
                    Console.WriteLine($"At 50 health: {drink(50)}");

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The trader's order",
                Prompt = """
                    The trader should double the price first, then take 4 gold off. This program joins the two the wrong way round, so it prints 12 and 42. Fix the join so it prints:

                    ```text
                    A 10 gold dagger sells for 16 gold.
                    A 25 gold shield sells for 46 gold.
                    ```
                    """,
                StarterCode = """
                    Func<int, int> markUp = price => price * 2;
                    Func<int, int> discount = price => price - 4;

                    // The trader doubles the price first, then takes 4 off.
                    Func<int, int> sell = discount.Then(markUp);

                    Console.WriteLine($"A 10 gold dagger sells for {sell(10)} gold.");
                    Console.WriteLine($"A 25 gold shield sells for {sell(25)} gold.");

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
                ExpectedOutput = "A 10 gold dagger sells for 16 gold.\nA 25 gold shield sells for 46 gold.",
                MustContain = ["markUp.Then(discount)"],
                MustNotContain = ["16 gold", "46 gold"],
                Hint = "a.Then(b) runs a first. Which of the two should run first?",
                Solution = """
                    Func<int, int> markUp = price => price * 2;
                    Func<int, int> discount = price => price - 4;

                    // The trader doubles the price first, then takes 4 off.
                    Func<int, int> sell = markUp.Then(discount);

                    Console.WriteLine($"A 10 gold dagger sells for {sell(10)} gold.");
                    Console.WriteLine($"A 25 gold shield sells for {sell(25)} gold.");

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A number in, a line out",
                Prompt = """
                    Write a program with the FuncExtensions class from the lesson and two lambdas:

                    - `armour`, a `Func<int, int>` that takes 5 off the damage, but never goes below 0 (use Math.Max);
                    - `line`, a `Func<int, string>` that gives back `The blow glances off.` for 0 damage, and `It lands for N.` for any other damage N.

                    Join them with Then into a `Func<int, string>` called `report`, and print report for blows of 18, 5 and 9:

                    ```text
                    It lands for 13.
                    The blow glances off.
                    It lands for 4.
                    ```
                    """,
                ExpectedOutput = "It lands for 13.\nThe blow glances off.\nIt lands for 4.",
                MustContain = ["Func<int, string> report", "armour.Then(line)", "static class FuncExtensions"],
                MustNotContain = ["for 13", "for 4."],
                Hint = "line can use the conditional operator: damage == 0 ? \"The blow glances off.\" : $\"It lands for {damage}.\". armour.Then(line) takes an int and gives back what line gives back: a string.",
                Solution = """
                    Func<int, int> armour = damage => Math.Max(0, damage - 5);
                    Func<int, string> line = damage => damage == 0 ? "The blow glances off." : $"It lands for {damage}.";
                    Func<int, string> report = armour.Then(line);

                    Console.WriteLine(report(18));
                    Console.WriteLine(report(5));
                    Console.WriteLine(report(9));

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three in a row",
                Prompt = """
                    Without looking back, write a program with the FuncExtensions class and its Then method, and three lambdas:

                    - `bonus`, a `Func<int, int>` that adds 15 XP for finishing a quest;
                    - `rested`, a `Func<int, int>` that adds half again for a rested hero: `xp * 3 / 2`;
                    - `show`, a `Func<int, string>` that gives back `You gain N XP.`.

                    Join all three, in that order, into a `Func<int, string>` called `award`, with two calls to Then in one chain, and print award for 30 and for 50 XP:

                    ```text
                    You gain 67 XP.
                    You gain 97 XP.
                    ```
                    """,
                ExpectedOutput = "You gain 67 XP.\nYou gain 97 XP.",
                MustContain = ["static class FuncExtensions", "Func<int, string> award", "bonus.Then(rested).Then(show)"],
                MustNotContain = ["67", "97"],
                Hint = "bonus.Then(rested) is a Func<int, int>, so you can call Then on it again: bonus.Then(rested).Then(show). Integer division drops the half: 45 × 3 / 2 is 67.",
                Solution = """
                    Func<int, int> bonus = xp => xp + 15;
                    Func<int, int> rested = xp => xp * 3 / 2;
                    Func<int, string> show = xp => $"You gain {xp} XP.";

                    Func<int, string> award = bonus.Then(rested).Then(show);

                    Console.WriteLine(award(30));
                    Console.WriteLine(award(50));

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A shield of wards",
                Prompt = """
                    A blow passes through three wards, kept in a list, but there's no shield yet, so this doesn't compile: **CS0103**, The name 'shield' does not exist in the current context. Join the wards into one `Func<int, int>` called `shield`, with Aggregate, Then, and a `Func<int, int>` called `identity` that gives back what it's handed as the seed. It should print:

                    ```text
                    A 20 point blow: 12
                    A 4 point blow: 1
                    ```
                    """,
                StarterCode = """
                    List<Func<int, int>> wards =
                    [
                        damage => damage - 4,
                        damage => damage * 3 / 4,
                        damage => Math.Max(1, damage)
                    ];

                    // Join the wards into shield here.

                    Console.WriteLine($"A 20 point blow: {shield(20)}");
                    Console.WriteLine($"A 4 point blow: {shield(4)}");

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
                ExpectedOutput = "A 20 point blow: 12\nA 4 point blow: 1",
                MustContain = ["Func<int, int> identity", ".Aggregate(identity", ".Then("],
                MustNotContain = ["blow: 12", "blow: 1"],
                Hint = "The seed is Func<int, int> identity = damage => damage;. Then wards.Aggregate(identity, (all, next) => all.Then(next)) joins each ward onto the end, in the list's order.",
                Solution = """
                    List<Func<int, int>> wards =
                    [
                        damage => damage - 4,
                        damage => damage * 3 / 4,
                        damage => Math.Max(1, damage)
                    ];

                    Func<int, int> identity = damage => damage;
                    Func<int, int> shield = wards.Aggregate(identity, (all, next) => all.Then(next));

                    Console.WriteLine($"A 20 point blow: {shield(20)}");
                    Console.WriteLine($"A 4 point blow: {shield(4)}");

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Same steps, different orders",
                Prompt = """
                    Write a program with the FuncExtensions class and a method `Func<int, int> JoinAll(List<Func<int, int>> steps)` that joins the steps, in order, with Aggregate and Then, starting from an identity function.

                    Then make two `Func<int, int>` lambdas: `sharpen`, which adds 5 to the damage, and `heavy`, which doubles it. Use JoinAll to make three weapons: `sword` from `[sharpen, heavy]`, `axe` from `[heavy, sharpen]`, and `stick` from an empty list, `JoinAll([])`. Print each one's damage for a blow of 10:

                    ```text
                    Sword: 30
                    Axe: 25
                    Stick: 10
                    ```
                    """,
                ExpectedOutput = "Sword: 30\nAxe: 25\nStick: 10",
                MustContain = ["Func<int, int> JoinAll(List<Func<int, int>> steps)", ".Aggregate(", ".Then(", "JoinAll([])"],
                MustNotContain = ["30", "25"],
                Hint = "Inside JoinAll, declare Func<int, int> identity = damage => damage; and return steps.Aggregate(identity, (all, next) => all.Then(next));. An empty list gives back the identity, so the stick changes nothing.",
                Solution = """
                    Func<int, int> sharpen = damage => damage + 5;
                    Func<int, int> heavy = damage => damage * 2;

                    Func<int, int> sword = JoinAll([sharpen, heavy]);
                    Func<int, int> axe = JoinAll([heavy, sharpen]);
                    Func<int, int> stick = JoinAll([]);

                    Console.WriteLine($"Sword: {sword(10)}");
                    Console.WriteLine($"Axe: {axe(10)}");
                    Console.WriteLine($"Stick: {stick(10)}");

                    Func<int, int> JoinAll(List<Func<int, int>> steps)
                    {
                        Func<int, int> identity = damage => damage;
                        return steps.Aggregate(identity, (all, next) => all.Then(next));
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Runes on a blade",
                Prompt = """
                    The smith's rune book says what each rune does to a blow, and each sword lists its runes in the order they act. Write a program with the FuncExtensions class, a record `Sword(string Name, string[] Runes)`, a constant `BaseDamage` of 12, and this book and armoury:

                    ```
                    Dictionary<string, Func<int, int>> runes = new()
                    {
                        ["ember"] = damage => damage + 6,
                        ["frost"] = damage => damage * 3 / 2,
                        ["thorn"] = damage => damage + 2,
                        ["dull"] = damage => damage - 4
                    };

                    List<Sword> armoury =
                    [
                        new Sword("Plain blade", []),
                        new Sword("Emberfang", ["ember", "thorn"]),
                        new Sword("Winter's edge", ["thorn", "frost"]),
                        new Sword("Old cleaver", ["dull", "frost", "ember"])
                    ];
                    ```

                    Write a method `Func<int, int> Enchant(string[] names, Dictionary<string, Func<int, int>> book)` that looks up each rune named, in order, and joins them all into one function with Aggregate and Then, starting from an identity function. Then, for each sword, enchant it and print how hard it hits from the base damage:

                    ```text
                    Plain blade hits for 12.
                    Emberfang hits for 20.
                    Winter's edge hits for 21.
                    Old cleaver hits for 18.
                    ```
                    """,
                ExpectedOutput = "Plain blade hits for 12.\nEmberfang hits for 20.\nWinter's edge hits for 21.\nOld cleaver hits for 18.",
                MustContain = ["static class FuncExtensions", "Func<int, int> Enchant(", ".Aggregate(", ".Then(", "record Sword"],
                MustNotContain = ["for 12", "for 20", "for 21", "for 18"],
                Hint = "names.Select(name => book[name]) turns the rune names into a sequence of Func<int, int>. Aggregate that, from an identity seed, with (all, next) => all.Then(next). A sword with no runes gets the identity back.",
                Solution = """
                    const int BaseDamage = 12;

                    Dictionary<string, Func<int, int>> runes = new()
                    {
                        ["ember"] = damage => damage + 6,
                        ["frost"] = damage => damage * 3 / 2,
                        ["thorn"] = damage => damage + 2,
                        ["dull"] = damage => damage - 4
                    };

                    List<Sword> armoury =
                    [
                        new Sword("Plain blade", []),
                        new Sword("Emberfang", ["ember", "thorn"]),
                        new Sword("Winter's edge", ["thorn", "frost"]),
                        new Sword("Old cleaver", ["dull", "frost", "ember"])
                    ];

                    foreach (Sword sword in armoury)
                    {
                        Func<int, int> enchanted = Enchant(sword.Runes, runes);
                        Console.WriteLine($"{sword.Name} hits for {enchanted(BaseDamage)}.");
                    }

                    Func<int, int> Enchant(string[] names, Dictionary<string, Func<int, int>> book)
                    {
                        Func<int, int> identity = damage => damage;
                        return names.Select(name => book[name]).Aggregate(identity, (all, next) => all.Then(next));
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    record Sword(string Name, string[] Runes);
                    """,
            },
            new Exercise
            {
                Id = "3.10.4.e9",
                Tier = ExerciseTier.Challenge,
                Title = "From nested calls to Then",
                Prompt = """
                    This spellbook builds each spell by hand, with calls inside calls that read from the inside out. Add the FuncExtensions class, and rewrite spark and blast with Then, so each reads in the order its steps happen. Then add a third spell, a `Func<int, string>` called `surge`, which amplifies twice, then wards, then describes, and print it too:

                    ```text
                    Spark: 5 damage
                    Blast: 18 damage
                    Surge: 32 damage
                    ```
                    """,
                StarterCode = """
                    Func<int, int> focus = power => power + 3;
                    Func<int, int> amplify = power => power * 2;
                    Func<int, int> ward = power => Math.Max(1, power - 8);
                    Func<int, string> describe = power => $"{power} damage";

                    Func<int, string> spark = power => describe(ward(focus(power)));
                    Func<int, string> blast = power => describe(ward(amplify(focus(power))));

                    Console.WriteLine($"Spark: {spark(10)}");
                    Console.WriteLine($"Blast: {blast(10)}");
                    """,
                ExpectedOutput = "Spark: 5 damage\nBlast: 18 damage\nSurge: 32 damage",
                MustContain = ["static class FuncExtensions", "Func<int, string> surge", ".Then("],
                MustNotContain = ["describe(ward(", "32 damage"],
                Hint = "Read each nested call from the inside out to find its order: spark is focus, then ward, then describe, which is focus.Then(ward).Then(describe). surge starts amplify.Then(amplify).",
                Solution = """
                    Func<int, int> focus = power => power + 3;
                    Func<int, int> amplify = power => power * 2;
                    Func<int, int> ward = power => Math.Max(1, power - 8);
                    Func<int, string> describe = power => $"{power} damage";

                    Func<int, string> spark = focus.Then(ward).Then(describe);
                    Func<int, string> blast = focus.Then(amplify).Then(ward).Then(describe);
                    Func<int, string> surge = amplify.Then(amplify).Then(ward).Then(describe);

                    Console.WriteLine($"Spark: {spark(10)}");
                    Console.WriteLine($"Blast: {blast(10)}");
                    Console.WriteLine($"Surge: {surge(10)}");

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.10.4.d1",
                Prompt = """
                    A potion heals 40, and health can't go over 100. This program should print:

                    ```text
                    Ayla: 100 health
                    Bram: 70 health
                    ```

                    It prints `Ayla: 110 health` instead. Fix it.
                    """,
                BrokenCode = """
                    Func<int, int> heal = health => health + 40;
                    Func<int, int> cap = health => Math.Min(health, 100);
                    Func<int, int> drinkPotion = cap.Then(heal);

                    Console.WriteLine($"Ayla: {drinkPotion(70)} health");
                    Console.WriteLine($"Bram: {drinkPotion(30)} health");

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
                ExpectedOutput = "Ayla: 100 health\nBram: 70 health",
                Hint = "a.Then(b) runs a first. Here the cap runs before the heal, so nothing caps the healed health.",
                Solution = """
                    Func<int, int> heal = health => health + 40;
                    Func<int, int> cap = health => Math.Min(health, 100);
                    Func<int, int> drinkPotion = heal.Then(cap);

                    Console.WriteLine($"Ayla: {drinkPotion(70)} health");
                    Console.WriteLine($"Bram: {drinkPotion(30)} health");

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.10.4.d2",
                Prompt = """
                    This program should print:

                    ```text
                    The wolf takes 11 damage.
                    The wolf takes 5 damage.
                    ```

                    It doesn't compile: error **CS0029**, Cannot implicitly convert type 'System.Func<int, string>' to 'System.Func<int, int>'. Fix it.
                    """,
                BrokenCode = """
                    Func<int, int> armour = damage => Math.Max(0, damage - 4);
                    Func<int, string> describe = damage => $"The wolf takes {damage} damage.";

                    Func<int, int> strike = armour.Then(describe);

                    Console.WriteLine(strike(15));
                    Console.WriteLine(strike(9));

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
                ExpectedOutput = "The wolf takes 11 damage.\nThe wolf takes 5 damage.",
                Hint = "A joined function takes what the first takes and gives back what the second gives back. What does describe give back?",
                Solution = """
                    Func<int, int> armour = damage => Math.Max(0, damage - 4);
                    Func<int, string> describe = damage => $"The wolf takes {damage} damage.";

                    Func<int, string> strike = armour.Then(describe);

                    Console.WriteLine(strike(15));
                    Console.WriteLine(strike(9));

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is function composition?",
                null,
                ["Joining two functions into one that runs the first, then runs the second on its result", "Calling two functions at the same time, side by side", "Writing one function inside another function's body", "Choosing one of two functions with a condition"],
                0,
                "Composing f and g makes a new function: hand it a value, and it runs f on it, then g on f's answer."),
            new QuizQuestion(
                "What type is strike?",
                "Func<int, int> armour = damage => damage - 5;\nFunc<int, string> describe = damage => $\"{damage} damage\";\nvar strike = armour.Then(describe);",
                ["Func<int, string>", "Func<int, int>", "Func<string, int>", "string"],
                0,
                "The joined function takes what the first takes, an int, and gives back what the second gives back, a string. Nothing has run yet, so it's a function, not a string."),
            new QuizQuestion(
                "What happens when this line runs?",
                "Func<int, int> joined = heal.Then(cap);",
                ["A new function is made; heal and cap only run when joined is called", "heal runs, then cap, and joined holds the answer", "cap runs first, then heal", "heal is changed so that it always calls cap afterwards"],
                0,
                "Then builds a function and calls nothing. heal and cap run each time joined is called, in that order. heal itself doesn't change."),
            new QuizQuestion(
                "Why does this join start from an identity function?",
                "Func<int, int> identity = value => value;\nFunc<int, int> joined = steps.Aggregate(identity, (all, next) => all.Then(next));",
                ["Joining it changes nothing, and an empty list then gives a function that changes nothing", "Aggregate runs the seed last, after every step", "So the steps are joined in reverse order", "So joined can only be called once"],
                0,
                "The identity gives back what it's handed, so joining the steps onto it leaves them as they are. With no steps, Aggregate gives back the seed, which is still a working function. Without a seed, an empty list stops the program."),
            new QuizQuestion(
                "heal adds 30 health, and cap keeps health at 100 or below. Which makes a potion that heals, then caps?",
                null,
                ["heal.Then(cap)", "cap.Then(heal)", "heal(cap)", "cap(heal)"],
                0,
                "a.Then(b) runs a first, so heal.Then(cap) heals and then caps. cap.Then(heal) caps first, so health can end over 100. heal(cap) and cap(heal) hand a function where a number is wanted, so they don't compile."),
        ],
        RecapCards =
        [
            new RecapCard("3.10.4.c1", "What is function composition?", "Joining two functions into one that runs the first, then runs the second on its result, as heal.Then(cap) does."),
            new RecapCard("3.10.4.c2", "How is Then written?", "As a generic extension method: Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) => value => second(first(value));."),
            new RecapCard("3.10.4.c3", "What must line up when you join two functions?", "The first's result type must be the second's parameter type. The joined function takes the first's parameter and gives back the second's result."),
            new RecapCard("3.10.4.c4", "How do you join a whole list of functions?", "steps.Aggregate(identity, (all, next) => all.Then(next)), with an identity function such as value => value as the seed, so an empty list changes nothing."),
        ],
    };

    private static LessonContent Pipelines() => new()
    {
        LessonId = "3.10.5",
        Concept = """
            A **pipeline** is a set of steps that run one after another, each working on what the step before it gave back. You've built them over sequences already: lesson 3.8.11 called a LINQ chain such as `.Where(...).OrderBy(...).Select(...)` a pipeline. This lesson builds them for a single value, such as one blow in a fight.

            **Why you'd want it.** In Emberfall a blow goes through several steps before it lands: the hero's hit, doubled if the foe is weak to it, less the foe's armour, and never less than 1. Each step is a small pure function (lesson 3.10.1). Written as calls inside calls, they read backwards:

            ```
            int damage = AtLeastOne(Armour(Weakness(16)));
            ```

            Weakness runs first, yet it's written last.

            Think of a forge line. One smith heats the blade, the next hammers it, the next quenches it in water, and the last polishes it. Each works only on what the smith before handed over, and you read the line from start to end, in the order the work is done.

            **The smallest program:**

            ```
            int start = 16;
            int damage = start.Pipe(Weakness).Pipe(Armour).Pipe(AtLeastOne);
            Console.WriteLine(damage);

            int Weakness(int hit) => hit * 2;

            int Armour(int hit) => hit - 5;

            int AtLeastOne(int hit) => Math.Max(1, hit);

            static class PipeExtensions
            {
                public static TResult Pipe<T, TResult>(this T value, Func<T, TResult> next) => next(value);
            }
            ```

            ```text
            27
            ```

            **Piece by piece:**

            - Pipe is a generic extension method, like the LINQ methods of your own in lesson 3.9.10. `this T value` means it works on a value of any type: an int, a string, a hero.
            - Its second parameter, next, is the step: a Func that takes a T and gives back a TResult. Pipe calls the step on the value and hands back the answer. That's all it does: `start.Pipe(Weakness)` is `Weakness(start)`.
            - Each Pipe gives back a value, so the next Pipe has something to work on: 16 doubled is 32, less 5 armour is 27, and 27 is at least 1.
            - The steps are method groups. C# knows T is int from start, so it can work out what each method gives back.
            - The chain reads from left to right, in the order the steps run, like method chaining (lesson 1.9.2).

            **Steps as data.** A Pipe chain is fixed when you write it. Keep the steps in a list instead, and they become data: values you can choose, count and label while the program runs. Run them with a foreach, keeping each answer:

            ```
            List<Func<int, int>> steps = [Weakness, Armour, AtLeastOne];
            int damage = 16;
            foreach (Func<int, int> step in steps)
            {
                damage = step(damage);
            }
            ```

            Or let Aggregate (lesson 3.9.7) do the walking, with the damage so far as its accumulator: `int damage = steps.Aggregate(16, (value, step) => step(value));`. Now a foe that isn't weak simply gets a list without the Weakness step. And a list of `(string Label, Func<int, int> Step)` tuples can print the value after every step: a trace of the blow, for the combat log.

            **Pipeline or composition?** Lesson 3.10.4 joined steps into one function with Then, and a joined function runs nothing until it's called. A pipeline sends a value through the steps now. Join the same three steps with Then, call the result on 16, and you get the same 27. Use a pipeline for a value you have now, and a joined function to keep and call later.

            **The rules:**

            1. A pipeline runs its steps in order, each on what the step before gave back.
            2. `value.Pipe(step)` is `step(value)`, so a chain of Pipe calls reads in the order the steps run.
            3. Steps in a list are data. Run them with foreach and `value = step(value);`, or with `steps.Aggregate(start, (value, step) => step(value))`.
            4. Steps kept as data can be chosen while the program runs, and labelled for a trace.
            5. Each step's result type must be the next step's parameter type.
            6. Keep every step pure, so the pipeline can be run again, reordered and traced without surprises.

            **Common mistakes:**

            - Steps in the wrong order. Armour before Weakness gives (16 − 5) × 2 = 22, not 27. It compiles and runs; only the number is wrong.
            - `step(damage);` on a line of its own inside the loop. The step's answer is thrown away, so damage never changes, and there's no error.
            - A step with a side effect, such as one that prints. It prints every time the pipeline runs, even when you only wanted a trace or a total.
            - Steps whose types don't line up. After a step that gives back a string, a step that takes an int doesn't compile: there's no int to hand it.
            - Aggregate's lambda with its parameters the wrong way round. The first is always the accumulator (lesson 3.9.7).
            """,
        UnderTheHood = """
            **Pipe is one call.** The compiler turns `start.Pipe(Weakness)` into `PipeExtensions.Pipe(start, Weakness)`, as it does for every extension method (lesson 3.9.10), and Pipe calls Weakness once. So a Pipe chain does exactly what the nested calls do, in the same order. Only the order you read them in changes.

            **Aggregate is the loop.** `steps.Aggregate(16, (value, step) => step(value))` is the foreach loop with its middle line handed over as a lambda: the seed is the starting damage, and each step's answer becomes the accumulator for the next step.

            **Other languages.** F# has an operator for exactly this, `|>`: the value on its left is handed to the function on its right, and a chain of them reads like a chain of Pipe calls. Pipe brings the same habit to C#.

            **When the work happens.** A LINQ pipeline over a sequence is lazy: nothing runs until something walks it (lesson 3.8.9). A pipeline for one value, with Pipe, foreach or Aggregate, runs at once, there and then.

            **Why pure steps matter here.** A trace runs the steps to print each stage, and the real blow may run them again. Pure steps give the same numbers both times. A step that printed, or changed a hero's health, would do it twice.
            """,
        Examples =
        [
            new WorkedExample(
                "Inside out, or in order",
                """
                int start = 16;

                int nested = AtLeastOne(Armour(Weakness(start)));
                int piped = start.Pipe(Weakness).Pipe(Armour).Pipe(AtLeastOne);

                Console.WriteLine($"Nested: {nested}");
                Console.WriteLine($"Piped: {piped}");

                int Weakness(int hit) => hit * 2;

                int Armour(int hit) => hit - 5;

                int AtLeastOne(int hit) => Math.Max(1, hit);

                static class PipeExtensions
                {
                    public static TResult Pipe<T, TResult>(this T value, Func<T, TResult> next) => next(value);
                }
                """,
                """
                This prints:

                ```text
                Nested: 27
                Piped: 27
                ```

                Both lines run the same three steps on 16, in the same order, so both give 27. Only the reading differs.

                `AtLeastOne(Armour(Weakness(start)))` has to be read from the inside out: Weakness(16) is 32, Armour(32) is 27, and AtLeastOne(27) is 27. The Pipe chain says the same thing from left to right: start, then Weakness, then Armour, then AtLeastOne.

                Each `.Pipe(...)` hands the value so far to the method in its brackets, and gives back that method's answer, so the next Pipe has something to work on. PipeExtensions sits at the bottom of the file, after the local functions, because in a file with top-level statements every class comes after them (lesson 1.13.1).

                **Try this:** swap `.Pipe(Weakness)` and `.Pipe(Armour)` in the piped line, and work out the new number before you run it.
                """),
            new WorkedExample(
                "Steps chosen for each foe",
                """
                const int Blow = 14;
                Foe[] foes = [new Foe("Wolf", 2, false), new Foe("Skeleton", 4, true), new Foe("Revenant", 9, true)];

                foreach (Foe foe in foes)
                {
                    List<Func<int, int>> steps = StepsFor(foe);
                    int damage = Blow;
                    foreach (Func<int, int> step in steps)
                    {
                        damage = step(damage);
                    }

                    Console.WriteLine($"{foe.Name}: {steps.Count} steps, {damage} damage");
                }

                List<Func<int, int>> StepsFor(Foe target)
                {
                    List<Func<int, int>> chosen = [];
                    if (target.Brittle)
                    {
                        chosen.Add(Doubled);
                    }

                    chosen.Add(Minus(target.Armour));
                    chosen.Add(AtLeastOne);
                    return chosen;
                }

                int Doubled(int hit) => hit * 2;

                Func<int, int> Minus(int armour) => hit => hit - armour;

                int AtLeastOne(int hit) => Math.Max(1, hit);

                record Foe(string Name, int Armour, bool Brittle);
                """,
                """
                This prints:

                ```text
                Wolf: 2 steps, 12 damage
                Skeleton: 3 steps, 24 damage
                Revenant: 3 steps, 19 damage
                ```

                A hammer blow of 14 lands on three foes. Skeletons and revenants are brittle, and a hammer does brittle foes double damage. A wolf isn't brittle.

                StepsFor builds a new list of steps for each foe while the program runs. The doubling step goes in only for a brittle foe. Then comes that foe's armour, and last the floor of 1. Minus is a higher-order function (lesson 3.10.3): it gives back a step that remembers this foe's armour.

                The inner foreach is the pipeline: each step works on the damage the step before left, and `damage = step(damage);` keeps the answer. The wolf's pipeline has two steps: 14 less 2 is 12. The revenant's has three: 14 doubled is 28, less 9 is 19.

                **Try this:** add `new Foe("Rat swarm", 20, false)` to the array, and work out its line first. Which step earns its place?
                """),
            new WorkedExample(
                "A trace for the combat log",
                """
                List<(string Label, Func<int, int> Step)> steps =
                [
                    ("critical", hit => hit * 2),
                    ("armour 6", hit => hit - 6),
                    ("shield", hit => hit * 3 / 4),
                    ("at least 1", hit => Math.Max(1, hit))
                ];

                int damage = 16;
                Console.WriteLine($"start: {damage}");
                foreach (var (label, step) in steps)
                {
                    damage = step(damage);
                    Console.WriteLine($"{label}: {damage}");
                }

                int total = steps.Aggregate(16, (value, pair) => pair.Step(value));
                Console.WriteLine($"Aggregate agrees: {total}");
                """,
                """
                This prints:

                ```text
                start: 16
                critical: 32
                armour 6: 26
                shield: 19
                at least 1: 19
                Aggregate agrees: 19
                ```

                Each step is a tuple (lesson 1.16.5): a label for the log, and the step itself, written as a lambda. The list's type says so: `(string Label, Func<int, int> Step)`.

                `foreach (var (label, step) in steps)` unpacks each tuple into its two parts, as deconstruction did in lesson 1.16.6. The loop runs the step, keeps its answer and prints it with its label, so you can watch the blow change at every stage. The shield turns a quarter of what's left: 26 × 3 is 78, and 78 / 4 is 19 in integer division.

                The last two lines run the same pipeline again with Aggregate, seeded with 16. Its lambda is handed the damage so far and a whole tuple, pair, and calls `pair.Step`. The steps are pure, so running them twice gives the same 19.

                **Try this:** add `("blessed", hit => hit + 5)` between critical and armour, and work out the new trace before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int start = 10;
                int damage = start.Pipe(AddFive).Pipe(Doubled);
                Console.WriteLine(damage);

                int AddFive(int hit) => hit + 5;

                int Doubled(int hit) => hit * 2;

                static class PipeExtensions
                {
                    public static TResult Pipe<T, TResult>(this T value, Func<T, TResult> next) => next(value);
                }
                """,
                "What does this print?",
                ["30", "25", "20", "It doesn't compile: Pipe needs a lambda, not a method's name"],
                0,
                "A Pipe chain runs from left to right: AddFive first, so 10 + 5 is 15, then Doubled makes 30. 25 would be Doubled first. Method groups are fine as steps, because start fixes T as int."),
            new PredictQuestion(
                """
                List<Func<int, int>> steps = [hit => hit + 4, hit => hit * 3];
                int damage = 5;
                foreach (Func<int, int> step in steps)
                {
                    step(damage);
                }

                Console.WriteLine(damage);
                """,
                "What does this print?",
                ["5", "27", "19", "It doesn't compile: a step's answer must be stored"],
                0,
                "Each step gives back a new number, but the loop throws it away: step(damage); doesn't change damage. With damage = step(damage); it would print 27: 5 + 4 is 9, and 9 × 3 is 27."),
            new PredictQuestion(
                """
                List<Func<int, int>> steps = [hit => hit - 3, hit => hit * 2, hit => Math.Max(1, hit)];
                Console.WriteLine(steps.Aggregate(8, (value, step) => step(value)));
                Console.WriteLine(steps.Aggregate(2, (value, step) => step(value)));
                """,
                "What does this print?",
                ["10, then 1", "10, then -2", "13, then 1", "It doesn't compile: the seed must be a Func<int, int>"],
                0,
                "The seed is the starting value, and each step works on the one before: 8 − 3 is 5, doubled is 10, and 10 is at least 1. From 2: −1, then −2, then the last step lifts it to 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.10.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first Pipe chain",
                Prompt = """
                    Write a program with the `PipeExtensions` class from the lesson, and three local functions: `Hone`, which adds 4 to a hit; `Doubled`, which doubles it; and `Armour`, which takes 6 off. Start from `int start = 11;`, send it through Hone, Doubled and Armour, in that order, with Pipe, and print:

                    ```text
                    Damage: 24
                    ```
                    """,
                ExpectedOutput = "Damage: 24",
                MustContain = ["static class PipeExtensions", ".Pipe(Hone)", ".Pipe(Doubled)", ".Pipe(Armour)"],
                MustNotContain = ["24"],
                Hint = "Copy the shape of the first example: start.Pipe(Hone) hands 11 to Hone, and each .Pipe after it works on the answer before. Pipe itself is one line: public static TResult Pipe<T, TResult>(this T value, Func<T, TResult> next) => next(value);",
                Solution = """
                    int start = 11;
                    int damage = start.Pipe(Hone).Pipe(Doubled).Pipe(Armour);
                    Console.WriteLine($"Damage: {damage}");

                    int Hone(int hit) => hit + 4;

                    int Doubled(int hit) => hit * 2;

                    int Armour(int hit) => hit - 6;

                    static class PipeExtensions
                    {
                        public static TResult Pipe<T, TResult>(this T value, Func<T, TResult> next) => next(value);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Read it in order",
                Prompt = """
                    This program runs three steps as calls inside calls, which reads backwards. Rewrite the line that works out damage as one Pipe chain that starts from start and runs Critical, then Armour, then AtLeastOne. It should still print:

                    ```text
                    The blow lands for 22.
                    ```
                    """,
                StarterCode = """
                    int start = 20;
                    int damage = AtLeastOne(Armour(Critical(start)));
                    Console.WriteLine($"The blow lands for {damage}.");

                    int Critical(int hit) => hit * 3 / 2;

                    int Armour(int hit) => hit - 8;

                    int AtLeastOne(int hit) => Math.Max(1, hit);

                    static class PipeExtensions
                    {
                        public static TResult Pipe<T, TResult>(this T value, Func<T, TResult> next) => next(value);
                    }
                    """,
                ExpectedOutput = "The blow lands for 22.",
                MustContain = [".Pipe(Critical)", ".Pipe(Armour)", ".Pipe(AtLeastOne)"],
                MustNotContain = ["AtLeastOne(Armour("],
                Hint = "The innermost call runs first, so it's the first Pipe: start.Pipe(Critical). Then add the other two in the order they run.",
                Solution = """
                    int start = 20;
                    int damage = start.Pipe(Critical).Pipe(Armour).Pipe(AtLeastOne);
                    Console.WriteLine($"The blow lands for {damage}.");

                    int Critical(int hit) => hit * 3 / 2;

                    int Armour(int hit) => hit - 8;

                    int AtLeastOne(int hit) => Math.Max(1, hit);

                    static class PipeExtensions
                    {
                        public static TResult Pipe<T, TResult>(this T value, Func<T, TResult> next) => next(value);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A list of steps",
                Prompt = """
                    Write a program with a `List<Func<int, int>>` called `steps`, holding three lambdas in this order: one that adds 3 (a whetstone), one that doubles (a battle cry) and one that takes 4 off (the ogre's thick hide). Start with `int damage = 9;`, and run the steps in order with foreach, storing each answer in damage and printing it. After the loop, print the final damage:

                    ```text
                    Damage now 12
                    Damage now 24
                    Damage now 20
                    Final: 20
                    ```
                    """,
                ExpectedOutput = "Damage now 12\nDamage now 24\nDamage now 20\nFinal: 20",
                MustContain = ["List<Func<int, int>> steps", "foreach ("],
                MustNotContain = ["Final: 20", "Damage now 12", "Damage now 24"],
                Hint = "Copy the loop from the Concept: foreach (Func<int, int> step in steps), and inside it damage = step(damage); then print damage. The last line goes after the loop.",
                Solution = """
                    List<Func<int, int>> steps = [hit => hit + 3, hit => hit * 2, hit => hit - 4];

                    int damage = 9;
                    foreach (Func<int, int> step in steps)
                    {
                        damage = step(damage);
                        Console.WriteLine($"Damage now {damage}");
                    }

                    Console.WriteLine($"Final: {damage}");
                    """,
            },
            new Exercise
            {
                Id = "3.10.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Potions through Aggregate",
                Prompt = """
                    A potion's healing goes through three steps: the herbs add 6, the brewer's blessing doubles it, and no potion can heal more than 30. Write a program with these steps as a `List<Func<int, int>>` of lambdas, and an array of two potions, `int[] potions = [12, 5];`. For each potion, run the steps with Aggregate, seeded with the potion's strength, and print:

                    ```text
                    A 12-point potion heals 30.
                    A 5-point potion heals 22.
                    ```

                    Don't walk the steps with a foreach of your own: let Aggregate do it.
                    """,
                ExpectedOutput = "A 12-point potion heals 30.\nA 5-point potion heals 22.",
                MustContain = [".Aggregate(", "List<Func<int, int>>"],
                MustNotContain = ["heals 30", "heals 22", " in steps)"],
                Hint = "steps.Aggregate(potion, (amount, step) => step(amount)): the seed is the potion's strength, the first parameter is the healing so far, and each step's answer becomes the next amount. Math.Min(30, heal) is the cap.",
                Solution = """
                    List<Func<int, int>> steps = [heal => heal + 6, heal => heal * 2, heal => Math.Min(30, heal)];
                    int[] potions = [12, 5];

                    foreach (int potion in potions)
                    {
                        int healed = steps.Aggregate(potion, (amount, step) => step(amount));
                        Console.WriteLine($"A {potion}-point potion heals {healed}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a price that turns into words",
                Prompt = """
                    Without looking back, write the `PipeExtensions` class with its Pipe method, and three local functions: `Haggle`, which takes a tenth off a price with `gold * 9 / 10`; `AddToll`, which adds 2 gold for the bridge; and `Describe`, which turns a price into a line such as `The trader asks 7 gold.`. Start from `int price = 40;`, pipe it through all three into a string called `offer`, and print it:

                    ```text
                    The trader asks 38 gold.
                    ```

                    The last step gives back a string, not an int: Pipe's TResult changes with it.
                    """,
                ExpectedOutput = "The trader asks 38 gold.",
                MustContain = ["static class PipeExtensions", ".Pipe(Haggle)", ".Pipe(Describe)", "string offer"],
                MustNotContain = ["38"],
                Hint = "Pipe takes the value as this T value and the step as a Func<T, TResult>, and gives back next(value). Describe is string Describe(int gold) => $\"The trader asks {gold} gold.\";",
                Solution = """
                    int price = 40;
                    string offer = price.Pipe(Haggle).Pipe(AddToll).Pipe(Describe);
                    Console.WriteLine(offer);

                    int Haggle(int gold) => gold * 9 / 10;

                    int AddToll(int gold) => gold + 2;

                    string Describe(int gold) => $"The trader asks {gold} gold.";

                    static class PipeExtensions
                    {
                        public static TResult Pipe<T, TResult>(this T value, Func<T, TResult> next) => next(value);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Weak foes get one more step",
                Prompt = """
                    Ghouls and slimes are weak to this blow, so for them it should be doubled first, before their armour. Finish StepsFor so that it adds a doubling step at the start of the list, but only when the target is weak, with `if (target.Weak)`. It should print:

                    ```text
                    Wolf takes 10.
                    Ghoul takes 21.
                    Slime takes 25.
                    ```
                    """,
                StarterCode = """
                    const int Blow = 13;
                    Foe[] foes = [new Foe("Wolf", 3, false), new Foe("Ghoul", 5, true), new Foe("Slime", 1, true)];

                    foreach (Foe foe in foes)
                    {
                        List<Func<int, int>> steps = StepsFor(foe);
                        int damage = Blow;
                        foreach (Func<int, int> step in steps)
                        {
                            damage = step(damage);
                        }

                        Console.WriteLine($"{foe.Name} takes {damage}.");
                    }

                    List<Func<int, int>> StepsFor(Foe target)
                    {
                        // Add a doubling step first, but only when the target is weak.
                        List<Func<int, int>> chosen = [];
                        chosen.Add(hit => hit - target.Armour);
                        chosen.Add(hit => Math.Max(1, hit));
                        return chosen;
                    }

                    record Foe(string Name, int Armour, bool Weak);
                    """,
                ExpectedOutput = "Wolf takes 10.\nGhoul takes 21.\nSlime takes 25.",
                MustContain = ["if (target.Weak)"],
                MustNotContain = ["takes 21", "takes 25"],
                Hint = "Straight after the list is made, add an if: when target.Weak is true, chosen.Add(hit => hit * 2);. Steps run in the order they were added, so it has to come before the armour step.",
                Solution = """
                    const int Blow = 13;
                    Foe[] foes = [new Foe("Wolf", 3, false), new Foe("Ghoul", 5, true), new Foe("Slime", 1, true)];

                    foreach (Foe foe in foes)
                    {
                        List<Func<int, int>> steps = StepsFor(foe);
                        int damage = Blow;
                        foreach (Func<int, int> step in steps)
                        {
                            damage = step(damage);
                        }

                        Console.WriteLine($"{foe.Name} takes {damage}.");
                    }

                    List<Func<int, int>> StepsFor(Foe target)
                    {
                        List<Func<int, int>> chosen = [];
                        if (target.Weak)
                        {
                            chosen.Add(hit => hit * 2);
                        }

                        chosen.Add(hit => hit - target.Armour);
                        chosen.Add(hit => Math.Max(1, hit));
                        return chosen;
                    }

                    record Foe(string Name, int Armour, bool Weak);
                    """,
            },
            new Exercise
            {
                Id = "3.10.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Trace the potion",
                Prompt = """
                    Write a program that traces Bram's potion through labelled steps. Keep them in a `List<(string Label, Func<int, int> Step)>`, in this order: `brewer's skill` adds 5, `blessing` doubles, and `cap of 40` keeps it to 40 at most. Start from 20, print the start, then each step's label with the healing after it, then the last line:

                    ```text
                    potion: 20
                    brewer's skill: 25
                    blessing: 50
                    cap of 40: 40
                    Bram heals 40.
                    ```
                    """,
                ExpectedOutput = "potion: 20\nbrewer's skill: 25\nblessing: 50\ncap of 40: 40\nBram heals 40.",
                MustContain = ["List<(string Label, Func<int, int> Step)>", "foreach ("],
                MustNotContain = ["Bram heals 40", ": 25", ": 50"],
                Hint = "Each item is a tuple such as (\"blessing\", heal => heal * 2). foreach (var (label, step) in steps) unpacks each one; inside, store step(amount) and print it with its label. Math.Min(40, heal) is the cap.",
                Solution = """
                    List<(string Label, Func<int, int> Step)> steps =
                    [
                        ("brewer's skill", heal => heal + 5),
                        ("blessing", heal => heal * 2),
                        ("cap of 40", heal => Math.Min(40, heal))
                    ];

                    int amount = 20;
                    Console.WriteLine($"potion: {amount}");
                    foreach (var (label, step) in steps)
                    {
                        amount = step(amount);
                        Console.WriteLine($"{label}: {amount}");
                    }

                    Console.WriteLine($"Bram heals {amount}.");
                    """,
            },
            new Exercise
            {
                Id = "3.10.5.e8",
                Tier = ExerciseTier.Stretch,
                Title = "The pipeline and the joined function agree",
                Prompt = """
                    This program runs a pipeline of three steps on a blow of 16. Add the `FuncExtensions` class from lesson 3.10.4. Then join the same steps into one `Func<int, int>` called `whole`, with Aggregate, using an identity function kept in a variable called `identity` as the seed. Print `Joined: ` with whole(16), to check it agrees with the pipeline, then use whole on each blow in `int[] blows = [10, 3, 0];`. It should print:

                    ```text
                    Pipeline: 26
                    Joined: 26
                    10 becomes 14
                    3 becomes 1
                    0 becomes 1
                    ```
                    """,
                StarterCode = """
                    List<Func<int, int>> steps = [hit => hit * 2, hit => hit - 6, hit => Math.Max(1, hit)];

                    int damage = 16;
                    foreach (Func<int, int> step in steps)
                    {
                        damage = step(damage);
                    }

                    Console.WriteLine($"Pipeline: {damage}");

                    // Join the steps into one function here, check it against the pipeline, and use it on more blows.
                    """,
                ExpectedOutput = "Pipeline: 26\nJoined: 26\n10 becomes 14\n3 becomes 1\n0 becomes 1",
                MustContain = ["static class FuncExtensions", ".Then(", ".Aggregate(identity"],
                MustNotContain = ["Joined: 26", "becomes 14"],
                Hint = "Func<int, int> identity = value => value; then steps.Aggregate(identity, (all, next) => all.Then(next)) joins every step onto the ones before. Then gives back a Func<int, int>, so whole(blow) calls it.",
                Solution = """
                    List<Func<int, int>> steps = [hit => hit * 2, hit => hit - 6, hit => Math.Max(1, hit)];

                    int damage = 16;
                    foreach (Func<int, int> step in steps)
                    {
                        damage = step(damage);
                    }

                    Console.WriteLine($"Pipeline: {damage}");

                    Func<int, int> identity = value => value;
                    Func<int, int> whole = steps.Aggregate(identity, (all, next) => all.Then(next));
                    Console.WriteLine($"Joined: {whole(16)}");

                    int[] blows = [10, 3, 0];
                    foreach (int blow in blows)
                    {
                        Console.WriteLine($"{blow} becomes {whole(blow)}");
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.5.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The trader's price list",
                Prompt = """
                    A trader on the bridge works out each price with a pipeline of labelled steps, and her list shows which steps each price went through. Write a program with a record `Item(string Name, int Price, bool Rare)` and this stock:

                    ```
                    Item[] stock = [new Item("Rope", 10, false), new Item("Silver ring", 30, true), new Item("Lantern", 20, false)];
                    ```

                    Write a method `List<(string Label, Func<int, int> Step)> PriceSteps(Item goods)` that gives back the steps for one item, in this order: `rare`, which doubles the price, only for a rare item; `haggled`, which takes a tenth off with `gold * 9 / 10`; and `toll`, which adds 3. For each item, run its steps with Aggregate, seeded with its price, make its labels with Select, and print its line. Keep a running total, and print it last:

                    ```text
                    Rope: 12 gold (haggled, toll)
                    Silver ring: 57 gold (rare, haggled, toll)
                    Lantern: 21 gold (haggled, toll)
                    Total: 90 gold
                    ```
                    """,
                ExpectedOutput = "Rope: 12 gold (haggled, toll)\nSilver ring: 57 gold (rare, haggled, toll)\nLantern: 21 gold (haggled, toll)\nTotal: 90 gold",
                MustContain = ["List<(string Label, Func<int, int> Step)>", ".Aggregate(", "if (", ".Select("],
                MustNotContain = ["57 gold", "12 gold", "Total: 90", "(rare, haggled"],
                Hint = "In PriceSteps, start an empty list and Add tuples such as (\"toll\", gold => gold + 3), with the rare step inside an if. For an item, steps.Aggregate(item.Price, (gold, pair) => pair.Step(gold)) runs them, and steps.Select(pair => pair.Label) gives the labels for string.Join.",
                Solution = """
                    Item[] stock = [new Item("Rope", 10, false), new Item("Silver ring", 30, true), new Item("Lantern", 20, false)];

                    int total = 0;
                    foreach (Item item in stock)
                    {
                        List<(string Label, Func<int, int> Step)> steps = PriceSteps(item);
                        int price = steps.Aggregate(item.Price, (gold, pair) => pair.Step(gold));
                        IEnumerable<string> labels = steps.Select(pair => pair.Label);
                        Console.WriteLine($"{item.Name}: {price} gold ({string.Join(", ", labels)})");
                        total += price;
                    }

                    Console.WriteLine($"Total: {total} gold");

                    List<(string Label, Func<int, int> Step)> PriceSteps(Item goods)
                    {
                        List<(string Label, Func<int, int> Step)> chosen = [];
                        if (goods.Rare)
                        {
                            chosen.Add(("rare", gold => gold * 2));
                        }

                        chosen.Add(("haggled", gold => gold * 9 / 10));
                        chosen.Add(("toll", gold => gold + 3));
                        return chosen;
                    }

                    record Item(string Name, int Price, bool Rare);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.10.5.d1",
                Prompt = """
                    This program should run its three steps on a blow of 16 and print:

                    ```text
                    Damage: 26
                    ```

                    It prints `Damage: 16` instead: the blow never changes. Fix the loop.
                    """,
                BrokenCode = """
                    List<Func<int, int>> steps = [hit => hit * 2, hit => hit - 6, hit => Math.Max(1, hit)];

                    int damage = 16;
                    foreach (Func<int, int> step in steps)
                    {
                        step(damage);
                    }

                    Console.WriteLine($"Damage: {damage}");
                    """,
                ExpectedOutput = "Damage: 26",
                Hint = "A step gives back a new number; it doesn't change the one it was handed. Where does each step's answer go?",
                Solution = """
                    List<Func<int, int>> steps = [hit => hit * 2, hit => hit - 6, hit => Math.Max(1, hit)];

                    int damage = 16;
                    foreach (Func<int, int> step in steps)
                    {
                        damage = step(damage);
                    }

                    Console.WriteLine($"Damage: {damage}");
                    """,
            },
            new DebugDrill
            {
                Id = "3.10.5.d2",
                Prompt = """
                    The ghoul is weak to this blow, so the weakness should double it before the ghoul's armour takes 5 off. The program should print:

                    ```text
                    The ghoul takes 21.
                    ```

                    It prints `The ghoul takes 16.` instead. Fix the pipeline.
                    """,
                BrokenCode = """
                    int blow = 13;
                    int damage = blow.Pipe(Armour).Pipe(Weakness).Pipe(AtLeastOne);
                    Console.WriteLine($"The ghoul takes {damage}.");

                    int Weakness(int hit) => hit * 2;

                    int Armour(int hit) => hit - 5;

                    int AtLeastOne(int hit) => Math.Max(1, hit);

                    static class PipeExtensions
                    {
                        public static TResult Pipe<T, TResult>(this T value, Func<T, TResult> next) => next(value);
                    }
                    """,
                ExpectedOutput = "The ghoul takes 21.",
                Hint = "A Pipe chain runs from left to right. Which step runs first now, and which should?",
                Solution = """
                    int blow = 13;
                    int damage = blow.Pipe(Weakness).Pipe(Armour).Pipe(AtLeastOne);
                    Console.WriteLine($"The ghoul takes {damage}.");

                    int Weakness(int hit) => hit * 2;

                    int Armour(int hit) => hit - 5;

                    int AtLeastOne(int hit) => Math.Max(1, hit);

                    static class PipeExtensions
                    {
                        public static TResult Pipe<T, TResult>(this T value, Func<T, TResult> next) => next(value);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a pipeline?",
                null,
                ["Steps that run one after another, each working on what the step before gave back", "Several functions that all run at the same moment", "A function that calls itself until it's done", "A list that can only hold functions"],
                0,
                "A pipeline is a line of steps, like a forge line: each one takes what the step before handed over, works on it, and passes its answer on."),
            new QuizQuestion(
                "What does this line do?",
                "int left = damage.Pipe(Armour);",
                ["Calls Armour(damage) and stores its answer in left", "Changes damage to Armour's answer, and stores it in left too", "Joins Armour into a new function without calling it", "Adds Armour to a list of steps for later"],
                0,
                "Pipe is one call: value.Pipe(step) is step(value). damage itself doesn't change; Armour's answer goes into left."),
            new QuizQuestion(
                "In which order do these steps run?",
                "int damage = AtLeastOne(Armour(Weakness(16)));",
                ["Weakness, then Armour, then AtLeastOne", "AtLeastOne, then Armour, then Weakness", "All three at once", "Only AtLeastOne: the others are just its argument"],
                0,
                "An argument is worked out before the call it's handed to, so the innermost call runs first. That's why nested calls read backwards, and a Pipe chain puts them in order: start.Pipe(Weakness).Pipe(Armour).Pipe(AtLeastOne)."),
            new QuizQuestion(
                "What's the difference between a pipeline and function composition?",
                null,
                ["A pipeline sends a value through the steps now; composition makes a new function and runs nothing until it's called", "Composition runs the steps backwards", "A pipeline can only have two steps", "None: Then and Pipe are two names for the same method"],
                0,
                "Then joins steps into a function to keep and call later. A pipeline runs the steps on a value straight away. Call the joined function on the same value, and you get the same answer."),
            new QuizQuestion(
                "Why keep the steps in a list instead of writing a chain of Pipe calls?",
                null,
                ["So they can be chosen while the program runs, counted and labelled for a trace", "Because a list makes the steps run faster", "Because a Pipe chain can't have more than three steps", "Because foreach is the only way to call a Func"],
                0,
                "A Pipe chain is fixed when it's written. A list of steps is data: a foe that isn't weak gets a list without the weakness step, and labels let the log show every stage."),
        ],
        RecapCards =
        [
            new RecapCard("3.10.5.c1", "What is a pipeline?", "Steps that run one after another, each working on what the step before gave back, like a forge line."),
            new RecapCard("3.10.5.c2", "How does Pipe make nested calls read in order?", "value.Pipe(step) is just step(value), so start.Pipe(Weakness).Pipe(Armour) runs Weakness, then Armour, reading from left to right."),
            new RecapCard("3.10.5.c3", "How do you run a list of steps on a value?", "With foreach and value = step(value);, or with steps.Aggregate(start, (value, step) => step(value))."),
            new RecapCard("3.10.5.c4", "How is a pipeline different from function composition?", "Composition joins the steps into a new function and runs nothing yet; a pipeline sends a value through the steps now. Both give the same answer."),
        ],
    };

    private static LessonContent OptionAValueOrNone() => new()
    {
        LessonId = "3.10.6",
        Concept = """
            Some questions have no answer: nobody called Dara is in the party, or the key ring has no key for the tower door. An **option type** is a type whose value is either some value or none, so a missing value can't be forgotten.

            **Why you'd want it.** You've met three ways to say "nothing found", and each has a catch:

            - A sentinel value, such as -1 (lesson 2.5.5). FirstOrDefault on ints gives 0 when nothing passes (lesson 3.8.5): with purses holding 12, 0 and 7 gold, the first purse under 5 gold is 0, and so is the first over 50, which doesn't exist.
            - null (lesson 2.5.4). The warnings help with references, but an int can't be null, and a check is easy to leave out.
            - A bool with an out parameter, as TryParse does (lesson 1.4.8): two things you must keep together.

            An option says "maybe" in its type, and the value inside can't be used until you've checked there is one. It's a result type (lesson 2.18.4) whose failure needs no reason.

            Think of the parcel box at the inn's counter. To see whether a letter came for you, you open the box. An empty box can't pass for a letter, and nobody gets the letter without opening the box.

            **The type.** It's a union (unit 2.18) with two cases, and it's generic (unit 2.13), so one type serves heroes, ints, strings and everything else:

            ```
            abstract record Option<T>;
            sealed record Some<T>(T Value) : Option<T>;
            sealed record None<T> : Option<T>;
            ```

            **Using it:**

            ```
            List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3)];

            Option<Hero> found = FindHero(party, "Bram");
            if (found is Some<Hero>(var member))
            {
                Console.WriteLine($"{member.Name} is level {member.Level}.");
            }
            else
            {
                Console.WriteLine("Nobody by that name.");
            }

            Option<Hero> FindHero(List<Hero> heroes, string heroName)
            {
                foreach (Hero hero in heroes)
                {
                    if (hero.Name == heroName)
                    {
                        return new Some<Hero>(hero);
                    }
                }

                return new None<Hero>();
            }

            abstract record Option<T>;
            sealed record Some<T>(T Value) : Option<T>;
            sealed record None<T> : Option<T>;

            record Hero(string Name, int Level);
            ```

            ```text
            Bram is level 3.
            ```

            **Piece by piece:**

            - `abstract record Option<T>` is the base: there's no plain option, only its two cases. T is the type of the value it might hold.
            - `Some<T>(T Value)` is the case with a value. It's a positional record, so its Value is set when it's made and never changes.
            - `None<T>` is the case with nothing. It holds no data, but it has its T, so a None<Hero> is an Option<Hero>.
            - FindHero's return type says "maybe a hero". It hands back `new Some<Hero>(hero)` when it finds the hero, and `new None<Hero>()` when the loop ends without one.
            - `found is Some<Hero>(var member)` checks the case and takes the value out, with a positional pattern (lesson 2.18.3). member can only be used inside the if, where it's sure to hold the hero.

            **With a switch.** A switch expression reads an option the same way:

            ```
            string line = gold switch
            {
                Some<int>(var coins) => $"You find {coins} gold.",
                _ => "The chest is empty.",
            };
            ```

            An option is only ever Some or None, so whatever isn't a Some is a None: the `_` arm is the None arm. The compiler can't know there are only two cases (lesson 2.18.3), so it wants the `_` anyway.

            **Two helpers.** Keep them in a static class called OptionExtensions, as extension methods (lesson 3.9.10):

            ```
            static class OptionExtensions
            {
                public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                {
                    Some<T>(var value) => value,
                    _ => fallback,
                };

                public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                {
                    foreach (T item in items)
                    {
                        if (test(item))
                        {
                            return new Some<T>(item);
                        }
                    }

                    return new None<T>();
                }
            }
            ```

            - ValueOr gives back the value, or the fallback you hand it when there's none: `ring.ValueOr(0)` is a ring's bonus, or 0 when there's no ring. Use it at the moment you know what "none" should mean.
            - FirstOrNone is FirstOrDefault with an option: `purses.FirstOrNone(gold => gold < 5)` is a Some holding 0, the empty purse, and `purses.FirstOrNone(gold => gold > 50)` is a None.

            Newer C# adds a shorter way to write a type like this, which unit 14.8 shows.

            **The rules:**

            1. Write the option type once: an abstract Option<T>, a Some<T> holding a Value, and a None<T> holding nothing.
            2. A method that might find nothing gives back an Option<T>: `new Some<T>(value)` when it has one, and `new None<T>()` when it hasn't.
            3. To use the value, match it: `is Some<T>(var value)` in an if, or a switch with a Some arm and `_` for none.
            4. `ValueOr(fallback)` gives the value or the fallback, once you know what none should mean.
            5. `FirstOrNone(test)` finds the first item that passes a test, as an option.

            **Common mistakes:**

            - Reaching for the value without matching: `found.Value` is **CS1061**, 'Option<Hero>' does not contain a definition for 'Value'. Only the Some case has a Value, so match first.
            - Handing back the plain value: `return hero;` in a method that gives back an Option<Hero> is **CS0029**, Cannot implicitly convert type 'Hero' to 'Option<Hero>'. Wrap it: `return new Some<Hero>(hero);`.
            - Leaving out the type argument: `new None()` is **CS0305**, Using the generic type 'None<T>' requires 1 type arguments.
            - Choosing a case with ?: into a var: `var found = rich ? new Some<int>(5) : new None<int>();` is **CS0173**, Type of conditional expression cannot be determined because there is no implicit conversion between 'Some<int>' and 'None<int>'. Give the variable its type, `Option<int> found = ...`, and the compiler makes both sides options.
            - Unwrapping too soon, with a fallback that could be a real answer: `purses.FirstOrNone(gold => gold < 5).ValueOr(0)` gives 0 for the empty purse and for no purse at all, which brings the sentinel straight back. Keep the option until you know what none should mean.
            """,
        UnderTheHood = """
            **Records, so value equality.** Some and None are records, so two options are equal when they're the same case holding the same value (lesson 2.12.4): `new Some<int>(3) == new Some<int>(3)` is true, and so is `new None<int>() == new None<int>()`. A Some is never equal to a None.

            **Each T makes its own types.** Some<int> and Some<string> are different types, made from one generic record, just as Ok<int> and Ok<string> were in lesson 2.18.4. An Option<int> can never hold a Some<string>, and the compiler stops you matching one there.

            **Small and short-lived.** Each option is a small object on the heap: made, matched and dropped. The garbage collector (lesson 2.11.2) clears them away, and for a search or a typed command the cost is too small to notice.

            **Other languages.** Options are a habit of functional programming. F# and Rust have them built in, called Option, with the cases Some and None; Haskell calls the same idea Maybe. C# doesn't, so you write your own, as this lesson does. For value types, C#'s own int? (lesson 2.5.5) says much the same thing, and plenty of C# code uses null and `?` for "maybe missing". An option works the same way for every type, though, and it's built for chaining steps together, as the next lesson shows.
            """,
        Examples =
        [
            new WorkedExample(
                "Finding a hero",
                """
                List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
                string[] wanted = ["Bram", "Dara"];

                foreach (string name in wanted)
                {
                    Option<Hero> found = FindHero(party, name);
                    if (found is Some<Hero>(var member))
                    {
                        Console.WriteLine($"{member.Name} is level {member.Level}.");
                    }
                    else
                    {
                        Console.WriteLine($"Nobody called {name} is in the party.");
                    }
                }

                Option<Hero> FindHero(List<Hero> heroes, string heroName)
                {
                    foreach (Hero hero in heroes)
                    {
                        if (hero.Name == heroName)
                        {
                            return new Some<Hero>(hero);
                        }
                    }

                    return new None<Hero>();
                }

                abstract record Option<T>;
                sealed record Some<T>(T Value) : Option<T>;
                sealed record None<T> : Option<T>;

                record Hero(string Name, int Level);
                """,
                """
                This prints:

                ```text
                Bram is level 3.
                Nobody called Dara is in the party.
                ```

                FindHero walks the party. For Bram, it meets Ayla, then Bram, and hands back a Some holding Bram straight away. For Dara, the loop ends without a match, so it hands back a None.

                In the loop, `found is Some<Hero>(var member)` asks which case came back. For Bram it's a Some, so member holds him and the first line prints his level. For Dara it's a None, so the else prints the second line. There's no hero to misuse in the else: member only has a value inside the if.

                The three records at the bottom are the whole option type. Option<Hero> is the type FindHero promises; Some<Hero> and None<Hero> are what it really gives back.

                **Try this:** add "Cole" to wanted, and work out the third line before you run it.
                """),
            new WorkedExample(
                "The empty purse",
                """
                int[] purses = [12, 0, 7];

                int small = purses.FirstOrDefault(gold => gold < 5);
                int huge = purses.FirstOrDefault(gold => gold > 50);
                Console.WriteLine($"FirstOrDefault: {small} and {huge}");

                Console.WriteLine(Describe(purses.FirstOrNone(gold => gold < 5)));
                Console.WriteLine(Describe(purses.FirstOrNone(gold => gold > 50)));

                string Describe(Option<int> purse) => purse switch
                {
                    Some<int>(var coins) => $"A purse with {coins} gold.",
                    _ => "No such purse.",
                };

                static class OptionExtensions
                {
                    public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                    {
                        foreach (T item in items)
                        {
                            if (test(item))
                            {
                                return new Some<T>(item);
                            }
                        }

                        return new None<T>();
                    }
                }

                abstract record Option<T>;
                sealed record Some<T>(T Value) : Option<T>;
                sealed record None<T> : Option<T>;
                """,
                """
                This prints:

                ```text
                FirstOrDefault: 0 and 0
                A purse with 0 gold.
                No such purse.
                ```

                FirstOrDefault gives the same answer to two different questions. Under 5 gold, it finds the empty purse, which holds 0. Over 50 gold, it finds nothing, and gives an int's default, which is also 0. From the numbers alone, you can't tell which is which.

                FirstOrNone keeps them apart. Under 5 gold, it hands back a Some holding 0: a real purse, which happens to be empty. Over 50 gold, it hands back a None. Describe's switch tells them apart by their case, not by their number.

                FirstOrNone is an extension method on IEnumerable<T>, like the LINQ methods of your own in lesson 3.9.10, so it works on the array, and on lists and queries too.

                **Try this:** change the purses to `[12, 3, 7]`, and work out all three lines before you run it.
                """),
            new WorkedExample(
                "Arrows the player asks for",
                """
                string[] typed = ["3", "lots", "-2"];

                foreach (string text in typed)
                {
                    string line = ReadCount(text) switch
                    {
                        Some<int>(var arrows) => $"You buy {arrows} arrows.",
                        _ => $"{text} isn't a number of arrows.",
                    };
                    Console.WriteLine(line);
                }

                int fallback = ReadCount("ten").ValueOr(1);
                Console.WriteLine($"You buy {fallback} arrow instead.");

                Option<int> ReadCount(string entry)
                {
                    if (int.TryParse(entry, out int number) && number > 0)
                    {
                        return new Some<int>(number);
                    }

                    return new None<int>();
                }

                static class OptionExtensions
                {
                    public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                    {
                        Some<T>(var value) => value,
                        _ => fallback,
                    };
                }

                abstract record Option<T>;
                sealed record Some<T>(T Value) : Option<T>;
                sealed record None<T> : Option<T>;
                """,
                """
                This prints:

                ```text
                You buy 3 arrows.
                lots isn't a number of arrows.
                -2 isn't a number of arrows.
                You buy 1 arrow instead.
                ```

                ReadCount turns typed text into an Option<int>. TryParse and the check for more than 0 happen once, inside it, and the rest of the program never sees a bool or an out parameter: only a Some holding a count, or a None.

                "3" passes both checks, so it's a Some holding 3. "lots" isn't a number, and "-2" is a number but not a count of arrows, so both are a None, and the `_` arm says so.

                The last two lines use ValueOr. "ten" isn't a number either, so ReadCount gives a None, and ValueOr hands back the fallback, 1, instead. Here that's a sensible choice: a shopkeeper who can't understand you sells you one arrow.

                **Try this:** add "0" to typed. It's a number, so TryParse accepts it, but the check for more than 0 makes it a None.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Option<int> gold = new None<int>();
                string line = gold switch
                {
                    Some<int>(var coins) => $"{coins} gold",
                    _ => "nothing",
                };
                Console.WriteLine(line);

                abstract record Option<T>;
                sealed record Some<T>(T Value) : Option<T>;
                sealed record None<T> : Option<T>;
                """,
                "What does this print?",
                ["nothing", "0 gold", "It doesn't compile: there's no arm for None", "It stops with an exception: a None has no value"],
                0,
                "A None isn't a Some, so the first arm doesn't match, and the `_` arm does. There's no 0 hiding inside a None: it holds nothing at all."),
            new PredictQuestion(
                """
                string[] rings = ["ruby", "plain", "glass"];
                foreach (string ring in rings)
                {
                    string line = Bonus(ring) switch
                    {
                        Some<int>(var bonus) => $"+{bonus}",
                        _ => "none",
                    };
                    Console.Write($"{line} ");
                }

                Option<int> Bonus(string gem) => gem switch
                {
                    "ruby" => new Some<int>(3),
                    "plain" => new Some<int>(0),
                    _ => new None<int>(),
                };

                abstract record Option<T>;
                sealed record Some<T>(T Value) : Option<T>;
                sealed record None<T> : Option<T>;
                """,
                "What does this print?",
                ["+3 +0 none", "+3 none none", "+3 +0 +0", "+3 +0"],
                0,
                "The plain ring has a bonus, and it's 0: a Some holding 0, so it prints +0. The glass ring isn't in Bonus's switch, so it's a None, and prints none. An option keeps \"0\" and \"nothing\" apart."),
            new PredictQuestion(
                """
                Option<int> a = new Some<int>(5);
                Option<int> b = new Some<int>(5);
                Option<int> c = new None<int>();

                Console.WriteLine(a == b);
                Console.WriteLine(c == new None<int>());

                abstract record Option<T>;
                sealed record Some<T>(T Value) : Option<T>;
                sealed record None<T> : Option<T>;
                """,
                "What does this print?",
                ["True, then True", "False, then True", "True, then False", "False, then False"],
                0,
                "Some and None are records, so == compares their values (lesson 2.12.4). a and b are two objects holding the same 5, so they're equal. Two None<int> are the same case holding nothing, so they're equal too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.10.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Gold in the chest",
                Prompt = """
                    Write a program with the option type's three records:

                    ```
                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    ```

                    Then write a method `string Describe(Option<int> gold)` with a switch expression: a Some arm that gives back `You find ... gold.` with the coins inside, and a `_` arm that gives back `The chest is empty.`. Print what it gives back for `new Some<int>(25)` and for `new None<int>()`:

                    ```text
                    You find 25 gold.
                    The chest is empty.
                    ```
                    """,
                ExpectedOutput = "You find 25 gold.\nThe chest is empty.",
                MustContain = ["abstract record Option<T>", "record Some<T>(T Value) : Option<T>", "record None<T> : Option<T>", "string Describe(Option<int> gold)", "new None<int>()"],
                MustNotContain = ["You find 25", "25 gold"],
                Hint = "Copy the switch from the Concept: Some<int>(var coins) => $\"You find {coins} gold.\", then _ => \"The chest is empty.\". The records go at the bottom of the file.",
                Solution = """
                    Console.WriteLine(Describe(new Some<int>(25)));
                    Console.WriteLine(Describe(new None<int>()));

                    string Describe(Option<int> gold) => gold switch
                    {
                        Some<int>(var coins) => $"You find {coins} gold.",
                        _ => "The chest is empty.",
                    };

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    """,
            },
            new Exercise
            {
                Id = "3.10.6.e2",
                Tier = ExerciseTier.Core,
                Title = "No more -1",
                Prompt = """
                    This program uses -1, a sentinel value, to mean "nobody by that name". Replace it with an option:

                    - add the option type's three records at the bottom;
                    - make LevelOf give back an `Option<int>`: `new Some<int>(...)` with the level of the hero it finds, and `new None<int>()` at the end;
                    - in the loop, read it with `is Some<int>(var level)`.

                    When you're done, there should be no -1 left anywhere, and it should still print:

                    ```text
                    Ayla: level 7
                    Dara: not in the party
                    ```
                    """,
                StarterCode = """
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3)];
                    string[] wanted = ["Ayla", "Dara"];

                    foreach (string name in wanted)
                    {
                        int level = LevelOf(party, name);
                        if (level == -1)
                        {
                            Console.WriteLine($"{name}: not in the party");
                        }
                        else
                        {
                            Console.WriteLine($"{name}: level {level}");
                        }
                    }

                    int LevelOf(List<Hero> heroes, string heroName)
                    {
                        foreach (Hero hero in heroes)
                        {
                            if (hero.Name == heroName)
                            {
                                return hero.Level;
                            }
                        }

                        return -1;
                    }

                    record Hero(string Name, int Level);
                    """,
                ExpectedOutput = "Ayla: level 7\nDara: not in the party",
                MustContain = ["Option<int> LevelOf(", "new Some<int>(", "new None<int>()", "is Some<int>("],
                MustNotContain = ["-1"],
                Hint = "The if can ask and unpack in one go: if (LevelOf(party, name) is Some<int>(var level)). Inside LevelOf, return new Some<int>(hero.Level) when the names match, and new None<int>() after the loop.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3)];
                    string[] wanted = ["Ayla", "Dara"];

                    foreach (string name in wanted)
                    {
                        if (LevelOf(party, name) is Some<int>(var level))
                        {
                            Console.WriteLine($"{name}: level {level}");
                        }
                        else
                        {
                            Console.WriteLine($"{name}: not in the party");
                        }
                    }

                    Option<int> LevelOf(List<Hero> heroes, string heroName)
                    {
                        foreach (Hero hero in heroes)
                        {
                            if (hero.Name == heroName)
                            {
                                return new Some<int>(hero.Level);
                            }
                        }

                        return new None<int>();
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.10.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Bonuses from your rings",
                Prompt = """
                    Write a program with the option type's three records, and a static class `OptionExtensions` holding the extension method `ValueOr<T>(this Option<T> option, T fallback)`. It gives back the value inside a Some, or the fallback for a None. Then use it with these:

                    ```
                    Option<int> ring = new Some<int>(3);
                    Option<int> amulet = new None<int>();
                    ```

                    No amulet means no bonus, so print each bonus with `ValueOr(0)`:

                    ```text
                    Ring bonus: 3
                    Amulet bonus: 0
                    ```
                    """,
                ExpectedOutput = "Ring bonus: 3\nAmulet bonus: 0",
                MustContain = ["static class OptionExtensions", "ValueOr<T>(this Option<T>", "ring.ValueOr(0)", "amulet.ValueOr(0)"],
                MustNotContain = ["bonus: 3", "bonus: 0"],
                Hint = "ValueOr's body is a switch over the option: Some<T>(var value) => value, and _ => fallback. It goes in a static class, with public static in front.",
                Solution = """
                    Option<int> ring = new Some<int>(3);
                    Option<int> amulet = new None<int>();

                    Console.WriteLine($"Ring bonus: {ring.ValueOr(0)}");
                    Console.WriteLine($"Amulet bonus: {amulet.ValueOr(0)}");

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    """,
            },
            new Exercise
            {
                Id = "3.10.6.e4",
                Tier = ExerciseTier.Core,
                Title = "The best-paid quest",
                Prompt = """
                    Write a program with the option type's three records, a record `Quest(string Title, int Reward)` and this board:

                    ```
                    List<Quest> board =
                    [
                        new Quest("Wolves at the mill", 20),
                        new Quest("The drowned bell", 60),
                        new Quest("Herbs for the healer", 15)
                    ];
                    ```

                    In a static class `OptionExtensions`, write `public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)`, which gives back the first item that passes the test as a Some, or a None. Write a method `string Show(Option<Quest> found)` with a switch expression, and print what it says about the first quest paying more than 50 gold and the first paying more than 100:

                    ```text
                    The drowned bell pays 60 gold.
                    No quest pays that much.
                    ```
                    """,
                ExpectedOutput = "The drowned bell pays 60 gold.\nNo quest pays that much.",
                MustContain = ["static class OptionExtensions", "FirstOrNone<T>(this IEnumerable<T>", "board.FirstOrNone(", "Option<Quest>"],
                MustNotContain = ["pays 60", "bell pays"],
                Hint = "FirstOrNone is a foreach over items: return new Some<T>(item) as soon as test(item) is true, and new None<T>() after the loop. Then board.FirstOrNone(quest => quest.Reward > 50) gives an Option<Quest> for Show.",
                Solution = """
                    List<Quest> board =
                    [
                        new Quest("Wolves at the mill", 20),
                        new Quest("The drowned bell", 60),
                        new Quest("Herbs for the healer", 15)
                    ];

                    Console.WriteLine(Show(board.FirstOrNone(posting => posting.Reward > 50)));
                    Console.WriteLine(Show(board.FirstOrNone(posting => posting.Reward > 100)));

                    string Show(Option<Quest> found) => found switch
                    {
                        Some<Quest>(var quest) => $"{quest.Title} pays {quest.Reward} gold.",
                        _ => "No quest pays that much.",
                    };

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Quest(string Title, int Reward);
                    """,
            },
            new Exercise
            {
                Id = "3.10.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the price list",
                Prompt = """
                    Without looking back, write the option type's three records, and a method `Option<int> Price(string goods)` that uses a switch expression to give back a Some holding 12 for `lantern` and 3 for `rope`, and a None for anything else.

                    Then, for each item of `["lantern", "dragon egg", "rope"]`, print its price, or that it isn't for sale:

                    ```text
                    lantern: 12 gold
                    dragon egg: not for sale
                    rope: 3 gold
                    ```
                    """,
                ExpectedOutput = "lantern: 12 gold\ndragon egg: not for sale\nrope: 3 gold",
                MustContain = ["abstract record Option<T>", "record Some<T>", "record None<T>", "Option<int> Price(", "new None<int>()"],
                MustNotContain = ["lantern: 12", "rope: 3", "egg: not"],
                Hint = "Price's arms are \"lantern\" => new Some<int>(12), \"rope\" => new Some<int>(3) and _ => new None<int>(). Its return type, Option<int>, is what lets the arms be different cases. In the loop, switch on Price(item) with a Some<int>(var gold) arm and a _ arm.",
                Solution = """
                    string[] shopping = ["lantern", "dragon egg", "rope"];

                    foreach (string item in shopping)
                    {
                        string line = Price(item) switch
                        {
                            Some<int>(var gold) => $"{item}: {gold} gold",
                            _ => $"{item}: not for sale",
                        };
                        Console.WriteLine(line);
                    }

                    Option<int> Price(string goods) => goods switch
                    {
                        "lantern" => new Some<int>(12),
                        "rope" => new Some<int>(3),
                        _ => new None<int>(),
                    };

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    """,
            },
            new Exercise
            {
                Id = "3.10.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The empty quiver",
                Prompt = """
                    Before a hunt, the ranger checks her quivers. The second one is empty, but this program prints `No quiver is running low.`: FirstOrDefault gives 0 for the empty quiver, and the check `low == 0` takes that for "nothing found".

                    Use the FirstOrNone the program already has instead. Make low and full each an `Option<int>`, turn each into its line with a switch expression, and print the lines. Take out FirstOrDefault altogether. It should print:

                    ```text
                    A quiver is down to 0.
                    No quiver holds more than 20.
                    ```
                    """,
                StarterCode = """
                    int[] quivers = [5, 0, 12];

                    int low = quivers.FirstOrDefault(arrows => arrows < 3);
                    int full = quivers.FirstOrDefault(arrows => arrows > 20);

                    Console.WriteLine(low == 0 ? "No quiver is running low." : $"A quiver is down to {low}.");
                    Console.WriteLine(full == 0 ? "No quiver holds more than 20." : $"A quiver holds {full}.");

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    """,
                ExpectedOutput = "A quiver is down to 0.\nNo quiver holds more than 20.",
                MustContain = [".FirstOrNone(", "Option<int> low", "Option<int> full"],
                MustNotContain = ["FirstOrDefault", "down to 0"],
                Hint = "quivers.FirstOrNone(arrows => arrows < 3) is a Some holding 0: a real quiver that happens to be empty. A switch with Some<int>(var left) => $\"A quiver is down to {left}.\" and a _ arm tells it apart from a None.",
                Solution = """
                    int[] quivers = [5, 0, 12];

                    Option<int> low = quivers.FirstOrNone(arrows => arrows < 3);
                    Option<int> full = quivers.FirstOrNone(arrows => arrows > 20);

                    string lowLine = low switch
                    {
                        Some<int>(var left) => $"A quiver is down to {left}.",
                        _ => "No quiver is running low.",
                    };
                    string fullLine = full switch
                    {
                        Some<int>(var most) => $"A quiver holds {most}.",
                        _ => "No quiver holds more than 20.",
                    };

                    Console.WriteLine(lowLine);
                    Console.WriteLine(fullLine);

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    """,
            },
            new Exercise
            {
                Id = "3.10.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The cheapest potion that will do",
                Prompt = """
                    Write a program with the option type's three records, FirstOrNone in a static class `OptionExtensions`, a record `Potion(string Name, int Heals, int Price)`, and:

                    ```
                    List<Potion> shelf =
                    [
                        new Potion("Greater draught", 80, 30),
                        new Potion("Minor draught", 20, 5),
                        new Potion("Healing draught", 45, 12)
                    ];
                    int[] needs = [30, 70, 100];
                    ```

                    For each need, find the cheapest potion that heals at least that much: sort the shelf by price with OrderBy, then use FirstOrNone, and keep the answer in an `Option<Potion>`. Print a line for each need:

                    ```text
                    To heal 30: Healing draught for 12 gold.
                    To heal 70: Greater draught for 30 gold.
                    To heal 100: nothing on the shelf will do.
                    ```
                    """,
                ExpectedOutput = "To heal 30: Healing draught for 12 gold.\nTo heal 70: Greater draught for 30 gold.\nTo heal 100: nothing on the shelf will do.",
                MustContain = [".OrderBy(", ".FirstOrNone(", "Option<Potion>"],
                MustNotContain = ["Healing draught for", "for 12 gold", "heal 100"],
                Hint = "In the loop: Option<Potion> choice = shelf.OrderBy(potion => potion.Price).FirstOrNone(potion => potion.Heals >= need);. The lambda can use need, the loop's variable. Then switch on choice.",
                Solution = """
                    List<Potion> shelf =
                    [
                        new Potion("Greater draught", 80, 30),
                        new Potion("Minor draught", 20, 5),
                        new Potion("Healing draught", 45, 12)
                    ];
                    int[] needs = [30, 70, 100];

                    foreach (int need in needs)
                    {
                        Option<Potion> choice = shelf
                            .OrderBy(potion => potion.Price)
                            .FirstOrNone(potion => potion.Heals >= need);
                        string line = choice switch
                        {
                            Some<Potion>(var best) => $"To heal {need}: {best.Name} for {best.Price} gold.",
                            _ => $"To heal {need}: nothing on the shelf will do.",
                        };
                        Console.WriteLine(line);
                    }

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Potion(string Name, int Heals, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.10.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The key ring",
                Prompt = """
                    Write a program with the option type's three records, and this key ring, which says which key opens which door:

                    ```
                    Dictionary<string, string> keyRing = new()
                    {
                        ["cellar"] = "iron key",
                        ["crypt"] = "bone key",
                    };
                    ```

                    Write a method `Option<string> KeyFor(Dictionary<string, string> ring, string doorName)` that uses TryGetValue (lesson 3.2.3) to give back the key as a Some, or a None. Hand it the ring, so it reads nothing from outside itself.

                    Then a command loop: print `Command?`, read a line, and trim it and make it lower case. `done` prints `You put the keys away.` and ends the loop. `open` and a door's name opens the door if there's a key for it (match the command with a list pattern such as `["open", var door]`, as in lesson 2.17.6). Anything else gets `Try open DOOR, or done.`.

                    If the player types `open cellar`, `open tower`, `OPEN Crypt`, `knock` and `done`, it prints:

                    ```text
                    Command?
                    You open the cellar with the iron key.
                    Command?
                    You have no key for the tower.
                    Command?
                    You open the crypt with the bone key.
                    Command?
                    Try open DOOR, or done.
                    Command?
                    You put the keys away.
                    ```
                    """,
                Input = ["open cellar", "open tower", "OPEN Crypt", "knock", "done"],
                ExpectedOutput = "Command?\nYou open the cellar with the iron key.\nCommand?\nYou have no key for the tower.\nCommand?\nYou open the crypt with the bone key.\nCommand?\nTry open DOOR, or done.\nCommand?\nYou put the keys away.",
                MustContain = ["Option<string> KeyFor(", "new Some<string>(", "new None<string>()", ".TryGetValue("],
                MustNotContain = ["with the iron key.", "no key for the tower", "bone key."],
                Hint = "Read with (Console.ReadLine() ?? \"done\").Trim().ToLower(). if (command.Split(' ') is [\"open\", var door]) checks the shape, and then KeyFor(keyRing, door) switch { Some<string>(var key) => ..., _ => ... } makes the line.",
                Solution = """
                    Dictionary<string, string> keyRing = new()
                    {
                        ["cellar"] = "iron key",
                        ["crypt"] = "bone key",
                    };

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "done").Trim().ToLower();
                        if (command == "done")
                        {
                            Console.WriteLine("You put the keys away.");
                            break;
                        }

                        if (command.Split(' ') is ["open", var door])
                        {
                            string line = KeyFor(keyRing, door) switch
                            {
                                Some<string>(var key) => $"You open the {door} with the {key}.",
                                _ => $"You have no key for the {door}.",
                            };
                            Console.WriteLine(line);
                        }
                        else
                        {
                            Console.WriteLine("Try open DOOR, or done.");
                        }
                    }

                    Option<string> KeyFor(Dictionary<string, string> ring, string doorName)
                    {
                        if (ring.TryGetValue(doorName, out string? keyName))
                        {
                            return new Some<string>(keyName);
                        }

                        return new None<string>();
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    """,
            },
            new Exercise
            {
                Id = "3.10.6.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The healer's rounds",
                Prompt = """
                    Wren the healer heals 15 health a round, and always tends the hero who is missing the most health, as long as that hero is still standing: a fallen hero needs a revive, not a heal. Write a program with the option type's three records, FirstOrNone in a static class `OptionExtensions`, a record `Hero(string Name, int Health, int MaxHealth)`, and:

                    ```
                    List<Hero> party =
                    [
                        new Hero("Ayla", 12, 40),
                        new Hero("Bram", 0, 60),
                        new Hero("Cole", 30, 35)
                    ];
                    ```

                    Run 4 rounds with a for loop. Each round, sort the party by missing health, most first, with OrderByDescending, and use FirstOrNone to find the first hero who is standing (health above 0) and not at full health, kept in an `Option<Hero>` called patient. If there is one, make the healed hero with `with`, never going over their MaxHealth, put them back in the party in the wounded hero's place (IndexOf finds it), and print a line; if not, say so:

                    ```text
                    Wren heals Ayla to 27.
                    Wren heals Ayla to 40.
                    Wren heals Cole to 35.
                    Nobody standing needs healing.
                    ```
                    """,
                ExpectedOutput = "Wren heals Ayla to 27.\nWren heals Ayla to 40.\nWren heals Cole to 35.\nNobody standing needs healing.",
                MustContain = [".OrderByDescending(", ".FirstOrNone(", "Option<Hero> patient", "is Some<Hero>(", "with {"],
                MustNotContain = ["Ayla to 27", "Cole to 35", "to 40"],
                Hint = "Each round: Option<Hero> patient = party.OrderByDescending(hero => hero.MaxHealth - hero.Health).FirstOrNone(hero => hero.Health > 0 && hero.Health < hero.MaxHealth);. Then if (patient is Some<Hero>(var wounded)), heal with wounded with { Health = Math.Min(...) }, and replace it with party[party.IndexOf(wounded)] = healed;.",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", 12, 40),
                        new Hero("Bram", 0, 60),
                        new Hero("Cole", 30, 35)
                    ];

                    for (int round = 1; round <= 4; round++)
                    {
                        Option<Hero> patient = party
                            .OrderByDescending(hero => hero.MaxHealth - hero.Health)
                            .FirstOrNone(hero => hero.Health > 0 && hero.Health < hero.MaxHealth);

                        if (patient is Some<Hero>(var wounded))
                        {
                            Hero healed = wounded with { Health = Math.Min(wounded.MaxHealth, wounded.Health + 15) };
                            party[party.IndexOf(wounded)] = healed;
                            Console.WriteLine($"Wren heals {healed.Name} to {healed.Health}.");
                        }
                        else
                        {
                            Console.WriteLine("Nobody standing needs healing.");
                        }
                    }

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Hero(string Name, int Health, int MaxHealth);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.10.6.d1",
                Prompt = """
                    This program should print `Reward: 20 gold`, but it doesn't compile: error **CS1061**, 'Option<int>' does not contain a definition for 'Value'. Fix it by matching the option with a switch expression, with `No reward` for none.
                    """,
                BrokenCode = """
                    Option<int> reward = RewardFor("wolves");
                    Console.WriteLine($"Reward: {reward.Value} gold");

                    Option<int> RewardFor(string quest) => quest switch
                    {
                        "wolves" => new Some<int>(20),
                        "bell" => new Some<int>(60),
                        _ => new None<int>(),
                    };

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    """,
                ExpectedOutput = "Reward: 20 gold",
                Hint = "Only the Some case has a Value, and reward is an Option<int>, which might be a None. Match it first: reward switch { Some<int>(var gold) => ..., _ => \"No reward\" }.",
                Solution = """
                    Option<int> reward = RewardFor("wolves");
                    string line = reward switch
                    {
                        Some<int>(var gold) => $"Reward: {gold} gold",
                        _ => "No reward",
                    };
                    Console.WriteLine(line);

                    Option<int> RewardFor(string quest) => quest switch
                    {
                        "wolves" => new Some<int>(20),
                        "bell" => new Some<int>(60),
                        _ => new None<int>(),
                    };

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    """,
            },
            new DebugDrill
            {
                Id = "3.10.6.d2",
                Prompt = """
                    This program should print `Cole is level 5.`, but it prints `Nobody by that name.`. Fix FindHero.
                    """,
                BrokenCode = """
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];

                    string line = FindHero(party, "Cole") switch
                    {
                        Some<Hero>(var hero) => $"{hero.Name} is level {hero.Level}.",
                        _ => "Nobody by that name.",
                    };
                    Console.WriteLine(line);

                    Option<Hero> FindHero(List<Hero> heroes, string heroName)
                    {
                        foreach (Hero member in heroes)
                        {
                            if (member.Name == heroName)
                            {
                                return new Some<Hero>(member);
                            }

                            return new None<Hero>();
                        }

                        return new None<Hero>();
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Hero(string Name, int Level);
                    """,
                ExpectedOutput = "Cole is level 5.",
                Hint = "Trace the loop by hand: the first hero is Ayla. When does FindHero decide there's nobody called Cole? You can only be sure of that once every hero has been checked.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];

                    string line = FindHero(party, "Cole") switch
                    {
                        Some<Hero>(var hero) => $"{hero.Name} is level {hero.Level}.",
                        _ => "Nobody by that name.",
                    };
                    Console.WriteLine(line);

                    Option<Hero> FindHero(List<Hero> heroes, string heroName)
                    {
                        foreach (Hero member in heroes)
                        {
                            if (member.Name == heroName)
                            {
                                return new Some<Hero>(member);
                            }
                        }

                        return new None<Hero>();
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Hero(string Name, int Level);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an option type?",
                null,
                ["A type whose value is either some value or none, so a missing value can't be forgotten", "A type that holds a list of choices for the player", "Another name for a nullable int", "A type whose value can be changed after it's made"],
                0,
                "An option is either a Some holding a value or a None holding nothing. You can't use the value without first finding out which case you have."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "Option<int> gold = FindGold();\nConsole.WriteLine(gold.Value);",
                ["Only the Some case has a Value, so the option must be matched first: CS1061", "Value is private to Some", "gold might be null, so it's warning CS8602", "An Option<int> can't hold an int"],
                0,
                "gold's type is Option<int>, and Option<T> has no Value: only Some<T> does. Match it, with is or a switch, or use ValueOr."),
            new QuizQuestion(
                "In a switch over an Option<int>, why does the _ arm act as the None arm?",
                null,
                ["An option is only ever Some or None, so whatever isn't a Some must be a None", "_ is C#'s name for None", "The compiler swaps _ for None<int> when it builds the program", "_ only matches values that are null"],
                0,
                "Once the Some arm has had its turn, the only case left is None. The compiler can't know there are just two cases, so it wants the _ arm anyway."),
            new QuizQuestion(
                "Purses hold 12, 0 and 7 gold. Why is FirstOrNone(gold => gold < 5) better than FirstOrDefault(gold => gold < 5)?",
                null,
                ["It gives a Some holding 0 for the empty purse, and a None only when nothing passes, so the two can't be confused", "It's quicker, because it stops at the first match", "It never gives back 0", "It sorts the purses before it looks"],
                0,
                "FirstOrDefault gives 0 both for the empty purse and for no purse at all. FirstOrNone gives different cases for the two, so the answer can't be misread."),
            new QuizQuestion(
                "What happens here?",
                "var found = rich ? new Some<int>(5) : new None<int>();",
                ["It doesn't compile: CS0173, because Some<int> and None<int> have no type in common for var to pick", "found is an Option<int>", "found is a Some<int>, or null when rich is false", "found is an object"],
                0,
                "Neither case converts to the other, so ?: can't choose a type, and var gives it nothing to go on. Write Option<int> found = ..., and the compiler makes both sides options."),
        ],
        RecapCards =
        [
            new RecapCard("3.10.6.c1", "What is an option type?", "A type whose value is either some value or none. Here it's an abstract record Option<T> with two cases, Some<T> and None<T>."),
            new RecapCard("3.10.6.c2", "How does a method say it might find nothing?", "It gives back an Option<T>: new Some<T>(value) when it finds one, and new None<T>() when it doesn't."),
            new RecapCard("3.10.6.c3", "How do you get the value out of an option?", "Match it: if (found is Some<int>(var gold)), or a switch with a Some<int>(var gold) arm and _ for none. Or use ValueOr(fallback)."),
            new RecapCard("3.10.6.c4", "Why is FirstOrNone safer than FirstOrDefault on a list of ints?", "FirstOrDefault gives 0 when nothing passes, which looks like a real 0. FirstOrNone gives a None, which can't."),
        ],
    };

    private static LessonContent ChainingWithMapAndBind() => new()
    {
        LessonId = "3.10.7",
        Concept = """
            Lesson 3.10.6's options make a missing value impossible to forget, but every time you want the value inside, you write an is or a switch. When one lookup leads to another, the switches pile up inside each other. This lesson gives options two methods that do the unwrapping for you.

            **Map** runs a function on the value inside an option, if there is one, and wraps up its answer. **Bind** is like Map, for a function that gives back an option itself, so you don't get one inside another.

            **Why you'd want them.** The player types `go 3`. The text might not be a number. The number might not be a room. The room's door might be locked. Each step can fail, and every failure means "you can't go that way". With Map and Bind, the steps are written one under another, like a LINQ chain, and none of them has to check whether the step before it worked.

            Think of couriers relaying a sealed box. Each one opens it, does their part to what's inside, seals it again and hands it on. If the box arrives empty, they simply pass the empty box along.

            **The smallest program:**

            ```
            Option<Hero> found = party.FirstOrNone(hero => hero.Name == "Bram");
            Option<int> level = found.Map(hero => hero.Level);
            Console.WriteLine($"Level {level.ValueOr(0)}");
            ```

            ```text
            Level 3
            ```

            **Piece by piece:**

            - found is an Option<Hero>: Bram in a Some, or a None if nobody is called Bram.
            - `found.Map(hero => hero.Level)` calls the lambda with the hero inside, and wraps its answer, 3, in a new Some. The result is an Option<int>. Had found been a None, the lambda would never run, and Map would give back a None<int>.
            - ValueOr (lesson 3.10.6) takes the value out at the end, or gives the fallback, 0.

            **Writing Map.** It goes in OptionExtensions, beside ValueOr and FirstOrNone:

            ```
            public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
            {
                Some<T>(var value) => new Some<TResult>(change(value)),
                _ => new None<TResult>(),
            };
            ```

            It's a generic extension method, like lesson 3.9.10's LINQ methods, and a higher-order function (lesson 3.10.3). T is the type inside the option, and TResult is the type change gives back. A Some is opened, changed and wrapped again; a None comes out as a None of the new type.

            **Writing Bind.** Some steps can fail by themselves, so they give back an option: `Option<Room> RoomAt(int number)`. Map would wrap RoomAt's option in another one, an Option<Option<Room>>. Bind hands back what the function gave, as it is:

            ```
            public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
            {
                Some<T>(var value) => next(value),
                _ => new None<TResult>(),
            };
            ```

            **A chain.** Now the whole journey reads from top to bottom:

            ```
            string line = ReadNumber(typed)
                .Bind(RoomAt)
                .Map(room => $"You enter {room.Name}.")
                .ValueOr("You can't go that way.");
            ```

            ReadNumber gives an Option<int>. Bind(RoomAt) turns the number into an Option<Room>. Map turns the room into a line. ValueOr ends the chain with a plain string. A None at any step skips every step after it, all the way to ValueOr.

            **Results too.** Lesson 2.18.4's result type gets its own Map and Bind, in a static class ResultExtensions, which the third example shows. They work the same way, except that a failure isn't empty: it carries its reason past every later step, so the player hears exactly what went wrong.

            **The rules:**

            1. Map(change): a Some becomes a Some of change's answer; a None stays a None. Use it when change gives back a plain value.
            2. Bind(next): a Some becomes whatever next gives back; a None stays a None. Use it when next gives back an option itself.
            3. Write a chain one call to a line. A None anywhere skips the rest.
            4. End with ValueOr, or a switch, to get a plain value out.
            5. Keep the functions you hand them pure (lesson 3.10.1), and print at the end.

            **Common mistakes:**

            - Map where Bind was needed: `ReadNumber(typed).Map(RoomAt)` is an Option<Option<Room>>, so a following `.Map(room => room.Name)` is **CS1061**, 'Option<Room>' does not contain a definition for 'Name'. The room is still wrapped.
            - Bind with a function that gives back a plain value, such as `found.Bind(hero => hero.Level)`. It doesn't compile, because an int isn't an option. Use Map.
            - Using the option as if it were the value: `int level = found.Map(hero => hero.Level);` is **CS0029**, Cannot implicitly convert type 'Option<int>' to 'int'. End with ValueOr.
            - Printing inside a lambda handed to Map. It runs only when there's a value, in the middle of the chain. Make the text in the chain, and print it at the end.
            """,
        UnderTheHood = """
            **Select and SelectMany.** You've met this pair before. LINQ's Select is Map for sequences: it runs a function on every item and wraps the answers in a new sequence. SelectMany (lesson 3.9.1) is Bind: when each item gives back a sequence, Select makes a sequence of sequences, and SelectMany flattens it into one, just as Bind avoids an option inside an option. An option is a lot like a sequence that holds one item or none.

            **Other names.** Map and Bind turn up in many languages. Java's Optional calls them map and flatMap, and Rust's Option calls them map and and_then. The name flatMap says what Bind does: map, then flatten.

            **What each step costs.** Map on a Some makes one new small record; Bind hands back the one its function made. A None makes a new None of the next type. These objects are tiny and short-lived, and the garbage collector (lesson 2.11.2) clears them away. Unlike Select, Map and Bind aren't lazy: each runs its function the moment it's called.

            **Why the switches compile.** Map's two arms make different cases, a Some<TResult> and a None<TResult>, and neither is the other, so the switch has no type of its own. As lesson 2.18.4 showed, the method's return type, Option<TResult>, tells the switch what to be.
            """,
        Examples =
        [
            new WorkedExample(
                "A switch, or Map",
                """
                List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
                string[] wanted = ["Bram", "Dara"];

                foreach (string name in wanted)
                {
                    Option<Hero> found = party.FirstOrNone(hero => hero.Name == name);

                    int bySwitch = found switch
                    {
                        Some<Hero>(var member) => member.Level,
                        _ => 0,
                    };

                    int byMap = found.Map(hero => hero.Level).ValueOr(0);

                    Console.WriteLine($"{name}: {bySwitch} by switch, {byMap} by Map");
                }

                static class OptionExtensions
                {
                    public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                    {
                        Some<T>(var value) => value,
                        _ => fallback,
                    };

                    public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                    {
                        foreach (T item in items)
                        {
                            if (test(item))
                            {
                                return new Some<T>(item);
                            }
                        }

                        return new None<T>();
                    }

                    public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                    {
                        Some<T>(var value) => new Some<TResult>(change(value)),
                        _ => new None<TResult>(),
                    };
                }

                abstract record Option<T>;
                sealed record Some<T>(T Value) : Option<T>;
                sealed record None<T> : Option<T>;

                record Hero(string Name, int Level);
                """,
                """
                This prints:

                ```text
                Bram: 3 by switch, 3 by Map
                Dara: 0 by switch, 0 by Map
                ```

                Each line works out the same number two ways. The switch opens found itself: one arm for a Some, which takes the hero out as member and gives back its level, and `_` for a None. The Map line says the same thing in one go: change the hero inside into its level, then take the level out, or 0.

                For Bram, FirstOrNone finds him, so Map calls `hero => hero.Level` with him and wraps 3 in a Some, and ValueOr takes it out. Nobody is called Dara, so found is a None: Map never calls the lambda, gives back a None<int>, and ValueOr gives 0.

                Map sits in OptionExtensions beside ValueOr and FirstOrNone. Its Some arm opens the option, calls change, and wraps the answer in a new Some<TResult>; its `_` arm makes an empty None<TResult>.

                **Try this:** add `.Map(level => level * 10)` between the first Map and ValueOr, to show the gold a quest pays a hero of that level. Bram's number becomes 30. Dara's stays 0: there was nothing to multiply.
                """),
            new WorkedExample(
                "From typed text to a room",
                """
                string[] typed = ["2", "3", "9", "cellar"];

                foreach (string text in typed)
                {
                    string line = ReadNumber(text)
                        .Bind(RoomAt)
                        .Map(room => $"{room.Name}, out by the {room.Exit}")
                        .ValueOr("no such room");
                    Console.WriteLine($"{text} -> {line}");
                }

                Option<int> ReadNumber(string entry)
                {
                    if (int.TryParse(entry, out int number))
                    {
                        return new Some<int>(number);
                    }

                    return new None<int>();
                }

                Option<Room> RoomAt(int number) => number switch
                {
                    1 => new Some<Room>(new Room("the taproom", "north door")),
                    2 => new Some<Room>(new Room("the cellar", "ladder")),
                    3 => new Some<Room>(new Room("the stables", "yard gate")),
                    _ => new None<Room>(),
                };

                static class OptionExtensions
                {
                    public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                    {
                        Some<T>(var value) => value,
                        _ => fallback,
                    };

                    public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                    {
                        Some<T>(var value) => new Some<TResult>(change(value)),
                        _ => new None<TResult>(),
                    };

                    public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                    {
                        Some<T>(var value) => next(value),
                        _ => new None<TResult>(),
                    };
                }

                abstract record Option<T>;
                sealed record Some<T>(T Value) : Option<T>;
                sealed record None<T> : Option<T>;

                record Room(string Name, string Exit);
                """,
                """
                This prints:

                ```text
                2 -> the cellar, out by the ladder
                3 -> the stables, out by the yard gate
                9 -> no such room
                cellar -> no such room
                ```

                ReadNumber turns the text into an Option<int> with int.TryParse. RoomAt turns a number into a room, but not every number is a room, so it gives back an Option<Room>. That's why the chain uses Bind for it: `.Bind(RoomAt)` hands Bind the method group, Bind calls RoomAt with the number inside, and hands back RoomAt's option as it is. Map then turns the room into a line, and ValueOr ends the chain with a string.

                Follow each text through. `2` becomes a Some 2, then a Some cellar, then a Some line. `9` is a number but not a room: Bind gives back the None that RoomAt made, so Map is skipped. `cellar` isn't a number at all, so ReadNumber's None skips Bind and Map both.

                Both failures end in the same fallback. An option can only say that something is missing, not which step lost it. The next example fixes that with results.

                **Try this:** change `.Bind(RoomAt)` to `.Map(RoomAt)` and read the error the compiler gives for the next line. Then change it back.
                """),
            new WorkedExample(
                "The apothecary's counter, with reasons",
                """
                const int Price = 4;
                const int Purse = 20;
                string[] typed = ["3", "lots", "0", "9"];

                foreach (string text in typed)
                {
                    Result<string> outcome = ReadCount(text)
                        .Bind(count => Afford(count * Price, Purse))
                        .Map(cost => $"You pay {cost} gold and keep {Purse - cost}.");

                    string line = outcome switch
                    {
                        Ok<string>(var message) => message,
                        Failed<string>(var reason) => reason,
                        _ => "(a result nobody planned for)",
                    };
                    Console.WriteLine($"{text}: {line}");
                }

                Result<int> ReadCount(string entry)
                {
                    if (!int.TryParse(entry, out int count))
                    {
                        return new Failed<int>("That isn't a number.");
                    }

                    if (count < 1)
                    {
                        return new Failed<int>("Buy at least one.");
                    }

                    return new Ok<int>(count);
                }

                Result<int> Afford(int cost, int gold)
                {
                    if (cost > gold)
                    {
                        return new Failed<int>($"That costs {cost} gold, and you have {gold}.");
                    }

                    return new Ok<int>(cost);
                }

                static class ResultExtensions
                {
                    public static Result<TResult> Map<T, TResult>(this Result<T> result, Func<T, TResult> change) => result switch
                    {
                        Ok<T>(var value) => new Ok<TResult>(change(value)),
                        Failed<T>(var reason) => new Failed<TResult>(reason),
                        _ => new Failed<TResult>("(a result nobody planned for)"),
                    };

                    public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                    {
                        Ok<T>(var value) => next(value),
                        Failed<T>(var reason) => new Failed<TResult>(reason),
                        _ => new Failed<TResult>("(a result nobody planned for)"),
                    };
                }

                abstract record Result<T>;
                sealed record Ok<T>(T Value) : Result<T>;
                sealed record Failed<T>(string Reason) : Result<T>;
                """,
                """
                This prints:

                ```text
                3: You pay 12 gold and keep 8.
                lots: That isn't a number.
                0: Buy at least one.
                9: That costs 36 gold, and you have 20.
                ```

                Potions cost 4 gold, and you have 20. ReadCount turns the text into a Result<int>: a count, or a reason. Afford can fail too, so it gives back a result, and goes in a Bind. Its lambda needs the price and the purse as well as the count, so Bind is handed a lambda rather than a method group. Map turns the cost into the line to show.

                ResultExtensions has one more arm than OptionExtensions: `Failed<T>(var reason) => new Failed<TResult>(reason)`. A failure is passed on with the same words, as a failure of the next type. So `lots` fails in ReadCount, and its reason travels past Bind and Map untouched. `9` gets through ReadCount, fails in Afford, and that reason travels past Map. The switch at the end prints whichever it finds.

                **Try this:** change Purse to 40, and work out the line for `9` before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Option<int> pouch = new Some<int>(12);
                Option<int> empty = new None<int>();

                Console.WriteLine(pouch.Map(gold => gold * 2).ValueOr(-1));
                Console.WriteLine(empty.Map(gold => gold * 2).ValueOr(-1));
                """,
                "With this lesson's Option records, Map and ValueOr, what does this print?",
                ["24, then -1", "24, then 24", "12, then -1", "24, then -2"],
                0,
                "Map doubles the 12 inside the Some and wraps 24 in a new Some, which ValueOr takes out. The empty pouch is a None, so Map never calls the lambda: it gives back a None, and ValueOr gives the fallback, -1, untouched."),
            new PredictQuestion(
                """
                // Option<int> ReadNumber(string text)
                // Option<Room> RoomAt(int number)
                var nested = ReadNumber("2").Map(RoomAt);
                var flat = ReadNumber("2").Bind(RoomAt);
                """,
                "ReadNumber and RoomAt are the methods from the second example, with their types in the comments. What types are nested and flat?",
                ["Option<Option<Room>> and Option<Room>", "Option<Room> and Option<Room>", "Option<Room> and Option<Option<Room>>", "Room and Room"],
                0,
                "Map wraps whatever its function gives back in a new Some, and RoomAt already gives back an option, so Map makes an option inside an option. Bind hands back RoomAt's option as it is."),
            new PredictQuestion(
                """
                Result<int> start = new Failed<int>("The gate is barred.");

                Result<string> end = start
                    .Map(steps => steps * 2)
                    .Map(steps => $"{steps} steps to the keep");

                string line = end switch
                {
                    Ok<string>(var text) => text,
                    Failed<string>(var reason) => reason,
                    _ => "(a result nobody planned for)",
                };
                Console.WriteLine(line);
                """,
                "With this lesson's result records and ResultExtensions, what does this print?",
                ["The gate is barred.", "0 steps to the keep", "(a result nobody planned for)", "It stops with an exception"],
                0,
                "start is a failure, so neither lambda ever runs. Each Map passes the failure on with the same reason, as a failure of the next type, and the switch prints that reason."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.10.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Swap the switch for Map",
                Prompt = """
                    This program works out how much gold is in the chest the player opens, with a switch. Replace the whole switch with one line that uses Map and `ValueOr(0)`. It should still print:

                    ```text
                    The iron chest: 30 gold
                    The gilded chest: 0 gold
                    ```
                    """,
                StarterCode = """
                    List<Chest> chests = [new Chest("mossy", 12), new Chest("iron", 30)];
                    string[] opened = ["iron", "gilded"];

                    foreach (string name in opened)
                    {
                        Option<Chest> found = chests.FirstOrNone(chest => chest.Name == name);

                        // Replace this switch with Map and ValueOr.
                        int gold = found switch
                        {
                            Some<Chest>(var match) => match.Gold,
                            _ => 0,
                        };

                        Console.WriteLine($"The {name} chest: {gold} gold");
                    }

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Chest(string Name, int Gold);
                    """,
                ExpectedOutput = "The iron chest: 30 gold\nThe gilded chest: 0 gold",
                MustContain = [".Map(", ".ValueOr(0)"],
                MustNotContain = ["Some<Chest>(", "30 gold"],
                Hint = "Map changes the chest inside into its gold: found.Map(chest => chest.Gold). That's an Option<int>, so end the line with .ValueOr(0) to take the number out.",
                Solution = """
                    List<Chest> chests = [new Chest("mossy", 12), new Chest("iron", 30)];
                    string[] opened = ["iron", "gilded"];

                    foreach (string name in opened)
                    {
                        Option<Chest> found = chests.FirstOrNone(chest => chest.Name == name);
                        int gold = found.Map(chest => chest.Gold).ValueOr(0);

                        Console.WriteLine($"The {name} chest: {gold} gold");
                    }

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Chest(string Name, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.10.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Write Map",
                Prompt = """
                    Write a program with the three Option records and a static class `OptionExtensions` holding ValueOr, from lesson 3.10.6, and Map, which you write yourself.

                    A blessing doubles a potion's healing. Start with these two options:

                    ```
                    Option<int> potion = new Some<int>(15);
                    Option<int> emptyFlask = new None<int>();
                    ```

                    Use Map to double the healing in each, and `ValueOr(0)` to take it out. Print:

                    ```text
                    Blessed potion heals 30.
                    Blessed empty flask heals 0.
                    ```
                    """,
                ExpectedOutput = "Blessed potion heals 30.\nBlessed empty flask heals 0.",
                MustContain = ["static class OptionExtensions", ".Map(", ".ValueOr("],
                MustNotContain = ["30"],
                Hint = "Map has ValueOr's shape, with a second type parameter for what change gives back: public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change). A Some becomes new Some<TResult>(change(value)); anything else becomes new None<TResult>().",
                Solution = """
                    Option<int> potion = new Some<int>(15);
                    Option<int> emptyFlask = new None<int>();

                    int blessed = potion.Map(healing => healing * 2).ValueOr(0);
                    int blessedEmpty = emptyFlask.Map(healing => healing * 2).ValueOr(0);

                    Console.WriteLine($"Blessed potion heals {blessed}.");
                    Console.WriteLine($"Blessed empty flask heals {blessedEmpty}.");

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    """,
            },
            new Exercise
            {
                Id = "3.10.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Write Bind: a fair split",
                Prompt = """
                    Two heroes split each pile of gold they find, but only when it splits evenly. Write a program with the Option records and an `OptionExtensions` class holding ValueOr and Map, and Bind, which you write yourself. Then write:

                    - `Option<int> ReadNumber(string entry)`, as in the second example;
                    - `Option<int> HalfOf(int gold)`, which gives back half the gold when it's even, and a None when it's odd.

                    For each of these piles, as typed:

                    ```
                    string[] piles = ["40", "15", "lots", "8"];
                    ```

                    chain ReadNumber, a Bind with HalfOf, a Map that makes the text `20 gold each`, and `ValueOr("no fair split")`, and print:

                    ```text
                    40: 20 gold each
                    15: no fair split
                    lots: no fair split
                    8: 4 gold each
                    ```
                    """,
                ExpectedOutput = "40: 20 gold each\n15: no fair split\nlots: no fair split\n8: 4 gold each",
                MustContain = ["static class OptionExtensions", ".Bind(", "Option<int> HalfOf(", ".Map(", ".ValueOr("],
                MustNotContain = ["20 gold", "4 gold"],
                Hint = "HalfOf already gives back an option, so Bind's Some arm hands back next(value) as it is, with no new Some around it. Then: ReadNumber(pile).Bind(HalfOf).Map(share => $\"{share} gold each\").ValueOr(\"no fair split\"). gold % 2 is 0 when gold is even.",
                Solution = """
                    string[] piles = ["40", "15", "lots", "8"];

                    foreach (string pile in piles)
                    {
                        string split = ReadNumber(pile)
                            .Bind(HalfOf)
                            .Map(share => $"{share} gold each")
                            .ValueOr("no fair split");
                        Console.WriteLine($"{pile}: {split}");
                    }

                    Option<int> ReadNumber(string entry)
                    {
                        if (int.TryParse(entry, out int number))
                        {
                            return new Some<int>(number);
                        }

                        return new None<int>();
                    }

                    Option<int> HalfOf(int gold)
                    {
                        if (gold % 2 != 0)
                        {
                            return new None<int>();
                        }

                        return new Some<int>(gold / 2);
                    }

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;
                    """,
            },
            new Exercise
            {
                Id = "3.10.7.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the weakest foe",
                Prompt = """
                    Without looking back, write a program with the three Option records and a static class `OptionExtensions` holding ValueOr, FirstOrNone and Map. Add a record `Foe(string Name, int Health)` and these foes:

                    ```
                    List<Foe> foes = [new Foe("Wolf", 25), new Foe("Bandit", 8), new Foe("Ghoul", 6)];
                    ```

                    Find the first foe with less than 10 health, Map it to its name, and fall back to `nobody`. Do the same for less than 5 health. Print:

                    ```text
                    Finish off: Bandit
                    Finish off: nobody
                    ```
                    """,
                ExpectedOutput = "Finish off: Bandit\nFinish off: nobody",
                MustContain = [".FirstOrNone(", ".Map(", ".ValueOr(", "sealed record None<T>"],
                MustNotContain = ["Finish off: Bandit", "Finish off: nobody"],
                Hint = "FirstOrNone gives an Option<Foe>; .Map(foe => foe.Name) makes it an Option<string>; .ValueOr(\"nobody\") ends the chain. The records are abstract record Option<T>, and two sealed records derived from it: Some<T>(T Value) and None<T>.",
                Solution = """
                    List<Foe> foes = [new Foe("Wolf", 25), new Foe("Bandit", 8), new Foe("Ghoul", 6)];

                    string weak = foes.FirstOrNone(foe => foe.Health < 10).Map(foe => foe.Name).ValueOr("nobody");
                    string weaker = foes.FirstOrNone(foe => foe.Health < 5).Map(foe => foe.Name).ValueOr("nobody");

                    Console.WriteLine($"Finish off: {weak}");
                    Console.WriteLine($"Finish off: {weaker}");

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.10.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Untangle the switches",
                Prompt = """
                    This program finds the room the player typed with a switch inside a switch. Replace both switches with one chain: ReadNumber, a Bind with RoomAt, a Map that makes the line, and ValueOr. It should still print:

                    ```text
                    You enter the common room.
                    There's no such room.
                    There's no such room.
                    ```
                    """,
                StarterCode = """
                    string[] typed = ["1", "4", "two"];

                    foreach (string text in typed)
                    {
                        // Replace these switches with one chain: Bind, Map and ValueOr.
                        string line = ReadNumber(text) switch
                        {
                            Some<int>(var number) => RoomAt(number) switch
                            {
                                Some<Room>(var room) => $"You enter {room.Name}.",
                                _ => "There's no such room.",
                            },
                            _ => "There's no such room.",
                        };
                        Console.WriteLine(line);
                    }

                    Option<int> ReadNumber(string entry)
                    {
                        if (int.TryParse(entry, out int number))
                        {
                            return new Some<int>(number);
                        }

                        return new None<int>();
                    }

                    Option<Room> RoomAt(int number) => number switch
                    {
                        1 => new Some<Room>(new Room("the common room")),
                        2 => new Some<Room>(new Room("the kitchen")),
                        3 => new Some<Room>(new Room("the loft")),
                        _ => new None<Room>(),
                    };

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Room(string Name);
                    """,
                ExpectedOutput = "You enter the common room.\nThere's no such room.\nThere's no such room.",
                MustContain = [".Bind(", ".Map(", ".ValueOr("],
                MustNotContain = ["Some<int>(var", "Some<Room>(var"],
                Hint = "ReadNumber(text) gives an Option<int>. RoomAt gives back an option itself, so it goes in a Bind: .Bind(RoomAt). Then .Map(room => $\"You enter {room.Name}.\") and .ValueOr(\"There's no such room.\").",
                Solution = """
                    string[] typed = ["1", "4", "two"];

                    foreach (string text in typed)
                    {
                        string line = ReadNumber(text)
                            .Bind(RoomAt)
                            .Map(room => $"You enter {room.Name}.")
                            .ValueOr("There's no such room.");
                        Console.WriteLine(line);
                    }

                    Option<int> ReadNumber(string entry)
                    {
                        if (int.TryParse(entry, out int number))
                        {
                            return new Some<int>(number);
                        }

                        return new None<int>();
                    }

                    Option<Room> RoomAt(int number) => number switch
                    {
                        1 => new Some<Room>(new Room("the common room")),
                        2 => new Some<Room>(new Room("the kitchen")),
                        3 => new Some<Room>(new Room("the loft")),
                        _ => new None<Room>(),
                    };

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Room(string Name);
                    """,
            },
            new Exercise
            {
                Id = "3.10.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The quest board, with reasons",
                Prompt = """
                    A level 5 hero reads the quest board and types the numbers of the quests she wants. Write a program with the result records from lesson 2.18.4 and this lesson's `ResultExtensions`, a record `Quest(int Number, string Title, int Level)`, and:

                    ```
                    const int HeroLevel = 5;

                    List<Quest> board =
                    [
                        new Quest(1, "Wolves at the mill", 2),
                        new Quest(2, "The drowned bell", 4),
                        new Quest(3, "The grave knight", 8)
                    ];

                    string[] typed = ["2", "7", "abc", "3"];
                    ```

                    Write three methods that each give back a result:

                    - `Result<int> ReadNumber(string entry)`, failing with `That isn't a quest number.`;
                    - `Result<Quest> QuestAt(List<Quest> all, int number)`, failing with `There's no quest 7.` for 7;
                    - `Result<Quest> CanTake(Quest quest, int level)`, failing with `The grave knight needs level 8.` when the hero's level is too low.

                    For each typed number, chain them with Bind, then Map the quest to `Quest taken: The drowned bell.`, and print the message or the reason:

                    ```text
                    2: Quest taken: The drowned bell.
                    7: There's no quest 7.
                    abc: That isn't a quest number.
                    3: The grave knight needs level 8.
                    ```
                    """,
                ExpectedOutput = "2: Quest taken: The drowned bell.\n7: There's no quest 7.\nabc: That isn't a quest number.\n3: The grave knight needs level 8.",
                MustContain = ["static class ResultExtensions", ".Bind(", ".Map(", "Result<Quest> CanTake("],
                MustNotContain = ["Quest taken: The", "no quest 7", "needs level 8"],
                Hint = "QuestAt needs the board as well as the number, so hand Bind a lambda: .Bind(number => QuestAt(board, number)). CanTake gives back a result too, so it's another Bind; turning the quest into its line is a Map. A switch with an Ok<string> arm and a Failed<string> arm takes out the message or the reason.",
                Solution = """
                    const int HeroLevel = 5;

                    List<Quest> board =
                    [
                        new Quest(1, "Wolves at the mill", 2),
                        new Quest(2, "The drowned bell", 4),
                        new Quest(3, "The grave knight", 8)
                    ];

                    string[] typed = ["2", "7", "abc", "3"];

                    foreach (string text in typed)
                    {
                        Result<string> outcome = ReadNumber(text)
                            .Bind(number => QuestAt(board, number))
                            .Bind(quest => CanTake(quest, HeroLevel))
                            .Map(quest => $"Quest taken: {quest.Title}.");

                        string line = outcome switch
                        {
                            Ok<string>(var message) => message,
                            Failed<string>(var reason) => reason,
                            _ => "(a result nobody planned for)",
                        };
                        Console.WriteLine($"{text}: {line}");
                    }

                    Result<int> ReadNumber(string entry)
                    {
                        if (int.TryParse(entry, out int number))
                        {
                            return new Ok<int>(number);
                        }

                        return new Failed<int>("That isn't a quest number.");
                    }

                    Result<Quest> QuestAt(List<Quest> all, int number)
                    {
                        foreach (Quest quest in all)
                        {
                            if (quest.Number == number)
                            {
                                return new Ok<Quest>(quest);
                            }
                        }

                        return new Failed<Quest>($"There's no quest {number}.");
                    }

                    Result<Quest> CanTake(Quest quest, int level)
                    {
                        if (level < quest.Level)
                        {
                            return new Failed<Quest>($"{quest.Title} needs level {quest.Level}.");
                        }

                        return new Ok<Quest>(quest);
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Map<T, TResult>(this Result<T> result, Func<T, TResult> change) => result switch
                        {
                            Ok<T>(var value) => new Ok<TResult>(change(value)),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => new Failed<TResult>("(a result nobody planned for)"),
                        };

                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => new Failed<TResult>("(a result nobody planned for)"),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(string Reason) : Result<T>;

                    record Quest(int Number, string Title, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.10.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The ranger's companion",
                Prompt = """
                    Some heroes keep a beast as a companion, and some don't, so a hero's companion is an option: the beast's name, or none. Write a program with the Option records, an `OptionExtensions` class holding ValueOr, FirstOrNone, Map and Bind, the records `Hero(string Name, Option<string> Companion)` and `Beast(string Name, int Level)`, and:

                    ```
                    List<Hero> party =
                    [
                        new Hero("Ayla", new Some<string>("Ash")),
                        new Hero("Bram", new None<string>()),
                        new Hero("Cole", new Some<string>("Fern")),
                        new Hero("Dara", new Some<string>("Thorn"))
                    ];

                    List<Beast> beasts = [new Beast("Ash", 4), new Beast("Fern", 6)];
                    string[] names = ["Ayla", "Bram", "Cole", "Dara", "Wren"];
                    ```

                    For each name, write one chain: find the hero, Bind to her companion's name, Bind to the beast with that name, Map the beast to a line, and fall back to `no companion here`. Print:

                    ```text
                    Ayla: Ash, level 4
                    Bram: no companion here
                    Cole: Fern, level 6
                    Dara: no companion here
                    Wren: no companion here
                    ```
                    """,
                ExpectedOutput = "Ayla: Ash, level 4\nBram: no companion here\nCole: Fern, level 6\nDara: no companion here\nWren: no companion here",
                MustContain = ["Option<string> Companion", ".FirstOrNone(", ".Bind(", ".Map(", ".ValueOr("],
                MustNotContain = ["Ash, level 4", "Fern, level 6"],
                Hint = "Each step that can come up empty gives back an option, so it's a Bind: hero => hero.Companion, then companion => beasts.FirstOrNone(beast => beast.Name == companion). Only turning the beast into a line is a Map.",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", new Some<string>("Ash")),
                        new Hero("Bram", new None<string>()),
                        new Hero("Cole", new Some<string>("Fern")),
                        new Hero("Dara", new Some<string>("Thorn"))
                    ];

                    List<Beast> beasts = [new Beast("Ash", 4), new Beast("Fern", 6)];
                    string[] names = ["Ayla", "Bram", "Cole", "Dara", "Wren"];

                    foreach (string name in names)
                    {
                        string line = party.FirstOrNone(hero => hero.Name == name)
                            .Bind(hero => hero.Companion)
                            .Bind(companion => beasts.FirstOrNone(beast => beast.Name == companion))
                            .Map(beast => $"{beast.Name}, level {beast.Level}")
                            .ValueOr("no companion here");
                        Console.WriteLine($"{name}: {line}");
                    }

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Hero(string Name, Option<string> Companion);
                    record Beast(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.10.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Where to?",
                Prompt = """
                    The inn has three rooms, and the strongroom's door is locked. Write a program with the Option records, an `OptionExtensions` class holding ValueOr, FirstOrNone, Map and Bind, a record `Room(int Number, string Name, bool DoorOpen)` and:

                    ```
                    List<Room> rooms =
                    [
                        new Room(1, "the taproom", true),
                        new Room(2, "the cellar", true),
                        new Room(3, "the strongroom", false)
                    ];
                    ```

                    Write two pure methods:

                    - `Option<int> ReadRoomNumber(string typed)`, which gives the number from a command such as `go 2`, and a None for anything else. A switch with a list pattern and a when clause reads it well.
                    - `Option<Room> Enter(Room room)`, which gives the room back only when its door is open.

                    Then loop: print `Where to?`, read a command, trimmed and in lower case. On `rest`, or when the input runs out, print `You rest by the fire.` and stop. Otherwise make the line with one chain: ReadRoomNumber, a Bind that finds the room with FirstOrNone, a Bind with Enter, a Map to `You go into the cellar.`, and `ValueOr("You can't go that way.")`. Print it.

                    When the player types `go 2`, `go 3`, `go 9`, `go two`, `dance`, `go 1` and `rest`, it prints:

                    ```text
                    Where to?
                    You go into the cellar.
                    Where to?
                    You can't go that way.
                    Where to?
                    You can't go that way.
                    Where to?
                    You can't go that way.
                    Where to?
                    You can't go that way.
                    Where to?
                    You go into the taproom.
                    Where to?
                    You rest by the fire.
                    ```
                    """,
                ExpectedOutput = "Where to?\nYou go into the cellar.\nWhere to?\nYou can't go that way.\nWhere to?\nYou can't go that way.\nWhere to?\nYou can't go that way.\nWhere to?\nYou can't go that way.\nWhere to?\nYou go into the taproom.\nWhere to?\nYou rest by the fire.",
                Input = ["go 2", "go 3", "go 9", "go two", "dance", "go 1", "rest"],
                MustContain = ["Option<int> ReadRoomNumber(", "Option<Room> Enter(", ".FirstOrNone(", ".Bind(", ".Map(", ".ValueOr(\"You can't go that way.\")"],
                MustNotContain = ["You go into the cellar", "You go into the taproom"],
                Hint = "A list pattern reads the command: [\"go\", var digits] when int.TryParse(digits, out int number) => new Some<int>(number), and _ => new None<int>(). In the chain, finding the room and Enter can each come up empty, so both are Binds: .Bind(number => rooms.FirstOrNone(room => room.Number == number)) and .Bind(Enter).",
                Solution = """
                    List<Room> rooms =
                    [
                        new Room(1, "the taproom", true),
                        new Room(2, "the cellar", true),
                        new Room(3, "the strongroom", false)
                    ];

                    while (true)
                    {
                        Console.WriteLine("Where to?");
                        string command = (Console.ReadLine() ?? "rest").Trim().ToLower();
                        if (command == "rest")
                        {
                            Console.WriteLine("You rest by the fire.");
                            break;
                        }

                        string line = ReadRoomNumber(command)
                            .Bind(number => rooms.FirstOrNone(room => room.Number == number))
                            .Bind(Enter)
                            .Map(room => $"You go into {room.Name}.")
                            .ValueOr("You can't go that way.");
                        Console.WriteLine(line);
                    }

                    Option<int> ReadRoomNumber(string typed) => typed.Split(' ') switch
                    {
                        ["go", var digits] when int.TryParse(digits, out int number) => new Some<int>(number),
                        _ => new None<int>(),
                    };

                    Option<Room> Enter(Room room)
                    {
                        if (!room.DoorOpen)
                        {
                            return new None<Room>();
                        }

                        return new Some<Room>(room);
                    }

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Room(int Number, string Name, bool DoorOpen);
                    """,
            },
            new Exercise
            {
                Id = "3.10.7.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The smith's orders",
                Prompt = """
                    The smith takes orders such as `sword 2`, and each order is judged against the 10 iron in her store. Write a program with the result records from lesson 2.18.4 and a static class `ResultExtensions` whose Map and Bind you write yourself, so that a failure passes its reason on. Add a record `Order(string Item, int Count)` and:

                    ```
                    const int Store = 10;
                    string[] orders = ["sword 2", "axe 3", "helm two", "bow 1", "helm 4"];
                    ```

                    Write three methods that each give back a result:

                    - `Result<Order> ReadOrder(string typed)`: an item and a number, or the reason `Write an item and a number, such as sword 2.`;
                    - `Result<int> IronFor(Order wanted)`: the iron the order needs, at 3 a sword, 4 an axe and 2 a helm, or `The smith can't make a bow.` for anything else;
                    - `Result<int> CheckStore(int iron)`: the iron back if the store has enough, or `That needs 12 iron, and the store has 10.`

                    For each order, chain ReadOrder, `.Bind(IronFor)`, `.Bind(CheckStore)` and a Map to `Forged with 6 iron, 4 left.`, and print the message or the reason:

                    ```text
                    sword 2: Forged with 6 iron, 4 left.
                    axe 3: That needs 12 iron, and the store has 10.
                    helm two: Write an item and a number, such as sword 2.
                    bow 1: The smith can't make a bow.
                    helm 4: Forged with 8 iron, 2 left.
                    ```
                    """,
                ExpectedOutput = "sword 2: Forged with 6 iron, 4 left.\naxe 3: That needs 12 iron, and the store has 10.\nhelm two: Write an item and a number, such as sword 2.\nbow 1: The smith can't make a bow.\nhelm 4: Forged with 8 iron, 2 left.",
                MustContain = ["static class ResultExtensions", ".Bind(IronFor)", ".Bind(CheckStore)", ".Map("],
                MustNotContain = ["Forged with 6", "needs 12 iron", "can't make a bow"],
                Hint = "Result's Map and Bind are Option's with one more arm: Failed<T>(var reason) => new Failed<TResult>(reason), so the reason travels on; keep a last _ arm too. ReadOrder reads well as a switch on typed.Split(' ') with the list pattern [var item, var digits] and a when clause, and IronFor as a switch on wanted.Item.",
                Solution = """
                    const int Store = 10;
                    string[] orders = ["sword 2", "axe 3", "helm two", "bow 1", "helm 4"];

                    foreach (string order in orders)
                    {
                        Result<string> outcome = ReadOrder(order)
                            .Bind(IronFor)
                            .Bind(CheckStore)
                            .Map(iron => $"Forged with {iron} iron, {Store - iron} left.");

                        string line = outcome switch
                        {
                            Ok<string>(var message) => message,
                            Failed<string>(var reason) => reason,
                            _ => "(a result nobody planned for)",
                        };
                        Console.WriteLine($"{order}: {line}");
                    }

                    Result<Order> ReadOrder(string typed) => typed.Split(' ') switch
                    {
                        [var item, var digits] when int.TryParse(digits, out int count) => new Ok<Order>(new Order(item, count)),
                        _ => new Failed<Order>("Write an item and a number, such as sword 2."),
                    };

                    Result<int> IronFor(Order wanted) => wanted.Item switch
                    {
                        "sword" => new Ok<int>(3 * wanted.Count),
                        "axe" => new Ok<int>(4 * wanted.Count),
                        "helm" => new Ok<int>(2 * wanted.Count),
                        _ => new Failed<int>($"The smith can't make a {wanted.Item}."),
                    };

                    Result<int> CheckStore(int iron)
                    {
                        if (iron > Store)
                        {
                            return new Failed<int>($"That needs {iron} iron, and the store has {Store}.");
                        }

                        return new Ok<int>(iron);
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Map<T, TResult>(this Result<T> result, Func<T, TResult> change) => result switch
                        {
                            Ok<T>(var value) => new Ok<TResult>(change(value)),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => new Failed<TResult>("(a result nobody planned for)"),
                        };

                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => new Failed<TResult>("(a result nobody planned for)"),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(string Reason) : Result<T>;

                    record Order(string Item, int Count);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.10.7.d1",
                Prompt = """
                    This program should print:

                    ```text
                    2: the cellar
                    5: no such room
                    ```

                    It doesn't compile: error **CS1061**, 'Option<Room>' does not contain a definition for 'Name'. Fix the chain.
                    """,
                BrokenCode = """
                    string[] typed = ["2", "5"];

                    foreach (string text in typed)
                    {
                        string line = ReadNumber(text)
                            .Map(RoomAt)
                            .Map(room => room.Name)
                            .ValueOr("no such room");
                        Console.WriteLine($"{text}: {line}");
                    }

                    Option<int> ReadNumber(string entry)
                    {
                        if (int.TryParse(entry, out int number))
                        {
                            return new Some<int>(number);
                        }

                        return new None<int>();
                    }

                    Option<Room> RoomAt(int number) => number switch
                    {
                        1 => new Some<Room>(new Room("the taproom")),
                        2 => new Some<Room>(new Room("the cellar")),
                        _ => new None<Room>(),
                    };

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Room(string Name);
                    """,
                ExpectedOutput = "2: the cellar\n5: no such room",
                Hint = "RoomAt gives back an option already, so Map wraps it in another, and the next lambda is handed an Option<Room>, not a Room. Which method hands back the function's option as it is?",
                Solution = """
                    string[] typed = ["2", "5"];

                    foreach (string text in typed)
                    {
                        string line = ReadNumber(text)
                            .Bind(RoomAt)
                            .Map(room => room.Name)
                            .ValueOr("no such room");
                        Console.WriteLine($"{text}: {line}");
                    }

                    Option<int> ReadNumber(string entry)
                    {
                        if (int.TryParse(entry, out int number))
                        {
                            return new Some<int>(number);
                        }

                        return new None<int>();
                    }

                    Option<Room> RoomAt(int number) => number switch
                    {
                        1 => new Some<Room>(new Room("the taproom")),
                        2 => new Some<Room>(new Room("the cellar")),
                        _ => new None<Room>(),
                    };

                    static class OptionExtensions
                    {
                        public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                        {
                            Some<T>(var value) => value,
                            _ => fallback,
                        };

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Room(string Name);
                    """,
            },
            new DebugDrill
            {
                Id = "3.10.7.d2",
                Prompt = """
                    This program should print:

                    ```text
                    3: You buy 3 arrows.
                    abc: That isn't a number.
                    ```

                    It prints `abc: Something went wrong.` instead: the failure's reason is lost on the way through Map. Fix ResultExtensions' Map so that a failure keeps its reason.
                    """,
                BrokenCode = """
                    string[] typed = ["3", "abc"];

                    foreach (string text in typed)
                    {
                        Result<string> outcome = ReadCount(text).Map(count => $"You buy {count} arrows.");

                        string line = outcome switch
                        {
                            Ok<string>(var message) => message,
                            Failed<string>(var reason) => reason,
                            _ => "(a result nobody planned for)",
                        };
                        Console.WriteLine($"{text}: {line}");
                    }

                    Result<int> ReadCount(string entry)
                    {
                        if (!int.TryParse(entry, out int count))
                        {
                            return new Failed<int>("That isn't a number.");
                        }

                        return new Ok<int>(count);
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Map<T, TResult>(this Result<T> result, Func<T, TResult> change) => result switch
                        {
                            Ok<T>(var value) => new Ok<TResult>(change(value)),
                            _ => new Failed<TResult>("Something went wrong."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(string Reason) : Result<T>;
                    """,
                ExpectedOutput = "3: You buy 3 arrows.\nabc: That isn't a number.",
                Hint = "Map's last arm makes a brand-new failure with words of its own. Add an arm above it for Failed<T>(var reason) that passes the same reason on in a new Failed<TResult>.",
                Solution = """
                    string[] typed = ["3", "abc"];

                    foreach (string text in typed)
                    {
                        Result<string> outcome = ReadCount(text).Map(count => $"You buy {count} arrows.");

                        string line = outcome switch
                        {
                            Ok<string>(var message) => message,
                            Failed<string>(var reason) => reason,
                            _ => "(a result nobody planned for)",
                        };
                        Console.WriteLine($"{text}: {line}");
                    }

                    Result<int> ReadCount(string entry)
                    {
                        if (!int.TryParse(entry, out int count))
                        {
                            return new Failed<int>("That isn't a number.");
                        }

                        return new Ok<int>(count);
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Map<T, TResult>(this Result<T> result, Func<T, TResult> change) => result switch
                        {
                            Ok<T>(var value) => new Ok<TResult>(change(value)),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => new Failed<TResult>("(a result nobody planned for)"),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(string Reason) : Result<T>;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Map do when the option is a None?",
                null,
                ["Gives back a None of the new type, without calling the function", "Calls the function with 0", "Stops the program with an exception", "Gives back the fallback"],
                0,
                "There's no value to hand the function, so Map never calls it. It gives back a None, typed for what the function would have made, and the chain carries on with that."),
            new QuizQuestion(
                "found is an Option<Hero>. Which gives an Option<int> holding the hero's level?",
                null,
                ["found.Map(hero => hero.Level)", "found.Bind(hero => hero.Level)", "found.ValueOr(hero => hero.Level)", "found.Level"],
                0,
                "The lambda gives back a plain int, so Map is the one: it wraps the level in a Some. Bind needs a function that gives back an option, ValueOr wants a fallback value, and an option has no Level to reach."),
            new QuizQuestion(
                "RoomAt gives back an Option<Room>. Why chain it with Bind(RoomAt) rather than Map(RoomAt)?",
                null,
                ["Map would wrap RoomAt's option in another one, an Option<Option<Room>>", "Map can't take a method group", "Bind calls RoomAt twice, to be sure", "Bind runs faster than Map"],
                0,
                "Map wraps whatever its function gives back. When that's already an option, you get an option inside an option, and the next step can't reach the room. Bind hands back RoomAt's option as it is."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "int level = found.Map(hero => hero.Level);",
                ["Map gives back an Option<int>, not an int: CS0029. End the chain with ValueOr", "Map can't turn a Hero into an int", "found must be checked with is before Map", "Map only works on options of strings"],
                0,
                "The level is still wrapped: Map's answer is an Option<int>, and there's no conversion from that to an int. .ValueOr(0) at the end takes the value out, or gives 0."),
            new QuizQuestion(
                "Which LINQ method does for sequences what Bind does for options?",
                null,
                ["SelectMany", "Select", "Where", "Aggregate"],
                0,
                "Select is Map for sequences. When each item gives back a sequence, Select makes a sequence of sequences, and SelectMany flattens it into one, just as Bind avoids an option inside an option."),
        ],
        RecapCards =
        [
            new RecapCard("3.10.7.c1", "What does Map do with an option?", "If there's a value, it runs the function on it and wraps the answer in a new Some. A None stays a None, and the function never runs."),
            new RecapCard("3.10.7.c2", "When do you use Bind instead of Map?", "When the function gives back an option itself. Bind hands back that option as it is, so you don't get an option inside an option."),
            new RecapCard("3.10.7.c3", "What happens in a chain of Map and Bind when one step gives back a None?", "Every later step is skipped, and the None is passed along to the end, where ValueOr gives the fallback."),
            new RecapCard("3.10.7.c4", "What do Map and Bind do for a result?", "The same as for an option, except that a failure is passed along with its reason, past every later step."),
        ],
    };

    private static LessonContent WhenFunctionalStyleHelps() => new()
    {
        LessonId = "3.10.8",
        Concept = """
            You've now met every habit this unit teaches: pure functions, immutable data, higher-order functions, composition, pipelines and options. Before this unit, nearly everything you wrote was **imperative**: written as steps that change things one after another, such as a loop that adds to a running total. Both styles are C#, and good C# uses both. This lesson is about choosing.

            **Why it matters.** Emberfall needs rules you can trust: how hard a blow lands, what a potion costs, how much XP a kill is worth. That's where bugs hide, and where pure functions shine. But the game also has to read what the player types, print the log and save to a file. Those jobs are side effects by nature: no amount of cleverness makes printing pure. Write everything one way, and you get either rules tangled up with printing, or printing twisted into knots.

            **The pattern.** The usual answer is a **functional core, imperative shell**: a design where pure functions and immutable data hold the rules in the middle, and a thin outer part does the input, output and other side effects. The core decides; the shell asks it, then does what it says.

            Think of an inn's kitchen. The recipe card is the core: the same card gives the same stew every time, and reading it changes nothing. The cook is the shell: she takes the orders, lights the fire, serves the bowls and wipes the table. Nobody writes "now shout at the pot boy" on a recipe card.

            **A small core and shell:**

            ```
            int gold = 20;
            string[] orders = ["stew", "ale", "pie"];

            foreach (string order in orders)
            {
                Purchase result = Buy(gold, order);
                Console.WriteLine(result.Line);
                gold = result.GoldLeft;
            }

            Purchase Buy(int purse, string item)
            {
                int price = PriceOf(item);
                if (price > purse)
                {
                    return new Purchase(purse, $"The {item} costs {price}. You have {purse}.");
                }

                return new Purchase(purse - price, $"You buy the {item}. {purse - price} gold left.");
            }

            int PriceOf(string item) => item switch
            {
                "stew" => 6,
                "ale" => 2,
                "pie" => 15,
                _ => 0,
            };

            record Purchase(int GoldLeft, string Line);
            ```

            ```text
            You buy the stew. 14 gold left.
            You buy the ale. 12 gold left.
            The pie costs 15. You have 12.
            ```

            **Piece by piece:**

            - Buy is the core. It reads only its parameters and gives back a Purchase: the gold left, and the line to show. It prints nothing and changes nothing.
            - PriceOf is core too: a rule, written as a switch expression.
            - The foreach loop is the shell, and it's imperative on purpose. It calls Buy, prints the line, and stores the new gold with `gold = result.GoldLeft;`. Those are the program's only side effects, and they're all in three lines.

            **Where functional style helps:**

            - Rules and calculations: damage, prices, XP, loot from a roll. Write them as pure functions.
            - Data you keep a history of, undo or share: immutable records and with.
            - Questions about collections: LINQ.
            - Lookups that can fail: options, chained with Map and Bind.

            **Where imperative style is better:**

            - Input and output, files, the clock and dice. They belong in the shell.
            - A loop that reads more easily than the clever chain that would replace it. Aggregate with a tuple accumulator is often harder to follow than a foreach with two variables.
            - Building long text, with a StringBuilder (lesson 1.9.12).
            - Code that changes many objects many times a second. In Unity, some of a script's code runs every frame, dozens of times a second. A new record for every change there gives the garbage collector (lesson 2.11.2) plenty of work, so code like that usually changes the objects it has, while the rules it applies stay pure.

            **Changes inside are fine.** Purity is about what can be seen from outside. A function that fills a local list in a loop and gives it back is still pure: the list is its own, made fresh on every call, and nothing outside changes.

            **The rules:**

            1. Write the game's rules as pure functions that work on immutable data.
            2. Keep input, output, files, the clock and dice in a thin shell around them.
            3. The shell calls the core, does what the answer says, and stores the new state.
            4. Changing a function's own local variables is fine; changing anything outside it isn't.
            5. Choose whichever style reads most clearly for each piece. A plain loop isn't a failure.

            **Common mistakes:**

            - One long chain nobody can read. If every line needs a comment, a loop or a few named steps (lesson 3.8.11) would do better.
            - Side effects hidden in a Select or Map lambda. With deferred execution (lesson 3.8.9), a print inside Select runs when the query is walked, and again on every walk.
            - Printing inside a rule. Then every caller gets the message, wanted or not, and the rule can't be checked quietly.
            - Copying a large immutable state many times a second, where changing one value would do.
            - Calling the core and not storing its answer. `Buy(gold, "stew");` on a line of its own compiles, and nothing changes.
            """,
        UnderTheHood = """
            **C# grew into it.** C# began as an object-oriented language and has gained functional features over the years: lambdas and LINQ arrived in C# 3.0, in 2007, and records and with in C# 9, in 2020. That's why you'll meet every mix of the two styles in real code, from loops that LINQ could replace to chains that a loop would have said more plainly.

            **The core is easy to test.** A test for Buy is a line or two: call it with 20 gold and "stew", and check what comes back. Nothing needs setting up first and nothing needs tidying afterwards, because Buy reads only its parameters and changes nothing. Unit 4.4 writes tests like that. The shell is harder to test, which is why it's kept thin: there's little in it to go wrong.

            **What a new record costs.** Each with makes a small new object on the heap, and the garbage collector clears away the old ones later. For a shop, a menu or a turn of combat, you'll never notice. In a loop that runs millions of times, it adds up. Adding to a List<T> changes the list in place, while ImmutableList<T>'s Add builds new nodes every time (lesson 3.3.5). So keep the functional style where it makes the code clearer, and change things in place where speed truly needs it.
            """,
        Words =
        [
            new GlossaryWord("imperative", "Written as steps that change things one after another, such as a loop that adds to a running total."),
            new GlossaryWord("functional core, imperative shell", "A design where pure functions and immutable data hold the rules in the middle, and a thin outer part does the input, output and other side effects."),
        ],
        Examples =
        [
            new WorkedExample(
                "The fight, core and shell",
                """
                Fight fight = new Fight(120, 40);
                string[] moves = ["strike", "guard", "strike", "strike"];

                foreach (string move in moves)
                {
                    Turn turn = Play(fight, move);
                    Console.WriteLine(turn.Line);
                    fight = turn.After;
                }

                Console.WriteLine(fight.FoeHealth == 0 ? "The wolf falls." : "The wolf still stands.");

                Turn Play(Fight now, string choice)
                {
                    if (choice == "guard")
                    {
                        Fight guarded = now with { HeroHealth = now.HeroHealth - 3 };
                        return new Turn(guarded, $"You guard. The bite only does 3. You have {guarded.HeroHealth}.");
                    }

                    Fight struck = now with { FoeHealth = Math.Max(0, now.FoeHealth - 14), HeroHealth = now.HeroHealth - 8 };
                    return new Turn(struck, $"You strike for 14. The wolf bites for 8. Wolf {struck.FoeHealth}, you {struck.HeroHealth}.");
                }

                record Fight(int HeroHealth, int FoeHealth);
                record Turn(Fight After, string Line);
                """,
                """
                This prints:

                ```text
                You strike for 14. The wolf bites for 8. Wolf 26, you 112.
                You guard. The bite only does 3. You have 109.
                You strike for 14. The wolf bites for 8. Wolf 12, you 101.
                You strike for 14. The wolf bites for 8. Wolf 0, you 93.
                The wolf falls.
                ```

                Play is the core. It's handed the fight as it is now and the player's choice, and gives back a Turn: the fight afterwards, made with with, and the line that says what happened. It never prints, and the Fight it was handed is never changed.

                The foreach loop is the shell. For each move it asks Play, prints the line, and stores the new fight in `fight`, so the next turn starts from it. The last line reads the final state and prints how the fight ended.

                Written the tangled way, the same fight keeps its health in two variables and changes and prints them inside the loop:

                ```
                int heroHealth = 120;
                int wolfHealth = 40;
                foreach (string move in moves)
                {
                    if (move == "guard")
                    {
                        heroHealth -= 3;
                        Console.WriteLine($"You guard. The bite only does 3. You have {heroHealth}.");
                    }
                    else
                    {
                        wolfHealth = Math.Max(0, wolfHealth - 14);
                        heroHealth -= 8;
                        Console.WriteLine($"You strike for 14. The wolf bites for 8. Wolf {wolfHealth}, you {heroHealth}.");
                    }
                }
                ```

                It prints exactly the same. The difference is that the rules for a strike and a guard can't be used without printing, and can't be checked without running the whole loop. Play can be called from anywhere, as often as you like.

                **Try this:** add a third choice to Play, `"flee"`, that gives back the fight unchanged with the line `You back away. The wolf watches you go.`, and add it to the moves.
                """),
            new WorkedExample(
                "Changes inside, pure outside",
                """
                int[] hits = [12, 9, 15, 7];

                Console.WriteLine($"Hits: {string.Join(", ", hits)}");
                Console.WriteLine($"Running totals: {string.Join(", ", RunningTotals(hits))}");
                Console.WriteLine($"Asked again: {string.Join(", ", RunningTotals(hits))}");
                Console.WriteLine($"Hits now: {string.Join(", ", hits)}");

                List<int> RunningTotals(int[] amounts)
                {
                    List<int> sums = [];
                    int sum = 0;
                    foreach (int amount in amounts)
                    {
                        sum += amount;
                        sums.Add(sum);
                    }

                    return sums;
                }
                """,
                """
                This prints:

                ```text
                Hits: 12, 9, 15, 7
                Running totals: 12, 21, 36, 43
                Asked again: 12, 21, 36, 43
                Hits now: 12, 9, 15, 7
                ```

                RunningTotals is written imperatively inside: a loop, a variable changed with +=, and a list that grows with Add. Yet it's a pure function. sum and sums are its own local variables, made fresh on every call, so nothing outside can see them change. It reads only its parameter, and the array it was handed is never changed.

                The two tests of purity from lesson 3.10.1 both pass. Asked twice with the same hits, it gives the same totals. And after both calls, the hits are just as they were.

                **Try this:** move `List<int> sums = [];` above the method, to the top of the program, so every call adds to the same list. Run it, and the Asked again line comes out twice as long: the function now changes something outside itself, so the same hits no longer give the same answer.
                """),
            new WorkedExample(
                "A chain, Aggregate or a loop",
                """
                int[] drops = [4, 0, 12, 7, 0, 30];

                List<int> paying = drops.Where(gold => gold > 0).ToList();
                Console.WriteLine($"Chain: {paying.Count} drops, {paying.Sum()} gold");

                var tally = drops.Aggregate((Count: 0, Total: 0), (so, gold) => (gold > 0 ? so.Count + 1 : so.Count, so.Total + gold));
                Console.WriteLine($"Aggregate: {tally.Count} drops, {tally.Total} gold");

                int count = 0;
                int total = 0;
                foreach (int coins in drops)
                {
                    if (coins > 0)
                    {
                        count++;
                        total += coins;
                    }
                }

                Console.WriteLine($"Loop: {count} drops, {total} gold");
                """,
                """
                This prints:

                ```text
                Chain: 4 drops, 53 gold
                Aggregate: 4 drops, 53 gold
                Loop: 4 drops, 53 gold
                ```

                Three ways to count the drops that held gold and add up what they held. All three give the same answer; the question is which one the next reader understands fastest.

                The chain says it in words: keep the drops with gold, then count them and sum them. ToList keeps the result, so Count and Sum don't walk the query twice (lesson 3.9.11).

                The Aggregate walks the drops once, with a tuple as its accumulator (lesson 3.9.7). It's correct, but you have to stop and work out what the conditional inside the tuple is doing.

                The loop is longer, but every line is plain. Here the chain is probably the clearest, and the loop is a fine second. Aggregate is the clever one, and clever is rarely what you want to read again in six months.

                **Try this:** change the job to "the biggest drop and how many drops were empty". Which of the three changes most easily?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string> names = ["wolf", "ghoul"];
                List<string> loud = Shout(names);
                Console.WriteLine($"{string.Join(", ", loud)} / {string.Join(", ", names)}");

                List<string> Shout(List<string> words)
                {
                    List<string> result = [];
                    foreach (string word in words)
                    {
                        result.Add(word.ToUpper());
                    }

                    return result;
                }
                """,
                "What does this print, and is Shout pure?",
                ["WOLF, GHOUL / wolf, ghoul, and Shout is pure", "WOLF, GHOUL / WOLF, GHOUL, and Shout isn't pure", "wolf, ghoul / wolf, ghoul, and Shout is pure", "It doesn't compile: a pure function can't use Add"],
                0,
                "Shout adds to its own local list, made fresh on each call, and never changes the list it was handed. So names still holds the lower-case words, and Shout is pure: changes inside are fine."),
            new PredictQuestion(
                """
                int[] hits = [5, 8];
                var doubled = hits.Select(hit =>
                {
                    Console.WriteLine($"doubling {hit}");
                    return hit * 2;
                });

                Console.WriteLine(doubled.Sum());
                Console.WriteLine(doubled.Max());
                """,
                "How many lines does this print?",
                ["6", "4", "3", "2"],
                0,
                "Select is lazy, so the lambda runs when something walks the query. Sum walks it and prints two doubling lines, then 26. Max walks it again, printing both doubling lines again, then 16. A side effect inside Select runs once for every walk."),
            new PredictQuestion(
                """
                Purse purse = new Purse(10);
                Spend(purse, 4);
                Console.WriteLine(purse.Gold);

                Purse Spend(Purse now, int amount) => now with { Gold = now.Gold - amount };

                record Purse(int Gold);
                """,
                "What does this print?",
                ["10", "6", "4", "Error CS8852: Gold can't be set"],
                0,
                "Spend is pure: it gives back a new purse and leaves the old one alone. The shell called it but didn't store the answer, so purse still holds 10 gold. It needed purse = Spend(purse, 4);."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.10.8.e1",
                Tier = ExerciseTier.Core,
                Title = "A potion core and shell",
                Prompt = """
                    Write a program with a core and a shell. The core is a pure method `int Heal(int current, int amount, int max)` that gives back the health after a potion, never above max. The shell starts with `int health = 60;` and an array of potions, `[20, 35, 50]`, and for each one stores what Heal gives back (with a max of 120) and prints:

                    ```text
                    You drink a potion: 80 health.
                    You drink a potion: 115 health.
                    You drink a potion: 120 health.
                    ```
                    """,
                ExpectedOutput = "You drink a potion: 80 health.\nYou drink a potion: 115 health.\nYou drink a potion: 120 health.",
                MustContain = ["int Heal(int current, int amount, int max)", "foreach ("],
                MustNotContain = ["115", "80 health"],
                Hint = "The core is one line: int Heal(int current, int amount, int max) => Math.Min(max, current + amount);. The shell's loop does health = Heal(health, potion, 120); and then prints.",
                Solution = """
                    int health = 60;
                    int[] potions = [20, 35, 50];

                    foreach (int potion in potions)
                    {
                        health = Heal(health, potion, 120);
                        Console.WriteLine($"You drink a potion: {health} health.");
                    }

                    int Heal(int current, int amount, int max) => Math.Min(max, current + amount);
                    """,
            },
            new Exercise
            {
                Id = "3.10.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Untangle the shop",
                Prompt = """
                    This shop works, but its rule is tangled up with its printing and its gold. Move the rule into a pure method `Sale Buy(int purse, string wanted)`, with a record `record Sale(int GoldLeft, string Line);`. Buy works out the price, and gives back the gold left and the line to show, printing nothing. The loop becomes the shell: it calls Buy, prints the line and stores the gold. It should still print:

                    ```text
                    Bought the rope. 45 gold left.
                    Bought the lantern. 33 gold left.
                    The tent costs 40. You have 33.
                    ```
                    """,
                StarterCode = """
                    int gold = 50;
                    string[] buys = ["rope", "lantern", "tent"];

                    foreach (string item in buys)
                    {
                        int price = item == "rope" ? 5 : item == "lantern" ? 12 : 40;
                        if (price <= gold)
                        {
                            gold -= price;
                            Console.WriteLine($"Bought the {item}. {gold} gold left.");
                        }
                        else
                        {
                            Console.WriteLine($"The {item} costs {price}. You have {gold}.");
                        }
                    }
                    """,
                ExpectedOutput = "Bought the rope. 45 gold left.\nBought the lantern. 33 gold left.\nThe tent costs 40. You have 33.",
                MustContain = ["Sale Buy(int purse, string wanted)", "record Sale(int GoldLeft, string Line)"],
                MustNotContain = ["gold -=", "45 gold", "33 gold"],
                Hint = "Inside Buy, check price > purse first and give back new Sale(purse, ...) with the line about the cost. Otherwise give back new Sale(purse - price, ...). The loop is then three lines: Sale sale = Buy(gold, item);, print sale.Line, and gold = sale.GoldLeft;.",
                Solution = """
                    int gold = 50;
                    string[] buys = ["rope", "lantern", "tent"];

                    foreach (string item in buys)
                    {
                        Sale sale = Buy(gold, item);
                        Console.WriteLine(sale.Line);
                        gold = sale.GoldLeft;
                    }

                    Sale Buy(int purse, string wanted)
                    {
                        int price = wanted == "rope" ? 5 : wanted == "lantern" ? 12 : 40;
                        if (price > purse)
                        {
                            return new Sale(purse, $"The {wanted} costs {price}. You have {purse}.");
                        }

                        return new Sale(purse - price, $"Bought the {wanted}. {purse - price} gold left.");
                    }

                    record Sale(int GoldLeft, string Line);
                    """,
            },
            new Exercise
            {
                Id = "3.10.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Imperative inside, pure outside",
                Prompt = """
                    Write a pure method `List<int> HealthAfter(int start, int[] blows)` that gives back the hero's health after each blow. Inside, use a foreach loop, a local int that goes down with each blow, and a local list that each new value is added to.

                    With `int[] hits = [12, 20, 9];` and a start of 100, print its answer twice, then the hits, to show they haven't changed:

                    ```text
                    Health after each hit: 88, 68, 59
                    Called again: 88, 68, 59
                    Hits are still: 12, 20, 9
                    ```
                    """,
                ExpectedOutput = "Health after each hit: 88, 68, 59\nCalled again: 88, 68, 59\nHits are still: 12, 20, 9",
                MustContain = ["List<int> HealthAfter(int start, int[] blows)", "foreach ("],
                MustNotContain = ["88, 68", "68, 59"],
                Hint = "Copy the shape of RunningTotals in the second example: List<int> steps = []; int health = start;, then in the loop health -= blow; and steps.Add(health);. Print each answer with string.Join(\", \", ...).",
                Solution = """
                    int[] hits = [12, 20, 9];

                    Console.WriteLine($"Health after each hit: {string.Join(", ", HealthAfter(100, hits))}");
                    Console.WriteLine($"Called again: {string.Join(", ", HealthAfter(100, hits))}");
                    Console.WriteLine($"Hits are still: {string.Join(", ", hits)}");

                    List<int> HealthAfter(int start, int[] blows)
                    {
                        List<int> steps = [];
                        int health = start;
                        foreach (int blow in blows)
                        {
                            health -= blow;
                            steps.Add(health);
                        }

                        return steps;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.10.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Move the side effect out",
                Prompt = """
                    Hits is a rule, but it prints as well. Make it pure: rewrite it as a one-line method with =>, `bool Hits(int die, int needed) => die >= needed;`, and move the printing into the loop, which prints one line for each roll:

                    ```text
                    Rolled 3: miss.
                    Rolled 18: hit!
                    Rolled 11: hit!
                    ```
                    """,
                StarterCode = """
                    int[] rolls = [3, 18, 11];

                    foreach (int roll in rolls)
                    {
                        bool hit = Hits(roll, 10);
                        Console.WriteLine(hit ? "Hit!" : "Miss.");
                    }

                    bool Hits(int die, int needed)
                    {
                        Console.WriteLine($"Rolled {die}, needed {needed}.");
                        return die >= needed;
                    }
                    """,
                ExpectedOutput = "Rolled 3: miss.\nRolled 18: hit!\nRolled 11: hit!",
                MustContain = ["=> die >= needed;"],
                MustNotContain = ["Rolled 3", "Rolled 18"],
                Hint = "In the loop, work out the word first: string outcome = Hits(roll, 10) ? \"hit!\" : \"miss.\";. Then print $\"Rolled {roll}: {outcome}\".",
                Solution = """
                    int[] rolls = [3, 18, 11];

                    foreach (int roll in rolls)
                    {
                        string outcome = Hits(roll, 10) ? "hit!" : "miss.";
                        Console.WriteLine($"Rolled {roll}: {outcome}");
                    }

                    bool Hits(int die, int needed) => die >= needed;
                    """,
            },
            new Exercise
            {
                Id = "3.10.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the campfire",
                Prompt = """
                    Without looking back, write a program with a record `Camp(int Wood, int Warmth)` and a pure method `Camp Burn(Camp now)` that gives back the camp after one night, using with: if there are at least 2 wood, 2 are burnt and warmth goes up by 3; otherwise warmth goes down by 1.

                    The shell starts from `new Camp(5, 0)`, and a for loop runs 4 nights, storing what Burn gives back and printing:

                    ```text
                    Night 1: wood 3, warmth 3
                    Night 2: wood 1, warmth 6
                    Night 3: wood 1, warmth 5
                    Night 4: wood 1, warmth 4
                    ```
                    """,
                ExpectedOutput = "Night 1: wood 3, warmth 3\nNight 2: wood 1, warmth 6\nNight 3: wood 1, warmth 5\nNight 4: wood 1, warmth 4",
                MustContain = ["record Camp(int Wood, int Warmth)", "Camp Burn(Camp now)", " with {", "for ("],
                MustNotContain = ["warmth 6", "Night 1:"],
                Hint = "Burn can be one expression: now.Wood >= 2 ? now with { Wood = now.Wood - 2, Warmth = now.Warmth + 3 } : now with { Warmth = now.Warmth - 1 }. In the loop, camp = Burn(camp); comes before the print.",
                Solution = """
                    Camp camp = new Camp(5, 0);

                    for (int night = 1; night <= 4; night++)
                    {
                        camp = Burn(camp);
                        Console.WriteLine($"Night {night}: wood {camp.Wood}, warmth {camp.Warmth}");
                    }

                    Camp Burn(Camp now) => now.Wood >= 2
                        ? now with { Wood = now.Wood - 2, Warmth = now.Warmth + 3 }
                        : now with { Warmth = now.Warmth - 1 };

                    record Camp(int Wood, int Warmth);
                    """,
            },
            new Exercise
            {
                Id = "3.10.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The print hiding in Select",
                Prompt = """
                    This program prints each critical hit inside its Select lambda. Because Sum and Max each walk the query, every critical is printed twice. Make the lambda pure, `hit => hit * 2`, keep the results with ToList, and print each critical with a foreach loop before the total, so it prints:

                    ```text
                    Critical: 28
                    Critical: 18
                    Critical: 44
                    Total: 90
                    Biggest: 44
                    ```
                    """,
                StarterCode = """
                    int[] hits = [14, 9, 22];

                    var crits = hits.Select(hit =>
                    {
                        Console.WriteLine($"Critical: {hit * 2}");
                        return hit * 2;
                    });

                    Console.WriteLine($"Total: {crits.Sum()}");
                    Console.WriteLine($"Biggest: {crits.Max()}");
                    """,
                ExpectedOutput = "Critical: 28\nCritical: 18\nCritical: 44\nTotal: 90\nBiggest: 44",
                MustContain = [".ToList()", "foreach ("],
                MustNotContain = ["return hit * 2;", "Critical: 28"],
                Hint = "List<int> crits = hits.Select(hit => hit * 2).ToList(); runs the lambda once for each hit and keeps the answers. Then foreach over crits prints them, and Sum and Max read the list without running anything again.",
                Solution = """
                    int[] hits = [14, 9, 22];

                    List<int> crits = hits.Select(hit => hit * 2).ToList();
                    foreach (int crit in crits)
                    {
                        Console.WriteLine($"Critical: {crit}");
                    }

                    Console.WriteLine($"Total: {crits.Sum()}");
                    Console.WriteLine($"Biggest: {crits.Max()}");
                    """,
            },
            new Exercise
            {
                Id = "3.10.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A chain and a loop",
                Prompt = """
                    Write a program with each foe's health in an array, `int[] foes = [40, 0, 25, 0, 60];`. Work out how many foes are still standing and their total health, twice: first with a chain, keeping the foes above 0 with Where and ToList, then using the list's Count and Sum(); then with a foreach loop and two variables. Print:

                    ```text
                    Chain: 3 standing, 125 health
                    Loop: 3 standing, 125 health
                    ```

                    Then look at both and decide which you'd rather read next month.
                    """,
                ExpectedOutput = "Chain: 3 standing, 125 health\nLoop: 3 standing, 125 health",
                MustContain = [".Where(", ".Sum()", "foreach ("],
                MustNotContain = ["125", "3 standing"],
                Hint = "The chain: List<int> standing = foes.Where(health => health > 0).ToList();. The loop needs int count = 0; and int total = 0; before it, and inside an if that adds 1 to count and the health to total.",
                Solution = """
                    int[] foes = [40, 0, 25, 0, 60];

                    List<int> standing = foes.Where(health => health > 0).ToList();
                    Console.WriteLine($"Chain: {standing.Count} standing, {standing.Sum()} health");

                    int count = 0;
                    int total = 0;
                    foreach (int foeHealth in foes)
                    {
                        if (foeHealth > 0)
                        {
                            count++;
                            total += foeHealth;
                        }
                    }

                    Console.WriteLine($"Loop: {count} standing, {total} health");
                    """,
            },
            new Exercise
            {
                Id = "3.10.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The market, core and shell",
                Prompt = """
                    Write the potion stall at Ashford market as a functional core and an imperative shell.

                    The core:

                    - a record `Market(int Gold, int Potions)` and a record `Reply(Market After, string Line)`;
                    - `const int Price = 8;` and `const int Offer = 5;` at the top of the program;
                    - a pure method `Reply Handle(Market now, string order)`, which prints nothing. `buy` costs Price gold for one potion, or, if there isn't enough gold, changes nothing and says so. `sell` gives Offer gold for one potion, if there's a potion to sell. `look` changes nothing and describes the market. Anything else changes nothing: the trader shrugs.

                    The shell starts with 20 gold and no potions. It reads a command on each pass, with Trim and ToLower, until the command is `leave` or the input runs out. For leave it prints `You leave the market.` and stops; otherwise it calls Handle, prints the reply's line and stores the market it gives back.

                    If the player types buy, buy, sell, haggle, buy, buy, look and leave, it prints:

                    ```text
                    You buy a potion. 12 gold left.
                    You buy a potion. 4 gold left.
                    You sell a potion. 9 gold now.
                    The trader shrugs.
                    You buy a potion. 1 gold left.
                    You need 8 gold for a potion.
                    You have 1 gold and 2 potions.
                    You leave the market.
                    ```
                    """,
                Input = ["buy", "buy", "sell", "haggle", "buy", "buy", "look", "leave"],
                ExpectedOutput = "You buy a potion. 12 gold left.\nYou buy a potion. 4 gold left.\nYou sell a potion. 9 gold now.\nThe trader shrugs.\nYou buy a potion. 1 gold left.\nYou need 8 gold for a potion.\nYou have 1 gold and 2 potions.\nYou leave the market.",
                MustContain = ["record Market(int Gold, int Potions)", "record Reply(Market After, string Line)", "Reply Handle(Market now, string order)", " with {", "Console.ReadLine()"],
                MustNotContain = ["12 gold left", "4 gold left", "1 gold and 2"],
                Hint = "Treating a missing line as leave keeps the loop simple: string command = (Console.ReadLine() ?? \"leave\").Trim().ToLower();. In Handle, each command is an if that gives back a new Reply: for buy, check now.Gold < Price first, then make bought = now with { Gold = now.Gold - Price, Potions = now.Potions + 1 }.",
                Solution = """
                    const int Price = 8;
                    const int Offer = 5;

                    Market market = new Market(20, 0);

                    while (true)
                    {
                        string command = (Console.ReadLine() ?? "leave").Trim().ToLower();
                        if (command == "leave")
                        {
                            Console.WriteLine("You leave the market.");
                            break;
                        }

                        Reply reply = Handle(market, command);
                        Console.WriteLine(reply.Line);
                        market = reply.After;
                    }

                    Reply Handle(Market now, string order)
                    {
                        if (order == "buy")
                        {
                            if (now.Gold < Price)
                            {
                                return new Reply(now, $"You need {Price} gold for a potion.");
                            }

                            Market bought = now with { Gold = now.Gold - Price, Potions = now.Potions + 1 };
                            return new Reply(bought, $"You buy a potion. {bought.Gold} gold left.");
                        }

                        if (order == "sell" && now.Potions > 0)
                        {
                            Market sold = now with { Gold = now.Gold + Offer, Potions = now.Potions - 1 };
                            return new Reply(sold, $"You sell a potion. {sold.Gold} gold now.");
                        }

                        if (order == "look")
                        {
                            return new Reply(now, $"You have {now.Gold} gold and {now.Potions} potions.");
                        }

                        return new Reply(now, "The trader shrugs.");
                    }

                    record Market(int Gold, int Potions);
                    record Reply(Market After, string Line);
                    """,
            },
            new Exercise
            {
                Id = "3.10.8.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Replay the duel",
                Prompt = """
                    A pure core has a bonus: the same moves from the same start always give the same fight, so a fight can be replayed from its log. Write a program with a record `Duel(int Hero, int Foe)` and a pure method `Duel Turn(Duel now, string choice)`, a switch expression on choice using with:

                    - `strike`: the hero loses 8 and the foe loses 14;
                    - `guard`: the hero loses 3;
                    - `drink`: the hero gains 30, but never above 120;
                    - anything else: the duel is unchanged.

                    The shell keeps `Duel start = new Duel(120, 60);`, a Duel called duel that starts there, and a `List<string>` called log. While `Console.ReadLine() is string move`, it plays the move, adds it to the log and prints the state. When the input runs out, it replays the whole log from the start with `log.Aggregate(start, Turn)`, prints the replay, and prints whether the replay equals the duel, using == (records have value equality).

                    If the player types strike, guard, drink, strike and strike, it prints:

                    ```text
                    strike: hero 112, foe 46
                    guard: hero 109, foe 46
                    drink: hero 120, foe 46
                    strike: hero 112, foe 32
                    strike: hero 104, foe 18
                    Replayed 5 moves: hero 104, foe 18
                    Same fight: True
                    ```
                    """,
                Input = ["strike", "guard", "drink", "strike", "strike"],
                ExpectedOutput = "strike: hero 112, foe 46\nguard: hero 109, foe 46\ndrink: hero 120, foe 46\nstrike: hero 112, foe 32\nstrike: hero 104, foe 18\nReplayed 5 moves: hero 104, foe 18\nSame fight: True",
                MustContain = ["record Duel(int Hero, int Foe)", "Duel Turn(Duel now, string choice)", ".Aggregate(start, Turn)", " with {"],
                MustNotContain = ["hero 104", "foe 46"],
                Hint = "Aggregate's seed is the start, and Turn already has the shape it wants, (accumulator, item) => new accumulator, so the method group goes straight in. The last line can print the comparison itself: $\"Same fight: {replay == duel}\".",
                Solution = """
                    Duel start = new Duel(120, 60);
                    Duel duel = start;
                    List<string> log = [];

                    while (Console.ReadLine() is string move)
                    {
                        duel = Turn(duel, move);
                        log.Add(move);
                        Console.WriteLine($"{move}: hero {duel.Hero}, foe {duel.Foe}");
                    }

                    Duel replay = log.Aggregate(start, Turn);
                    Console.WriteLine($"Replayed {log.Count} moves: hero {replay.Hero}, foe {replay.Foe}");
                    Console.WriteLine($"Same fight: {replay == duel}");

                    Duel Turn(Duel now, string choice) => choice switch
                    {
                        "strike" => now with { Hero = now.Hero - 8, Foe = now.Foe - 14 },
                        "guard" => now with { Hero = now.Hero - 3 },
                        "drink" => now with { Hero = Math.Min(120, now.Hero + 30) },
                        _ => now,
                    };

                    record Duel(int Hero, int Foe);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.10.8.d1",
                Prompt = """
                    This program should print the sale prices and then the usual ones:

                    ```text
                    Sale: 5, 10, 15
                    Usual: 10, 20, 30
                    ```

                    It prints `Usual: 5, 10, 15` instead, because HalfPrice changes the list it was handed. Make HalfPrice build and give back a list of its own.
                    """,
                BrokenCode = """
                    List<int> prices = [10, 20, 30];

                    List<int> sale = HalfPrice(prices);
                    Console.WriteLine($"Sale: {string.Join(", ", sale)}");
                    Console.WriteLine($"Usual: {string.Join(", ", prices)}");

                    List<int> HalfPrice(List<int> full)
                    {
                        for (int i = 0; i < full.Count; i++)
                        {
                            full[i] = full[i] / 2;
                        }

                        return full;
                    }
                    """,
                ExpectedOutput = "Sale: 5, 10, 15\nUsual: 10, 20, 30",
                Hint = "Changes inside a function are fine only on things the function made itself. Make a new local list, add each halved price to it, and give that back.",
                Solution = """
                    List<int> prices = [10, 20, 30];

                    List<int> sale = HalfPrice(prices);
                    Console.WriteLine($"Sale: {string.Join(", ", sale)}");
                    Console.WriteLine($"Usual: {string.Join(", ", prices)}");

                    List<int> HalfPrice(List<int> full)
                    {
                        List<int> halved = [];
                        foreach (int price in full)
                        {
                            halved.Add(price / 2);
                        }

                        return halved;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.10.8.d2",
                Prompt = """
                    The hero buys two potions, so this should print:

                    ```text
                    buy: gold 12, potions 1
                    buy: gold 4, potions 2
                    ```

                    It prints `buy: gold 12, potions 1` twice. Buy is fine; the shell isn't. Fix the loop.
                    """,
                BrokenCode = """
                    Market market = new Market(20, 0);
                    string[] orders = ["buy", "buy"];

                    foreach (string order in orders)
                    {
                        Market after = Buy(market);
                        Console.WriteLine($"{order}: gold {after.Gold}, potions {after.Potions}");
                    }

                    Market Buy(Market now) => now with { Gold = now.Gold - 8, Potions = now.Potions + 1 };

                    record Market(int Gold, int Potions);
                    """,
                ExpectedOutput = "buy: gold 12, potions 1\nbuy: gold 4, potions 2",
                Hint = "Buy gives back a new market and leaves the old one alone. The shell's job is to store it, so the next order starts from it: market = Buy(market);.",
                Solution = """
                    Market market = new Market(20, 0);
                    string[] orders = ["buy", "buy"];

                    foreach (string order in orders)
                    {
                        market = Buy(market);
                        Console.WriteLine($"{order}: gold {market.Gold}, potions {market.Potions}");
                    }

                    Market Buy(Market now) => now with { Gold = now.Gold - 8, Potions = now.Potions + 1 };

                    record Market(int Gold, int Potions);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a functional core, imperative shell?",
                null,
                ["Pure functions and immutable data hold the rules in the middle, and a thin outer part does the input, output and other side effects", "A program with no side effects anywhere", "Imperative code in the middle, wrapped in pure functions", "A static class that holds every method of the game"],
                0,
                "The core decides, without printing or changing anything; the shell reads, calls the core, prints and stores the new state. A program with no side effects at all could never show the player anything."),
            new QuizQuestion(
                "Which of these jobs belongs in the shell rather than the core?",
                null,
                ["Reading the command the player types", "Working out how much a blow hurts after armour", "Deciding whether the hero can afford a potion", "Working out the XP a kill is worth"],
                0,
                "Reading input is a side effect by nature: each call can give a different line. The other three are rules, which are best written as pure functions."),
            new QuizQuestion(
                "Is Totals pure?",
                "List<int> Totals(int[] hits)\n{\n    List<int> sums = [];\n    int sum = 0;\n    foreach (int hit in hits)\n    {\n        sum += hit;\n        sums.Add(sum);\n    }\n\n    return sums;\n}",
                ["Yes: it changes only its own local variables, which nothing outside can see", "No: += and Add are side effects", "No: a pure function can't contain a loop", "Only if hits is a List instead of an array"],
                0,
                "Purity is about what's seen from outside. sum and sums are made fresh on every call, and hits is never changed, so the same hits always give the same totals and nothing outside changes."),
            new QuizQuestion(
                "Why is printing inside a Select lambda a trap?",
                null,
                ["The lambda runs when the query is walked, and again on every walk, so the prints come late or more than once", "Select can't call Console.WriteLine", "It makes Select give back null", "The prints always happen before the query is written"],
                0,
                "Select is lazy (lesson 3.8.9). Nothing runs until something walks the query, and each walk, such as a Sum and then a Max, runs the lambda again. Keep lambdas pure and print in the shell."),
            new QuizQuestion(
                "You could count the drops with gold using a foreach loop with two variables, or Aggregate with a tuple accumulator. Which should you choose?",
                null,
                ["Whichever the next reader will understand fastest, which is often the loop, or Where with Count and Sum", "Always Aggregate, because functional code is always better", "Always the loop, because LINQ can't count", "Neither: the job needs a class of its own"],
                0,
                "Both are correct C#. Functional style is a tool, not a rule: choose the clearest code for each piece, and a plain loop is often it."),
        ],
        RecapCards =
        [
            new RecapCard("3.10.8.c1", "What does imperative mean?", "Written as steps that change things one after another, such as a loop that adds to a running total. Most code before this unit was imperative."),
            new RecapCard("3.10.8.c2", "What is a functional core, imperative shell?", "Pure functions and immutable data hold the rules in the middle; a thin shell around them reads input, prints, saves and stores the new state."),
            new RecapCard("3.10.8.c3", "Is a function that fills a local list in a loop still pure?", "Yes, as long as it changes nothing outside itself: the list is its own, made fresh on every call."),
            new RecapCard("3.10.8.c4", "Which jobs belong in the imperative shell?", "Input and output, files, the clock and dice: jobs that are side effects by nature. The shell calls the core and does what it says."),
        ],
    };

    private static LessonContent ProjectTheDamagePipeline() => new()
    {
        LessonId = "3.10.9",
        Concept = """
            **What you'll build:** the heart of Emberfall's combat round: the code that turns an attack into damage, and the damage into lines of the log. The player types a move and a foe, such as `firebolt wolf`. The blow starts from the move's power and your Might, then runs through a pipeline of steps chosen for that move and that foe: a weakness doubles it, armour takes some of it away, and it always does at least 1. The log shows every stage, so the player can see why a blow landed as it did. Everything that decides is a pure function working on records that never change: higher-order functions make the steps, Then joins them into one function, options with Map and Bind turn what the player typed into an attack, and a with expression wounds the foe. Around it sits a thin shell, the only code that reads, prints or changes anything.

            **The tables.** Your Might is 6. There are four moves, each with a power and an element, and three foes, each with health, armour and a weakness:

            ```
            const int Might = 6;

            List<Move> moves =
            [
                new Move("slash", 10, "steel"),
                new Move("jab", 2, "steel"),
                new Move("firebolt", 8, "fire"),
                new Move("smite", 7, "radiant")
            ];

            List<Foe> foes =
            [
                new Foe("Wolf", 40, 2, "fire"),
                new Foe("Ghoul", 60, 5, "radiant"),
                new Foe("Revenant", 110, 9, "fire")
            ];

            record Move(string Name, int Power, string Element);
            record Foe(string Name, int Health, int Armour, string Weakness);
            ```

            **The rules of a blow:**

            1. It starts at the move's Power plus your Might. That's the base.
            2. When the move's Element is the foe's Weakness, the blow doubles.
            3. Steel meets armour: a steel move loses as much as the foe's Armour. Fire and radiant pass straight through.
            4. Last of all, whatever came before, a blow does at least 1 damage.
            5. A foe's health never drops below 0. At 0, it falls.

            **The commands:**

            - A move and a foe, such as `slash wolf`, attacks that foe with that move. Capitals don't matter.
            - `look` shows every foe's health.
            - `done` ends the fight.
            - An attack on a fallen foe says so. Anything else gets a line saying what to try.

            **A sample run.** The fight starts with a line of every foe's health. Then, if the player types `firebolt wolf`, `slash revenant`, `jab revenant`, `slash wolf`, `smite wolf`, `dance`, `Smite Ghoul`, `look` and `done`, it prints:

            ```text
            Wolf 40, Ghoul 60, Revenant 110.
            Command?
            You use firebolt on the Wolf.
              base 14
              weak to fire: 28
              at least 1: 28
            The Wolf takes 28 damage. 12 health left.
            Command?
            You use slash on the Revenant.
              base 16
              armour 9: 7
              at least 1: 7
            The Revenant takes 7 damage. 103 health left.
            Command?
            You use jab on the Revenant.
              base 8
              armour 9: -1
              at least 1: 1
            The Revenant takes 1 damage. 102 health left.
            Command?
            You use slash on the Wolf.
              base 16
              armour 2: 14
              at least 1: 14
            The Wolf takes 14 damage. It falls.
            Command?
            The Wolf is already down.
            Command?
            Nothing happens. Try a move and a foe, such as slash wolf.
            Command?
            You use smite on the Ghoul.
              base 13
              weak to radiant: 26
              at least 1: 26
            The Ghoul takes 26 damage. 34 health left.
            Command?
            Wolf 0, Ghoul 34, Revenant 102.
            Command?
            You lower your weapon.
            ```

            **The pieces:**

            - The records: Move and Foe; Step, a label for the log with a function from damage to damage; Attack, a move and its target; and Round, the wounded foe with the round's lines.
            - Roll, which gives back the line of every foe's health.
            - Times, Minus and AtLeast, higher-order functions that make the steps' functions, and StepsFor, which chooses the steps for a move and a foe.
            - Trace, which runs a blow through the steps and gives back a line for every stage, and Whole, which joins the steps into one function with Then.
            - Lesson 3.10.6's option records, and OptionExtensions with FirstOrNone, Map and Bind. ReadAttack turns a command into an `Option<Attack>`.
            - Resolve, which works out a whole round, its lines and the wounded foe, without changing anything.
            - The shell: the command loop.

            **The plan:**

            1. The tables.
            2. The steps.
            3. The trace.
            4. One function for the whole blow.
            5. Finding by name.
            6. Reading an attack.
            7. A round.
            8. The shell.

            Steps 1 to 7 test the program with a few lines after the line of every foe's health, which stays from step 1 on. Each step replaces the test lines before it, and the new ones call every method written so far, directly or through another, so none sits unused. Step 8 swaps the test lines for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Plan from the log backwards.** Start from the sample run, and ask what makes each line. Every indented line is a stage: a label and a number. So a step is a label with a function, the record Step. The stages differ from blow to blow, so something must choose them: StepsFor. And running a number through them, keeping every stage, is Trace. Working backwards from the output gives you the pieces, and the order to build them in.

            **Core first, shell last.** Everything that decides is pure: StepsFor, Trace, Whole, ReadAttack and Resolve each give back an answer worked out from their arguments, and change nothing. That's why steps 1 to 7 can test each one with fixed lines, with no typing, and get the same answer on every run. Only the shell reads, prints and changes things: it puts the wounded foe in the list, in place of the old one. When something goes wrong, the pure parts are easy to rule out: call one with the same arguments, and it does the same thing.

            **Two roads to one number.** Trace runs the pipeline a stage at a time, for the log. Whole joins the steps into one function, for when only the number matters, such as a trivial fight that resolves itself in one line. Step 4 checks that they agree. If they ever didn't, one of them would have a bug.

            **Test the edges.** A blow that armour takes below 0 (a jab on the revenant), a weakness, a fallen foe attacked again, a command of one word, names that aren't there, capitals, and a list with no steps at all.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller pipeline: the healer's draught",
                """
                const int Strength = 20;

                List<Stage> blessed = Recipe(true, false);
                foreach (string line in Log(Strength, blessed))
                {
                    Console.WriteLine(line);
                }

                Func<int, int> poisoned = Joined(Recipe(false, true));
                Console.WriteLine($"A poisoned draught heals {poisoned(Strength)}.");

                Func<int, int> Boost(int factor) => heal => heal * factor;

                Func<int, int> Less(int amount) => heal => heal - amount;

                Func<int, int> Cap(int most) => heal => Math.Min(most, heal);

                List<Stage> Recipe(bool isBlessed, bool isPoisoned)
                {
                    List<Stage> stages = [];
                    if (isBlessed)
                    {
                        stages.Add(new Stage("blessed", Boost(2)));
                    }

                    if (isPoisoned)
                    {
                        stages.Add(new Stage("poisoned", Less(15)));
                    }

                    stages.Add(new Stage("at most 30", Cap(30)));
                    return stages;
                }

                List<string> Log(int start, List<Stage> stages)
                {
                    List<string> lines = [$"  base {start}"];
                    int heal = start;
                    foreach (Stage stage in stages)
                    {
                        heal = stage.Apply(heal);
                        lines.Add($"  {stage.Label}: {heal}");
                    }

                    return lines;
                }

                Func<int, int> Joined(List<Stage> stages)
                {
                    Func<int, int> same = heal => heal;
                    return stages.Select(stage => stage.Apply).Aggregate(same, (all, next) => all.Then(next));
                }

                static class FuncExtensions
                {
                    public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                        value => second(first(value));
                }

                record Stage(string Label, Func<int, int> Apply);
                """,
                """
                This prints:

                ```text
                  base 20
                  blessed: 40
                  at most 30: 30
                A poisoned draught heals 5.
                ```

                The shape of steps 2, 3 and 4, for a healer's draught. Boost, Less and Cap are higher-order functions: each takes a number and gives back a function from heal to heal, with that number captured. Recipe chooses the stages for a draught: a blessed one doubles, a poisoned one loses 15, and every draught is capped at 30, last. It fills a list of its own and gives it back, so nothing outside it changes, and it's still pure.

                Log runs the pipeline a stage at a time and keeps a line for each, the way Trace will. Joined joins the stages into one function with Then, starting from `same`, which changes nothing, the way Whole will. The blessed draught's 40 is capped to 30. The poisoned one heals 20 − 15, which is 5, and the cap doesn't touch it.

                **Try this:** make a draught that's blessed and poisoned, `Recipe(true, true)`, and work out its stages before you run it.
                """),
            new WorkedExample(
                "A smaller lookup: the sigil smith",
                """
                List<Sigil> sigils = [new Sigil("ember", "fire"), new Sigil("frost", "ice")];
                List<Blade> blades = [new Blade("Dagger", 6), new Blade("Sword", 11)];

                string[] typed = ["ember sword", "frost axe", "ember", "storm dagger"];
                foreach (string request in typed)
                {
                    Console.WriteLine($"> {request}");
                    Console.WriteLine(Enchant(request, sigils, blades).ValueOr("The sigils stay dark."));
                }

                Option<string> Enchant(string order, List<Sigil> known, List<Blade> rack) => order.Split(' ') switch
                {
                    [var sigilName, var bladeName] => known.FirstOrNone(sigil => sigil.Name == sigilName)
                        .Bind(sigil => rack.FirstOrNone(blade => blade.Name.ToLower() == bladeName)
                            .Map(blade => $"The {blade.Name} glows with {sigil.Element}: {blade.Power * 2} damage.")),
                    _ => new None<string>(),
                };

                static class OptionExtensions
                {
                    public static T ValueOr<T>(this Option<T> option, T fallback) => option switch
                    {
                        Some<T>(var value) => value,
                        _ => fallback,
                    };

                    public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                    {
                        foreach (T item in items)
                        {
                            if (test(item))
                            {
                                return new Some<T>(item);
                            }
                        }

                        return new None<T>();
                    }

                    public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                    {
                        Some<T>(var value) => new Some<TResult>(change(value)),
                        _ => new None<TResult>(),
                    };

                    public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                    {
                        Some<T>(var value) => next(value),
                        _ => new None<TResult>(),
                    };
                }

                abstract record Option<T>;
                sealed record Some<T>(T Value) : Option<T>;
                sealed record None<T> : Option<T>;

                record Sigil(string Name, string Element);
                record Blade(string Name, int Power);
                """,
                """
                This prints:

                ```text
                > ember sword
                The Sword glows with fire: 22 damage.
                > frost axe
                The sigils stay dark.
                > ember
                The sigils stay dark.
                > storm dagger
                The sigils stay dark.
                ```

                The shape of steps 5 and 6, for a smith who carves sigils into blades. Enchant switches on the words of the order. The list pattern `[var sigilName, var bladeName]` (lesson 2.17.6) matches exactly two words, and anything else, such as `ember` alone, falls to `_` and a None.

                Inside, the chain reads top to bottom. FirstOrNone finds the sigil, or gives a None. Bind hands the sigil to the next lookup, which gives back an option of its own, so Bind is right: Map would make an option inside an option. The blade's lookup sits inside Bind's lambda, so the sigil is still there when Map makes the line. A None anywhere skips the rest, and ValueOr, at the very end, turns a None into the line for a failed order. `frost axe` has a sigil but no axe; `storm dagger` has a dagger but no storm sigil.

                **Try this:** add `"frost dagger"` to the orders, and work out its line before you run it.
                """),
            new WorkedExample(
                "A smaller shell: the training dummy",
                """
                Dummy dummy = new Dummy(30);
                string[] script = ["hit 12", "look", "hit 25", "dance"];

                foreach (string typed in script)
                {
                    Console.WriteLine($"> {typed}");
                    if (typed == "look")
                    {
                        Console.WriteLine($"The dummy has {dummy.Straw} straw.");
                    }
                    else if (typed.Split(' ') is ["hit", var number] && int.TryParse(number, out int force))
                    {
                        Swing swing = Strike(dummy, force);
                        Console.WriteLine(swing.Line);
                        dummy = swing.After;
                    }
                    else
                    {
                        Console.WriteLine("Try hit N or look.");
                    }
                }

                Swing Strike(Dummy target, int blow)
                {
                    Dummy after = target with { Straw = Math.Max(0, target.Straw - blow) };
                    string line = after.Straw == 0 ? $"You hit for {blow}. The dummy falls apart." : $"You hit for {blow}. {after.Straw} straw left.";
                    return new Swing(after, line);
                }

                record Dummy(int Straw);
                record Swing(Dummy After, string Line);
                """,
                """
                This prints:

                ```text
                > hit 12
                You hit for 12. 18 straw left.
                > look
                The dummy has 18 straw.
                > hit 25
                You hit for 25. The dummy falls apart.
                > dance
                Try hit N or look.
                ```

                The shape of steps 7 and 8, for a straw dummy in the training yard. Strike is the core: it takes a dummy and a blow, and gives back a Swing, a record holding the dummy after the blow and the line to print. It makes the new dummy with with, and never touches the one it was handed.

                The loop is the shell. It reads each command from the script, as step 8 will read the player's, and only the shell changes anything: `dummy = swing.After;` moves on to the new dummy, so the next look sees 18 straw. A list pattern checks the command's shape, and int.TryParse checks its number, so `dance` falls through to the last line.

                **Try this:** take out `dummy = swing.After;`. Every hit now starts again from 30 straw, and look always says 30: the core still works, but nothing keeps what it gives back.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Func<int, int> weakness = damage => damage * 2;
                Func<int, int> armour = damage => damage - 9;
                Func<int, int> atLeastOne = damage => Math.Max(1, damage);

                Func<int, int> whole = weakness.Then(armour).Then(atLeastOne);
                Console.WriteLine(whole(8));

                static class FuncExtensions
                {
                    public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                        value => second(first(value));
                }
                """,
                "What does this print?",
                ["7", "-2", "16", "-1"],
                0,
                "Then runs the functions in the order they're written: 8 × 2 is 16, 16 − 9 is 7, and at least 1 leaves 7 alone. -2 is the steps backwards (8, then 8 − 9, then doubled), 16 stops after the first step, and -1 forgets the doubling and the at least 1 step."),
            new PredictQuestion(
                """
                List<Foe> foes = [new Foe("Wolf", 40), new Foe("Ghoul", 60)];

                Option<int> health = foes.FirstOrNone(foe => foe.Name == "wolf").Map(foe => foe.Health);
                string text = health switch
                {
                    Some<int>(var left) => $"{left} health",
                    _ => "no such foe",
                };
                Console.WriteLine(text);

                static class OptionExtensions
                {
                    public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                    {
                        foreach (T item in items)
                        {
                            if (test(item))
                            {
                                return new Some<T>(item);
                            }
                        }

                        return new None<T>();
                    }

                    public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                    {
                        Some<T>(var value) => new Some<TResult>(change(value)),
                        _ => new None<TResult>(),
                    };
                }

                abstract record Option<T>;
                sealed record Some<T>(T Value) : Option<T>;
                sealed record None<T> : Option<T>;

                record Foe(string Name, int Health);
                """,
                "What does this print?",
                ["no such foe", "40 health", "0 health", "It doesn't compile: Map can't take a Foe"],
                0,
                "\"wolf\" isn't \"Wolf\": == compares exactly, capitals and all, so FirstOrNone finds nothing and gives a None. Map leaves a None as it is, so the switch takes the _ arm. That's why ReadAttack compares foe.Name.ToLower()."),
            new PredictQuestion(
                """
                List<Foe> foes = [new Foe("Wolf", 40)];
                Foe hurt = foes[0] with { Health = foes[0].Health - 28 };
                Console.WriteLine($"{foes[0].Health} {hurt.Health}");

                foes[foes.IndexOf(foes[0])] = hurt;
                Console.WriteLine(foes[0].Health);

                record Foe(string Name, int Health);
                """,
                "What does this print?",
                ["40 12, then 12", "12 12, then 12", "40 12, then 40", "It doesn't compile: Health can't be changed"],
                0,
                "with makes a new Foe and leaves the old one as it was, so the list still says 40 until the line that puts hurt in its place. IndexOf finds the old wolf, and the item at that index becomes the new one. That's the shell's job in step 8."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.10.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the tables",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The damage pipeline` and has:

                    - `const int Might = 6;`, your hero's Might;
                    - two records, `Move(string Name, int Power, string Element)` and `Foe(string Name, int Health, int Armour, string Weakness)`;
                    - `moves` and `foes`, two lists holding these rows, in this order:

                    ```
                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];
                    ```

                    - a method `string Roll(List<Foe> standing)` that gives back every foe's name and health, joined with commas, with a full stop at the end.

                    Print `Roll(foes)` first. It's the first line of every fight, so it stays in every step from now on. After it, test the tables with this line:

                    ```
                    Console.WriteLine($"{moves.Count} moves. A slash starts at {moves[0].Power + Might}, a firebolt at {moves[2].Power + Might}.");
                    ```

                    It should print:

                    ```text
                    Wolf 40, Ghoul 60, Revenant 110.
                    4 moves. A slash starts at 16, a firebolt at 14.
                    ```
                    """,
                ExpectedOutput = "Wolf 40, Ghoul 60, Revenant 110.\n4 moves. A slash starts at 16, a firebolt at 14.",
                MustContain = ["// The damage pipeline", "const int Might = 6;", "record Move(string Name, int Power, string Element)", "record Foe(string Name, int Health, int Armour, string Weakness)", "string Roll(List<Foe> standing)", "Console.WriteLine(Roll(foes));"],
                MustNotContain = ["Wolf 40", "Revenant 110", "starts at 16"],
                Hint = "Roll can Select each foe into its text, foe => $\"{foe.Name} {foe.Health}\", keep that in a variable, and give back $\"{string.Join(\", \", parts)}.\". Two steps, so no $ string sits inside another's braces.",
                Solution = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    Console.WriteLine($"{moves.Count} moves. A slash starts at {moves[0].Power + Might}, a firebolt at {moves[2].Power + Might}.");

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    """,
            },
            new Exercise
            {
                Id = "3.10.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the steps",
                Prompt = """
                    A blow passes through steps. Each step is a label for the log and a function that takes the damage so far and gives back the new damage. Add a record `Step(string Label, Func<int, int> Apply)` after Foe.

                    Then, after Roll, write three higher-order functions that make those functions. Each gives back a lambda that captures its parameter:

                    - `Func<int, int> Times(int factor)` multiplies the damage by factor;
                    - `Func<int, int> Minus(int amount)` takes amount off it;
                    - `Func<int, int> AtLeast(int least)` gives back the damage, or least if the damage is smaller, with Math.Max.

                    Then write `List<Step> StepsFor(Move move, Foe foe)`, which chooses a blow's steps, in this order:

                    1. `weak to ELEMENT`, such as `weak to fire`, with Times(2), only when the move's Element is the foe's Weakness;
                    2. `armour N`, such as `armour 9`, with Minus of the foe's Armour, only when the move's Element is `steel`;
                    3. always, and last, `at least 1`, with AtLeast(1).

                    It fills a list of its own and gives it back, so it's still pure. Replace the test line with these:

                    ```
                    Console.WriteLine(string.Join(", ", StepsFor(moves[2], foes[0]).Select(step => step.Label)));
                    Console.WriteLine(string.Join(", ", StepsFor(moves[0], foes[2]).Select(step => step.Label)));
                    Console.WriteLine(string.Join(", ", StepsFor(moves[3], foes[2]).Select(step => step.Label)));
                    Step armourStep = StepsFor(moves[0], foes[2])[0];
                    Console.WriteLine($"A slash starts at {moves[0].Power + Might}. After {armourStep.Label}, it's {armourStep.Apply(moves[0].Power + Might)}.");
                    ```

                    It should print:

                    ```text
                    Wolf 40, Ghoul 60, Revenant 110.
                    weak to fire, at least 1
                    armour 9, at least 1
                    at least 1
                    A slash starts at 16. After armour 9, it's 7.
                    ```
                    """,
                StarterCode = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    Console.WriteLine($"{moves.Count} moves. A slash starts at {moves[0].Power + Might}, a firebolt at {moves[2].Power + Might}.");

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    """,
                ExpectedOutput = "Wolf 40, Ghoul 60, Revenant 110.\nweak to fire, at least 1\narmour 9, at least 1\nat least 1\nA slash starts at 16. After armour 9, it's 7.",
                MustContain = ["record Step(string Label, Func<int, int> Apply)", "Func<int, int> Times(int factor)", "Func<int, int> Minus(int amount)", "Func<int, int> AtLeast(int least)", "Math.Max(", "List<Step> StepsFor(Move move, Foe foe)"],
                MustNotContain = ["weak to fire, at least 1", "armour 9, at least 1", "it's 7"],
                Hint = "Each maker is one line, such as Func<int, int> Times(int factor) => damage => damage * factor;. In StepsFor, start with List<Step> steps = [];, Add a new Step for each check that passes, with $\"weak to {move.Element}\" and $\"armour {foe.Armour}\" as the labels, and Add at least 1 after the ifs.",
                Solution = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    Console.WriteLine(string.Join(", ", StepsFor(moves[2], foes[0]).Select(step => step.Label)));
                    Console.WriteLine(string.Join(", ", StepsFor(moves[0], foes[2]).Select(step => step.Label)));
                    Console.WriteLine(string.Join(", ", StepsFor(moves[3], foes[2]).Select(step => step.Label)));
                    Step armourStep = StepsFor(moves[0], foes[2])[0];
                    Console.WriteLine($"A slash starts at {moves[0].Power + Might}. After {armourStep.Label}, it's {armourStep.Apply(moves[0].Power + Might)}.");

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    """,
            },
            new Exercise
            {
                Id = "3.10.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the trace",
                Prompt = """
                    Now the pipeline itself. Add `List<string> Trace(int start, List<Step> steps)` after StepsFor. It runs a blow through the steps, one stage at a time, and gives back a line for each stage, two spaces in:

                    - first `  base N`, with the start;
                    - then, for each step, its label and the damage after it, such as `  armour 9: -1`. Keep the damage in a local variable, walk the steps with `foreach (Step step in steps)`, and each time round give the damage the step's answer, `step.Apply(damage)`.

                    Replace the test lines with these:

                    ```
                    Console.WriteLine("jab on the Revenant:");
                    foreach (string line in Trace(moves[1].Power + Might, StepsFor(moves[1], foes[2])))
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine("firebolt on the Revenant:");
                    foreach (string line in Trace(moves[2].Power + Might, StepsFor(moves[2], foes[2])))
                    {
                        Console.WriteLine(line);
                    }
                    ```

                    It should print:

                    ```text
                    Wolf 40, Ghoul 60, Revenant 110.
                    jab on the Revenant:
                      base 8
                      armour 9: -1
                      at least 1: 1
                    firebolt on the Revenant:
                      base 14
                      weak to fire: 28
                      at least 1: 28
                    ```
                    """,
                StarterCode = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    Console.WriteLine(string.Join(", ", StepsFor(moves[2], foes[0]).Select(step => step.Label)));
                    Console.WriteLine(string.Join(", ", StepsFor(moves[0], foes[2]).Select(step => step.Label)));
                    Console.WriteLine(string.Join(", ", StepsFor(moves[3], foes[2]).Select(step => step.Label)));
                    Step armourStep = StepsFor(moves[0], foes[2])[0];
                    Console.WriteLine($"A slash starts at {moves[0].Power + Might}. After {armourStep.Label}, it's {armourStep.Apply(moves[0].Power + Might)}.");

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    """,
                ExpectedOutput = "Wolf 40, Ghoul 60, Revenant 110.\njab on the Revenant:\n  base 8\n  armour 9: -1\n  at least 1: 1\nfirebolt on the Revenant:\n  base 14\n  weak to fire: 28\n  at least 1: 28",
                MustContain = ["List<string> Trace(int start, List<Step> steps)", "foreach (Step step in steps)", "step.Apply("],
                MustNotContain = ["base 8", "armour 9: -1", "weak to fire: 28"],
                Hint = "Start with List<string> lines = [$\"  base {start}\"]; and int damage = start;. In the loop, damage = step.Apply(damage); then lines.Add($\"  {step.Label}: {damage}\");. The local list and variable change, but nothing outside Trace does, so it's still pure.",
                Solution = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    Console.WriteLine("jab on the Revenant:");
                    foreach (string line in Trace(moves[1].Power + Might, StepsFor(moves[1], foes[2])))
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine("firebolt on the Revenant:");
                    foreach (string line in Trace(moves[2].Power + Might, StepsFor(moves[2], foes[2])))
                    {
                        Console.WriteLine(line);
                    }

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    """,
            },
            new Exercise
            {
                Id = "3.10.9.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: one function for the blow",
                Prompt = """
                    The log needs every stage, but sometimes only the last number matters, as when a trivial fight resolves itself in one line. So join a blow's steps into one function. Add the static class FuncExtensions, with lesson 3.10.4's Then, after the methods and before the records. Then add `Func<int, int> Whole(List<Step> steps)` after Trace: Select each step's Apply, and join them with Aggregate and Then, starting from a seed that changes nothing, `damage => damage`, so a blow with no steps still works.

                    Replace the test lines with these, which check that Whole agrees with the end of the trace:

                    ```
                    int slashStart = moves[0].Power + Might;
                    List<Step> slashGhoul = StepsFor(moves[0], foes[1]);
                    foreach (string line in Trace(slashStart, slashGhoul))
                    {
                        Console.WriteLine(line);
                    }

                    Func<int, int> joined = Whole(slashGhoul);
                    Func<int, int> noSteps = Whole([]);
                    Console.WriteLine($"Joined: {joined(slashStart)}. With no steps: {noSteps(slashStart)}.");
                    ```

                    It should print:

                    ```text
                    Wolf 40, Ghoul 60, Revenant 110.
                      base 16
                      armour 5: 11
                      at least 1: 11
                    Joined: 11. With no steps: 16.
                    ```
                    """,
                StarterCode = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    Console.WriteLine("jab on the Revenant:");
                    foreach (string line in Trace(moves[1].Power + Might, StepsFor(moves[1], foes[2])))
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine("firebolt on the Revenant:");
                    foreach (string line in Trace(moves[2].Power + Might, StepsFor(moves[2], foes[2])))
                    {
                        Console.WriteLine(line);
                    }

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    """,
                ExpectedOutput = "Wolf 40, Ghoul 60, Revenant 110.\n  base 16\n  armour 5: 11\n  at least 1: 11\nJoined: 11. With no steps: 16.",
                MustContain = ["static class FuncExtensions", "public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second)", "Func<int, int> Whole(List<Step> steps)", ".Aggregate(", ".Then("],
                MustNotContain = ["Joined: 11", "With no steps: 16", "armour 5: 11"],
                Hint = "Then gives back value => second(first(value)). In Whole, keep the seed in a variable, Func<int, int> unchanged = damage => damage;, then return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));.",
                Solution = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    int slashStart = moves[0].Power + Might;
                    List<Step> slashGhoul = StepsFor(moves[0], foes[1]);
                    foreach (string line in Trace(slashStart, slashGhoul))
                    {
                        Console.WriteLine(line);
                    }

                    Func<int, int> joined = Whole(slashGhoul);
                    Func<int, int> noSteps = Whole([]);
                    Console.WriteLine($"Joined: {joined(slashStart)}. With no steps: {noSteps(slashStart)}.");

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    Func<int, int> Whole(List<Step> steps)
                    {
                        Func<int, int> unchanged = damage => damage;
                        return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    """,
            },
            new Exercise
            {
                Id = "3.10.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: finding by name",
                Prompt = """
                    Players type names, and names can be wrong. Add lesson 3.10.6's option type: the records `Option<T>`, `Some<T>` and `None<T>`, before Move, and a static class OptionExtensions, after FuncExtensions, with FirstOrNone.

                    Replace the test lines with these. For each pair of words, they find a move and a foe, and trace the blow only when both are found:

                    ```
                    string[] typed = ["smite ghoul", "kick wolf", "jab dragon"];
                    foreach (string pair in typed)
                    {
                        string[] words = pair.Split(' ');
                        Option<Move> chosenMove = moves.FirstOrNone(move => move.Name == words[0]);
                        Option<Foe> chosenFoe = foes.FirstOrNone(foe => foe.Name.ToLower() == words[1]);
                        if (chosenMove is Some<Move>(var used) && chosenFoe is Some<Foe>(var target))
                        {
                            int begin = used.Power + Might;
                            List<Step> plan = StepsFor(used, target);
                            Func<int, int> joined = Whole(plan);
                            Console.WriteLine($"You use {used.Name} on the {target.Name}.");
                            foreach (string line in Trace(begin, plan))
                            {
                                Console.WriteLine(line);
                            }

                            Console.WriteLine($"  joined: {joined(begin)}");
                        }
                        else
                        {
                            Console.WriteLine($"{pair}: no such move or foe");
                        }
                    }
                    ```

                    It should print:

                    ```text
                    Wolf 40, Ghoul 60, Revenant 110.
                    You use smite on the Ghoul.
                      base 13
                      weak to radiant: 26
                      at least 1: 26
                      joined: 26
                    kick wolf: no such move or foe
                    jab dragon: no such move or foe
                    ```
                    """,
                StarterCode = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    int slashStart = moves[0].Power + Might;
                    List<Step> slashGhoul = StepsFor(moves[0], foes[1]);
                    foreach (string line in Trace(slashStart, slashGhoul))
                    {
                        Console.WriteLine(line);
                    }

                    Func<int, int> joined = Whole(slashGhoul);
                    Func<int, int> noSteps = Whole([]);
                    Console.WriteLine($"Joined: {joined(slashStart)}. With no steps: {noSteps(slashStart)}.");

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    Func<int, int> Whole(List<Step> steps)
                    {
                        Func<int, int> unchanged = damage => damage;
                        return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    """,
                ExpectedOutput = "Wolf 40, Ghoul 60, Revenant 110.\nYou use smite on the Ghoul.\n  base 13\n  weak to radiant: 26\n  at least 1: 26\n  joined: 26\nkick wolf: no such move or foe\njab dragon: no such move or foe",
                MustContain = ["abstract record Option<T>;", "sealed record Some<T>(T Value) : Option<T>;", "sealed record None<T> : Option<T>;", "static class OptionExtensions", "public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)"],
                MustNotContain = ["joined: 26", "kick wolf: no such", "jab dragon: no such"],
                Hint = "FirstOrNone walks the items with foreach and returns new Some<T>(item) for the first that passes the test; after the loop, it returns new None<T>(). The three records are one line each: the abstract one, then the two cases that derive from it.",
                Solution = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    string[] typed = ["smite ghoul", "kick wolf", "jab dragon"];
                    foreach (string pair in typed)
                    {
                        string[] words = pair.Split(' ');
                        Option<Move> chosenMove = moves.FirstOrNone(move => move.Name == words[0]);
                        Option<Foe> chosenFoe = foes.FirstOrNone(foe => foe.Name.ToLower() == words[1]);
                        if (chosenMove is Some<Move>(var used) && chosenFoe is Some<Foe>(var target))
                        {
                            int begin = used.Power + Might;
                            List<Step> plan = StepsFor(used, target);
                            Func<int, int> joined = Whole(plan);
                            Console.WriteLine($"You use {used.Name} on the {target.Name}.");
                            foreach (string line in Trace(begin, plan))
                            {
                                Console.WriteLine(line);
                            }

                            Console.WriteLine($"  joined: {joined(begin)}");
                        }
                        else
                        {
                            Console.WriteLine($"{pair}: no such move or foe");
                        }
                    }

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    Func<int, int> Whole(List<Step> steps)
                    {
                        Func<int, int> unchanged = damage => damage;
                        return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    """,
            },
            new Exercise
            {
                Id = "3.10.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: reading an attack",
                Prompt = """
                    Step 5's test needed two options, two checks and two names for one attack. Map and Bind make that one chain. Add lesson 3.10.7's Map and Bind to OptionExtensions, after FirstOrNone, and a record `Attack(Move Used, Foe Target)` after Step.

                    Then add `Option<Attack> ReadAttack(string command, List<Move> known, List<Foe> present)` after Whole. Write it as a switch expression on `command.Split(' ')`:

                    - the list pattern `[var moveName, var foeName]`: find the move by name with FirstOrNone; Bind it to a FirstOrNone that finds the foe whose name, in lower case, is foeName; and Map that foe to a new Attack;
                    - anything else: a `None<Attack>`.

                    Replace the test lines with these:

                    ```
                    string[] typed = ["firebolt revenant", "kick wolf", "slash"];
                    foreach (string pair in typed)
                    {
                        if (ReadAttack(pair, moves, foes) is Some<Attack>(var planned))
                        {
                            int begin = planned.Used.Power + Might;
                            List<Step> plan = StepsFor(planned.Used, planned.Target);
                            Func<int, int> joined = Whole(plan);
                            Console.WriteLine($"You use {planned.Used.Name} on the {planned.Target.Name}.");
                            foreach (string line in Trace(begin, plan))
                            {
                                Console.WriteLine(line);
                            }

                            Console.WriteLine($"  joined: {joined(begin)}");
                        }
                        else
                        {
                            Console.WriteLine($"{pair}: no such attack");
                        }
                    }
                    ```

                    It should print:

                    ```text
                    Wolf 40, Ghoul 60, Revenant 110.
                    You use firebolt on the Revenant.
                      base 14
                      weak to fire: 28
                      at least 1: 28
                      joined: 28
                    kick wolf: no such attack
                    slash: no such attack
                    ```
                    """,
                StarterCode = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    string[] typed = ["smite ghoul", "kick wolf", "jab dragon"];
                    foreach (string pair in typed)
                    {
                        string[] words = pair.Split(' ');
                        Option<Move> chosenMove = moves.FirstOrNone(move => move.Name == words[0]);
                        Option<Foe> chosenFoe = foes.FirstOrNone(foe => foe.Name.ToLower() == words[1]);
                        if (chosenMove is Some<Move>(var used) && chosenFoe is Some<Foe>(var target))
                        {
                            int begin = used.Power + Might;
                            List<Step> plan = StepsFor(used, target);
                            Func<int, int> joined = Whole(plan);
                            Console.WriteLine($"You use {used.Name} on the {target.Name}.");
                            foreach (string line in Trace(begin, plan))
                            {
                                Console.WriteLine(line);
                            }

                            Console.WriteLine($"  joined: {joined(begin)}");
                        }
                        else
                        {
                            Console.WriteLine($"{pair}: no such move or foe");
                        }
                    }

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    Func<int, int> Whole(List<Step> steps)
                    {
                        Func<int, int> unchanged = damage => damage;
                        return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    """,
                ExpectedOutput = "Wolf 40, Ghoul 60, Revenant 110.\nYou use firebolt on the Revenant.\n  base 14\n  weak to fire: 28\n  at least 1: 28\n  joined: 28\nkick wolf: no such attack\nslash: no such attack",
                MustContain = ["public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change)", "public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next)", "record Attack(Move Used, Foe Target)", "Option<Attack> ReadAttack(string command, List<Move> known, List<Foe> present)", "[var moveName, var foeName]", ".Bind(", ".Map("],
                MustNotContain = ["joined: 28", "kick wolf: no such", "slash: no such"],
                Hint = "The foe's lookup goes inside Bind's lambda, so the move is still there when Map makes the attack: .Bind(move => present.FirstOrNone(foe => foe.Name.ToLower() == foeName).Map(foe => new Attack(move, foe))). A command of one word doesn't fit the list pattern, so it falls to _.",
                Solution = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    string[] typed = ["firebolt revenant", "kick wolf", "slash"];
                    foreach (string pair in typed)
                    {
                        if (ReadAttack(pair, moves, foes) is Some<Attack>(var planned))
                        {
                            int begin = planned.Used.Power + Might;
                            List<Step> plan = StepsFor(planned.Used, planned.Target);
                            Func<int, int> joined = Whole(plan);
                            Console.WriteLine($"You use {planned.Used.Name} on the {planned.Target.Name}.");
                            foreach (string line in Trace(begin, plan))
                            {
                                Console.WriteLine(line);
                            }

                            Console.WriteLine($"  joined: {joined(begin)}");
                        }
                        else
                        {
                            Console.WriteLine($"{pair}: no such attack");
                        }
                    }

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    Func<int, int> Whole(List<Step> steps)
                    {
                        Func<int, int> unchanged = damage => damage;
                        return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));
                    }

                    Option<Attack> ReadAttack(string command, List<Move> known, List<Foe> present) => command.Split(' ') switch
                    {
                        [var moveName, var foeName] => known.FirstOrNone(move => move.Name == moveName)
                            .Bind(move => present.FirstOrNone(foe => foe.Name.ToLower() == foeName)
                                .Map(foe => new Attack(move, foe))),
                        _ => new None<Attack>(),
                    };

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    record Attack(Move Used, Foe Target);
                    """,
            },
            new Exercise
            {
                Id = "3.10.9.e7",
                Tier = ExerciseTier.Challenge,
                Title = "Step 7: a round",
                Prompt = """
                    Now a whole round, as a pure function. Add a record `Round(Foe Hurt, List<string> Lines)` after Attack, and `Round Resolve(Attack attack)` after ReadAttack. It:

                    1. works out `start`, the move's Power plus Might, and `steps`, the steps for the move and its target, in variables with those names;
                    2. gets the damage from Whole, through a variable;
                    3. makes `hurt`: the target with its Health lowered by the damage, but never below 0, using with and Math.Max;
                    4. makes the lines: `You use MOVE on the FOE.`, then every line of the trace, with a spread, then `The FOE takes N damage.` followed by `It falls.` when hurt's Health is 0, or `N health left.` otherwise;
                    5. gives back a new Round with hurt and the lines.

                    Replace the test lines with these. The last line shows that Resolve changed nothing: the list still holds the wolf with 40 health.

                    ```
                    string[] typed = ["slash wolf", "firebolt wolf"];
                    foreach (string pair in typed)
                    {
                        if (ReadAttack(pair, moves, foes) is Some<Attack>(var planned))
                        {
                            Round result = Resolve(planned);
                            foreach (string line in result.Lines)
                            {
                                Console.WriteLine(line);
                            }

                            Console.WriteLine($"Before: {planned.Target.Health}. After: {result.Hurt.Health}.");
                        }
                    }

                    Round finish = Resolve(new Attack(moves[2], foes[0] with { Health = 20 }));
                    Console.WriteLine(finish.Lines[^1]);
                    Console.WriteLine(Roll(foes));
                    ```

                    It should print:

                    ```text
                    Wolf 40, Ghoul 60, Revenant 110.
                    You use slash on the Wolf.
                      base 16
                      armour 2: 14
                      at least 1: 14
                    The Wolf takes 14 damage. 26 health left.
                    Before: 40. After: 26.
                    You use firebolt on the Wolf.
                      base 14
                      weak to fire: 28
                      at least 1: 28
                    The Wolf takes 28 damage. 12 health left.
                    Before: 40. After: 12.
                    The Wolf takes 28 damage. It falls.
                    Wolf 40, Ghoul 60, Revenant 110.
                    ```
                    """,
                StarterCode = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    string[] typed = ["firebolt revenant", "kick wolf", "slash"];
                    foreach (string pair in typed)
                    {
                        if (ReadAttack(pair, moves, foes) is Some<Attack>(var planned))
                        {
                            int begin = planned.Used.Power + Might;
                            List<Step> plan = StepsFor(planned.Used, planned.Target);
                            Func<int, int> joined = Whole(plan);
                            Console.WriteLine($"You use {planned.Used.Name} on the {planned.Target.Name}.");
                            foreach (string line in Trace(begin, plan))
                            {
                                Console.WriteLine(line);
                            }

                            Console.WriteLine($"  joined: {joined(begin)}");
                        }
                        else
                        {
                            Console.WriteLine($"{pair}: no such attack");
                        }
                    }

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    Func<int, int> Whole(List<Step> steps)
                    {
                        Func<int, int> unchanged = damage => damage;
                        return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));
                    }

                    Option<Attack> ReadAttack(string command, List<Move> known, List<Foe> present) => command.Split(' ') switch
                    {
                        [var moveName, var foeName] => known.FirstOrNone(move => move.Name == moveName)
                            .Bind(move => present.FirstOrNone(foe => foe.Name.ToLower() == foeName)
                                .Map(foe => new Attack(move, foe))),
                        _ => new None<Attack>(),
                    };

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    record Attack(Move Used, Foe Target);
                    """,
                ExpectedOutput = "Wolf 40, Ghoul 60, Revenant 110.\nYou use slash on the Wolf.\n  base 16\n  armour 2: 14\n  at least 1: 14\nThe Wolf takes 14 damage. 26 health left.\nBefore: 40. After: 26.\nYou use firebolt on the Wolf.\n  base 14\n  weak to fire: 28\n  at least 1: 28\nThe Wolf takes 28 damage. 12 health left.\nBefore: 40. After: 12.\nThe Wolf takes 28 damage. It falls.\nWolf 40, Ghoul 60, Revenant 110.",
                MustContain = ["record Round(Foe Hurt, List<string> Lines)", "Round Resolve(Attack attack)", "with { Health = Math.Max(", ".. Trace(", "Whole(steps)"],
                MustNotContain = ["takes 14 damage", "After: 26", "26 health left"],
                Hint = "Foe hurt = attack.Target with { Health = Math.Max(0, attack.Target.Health - damage) };. Choose the ending first with ?:, then build the lines with a collection expression: the first line, .. Trace(start, steps), and the last line.",
                Solution = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    string[] typed = ["slash wolf", "firebolt wolf"];
                    foreach (string pair in typed)
                    {
                        if (ReadAttack(pair, moves, foes) is Some<Attack>(var planned))
                        {
                            Round result = Resolve(planned);
                            foreach (string line in result.Lines)
                            {
                                Console.WriteLine(line);
                            }

                            Console.WriteLine($"Before: {planned.Target.Health}. After: {result.Hurt.Health}.");
                        }
                    }

                    Round finish = Resolve(new Attack(moves[2], foes[0] with { Health = 20 }));
                    Console.WriteLine(finish.Lines[^1]);
                    Console.WriteLine(Roll(foes));

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    Func<int, int> Whole(List<Step> steps)
                    {
                        Func<int, int> unchanged = damage => damage;
                        return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));
                    }

                    Option<Attack> ReadAttack(string command, List<Move> known, List<Foe> present) => command.Split(' ') switch
                    {
                        [var moveName, var foeName] => known.FirstOrNone(move => move.Name == moveName)
                            .Bind(move => present.FirstOrNone(foe => foe.Name.ToLower() == foeName)
                                .Map(foe => new Attack(move, foe))),
                        _ => new None<Attack>(),
                    };

                    Round Resolve(Attack attack)
                    {
                        int start = attack.Used.Power + Might;
                        List<Step> steps = StepsFor(attack.Used, attack.Target);
                        Func<int, int> whole = Whole(steps);
                        int damage = whole(start);
                        Foe hurt = attack.Target with { Health = Math.Max(0, attack.Target.Health - damage) };
                        string after = hurt.Health == 0 ? "It falls." : $"{hurt.Health} health left.";
                        List<string> lines =
                        [
                            $"You use {attack.Used.Name} on the {attack.Target.Name}.",
                            .. Trace(start, steps),
                            $"The {attack.Target.Name} takes {damage} damage. {after}"
                        ];
                        return new Round(hurt, lines);
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    record Attack(Move Used, Foe Target);
                    record Round(Foe Hurt, List<string> Lines);
                    """,
            },
            new Exercise
            {
                Id = "3.10.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the shell",
                Prompt = """
                    Replace the test lines with the shell, straight after the line of every foe's health. In a `while (true)` loop, print `Command?` and read a line, trimmed and in lower case, `done` if there's none.

                    - `done` prints `You lower your weapon.` and leaves the loop.
                    - `look` prints the line of every foe's health again.
                    - Anything else goes to ReadAttack. When it gives back an attack (match it with `is Some<Attack>(var attack)`), a target with 0 health gets `The FOE is already down.`; any other target gets Resolve's lines, and then the wounded foe goes into foes in place of the old one, at the index foes.IndexOf gives for the target.
                    - When ReadAttack gives back none: `Nothing happens. Try a move and a foe, such as slash wolf.`

                    With the player typing `firebolt wolf`, `slash revenant`, `jab revenant`, `slash wolf`, `smite wolf`, `dance`, `Smite Ghoul`, `look` and `done`, it prints:

                    ```text
                    Wolf 40, Ghoul 60, Revenant 110.
                    Command?
                    You use firebolt on the Wolf.
                      base 14
                      weak to fire: 28
                      at least 1: 28
                    The Wolf takes 28 damage. 12 health left.
                    Command?
                    You use slash on the Revenant.
                      base 16
                      armour 9: 7
                      at least 1: 7
                    The Revenant takes 7 damage. 103 health left.
                    Command?
                    You use jab on the Revenant.
                      base 8
                      armour 9: -1
                      at least 1: 1
                    The Revenant takes 1 damage. 102 health left.
                    Command?
                    You use slash on the Wolf.
                      base 16
                      armour 2: 14
                      at least 1: 14
                    The Wolf takes 14 damage. It falls.
                    Command?
                    The Wolf is already down.
                    Command?
                    Nothing happens. Try a move and a foe, such as slash wolf.
                    Command?
                    You use smite on the Ghoul.
                      base 13
                      weak to radiant: 26
                      at least 1: 26
                    The Ghoul takes 26 damage. 34 health left.
                    Command?
                    Wolf 0, Ghoul 34, Revenant 102.
                    Command?
                    You lower your weapon.
                    ```
                    """,
                StarterCode = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));

                    string[] typed = ["slash wolf", "firebolt wolf"];
                    foreach (string pair in typed)
                    {
                        if (ReadAttack(pair, moves, foes) is Some<Attack>(var planned))
                        {
                            Round result = Resolve(planned);
                            foreach (string line in result.Lines)
                            {
                                Console.WriteLine(line);
                            }

                            Console.WriteLine($"Before: {planned.Target.Health}. After: {result.Hurt.Health}.");
                        }
                    }

                    Round finish = Resolve(new Attack(moves[2], foes[0] with { Health = 20 }));
                    Console.WriteLine(finish.Lines[^1]);
                    Console.WriteLine(Roll(foes));

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    Func<int, int> Whole(List<Step> steps)
                    {
                        Func<int, int> unchanged = damage => damage;
                        return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));
                    }

                    Option<Attack> ReadAttack(string command, List<Move> known, List<Foe> present) => command.Split(' ') switch
                    {
                        [var moveName, var foeName] => known.FirstOrNone(move => move.Name == moveName)
                            .Bind(move => present.FirstOrNone(foe => foe.Name.ToLower() == foeName)
                                .Map(foe => new Attack(move, foe))),
                        _ => new None<Attack>(),
                    };

                    Round Resolve(Attack attack)
                    {
                        int start = attack.Used.Power + Might;
                        List<Step> steps = StepsFor(attack.Used, attack.Target);
                        Func<int, int> whole = Whole(steps);
                        int damage = whole(start);
                        Foe hurt = attack.Target with { Health = Math.Max(0, attack.Target.Health - damage) };
                        string after = hurt.Health == 0 ? "It falls." : $"{hurt.Health} health left.";
                        List<string> lines =
                        [
                            $"You use {attack.Used.Name} on the {attack.Target.Name}.",
                            .. Trace(start, steps),
                            $"The {attack.Target.Name} takes {damage} damage. {after}"
                        ];
                        return new Round(hurt, lines);
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    record Attack(Move Used, Foe Target);
                    record Round(Foe Hurt, List<string> Lines);
                    """,
                ExpectedOutput = "Wolf 40, Ghoul 60, Revenant 110.\nCommand?\nYou use firebolt on the Wolf.\n  base 14\n  weak to fire: 28\n  at least 1: 28\nThe Wolf takes 28 damage. 12 health left.\nCommand?\nYou use slash on the Revenant.\n  base 16\n  armour 9: 7\n  at least 1: 7\nThe Revenant takes 7 damage. 103 health left.\nCommand?\nYou use jab on the Revenant.\n  base 8\n  armour 9: -1\n  at least 1: 1\nThe Revenant takes 1 damage. 102 health left.\nCommand?\nYou use slash on the Wolf.\n  base 16\n  armour 2: 14\n  at least 1: 14\nThe Wolf takes 14 damage. It falls.\nCommand?\nThe Wolf is already down.\nCommand?\nNothing happens. Try a move and a foe, such as slash wolf.\nCommand?\nYou use smite on the Ghoul.\n  base 13\n  weak to radiant: 26\n  at least 1: 26\nThe Ghoul takes 26 damage. 34 health left.\nCommand?\nWolf 0, Ghoul 34, Revenant 102.\nCommand?\nYou lower your weapon.",
                Input = ["firebolt wolf", "slash revenant", "jab revenant", "slash wolf", "smite wolf", "dance", "Smite Ghoul", "look", "done"],
                MustContain = ["while (true)", "Console.ReadLine()", "is Some<Attack>(", "foes.IndexOf("],
                MustNotContain = ["string[] typed", "Ghoul 34", "102 health"],
                Hint = "It's the shape of every command loop so far: (Console.ReadLine() ?? \"done\").Trim().ToLower(), and break on done. else if (ReadAttack(command, moves, foes) is Some<Attack>(var attack)) gives you the attack, and foes[foes.IndexOf(attack.Target)] = round.Hurt; keeps the wounded foe.",
                Solution = """
                    // The damage pipeline

                    const int Might = 6;

                    List<Move> moves =
                    [
                        new Move("slash", 10, "steel"),
                        new Move("jab", 2, "steel"),
                        new Move("firebolt", 8, "fire"),
                        new Move("smite", 7, "radiant")
                    ];

                    List<Foe> foes =
                    [
                        new Foe("Wolf", 40, 2, "fire"),
                        new Foe("Ghoul", 60, 5, "radiant"),
                        new Foe("Revenant", 110, 9, "fire")
                    ];

                    Console.WriteLine(Roll(foes));
                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = (Console.ReadLine() ?? "done").Trim().ToLower();
                        if (command == "done")
                        {
                            Console.WriteLine("You lower your weapon.");
                            break;
                        }

                        if (command == "look")
                        {
                            Console.WriteLine(Roll(foes));
                        }
                        else if (ReadAttack(command, moves, foes) is Some<Attack>(var attack))
                        {
                            if (attack.Target.Health == 0)
                            {
                                Console.WriteLine($"The {attack.Target.Name} is already down.");
                            }
                            else
                            {
                                Round round = Resolve(attack);
                                foreach (string line in round.Lines)
                                {
                                    Console.WriteLine(line);
                                }

                                foes[foes.IndexOf(attack.Target)] = round.Hurt;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Nothing happens. Try a move and a foe, such as slash wolf.");
                        }
                    }

                    string Roll(List<Foe> standing)
                    {
                        IEnumerable<string> parts = standing.Select(foe => $"{foe.Name} {foe.Health}");
                        return $"{string.Join(", ", parts)}.";
                    }

                    Func<int, int> Times(int factor) => damage => damage * factor;

                    Func<int, int> Minus(int amount) => damage => damage - amount;

                    Func<int, int> AtLeast(int least) => damage => Math.Max(least, damage);

                    List<Step> StepsFor(Move move, Foe foe)
                    {
                        List<Step> steps = [];
                        if (move.Element == foe.Weakness)
                        {
                            steps.Add(new Step($"weak to {move.Element}", Times(2)));
                        }

                        if (move.Element == "steel")
                        {
                            steps.Add(new Step($"armour {foe.Armour}", Minus(foe.Armour)));
                        }

                        steps.Add(new Step("at least 1", AtLeast(1)));
                        return steps;
                    }

                    List<string> Trace(int start, List<Step> steps)
                    {
                        List<string> lines = [$"  base {start}"];
                        int damage = start;
                        foreach (Step step in steps)
                        {
                            damage = step.Apply(damage);
                            lines.Add($"  {step.Label}: {damage}");
                        }

                        return lines;
                    }

                    Func<int, int> Whole(List<Step> steps)
                    {
                        Func<int, int> unchanged = damage => damage;
                        return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));
                    }

                    Option<Attack> ReadAttack(string command, List<Move> known, List<Foe> present) => command.Split(' ') switch
                    {
                        [var moveName, var foeName] => known.FirstOrNone(move => move.Name == moveName)
                            .Bind(move => present.FirstOrNone(foe => foe.Name.ToLower() == foeName)
                                .Map(foe => new Attack(move, foe))),
                        _ => new None<Attack>(),
                    };

                    Round Resolve(Attack attack)
                    {
                        int start = attack.Used.Power + Might;
                        List<Step> steps = StepsFor(attack.Used, attack.Target);
                        Func<int, int> whole = Whole(steps);
                        int damage = whole(start);
                        Foe hurt = attack.Target with { Health = Math.Max(0, attack.Target.Health - damage) };
                        string after = hurt.Health == 0 ? "It falls." : $"{hurt.Health} health left.";
                        List<string> lines =
                        [
                            $"You use {attack.Used.Name} on the {attack.Target.Name}.",
                            .. Trace(start, steps),
                            $"The {attack.Target.Name} takes {damage} damage. {after}"
                        ];
                        return new Round(hurt, lines);
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    static class OptionExtensions
                    {
                        public static Option<T> FirstOrNone<T>(this IEnumerable<T> items, Func<T, bool> test)
                        {
                            foreach (T item in items)
                            {
                                if (test(item))
                                {
                                    return new Some<T>(item);
                                }
                            }

                            return new None<T>();
                        }

                        public static Option<TResult> Map<T, TResult>(this Option<T> option, Func<T, TResult> change) => option switch
                        {
                            Some<T>(var value) => new Some<TResult>(change(value)),
                            _ => new None<TResult>(),
                        };

                        public static Option<TResult> Bind<T, TResult>(this Option<T> option, Func<T, Option<TResult>> next) => option switch
                        {
                            Some<T>(var value) => next(value),
                            _ => new None<TResult>(),
                        };
                    }

                    abstract record Option<T>;
                    sealed record Some<T>(T Value) : Option<T>;
                    sealed record None<T> : Option<T>;

                    record Move(string Name, int Power, string Element);
                    record Foe(string Name, int Health, int Armour, string Weakness);
                    record Step(string Label, Func<int, int> Apply);
                    record Attack(Move Used, Foe Target);
                    record Round(Foe Hurt, List<string> Lines);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.10.9.d1",
                Prompt = """
                    This program should print:

                    ```text
                    7
                    16
                    ```

                    It prints `7`, then stops with an InvalidOperationException, Sequence contains no elements. Make Whole work for a list with no steps too.
                    """,
                BrokenCode = """
                    List<Step> armourOnly = [new Step("armour 9", damage => damage - 9)];
                    List<Step> noSteps = [];

                    Func<int, int> withArmour = Whole(armourOnly);
                    Console.WriteLine(withArmour(16));
                    Func<int, int> plain = Whole(noSteps);
                    Console.WriteLine(plain(16));

                    Func<int, int> Whole(List<Step> steps)
                    {
                        return steps.Select(step => step.Apply).Aggregate((all, next) => all.Then(next));
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    record Step(string Label, Func<int, int> Apply);
                    """,
                ExpectedOutput = "7\n16",
                Hint = "Without a seed, Aggregate starts from the first item, and a list with no steps has none. Give it a seed that changes nothing, damage => damage, kept in a Func<int, int> variable.",
                Solution = """
                    List<Step> armourOnly = [new Step("armour 9", damage => damage - 9)];
                    List<Step> noSteps = [];

                    Func<int, int> withArmour = Whole(armourOnly);
                    Console.WriteLine(withArmour(16));
                    Func<int, int> plain = Whole(noSteps);
                    Console.WriteLine(plain(16));

                    Func<int, int> Whole(List<Step> steps)
                    {
                        Func<int, int> unchanged = damage => damage;
                        return steps.Select(step => step.Apply).Aggregate(unchanged, (all, next) => all.Then(next));
                    }

                    static class FuncExtensions
                    {
                        public static Func<T1, T3> Then<T1, T2, T3>(this Func<T1, T2> first, Func<T2, T3> second) =>
                            value => second(first(value));
                    }

                    record Step(string Label, Func<int, int> Apply);
                    """,
            },
            new DebugDrill
            {
                Id = "3.10.9.d2",
                Prompt = """
                    Two blows land on the wolf, one after the other. This program should print:

                    ```text
                    The Wolf takes 14 damage. 26 health left.
                    The Wolf takes 28 damage. 0 health left.
                    Wolf: 0 health.
                    ```

                    It prints `12 health left` for the second blow and `Wolf: 40 health.` at the end, as if the first blow never landed. Fix the loop, and keep Wound pure.
                    """,
                BrokenCode = """
                    List<Foe> foes = [new Foe("Wolf", 40)];
                    int[] blows = [14, 28];

                    foreach (int blow in blows)
                    {
                        Foe hurt = Wound(foes[0], blow);
                        Console.WriteLine($"The {hurt.Name} takes {blow} damage. {hurt.Health} health left.");
                    }

                    Console.WriteLine($"{foes[0].Name}: {foes[0].Health} health.");

                    Foe Wound(Foe foe, int damage) => foe with { Health = Math.Max(0, foe.Health - damage) };

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "The Wolf takes 14 damage. 26 health left.\nThe Wolf takes 28 damage. 0 health left.\nWolf: 0 health.",
                Hint = "Wound gives back a new foe and leaves the old one as it was, so the list still holds the wolf with 40 health. Keeping the new one is the shell's job: put hurt into the list in place of the old wolf.",
                Solution = """
                    List<Foe> foes = [new Foe("Wolf", 40)];
                    int[] blows = [14, 28];

                    foreach (int blow in blows)
                    {
                        Foe hurt = Wound(foes[0], blow);
                        Console.WriteLine($"The {hurt.Name} takes {blow} damage. {hurt.Health} health left.");
                        foes[0] = hurt;
                    }

                    Console.WriteLine($"{foes[0].Name}: {foes[0].Health} health.");

                    Foe Wound(Foe foe, int damage) => foe with { Health = Math.Max(0, foe.Health - damage) };

                    record Foe(string Name, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "StepsFor adds steps to a list. Why is it still a pure function?",
                null,
                ["The list is its own, made inside it, so nothing outside changes, and the same move and foe always give the same steps", "Lists can never be changed", "Add doesn't count as a change", "It isn't pure: anything that calls Add has a side effect"],
                0,
                "Purity is about what can be seen from outside. StepsFor makes a new list each time it's called, fills it and gives it back. It changes nothing it was handed and nothing around it."),
            new QuizQuestion(
                "Why does Whole give Aggregate a seed that changes nothing, damage => damage?",
                null,
                ["So a list with no steps gives a function that changes nothing, instead of stopping with an InvalidOperationException", "So the steps run in reverse order", "Because Then only works on a seed", "So the damage is doubled once more at the start"],
                0,
                "Without a seed, Aggregate starts from the first item, and an empty list has none. With the identity function as the seed, every step is joined on after it, and no steps at all leaves a function that gives back what it's handed."),
            new QuizQuestion(
                "In ReadAttack, why is the foe found with Bind, but the Attack made with Map?",
                "known.FirstOrNone(move => move.Name == moveName)\n    .Bind(move => present.FirstOrNone(foe => foe.Name.ToLower() == foeName)\n        .Map(foe => new Attack(move, foe)))",
                ["FirstOrNone gives back an option itself, so Bind keeps it from being an option inside an option; new Attack gives back a plain value, so Map wraps it", "Bind is for lists and Map is for single values", "Map can only come last in a chain", "They're the same, so either would work in both places"],
                0,
                "Bind is for a function that gives back an option, and Map for one that gives back a plain value. Map with FirstOrNone would make an Option<Option<Foe>>."),
            new QuizQuestion(
                "What happens to the foes list when Resolve wounds the wolf?",
                null,
                ["Nothing: with makes a new Foe, which Resolve hands back in the Round, and the shell puts it in the list", "The wolf in the list loses health straight away", "The wolf is taken out of the list", "Resolve adds a second wolf to the list"],
                0,
                "Resolve is pure, so it changes nothing. It gives back the wounded foe, and the shell decides to keep it, with foes[foes.IndexOf(attack.Target)] = round.Hurt."),
            new QuizQuestion(
                "Why does the at least 1 step always come last?",
                null,
                ["So that whatever came before, even armour thicker than the blow, the blow still does at least 1 damage", "Steps must be sorted by their labels", "Because AtLeast only works on the base damage", "So that the weakness doubles the 1 as well"],
                0,
                "A jab on the revenant is 8 − 9, which is -1. Checked last, at least 1 turns that into 1. Checked first, it would see 8, change nothing, and armour would then take the blow below 0."),
        ],
        RecapCards =
        [
            new RecapCard("3.10.9.c1", "How did StepsFor choose a blow's steps?", "Weak to ELEMENT doubled it when the move's element was the foe's weakness, armour N took the foe's armour off steel moves, and at least 1 always came last."),
            new RecapCard("3.10.9.c2", "How did Whole join the steps into one function?", "It took each step's Apply with Select and joined them with Aggregate and Then, starting from damage => damage, so no steps means no change."),
            new RecapCard("3.10.9.c3", "How did ReadAttack turn slash wolf into an attack?", "A list pattern took the two names; FirstOrNone found the move, Bind found the foe, and Map made the Attack. Any other shape, or a name that wasn't there, gave a None."),
            new RecapCard("3.10.9.c4", "Which part of the damage pipeline has side effects?", "Only the shell: it reads commands, prints lines and puts the wounded foe in the list. Every method it calls is pure."),
        ],
    };
}
