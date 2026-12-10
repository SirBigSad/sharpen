namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 4.2, Error handling design: deciding what to do about each kind of problem, now that unit 4.1 has taught how
/// exceptions work. Failing fast on bad values; .NET's argument checks for preconditions; objects that refuse bad values
/// in their constructors and setters; UnreachableException for code that can only run if there's a bug; choosing between
/// exceptions, the Try pattern and results; a Result type that chains its checks; one top-level handler for the whole
/// program; and messages for the player with details for the programmer, never swallowing an exception. It ends with the
/// blacksmith's order desk, which uses all of them. It's for someone who has finished Parts 1 to 3 and unit 4.1. The
/// argument helpers' own messages aren't printed by checked programs (they're longer than they look, and say the value
/// on a second line): programs print ParamName and ActualValue instead. No program prints a stack trace or ends with an
/// uncaught exception: crash reports are shown in the text, never run.
/// </summary>
internal static class Unit_4_2
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        FailFast(),
        CheckingArguments(),
        ObjectsThatRefuseBadValues(),
        CodeThatShouldNeverRun(),
        ExceptionsOrResults(),
        AResultTypeThatChains(),
        OneHandlerForTheWholeProgram(),
        MessagesForThePlayerDetailsForYou(),
        ProjectTheBlacksmithsOrderDesk(),
    ];

    private static LessonContent FailFast() => new()
    {
        LessonId = "4.2.1",
        Concept = """
            Unit 4.1 showed how exceptions work: throwing one, catching one, and reading its report. This unit is about design: when to throw, when to answer with a result instead, where to catch, and what to tell the player. It starts with the rule behind all the rest.

            To **fail fast** is to stop at the first sign that something is wrong, with an exception that says what, instead of carrying on with bad data.

            **Why you'd want it.** A wrong value that's quietly accepted doesn't stay where it started. Say a hit of 6 meets armour of 14, and a careless subtraction makes the damage -8. A TakeDamage method that doesn't check works out 18 − (−8), and the wolf goes up to 26 health. Nothing crashes. The player just sees a wolf that heals when you hit it, and you go hunting through the combat code for the cause. A method that checks stops on the spot, and its report names the value and the method it reached.

            Think of a cook who sniffs the milk before it goes into the batter. Sour milk found at the start costs one jug. Found when the cake comes out of the oven, it costs the whole cake, and you still have to work out which thing went off.

            **The smallest program:**

            ```
            Wolf wolf = new Wolf(30);
            wolf.TakeDamage(12);

            try
            {
                wolf.TakeDamage(-8);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Bug found: {ex.Message}");
            }

            Console.WriteLine($"The wolf has {wolf.Health} health.");

            class Wolf(int health)
            {
                public int Health { get; private set; } = health;

                public void TakeDamage(int damage)
                {
                    if (damage < 0)
                    {
                        throw new ArgumentOutOfRangeException("damage", $"Damage can't be negative: {damage}.");
                    }

                    Health = Math.Max(0, Health - damage);
                    Console.WriteLine($"The wolf takes {damage} damage. Health {Health}.");
                }
            }
            ```

            ```text
            The wolf takes 12 damage. Health 18.
            Bug found: Damage can't be negative: -8. (Parameter 'damage')
            The wolf has 18 health.
            ```

            **Piece by piece:**

            - The check is the first thing TakeDamage does, before anything changes, so the wolf keeps its 18 health.
            - Negative damage can only come from a bug in the code that called TakeDamage. The method doesn't guess what was meant: it throws.
            - The message says what was wrong, with the value, so the report holds everything you need to start looking.
            - The catch block is only here so you can see the message. Lesson 4.2.7 shows where a whole program catches bugs like this.

            **Quiet fixes hide bugs.** Each of these keeps the program running and the bug hidden:

            - Clamping a value that can only come from a bug. `damage = Math.Max(0, damage);` turns -8 into 0, and the caller's mistake is never found.
            - Making up an answer, such as giving back 0 or -1.
            - Skipping the bad value with an if, or a continue in a loop, and saying nothing.
            - Catching the exception and carrying on as if nothing happened.

            **Bug or normal play?** Fail fast is for values that can only come from a mistake in the code or in the game's own data, such as its item table. A hit bigger than the wolf's health is normal play, so clamping health at 0 is right. Armour bigger than a hit is normal play too, so the code that takes armour off should make the damage at least 0. And what the player types is always normal play: a typo gets a message, never a crash. Lesson 4.2.5 sorts out how to answer those.

            **The rules:**

            1. Check values at the start of a method, before anything changes.
            2. If a value can only come from a bug, throw straight away.
            3. Say what was wrong, with the value.
            4. Never patch a bug's value into a safe-looking one and carry on.
            5. Keep clamping and messages for what happens in normal play.

            **Common mistakes:**

            - Checking after the change. By the time the exception is thrown, the wolf has already healed.
            - A message with no value in it, such as `Bad damage.`. Which value? How bad?
            - Failing fast on what the player types, so a typo ends the game.
            - Clamping in the wrong place. Making damage at least 0 inside TakeDamage hides the caller's bug; making it at least 0 where the armour is taken off is the real fix.
            """,
        UnderTheHood = """
            **Why sooner is cheaper.** A stack trace (lesson 4.1.10) starts where the exception was thrown. Thrown where the bad value arrives, it names the method that got it and, just below, the one that sent it. Thrown much later, after the value has travelled through other code, it names wherever the damage finally showed, which may have nothing to do with the cause.

            **.NET fails fast too.** A List<T> asked for index 7 when it holds 3 items checks the index and throws an ArgumentOutOfRangeException on the spot, instead of handing back whatever happens to be in memory nearby. int.Parse does the same with text it can't read. Every exception you met in unit 4.1 was .NET failing fast.

            **A different FailFast.** .NET has a method called Environment.FailFast, which ends the whole process at once, without running any catch or finally blocks. Your program runs inside Sharpen, so it would close Sharpen too. Never call it here. In this course, failing fast means throwing an exception.

            **The same in Unity.** From Part 5, Emberfall's rules live in plain C# classes, and checks like these work there exactly as they do here.
            """,
        Examples =
        [
            new WorkedExample(
                "The wolf that wouldn't heal",
                """
                Wolf wolf = new Wolf(30);
                wolf.TakeDamage(12);

                try
                {
                    wolf.TakeDamage(-8);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Bug found: {ex.Message}");
                }

                Console.WriteLine($"The wolf has {wolf.Health} health.");

                class Wolf(int health)
                {
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int damage)
                    {
                        if (damage < 0)
                        {
                            throw new ArgumentOutOfRangeException("damage", $"Damage can't be negative: {damage}.");
                        }

                        Health = Math.Max(0, Health - damage);
                        Console.WriteLine($"The wolf takes {damage} damage. Health {Health}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The wolf takes 12 damage. Health 18.
                Bug found: Damage can't be negative: -8. (Parameter 'damage')
                The wolf has 18 health.
                ```

                The program from the Concept. The first hit is fine: 30 − 12 leaves 18. The second hands TakeDamage -8, and the check at the top throws before Health is touched, so the last line still says 18.

                ArgumentOutOfRangeException fits, because the argument is outside what the method allows. Its constructor takes the parameter's name first and the message second, and its Message puts the name in brackets at the end (lesson 4.1.6).

                **Try this:** delete the if and its throw, and run it again. The second line becomes `The wolf takes -8 damage. Health 26.`: no crash, and a wolf that heals when you hit it. That's the bug failing fast saves you from.
                """),
            new WorkedExample(
                "Finding the real cause",
                """
                Wolf wolf = new Wolf(30);
                int[] hits = [10, 6];
                const int Armour = 8;

                foreach (int hit in hits)
                {
                    try
                    {
                        wolf.TakeDamage(hit - Armour);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.Message}");
                    }
                }

                class Wolf(int health)
                {
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int damage)
                    {
                        if (damage < 0)
                        {
                            throw new ArgumentOutOfRangeException("damage", $"Damage can't be negative: {damage}.");
                        }

                        Health = Math.Max(0, Health - damage);
                        Console.WriteLine($"The wolf takes {damage} damage. Health {Health}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The wolf takes 2 damage. Health 28.
                Bug found: Damage can't be negative: -2. (Parameter 'damage')
                ```

                The wolf's armour turns 8 of every hit. A hit of 10 does 2 damage. A hit of 6 against armour of 8 works out as -2, and TakeDamage refuses it.

                TakeDamage is right to refuse, and it isn't where the bug is. The bug is in the line that takes the armour off: armour bigger than a hit is normal play, and should do no damage at all, not negative damage. The exception stopped at the method the bad value reached, one step from the cause.

                **Try this:** fix the cause. Change the call to `wolf.TakeDamage(Math.Max(0, hit - Armour));`. Now the second hit prints `The wolf takes 0 damage. Health 28.`, and TakeDamage's check stays, ready for the next bug.
                """),
            new WorkedExample(
                "Bad data, found at the start",
                """
                string[] rows = ["Iron sword,40", "Oak shield,-35", "Healing draught,8"];

                try
                {
                    Dictionary<string, int> prices = LoadPrices(rows);
                    Console.WriteLine($"Loaded {prices.Count} prices.");
                }
                catch (ItemDataException ex)
                {
                    Console.WriteLine($"The item table has a mistake: {ex.Message}");
                }

                Dictionary<string, int> LoadPrices(string[] lines)
                {
                    Dictionary<string, int> prices = new();
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split(',');
                        int price = int.Parse(parts[1]);
                        if (price < 0)
                        {
                            throw new ItemDataException($"'{parts[0]}' has a negative price: {price}.");
                        }

                        prices[parts[0]] = price;
                    }

                    return prices;
                }

                class ItemDataException(string message) : Exception(message)
                {
                }
                """,
                """
                This prints:

                ```text
                The item table has a mistake: 'Oak shield' has a negative price: -35.
                ```

                The rows are the game's own item table, the kind of data Emberfall keeps in its master tables. A negative price is a typo in the data, so LoadPrices fails fast, as soon as it reads that row, with a custom exception (lesson 4.1.7) that names the row to fix.

                The quiet way would be `if (price < 0) { continue; }`: the table would load, the shop would quietly have no shield, and nobody would know why. Or the price would stay -35, and selling a shield would cost the player gold.

                **Try this:** change the shield's row to `"Oak shield,35"`. Every row is good now, so the program prints `Loaded 3 prices.`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Purse purse = new Purse(20);
                purse.Spend(-5);
                Console.WriteLine(purse.Gold);

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public void Spend(int price)
                    {
                        Gold -= price;
                    }
                }
                """,
                "What does this print?",
                ["25", "15", "20", "It stops with an exception"],
                0,
                "Nothing checks the price, so spending -5 takes away -5, which adds 5 gold. No exception, no warning: just a purse that fills up when you spend from it. That's a bug that carries on quietly, and a check that fails fast would have caught it."),
            new PredictQuestion(
                """
                Wolf wolf = new Wolf(30);
                try
                {
                    wolf.TakeDamage(-8);
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("Refused.");
                }

                Console.WriteLine(wolf.Health);

                class Wolf(int health)
                {
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int damage)
                    {
                        Health -= damage;
                        if (damage < 0)
                        {
                            throw new ArgumentOutOfRangeException("damage", "Damage can't be negative.");
                        }
                    }
                }
                """,
                "What does this print?",
                ["Refused., then 38", "Refused., then 30", "38", "Refused., then 22"],
                0,
                "The check comes after the change. Health has already become 30 − (−8), which is 38, when the throw happens. The exception is caught, but the damage is done. Check first, then change."),
            new PredictQuestion(
                """
                Console.WriteLine(Share(50, 2));
                Console.WriteLine(Share(50, 0));
                Console.WriteLine("Shared.");

                int Share(int gold, int people)
                {
                    if (people < 1)
                    {
                        throw new ArgumentOutOfRangeException("people", $"A party needs at least one person: {people}.");
                    }

                    return gold / people;
                }
                """,
                "What happens?",
                ["It prints 25, then crashes with an ArgumentOutOfRangeException, and Shared. never prints", "It prints 25, 0 and Shared.", "It crashes with a DivideByZeroException after printing 25", "It prints 25 and Shared."],
                0,
                "Share(50, 2) is 25. Share(50, 0) fails fast before it reaches the division, so the exception is an ArgumentOutOfRangeException with a message about the party, not a DivideByZeroException. Nothing catches it, so the program ends there."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.2.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Fair shares, failing fast",
                Prompt = """
                    Write a method `int GoldEach(int gold, int people)` that gives back gold / people. A party of fewer than 1 can only be a bug, so first it throws an ArgumentOutOfRangeException with the parameter's name `"people"` and the message `A party needs at least one person: N.`, where N is the value it was given.

                    Print `GoldEach(90, 3)` followed by ` gold each`. Then call `GoldEach(90, 0)` the same way inside a try block, and catch the exception, printing `Not shared: ` and its Message:

                    ```text
                    30 gold each
                    Not shared: A party needs at least one person: 0. (Parameter 'people')
                    ```
                    """,
                ExpectedOutput = "30 gold each\nNot shared: A party needs at least one person: 0. (Parameter 'people')",
                MustContain = ["int GoldEach(int gold, int people)", "throw new ArgumentOutOfRangeException("],
                MustNotContain = ["30 gold", "(Parameter"],
                Hint = "The if and its throw go first in GoldEach, before the division. The exception's constructor takes \"people\" first, then the message; its Message adds the part in brackets for you.",
                Solution = """
                    Console.WriteLine($"{GoldEach(90, 3)} gold each");

                    try
                    {
                        Console.WriteLine($"{GoldEach(90, 0)} gold each");
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Not shared: {ex.Message}");
                    }

                    int GoldEach(int gold, int people)
                    {
                        if (people < 1)
                        {
                            throw new ArgumentOutOfRangeException("people", $"A party needs at least one person: {people}.");
                        }

                        return gold / people;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.1.e2",
                Tier = ExerciseTier.Core,
                Title = "No more quiet fixes",
                Prompt = """
                    Heal quietly turns negative healing into 0, so `Heal(-10)` prints `Healed 0.` and the bug that asked for it is never found. Replace the quiet fix with a check that throws an ArgumentOutOfRangeException, with the parameter's name `"amount"` and the message `Healing can't be negative: N.`. Healing past 50 is normal play, so keep that clamp. It should print:

                    ```text
                    Healed 15. Health 35/50.
                    Bug found: Healing can't be negative: -10. (Parameter 'amount')
                    Health 35/50
                    ```
                    """,
                StarterCode = """
                    Hero hero = new Hero(20);
                    hero.Heal(15);

                    try
                    {
                        hero.Heal(-10);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.Message}");
                    }

                    Console.WriteLine($"Health {hero.Health}/50");

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public void Heal(int amount)
                        {
                            amount = Math.Max(0, amount);
                            Health = Math.Min(50, Health + amount);
                            Console.WriteLine($"Healed {amount}. Health {Health}/50.");
                        }
                    }
                    """,
                ExpectedOutput = "Healed 15. Health 35/50.\nBug found: Healing can't be negative: -10. (Parameter 'amount')\nHealth 35/50",
                MustContain = ["throw new ArgumentOutOfRangeException("],
                MustNotContain = ["Math.Max(0, amount)"],
                Hint = "Swap the first line of Heal for an if: when amount is less than 0, throw. The Math.Min line stays, because overhealing is part of play.",
                Solution = """
                    Hero hero = new Hero(20);
                    hero.Heal(15);

                    try
                    {
                        hero.Heal(-10);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.Message}");
                    }

                    Console.WriteLine($"Health {hero.Health}/50");

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public void Heal(int amount)
                        {
                            if (amount < 0)
                            {
                                throw new ArgumentOutOfRangeException("amount", $"Healing can't be negative: {amount}.");
                            }

                            Health = Math.Min(50, Health + amount);
                            Console.WriteLine($"Healed {amount}. Health {Health}/50.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A level that makes sense",
                Prompt = """
                    Levels in Emberfall go from 1 to 60. Write a method `string Rank(int level)` that fails fast with an ArgumentOutOfRangeException, parameter `"level"` and message `Levels go from 1 to 60: N.`, for any level outside that. Otherwise it gives back `Novice` for levels up to 9, `Adept` up to 29, and `Veteran` above.

                    Loop over the levels 5, 30 and 0. Inside the loop, a try block prints the level, a colon and its rank, and a catch block prints `Bug found: ` and the exception's Message:

                    ```text
                    5: Novice
                    30: Veteran
                    Bug found: Levels go from 1 to 60: 0. (Parameter 'level')
                    ```
                    """,
                ExpectedOutput = "5: Novice\n30: Veteran\nBug found: Levels go from 1 to 60: 0. (Parameter 'level')",
                MustContain = ["string Rank(int level)", "throw new ArgumentOutOfRangeException("],
                MustNotContain = ["(Parameter"],
                Hint = "Check first: if (level < 1 || level > 60), throw. Then a switch expression with <= 9 and <= 29 picks the rank, with _ for the rest.",
                Solution = """
                    int[] levels = [5, 30, 0];

                    foreach (int level in levels)
                    {
                        try
                        {
                            Console.WriteLine($"{level}: {Rank(level)}");
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Bug found: {ex.Message}");
                        }
                    }

                    string Rank(int level)
                    {
                        if (level < 1 || level > 60)
                        {
                            throw new ArgumentOutOfRangeException("level", $"Levels go from 1 to 60: {level}.");
                        }

                        return level switch
                        {
                            <= 9 => "Novice",
                            <= 29 => "Adept",
                            _ => "Veteran",
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Check before you change",
                Prompt = """
                    Take refuses a count below 1, but only after it has already changed the arrows, so `Take(-4)` leaves 13 arrows in a quiver that had 9. Move the check so nothing changes until it has passed. It should print:

                    ```text
                    You take 3. Arrows left: 9.
                    Bug found: Take at least one arrow: -4. (Parameter 'count')
                    Arrows left: 9
                    ```
                    """,
                StarterCode = """
                    Quiver quiver = new Quiver(12);
                    quiver.Take(3);

                    try
                    {
                        quiver.Take(-4);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.Message}");
                    }

                    Console.WriteLine($"Arrows left: {quiver.Arrows}");

                    class Quiver(int arrows)
                    {
                        public int Arrows { get; private set; } = arrows;

                        public void Take(int count)
                        {
                            Arrows = Math.Max(0, Arrows - count);
                            if (count < 1)
                            {
                                throw new ArgumentOutOfRangeException("count", $"Take at least one arrow: {count}.");
                            }

                            Console.WriteLine($"You take {count}. Arrows left: {Arrows}.");
                        }
                    }
                    """,
                ExpectedOutput = "You take 3. Arrows left: 9.\nBug found: Take at least one arrow: -4. (Parameter 'count')\nArrows left: 9",
                MustContain = ["throw new ArgumentOutOfRangeException("],
                Hint = "The if and its throw belong at the very top of Take. The line that changes Arrows goes after them.",
                Solution = """
                    Quiver quiver = new Quiver(12);
                    quiver.Take(3);

                    try
                    {
                        quiver.Take(-4);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.Message}");
                    }

                    Console.WriteLine($"Arrows left: {quiver.Arrows}");

                    class Quiver(int arrows)
                    {
                        public int Arrows { get; private set; } = arrows;

                        public void Take(int count)
                        {
                            if (count < 1)
                            {
                                throw new ArgumentOutOfRangeException("count", $"Take at least one arrow: {count}.");
                            }

                            Arrows = Math.Max(0, Arrows - count);
                            Console.WriteLine($"You take {count}. Arrows left: {Arrows}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the purse",
                Prompt = """
                    Without looking back, write a class `Purse` with a primary constructor that takes the starting gold, an int property `Gold` that only the class can set, and a method `bool Spend(int price)`.

                    - A negative price can only be a bug: Spend throws an ArgumentOutOfRangeException with the parameter's name `"price"` and the message `A price can't be negative: N.`
                    - Not having enough gold is normal play: Spend changes nothing and gives back false.
                    - Otherwise it takes the gold and gives back true.

                    Start with 20 gold. Loop over the prices 15, 10 and -5, printing `Paid P. Gold left: G.` or `Can't afford P. Gold left: G.`, and catching the exception to print `Bug found: ` and its Message:

                    ```text
                    Paid 15. Gold left: 5.
                    Can't afford 10. Gold left: 5.
                    Bug found: A price can't be negative: -5. (Parameter 'price')
                    ```
                    """,
                ExpectedOutput = "Paid 15. Gold left: 5.\nCan't afford 10. Gold left: 5.\nBug found: A price can't be negative: -5. (Parameter 'price')",
                MustContain = ["class Purse", "bool Spend(int price)", "throw new ArgumentOutOfRangeException("],
                MustNotContain = ["(Parameter"],
                Hint = "Spend checks for a negative price first and throws. Then a second if returns false when price > Gold. Only after both does it take the gold away and return true.",
                Solution = """
                    Purse purse = new Purse(20);
                    int[] prices = [15, 10, -5];

                    foreach (int price in prices)
                    {
                        try
                        {
                            if (purse.Spend(price))
                            {
                                Console.WriteLine($"Paid {price}. Gold left: {purse.Gold}.");
                            }
                            else
                            {
                                Console.WriteLine($"Can't afford {price}. Gold left: {purse.Gold}.");
                            }
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Bug found: {ex.Message}");
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public bool Spend(int price)
                        {
                            if (price < 0)
                            {
                                throw new ArgumentOutOfRangeException("price", $"A price can't be negative: {price}.");
                            }

                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A pack list with a mistake",
                Prompt = """
                    The game's pack lists are rows such as `Rope,3`: an item and its weight. A weight below 1 is a mistake in the data.

                    Write a custom exception `PackDataException`, with a primary constructor that passes its message to Exception. Then write `int TotalWeight(string[] rows)`, which adds up the weights, and fails fast with a PackDataException saying `'NAME' has a weight of N, and weights start at 1.` as soon as it meets a weight below 1.

                    Try it on two lists, `["Rope,3", "Lantern,2", "Bread,1"]` and `["Rope,3", "Anvil,0", "Bread,1"]`, printing `Pack weight: ` and the total, or catching the exception to print `The pack list has a mistake: ` and its Message:

                    ```text
                    Pack weight: 6
                    The pack list has a mistake: 'Anvil' has a weight of 0, and weights start at 1.
                    ```
                    """,
                ExpectedOutput = "Pack weight: 6\nThe pack list has a mistake: 'Anvil' has a weight of 0, and weights start at 1.",
                MustContain = ["class PackDataException", "int TotalWeight(string[] rows)", "throw new PackDataException("],
                MustNotContain = ["weight: 6"],
                Hint = "Put both lists in a string[][] and loop over it, with the try and catch inside the loop. In TotalWeight, Split(',') each row, int.Parse the second part, and throw before adding a weight below 1.",
                Solution = """
                    string[] good = ["Rope,3", "Lantern,2", "Bread,1"];
                    string[] bad = ["Rope,3", "Anvil,0", "Bread,1"];
                    string[][] lists = [good, bad];

                    foreach (string[] rows in lists)
                    {
                        try
                        {
                            Console.WriteLine($"Pack weight: {TotalWeight(rows)}");
                        }
                        catch (PackDataException ex)
                        {
                            Console.WriteLine($"The pack list has a mistake: {ex.Message}");
                        }
                    }

                    int TotalWeight(string[] rows)
                    {
                        int total = 0;
                        foreach (string row in rows)
                        {
                            string[] parts = row.Split(',');
                            int weight = int.Parse(parts[1]);
                            if (weight < 1)
                            {
                                throw new PackDataException($"'{parts[0]}' has a weight of {weight}, and weights start at 1.");
                            }

                            total += weight;
                        }

                        return total;
                    }

                    class PackDataException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Don't skip it, stop",
                Prompt = """
                    The second row of the quest table is a mistake, but TotalRewards quietly skips it with continue, and the program prints `Total rewards: 65` as if all was well. Make it fail fast instead: throw a QuestDataException (it's already written) with the message `'Lost lamb' has a reward of -15.`, built from the row, so it prints:

                    ```text
                    The quest table has a mistake: 'Lost lamb' has a reward of -15.
                    ```
                    """,
                StarterCode = """
                    string[] rows = ["Wolves,20", "Lost lamb,-15", "Bandits,45"];

                    try
                    {
                        Console.WriteLine($"Total rewards: {TotalRewards(rows)}");
                    }
                    catch (QuestDataException ex)
                    {
                        Console.WriteLine($"The quest table has a mistake: {ex.Message}");
                    }

                    int TotalRewards(string[] lines)
                    {
                        int total = 0;
                        foreach (string line in lines)
                        {
                            string[] parts = line.Split(',');
                            int reward = int.Parse(parts[1]);
                            if (reward < 0)
                            {
                                continue;
                            }

                            total += reward;
                        }

                        return total;
                    }

                    class QuestDataException(string message) : Exception(message)
                    {
                    }
                    """,
                ExpectedOutput = "The quest table has a mistake: 'Lost lamb' has a reward of -15.",
                MustContain = ["throw new QuestDataException("],
                MustNotContain = ["continue", "'Lost lamb' has"],
                Hint = "Replace continue with a throw. Build the message from the row: parts[0] is the quest's name and reward is the number.",
                Solution = """
                    string[] rows = ["Wolves,20", "Lost lamb,-15", "Bandits,45"];

                    try
                    {
                        Console.WriteLine($"Total rewards: {TotalRewards(rows)}");
                    }
                    catch (QuestDataException ex)
                    {
                        Console.WriteLine($"The quest table has a mistake: {ex.Message}");
                    }

                    int TotalRewards(string[] lines)
                    {
                        int total = 0;
                        foreach (string line in lines)
                        {
                            string[] parts = line.Split(',');
                            int reward = int.Parse(parts[1]);
                            if (reward < 0)
                            {
                                throw new QuestDataException($"'{parts[0]}' has a reward of {reward}.");
                            }

                            total += reward;
                        }

                        return total;
                    }

                    class QuestDataException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A fight that fails fast",
                Prompt = """
                    Write a class `Foe` with a primary constructor taking `string name` and `int health`, a `Name` property, a `Health` property that only the class can set, and a method `void TakeDamage(int damage)`:

                    - Negative damage can only be a bug: throw an ArgumentOutOfRangeException with the parameter's name `"damage"` and the message `Damage can't be negative: N.`
                    - Otherwise lower Health, never below 0, because a big hit is normal play, and print `NAME takes D damage. Health H.`
                    - When Health reaches 0, also print `NAME falls.`

                    Then write `int Damage(int hit, int armour)`, which gives back hit − armour but never less than 0: armour bigger than a hit is normal play too.

                    Make a `Grey wolf` with 30 health. For each hit in 10, 3 and 30, call `TakeDamage(Damage(hit, 4))`. Then, to prove the check works, call `TakeDamage(-1)` in a try block, and catch it to print `Bug found: ` and the Message:

                    ```text
                    Grey wolf takes 6 damage. Health 24.
                    Grey wolf takes 0 damage. Health 24.
                    Grey wolf takes 26 damage. Health 0.
                    Grey wolf falls.
                    Bug found: Damage can't be negative: -1. (Parameter 'damage')
                    ```
                    """,
                ExpectedOutput = "Grey wolf takes 6 damage. Health 24.\nGrey wolf takes 0 damage. Health 24.\nGrey wolf takes 26 damage. Health 0.\nGrey wolf falls.\nBug found: Damage can't be negative: -1. (Parameter 'damage')",
                MustContain = ["class Foe", "void TakeDamage(int damage)", "int Damage(int hit, int armour)", "throw new ArgumentOutOfRangeException("],
                MustNotContain = ["(Parameter", "Health 24."],
                Hint = "Damage is one line with Math.Max(0, ...). In TakeDamage, the check and throw come first, then Math.Max(0, Health - damage), then the line, then an if for Health == 0.",
                Solution = """
                    Foe wolf = new Foe("Grey wolf", 30);
                    int[] hits = [10, 3, 30];

                    foreach (int hit in hits)
                    {
                        wolf.TakeDamage(Damage(hit, 4));
                    }

                    try
                    {
                        wolf.TakeDamage(-1);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.Message}");
                    }

                    int Damage(int hit, int armour) => Math.Max(0, hit - armour);

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int damage)
                        {
                            if (damage < 0)
                            {
                                throw new ArgumentOutOfRangeException("damage", $"Damage can't be negative: {damage}.");
                            }

                            Health = Math.Max(0, Health - damage);
                            Console.WriteLine($"{Name} takes {damage} damage. Health {Health}.");
                            if (Health == 0)
                            {
                                Console.WriteLine($"{Name} falls.");
                            }
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.2.1.d1",
                Prompt = """
                    The oak shield's price is a typo in the item table, but LoadPrices quietly turns it into 0, so the program prints `Loaded 3 prices. Oak shield: 0 gold.` and the shop gives shields away. Make LoadPrices fail fast instead, with an ItemDataException saying `'Oak shield' has a negative price: -35.`, so it prints:

                    ```text
                    The item table has a mistake: 'Oak shield' has a negative price: -35.
                    ```
                    """,
                BrokenCode = """
                    string[] rows = ["Iron sword,40", "Oak shield,-35", "Healing draught,8"];

                    try
                    {
                        Dictionary<string, int> prices = LoadPrices(rows);
                        Console.WriteLine($"Loaded {prices.Count} prices. Oak shield: {prices["Oak shield"]} gold.");
                    }
                    catch (ItemDataException ex)
                    {
                        Console.WriteLine($"The item table has a mistake: {ex.Message}");
                    }

                    Dictionary<string, int> LoadPrices(string[] lines)
                    {
                        Dictionary<string, int> prices = new();
                        foreach (string line in lines)
                        {
                            string[] parts = line.Split(',');
                            int price = int.Parse(parts[1]);
                            if (price < 0)
                            {
                                price = 0;
                            }

                            prices[parts[0]] = price;
                        }

                        return prices;
                    }

                    class ItemDataException(string message) : Exception(message)
                    {
                    }
                    """,
                ExpectedOutput = "The item table has a mistake: 'Oak shield' has a negative price: -35.",
                Hint = "The if already finds the bad price. Instead of changing the price, its body should throw a new ItemDataException with a message built from parts[0] and price.",
                Solution = """
                    string[] rows = ["Iron sword,40", "Oak shield,-35", "Healing draught,8"];

                    try
                    {
                        Dictionary<string, int> prices = LoadPrices(rows);
                        Console.WriteLine($"Loaded {prices.Count} prices. Oak shield: {prices["Oak shield"]} gold.");
                    }
                    catch (ItemDataException ex)
                    {
                        Console.WriteLine($"The item table has a mistake: {ex.Message}");
                    }

                    Dictionary<string, int> LoadPrices(string[] lines)
                    {
                        Dictionary<string, int> prices = new();
                        foreach (string line in lines)
                        {
                            string[] parts = line.Split(',');
                            int price = int.Parse(parts[1]);
                            if (price < 0)
                            {
                                throw new ItemDataException($"'{parts[0]}' has a negative price: {price}.");
                            }

                            prices[parts[0]] = price;
                        }

                        return prices;
                    }

                    class ItemDataException(string message) : Exception(message)
                    {
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to fail fast?",
                null,
                ["To stop at the first sign of a bad value, with an exception that says what", "To make the program run as quickly as it can", "To catch every exception as early as possible", "To clamp bad values so the program never stops"],
                0,
                "Failing fast stops where the problem first shows, with a message about it, instead of letting the bad value travel on and cause trouble somewhere else."),
            new QuizQuestion(
                "A TakeDamage method is handed -8. What should it do?",
                null,
                ["Throw, because negative damage can only come from a bug in the caller", "Treat it as 0 and carry on", "Heal by 8, since that's what the sum gives", "Print a warning and carry on"],
                0,
                "No correct code ever asks for negative damage, so the method stops and says so. Treating it as 0 would hide the caller's bug; healing would be the bug itself."),
            new QuizQuestion(
                "Where does a fail-fast check go in a method?",
                null,
                ["At the start, before anything changes", "At the end, after the work is done", "In a catch block", "Only in the code that calls the method"],
                0,
                "Checking first means a refused call leaves everything as it was. A check after the change throws too late: the damage is already done."),
            new QuizQuestion(
                "Which of these is normal play, and not a bug?",
                null,
                ["A hit bigger than the wolf's remaining health", "A negative price in the game's item table", "Negative damage handed to TakeDamage", "A party of 0 people sharing gold"],
                0,
                "Big hits happen in every fight, so health is clamped at 0. The other three can only come from mistakes in the code or the data, so they should fail fast."),
            new QuizQuestion(
                "Why is a bug that fails fast easier to fix than one that's quietly patched?",
                null,
                ["The exception's report points at the method the bad value reached, close to the cause", "Because exceptions fix the bug themselves", "Because a quiet patch can't be found by the debugger", "It isn't: both are just as easy to find"],
                0,
                "Thrown where the bad value arrives, the exception's stack trace names that method and its caller. A quietly patched value travels on and shows up somewhere unrelated."),
        ],
        RecapCards =
        [
            new RecapCard("4.2.1.c1", "What does fail fast mean?", "Stopping at the first sign that something is wrong, with an exception that says what and with what value, instead of carrying on with bad data."),
            new RecapCard("4.2.1.c2", "Where does a fail-fast check go?", "At the very start of the method, before anything changes, so a refused call leaves everything as it was."),
            new RecapCard("4.2.1.c3", "A hit is bigger than the foe's health. Bug or normal play?", "Normal play: clamp health at 0. Fail fast is only for values that can only come from a bug in the code or the data."),
            new RecapCard("4.2.1.c4", "What's wrong with damage = Math.Max(0, damage); inside TakeDamage?", "It quietly turns a caller's bug into 0 damage, so the bug is never found. Throw instead, and fix the caller."),
        ],
    };

    private static LessonContent CheckingArguments() => new()
    {
        LessonId = "4.2.2",
        Concept = """
            Lesson 4.2.1's checks all had the same shape: an if, a throw and a message, at the top of a method. Each one guards a **precondition**: something that must be true before a method runs, such as a parameter not being null, or a count being at least 1. When a precondition is broken, the bug is in the code that called the method, not in the method itself.

            Checks like these are so common that .NET has them ready-made, as one-line methods on the exception classes.

            **Why you'd want them.** A method with three parameters could need nine lines of ifs and throws before its real work starts. With the helpers, each check is one line whose name says the rule, and the parameter's name is filled in for you, so it can never be misspelt.

            Think of the sign at the gate of a fairground ride: you must be this tall to ride. It's checked once, at the gate, before anyone is strapped in, not halfway round the loop.

            **The smallest program:**

            ```
            Console.WriteLine(Hit(30, 12));

            try
            {
                Console.WriteLine(Hit(30, -8));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
            }

            int Hit(int health, int damage)
            {
                ArgumentOutOfRangeException.ThrowIfNegative(damage);
                return Math.Max(0, health - damage);
            }
            ```

            ```text
            18
            Refused: damage was -8
            ```

            **Piece by piece:**

            - ThrowIfNegative is a static method of ArgumentOutOfRangeException. When the number it's handed is below 0, it throws an ArgumentOutOfRangeException. Otherwise it does nothing, and Hit carries on.
            - You don't pass the parameter's name. The compiler fills it in from what you wrote in the brackets: `damage`.
            - ParamName is a property of every ArgumentException: the name of the parameter that broke the rule. ActualValue belongs to ArgumentOutOfRangeException: the value it had.

            **The helpers you'll use most:**

            - `ArgumentNullException.ThrowIfNull(hero)`: hero is null.
            - `ArgumentException.ThrowIfNullOrEmpty(name)`: name is null or `""`.
            - `ArgumentException.ThrowIfNullOrWhiteSpace(name)`: name is null, `""` or only spaces. For names, this is the one you want.
            - `ArgumentOutOfRangeException.ThrowIfNegative(gold)`: gold is below 0.
            - `ArgumentOutOfRangeException.ThrowIfZero(people)` and `ThrowIfNegativeOrZero(people)`: 0, or 0 and below.
            - `ArgumentOutOfRangeException.ThrowIfLessThan(level, 1)` and `ThrowIfGreaterThan(level, 60)`: past a limit. The value comes first, then the limit, and the limit itself is allowed.

            ArgumentOutOfRangeException also has ThrowIfLessThanOrEqual and ThrowIfGreaterThanOrEqual, for when the limit itself isn't allowed, and ThrowIfEqual and ThrowIfNotEqual, for one exact value.

            **Their messages.** ArgumentNullException's Message is `Value cannot be null. (Parameter 'hero')`. The others name the parameter, give its value and say what it must be, and ArgumentOutOfRangeException's Message adds a second line with the value. They're written for programmers, so this unit's programs print ParamName and ActualValue instead.

            **One family.** ArgumentNullException and ArgumentOutOfRangeException are both derived from ArgumentException (lesson 4.1.5), so `catch (ArgumentException)` catches a failed check of any kind.

            **Null, with nullable checks on.** The compiler already warns when you pass null where it isn't allowed. But a warning can be ignored, and some nulls slip past it: an array made with `new Hero[3]` holds three nulls, and nothing warns when you read one (lesson 2.5.6). So a public method checks anyway, and after ThrowIfNull the compiler knows the value isn't null.

            **When no helper fits.** For a rule of your own, write the if and the throw by hand, and get the parameter's name with `nameof`. `nameof(name)` is the text `"name"`, worked out by the compiler. If the parameter is ever renamed and the nameof isn't, the compiler stops with **CS0103**, so the name can't quietly go out of date. Mind the order: ArgumentException takes the message first and the name second, the other way round from ArgumentOutOfRangeException:

            ```
            if (name.Any(char.IsDigit))
            {
                throw new ArgumentException($"A hero's name can't hold digits: {name}.", nameof(name));
            }
            ```

            **The rules:**

            1. A public method checks its preconditions first, one line each, in the order of its parameters.
            2. Use the helper whose name says the rule.
            3. Pass the parameter itself, so the name in the report is right.
            4. When no helper fits, throw by hand, with nameof for the name.
            5. A private method that only your own checked code calls needn't check again.

            **Common mistakes:**

            - A helper on the wrong class: `ArgumentException.ThrowIfNegative(gold)` is **CS0117**, 'ArgumentException' does not contain a definition for 'ThrowIfNegative'. Null checks are on ArgumentNullException, text checks on ArgumentException, and number checks on ArgumentOutOfRangeException.
            - The limit first: `ThrowIfGreaterThan(60, level)` asks whether 60 is greater than level, so it throws for every level below 60.
            - ThrowIfNullOrEmpty for a name, so `"   "` gets through. Use ThrowIfNullOrWhiteSpace.
            - ArgumentException's arguments swapped: `new ArgumentException(nameof(name), "Blank name.")` makes the message `name` and the parameter's name your sentence.
            """,
        UnderTheHood = """
            **How the name gets there.** Each helper has a last parameter, paramName, that you leave out. It carries an attribute (lesson 1.16.4), CallerArgumentExpression, which tells the compiler to fill it with the text of the first argument, exactly as you wrote it. Pass `hero.Gold` and the name is `hero.Gold`.

            **For any number.** The number checks are generic methods (unit 2.13). ThrowIfNegative works for int, long, double, decimal and the rest, and ThrowIfGreaterThan works for anything that can be compared, such as dates.

            **Since when.** ThrowIfNull came with .NET 6, ThrowIfNullOrEmpty with .NET 7, and the rest with .NET 8. Older code writes each check by hand, such as `if (hero is null) { throw new ArgumentNullException(nameof(hero)); }`, and you'll meet plenty of it. The helpers do the same job in one line.

            **How the compiler knows.** ThrowIfNull's parameter carries another attribute, NotNull, which tells the compiler that if the method comes back at all, the value wasn't null. That's why no null warning follows the check, as with TryGetValue's MaybeNullWhen in lesson 3.2.3.
            """,
        Examples =
        [
            new WorkedExample(
                "One line per rule",
                """
                Console.WriteLine(Hit(30, 12));

                try
                {
                    Console.WriteLine(Hit(30, -8));
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                }

                int Hit(int health, int damage)
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(damage);
                    return Math.Max(0, health - damage);
                }
                """,
                """
                This prints:

                ```text
                18
                Refused: damage was -8
                ```

                The program from the Concept. Hit's first line is its precondition: damage isn't negative. 12 passes, so Hit works out 18. -8 fails, so ThrowIfNegative throws, and Hit's second line never runs.

                The catch block reads two properties instead of the Message. ParamName is `damage`, filled in by the compiler from the text inside the helper's brackets. ActualValue is -8, the value that broke the rule.

                **Try this:** change the check to `ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);` and call `Hit(30, 0)`. A hit of 0 is refused now too.
                """),
            new WorkedExample(
                "Holes in the party",
                """
                Hero[] party = new Hero[3];
                party[0] = new Hero("Ayla", 7);
                party[2] = new Hero("  ", 3);

                foreach (Hero hero in party)
                {
                    try
                    {
                        Console.WriteLine(Greet(hero));
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"{ex.GetType().Name} for {ex.ParamName}");
                    }
                }

                string Greet(Hero hero)
                {
                    ArgumentNullException.ThrowIfNull(hero);
                    ArgumentException.ThrowIfNullOrWhiteSpace(hero.Name);
                    return $"Welcome, {hero.Name}, level {hero.Level}.";
                }

                record Hero(string Name, int Level);
                """,
                """
                This prints:

                ```text
                Welcome, Ayla, level 7.
                ArgumentNullException for hero
                ArgumentException for hero.Name
                ```

                `new Hero[3]` makes three empty slots, all null, and only two are filled. The array's type promises heroes, so nothing warns when the loop hands the empty slot to Greet. ThrowIfNull catches it on Greet's first line.

                The third hero has a name of two spaces. ThrowIfNullOrWhiteSpace refuses it, and because it was handed `hero.Name`, that's the text in ParamName. One `catch (ArgumentException ex)` catches both kinds, since ArgumentNullException is derived from ArgumentException.

                **Try this:** change ThrowIfNullOrWhiteSpace to ThrowIfNullOrEmpty. The two spaces get through, and the last line becomes `Welcome,   , level 3.`. That's why names want the white-space check.
                """),
            new WorkedExample(
                "Limits on an order",
                """
                int[] counts = [3, 0, 150];

                foreach (int count in counts)
                {
                    try
                    {
                        Console.WriteLine(Buy("arrow", count));
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                    }
                }

                string Buy(string item, int count)
                {
                    ArgumentException.ThrowIfNullOrWhiteSpace(item);
                    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
                    ArgumentOutOfRangeException.ThrowIfGreaterThan(count, 99);
                    return $"You buy {count} {item}s.";
                }
                """,
                """
                This prints:

                ```text
                You buy 3 arrows.
                Refused: count was 0
                Refused: count was 150
                ```

                Buy's preconditions are its first three lines, in the order of its parameters: an item that isn't blank, and a count from 1 to 99. Reading them is reading the rules.

                ThrowIfGreaterThan takes the value first, then the limit. 99 itself is allowed; 100 and above are refused.

                In a game, the count would come from the player's typing, and the code that reads the typing would check it first and say something friendly. Lesson 4.2.5 shows that side. These checks are the last guard, for a bug that gets past it.

                **Try this:** change the limit check to `ThrowIfGreaterThanOrEqual(count, 99)`, and buy 99. Now 99 is refused too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                try
                {
                    ArgumentException.ThrowIfNullOrEmpty("   ");
                    Console.WriteLine("Got past the check.");
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("Refused.");
                }
                """,
                "What does this print?",
                ["Got past the check.", "Refused.", "Nothing", "It doesn't compile: the helper needs a variable"],
                0,
                "Three spaces aren't null and aren't empty, so ThrowIfNullOrEmpty lets them through. ThrowIfNullOrWhiteSpace would have refused them."),
            new PredictQuestion(
                """
                int count = 10;
                try
                {
                    ArgumentOutOfRangeException.ThrowIfGreaterThan(count, 10);
                    Console.WriteLine("Ten is fine.");
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("Ten is too many.");
                }
                """,
                "What does this print?",
                ["Ten is fine.", "Ten is too many.", "Both lines", "Nothing"],
                0,
                "ThrowIfGreaterThan throws only when the value is greater than the limit. 10 isn't greater than 10, so the limit itself is allowed."),
            new PredictQuestion(
                """
                Hero hero = new Hero(-5);
                try
                {
                    Pay(hero.Gold);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine(ex.ParamName);
                }

                void Pay(int gold)
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(gold);
                }

                record Hero(int Gold);
                """,
                "What does this print?",
                ["gold", "hero.Gold", "Gold", "-5"],
                0,
                "The name is the text inside the helper's brackets, and inside Pay that's `gold`, its parameter. What the caller wrote, hero.Gold, isn't what the helper sees."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.2.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Healing, checked",
                Prompt = """
                    Write a method `int Heal(int health, int amount)` whose first line checks that amount isn't negative, with ArgumentOutOfRangeException.ThrowIfNegative. Then it gives back health + amount, but never more than 100.

                    Print `Heal(40, 30)`. Then call `Heal(40, -5)` inside a try block, and catch the exception to print `Refused: `, its ParamName, ` was ` and its ActualValue:

                    ```text
                    70
                    Refused: amount was -5
                    ```
                    """,
                ExpectedOutput = "70\nRefused: amount was -5",
                MustContain = ["ArgumentOutOfRangeException.ThrowIfNegative(amount)", "ex.ParamName", "ex.ActualValue"],
                MustNotContain = ["amount was"],
                Hint = "The helper takes just amount; the name is filled in for you. Math.Min(100, health + amount) keeps the healing under the cap.",
                Solution = """
                    Console.WriteLine(Heal(40, 30));

                    try
                    {
                        Console.WriteLine(Heal(40, -5));
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                    }

                    int Heal(int health, int amount)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(amount);
                        return Math.Min(100, health + amount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Swap the ifs for helpers",
                Prompt = """
                    Welcome checks its preconditions by hand, with an if and a throw for each. Replace both with helpers: ThrowIfNullOrWhiteSpace for the name, and ThrowIfNegative for the level. The output stays the same:

                    ```text
                    Welcome, Wren, level 3.
                    ArgumentException for name
                    ArgumentOutOfRangeException for level
                    ```
                    """,
                StarterCode = """
                    (string Name, int Level)[] heroes = [("Wren", 3), ("   ", 3), ("Bram", -1)];

                    foreach ((string name, int level) in heroes)
                    {
                        try
                        {
                            Console.WriteLine(Welcome(name, level));
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"{ex.GetType().Name} for {ex.ParamName}");
                        }
                    }

                    string Welcome(string name, int level)
                    {
                        if (name.Trim().Length == 0)
                        {
                            throw new ArgumentException("A name can't be blank.", "name");
                        }

                        if (level < 0)
                        {
                            throw new ArgumentOutOfRangeException("level", "A level can't be negative.");
                        }

                        return $"Welcome, {name}, level {level}.";
                    }
                    """,
                ExpectedOutput = "Welcome, Wren, level 3.\nArgumentException for name\nArgumentOutOfRangeException for level",
                MustContain = ["ArgumentException.ThrowIfNullOrWhiteSpace(name)", "ArgumentOutOfRangeException.ThrowIfNegative(level)"],
                MustNotContain = ["throw new"],
                Hint = "Each if, with its braces and throw, becomes one line: the helper, with the parameter in its brackets.",
                Solution = """
                    (string Name, int Level)[] heroes = [("Wren", 3), ("   ", 3), ("Bram", -1)];

                    foreach ((string name, int level) in heroes)
                    {
                        try
                        {
                            Console.WriteLine(Welcome(name, level));
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"{ex.GetType().Name} for {ex.ParamName}");
                        }
                    }

                    string Welcome(string name, int level)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(name);
                        ArgumentOutOfRangeException.ThrowIfNegative(level);
                        return $"Welcome, {name}, level {level}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A title for a hero",
                Prompt = """
                    Write a method `string Title(string name, int level)` that checks, with helpers, that the name isn't blank and that the level is from 1 to 60. Then it gives back `NAME, level N`.

                    Loop over these heroes, written as an array of tuples: `("Ayla", 7)`, `("  ", 7)`, `("Bram", 61)` and `("Cole", 0)`. Print each title, or catch ArgumentException and print the exception's class name, a colon and its ParamName:

                    ```text
                    Ayla, level 7
                    ArgumentException: name
                    ArgumentOutOfRangeException: level
                    ArgumentOutOfRangeException: level
                    ```
                    """,
                ExpectedOutput = "Ayla, level 7\nArgumentException: name\nArgumentOutOfRangeException: level\nArgumentOutOfRangeException: level",
                MustContain = ["ArgumentException.ThrowIfNullOrWhiteSpace(name)", "ArgumentOutOfRangeException.ThrowIfLessThan(level, 1)", "ArgumentOutOfRangeException.ThrowIfGreaterThan(level, 60)"],
                MustNotContain = ["throw"],
                Hint = "Three helper lines at the top of Title. ex.GetType().Name gives the class's name. One catch (ArgumentException ex) catches all three kinds of failed check.",
                Solution = """
                    (string Name, int Level)[] heroes = [("Ayla", 7), ("  ", 7), ("Bram", 61), ("Cole", 0)];

                    foreach ((string name, int level) in heroes)
                    {
                        try
                        {
                            Console.WriteLine(Title(name, level));
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"{ex.GetType().Name}: {ex.ParamName}");
                        }
                    }

                    string Title(string name, int level)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(name);
                        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
                        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, 60);
                        return $"{name}, level {level}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.2.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: empty pouches",
                Prompt = """
                    Without looking back, write a program with `string[] belt = new string[3];`. Put `potion` in the first pouch and `rope` in the third, leaving the middle one null.

                    Write a method `string Describe(string item)` whose first line is ArgumentNullException.ThrowIfNull, and which gives back `A ITEM.`. Loop over the belt, printing each pouch's description, or catching ArgumentNullException to print `Empty pouch: `, its ParamName and ` was null`:

                    ```text
                    A potion.
                    Empty pouch: item was null
                    A rope.
                    ```
                    """,
                ExpectedOutput = "A potion.\nEmpty pouch: item was null\nA rope.",
                MustContain = ["new string[3]", "ArgumentNullException.ThrowIfNull(item)", "ex.ParamName"],
                MustNotContain = ["item was"],
                Hint = "The try and catch go inside the foreach, so one empty pouch doesn't stop the loop. The middle pouch is null because nothing was put in it.",
                Solution = """
                    string[] belt = new string[3];
                    belt[0] = "potion";
                    belt[2] = "rope";

                    foreach (string pouch in belt)
                    {
                        try
                        {
                            Console.WriteLine(Describe(pouch));
                        }
                        catch (ArgumentNullException ex)
                        {
                            Console.WriteLine($"Empty pouch: {ex.ParamName} was null");
                        }
                    }

                    string Describe(string item)
                    {
                        ArgumentNullException.ThrowIfNull(item);
                        return $"A {item}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "When no helper fits",
                Prompt = """
                    Heroes' names mustn't hold digits, and no helper checks that. After the blank-name check in Rename, add one by hand: if any character of the name is a digit, throw an ArgumentException with the message `A hero's name can't hold digits: NAME.` and the parameter's name from nameof. It should print:

                    ```text
                    You are now known as Ayla.
                    Refused: A hero's name can't hold digits: Ayla2. (Parameter 'name')
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Ayla2"];

                    foreach (string name in names)
                    {
                        try
                        {
                            Console.WriteLine(Rename(name));
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    string Rename(string name)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(name);
                        return $"You are now known as {name}.";
                    }
                    """,
                ExpectedOutput = "You are now known as Ayla.\nRefused: A hero's name can't hold digits: Ayla2. (Parameter 'name')",
                MustContain = ["nameof(name)", "throw new ArgumentException("],
                MustNotContain = ["\"name\"", "(Parameter"],
                Hint = "name.Any(char.IsDigit) is true when any character is a digit. ArgumentException takes the message first, then nameof(name); its Message adds the part in brackets.",
                Solution = """
                    string[] names = ["Ayla", "Ayla2"];

                    foreach (string name in names)
                    {
                        try
                        {
                            Console.WriteLine(Rename(name));
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    string Rename(string name)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(name);
                        if (name.Any(char.IsDigit))
                        {
                            throw new ArgumentException($"A hero's name can't hold digits: {name}.", nameof(name));
                        }

                        return $"You are now known as {name}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The shop's limits",
                Prompt = """
                    Write a method `string Buy(string item, int count)` that checks, with helpers, that the item isn't blank, that the count is more than 0, and that it's at most 20. Then it gives back `You buy ITEM xCOUNT.`

                    Loop over the orders `("torch", 4)`, `("", 2)`, `("rope", 0)` and `("arrow", 25)`. Catch ArgumentOutOfRangeException to print `Refused: PARAM was VALUE`, and, below it, ArgumentException to print `Refused: PARAM is blank`:

                    ```text
                    You buy torch x4.
                    Refused: item is blank
                    Refused: count was 0
                    Refused: count was 25
                    ```
                    """,
                ExpectedOutput = "You buy torch x4.\nRefused: item is blank\nRefused: count was 0\nRefused: count was 25",
                MustContain = ["ArgumentException.ThrowIfNullOrWhiteSpace(item)", "ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count)", "ArgumentOutOfRangeException.ThrowIfGreaterThan(count, 20)"],
                MustNotContain = ["count was", "item is blank"],
                Hint = "The derived class's catch block goes first: ArgumentOutOfRangeException, then ArgumentException. The other way round is CS0160.",
                Solution = """
                    (string Item, int Count)[] orders = [("torch", 4), ("", 2), ("rope", 0), ("arrow", 25)];

                    foreach ((string item, int count) in orders)
                    {
                        try
                        {
                            Console.WriteLine(Buy(item, count));
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} is blank");
                        }
                    }

                    string Buy(string item, int count)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(item);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
                        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, 20);
                        return $"You buy {item} x{count}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Shares that can't go wrong",
                Prompt = """
                    Write a method `int Share(int gold, int people)` with two preconditions, each checked with a helper: gold isn't negative, and people is more than 0. Then it gives back gold / people.

                    Try `Share(90, 3)`, `Share(90, 0)` and `Share(-10, 2)`, each in its own turn of a loop over tuples, printing the share, or catching the exception to print `Refused: PARAM was VALUE`:

                    ```text
                    30
                    Refused: people was 0
                    Refused: gold was -10
                    ```
                    """,
                ExpectedOutput = "30\nRefused: people was 0\nRefused: gold was -10",
                MustContain = ["ArgumentOutOfRangeException.ThrowIfNegative(gold)", "ArgumentOutOfRangeException.ThrowIfNegativeOrZero(people)"],
                MustNotContain = ["people was", "gold was"],
                Hint = "ThrowIfNegative allows 0, which is right for gold. ThrowIfNegativeOrZero refuses 0, which is right for people: a share among no one would divide by 0.",
                Solution = """
                    (int Gold, int People)[] splits = [(90, 3), (90, 0), (-10, 2)];

                    foreach ((int gold, int people) in splits)
                    {
                        try
                        {
                            Console.WriteLine(Share(gold, people));
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                        }
                    }

                    int Share(int gold, int people)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(gold);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(people);
                        return gold / people;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The forge's checks",
                Prompt = """
                    The smith tempers weapons. Write a method `string Temper(string weapon, int heat, int blows)` with three preconditions, checked with helpers in this order: the weapon's name isn't blank; the heat is from 600 to 1200 degrees; there's at least one blow. Then it gives back `The WEAPON is tempered at HEAT degrees with BLOWS blows.`

                    Loop over six orders: `("sword", 900, 40)`, `("axe", 500, 30)`, `("", 900, 20)`, `("dagger", 1300, 10)`, `("spear", 800, 0)` and `("mace", 1200, 25)`. Print each result, or `Refused: PARAM was VALUE` for a number out of range, or `Refused: PARAM is blank` for a blank name. Count the ones that worked, and finish with `Tempered N of 6.`:

                    ```text
                    The sword is tempered at 900 degrees with 40 blows.
                    Refused: heat was 500
                    Refused: weapon is blank
                    Refused: heat was 1300
                    Refused: blows was 0
                    The mace is tempered at 1200 degrees with 25 blows.
                    Tempered 2 of 6.
                    ```
                    """,
                ExpectedOutput = "The sword is tempered at 900 degrees with 40 blows.\nRefused: heat was 500\nRefused: weapon is blank\nRefused: heat was 1300\nRefused: blows was 0\nThe mace is tempered at 1200 degrees with 25 blows.\nTempered 2 of 6.",
                MustContain = ["string Temper(string weapon, int heat, int blows)", "ThrowIfNullOrWhiteSpace(weapon)", "ThrowIfLessThan(heat, 600)", "ThrowIfGreaterThan(heat, 1200)", "ThrowIfNegativeOrZero(blows)", "orders.Length"],
                MustNotContain = ["Tempered 2", "was 500"],
                Hint = "Add 1 to a counter on the line after the result is printed, inside the try: if Temper throws, that line is skipped. The last line uses the counter and orders.Length.",
                Solution = """
                    (string Weapon, int Heat, int Blows)[] orders =
                    [
                        ("sword", 900, 40),
                        ("axe", 500, 30),
                        ("", 900, 20),
                        ("dagger", 1300, 10),
                        ("spear", 800, 0),
                        ("mace", 1200, 25),
                    ];

                    int tempered = 0;
                    foreach ((string weapon, int heat, int blows) in orders)
                    {
                        try
                        {
                            Console.WriteLine(Temper(weapon, heat, blows));
                            tempered++;
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} is blank");
                        }
                    }

                    Console.WriteLine($"Tempered {tempered} of {orders.Length}.");

                    string Temper(string weapon, int heat, int blows)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(weapon);
                        ArgumentOutOfRangeException.ThrowIfLessThan(heat, 600);
                        ArgumentOutOfRangeException.ThrowIfGreaterThan(heat, 1200);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(blows);
                        return $"The {weapon} is tempered at {heat} degrees with {blows} blows.";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.2.2.d1",
                Prompt = """
                    This doesn't compile: **CS0117**, 'ArgumentException' does not contain a definition for 'ThrowIfNegative'. Fix the check so it prints:

                    ```text
                    You sell the lantern for 12 gold.
                    Refused: price was -3
                    ```
                    """,
                BrokenCode = """
                    int[] prices = [12, -3];

                    foreach (int price in prices)
                    {
                        try
                        {
                            Console.WriteLine(Sell("lantern", price));
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                        }
                    }

                    string Sell(string item, int price)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(item);
                        ArgumentException.ThrowIfNegative(price);
                        return $"You sell the {item} for {price} gold.";
                    }
                    """,
                ExpectedOutput = "You sell the lantern for 12 gold.\nRefused: price was -3",
                Hint = "Number checks belong to the exception that's thrown for a number out of range.",
                Solution = """
                    int[] prices = [12, -3];

                    foreach (int price in prices)
                    {
                        try
                        {
                            Console.WriteLine(Sell("lantern", price));
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                        }
                    }

                    string Sell(string item, int price)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(item);
                        ArgumentOutOfRangeException.ThrowIfNegative(price);
                        return $"You sell the {item} for {price} gold.";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.2.2.d2",
                Prompt = """
                    The captain can hire at most 5 guards, but this prints `Refused: 5 was 5`, then hires 5 and 9 guards. Fix the check so it prints:

                    ```text
                    You hire 2 guards.
                    You hire 5 guards.
                    Refused: count was 9
                    ```
                    """,
                BrokenCode = """
                    int[] counts = [2, 5, 9];

                    foreach (int count in counts)
                    {
                        try
                        {
                            Console.WriteLine(Hire(count));
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                        }
                    }

                    string Hire(int count)
                    {
                        ArgumentOutOfRangeException.ThrowIfGreaterThan(5, count);
                        return $"You hire {count} guards.";
                    }
                    """,
                ExpectedOutput = "You hire 2 guards.\nYou hire 5 guards.\nRefused: count was 9",
                Hint = "Read the report: the parameter's name came out as 5. The helper checks its first argument against its second.",
                Solution = """
                    int[] counts = [2, 5, 9];

                    foreach (int count in counts)
                    {
                        try
                        {
                            Console.WriteLine(Hire(count));
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                        }
                    }

                    string Hire(int count)
                    {
                        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, 5);
                        return $"You hire {count} guards.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a precondition?",
                null,
                ["Something that must be true before a method runs, such as a parameter not being null", "The first line of every method", "A condition in an if statement", "Something a method promises about its return value"],
                0,
                "A precondition is what a method needs from its caller. When one is broken, the bug is in the caller, so the method stops straight away."),
            new QuizQuestion(
                "What does this line do when damage is 4?",
                "ArgumentOutOfRangeException.ThrowIfNegative(damage);",
                ["Nothing: 4 isn't negative, so the method carries on", "Throws, because damage was checked", "Gives back true", "Turns damage into 0"],
                0,
                "The helpers only throw when the rule is broken. When the value is fine, they do nothing at all."),
            new QuizQuestion(
                "Which helper suits a hero's name?",
                null,
                ["ArgumentException.ThrowIfNullOrWhiteSpace", "ArgumentException.ThrowIfNullOrEmpty", "ArgumentNullException.ThrowIfNull", "ArgumentOutOfRangeException.ThrowIfZero"],
                0,
                "A name of only spaces is as blank as an empty one. ThrowIfNullOrWhiteSpace refuses null, empty and all-space names; ThrowIfNullOrEmpty lets spaces through."),
            new QuizQuestion(
                "Where does ParamName get the parameter's name, when you only pass the value?",
                "ArgumentOutOfRangeException.ThrowIfNegative(gold);",
                ["The compiler fills it in with the text you wrote in the brackets", "The helper reads it from the variable at run time", "It's always the word value", "From the method's name"],
                0,
                "The helper's last parameter is marked with CallerArgumentExpression, so the compiler passes the argument's text, gold, for you."),
            new QuizQuestion(
                "Which one catch block catches a failed ThrowIfNull, ThrowIfNullOrWhiteSpace or ThrowIfNegative?",
                null,
                ["catch (ArgumentException)", "catch (ArgumentNullException)", "catch (ArgumentOutOfRangeException)", "catch (InvalidOperationException)"],
                0,
                "ArgumentNullException and ArgumentOutOfRangeException are both derived from ArgumentException, so catching the base class catches all three."),
        ],
        RecapCards =
        [
            new RecapCard("4.2.2.c1", "What is a precondition, and whose bug is it when one is broken?", "Something that must be true before a method runs, such as a count of at least 1. Breaking one is a bug in the caller."),
            new RecapCard("4.2.2.c2", "Which class holds each kind of argument check?", "ArgumentNullException.ThrowIfNull for null; ArgumentException.ThrowIfNullOrWhiteSpace for text; ArgumentOutOfRangeException.ThrowIfNegative, ThrowIfGreaterThan and the rest for numbers."),
            new RecapCard("4.2.2.c3", "What do ParamName and ActualValue hold?", "ParamName, on every ArgumentException, is the parameter's name. ActualValue, on ArgumentOutOfRangeException, is the value that broke the rule."),
            new RecapCard("4.2.2.c4", "What does nameof(name) give, and why use it?", "The text \"name\", worked out by the compiler. If the parameter is renamed and the nameof isn't, it won't compile, so the name can't go out of date."),
        ],
    };

    private static LessonContent ObjectsThatRefuseBadValues() => new()
    {
        LessonId = "4.2.3",
        Concept = """
            Units 2.2 to 2.4 gave objects rules that are always true, their **invariants** (lesson 2.2.3), and kept them by clamping, tidying or ignoring nonsense, because there was no way yet to say no out loud. Now there is. An object can refuse bad values at every way in: its constructor checks each argument before setting anything, a setter throws for a value that can only be a bug, and a method checks its parameters before changing anything. Then the object is valid from the moment `new` hands it back, and it stays valid, so no code that uses it ever has to check it again.

            **Why you'd want it.** A weapon made with -3 damage gets passed all over the game: to the shop, the bag, the combat code, the save. If a weapon could be wrong, every one of those would need its own check, and one day one would forget. If a weapon can't be wrong, none of them needs a check at all.

            Think of a walled town with one gate and a guard. Everyone inside was checked at the gate, so nobody inside has to ask for papers again.

            **The smallest program:**

            ```
            Weapon sword = new Weapon("Iron sword", 12, 40);
            Console.WriteLine(sword.Describe());

            try
            {
                Weapon axe = new Weapon("Rusty axe", -3, 10);
                Console.WriteLine(axe.Describe());
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"No weapon made: {ex.ParamName} was {ex.ActualValue}.");
            }

            class Weapon
            {
                public Weapon(string name, int damage, int price)
                {
                    ArgumentException.ThrowIfNullOrWhiteSpace(name);
                    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);
                    ArgumentOutOfRangeException.ThrowIfNegative(price);

                    Name = name;
                    Damage = damage;
                    Price = price;
                }

                public string Name { get; }
                public int Damage { get; }
                public int Price { get; }

                public string Describe() => $"{Name}: {Damage} damage, {Price} gold";
            }
            ```

            ```text
            Iron sword: 12 damage, 40 gold
            No weapon made: damage was -3.
            ```

            **Piece by piece:**

            - The constructor's first three lines are its preconditions (lesson 4.2.2), checked before any property is set.
            - The axe's damage is -3, so ThrowIfNegativeOrZero throws, and `new` never gives back an object (lesson 4.1.6). There's no broken axe anywhere for other code to meet.
            - Name, Damage and Price have only a get, so nothing can change them later. A weapon stays exactly as it was checked.
            - Describe needs no checks: every weapon that exists is a good one.

            **Setters that refuse.** When a property can change, its setter is the gate (lesson 2.3.7), and it can check with the same helpers:

            ```
            private int _durability = MaxDurability;

            public int Durability
            {
                get => _durability;
                set
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(value);
                    ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxDurability);
                    _durability = value;
                }
            }
            ```

            In a setter, the new value is the parameter called value (lesson 2.3.2), so `value` is the ParamName in the report.

            **Clamp or refuse?** Lesson 2.3.7's setters chose between clamping, tidying and ignoring nonsense. Keep clamping for what happens in normal play: a hit bigger than the health that's left, a potion that heals past the maximum. Swap ignoring nonsense for refusing it: a value that can only come from a bug should stop the program, not be quietly dropped. And a setter still can't say whether a change worked, so a change that can fail in normal play, such as spending gold you may not have, still belongs in a method that returns bool.

            **The rules:**

            1. A constructor checks every argument before it sets anything.
            2. A setter that guards a rule throws for values that can only be bugs.
            3. A method checks its parameters, and changes nothing until every check has passed.
            4. Clamp what's normal play; refuse what can only be a bug.
            5. Leave out setters nobody needs. Every way in is another gate to guard.
            6. Code that uses a finished object trusts it, and doesn't check it again.

            **Common mistakes:**

            - A method that changes one property, then fails the check on its next parameter, leaving the object half-changed. Check everything first.
            - A constructor that sets a backing field directly, so the setter's check never runs on the first value.
            - `public int Price { get; set; }` on a class with rules. Anyone can set anything, at any time.
            - A positional record for something with rules, such as `record Weapon(string Name, int Damage);`. Its properties are set straight from the arguments with no checks, so a broken weapon is easy to make.
            """,
        UnderTheHood = """
            **Why the constructor is the place.** `new` either hands back a whole object or throws and hands back nothing. So a constructor that checks is a promise: there's never a half-made object to find. A method that throws part-way through can't promise that by itself, which is why it checks everything before it changes anything.

            **Object initializers.** An init accessor (lesson 2.3.5) can check too, with the same helpers. If it throws in the middle of an object initializer, the object is never stored in the variable, just as when a constructor throws.

            **Records with rules.** A positional record's properties are filled straight from its parameters. When a record has rules, give it a constructor and properties written out, as a class has, and check in the constructor.

            **Unity's scripts.** Unity makes its script objects itself and never hands their constructors any arguments, which is why Part 5 checks script values in other places (unit 5.4 explains). Emberfall's rules live in plain C# classes, and those use constructors exactly like these.
            """,
        Examples =
        [
            new WorkedExample(
                "A weapon can't be made wrong",
                """
                Weapon sword = new Weapon("Iron sword", 12, 40);
                Console.WriteLine(sword.Describe());

                try
                {
                    Weapon axe = new Weapon("Rusty axe", -3, 10);
                    Console.WriteLine(axe.Describe());
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"No weapon made: {ex.ParamName} was {ex.ActualValue}.");
                }

                class Weapon
                {
                    public Weapon(string name, int damage, int price)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(name);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);
                        ArgumentOutOfRangeException.ThrowIfNegative(price);

                        Name = name;
                        Damage = damage;
                        Price = price;
                    }

                    public string Name { get; }
                    public int Damage { get; }
                    public int Price { get; }

                    public string Describe() => $"{Name}: {Damage} damage, {Price} gold";
                }
                """,
                """
                This prints:

                ```text
                Iron sword: 12 damage, 40 gold
                No weapon made: damage was -3.
                ```

                The program from the Concept. The sword passes all three checks, so its properties are set and `new` hands it back. The axe fails the second check, so the constructor stops before setting anything, `new` hands back nothing, and the line that would describe the axe never runs.

                Price uses ThrowIfNegative, not ThrowIfNegativeOrZero: a free item, such as a quest reward, is fine, but a negative price never is.

                **Try this:** add `sword.Damage = 99;` after the first line. It doesn't compile: **CS0200**, because Damage has no setter. The only way to give a weapon its damage is through the checked constructor.
                """),
            new WorkedExample(
                "Clamp for play, refuse for bugs",
                """
                Sword sword = new Sword("longsword");
                sword.Use(15);
                sword.Use(15);
                sword.Repair(30);
                Console.WriteLine($"Durability: {sword.Durability}/{Sword.MaxDurability}");

                try
                {
                    sword.Durability = 99;
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                }

                try
                {
                    sword.Repair(-5);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                }

                class Sword
                {
                    public const int MaxDurability = 20;
                    private int _durability = MaxDurability;

                    public Sword(string name)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(name);
                        Name = name;
                    }

                    public string Name { get; }

                    public int Durability
                    {
                        get => _durability;
                        set
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(value);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxDurability);
                            _durability = value;
                        }
                    }

                    public void Use(int wear)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(wear);
                        Durability = Math.Max(0, Durability - wear);
                        Console.WriteLine($"The {Name} wears down to {Durability}.");
                    }

                    public void Repair(int points)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(points);
                        Durability = Math.Min(MaxDurability, Durability + points);
                        Console.WriteLine($"The {Name} is repaired to {Durability}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The longsword wears down to 5.
                The longsword wears down to 0.
                The longsword is repaired to 20.
                Durability: 20/20
                Refused: value was 99
                Refused: points was -5
                ```

                Wearing a sword out and repairing it past full are normal play, so Use and Repair clamp, and their new values always pass the setter's checks. Negative wear or repairs can only be bugs, so the methods refuse them on their first line. Both methods change Durability through its setter, never through the field, so the rule can't be skipped.

                Setting 99 straight into the property is a bug too, and the setter refuses it. Its ParamName is `value`, the setter's parameter. In a real game, Durability's setter would probably be private, since Use and Repair are the ways to change it; it's public here so you can watch it refuse.

                **Try this:** change Use's line to `Durability -= wear;`, with no clamp. The second Use now tries to set -10, and the setter throws: a check that guards the rule even when the class's own code slips.
                """),
            new WorkedExample(
                "A quest board that only holds good quests",
                """
                QuestBoard board = new QuestBoard();
                board.Post(new Quest("Wolves at the mill", 20, 3));
                board.Post(new Quest("The drowned bell", 45, 8));

                try
                {
                    board.Post(new Quest("", 10, 1));
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Not posted: {ex.ParamName}");
                }

                foreach (string line in board.Lines())
                {
                    Console.WriteLine(line);
                }

                class Quest
                {
                    public Quest(string title, int reward, int level)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(title);
                        ArgumentOutOfRangeException.ThrowIfNegative(reward);
                        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
                        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, 60);

                        Title = title;
                        Reward = reward;
                        Level = level;
                    }

                    public string Title { get; }
                    public int Reward { get; }
                    public int Level { get; }
                }

                class QuestBoard
                {
                    private readonly List<Quest> _quests = [];

                    public void Post(Quest quest)
                    {
                        ArgumentNullException.ThrowIfNull(quest);
                        _quests.Add(quest);
                    }

                    public IEnumerable<string> Lines() => _quests.Select(quest => $"{quest.Title} (level {quest.Level}): {quest.Reward} gold");
                }
                """,
                """
                This prints:

                ```text
                Not posted: title
                Wolves at the mill (level 3): 20 gold
                The drowned bell (level 8): 45 gold
                ```

                The blank quest never reaches the board. Its constructor throws while the argument for Post is being made, so Post is never even called.

                Look at what doesn't check. Lines reads every quest's title, level and reward, and trusts them all, because no quest can exist without passing its constructor's checks. QuestBoard only checks what it's handed: a quest, not null.

                **Try this:** post `new Quest("Dragon's hoard", 500, 75)`. Before you run it, work out which check stops it, and what ParamName will be.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                try
                {
                    Potion potion = new Potion("Ember draught", -10);
                    Console.WriteLine($"Made: {potion.Name}");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Refused: {ex.ParamName}");
                }

                class Potion
                {
                    public Potion(string name, int healing)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(name);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(healing);
                        Name = name;
                        Healing = healing;
                    }

                    public string Name { get; }
                    public int Healing { get; }
                }
                """,
                "What does this print?",
                ["Refused: healing", "Made: Ember draught", "Made: Ember draught, then Refused: healing", "Refused: name"],
                0,
                "The name passes, the healing doesn't, so the constructor throws and new gives back no potion. The Made line never runs."),
            new PredictQuestion(
                """
                Lantern lantern = new Lantern();
                try
                {
                    lantern.Oil = 15;
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"{ex.ParamName}: {ex.ActualValue}, oil still {lantern.Oil}");
                }

                class Lantern
                {
                    private int _oil = 4;

                    public int Oil
                    {
                        get => _oil;
                        set
                        {
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 10);
                            _oil = value;
                        }
                    }
                }
                """,
                "What does this print?",
                ["value: 15, oil still 4", "Oil: 15, oil still 4", "value: 15, oil still 15", "value: 10, oil still 4"],
                0,
                "Inside a setter the new value's parameter is called value, so that's the ParamName. The check throws before the field changes, so the oil is still 4."),
            new PredictQuestion(
                """
                Trader trader = new Trader();
                try
                {
                    trader.Trade(5, -2);
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("Refused.");
                }

                Console.WriteLine($"Gold {trader.Gold}, furs {trader.Furs}");

                class Trader
                {
                    public int Gold { get; private set; } = 10;
                    public int Furs { get; private set; } = 3;

                    public void Trade(int gold, int furs)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(gold);
                        Gold -= gold;
                        ArgumentOutOfRangeException.ThrowIfNegative(furs);
                        Furs += furs;
                    }
                }
                """,
                "What does this print?",
                ["Refused., then Gold 5, furs 3", "Refused., then Gold 10, furs 3", "Gold 5, furs 1", "Refused., then Gold 5, furs 1"],
                0,
                "The gold passes its check and is taken. Then the furs fail theirs, so the trade stops half-done: 5 gold gone and no furs. Both checks belong at the top, before anything changes."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.2.3.e1",
                Tier = ExerciseTier.Core,
                Title = "A potion that can't be wrong",
                Prompt = """
                    Write a class `Potion` with a constructor `public Potion(string name, int healing)` that checks, with helpers, that the name isn't blank and that the healing is more than 0, before setting anything. Give it get-only properties `Name` and `Healing`, and a method `Describe()` that gives back `NAME heals N.`

                    Make an `Ember draught` that heals 20 and print its description. Then, in a try block, make a `Mud` potion that heals 0, catching the exception to print `No potion made: PARAM was VALUE`:

                    ```text
                    Ember draught heals 20.
                    No potion made: healing was 0
                    ```
                    """,
                ExpectedOutput = "Ember draught heals 20.\nNo potion made: healing was 0",
                MustContain = ["class Potion", "public Potion(string name, int healing)", "ThrowIfNullOrWhiteSpace(name)", "ThrowIfNegativeOrZero(healing)"],
                MustNotContain = ["healing was", "set;"],
                Hint = "Two helper lines at the top of the constructor, then the two properties are set. Get-only properties, { get; }, can still be set in the constructor.",
                Solution = """
                    Potion draught = new Potion("Ember draught", 20);
                    Console.WriteLine(draught.Describe());

                    try
                    {
                        Potion mud = new Potion("Mud", 0);
                        Console.WriteLine(mud.Describe());
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"No potion made: {ex.ParamName} was {ex.ActualValue}");
                    }

                    class Potion
                    {
                        public Potion(string name, int healing)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(healing);

                            Name = name;
                            Healing = healing;
                        }

                        public string Name { get; }
                        public int Healing { get; }

                        public string Describe() => $"{Name} heals {Healing}.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Refuse, don't clamp",
                Prompt = """
                    Shield's constructor quietly turns negative armour into 0, so a cracked shield with armour -4 is made anyway, and whatever bug asked for it is never found. Make the constructor refuse negative armour with a helper instead, before setting anything, so it prints:

                    ```text
                    Oak shield: armour 6
                    No shield made: armour was -4
                    ```
                    """,
                StarterCode = """
                    try
                    {
                        Shield oak = new Shield("Oak shield", 6);
                        Console.WriteLine(oak.Describe());
                        Shield cracked = new Shield("Cracked shield", -4);
                        Console.WriteLine(cracked.Describe());
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"No shield made: {ex.ParamName} was {ex.ActualValue}");
                    }

                    class Shield
                    {
                        public Shield(string name, int armour)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            Name = name;
                            Armour = Math.Max(0, armour);
                        }

                        public string Name { get; }
                        public int Armour { get; }

                        public string Describe() => $"{Name}: armour {Armour}";
                    }
                    """,
                ExpectedOutput = "Oak shield: armour 6\nNo shield made: armour was -4",
                MustContain = ["ArgumentOutOfRangeException.ThrowIfNegative(armour)"],
                MustNotContain = ["Math.Max(0, armour)"],
                Hint = "Put the armour check with the name check, at the top of the constructor. Then set Armour to armour as it is.",
                Solution = """
                    try
                    {
                        Shield oak = new Shield("Oak shield", 6);
                        Console.WriteLine(oak.Describe());
                        Shield cracked = new Shield("Cracked shield", -4);
                        Console.WriteLine(cracked.Describe());
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"No shield made: {ex.ParamName} was {ex.ActualValue}");
                    }

                    class Shield
                    {
                        public Shield(string name, int armour)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            Name = name;
                            Armour = armour;
                        }

                        public string Name { get; }
                        public int Armour { get; }

                        public string Describe() => $"{Name}: armour {Armour}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A lantern's oil",
                Prompt = """
                    Write a class `Lantern` with:

                    - `public const int MaxOil = 10;` and a field `private int _oil = 5;`
                    - a property `public int Oil` whose setter refuses values below 0 or above MaxOil, with helpers;
                    - a method `void Burn(int hours)`, which refuses negative hours, then lowers Oil by hours, never below 0. Burning the lantern dry is normal play: it just goes out.

                    Burn 3 hours and print the oil, then burn 4 more and print it again. Then set Oil to 12 in a try block, catching the exception to print `Refused: PARAM was VALUE`. Last, set Oil to 10 and print it:

                    ```text
                    Oil 2/10
                    Oil 0/10
                    Refused: value was 12
                    Oil 10/10
                    ```
                    """,
                ExpectedOutput = "Oil 2/10\nOil 0/10\nRefused: value was 12\nOil 10/10",
                MustContain = ["class Lantern", "public int Oil", "ThrowIfGreaterThan(value, MaxOil)", "void Burn(int hours)"],
                MustNotContain = ["value was", "Oil 2/10"],
                Hint = "The setter checks value with ThrowIfNegative and ThrowIfGreaterThan, then stores it in _oil. Burn sets Oil, not _oil, with Math.Max(0, Oil - hours).",
                Solution = """
                    Lantern lantern = new Lantern();
                    lantern.Burn(3);
                    Console.WriteLine($"Oil {lantern.Oil}/{Lantern.MaxOil}");
                    lantern.Burn(4);
                    Console.WriteLine($"Oil {lantern.Oil}/{Lantern.MaxOil}");

                    try
                    {
                        lantern.Oil = 12;
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                    }

                    lantern.Oil = 10;
                    Console.WriteLine($"Oil {lantern.Oil}/{Lantern.MaxOil}");

                    class Lantern
                    {
                        public const int MaxOil = 10;
                        private int _oil = 5;

                        public int Oil
                        {
                            get => _oil;
                            set
                            {
                                ArgumentOutOfRangeException.ThrowIfNegative(value);
                                ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxOil);
                                _oil = value;
                            }
                        }

                        public void Burn(int hours)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(hours);
                            Oil = Math.Max(0, Oil - hours);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Check everything first",
                Prompt = """
                    Trade checks the gold, takes it, and only then checks the furs. A trade with -2 furs takes the 5 gold and then refuses, so the trader is left 5 gold poorer for nothing. Move the checks so nothing changes until both have passed. It should print:

                    ```text
                    You pay 4 gold for 2 furs.
                    Refused: furs was -2
                    Gold 6, furs 5
                    ```
                    """,
                StarterCode = """
                    Trader trader = new Trader();
                    trader.Trade(4, 2);

                    try
                    {
                        trader.Trade(5, -2);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                    }

                    Console.WriteLine($"Gold {trader.Gold}, furs {trader.Furs}");

                    class Trader
                    {
                        public int Gold { get; private set; } = 10;
                        public int Furs { get; private set; } = 3;

                        public void Trade(int gold, int furs)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(gold);
                            Gold -= gold;
                            ArgumentOutOfRangeException.ThrowIfNegative(furs);
                            Furs += furs;
                            Console.WriteLine($"You pay {gold} gold for {furs} furs.");
                        }
                    }
                    """,
                ExpectedOutput = "You pay 4 gold for 2 furs.\nRefused: furs was -2\nGold 6, furs 5",
                MustContain = ["ArgumentOutOfRangeException.ThrowIfNegative(furs)"],
                Hint = "Both helper lines go at the top of Trade, one after the other. The two lines that change Gold and Furs come after them.",
                Solution = """
                    Trader trader = new Trader();
                    trader.Trade(4, 2);

                    try
                    {
                        trader.Trade(5, -2);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                    }

                    Console.WriteLine($"Gold {trader.Gold}, furs {trader.Furs}");

                    class Trader
                    {
                        public int Gold { get; private set; } = 10;
                        public int Furs { get; private set; } = 3;

                        public void Trade(int gold, int furs)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(gold);
                            ArgumentOutOfRangeException.ThrowIfNegative(furs);
                            Gold -= gold;
                            Furs += furs;
                            Console.WriteLine($"You pay {gold} gold for {furs} furs.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a loyal companion",
                Prompt = """
                    Without looking back, write a class `Companion` with:

                    - a constructor that takes a name, refuses a blank one with a helper, and sets a get-only `Name`;
                    - a property `public int Loyalty`, starting at 50, whose setter refuses values below 0 or above 100;
                    - a method `void Praise(int amount)`, which refuses negative amounts, then raises Loyalty by amount, never above 100: praise past the top is normal play.

                    Make a companion called `Wren`. Praise her by 30, then by 40, printing her loyalty after each. Then, each in its own try block, praise her by -5, and make a companion called `" "` (a single space). Catch ArgumentOutOfRangeException to print `Refused: PARAM was VALUE`, and ArgumentException to print `Refused: PARAM`:

                    ```text
                    Wren's loyalty: 80
                    Wren's loyalty: 100
                    Refused: amount was -5
                    Refused: name
                    ```
                    """,
                ExpectedOutput = "Wren's loyalty: 80\nWren's loyalty: 100\nRefused: amount was -5\nRefused: name",
                MustContain = ["class Companion", "public int Loyalty", "void Praise(int amount)", "ThrowIfNullOrWhiteSpace(name)"],
                MustNotContain = ["loyalty: 80", "was -5"],
                Hint = "Loyalty needs a backing field, private int _loyalty = 50;, and a setter with two helper checks. Praise sets Loyalty with Math.Min(100, Loyalty + amount), so the setter's checks guard it too.",
                Solution = """
                    Companion wren = new Companion("Wren");
                    wren.Praise(30);
                    Console.WriteLine($"{wren.Name}'s loyalty: {wren.Loyalty}");
                    wren.Praise(40);
                    Console.WriteLine($"{wren.Name}'s loyalty: {wren.Loyalty}");

                    try
                    {
                        wren.Praise(-5);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                    }

                    try
                    {
                        Companion nobody = new Companion(" ");
                        Console.WriteLine(nobody.Name);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ParamName}");
                    }

                    class Companion
                    {
                        private int _loyalty = 50;

                        public Companion(string name)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            Name = name;
                        }

                        public string Name { get; }

                        public int Loyalty
                        {
                            get => _loyalty;
                            set
                            {
                                ArgumentOutOfRangeException.ThrowIfNegative(value);
                                ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 100);
                                _loyalty = value;
                            }
                        }

                        public void Praise(int amount)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(amount);
                            Loyalty = Math.Min(100, Loyalty + amount);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Checked in an initializer",
                Prompt = """
                    The smith's recipes are made with object initializers. Write a class `Recipe` with two required properties whose init accessors check what they're given:

                    - `public required string Name`, which refuses a blank name;
                    - `public required int Iron`, which refuses less than 1.

                    Each keeps its value in a private readonly field: `_name`, starting as `""`, and `_iron`.

                    Make `new Recipe { Name = "Nails", Iron = 1 }` and print it as `Nails: 1 iron`. Then, in a try block, make an `Anvil` that needs 0 iron, catching the exception to print `No recipe: PARAM was VALUE`:

                    ```text
                    Nails: 1 iron
                    No recipe: value was 0
                    ```
                    """,
                ExpectedOutput = "Nails: 1 iron\nNo recipe: value was 0",
                MustContain = ["class Recipe", "public required string Name", "public required int Iron", "init"],
                MustNotContain = ["value was", "set;"],
                Hint = "An init accessor is written like a setter, with init in place of set, and its parameter is called value too. It may set a readonly field.",
                Solution = """
                    Recipe nails = new Recipe { Name = "Nails", Iron = 1 };
                    Console.WriteLine($"{nails.Name}: {nails.Iron} iron");

                    try
                    {
                        Recipe anvil = new Recipe { Name = "Anvil", Iron = 0 };
                        Console.WriteLine($"{anvil.Name}: {anvil.Iron} iron");
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"No recipe: {ex.ParamName} was {ex.ActualValue}");
                    }

                    class Recipe
                    {
                        private readonly string _name = "";
                        private readonly int _iron;

                        public required string Name
                        {
                            get => _name;
                            init
                            {
                                ArgumentException.ThrowIfNullOrWhiteSpace(value);
                                _name = value;
                            }
                        }

                        public required int Iron
                        {
                            get => _iron;
                            init
                            {
                                ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);
                                _iron = value;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A record that couldn't say no",
                Prompt = """
                    Mount is a positional record, so nothing checks its values, and an old mule with speed 0 is made without a murmur. Replace the record with a class `Mount` whose constructor refuses a blank name and a speed below 1, with helpers, and which has get-only `Name` and `Speed` properties. It should print:

                    ```text
                    Grey mare runs at speed 6.
                    No mount: speed was 0
                    ```
                    """,
                StarterCode = """
                    (string Name, int Speed)[] stable = [("Grey mare", 6), ("Old mule", 0)];

                    foreach ((string name, int speed) in stable)
                    {
                        try
                        {
                            Mount mount = new Mount(name, speed);
                            Console.WriteLine($"{mount.Name} runs at speed {mount.Speed}.");
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"No mount: {ex.ParamName} was {ex.ActualValue}");
                        }
                    }

                    record Mount(string Name, int Speed);
                    """,
                ExpectedOutput = "Grey mare runs at speed 6.\nNo mount: speed was 0",
                MustContain = ["class Mount", "ThrowIfNegativeOrZero(speed)"],
                MustNotContain = ["record Mount"],
                Hint = "The constructor's parameters are name and speed, so the report says speed. ThrowIfNegativeOrZero refuses anything below 1.",
                Solution = """
                    (string Name, int Speed)[] stable = [("Grey mare", 6), ("Old mule", 0)];

                    foreach ((string name, int speed) in stable)
                    {
                        try
                        {
                            Mount mount = new Mount(name, speed);
                            Console.WriteLine($"{mount.Name} runs at speed {mount.Speed}.");
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"No mount: {ex.ParamName} was {ex.ActualValue}");
                        }
                    }

                    class Mount
                    {
                        public Mount(string name, int speed)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(speed);
                            Name = name;
                            Speed = speed;
                        }

                        public string Name { get; }
                        public int Speed { get; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A hero who keeps every rule",
                Prompt = """
                    Write a class `Hero` with:

                    - a constructor `public Hero(string name, int maxHealth)` that refuses a blank name and a maxHealth below 1, then sets get-only `Name` and `MaxHealth`, and starts `Health` at MaxHealth;
                    - `Health`, a property only the class can set;
                    - `void TakeDamage(int damage)` and `void Heal(int amount)`, which each refuse a negative number first, then change Health, clamped between 0 and MaxHealth, because big hits and big potions are normal play;
                    - `string Status()`, giving back `NAME: HEALTH/MAX`.

                    Make Ayla with 40 health. Take 25 damage, heal 10, take 60 damage and heal 100, printing her status after each. Then put four bad calls in an `Action[]` of lambdas: TakeDamage(-3), Heal(-1), a Hero called `Bram` with 0 health, and a Hero with the name `""` and 30 health. Run each in a try block, catching ArgumentOutOfRangeException to print `Refused: PARAM was VALUE` and ArgumentException to print `Refused: PARAM is blank`. Finish with her status once more:

                    ```text
                    Ayla: 15/40
                    Ayla: 25/40
                    Ayla: 0/40
                    Ayla: 40/40
                    Refused: damage was -3
                    Refused: amount was -1
                    Refused: maxHealth was 0
                    Refused: name is blank
                    Ayla: 40/40
                    ```
                    """,
                ExpectedOutput = "Ayla: 15/40\nAyla: 25/40\nAyla: 0/40\nAyla: 40/40\nRefused: damage was -3\nRefused: amount was -1\nRefused: maxHealth was 0\nRefused: name is blank\nAyla: 40/40",
                MustContain = ["class Hero", "public Hero(string name, int maxHealth)", "void TakeDamage(int damage)", "void Heal(int amount)", "Action[]"],
                MustNotContain = ["15/40", "was -3"],
                Hint = "A lambda such as () => ayla.Heal(-1) goes in the Action[], and bug() runs it inside the try. The ArgumentOutOfRangeException catch block goes above the ArgumentException one.",
                Solution = """
                    Hero ayla = new Hero("Ayla", 40);
                    ayla.TakeDamage(25);
                    Console.WriteLine(ayla.Status());
                    ayla.Heal(10);
                    Console.WriteLine(ayla.Status());
                    ayla.TakeDamage(60);
                    Console.WriteLine(ayla.Status());
                    ayla.Heal(100);
                    Console.WriteLine(ayla.Status());

                    Action[] bugs =
                    [
                        () => ayla.TakeDamage(-3),
                        () => ayla.Heal(-1),
                        () => new Hero("Bram", 0),
                        () => new Hero("", 30),
                    ];

                    foreach (Action bug in bugs)
                    {
                        try
                        {
                            bug();
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Refused: {ex.ParamName} is blank");
                        }
                    }

                    Console.WriteLine(ayla.Status());

                    class Hero
                    {
                        public Hero(string name, int maxHealth)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxHealth);
                            Name = name;
                            MaxHealth = maxHealth;
                            Health = maxHealth;
                        }

                        public string Name { get; }
                        public int MaxHealth { get; }
                        public int Health { get; private set; }

                        public void TakeDamage(int damage)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(damage);
                            Health = Math.Max(0, Health - damage);
                        }

                        public void Heal(int amount)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(amount);
                            Health = Math.Min(MaxHealth, Health + amount);
                        }

                        public string Status() => $"{Name}: {Health}/{MaxHealth}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.2.3.d1",
                Prompt = """
                    A torch burns for at most 8 hours, but this makes one with 30 and prints `Torch made with 30 hours.`. Hours' setter checks correctly; the constructor goes round it. Fix the constructor, so it prints:

                    ```text
                    No torch: value was 30
                    ```
                    """,
                BrokenCode = """
                    try
                    {
                        Torch torch = new Torch(30);
                        Console.WriteLine($"Torch made with {torch.Hours} hours.");
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"No torch: {ex.ParamName} was {ex.ActualValue}");
                    }

                    class Torch
                    {
                        public const int MaxHours = 8;
                        private int _hours;

                        public Torch(int hours)
                        {
                            _hours = hours;
                        }

                        public int Hours
                        {
                            get => _hours;
                            set
                            {
                                ArgumentOutOfRangeException.ThrowIfNegative(value);
                                ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxHours);
                                _hours = value;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "No torch: value was 30",
                Hint = "The constructor writes to the field, so the setter never sees the first value. Set the property instead.",
                Solution = """
                    try
                    {
                        Torch torch = new Torch(30);
                        Console.WriteLine($"Torch made with {torch.Hours} hours.");
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"No torch: {ex.ParamName} was {ex.ActualValue}");
                    }

                    class Torch
                    {
                        public const int MaxHours = 8;
                        private int _hours;

                        public Torch(int hours)
                        {
                            Hours = hours;
                        }

                        public int Hours
                        {
                            get => _hours;
                            set
                            {
                                ArgumentOutOfRangeException.ThrowIfNegative(value);
                                ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxHours);
                                _hours = value;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A constructor's check throws. What does new give back?",
                null,
                ["Nothing: the exception travels back instead, so no object exists", "An object with default values", "An object with the values that passed", "null"],
                0,
                "A constructor that throws never finishes, so new never hands back an object. That's what makes the constructor the place to refuse bad values."),
            new QuizQuestion(
                "A setter's ThrowIfNegative(value) fails. What is the exception's ParamName?",
                null,
                ["value", "The property's name", "The field's name", "null"],
                0,
                "Inside a setter, the new value is the parameter called value, and the helper names what's in its brackets."),
            new QuizQuestion(
                "Why can code that uses a Weapon skip checking its damage?",
                null,
                ["The constructor refused bad damage, and nothing can change it afterwards", "Because Weapon is a class", "Because ints can't be negative", "It can't: every use should check again"],
                0,
                "An object that checks every way in can't hold a bad value, so code using it can trust it. That's the point of refusing at the gate."),
            new QuizQuestion(
                "A potion heals past the hero's maximum health. What should Heal do?",
                null,
                ["Clamp at the maximum: overhealing is normal play", "Throw an ArgumentOutOfRangeException", "Ignore the potion", "Raise the maximum"],
                0,
                "Big potions happen in play, so clamping is right. Refusing is for values that can only come from bugs, such as negative healing."),
            new QuizQuestion(
                "What's the trouble with record Weapon(string Name, int Damage); for a weapon with rules?",
                null,
                ["Its properties are set straight from the arguments, so nothing checks them", "Records can't hold ints", "Records can't be passed to methods", "Nothing: records check their values"],
                0,
                "A positional record has no code of yours between the arguments and the properties. For rules, write a constructor that checks."),
        ],
        RecapCards =
        [
            new RecapCard("4.2.3.c1", "How does an object refuse bad values?", "Its constructor checks every argument before setting anything, its setters throw for values that can only be bugs, and its methods check their parameters before changing anything."),
            new RecapCard("4.2.3.c2", "Clamp or refuse?", "Clamp what happens in normal play, such as a hit bigger than the health left. Refuse, with an exception, what can only come from a bug."),
            new RecapCard("4.2.3.c3", "Why must a method check all its parameters before changing anything?", "A check that fails part-way leaves the object half-changed. Checking first means a refused call changes nothing."),
            new RecapCard("4.2.3.c4", "What's the payoff of an object that refuses bad values?", "Once made, it's always valid, so no code that uses it ever needs to check it again."),
        ],
    };

    private static LessonContent CodeThatShouldNeverRun() => new()
    {
        LessonId = "4.2.4",
        Concept = """
            Some code can only run if the program has a bug: the `_` arm of a switch over your own record cases when every case already has an arm, or the `_` arm of a switch over an enum after every named value. That's **unreachable code**: if the program is right, it never runs. Since unit 2.18, arms like these have given back something like `"(a result nobody planned for)"`, because the compiler wants them there. That carries on with a made-up answer, which is exactly what lesson 4.2.1 says not to do. Now they can fail fast instead.

            .NET has an exception for exactly this: UnreachableException, which says that the program reached code that should have been impossible to reach.

            **Why you'd want it.** Say you add a new kind of attack, a critical hit, and forget one of the switches that describes attacks. With a made-up arm, the game prints `(an attack nobody planned for)` in the middle of a fight, and carries on. With an UnreachableException, the first time a critical hit reaches that switch, the program stops with a report that names the case it missed.

            Think of the alarm on a fire door. In normal use, nobody ever opens it. If it does open, a bell rings at once, because something has gone wrong.

            **The smallest program:**

            ```
            using System.Diagnostics;

            Console.WriteLine(Describe(new Hit(12)));
            Console.WriteLine(Describe(new Miss()));

            string Describe(Attack attack) => attack switch
            {
                Hit(var damage) => $"You hit for {damage}.",
                Miss => "You miss.",
                _ => throw new UnreachableException($"An attack nobody planned for: {attack}."),
            };

            abstract record Attack;
            sealed record Hit(int Damage) : Attack;
            sealed record Miss : Attack;
            ```

            ```text
            You hit for 12.
            You miss.
            ```

            **Piece by piece:**

            - `using System.Diagnostics;` goes at the top. UnreachableException lives in the System.Diagnostics namespace, which isn't one of Sharpen's implicit usings (lesson 1.18.6).
            - Hit and Miss each have an arm, so the `_` arm can only run if a kind of attack turns up that this switch doesn't know.
            - The `_` arm is a throw expression (lesson 4.1.6), so it doesn't need a value to give back.
            - The message includes the attack itself. A record prints its name and its properties, so a forgotten critical hit would show up as `Crit { Damage = 30 }`.

            **A forgotten case.** Add `sealed record Crit(int Damage) : Attack;`, call `Describe(new Crit(30))`, and the program crashes with:

            ```text
            UnreachableException: An attack nobody planned for: Crit { Damage = 30 }.
            ```

            That's the bug, found the first time it happens, with the case it missed.

            **Enums too.** A cast can make an enum value with no name (lesson 1.16.2), which is why an enum switch needs a `_` arm even when every name has one (lesson 2.17.8). That arm is unreachable code too:

            ```
            string Weakness(Element element) => element switch
            {
                Element.Fire => "frost",
                Element.Frost => "fire",
                Element.Storm => "stone",
                _ => throw new UnreachableException($"An element nobody planned for: {element}."),
            };
            ```

            A switch statement does the same in its default section: `default:` and then the throw.

            **Only for what can't happen.** Use it where reaching the line means your own code is wrong. Never use it for what comes from outside the program: the player can type anything, so an unknown command is normal play, and it gets a message. And don't catch UnreachableException to carry on: it's a report of a bug, for the handler that lesson 4.2.7 puts around the whole program.

            **The rules:**

            1. Give the `_` arm of a switch over your own cases, or over an enum, a throw of UnreachableException.
            2. Put the value in the message, so the report says which case was missed.
            3. Add `using System.Diagnostics;` at the top.
            4. Use it only where reaching the line can only be a bug.
            5. Never catch it to carry on.

            **Common mistakes:**

            - Leaving out the using: **CS0246**, the type or namespace name 'UnreachableException' could not be found.
            - An arm that makes up an answer, such as `_ => ""` or `_ => 0`. The forgotten case carries on, wrong and quiet.
            - Throwing UnreachableException for the player's typing or a file's contents, which really can be anything.
            - Leaving the `_` arm out. You get warning CS8509 (CS8524 for an enum), and at a gap the program stops with a SwitchExpressionException, with no message of yours saying what that switch expected.
            """,
        UnderTheHood = """
            **Two kinds of unreachable.** The compiler can prove that some code never runs, such as a line straight after a return, and warns with **CS0162**, Unreachable code detected (lesson 4.1.6). Delete that code: it does nothing. This lesson is about code the compiler can't prove unreachable, but you can, because it only runs if there's a bug. Keep that code, and make it throw.

            **Why not InvalidOperationException?** That one means an object can't do something right now, such as drinking from an empty flask: something a caller can cause in normal use. UnreachableException says the program itself is wrong. It's derived straight from Exception, and it's sealed (lesson 2.8.8), so nothing can be derived from it.

            **Since .NET 7.** UnreachableException arrived in .NET 7. Older code throws an InvalidOperationException, or an exception of its own, in arms like these, and you'll still meet it.

            **The same in Unity.** Emberfall's rules switch over its own cases and enums all the time, and these arms work in Unity exactly as they do here.
            """,
        Examples =
        [
            new WorkedExample(
                "An arm that rings the alarm",
                """
                using System.Diagnostics;

                Console.WriteLine(Describe(new Hit(12)));
                Console.WriteLine(Describe(new Miss()));

                string Describe(Attack attack) => attack switch
                {
                    Hit(var damage) => $"You hit for {damage}.",
                    Miss => "You miss.",
                    _ => throw new UnreachableException($"An attack nobody planned for: {attack}."),
                };

                abstract record Attack;
                sealed record Hit(int Damage) : Attack;
                sealed record Miss : Attack;
                """,
                """
                This prints:

                ```text
                You hit for 12.
                You miss.
                ```

                The program from the Concept. Every attack it makes has an arm, so the `_` arm never runs, and the output is just what you'd expect. The difference only shows on the day something goes wrong.

                `Miss` on its own in an arm is a type pattern (lesson 2.9.4): it matches any Miss, and Miss has no data to take out.

                **Try this:** add `sealed record Crit(int Damage) : Attack;` at the bottom and `Console.WriteLine(Describe(new Crit(30)));` after the other two lines. Run it, and read the crash report: it names the switch's message and the case, `Crit { Damage = 30 }`. Then add an arm for it, `Crit(var damage) => $"A critical hit for {damage}!",`, above the `_`.
                """),
            new WorkedExample(
                "Enums and switch statements",
                """
                using System.Diagnostics;

                Element[] elements = [Element.Fire, Element.Frost, Element.Storm];
                foreach (Element element in elements)
                {
                    Console.WriteLine($"{element}: weak to {Weakness(element)}, {Colour(element)} sparks");
                }

                string Weakness(Element element) => element switch
                {
                    Element.Fire => "frost",
                    Element.Frost => "fire",
                    Element.Storm => "stone",
                    _ => throw new UnreachableException($"An element nobody planned for: {element}."),
                };

                string Colour(Element element)
                {
                    switch (element)
                    {
                        case Element.Fire:
                            return "red";
                        case Element.Frost:
                            return "blue";
                        case Element.Storm:
                            return "white";
                        default:
                            throw new UnreachableException($"An element nobody planned for: {element}.");
                    }
                }

                enum Element
                {
                    Fire,
                    Frost,
                    Storm,
                }
                """,
                """
                This prints:

                ```text
                Fire: weak to frost, red sparks
                Frost: weak to fire, blue sparks
                Storm: weak to stone, white sparks
                ```

                Two switches over the same enum, one of each kind. Both name every element, and both end with a throw for anything else: the `_` arm in the switch expression, and the default section in the switch statement. A throw ends a switch section just as a return does, so the default needs no break.

                The only way to reach either throw is an Element with no name, which only a bug, such as a bad cast, could make.

                **Try this:** add `Console.WriteLine(Weakness((Element)7));` at the end. The crash report says `UnreachableException: An element nobody planned for: 7.`: an enum value with no name prints as its number.
                """),
            new WorkedExample(
                "Not for the player's typing",
                """
                using System.Diagnostics;

                string[] typed = ["north", "up", "west"];
                foreach (string text in typed)
                {
                    if (ReadDirection(text) is Direction direction)
                    {
                        Console.WriteLine($"You walk {text}, towards {Landmark(direction)}.");
                    }
                    else
                    {
                        Console.WriteLine($"'{text}' isn't a way you can go.");
                    }
                }

                Direction? ReadDirection(string text) => text switch
                {
                    "north" => Direction.North,
                    "east" => Direction.East,
                    "south" => Direction.South,
                    "west" => Direction.West,
                    _ => null,
                };

                string Landmark(Direction direction) => direction switch
                {
                    Direction.North => "the mountains",
                    Direction.East => "the sea",
                    Direction.South => "the old road",
                    Direction.West => "the forest",
                    _ => throw new UnreachableException($"A direction nobody planned for: {direction}."),
                };

                enum Direction
                {
                    North,
                    East,
                    South,
                    West,
                }
                """,
                """
                This prints:

                ```text
                You walk north, towards the mountains.
                'up' isn't a way you can go.
                You walk west, towards the forest.
                ```

                Two switches, two kinds of `_` arm. ReadDirection reads the player's typing, and typing can be anything, so its `_` arm is normal play: it gives back null (lesson 2.5.5), and the loop prints a message. Nothing about `up` is a bug.

                Landmark is only ever handed a Direction, and every Direction has an arm, so its `_` arm can only run if the code is wrong. That's the one that throws.

                **Try this:** add `"up" => Direction.Up,` to ReadDirection and `Up,` to the enum, without touching Landmark. Typing `up` now reaches Landmark's `_` arm, and the crash report says which direction it forgot.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Diagnostics;

                Console.WriteLine(Loot(new Coins(12)));
                Console.WriteLine(Loot(new Gem("ruby")));

                string Loot(Drop drop) => drop switch
                {
                    Coins(var amount) => $"{amount} gold",
                    Gem(var name) => $"a {name}",
                    _ => throw new UnreachableException($"A drop nobody planned for: {drop}."),
                };

                abstract record Drop;
                sealed record Coins(int Amount) : Drop;
                sealed record Gem(string Name) : Drop;
                """,
                "What does this print?",
                ["12 gold, then a ruby", "It crashes with an UnreachableException", "12 gold, then it crashes", "Nothing: the switch has an arm that throws, so it won't compile"],
                0,
                "Both drops have arms, so the `_` arm never runs. An arm that throws only matters when something reaches it."),
            new PredictQuestion(
                """
                Console.WriteLine(Half(3));

                string Half(int month) => month switch
                {
                    >= 1 and <= 6 => "first half",
                    >= 7 and <= 12 => "second half",
                    _ => throw new UnreachableException($"No month {month}."),
                };
                """,
                "This is the whole program. What happens?",
                ["It doesn't compile: error CS0246, because UnreachableException can't be found", "It prints first half", "It crashes with an UnreachableException", "It prints No month 3."],
                0,
                "UnreachableException is in System.Diagnostics, which isn't an implicit using. Without `using System.Diagnostics;` the compiler can't find it, and nothing runs."),
            new PredictQuestion(
                """
                using System.Diagnostics;

                Console.WriteLine(Speed(Mount.Horse));
                Console.WriteLine(Speed((Mount)5));

                string Speed(Mount mount) => mount switch
                {
                    Mount.Horse => "fast",
                    Mount.Mule => "steady",
                    _ => throw new UnreachableException($"A mount nobody planned for: {mount}."),
                };

                enum Mount
                {
                    Horse,
                    Mule,
                }
                """,
                "What happens?",
                ["It prints fast, then crashes with UnreachableException: A mount nobody planned for: 5.", "It prints fast and steady", "It prints fast, then crashes with a SwitchExpressionException", "It doesn't compile: 5 isn't a Mount"],
                0,
                "The cast makes a Mount with no name. No named arm matches it, so the `_` arm throws, and an enum value with no name prints as its number."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.2.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The loot drop",
                Prompt = """
                    Write a union of drops: `abstract record Drop`, with `sealed record Coins(int Amount)` and `sealed record Gem(string Name)` derived from it. Write a method `string Describe(Drop drop)` with a switch expression: an arm for each case, and a `_` arm that throws an UnreachableException with the message `A drop nobody planned for: DROP.`

                    Describe `new Coins(12)` and `new Gem("ruby")`:

                    ```text
                    You find 12 gold.
                    You find a ruby.
                    ```
                    """,
                ExpectedOutput = "You find 12 gold.\nYou find a ruby.",
                MustContain = ["using System.Diagnostics;", "throw new UnreachableException(", "string Describe(Drop drop)"],
                MustNotContain = ["You find 12", "You find a ruby"],
                Hint = "Start the file with using System.Diagnostics;. The arms are Coins(var amount) => ..., Gem(var name) => ... and _ => throw new UnreachableException(...).",
                Solution = """
                    using System.Diagnostics;

                    Console.WriteLine(Describe(new Coins(12)));
                    Console.WriteLine(Describe(new Gem("ruby")));

                    string Describe(Drop drop) => drop switch
                    {
                        Coins(var amount) => $"You find {amount} gold.",
                        Gem(var name) => $"You find a {name}.",
                        _ => throw new UnreachableException($"A drop nobody planned for: {drop}."),
                    };

                    abstract record Drop;
                    sealed record Coins(int Amount) : Drop;
                    sealed record Gem(string Name) : Drop;
                    """,
            },
            new Exercise
            {
                Id = "4.2.4.e2",
                Tier = ExerciseTier.Core,
                Title = "No more made-up answers",
                Prompt = """
                    Cast's `_` arm makes up an answer, `(a spell nobody planned for)`, for a spell it doesn't know. Every spell has an arm, so that line can only run if there's a bug. Make it throw an UnreachableException instead, with the message `A spell nobody planned for: SPELL.`, adding the using it needs. The output stays the same:

                    ```text
                    You heal 15.
                    A bolt strikes for 22.
                    A ward holds for 3 turns.
                    ```
                    """,
                StarterCode = """
                    Spell[] spells = [new Heal(15), new Bolt(22), new Ward(3)];
                    foreach (Spell spell in spells)
                    {
                        Console.WriteLine(Cast(spell));
                    }

                    string Cast(Spell spell) => spell switch
                    {
                        Heal(var amount) => $"You heal {amount}.",
                        Bolt(var damage) => $"A bolt strikes for {damage}.",
                        Ward(var turns) => $"A ward holds for {turns} turns.",
                        _ => "(a spell nobody planned for)",
                    };

                    abstract record Spell;
                    sealed record Heal(int Amount) : Spell;
                    sealed record Bolt(int Damage) : Spell;
                    sealed record Ward(int Turns) : Spell;
                    """,
                ExpectedOutput = "You heal 15.\nA bolt strikes for 22.\nA ward holds for 3 turns.",
                MustContain = ["using System.Diagnostics;", "throw new UnreachableException("],
                MustNotContain = ["(a spell nobody planned for)"],
                Hint = "The using goes on the first line of the file. The arm becomes _ => throw new UnreachableException($\"A spell nobody planned for: {spell}.\"),.",
                Solution = """
                    using System.Diagnostics;

                    Spell[] spells = [new Heal(15), new Bolt(22), new Ward(3)];
                    foreach (Spell spell in spells)
                    {
                        Console.WriteLine(Cast(spell));
                    }

                    string Cast(Spell spell) => spell switch
                    {
                        Heal(var amount) => $"You heal {amount}.",
                        Bolt(var damage) => $"A bolt strikes for {damage}.",
                        Ward(var turns) => $"A ward holds for {turns} turns.",
                        _ => throw new UnreachableException($"A spell nobody planned for: {spell}."),
                    };

                    abstract record Spell;
                    sealed record Heal(int Amount) : Spell;
                    sealed record Bolt(int Damage) : Spell;
                    sealed record Ward(int Turns) : Spell;
                    """,
            },
            new Exercise
            {
                Id = "4.2.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Crops by season",
                Prompt = """
                    Write an enum `Season` with Spring, Summer, Autumn and Winter, and a method `string Crop(Season season)` with a switch expression: `barley`, `wheat`, `apples` and `nothing grows`, and a `_` arm that throws an UnreachableException naming the season.

                    Loop over an array of all four seasons:

                    ```text
                    Spring: barley
                    Summer: wheat
                    Autumn: apples
                    Winter: nothing grows
                    ```
                    """,
                ExpectedOutput = "Spring: barley\nSummer: wheat\nAutumn: apples\nWinter: nothing grows",
                MustContain = ["enum Season", "string Crop(Season season)", "throw new UnreachableException(", "using System.Diagnostics;"],
                MustNotContain = ["Spring: "],
                Hint = "Print $\"{season}: {Crop(season)}\": an enum value prints as its name. The arms are Season.Spring => \"barley\" and so on, with the throw in _.",
                Solution = """
                    using System.Diagnostics;

                    Season[] seasons = [Season.Spring, Season.Summer, Season.Autumn, Season.Winter];
                    foreach (Season season in seasons)
                    {
                        Console.WriteLine($"{season}: {Crop(season)}");
                    }

                    string Crop(Season season) => season switch
                    {
                        Season.Spring => "barley",
                        Season.Summer => "wheat",
                        Season.Autumn => "apples",
                        Season.Winter => "nothing grows",
                        _ => throw new UnreachableException($"A season nobody planned for: {season}."),
                    };

                    enum Season
                    {
                        Spring,
                        Summer,
                        Autumn,
                        Winter,
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The missing using",
                Prompt = """
                    This doesn't compile: **CS0246**, the type or namespace name 'UnreachableException' could not be found. Fix it, so it prints:

                    ```text
                    plain
                    purple
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Banner(Rarity.Common));
                    Console.WriteLine(Banner(Rarity.Epic));

                    string Banner(Rarity rarity) => rarity switch
                    {
                        Rarity.Common => "plain",
                        Rarity.Rare => "blue",
                        Rarity.Epic => "purple",
                        _ => throw new UnreachableException($"A rarity nobody planned for: {rarity}."),
                    };

                    enum Rarity
                    {
                        Common,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "plain\npurple",
                MustContain = ["using System.Diagnostics;", "throw new UnreachableException("],
                Hint = "UnreachableException is in a namespace that isn't brought in for you. A using directive goes at the very top of the file.",
                Solution = """
                    using System.Diagnostics;

                    Console.WriteLine(Banner(Rarity.Common));
                    Console.WriteLine(Banner(Rarity.Epic));

                    string Banner(Rarity rarity) => rarity switch
                    {
                        Rarity.Common => "plain",
                        Rarity.Rare => "blue",
                        Rarity.Epic => "purple",
                        _ => throw new UnreachableException($"A rarity nobody planned for: {rarity}."),
                    };

                    enum Rarity
                    {
                        Common,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a switch statement",
                Prompt = """
                    Without looking back, write an enum `Stance` with Guard, Strike and Feint, and a method `string Describe(Stance stance)` written as a switch statement, not a switch expression: a case for each stance that returns its line, and a default section that throws an UnreachableException naming the stance.

                    Loop over all three stances:

                    ```text
                    Guard: you raise your shield.
                    Strike: you swing hard.
                    Feint: you fake left.
                    ```
                    """,
                ExpectedOutput = "Guard: you raise your shield.\nStrike: you swing hard.\nFeint: you fake left.",
                MustContain = ["enum Stance", "switch (stance)", "default:", "throw new UnreachableException("],
                MustNotContain = ["Guard: you"],
                Hint = "Each case returns, and the default section throws, so no section needs a break.",
                Solution = """
                    using System.Diagnostics;

                    Stance[] stances = [Stance.Guard, Stance.Strike, Stance.Feint];
                    foreach (Stance stance in stances)
                    {
                        Console.WriteLine($"{stance}: {Describe(stance)}");
                    }

                    string Describe(Stance stance)
                    {
                        switch (stance)
                        {
                            case Stance.Guard:
                                return "you raise your shield.";
                            case Stance.Strike:
                                return "you swing hard.";
                            case Stance.Feint:
                                return "you fake left.";
                            default:
                                throw new UnreachableException($"A stance nobody planned for: {stance}.");
                        }
                    }

                    enum Stance
                    {
                        Guard,
                        Strike,
                        Feint,
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A case nobody added",
                Prompt = """
                    Someone added critical hits to the game, but not to this switch. The program prints two lines, then crashes with `UnreachableException: An attack nobody planned for: Crit { Damage = 30 }.`: the alarm doing its job. Add the missing arm, giving `A critical hit for D!`, and keep the `_` arm as it is, so it prints:

                    ```text
                    You hit for 12.
                    You miss.
                    A critical hit for 30!
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics;

                    Attack[] attacks = [new Hit(12), new Miss(), new Crit(30)];
                    foreach (Attack attack in attacks)
                    {
                        Console.WriteLine(Describe(attack));
                    }

                    string Describe(Attack attack) => attack switch
                    {
                        Hit(var damage) => $"You hit for {damage}.",
                        Miss => "You miss.",
                        _ => throw new UnreachableException($"An attack nobody planned for: {attack}."),
                    };

                    abstract record Attack;
                    sealed record Hit(int Damage) : Attack;
                    sealed record Miss : Attack;
                    sealed record Crit(int Damage) : Attack;
                    """,
                ExpectedOutput = "You hit for 12.\nYou miss.\nA critical hit for 30!",
                MustContain = ["throw new UnreachableException("],
                Hint = "The new arm takes the damage out of a Crit, like the Hit arm does, and goes above the _ arm.",
                Solution = """
                    using System.Diagnostics;

                    Attack[] attacks = [new Hit(12), new Miss(), new Crit(30)];
                    foreach (Attack attack in attacks)
                    {
                        Console.WriteLine(Describe(attack));
                    }

                    string Describe(Attack attack) => attack switch
                    {
                        Hit(var damage) => $"You hit for {damage}.",
                        Miss => "You miss.",
                        Crit(var damage) => $"A critical hit for {damage}!",
                        _ => throw new UnreachableException($"An attack nobody planned for: {attack}."),
                    };

                    abstract record Attack;
                    sealed record Hit(int Damage) : Attack;
                    sealed record Miss : Attack;
                    sealed record Crit(int Damage) : Attack;
                    """,
            },
            new Exercise
            {
                Id = "4.2.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Typing, or a bug?",
                Prompt = """
                    Write an enum `Item` with Rope, Torch and Lantern, and two methods:

                    - `Item? ReadItem(string text)`, which turns `rope`, `torch` or `lantern` into an Item, and anything else into null. The player can type anything, so that's normal play.
                    - `int Price(Item item)`, which gives 3, 2 and 12. Every Item has an arm, so its `_` arm throws an UnreachableException.

                    For each of the typed words `rope`, `saddle` and `lantern`, print the price, or say the trader doesn't sell it:

                    ```text
                    A rope costs 3 gold.
                    The trader doesn't sell 'saddle'.
                    A lantern costs 12 gold.
                    ```
                    """,
                ExpectedOutput = "A rope costs 3 gold.\nThe trader doesn't sell 'saddle'.\nA lantern costs 12 gold.",
                MustContain = ["Item? ReadItem(string text)", "int Price(Item item)", "throw new UnreachableException(", "=> null"],
                MustNotContain = ["costs 3"],
                Hint = "ReadItem's switch ends with _ => null. In the loop, if (ReadItem(text) is Item item) takes the value out when there is one.",
                Solution = """
                    using System.Diagnostics;

                    string[] typed = ["rope", "saddle", "lantern"];
                    foreach (string text in typed)
                    {
                        if (ReadItem(text) is Item item)
                        {
                            Console.WriteLine($"A {text} costs {Price(item)} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"The trader doesn't sell '{text}'.");
                        }
                    }

                    Item? ReadItem(string text) => text switch
                    {
                        "rope" => Item.Rope,
                        "torch" => Item.Torch,
                        "lantern" => Item.Lantern,
                        _ => null,
                    };

                    int Price(Item item) => item switch
                    {
                        Item.Rope => 3,
                        Item.Torch => 2,
                        Item.Lantern => 12,
                        _ => throw new UnreachableException($"An item nobody planned for: {item}."),
                    };

                    enum Item
                    {
                        Rope,
                        Torch,
                        Lantern,
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A round of combat",
                Prompt = """
                    Write an enum `Stance` with Guard and Strike, and a union of outcomes: `abstract record Outcome`, with `Hit(int Damage)`, `Miss` and `Blocked(int Absorbed)`. Then three methods, each a switch expression whose `_` arm throws an UnreachableException:

                    - `string Opening(Stance stance)`: `You hold your guard.` or `You lunge.`
                    - `string Resolve(Outcome outcome)`: `The bandit takes D damage.`, `The bandit sidesteps.` or `The bandit's shield turns A.`
                    - `int DamageOf(Outcome outcome)`: the damage for a hit, 0 otherwise.

                    Loop over four rounds, written as an array of tuples: Strike and a hit of 14, Guard and a block of 9, Strike and a miss, Strike and a hit of 20. Print each round's opening and outcome on one line, add up the damage, and finish with the total:

                    ```text
                    You lunge. The bandit takes 14 damage.
                    You hold your guard. The bandit's shield turns 9.
                    You lunge. The bandit sidesteps.
                    You lunge. The bandit takes 20 damage.
                    Total damage: 34
                    ```
                    """,
                ExpectedOutput = "You lunge. The bandit takes 14 damage.\nYou hold your guard. The bandit's shield turns 9.\nYou lunge. The bandit sidesteps.\nYou lunge. The bandit takes 20 damage.\nTotal damage: 34",
                MustContain = ["enum Stance", "abstract record Outcome", "int DamageOf(Outcome outcome)", "throw new UnreachableException(", "using System.Diagnostics;"],
                MustNotContain = ["Total damage: 34"],
                Hint = "(Stance Move, Outcome Result)[] rounds = [(Stance.Strike, new Hit(14)), ...]; and foreach ((Stance stance, Outcome outcome) in rounds). DamageOf's arms are Hit(var damage) => damage, Miss => 0, Blocked => 0 and the throw.",
                Solution = """
                    using System.Diagnostics;

                    (Stance Move, Outcome Result)[] rounds =
                    [
                        (Stance.Strike, new Hit(14)),
                        (Stance.Guard, new Blocked(9)),
                        (Stance.Strike, new Miss()),
                        (Stance.Strike, new Hit(20)),
                    ];

                    int total = 0;
                    foreach ((Stance stance, Outcome outcome) in rounds)
                    {
                        Console.WriteLine($"{Opening(stance)} {Resolve(outcome)}");
                        total += DamageOf(outcome);
                    }

                    Console.WriteLine($"Total damage: {total}");

                    string Opening(Stance stance) => stance switch
                    {
                        Stance.Guard => "You hold your guard.",
                        Stance.Strike => "You lunge.",
                        _ => throw new UnreachableException($"A stance nobody planned for: {stance}."),
                    };

                    string Resolve(Outcome outcome) => outcome switch
                    {
                        Hit(var damage) => $"The bandit takes {damage} damage.",
                        Miss => "The bandit sidesteps.",
                        Blocked(var absorbed) => $"The bandit's shield turns {absorbed}.",
                        _ => throw new UnreachableException($"An outcome nobody planned for: {outcome}."),
                    };

                    int DamageOf(Outcome outcome) => outcome switch
                    {
                        Hit(var damage) => damage,
                        Miss => 0,
                        Blocked => 0,
                        _ => throw new UnreachableException($"An outcome nobody planned for: {outcome}."),
                    };

                    enum Stance
                    {
                        Guard,
                        Strike,
                    }

                    abstract record Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Miss : Outcome;
                    sealed record Blocked(int Absorbed) : Outcome;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.2.4.d1",
                Prompt = """
                    The wolf's pelt prints as an empty line: Describe has no arm for a Pelt, and its `_` arm makes up an answer. Add an arm for Pelt, giving `a BEAST pelt`, and make the `_` arm throw an UnreachableException naming the drop, so a forgotten case can never hide like this again. It should print:

                    ```text
                    8 gold
                    a wolf pelt
                    3 gold
                    ```
                    """,
                BrokenCode = """
                    Drop[] drops = [new Coins(8), new Pelt("wolf"), new Coins(3)];
                    foreach (Drop drop in drops)
                    {
                        Console.WriteLine(Describe(drop));
                    }

                    string Describe(Drop drop) => drop switch
                    {
                        Coins(var amount) => $"{amount} gold",
                        _ => "",
                    };

                    abstract record Drop;
                    sealed record Coins(int Amount) : Drop;
                    sealed record Pelt(string Beast) : Drop;
                    """,
                ExpectedOutput = "8 gold\na wolf pelt\n3 gold",
                Hint = "Pelt(var beast) => $\"a {beast} pelt\" goes above the _ arm. The throw needs using System.Diagnostics; at the top.",
                Solution = """
                    using System.Diagnostics;

                    Drop[] drops = [new Coins(8), new Pelt("wolf"), new Coins(3)];
                    foreach (Drop drop in drops)
                    {
                        Console.WriteLine(Describe(drop));
                    }

                    string Describe(Drop drop) => drop switch
                    {
                        Coins(var amount) => $"{amount} gold",
                        Pelt(var beast) => $"a {beast} pelt",
                        _ => throw new UnreachableException($"A drop nobody planned for: {drop}."),
                    };

                    abstract record Drop;
                    sealed record Coins(int Amount) : Drop;
                    sealed record Pelt(string Beast) : Drop;
                    """,
            },
            new DebugDrill
            {
                Id = "4.2.4.d2",
                Prompt = """
                    The player typed `dance`, and the game crashed with `UnreachableException: A command nobody planned for: dance.`. But the player can type anything, so an unknown command is normal play, not a bug. Make the `_` arm give back a message instead, so it prints:

                    ```text
                    A quiet clearing.
                    I don't know how to 'dance'.
                    ```
                    """,
                BrokenCode = """
                    using System.Diagnostics;

                    string[] typed = ["look", "dance"];
                    foreach (string line in typed)
                    {
                        Console.WriteLine(Run(line));
                    }

                    string Run(string line) => line switch
                    {
                        "look" => "A quiet clearing.",
                        "rest" => "You rest a while.",
                        _ => throw new UnreachableException($"A command nobody planned for: {line}."),
                    };
                    """,
                ExpectedOutput = "A quiet clearing.\nI don't know how to 'dance'.",
                Hint = "UnreachableException is only for what can't happen if the code is right. Here the _ arm is a normal answer: $\"I don't know how to '{line}'.\".",
                Solution = """
                    string[] typed = ["look", "dance"];
                    foreach (string line in typed)
                    {
                        Console.WriteLine(Run(line));
                    }

                    string Run(string line) => line switch
                    {
                        "look" => "A quiet clearing.",
                        "rest" => "You rest a while.",
                        _ => $"I don't know how to '{line}'.",
                    };
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is unreachable code, in this lesson's sense?",
                null,
                ["Code that can only run if the program has a bug, such as a switch arm for a case that can't happen", "Code the compiler refuses to compile", "Code inside a catch block", "Code that runs too slowly to finish"],
                0,
                "If the program is right, it never runs. If it does run, something is wrong, which is why it should throw."),
            new QuizQuestion(
                "Why throw UnreachableException in a `_` arm instead of giving back \"(an attack nobody planned for)\"?",
                null,
                ["A forgotten case then stops with a report naming it, instead of carrying on with a made-up answer", "Because a switch expression can't give back text", "Because it's faster", "So the compiler stops warning about the switch"],
                0,
                "A made-up answer hides the bug in the game's output. Throwing fails fast, the first time the forgotten case appears."),
            new QuizQuestion(
                "What does a program need before it can use UnreachableException?",
                null,
                ["using System.Diagnostics; at the top", "A reference to a NuGet package", "Nothing: it's an implicit using", "using System.Collections.Generic;"],
                0,
                "UnreachableException is in the System.Diagnostics namespace, which isn't one of the implicit usings, so without the directive it's CS0246."),
            new QuizQuestion(
                "The player types a command the game doesn't know. What should the `_` arm do?",
                null,
                ["Give back or throw something that becomes a message for the player, because typing can be anything", "Throw an UnreachableException", "Return an empty string", "End the program"],
                0,
                "Unknown typing is normal play. UnreachableException is only for what's impossible when the code is right."),
            new QuizQuestion(
                "The compiler warns CS0162, Unreachable code detected. What should you do?",
                null,
                ["Delete that code: the compiler has proved it can never run", "Put an UnreachableException in it", "Catch the warning", "Nothing: it will run when there's a bug"],
                0,
                "CS0162 is code the compiler can prove never runs, such as a line after a return, so it does nothing. This lesson's unreachable code is what the compiler can't rule out."),
        ],
        RecapCards =
        [
            new RecapCard("4.2.4.c1", "What is unreachable code?", "Code that can only run if the program has a bug, such as the _ arm of a switch whose every case already has an arm."),
            new RecapCard("4.2.4.c2", "What goes in the _ arm of a switch over your own cases or an enum?", "_ => throw new UnreachableException($\"... {value}.\"), so a forgotten case fails fast with a report naming it."),
            new RecapCard("4.2.4.c3", "Where does UnreachableException live?", "In System.Diagnostics, so a program needs using System.Diagnostics; to use it."),
            new RecapCard("4.2.4.c4", "When is UnreachableException the wrong choice?", "For anything that comes from outside the program, such as the player's typing or a file, which really can be anything. Those get messages."),
        ],
    };

    private static LessonContent ExceptionsOrResults() => new()
    {
        LessonId = "4.2.5",
        Concept = """
            Every method that can fail has to choose how to say so. Lessons 4.2.1 to 4.2.4 threw exceptions, for bugs. Lesson 2.18.4 handed back results, for failures that are part of play. Between them sits a third shape that .NET uses everywhere: the **Try pattern**, a method named TryX that returns true or false for success and gives its answer in an out parameter, like int.TryParse (lesson 1.4.8) and a dictionary's TryGetValue (lesson 3.2.3). This lesson is about choosing between them, and writing Try methods of your own.

            **One question decides.** Could this failure happen in a game where every line of code is right?

            - No: it's a bug, so throw. Negative damage, an element with no name, a null hero.
            - Yes: it's an outcome, so hand it back. The player typed a word where a number goes, the pedlar has sold out, the door is locked, the purse is short.

            **Why it matters.** An exception for an everyday outcome makes every caller wrap the call in try and catch, and throwing is slow (lesson 4.1.2). A bool or a result for a bug lets a caller forget to check, and carry on with bad data.

            Think of a shopkeeper. "We're out of rope" is an answer: you nod and buy something else. The shop catching fire isn't an answer: everybody stops what they're doing.

            **Three ways to hand back an outcome:**

            1. A bool, when yes or no is all the caller needs, such as `CanAfford(price)`.
            2. The Try pattern, when there's one way to fail and an answer when it works, such as `TryReadCount(text, out int count)`.
            3. A result type (lesson 2.18.4), when there are several ways to fail and the caller needs to know which.

            **Writing a Try method:**

            ```
            string[] typed = ["12", "lots", "150"];
            foreach (string text in typed)
            {
                if (TryReadCount(text, out int count))
                {
                    Console.WriteLine($"You order {count} arrows.");
                }
                else
                {
                    Console.WriteLine($"'{text}' isn't a count from 1 to 99.");
                }
            }

            bool TryReadCount(string text, out int count)
            {
                if (int.TryParse(text, out count) && count >= 1 && count <= 99)
                {
                    return true;
                }

                count = 0;
                return false;
            }
            ```

            ```text
            You order 12 arrows.
            'lots' isn't a count from 1 to 99.
            '150' isn't a count from 1 to 99.
            ```

            **Piece by piece:**

            - The name starts with Try, and the method returns bool: true when it worked.
            - The answer is an out parameter (lesson 1.13.4), last in the list.
            - It hands its own out parameter straight to int.TryParse, then checks the range.
            - When it fails, it sets count to 0, the type's default value, and returns false. The compiler insists the out parameter is filled in on every path anyway.
            - It never throws for the failure it reports. That's the point: callers use it with an if, not a try.

            **Pairs.** .NET often offers both shapes. int.Parse throws and int.TryParse doesn't; a dictionary's square brackets throw a KeyNotFoundException and TryGetValue doesn't. Use the throwing one where a failure would be a bug, such as reading the game's own data, and the Try one where failure is normal, such as reading the player's typing.

            **A Try method for a class.** When the answer is an object, it's null when the method fails, so the out parameter's type has a `?`. TryGetValue's out parameter carries the attribute `[MaybeNullWhen(false)]` (lesson 3.2.3); a Try method of your own uses its partner, `[NotNullWhen(true)]`, which says the answer isn't null when the method gives back true. Both are in System.Diagnostics.CodeAnalysis, which needs a using:

            ```
            bool TryFindQuest(string id, [NotNullWhen(true)] out Quest? quest)
            ```

            Inside `if (TryFindQuest(id, out Quest? quest))`, the compiler then knows that quest isn't null.

            **Bugs still throw.** A Try method or a result answers for normal failures only. Handed something that can only be a bug, it still fails fast. The usual design is a fence. At the edge, where the player's typing comes in, Try methods and results turn it into checked values, with friendly messages for the rest. Deeper in, methods are only ever handed checked values, so a bad one there is a bug, and they throw (lesson 4.2.2).

            **The rules:**

            1. Ask: could this happen when the code is right? If not, throw.
            2. If it could, hand it back: a bool, a Try method or a result.
            3. A Try method is named TryX, returns bool, gives its answer in an out parameter, sets that to the default value when it fails, and never throws for that failure.
            4. Check what comes from outside at the edge, with Try methods and results. Deeper code throws for bad values, because there they mean a bug.

            **Common mistakes:**

            - Throwing for everyday outcomes, so every caller needs try and catch.
            - Handing back false for a bug, so a caller that forgets to check carries on with bad data.
            - A Try method that throws when it fails, such as one that calls int.Parse inside.
            - Using the out value without checking the bool. It's 0 or null, not an answer.
            - A path that doesn't fill in the out parameter: **CS0177**, The out parameter 'count' must be assigned to before control leaves the current method.
            - A Try method for a class without `[NotNullWhen(true)]`. Using its answer inside the if is warning **CS8602**, Dereference of a possibly null reference.
            """,
        UnderTheHood = """
            **Microsoft's names.** Microsoft's design guidelines for .NET describe two patterns for failures that are normal. The Tester-Doer pattern asks first and acts second, as in `if (queue.Count > 0)` and then `queue.Dequeue()`. The Try-Parse pattern, which this course calls the Try pattern, asks and acts in one call. One call is safer when something could change between the asking and the doing.

            **Why exceptions cost more.** Throwing makes an object and records the stack trace, and catching unwinds every stack frame in between. For a bug, which happens once, the cost doesn't matter. For something that happens every turn, such as reading what the player types, it adds up.

            **The attributes change nothing that runs.** NotNullWhen and MaybeNullWhen only tell the compiler's null checks (unit 2.5) what a method promises. The program does exactly the same with or without them; only the warnings change.
            """,
        Examples =
        [
            new WorkedExample(
                "Writing a Try method",
                """
                string[] typed = ["12", "lots", "150"];
                foreach (string text in typed)
                {
                    if (TryReadCount(text, out int count))
                    {
                        Console.WriteLine($"You order {count} arrows.");
                    }
                    else
                    {
                        Console.WriteLine($"'{text}' isn't a count from 1 to 99.");
                    }
                }

                bool TryReadCount(string text, out int count)
                {
                    if (int.TryParse(text, out count) && count >= 1 && count <= 99)
                    {
                        return true;
                    }

                    count = 0;
                    return false;
                }
                """,
                """
                This prints:

                ```text
                You order 12 arrows.
                'lots' isn't a count from 1 to 99.
                '150' isn't a count from 1 to 99.
                ```

                The program from the Concept. TryReadCount does two checks behind one bool: that the text is a number at all, and that it's in range. `lots` fails the first, `150` the second, and the caller doesn't need to know which: either way, it isn't a count it can use.

                The && stops at the first false (lesson 1.12.6), so count is only compared with 1 and 99 once TryParse has filled it in.

                **Try this:** type `"0"`. It's a number, so TryParse is happy, and the range check turns it away.
                """),
            new WorkedExample(
                "Each failure in its place",
                """
                using System.Diagnostics;

                Stall stall = new Stall(15, 3);
                string[] typed = ["2", "lots", "2", "1"];

                foreach (string text in typed)
                {
                    if (!TryReadCount(text, out int count))
                    {
                        Console.WriteLine($"'{text}' isn't a count from 1 to 99.");
                        continue;
                    }

                    Purchase purchase = stall.Buy(count);
                    string line = purchase switch
                    {
                        Bought(var bought, var goldLeft) => $"You buy potion x{bought}. Gold left: {goldLeft}.",
                        NotEnough(var left) => $"Only {left} left.",
                        TooPoor(var shortfall) => $"You're {shortfall} gold short.",
                        _ => throw new UnreachableException($"A purchase nobody planned for: {purchase}."),
                    };
                    Console.WriteLine(line);
                }

                bool TryReadCount(string text, out int count)
                {
                    if (int.TryParse(text, out count) && count >= 1 && count <= 99)
                    {
                        return true;
                    }

                    count = 0;
                    return false;
                }

                class Stall(int purse, int stock)
                {
                    private const int Price = 6;

                    public int Purse { get; private set; } = purse;
                    public int Stock { get; private set; } = stock;

                    public Purchase Buy(int count)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                        if (count > Stock)
                        {
                            return new NotEnough(Stock);
                        }

                        int cost = count * Price;
                        if (cost > Purse)
                        {
                            return new TooPoor(cost - Purse);
                        }

                        Purse -= cost;
                        Stock -= count;
                        return new Bought(count, Purse);
                    }
                }

                abstract record Purchase;
                sealed record Bought(int Count, int GoldLeft) : Purchase;
                sealed record NotEnough(int Left) : Purchase;
                sealed record TooPoor(int Shortfall) : Purchase;
                """,
                """
                This prints:

                ```text
                You buy potion x2. Gold left: 3.
                'lots' isn't a count from 1 to 99.
                Only 1 left.
                You're 3 gold short.
                ```

                A potion stall, holding your purse of 15 gold and 3 potions at 6 gold each. Every kind of failure has its own shape:

                - The player's typing is checked at the edge, by the Try method. `lots` gets a message, and Buy is never called.
                - Running out of stock and running out of gold are normal play, with reasons worth telling, so Buy hands back a result.
                - A count of 0 or less can only reach Buy if the reader has a bug, so Buy fails fast on its first line.
                - The `_` arm can only run if a new kind of purchase is forgotten, so it throws an UnreachableException (lesson 4.2.4).

                **Try this:** call `stall.Buy(0)` after the loop. Nothing at the edge stood in the way this time, so Buy's check throws, and the program crashes with an ArgumentOutOfRangeException: a bug, found where it arrived.
                """),
            new WorkedExample(
                "A Try method for a class",
                """
                using System.Diagnostics.CodeAnalysis;

                List<Quest> board = [new Quest("Z01-Q003", "Wolves at the mill"), new Quest("Z01-Q007", "The drowned bell")];
                string[] wanted = ["Z01-Q007", "Z09-Q001"];

                foreach (string id in wanted)
                {
                    if (TryFindQuest(id, out Quest? quest))
                    {
                        Console.WriteLine($"{id}: {quest.Title}");
                    }
                    else
                    {
                        Console.WriteLine($"{id}: no such quest on the board");
                    }
                }

                bool TryFindQuest(string id, [NotNullWhen(true)] out Quest? quest)
                {
                    quest = board.FirstOrDefault(posted => posted.Id == id);
                    return quest is not null;
                }

                record Quest(string Id, string Title);
                """,
                """
                This prints:

                ```text
                Z01-Q007: The drowned bell
                Z09-Q001: no such quest on the board
                ```

                The quest ids follow Emberfall's rule that ids tell the truth: Z01-Q007 is zone 1, quest 7. FirstOrDefault (lesson 3.8.5) gives back the quest, or null when none matches, which is exactly what the out parameter should hold when the method fails.

                `[NotNullWhen(true)]` goes just before `out`. It tells the compiler that whenever TryFindQuest gives back true, quest holds a quest. That's why `quest.Title` inside the if gets no warning, even though quest's type is `Quest?`.

                **Try this:** delete `[NotNullWhen(true)] ` and run it. It still works, but the compiler now warns **CS8602** on `quest.Title`: as far as it knows, quest might still be null in there.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                if (TryReadCount("0", out int ordered))
                {
                    Console.WriteLine($"Ordered {ordered}.");
                }
                else
                {
                    Console.WriteLine($"Refused, count is {ordered}.");
                }

                bool TryReadCount(string text, out int count)
                {
                    if (int.TryParse(text, out count) && count >= 1 && count <= 99)
                    {
                        return true;
                    }

                    count = 0;
                    return false;
                }
                """,
                "What does this print?",
                ["Refused, count is 0.", "Ordered 0.", "Refused, count is 99.", "It crashes with an ArgumentOutOfRangeException"],
                0,
                "0 is a number, so TryParse succeeds, but the range check fails. The Try method sets its out parameter to the default, 0, and gives back false. It never throws for a failure it reports."),
            new PredictQuestion(
                """
                Console.WriteLine(TryReadLevel("ten", out int level) ? $"Level {level}" : "Not a level");

                bool TryReadLevel(string text, out int value)
                {
                    value = int.Parse(text);
                    return value >= 1 && value <= 60;
                }
                """,
                "What happens?",
                ["It crashes with a FormatException, because the Try method calls int.Parse", "It prints Not a level", "It prints Level 0", "It prints Level ten"],
                0,
                "A Try method should never throw for the failure it reports, but this one hands the text to int.Parse, which throws for ten. It needs int.TryParse."),
            new PredictQuestion(
                """
                Dictionary<string, int> stock = new()
                {
                    ["rope"] = 4,
                };

                Console.WriteLine(stock.TryGetValue("torch", out int torches) ? torches : -1);
                Console.WriteLine(stock["torch"]);
                """,
                "What happens?",
                ["It prints -1, then crashes with a KeyNotFoundException", "It prints -1, then 0", "It prints 0 twice", "It crashes before printing anything"],
                0,
                "TryGetValue is the Try half of the pair: it gives back false, so the ?: prints -1. The square brackets are the throwing half: a missing key is a KeyNotFoundException."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.2.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first Try method",
                Prompt = """
                    Write a Try method `bool TryReadLevel(string text, out int level)`. It gives back true when the text is a whole number from 1 to 60, with that number in level. Otherwise it sets level to 0 and gives back false. It never throws.

                    For each of the typed texts `12`, `abc` and `75`, print the text, an arrow and either `level N` or `not a level`:

                    ```text
                    12 -> level 12
                    abc -> not a level
                    75 -> not a level
                    ```
                    """,
                ExpectedOutput = "12 -> level 12\nabc -> not a level\n75 -> not a level",
                MustContain = ["bool TryReadLevel(string text, out int level)", "int.TryParse("],
                MustNotContain = ["int.Parse(", "catch", "level 12"],
                Hint = "if (int.TryParse(text, out level) && level >= 1 && level <= 60) return true;. After the if, set level = 0; and return false.",
                Solution = """
                    string[] typed = ["12", "abc", "75"];
                    foreach (string text in typed)
                    {
                        if (TryReadLevel(text, out int level))
                        {
                            Console.WriteLine($"{text} -> level {level}");
                        }
                        else
                        {
                            Console.WriteLine($"{text} -> not a level");
                        }
                    }

                    bool TryReadLevel(string text, out int level)
                    {
                        if (int.TryParse(text, out level) && level >= 1 && level <= 60)
                        {
                            return true;
                        }

                        level = 0;
                        return false;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.5.e2",
                Tier = ExerciseTier.Core,
                Title = "From try and catch to Try",
                Prompt = """
                    The player typing a word instead of an amount is normal play, but this program treats it as an exception, with a try and catch around every call. Replace ReadGold with a Try method `bool TryReadGold(string text, out int gold)` that never throws, and use it with an if and else instead of try and catch. The output stays the same:

                    ```text
                    You pay 12 gold.
                    'twelve' isn't an amount of gold.
                    You pay 5 gold.
                    ```
                    """,
                StarterCode = """
                    string[] typed = ["12", "twelve", "5"];
                    foreach (string text in typed)
                    {
                        try
                        {
                            Console.WriteLine($"You pay {ReadGold(text)} gold.");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"'{text}' isn't an amount of gold.");
                        }
                    }

                    int ReadGold(string text) => int.Parse(text);
                    """,
                ExpectedOutput = "You pay 12 gold.\n'twelve' isn't an amount of gold.\nYou pay 5 gold.",
                MustContain = ["bool TryReadGold(string text, out int gold)"],
                MustNotContain = ["catch", "int.Parse("],
                Hint = "TryReadGold can be one line: => int.TryParse(text, out gold);, because TryParse already sets gold to 0 when it fails. The loop's if calls it with out int gold.",
                Solution = """
                    string[] typed = ["12", "twelve", "5"];
                    foreach (string text in typed)
                    {
                        if (TryReadGold(text, out int gold))
                        {
                            Console.WriteLine($"You pay {gold} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"'{text}' isn't an amount of gold.");
                        }
                    }

                    bool TryReadGold(string text, out int gold) => int.TryParse(text, out gold);
                    """,
            },
            new Exercise
            {
                Id = "4.2.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Prices, whatever the capitals",
                Prompt = """
                    Make a `Dictionary<string, int>` of prices: rope 3 and torch 2. Write a Try method `bool TryPrice(string item, out int price)` that trims the item and makes it lower case, then looks it up with TryGetValue.

                    For each of the typed texts `Rope`, ` TORCH ` (with a space at each end) and `saddle`, print the trimmed text and its price, or say there's no price:

                    ```text
                    Rope: 3 gold
                    TORCH: 2 gold
                    No price for 'saddle'.
                    ```
                    """,
                ExpectedOutput = "Rope: 3 gold\nTORCH: 2 gold\nNo price for 'saddle'.",
                MustContain = ["bool TryPrice(string item, out int price)", "TryGetValue("],
                MustNotContain = ["catch", "Rope: 3"],
                Hint = "TryPrice is one line: => prices.TryGetValue(item.Trim().ToLower(), out price);. TryGetValue fills in price and gives back the bool for you.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                        ["torch"] = 2,
                    };

                    string[] typed = ["Rope", " TORCH ", "saddle"];
                    foreach (string text in typed)
                    {
                        if (TryPrice(text, out int price))
                        {
                            Console.WriteLine($"{text.Trim()}: {price} gold");
                        }
                        else
                        {
                            Console.WriteLine($"No price for '{text.Trim()}'.");
                        }
                    }

                    bool TryPrice(string item, out int price) => prices.TryGetValue(item.Trim().ToLower(), out price);
                    """,
            },
            new Exercise
            {
                Id = "4.2.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Bug or play? The purse",
                Prompt = """
                    Write a class `Purse` with a primary constructor that takes the starting gold, an int property `Gold` that only the class can set, and a Try method `bool TrySpend(int price, out int goldLeft)`:

                    - A negative price can only be a bug, so it throws, with ArgumentOutOfRangeException.ThrowIfNegative.
                    - Not having enough is normal play: it sets goldLeft to 0 and gives back false, changing nothing.
                    - Otherwise it takes the gold, puts what's left in goldLeft and gives back true.

                    Start with 20 gold. For the prices 8, 15 and -2, print `Paid P. Gold left: G.` or `Can't pay P. You have G.`, catching the exception to print `Bug found: PARAM was VALUE`:

                    ```text
                    Paid 8. Gold left: 12.
                    Can't pay 15. You have 12.
                    Bug found: price was -2
                    ```
                    """,
                ExpectedOutput = "Paid 8. Gold left: 12.\nCan't pay 15. You have 12.\nBug found: price was -2",
                MustContain = ["class Purse", "bool TrySpend(int price, out int goldLeft)", "ThrowIfNegative(price)"],
                MustNotContain = ["Gold left: 12", "price was"],
                Hint = "TrySpend's first line is the helper. Then if (price > Gold) sets goldLeft = 0 and returns false. Last, Gold -= price; goldLeft = Gold; return true;.",
                Solution = """
                    Purse purse = new Purse(20);
                    int[] prices = [8, 15, -2];

                    foreach (int price in prices)
                    {
                        try
                        {
                            if (purse.TrySpend(price, out int goldLeft))
                            {
                                Console.WriteLine($"Paid {price}. Gold left: {goldLeft}.");
                            }
                            else
                            {
                                Console.WriteLine($"Can't pay {price}. You have {purse.Gold}.");
                            }
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Bug found: {ex.ParamName} was {ex.ActualValue}");
                        }
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public bool TrySpend(int price, out int goldLeft)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            if (price > Gold)
                            {
                                goldLeft = 0;
                                return false;
                            }

                            Gold -= price;
                            goldLeft = Gold;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: find a companion",
                Prompt = """
                    Without looking back, write a record `Companion(string Name, string Role)`, a list holding Wren the healer and Bram the guardian, and a Try method `bool TryFindCompanion(string name, [NotNullWhen(true)] out Companion? companion)` that finds one by name, or gives back false with null.

                    For the names `Wren` and `Dara`, print:

                    ```text
                    Wren is the party's healer.
                    Nobody called Dara travels with you.
                    ```

                    It should compile with no warnings.
                    """,
                ExpectedOutput = "Wren is the party's healer.\nNobody called Dara travels with you.",
                MustContain = ["using System.Diagnostics.CodeAnalysis;", "[NotNullWhen(true)] out Companion? companion", "record Companion(string Name, string Role)"],
                MustNotContain = ["companion!", "Wren is the"],
                Hint = "FirstOrDefault gives back the companion or null, which is just what the out parameter should hold. Then return companion is not null;.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    List<Companion> party = [new Companion("Wren", "healer"), new Companion("Bram", "guardian")];
                    string[] wanted = ["Wren", "Dara"];

                    foreach (string name in wanted)
                    {
                        if (TryFindCompanion(name, out Companion? companion))
                        {
                            Console.WriteLine($"{companion.Name} is the party's {companion.Role}.");
                        }
                        else
                        {
                            Console.WriteLine($"Nobody called {name} travels with you.");
                        }
                    }

                    bool TryFindCompanion(string name, [NotNullWhen(true)] out Companion? companion)
                    {
                        companion = party.FirstOrDefault(member => member.Name == name);
                        return companion is not null;
                    }

                    record Companion(string Name, string Role);
                    """,
            },
            new Exercise
            {
                Id = "4.2.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Several reasons: a result",
                Prompt = """
                    Learning a spell can fail in two ways the player should hear about, so it hands back a result. Write `abstract record Learning`, with `Learned(string Spell)`, `AlreadyKnown(string Spell)` and `TooLow(int Needed)` derived from it.

                    Then a class `Spellbook` with a primary constructor taking the hero's level, a dictionary of spell levels (spark 1, frost bolt 3, chain lightning 8), a list of known spells holding `spark`, and a method `Learning Learn(string spell)`. A blank spell name can only be a bug, so Learn checks it first with ThrowIfNullOrWhiteSpace. Then it hands back AlreadyKnown, TooLow or, after adding the spell, Learned.

                    With a level 4 hero, learn `frost bolt`, `spark` and `chain lightning`, turning each result into a line with a switch whose `_` arm throws an UnreachableException. Then learn `""` in a try block, catching ArgumentException to print `Bug found: PARAM`:

                    ```text
                    You learn frost bolt.
                    You already know spark.
                    You need level 8 for that.
                    Bug found: spell
                    ```
                    """,
                ExpectedOutput = "You learn frost bolt.\nYou already know spark.\nYou need level 8 for that.\nBug found: spell",
                MustContain = ["abstract record Learning", "class Spellbook", "ThrowIfNullOrWhiteSpace(spell)", "throw new UnreachableException("],
                MustNotContain = ["You learn frost", "level 8 for"],
                Hint = "Learn: the check, then if (_known.Contains(spell)) return new AlreadyKnown(spell);, then compare _levels[spell] with the level. Spell names come from the game's own table, so reading it with square brackets is right: a missing one would be a bug.",
                Solution = """
                    using System.Diagnostics;

                    Spellbook book = new Spellbook(4);
                    string[] spells = ["frost bolt", "spark", "chain lightning"];

                    foreach (string spell in spells)
                    {
                        Learning learning = book.Learn(spell);
                        string line = learning switch
                        {
                            Learned(var name) => $"You learn {name}.",
                            AlreadyKnown(var name) => $"You already know {name}.",
                            TooLow(var needed) => $"You need level {needed} for that.",
                            _ => throw new UnreachableException($"A learning nobody planned for: {learning}."),
                        };
                        Console.WriteLine(line);
                    }

                    try
                    {
                        book.Learn("");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.ParamName}");
                    }

                    class Spellbook(int level)
                    {
                        private readonly Dictionary<string, int> _levels = new()
                        {
                            ["spark"] = 1,
                            ["frost bolt"] = 3,
                            ["chain lightning"] = 8,
                        };

                        private readonly List<string> _known = ["spark"];

                        public Learning Learn(string spell)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(spell);

                            if (_known.Contains(spell))
                            {
                                return new AlreadyKnown(spell);
                            }

                            int needed = _levels[spell];
                            if (needed > level)
                            {
                                return new TooLow(needed);
                            }

                            _known.Add(spell);
                            return new Learned(spell);
                        }
                    }

                    abstract record Learning;
                    sealed record Learned(string Spell) : Learning;
                    sealed record AlreadyKnown(string Spell) : Learning;
                    sealed record TooLow(int Needed) : Learning;
                    """,
            },
            new Exercise
            {
                Id = "4.2.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A Try method that never throws",
                Prompt = """
                    TryReadOrder reads orders such as `arrow 12`, but it calls int.Parse, so `arrow lots` crashes it with a FormatException, and it gives back true even for a count of 0. Rewrite it so it never throws: it gives back true only for exactly two words with a whole-number count of at least 1. When it fails, it sets item to null and count to 0. It should print:

                    ```text
                    Order: arrow x12
                    Can't read 'arrow lots'.
                    Can't read 'bolt 0'.
                    Order: bolt x5
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    string[] typed = ["arrow 12", "arrow lots", "bolt 0", "bolt 5"];
                    foreach (string text in typed)
                    {
                        if (TryReadOrder(text, out string? item, out int count))
                        {
                            Console.WriteLine($"Order: {item} x{count}");
                        }
                        else
                        {
                            Console.WriteLine($"Can't read '{text}'.");
                        }
                    }

                    bool TryReadOrder(string text, [NotNullWhen(true)] out string? item, out int count)
                    {
                        string[] words = text.Split(' ');
                        item = words[0];
                        count = int.Parse(words[1]);
                        return true;
                    }
                    """,
                ExpectedOutput = "Order: arrow x12\nCan't read 'arrow lots'.\nCan't read 'bolt 0'.\nOrder: bolt x5",
                MustContain = ["int.TryParse(", "item = null;"],
                MustNotContain = ["int.Parse(", "catch"],
                Hint = "One if: words.Length == 2 && int.TryParse(words[1], out count) && count >= 1. Inside it, set item and return true. After it, set item = null; and count = 0; and return false.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    string[] typed = ["arrow 12", "arrow lots", "bolt 0", "bolt 5"];
                    foreach (string text in typed)
                    {
                        if (TryReadOrder(text, out string? item, out int count))
                        {
                            Console.WriteLine($"Order: {item} x{count}");
                        }
                        else
                        {
                            Console.WriteLine($"Can't read '{text}'.");
                        }
                    }

                    bool TryReadOrder(string text, [NotNullWhen(true)] out string? item, out int count)
                    {
                        string[] words = text.Split(' ');
                        if (words.Length == 2 && int.TryParse(words[1], out count) && count >= 1)
                        {
                            item = words[0];
                            return true;
                        }

                        item = null;
                        count = 0;
                        return false;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's booking desk",
                Prompt = """
                    Build an inn's booking desk with a fence: Try at the edge, results for play, and exceptions for bugs.

                    - `bool TryReadNights(string text, out int nights)`: true for a whole number from 1 to 7.
                    - `abstract record Booking`, with `Booked(int Nights, int GoldLeft)`, `Full` and `TooPoor(int Shortfall)`.
                    - A class `Inn` with a primary constructor taking your gold and the free rooms, a night costing 1 gold, and `Booking Book(int nights)`. The reader has already checked the nights, so Book fails fast with ThrowIfLessThan and ThrowIfGreaterThan for anything outside 1 to 7. Then it hands back Full when there are no rooms, TooPoor when you can't pay, and otherwise takes the gold and a room and hands back Booked.

                    With 6 gold and 2 rooms, read the typed texts `3`, `two`, `9`, `5`, `2` and `2`. Print a message for text that isn't 1 to 7 nights, and otherwise turn the booking into a line with a switch whose `_` arm throws an UnreachableException. Last, prove that Book fails fast by calling `Book(0)` in a try block, catching it to print `Bug found: PARAM was VALUE`:

                    ```text
                    Booked 3 nights. Gold left: 3.
                    'two' isn't a number of nights from 1 to 7.
                    '9' isn't a number of nights from 1 to 7.
                    You're 2 gold short.
                    Booked 2 nights. Gold left: 1.
                    The inn is full.
                    Bug found: nights was 0
                    ```
                    """,
                ExpectedOutput = "Booked 3 nights. Gold left: 3.\n'two' isn't a number of nights from 1 to 7.\n'9' isn't a number of nights from 1 to 7.\nYou're 2 gold short.\nBooked 2 nights. Gold left: 1.\nThe inn is full.\nBug found: nights was 0",
                MustContain = ["bool TryReadNights(string text, out int nights)", "abstract record Booking", "class Inn", "ThrowIfLessThan(nights, 1)", "ThrowIfGreaterThan(nights, 7)", "throw new UnreachableException("],
                MustNotContain = ["Gold left: 3", "nights was"],
                Hint = "In the loop, if (!TryReadNights(text, out int nights)) prints the message and continues. Book checks its preconditions first, then Rooms == 0, then the cost against Gold.",
                Solution = """
                    using System.Diagnostics;

                    Inn inn = new Inn(6, 2);
                    string[] typed = ["3", "two", "9", "5", "2", "2"];

                    foreach (string text in typed)
                    {
                        if (!TryReadNights(text, out int nights))
                        {
                            Console.WriteLine($"'{text}' isn't a number of nights from 1 to 7.");
                            continue;
                        }

                        Booking booking = inn.Book(nights);
                        string line = booking switch
                        {
                            Booked(var booked, var goldLeft) => $"Booked {booked} nights. Gold left: {goldLeft}.",
                            Full => "The inn is full.",
                            TooPoor(var shortfall) => $"You're {shortfall} gold short.",
                            _ => throw new UnreachableException($"A booking nobody planned for: {booking}."),
                        };
                        Console.WriteLine(line);
                    }

                    try
                    {
                        inn.Book(0);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.ParamName} was {ex.ActualValue}");
                    }

                    bool TryReadNights(string text, out int nights)
                    {
                        if (int.TryParse(text, out nights) && nights >= 1 && nights <= 7)
                        {
                            return true;
                        }

                        nights = 0;
                        return false;
                    }

                    class Inn(int gold, int rooms)
                    {
                        private const int PricePerNight = 1;

                        public int Gold { get; private set; } = gold;
                        public int Rooms { get; private set; } = rooms;

                        public Booking Book(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfLessThan(nights, 1);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(nights, 7);

                            if (Rooms == 0)
                            {
                                return new Full();
                            }

                            int cost = nights * PricePerNight;
                            if (cost > Gold)
                            {
                                return new TooPoor(cost - Gold);
                            }

                            Gold -= cost;
                            Rooms--;
                            return new Booked(nights, Gold);
                        }
                    }

                    abstract record Booking;
                    sealed record Booked(int Nights, int GoldLeft) : Booking;
                    sealed record Full : Booking;
                    sealed record TooPoor(int Shortfall) : Booking;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.2.5.d1",
                Prompt = """
                    This doesn't compile: **CS0177**, The out parameter 'arrows' must be assigned to before control leaves the current method. One path through TryReadArrows forgets its answer. Fix it, so it prints:

                    ```text
                    You fletch 4 arrows.
                    'many' isn't a number of arrows.
                    ```
                    """,
                BrokenCode = """
                    string[] typed = ["4", "many"];
                    foreach (string text in typed)
                    {
                        if (TryReadArrows(text, out int arrows))
                        {
                            Console.WriteLine($"You fletch {arrows} arrows.");
                        }
                        else
                        {
                            Console.WriteLine($"'{text}' isn't a number of arrows.");
                        }
                    }

                    bool TryReadArrows(string text, out int arrows)
                    {
                        if (int.TryParse(text, out int number) && number > 0)
                        {
                            arrows = number;
                            return true;
                        }

                        return false;
                    }
                    """,
                ExpectedOutput = "You fletch 4 arrows.\n'many' isn't a number of arrows.",
                Hint = "When a Try method fails, it sets its out parameter to the type's default value before giving back false.",
                Solution = """
                    string[] typed = ["4", "many"];
                    foreach (string text in typed)
                    {
                        if (TryReadArrows(text, out int arrows))
                        {
                            Console.WriteLine($"You fletch {arrows} arrows.");
                        }
                        else
                        {
                            Console.WriteLine($"'{text}' isn't a number of arrows.");
                        }
                    }

                    bool TryReadArrows(string text, out int arrows)
                    {
                        if (int.TryParse(text, out int number) && number > 0)
                        {
                            arrows = number;
                            return true;
                        }

                        arrows = 0;
                        return false;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.2.5.d2",
                Prompt = """
                    This prints `A saddle costs 0 gold.`: it calls TryGetValue, then uses the price without looking at the bool, and 0 is only the default value. Check the answer, so it prints:

                    ```text
                    A rope costs 3 gold.
                    The trader doesn't sell a saddle.
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                        ["torch"] = 2,
                    };

                    string[] wanted = ["rope", "saddle"];
                    foreach (string item in wanted)
                    {
                        prices.TryGetValue(item, out int price);
                        Console.WriteLine($"A {item} costs {price} gold.");
                    }
                    """,
                ExpectedOutput = "A rope costs 3 gold.\nThe trader doesn't sell a saddle.",
                Hint = "Put the TryGetValue call inside an if, and print the price only when it gives back true.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                        ["torch"] = 2,
                    };

                    string[] wanted = ["rope", "saddle"];
                    foreach (string item in wanted)
                    {
                        if (prices.TryGetValue(item, out int price))
                        {
                            Console.WriteLine($"A {item} costs {price} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"The trader doesn't sell a {item}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which question decides between throwing and handing back an outcome?",
                null,
                ["Could this happen in a game where every line of code is right?", "Is the method public?", "Does the method return a value?", "Is the failure rare?"],
                0,
                "If it can only happen because of a bug, throw. If it can happen in correct play, such as the player typing a word, hand it back as a bool, a Try method or a result."),
            new QuizQuestion(
                "What is the Try pattern?",
                null,
                ["A method named TryX that returns true or false and gives its answer in an out parameter", "A try block around every call", "A method that tries again until it works", "A catch block that returns a bool"],
                0,
                "int.TryParse and TryGetValue are the models: one call that both answers whether it worked and hands over the value when it did."),
            new QuizQuestion(
                "A Try method fails. What should it do?",
                null,
                ["Set its out parameter to the type's default value and give back false", "Throw an exception", "Leave its out parameter as it was", "Give back true with a 0 in the out parameter"],
                0,
                "Failing is part of its job, so it doesn't throw. The default value can't be mistaken for an answer, because the false says there isn't one."),
            new QuizQuestion(
                "The player types lots where a number of potions goes. What suits it best?",
                null,
                ["A Try method at the edge, and a friendly message when it gives back false", "Throwing an UnreachableException", "int.Parse inside a catch-all", "Letting the program crash, so the player learns"],
                0,
                "Typing can be anything, so a word where a number goes is normal play. Check it at the edge, where the typing comes in, and answer with a message."),
            new QuizQuestion(
                "Why give a Try method's class-type out parameter [NotNullWhen(true)]?",
                "bool TryFindQuest(string id, [NotNullWhen(true)] out Quest? quest)",
                ["So the compiler knows quest isn't null when the method gives back true, and doesn't warn inside the if", "So quest can never be null", "So the method throws when quest is null", "It's needed for the program to compile"],
                0,
                "Without it, the compiler only sees Quest?, and warns CS8602 when you use quest inside the if. The attribute changes the warnings, not what runs."),
        ],
        RecapCards =
        [
            new RecapCard("4.2.5.c1", "What is the Try pattern?", "A method named TryX that returns true or false for success and gives its answer in an out parameter, like int.TryParse. When it fails, the out parameter holds the default value."),
            new RecapCard("4.2.5.c2", "Throw, or hand back an outcome?", "Ask whether it could happen when every line of code is right. If not, it's a bug: throw. If it could, hand it back as a bool, a Try method or a result."),
            new RecapCard("4.2.5.c3", "Bool, Try method or result: which when?", "A bool for yes or no; a Try method for one way to fail with an answer when it works; a result for several ways to fail, each with its reason."),
            new RecapCard("4.2.5.c4", "What is the fence design?", "At the edge, Try methods and results turn outside values, such as the player's typing, into checked ones. Deeper code is only handed checked values, so it throws for bad ones."),
        ],
    };

    private static LessonContent AResultTypeThatChains() => new()
    {
        LessonId = "4.2.6",
        Concept = """
            Lesson 2.18.4 gave you a **result type**: a success with its value, or a failure with its reason. Lesson 3.10.7 gave it Map and Bind, so steps that can fail could be chained one under another. This lesson finishes it into a tool for error handling, written once and used for every chain of checks in the game. It adds three things:

            - An Error record in place of a plain string, with a Code for the program and a Message for the player.
            - Ensure: a check, as a step in the chain.
            - Match: the end of the chain, with one function for a success and one for a failure.

            **Why you'd want it.** An order at the smith passes a row of checks: the count must be a number, at least 1 and at most 10, the smith must have the iron, and you must have the gold. Each can fail, each failure has its own reason, and the first one to fail should stop the rest. Written with ifs, that's a staircase of returns. Written with exceptions, it's throwing for normal play, which lesson 4.2.5 ruled out. As a chain, each rule is one line, in order, and a failure anywhere skips every step after it.

            Think of a row of toll gates on a road. Each checks one thing. Turned back at the first, you never reach the others, and you carry home the slip that says why.

            **The type:**

            ```
            abstract record Result<T>;
            sealed record Ok<T>(T Value) : Result<T>;
            sealed record Failed<T>(Error Reason) : Result<T>;

            record Error(string Code, string Message);
            ```

            Failed now holds an Error. Its Message is written for the player. Its Code, such as `too-many`, is for the program: code that has to tell one failure from another checks the Code, which stays the same however often the message is reworded. Lesson 4.1.3 said never to decide by a message's text, and this is how a result keeps that rule.

            **Two new steps.** Ensure and Match go in ResultExtensions, the static class of extension methods (lesson 2.16.1) that held Map and Bind:

            ```
            public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
            {
                Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                _ => result,
            };

            public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
            {
                Ok<T>(var value) => ok(value),
                Failed<T>(var reason) => failed(reason),
                _ => throw new UnreachableException($"A result nobody planned for: {result}."),
            };
            ```

            - Ensure keeps a success whose value passes the rule. A success that breaks it becomes a Failed holding the error you handed it. A failure goes through untouched, and the rule never runs.
            - Match ends the chain. It calls ok with the value, or failed with the reason, and gives back whatever that function gives back, such as the line to print.
            - Map and Bind are lesson 3.10.7's, with an Error in place of the string, and the same UnreachableException in their `_` arms (lesson 4.2.4).

            **A chain:**

            ```
            string line = ReadCount(typed)
                .Ensure(count => count >= 1, new Error("too-few", "Order at least one nail."))
                .Ensure(count => count <= 10, new Error("too-many", "The smith makes at most 10 at a time."))
                .Map(count => count * 2)
                .Bind(cost => Afford(cost, Purse))
                .Match(cost => $"Done: {cost} gold.", reason => reason.Message);
            ```

            Read it from the top, and it's the list of rules. ReadCount turns the typing into a `Result<int>`. The two Ensures are the limits. Map turns the count into a cost. Bind runs Afford, a step that can fail by itself. Match turns whatever came out into a line.

            **Results don't replace exceptions.** A chain is for failures that are normal play. A function handed to it still throws for bugs, and a chain never catches them.

            **The rules:**

            1. Write the result records and ResultExtensions once, and reuse them.
            2. Give every failure an Error: a Code for the program, a Message for the player.
            3. Start a chain with a method that makes a result, then add one step per line: Ensure for a rule about the value, Map to change it, Bind for a step that can fail by itself.
            4. End the chain with Match.
            5. Decide by Code, never by Message.

            **Common mistakes:**

            - Writing Ensure's rule the wrong way round. It keeps values that pass, so write what's allowed, `count => count <= 10`, not what isn't.
            - Map where Bind was needed: `.Map(cost => Afford(cost, Purse))` makes a result inside a result, so the next step is handed a whole result, not a number.
            - Forgetting Match and using the result as a value: **CS0029**, Cannot implicitly convert type 'Result<string>' to 'string'.
            - Comparing `reason.Message` to decide what to do. Messages get reworded; codes don't.
            - Throwing inside a chain's function for something that's normal play. Hand back a Failed instead.
            """,
        UnderTheHood = """
            **Two tracks.** Programmers sometimes picture a chain like this as a railway with two tracks. Successes run along the top. Any step can switch a train onto the bottom track, and there every later step lets it roll straight past. Match is the station where the two tracks end.

            **Why the codes are text.** An enum of codes would be checked by the compiler, but every part of a big game has failures of its own, and one shared enum would grow without end. Short text codes, such as `too-many`, are a common choice. If you compare a code in more than one place, keep it in a constant.

            **Libraries.** NuGet has libraries that do all this, with many more steps. You've now written the heart of one yourself, so you'll recognise the ideas when you meet them. Newer C# also has a shorter way to write the records, which unit 14.8 shows; the chain stays the same.

            **What it costs.** Each step makes or passes on one small record, which the garbage collector clears away (lesson 2.11.2). For reading an order or a command, the cost is far too small to notice, and much less than throwing and catching an exception.
            """,
        Examples =
        [
            new WorkedExample(
                "The order desk's checks",
                """
                using System.Diagnostics;

                const int Purse = 15;
                string[] typed = ["3", "lots", "0", "12", "9"];

                foreach (string text in typed)
                {
                    string line = ReadCount(text)
                        .Ensure(count => count >= 1, new Error("too-few", "Order at least one nail."))
                        .Ensure(count => count <= 10, new Error("too-many", "The smith makes at most 10 at a time."))
                        .Map(count => count * 2)
                        .Bind(cost => Afford(cost, Purse))
                        .Match(cost => $"Done: {cost} gold.", reason => reason.Message);
                    Console.WriteLine($"{text}: {line}");
                }

                Result<int> ReadCount(string text) =>
                    int.TryParse(text, out int count)
                        ? new Ok<int>(count)
                        : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                Result<int> Afford(int cost, int gold) =>
                    cost <= gold
                        ? new Ok<int>(cost)
                        : new Failed<int>(new Error("too-poor", $"That costs {cost} gold, and you have {gold}."));

                static class ResultExtensions
                {
                    public static Result<TResult> Map<T, TResult>(this Result<T> result, Func<T, TResult> change) => result switch
                    {
                        Ok<T>(var value) => new Ok<TResult>(change(value)),
                        Failed<T>(var reason) => new Failed<TResult>(reason),
                        _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                    };

                    public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                    {
                        Ok<T>(var value) => next(value),
                        Failed<T>(var reason) => new Failed<TResult>(reason),
                        _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                    };

                    public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                    {
                        Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                        _ => result,
                    };

                    public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                    {
                        Ok<T>(var value) => ok(value),
                        Failed<T>(var reason) => failed(reason),
                        _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                    };
                }

                abstract record Result<T>;
                sealed record Ok<T>(T Value) : Result<T>;
                sealed record Failed<T>(Error Reason) : Result<T>;

                record Error(string Code, string Message);
                """,
                """
                This prints:

                ```text
                3: Done: 6 gold.
                lots: 'lots' isn't a number.
                0: Order at least one nail.
                12: The smith makes at most 10 at a time.
                9: That costs 18 gold, and you have 15.
                ```

                Nails cost 2 gold each, and your purse holds 15. Follow each order down the chain:

                - `3` passes every step: both rules, Map makes it 6 gold, and Afford is happy.
                - `lots` fails in ReadCount. Every later step lets the failure past, and Match prints its message.
                - `0` and `12` each fail one Ensure, and never reach the cost.
                - `9` passes the rules, becomes 18 gold, and fails in Afford.

                ReadCount and Afford pick a case with `? :`. The two sides are different records, but the method's return type, `Result<int>`, tells the compiler what the whole expression should be.

                **Try this:** swap the two Ensure lines. Nothing in the output changes: a count can't break both rules at once, so their order doesn't matter here. Order matters when one value could break two rules, which the second prediction shows.
                """),
            new WorkedExample(
                "Codes for the program",
                """
                using System.Diagnostics;

                string[] typed = ["4", "25", "x"];

                foreach (string text in typed)
                {
                    string line = ReadCount(text)
                        .Ensure(count => count <= 10, new Error("too-many", "The smith makes at most 10 at a time."))
                        .Match(
                            count => $"The smith starts on {count} nails.",
                            reason => reason.Code == "too-many" ? $"{reason.Message} Shall she make 10?" : reason.Message);
                    Console.WriteLine($"{text}: {line}");
                }

                Result<int> ReadCount(string text) =>
                    int.TryParse(text, out int count)
                        ? new Ok<int>(count)
                        : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                static class ResultExtensions
                {
                    public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                    {
                        Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                        _ => result,
                    };

                    public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                    {
                        Ok<T>(var value) => ok(value),
                        Failed<T>(var reason) => failed(reason),
                        _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                    };
                }

                abstract record Result<T>;
                sealed record Ok<T>(T Value) : Result<T>;
                sealed record Failed<T>(Error Reason) : Result<T>;

                record Error(string Code, string Message);
                """,
                """
                This prints:

                ```text
                4: The smith starts on 4 nails.
                25: The smith makes at most 10 at a time. Shall she make 10?
                x: 'x' isn't a number.
                ```

                Match's second function looks at the reason's Code to decide whether to offer something. Too many nails gets an offer of 10; anything else gets its message as it is.

                The decision checks `reason.Code`, never the Message. Reword the message to `She can only manage 10.` and the offer still appears, because the code `too-many` hasn't changed.

                **Try this:** add an Ensure for `count >= 1` with the code `too-few`, and offer 1 nail when that's the code.
                """),
            new WorkedExample(
                "An exception at the edge, as a result",
                """
                using System.Diagnostics;

                (int Month, int Day)[] picks = [(6, 21), (2, 30), (3, 14), (13, 1)];

                foreach ((int month, int day) in picks)
                {
                    string line = FairDay(month, day)
                        .Ensure(date => date.Month >= 4 && date.Month <= 9, new Error("out-of-season", "The fairs run from April to September."))
                        .Match(date => $"The fair is on {date:d MMMM}.", reason => reason.Message);
                    Console.WriteLine(line);
                }

                Result<DateOnly> FairDay(int month, int day)
                {
                    try
                    {
                        return new Ok<DateOnly>(new DateOnly(2026, month, day));
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        return new Failed<DateOnly>(new Error("no-such-day", $"There's no day {day} in month {month}."));
                    }
                }

                static class ResultExtensions
                {
                    public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                    {
                        Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                        _ => result,
                    };

                    public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                    {
                        Ok<T>(var value) => ok(value),
                        Failed<T>(var reason) => failed(reason),
                        _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                    };
                }

                abstract record Result<T>;
                sealed record Ok<T>(T Value) : Result<T>;
                sealed record Failed<T>(Error Reason) : Result<T>;

                record Error(string Code, string Message);
                """,
                """
                This prints:

                ```text
                The fair is on 21 June.
                There's no day 30 in month 2.
                The fairs run from April to September.
                There's no day 1 in month 13.
                ```

                DateOnly has no Try way to make a date from a month and a day: its constructor throws an ArgumentOutOfRangeException for a day that doesn't exist (lesson 4.1.2). Here the month and day were picked by the player, so a bad one is normal play, not a bug. FairDay catches that one exception, right where it happens, and turns it into a Failed with a reason the player can read. From there on, everything is the chain.

                This is the edge of the fence from lesson 4.2.5: an exception that means normal play is caught as close as possible to where it's thrown, and handed on as a result.

                **Try this:** pick `(9, 31)`. September has 30 days, so the constructor throws, and you get the no-such-day message.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Result<int> start = new Failed<int>(new Error("not-a-number", "That isn't a number."));

                string line = start
                    .Ensure(count => count <= 10, new Error("too-many", "Ten at most."))
                    .Match(count => $"{count} ordered", reason => reason.Code);
                Console.WriteLine(line);
                """,
                "With this lesson's records and ResultExtensions, what does this print?",
                ["not-a-number", "too-many", "That isn't a number.", "0 ordered"],
                0,
                "start is already a failure, so Ensure passes it on untouched without running its rule. Match calls the second function, which gives back the reason's Code."),
            new PredictQuestion(
                """
                Result<int> start = new Ok<int>(13);

                string line = start
                    .Ensure(count => count <= 10, new Error("too-many", "Ten at most."))
                    .Ensure(count => count % 2 == 0, new Error("odd", "Nails come in pairs."))
                    .Match(count => $"{count} ordered", reason => reason.Message);
                Console.WriteLine(line);
                """,
                "With this lesson's records and ResultExtensions, what does this print?",
                ["Ten at most.", "Nails come in pairs.", "Ten at most. Nails come in pairs.", "13 ordered"],
                0,
                "13 breaks both rules, but the first Ensure turns it into a failure, and the second passes a failure on without checking. The first rule to fail is the one you hear about."),
            new PredictQuestion(
                """
                Result<int> gold = new Ok<int>(40);
                int shown = gold.Match(value => value / 2, reason => -1);
                Console.WriteLine(shown);
                """,
                "With this lesson's records and ResultExtensions, what does this print?",
                ["20", "40", "-1", "Ok { Value = 20 }"],
                0,
                "gold is a success, so Match calls the first function with 40, which gives back 20. Match's TResult is int here, so shown is a plain int."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.2.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Match at the end",
                Prompt = """
                    Write the result records with an Error: `Result<T>`, `Ok<T>(T Value)`, `Failed<T>(Error Reason)` and `record Error(string Code, string Message)`. Then a static class `ResultExtensions` with just Match in it.

                    Write `Result<int> ReadLevel(string text)`, which fails with the code `not-a-number` and the message `'TEXT' isn't a number.`, or with `out-of-range` and `Levels go from 1 to 60.`, and otherwise succeeds with the level.

                    For the typed texts `12`, `abc` and `75`, print the text, a colon, and the line Match gives back: `level N` for a success, or the reason's Message:

                    ```text
                    12: level 12
                    abc: 'abc' isn't a number.
                    75: Levels go from 1 to 60.
                    ```
                    """,
                ExpectedOutput = "12: level 12\nabc: 'abc' isn't a number.\n75: Levels go from 1 to 60.",
                MustContain = ["record Error(string Code, string Message)", "sealed record Failed<T>(Error Reason)", "static class ResultExtensions", ".Match("],
                MustNotContain = ["level 12", "catch"],
                Hint = "Match's switch has three arms: Ok<T>(var value) => ok(value), Failed<T>(var reason) => failed(reason), and _ throwing an UnreachableException, which needs using System.Diagnostics;.",
                Solution = """
                    using System.Diagnostics;

                    string[] typed = ["12", "abc", "75"];
                    foreach (string text in typed)
                    {
                        string line = ReadLevel(text).Match(level => $"level {level}", reason => reason.Message);
                        Console.WriteLine($"{text}: {line}");
                    }

                    Result<int> ReadLevel(string text)
                    {
                        if (!int.TryParse(text, out int level))
                        {
                            return new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));
                        }

                        if (level < 1 || level > 60)
                        {
                            return new Failed<int>(new Error("out-of-range", "Levels go from 1 to 60."));
                        }

                        return new Ok<int>(level);
                    }

                    static class ResultExtensions
                    {
                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Add Ensure",
                Prompt = """
                    The fletcher can make 1 to 12 arrows at a time, but this chain has no limits, so 0 and 15 both get made. Add Ensure to ResultExtensions, then add two Ensures to the chain: the code `too-few` with `Fletch at least one.`, and `too-many` with `A quiver holds 12 at most.` It should print:

                    ```text
                    4: 4 arrows fletched.
                    0: Fletch at least one.
                    15: A quiver holds 12 at most.
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics;

                    string[] typed = ["4", "0", "15"];
                    foreach (string text in typed)
                    {
                        string line = ReadCount(text)
                            .Match(count => $"{count} arrows fletched.", reason => reason.Message);
                        Console.WriteLine($"{text}: {line}");
                    }

                    Result<int> ReadCount(string text) =>
                        int.TryParse(text, out int count)
                            ? new Ok<int>(count)
                            : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                    static class ResultExtensions
                    {
                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
                ExpectedOutput = "4: 4 arrows fletched.\n0: Fletch at least one.\n15: A quiver holds 12 at most.",
                MustContain = ["public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error)", ".Ensure("],
                MustNotContain = ["if ("],
                Hint = "Ensure's switch has two arms: Ok<T>(var value) when !rule(value) => new Failed<T>(error), and _ => result. In the chain, each Ensure goes on its own line between ReadCount(text) and .Match(.",
                Solution = """
                    using System.Diagnostics;

                    string[] typed = ["4", "0", "15"];
                    foreach (string text in typed)
                    {
                        string line = ReadCount(text)
                            .Ensure(count => count >= 1, new Error("too-few", "Fletch at least one."))
                            .Ensure(count => count <= 12, new Error("too-many", "A quiver holds 12 at most."))
                            .Match(count => $"{count} arrows fletched.", reason => reason.Message);
                        Console.WriteLine($"{text}: {line}");
                    }

                    Result<int> ReadCount(string text) =>
                        int.TryParse(text, out int count)
                            ? new Ok<int>(count)
                            : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                    static class ResultExtensions
                    {
                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A rest that follows the rules",
                Prompt = """
                    Write the result records with an Error, and ResultExtensions with Ensure and Match. Write `Result<int> ReadHours(string text)`, which fails with `not-a-number` and `'TEXT' isn't a number of hours.` Then, for each of the typed texts `2`, `nine`, `0` and `12`, chain two Ensures, `too-short` with `Rest at least an hour.` and `too-long` with `You can rest 8 hours at most.`, and end with Match, giving `You rest N hours.` for a success:

                    ```text
                    2: You rest 2 hours.
                    nine: 'nine' isn't a number of hours.
                    0: Rest at least an hour.
                    12: You can rest 8 hours at most.
                    ```
                    """,
                ExpectedOutput = "2: You rest 2 hours.\nnine: 'nine' isn't a number of hours.\n0: Rest at least an hour.\n12: You can rest 8 hours at most.",
                MustContain = ["Result<int> ReadHours(string text)", ".Ensure(", ".Match(", "static class ResultExtensions"],
                MustNotContain = ["You rest 2", "if ("],
                Hint = "ReadHours can be one ? : that makes an Ok<int> or a Failed<int>. The chain: ReadHours(text), then .Ensure(hours => hours >= 1, ...), .Ensure(hours => hours <= 8, ...) and .Match(...).",
                Solution = """
                    using System.Diagnostics;

                    string[] typed = ["2", "nine", "0", "12"];
                    foreach (string text in typed)
                    {
                        string line = ReadHours(text)
                            .Ensure(hours => hours >= 1, new Error("too-short", "Rest at least an hour."))
                            .Ensure(hours => hours <= 8, new Error("too-long", "You can rest 8 hours at most."))
                            .Match(hours => $"You rest {hours} hours.", reason => reason.Message);
                        Console.WriteLine($"{text}: {line}");
                    }

                    Result<int> ReadHours(string text) =>
                        int.TryParse(text, out int hours)
                            ? new Ok<int>(hours)
                            : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number of hours."));

                    static class ResultExtensions
                    {
                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.6.e4",
                Tier = ExerciseTier.Core,
                Title = "From a staircase to a chain",
                Prompt = """
                    Judge checks a torch order with a staircase of ifs and returns. ResultExtensions and the records are already written. Write `Result<int> ReadCount(string text)`, failing with `not-a-number` and `'TEXT' isn't a number.`, and rewrite Judge as one chain: ReadCount, an Ensure for `too-few` with `Buy at least one torch.`, an Ensure for `too-many` with `The chandler has 20 torches.`, and Match. No ifs. The output stays the same:

                    ```text
                    6: You buy 6 torches.
                    x: 'x' isn't a number.
                    0: Buy at least one torch.
                    40: The chandler has 20 torches.
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics;

                    string[] typed = ["6", "x", "0", "40"];
                    foreach (string text in typed)
                    {
                        Console.WriteLine($"{text}: {Judge(text)}");
                    }

                    string Judge(string text)
                    {
                        if (!int.TryParse(text, out int count))
                        {
                            return $"'{text}' isn't a number.";
                        }

                        if (count < 1)
                        {
                            return "Buy at least one torch.";
                        }

                        if (count > 20)
                        {
                            return "The chandler has 20 torches.";
                        }

                        return $"You buy {count} torches.";
                    }

                    static class ResultExtensions
                    {
                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
                ExpectedOutput = "6: You buy 6 torches.\nx: 'x' isn't a number.\n0: Buy at least one torch.\n40: The chandler has 20 torches.",
                MustContain = ["Result<int> ReadCount(string text)", ".Ensure(", ".Match("],
                MustNotContain = ["if ("],
                Hint = "Judge becomes string Judge(string text) => ReadCount(text), then one step per line, ending with .Match(count => $\"You buy {count} torches.\", reason => reason.Message);.",
                Solution = """
                    using System.Diagnostics;

                    string[] typed = ["6", "x", "0", "40"];
                    foreach (string text in typed)
                    {
                        Console.WriteLine($"{text}: {Judge(text)}");
                    }

                    string Judge(string text) => ReadCount(text)
                        .Ensure(count => count >= 1, new Error("too-few", "Buy at least one torch."))
                        .Ensure(count => count <= 20, new Error("too-many", "The chandler has 20 torches."))
                        .Match(count => $"You buy {count} torches.", reason => reason.Message);

                    Result<int> ReadCount(string text) =>
                        int.TryParse(text, out int count)
                            ? new Ok<int>(count)
                            : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                    static class ResultExtensions
                    {
                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the whole toolkit",
                Prompt = """
                    Without looking back, write the result records with an Error, and ResultExtensions with all four steps: Map, Bind, Ensure and Match.

                    Potions cost 4 gold, you have 12, and the apothecary sells 1 to 5 at a time. Write `Result<int> ReadCount(string text)` and `Result<int> Afford(int cost, int gold)`, which fails with `too-poor` and `That costs C gold, and you have G.` For each of the typed texts `2`, `lots`, `6` and `4`, chain ReadCount, Ensures for `too-few` (`Buy at least one.`) and `too-many` (`The apothecary sells 5 at most.`), a Map from count to cost, a Bind to Afford, and Match, giving `You pay C gold.`:

                    ```text
                    2: You pay 8 gold.
                    lots: 'lots' isn't a number.
                    6: The apothecary sells 5 at most.
                    4: That costs 16 gold, and you have 12.
                    ```
                    """,
                ExpectedOutput = "2: You pay 8 gold.\nlots: 'lots' isn't a number.\n6: The apothecary sells 5 at most.\n4: That costs 16 gold, and you have 12.",
                MustContain = ["Map<T, TResult>(", "Bind<T, TResult>(", "Ensure<T>(", "Match<T, TResult>(", ".Map(", ".Bind(", ".Ensure(", ".Match("],
                MustNotContain = ["You pay 8", "if ("],
                Hint = "Map and Bind both pass a failure on as new Failed<TResult>(reason). Map wraps change(value) in a new Ok; Bind hands back next(value) as it is.",
                Solution = """
                    using System.Diagnostics;

                    const int Price = 4;
                    const int Purse = 12;
                    string[] typed = ["2", "lots", "6", "4"];

                    foreach (string text in typed)
                    {
                        string line = ReadCount(text)
                            .Ensure(count => count >= 1, new Error("too-few", "Buy at least one."))
                            .Ensure(count => count <= 5, new Error("too-many", "The apothecary sells 5 at most."))
                            .Map(count => count * Price)
                            .Bind(cost => Afford(cost, Purse))
                            .Match(cost => $"You pay {cost} gold.", reason => reason.Message);
                        Console.WriteLine($"{text}: {line}");
                    }

                    Result<int> ReadCount(string text) =>
                        int.TryParse(text, out int count)
                            ? new Ok<int>(count)
                            : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                    Result<int> Afford(int cost, int gold) =>
                        cost <= gold
                            ? new Ok<int>(cost)
                            : new Failed<int>(new Error("too-poor", $"That costs {cost} gold, and you have {gold}."));

                    static class ResultExtensions
                    {
                        public static Result<TResult> Map<T, TResult>(this Result<T> result, Func<T, TResult> change) => result switch
                        {
                            Ok<T>(var value) => new Ok<TResult>(change(value)),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Decide by the code",
                Prompt = """
                    Write the result records with an Error, and ResultExtensions with Ensure and Match. The smith makes 1 to 8 horseshoes at a time. For each of the typed texts `4`, `20`, `0` and `four`, chain a ReadCount (failing with `not-a-number`), an Ensure for `too-few` (`Order at least one.`) and one for `too-many` (`She makes 8 at most.`), then Match.

                    Match's failure function decides by the reason's Code, with a switch: for `too-many` it adds ` She offers to make 8.` to the message, for `too-few` it adds ` She offers to make 1.`, and for anything else it gives the message as it is:

                    ```text
                    4: The smith makes 4 horseshoes.
                    20: She makes 8 at most. She offers to make 8.
                    0: Order at least one. She offers to make 1.
                    four: 'four' isn't a number.
                    ```
                    """,
                ExpectedOutput = "4: The smith makes 4 horseshoes.\n20: She makes 8 at most. She offers to make 8.\n0: Order at least one. She offers to make 1.\nfour: 'four' isn't a number.",
                MustContain = ["reason.Code switch", ".Ensure(", ".Match("],
                MustNotContain = ["reason.Message ==", "Message.Contains", "makes 4 horseshoes"],
                Hint = "The failure function can be reason => reason.Code switch { \"too-many\" => ..., \"too-few\" => ..., _ => reason.Message }.",
                Solution = """
                    using System.Diagnostics;

                    string[] typed = ["4", "20", "0", "four"];
                    foreach (string text in typed)
                    {
                        string line = ReadCount(text)
                            .Ensure(count => count >= 1, new Error("too-few", "Order at least one."))
                            .Ensure(count => count <= 8, new Error("too-many", "She makes 8 at most."))
                            .Match(
                                count => $"The smith makes {count} horseshoes.",
                                reason => reason.Code switch
                                {
                                    "too-many" => $"{reason.Message} She offers to make 8.",
                                    "too-few" => $"{reason.Message} She offers to make 1.",
                                    _ => reason.Message,
                                });
                        Console.WriteLine($"{text}: {line}");
                    }

                    Result<int> ReadCount(string text) =>
                        int.TryParse(text, out int count)
                            ? new Ok<int>(count)
                            : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                    static class ResultExtensions
                    {
                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "An exception at the edge",
                Prompt = """
                    FairDay makes a DateOnly from the day the player picked, but the constructor throws an ArgumentOutOfRangeException for a day that doesn't exist, so the program crashes on 30 February. A bad pick is normal play. Catch that one exception inside FairDay, right where it's thrown, and hand back a Failed with the code `no-such-day` and the message `There's no day D in month M.`, so it prints:

                    ```text
                    The fair is on 21 June.
                    There's no day 30 in month 2.
                    The fair is on 4 September.
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics;

                    (int Month, int Day)[] picks = [(6, 21), (2, 30), (9, 4)];

                    foreach ((int month, int day) in picks)
                    {
                        string line = FairDay(month, day)
                            .Match(date => $"The fair is on {date:d MMMM}.", reason => reason.Message);
                        Console.WriteLine(line);
                    }

                    Result<DateOnly> FairDay(int month, int day)
                    {
                        return new Ok<DateOnly>(new DateOnly(2026, month, day));
                    }

                    static class ResultExtensions
                    {
                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
                ExpectedOutput = "The fair is on 21 June.\nThere's no day 30 in month 2.\nThe fair is on 4 September.",
                MustContain = ["catch (ArgumentOutOfRangeException)", "no-such-day"],
                MustNotContain = ["catch (Exception"],
                Hint = "Put the return inside a try block. The catch block returns new Failed<DateOnly>(new Error(...)).",
                Solution = """
                    using System.Diagnostics;

                    (int Month, int Day)[] picks = [(6, 21), (2, 30), (9, 4)];

                    foreach ((int month, int day) in picks)
                    {
                        string line = FairDay(month, day)
                            .Match(date => $"The fair is on {date:d MMMM}.", reason => reason.Message);
                        Console.WriteLine(line);
                    }

                    Result<DateOnly> FairDay(int month, int day)
                    {
                        try
                        {
                            return new Ok<DateOnly>(new DateOnly(2026, month, day));
                        }
                        catch (ArgumentOutOfRangeException)
                        {
                            return new Failed<DateOnly>(new Error("no-such-day", $"There's no day {day} in month {month}."));
                        }
                    }

                    static class ResultExtensions
                    {
                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The smith's order chain",
                Prompt = """
                    The smith has 20 iron, and you have 40 gold. She makes nails (1 iron, 2 gold), swords (6 iron, 15 gold) and axes (5 iron, 12 gold), 1 to 10 at a time. Judge each typed order, such as `nails 4`, with one chain.

                    Write the result records with an Error, ResultExtensions with Bind, Ensure and Match, and:

                    - `record Order(string Item, int Count)`, `record Recipe(string Name, int Iron, int Price)`, and `record Job(Recipe Plan, int Count)` with computed properties `Iron` and `Cost`;
                    - a `Dictionary<string, Recipe>` of the three recipes;
                    - `Result<Order> ReadOrder(string line)`, failing with `bad-order` and `Type an item and a count, such as nails 4.` unless there are exactly two words, and with `not-a-number` and `'WORD' isn't a number.` when the second isn't a number;
                    - `Result<Job> FindJob(Order order)`, failing with `unknown-item` and `The smith doesn't make ITEM.`

                    The chain: ReadOrder, Ensures for `too-few` (`Order at least one.`) and `too-many` (`She makes 10 at most.`), Bind to FindJob, Ensures for `no-iron` (`There isn't enough iron for that.`) and `too-poor` (`You can't afford that.`), then Match. Judge these orders: `nails 4`, `sword 2`, `sword 4`, `axe 4`, `helm 1`, `shield x`, `nails 12` and `hello`:

                    ```text
                    nails 4: The smith makes nails x4: 4 iron, 8 gold.
                    sword 2: The smith makes sword x2: 12 iron, 30 gold.
                    sword 4: There isn't enough iron for that.
                    axe 4: You can't afford that.
                    helm 1: The smith doesn't make helm.
                    shield x: 'x' isn't a number.
                    nails 12: She makes 10 at most.
                    hello: Type an item and a count, such as nails 4.
                    ```
                    """,
                ExpectedOutput = "nails 4: The smith makes nails x4: 4 iron, 8 gold.\nsword 2: The smith makes sword x2: 12 iron, 30 gold.\nsword 4: There isn't enough iron for that.\naxe 4: You can't afford that.\nhelm 1: The smith doesn't make helm.\nshield x: 'x' isn't a number.\nnails 12: She makes 10 at most.\nhello: Type an item and a count, such as nails 4.",
                MustContain = ["Result<Order> ReadOrder(string line)", "Result<Job> FindJob(Order order)", ".Bind(", ".Ensure(", ".Match(", "record Job(Recipe Plan, int Count)"],
                MustNotContain = ["catch", "nails x4"],
                Hint = "FindJob is one ? : around recipes.TryGetValue(order.Item, out Recipe? recipe). Job's computed properties are public int Iron => Plan.Iron * Count; and public int Cost => Plan.Price * Count;.",
                Solution = """
                    using System.Diagnostics;

                    const int IronInStore = 20;
                    const int Purse = 40;

                    Dictionary<string, Recipe> recipes = new()
                    {
                        ["nails"] = new Recipe("nails", 1, 2),
                        ["sword"] = new Recipe("sword", 6, 15),
                        ["axe"] = new Recipe("axe", 5, 12),
                    };

                    string[] orders = ["nails 4", "sword 2", "sword 4", "axe 4", "helm 1", "shield x", "nails 12", "hello"];
                    foreach (string typed in orders)
                    {
                        string answer = ReadOrder(typed)
                            .Ensure(order => order.Count >= 1, new Error("too-few", "Order at least one."))
                            .Ensure(order => order.Count <= 10, new Error("too-many", "She makes 10 at most."))
                            .Bind(FindJob)
                            .Ensure(job => job.Iron <= IronInStore, new Error("no-iron", "There isn't enough iron for that."))
                            .Ensure(job => job.Cost <= Purse, new Error("too-poor", "You can't afford that."))
                            .Match(job => $"The smith makes {job.Plan.Name} x{job.Count}: {job.Iron} iron, {job.Cost} gold.", reason => reason.Message);
                        Console.WriteLine($"{typed}: {answer}");
                    }

                    Result<Order> ReadOrder(string line)
                    {
                        string[] words = line.Split(' ');
                        if (words.Length != 2)
                        {
                            return new Failed<Order>(new Error("bad-order", "Type an item and a count, such as nails 4."));
                        }

                        if (!int.TryParse(words[1], out int count))
                        {
                            return new Failed<Order>(new Error("not-a-number", $"'{words[1]}' isn't a number."));
                        }

                        return new Ok<Order>(new Order(words[0], count));
                    }

                    Result<Job> FindJob(Order order) =>
                        recipes.TryGetValue(order.Item, out Recipe? recipe)
                            ? new Ok<Job>(new Job(recipe, order.Count))
                            : new Failed<Job>(new Error("unknown-item", $"The smith doesn't make {order.Item}."));

                    static class ResultExtensions
                    {
                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    record Order(string Item, int Count);
                    record Recipe(string Name, int Iron, int Price);

                    record Job(Recipe Plan, int Count)
                    {
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.2.6.d1",
                Prompt = """
                    This prints `3: Ten at most.` and `15: 15 ordered.`: exactly backwards. Ensure turns the wrong values into failures. Fix Ensure, so it prints:

                    ```text
                    3: 3 ordered.
                    15: Ten at most.
                    ```
                    """,
                BrokenCode = """
                    using System.Diagnostics;

                    int[] counts = [3, 15];
                    foreach (int count in counts)
                    {
                        Result<int> start = new Ok<int>(count);
                        string line = start
                            .Ensure(value => value <= 10, new Error("too-many", "Ten at most."))
                            .Match(value => $"{value} ordered.", reason => reason.Message);
                        Console.WriteLine($"{count}: {line}");
                    }

                    static class ResultExtensions
                    {
                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
                ExpectedOutput = "3: 3 ordered.\n15: Ten at most.",
                Hint = "The rule says what's allowed. A success should become a failure when its value doesn't pass the rule.",
                Solution = """
                    using System.Diagnostics;

                    int[] counts = [3, 15];
                    foreach (int count in counts)
                    {
                        Result<int> start = new Ok<int>(count);
                        string line = start
                            .Ensure(value => value <= 10, new Error("too-many", "Ten at most."))
                            .Match(value => $"{value} ordered.", reason => reason.Message);
                        Console.WriteLine($"{count}: {line}");
                    }

                    static class ResultExtensions
                    {
                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new DebugDrill
            {
                Id = "4.2.6.d2",
                Prompt = """
                    Instead of `You pay 8 gold.`, this prints a whole result where the gold should be, on both lines. Afford can fail by itself, so it hands back a result, and the chain calls it with Map, which wraps that result inside another. Fix the step, so it prints:

                    ```text
                    2: You pay 8 gold.
                    5: That costs 20 gold, and you have 12.
                    ```
                    """,
                BrokenCode = """
                    using System.Diagnostics;

                    int[] counts = [2, 5];
                    foreach (int count in counts)
                    {
                        Result<int> start = new Ok<int>(count);
                        string line = start
                            .Map(potions => potions * 4)
                            .Map(cost => Afford(cost, 12))
                            .Match(cost => $"You pay {cost} gold.", reason => reason.Message);
                        Console.WriteLine($"{count}: {line}");
                    }

                    Result<int> Afford(int cost, int gold) =>
                        cost <= gold
                            ? new Ok<int>(cost)
                            : new Failed<int>(new Error("too-poor", $"That costs {cost} gold, and you have {gold}."));

                    static class ResultExtensions
                    {
                        public static Result<TResult> Map<T, TResult>(this Result<T> result, Func<T, TResult> change) => result switch
                        {
                            Ok<T>(var value) => new Ok<TResult>(change(value)),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
                ExpectedOutput = "2: You pay 8 gold.\n5: That costs 20 gold, and you have 12.",
                Hint = "Map is for a function that gives back a plain value. A function that gives back a result goes in Bind (lesson 3.10.7).",
                Solution = """
                    using System.Diagnostics;

                    int[] counts = [2, 5];
                    foreach (int count in counts)
                    {
                        Result<int> start = new Ok<int>(count);
                        string line = start
                            .Map(potions => potions * 4)
                            .Bind(cost => Afford(cost, 12))
                            .Match(cost => $"You pay {cost} gold.", reason => reason.Message);
                        Console.WriteLine($"{count}: {line}");
                    }

                    Result<int> Afford(int cost, int gold) =>
                        cost <= gold
                            ? new Ok<int>(cost)
                            : new Failed<int>(new Error("too-poor", $"That costs {cost} gold, and you have {gold}."));

                    static class ResultExtensions
                    {
                        public static Result<TResult> Map<T, TResult>(this Result<T> result, Func<T, TResult> change) => result switch
                        {
                            Ok<T>(var value) => new Ok<TResult>(change(value)),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Ensure do with a success whose value breaks the rule?",
                null,
                ["Turns it into a Failed holding the error it was handed", "Throws an exception", "Leaves it as a success", "Changes the value until it passes"],
                0,
                "Ensure is a check as a step: values that pass stay successes, and a value that breaks the rule becomes a failure with that rule's error."),
            new QuizQuestion(
                "What does Ensure do with a result that has already failed?",
                null,
                ["Passes it on untouched, without running the rule", "Runs the rule on its value", "Replaces its error with its own", "Turns it back into a success"],
                0,
                "A failure carries its first reason all the way down the chain. That's why the first rule to fail is the one the player hears about."),
            new QuizQuestion(
                "Why does Error have a Code as well as a Message?",
                null,
                ["The Code is for code to decide by, and stays the same however the Message is reworded", "Because records need two properties", "The Code is shown to the player instead", "So the Message can be left out"],
                0,
                "Messages are written for people and get changed. Deciding by a short, fixed code keeps working when the wording changes."),
            new QuizQuestion(
                "Which step ends a chain and gives back a plain value, such as a line to print?",
                null,
                ["Match", "Ensure", "Bind", "Map"],
                0,
                "Map, Bind and Ensure all give back a result, so the chain can carry on. Match calls one of its two functions and gives back what that function gives."),
            new QuizQuestion(
                "Afford gives back a Result<int>. Which step should call it in a chain?",
                null,
                ["Bind, because it's a step that can fail by itself", "Map, because it changes the cost", "Ensure, because it checks the gold", "Match, because it ends the chain"],
                0,
                "Bind hands back the result Afford made, as it is. Map would wrap it inside another result."),
        ],
        RecapCards =
        [
            new RecapCard("4.2.6.c1", "What does Ensure do?", "Keeps a success whose value passes the rule, turns one that breaks it into a Failed with the given error, and passes a failure on untouched."),
            new RecapCard("4.2.6.c2", "What does Match do?", "Ends a chain: it calls one function with the value of a success, or the other with the reason of a failure, and gives back what that function gives."),
            new RecapCard("4.2.6.c3", "What are an Error's Code and Message for?", "The Message is words for the player. The Code is for the program to decide by, because it never changes when the words do."),
            new RecapCard("4.2.6.c4", "In a chain, which step does each kind of function go in?", "Ensure for a rule about the value, Map for a function giving a plain value, Bind for a function giving a result, and Match at the end."),
        ],
    };

    private static LessonContent OneHandlerForTheWholeProgram() => new()
    {
        LessonId = "4.2.7",
        Concept = """
            So far, exceptions have been caught close to where they happen, or, when they mean a bug, left to travel. A bug that nothing catches ends the program with a crash report (lesson 4.1.1). On a player's PC, a game that crashes just vanishes: no message, no goodbye, and nothing to tell you what went wrong. A program needs a last line of defence.

            A **top-level handler** is one catch block around the whole program, its last line of defence, which reports any exception nothing else caught.

            **Why you'd want it.** Even well-tested games have bugs. When one slips through, the top-level handler turns a vanishing window into a calm message for the player, a report you can use to fix the bug, and a tidy ending.

            Think of a ship's lifeboats. Nobody plans to use them, and most voyages never do. But they're there for the whole ship, so that whatever goes wrong, everyone gets off calmly.

            **The smallest program:**

            ```
            Console.WriteLine("Emberfall is starting.");

            try
            {
                Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something went wrong, and Emberfall has to close.");
                Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
            }

            void Run()
            {
                Dictionary<string, int> rooms = new()
                {
                    ["hall"] = 1,
                    ["cellar"] = 2,
                };

                Console.WriteLine($"You are in room {rooms["hall"]}.");
                Console.WriteLine($"You go down to room {rooms["celler"]}.");
            }
            ```

            ```text
            Emberfall is starting.
            You are in room 1.
            Something went wrong, and Emberfall has to close.
            For the developer: KeyNotFoundException: The given key 'celler' was not present in the dictionary.
            ```

            **Piece by piece:**

            - The program's work moves into a method, Run, so the top-level statements are little more than the call inside the try block. In a program with a Main method (lesson 1.18.3), the same try block goes inside Main.
            - `catch (Exception ex)` is a catch-all (lesson 4.1.3). A catch-all belongs at the edge of a program, and this is the outermost edge there is.
            - The typo `celler` is a bug. The KeyNotFoundException travels out of Run, past everything, to the handler.
            - The handler reports, and then the program ends, calmly, after its report.

            **Two edges.** Lesson 4.1.11's command loop caught exceptions around each command, so one bad command couldn't end the game. That stays: the loop deals with one command at a time. The top-level handler covers everything else: starting up, loading the game's data, the loop itself, and any bug the loop doesn't catch. Between them, no exception ever reaches the player unreported.

            **What the handler does:**

            1. Tells the player, calmly, that the game has to stop.
            2. Keeps the details for you: the exception's class and message, and in a real game its stack trace (lesson 4.1.10), written to a log (unit 4.9).
            3. Ends. After a bug nobody expected, the game's state may be wrong, and carrying on could make it worse, such as saving that state over a good save.

            A finally block after the handler can do the last tidying, such as saying goodbye.

            **The rules:**

            1. Put the program's work in a method, and call it inside one try block at the top.
            2. Catch Exception there, at the outermost edge.
            3. Report: a calm line for the player, and the details for you.
            4. Then end. Never carry on as if nothing had happened.
            5. Keep the handler simple, so it can't throw an exception of its own.

            **Common mistakes:**

            - Catch-alls scattered through the code instead of one at the top. Each one hides bugs.
            - A handler that starts the game again, which runs straight back into the same bug.
            - A handler that prints only `Error.`, leaving you nothing to fix it with.
            - A handler that saves over the player's save. The bug may have spoiled the state it saves.
            - A handler that throws, for example by reading through a null, or by rethrowing with `throw;`. Nothing is above it to catch the new exception.
            """,
        UnderTheHood = """
            **Where every exception ends up.** An exception travels back through the calls until a catch block matches (lesson 4.1.2). The top-level handler is around the very first call, so every exception that isn't caught deeper arrives there, however deep it started.

            **.NET's own last chance.** .NET has an event, AppDomain.CurrentDomain.UnhandledException, that's raised when an exception is about to end a program. It can write a report, but it can't stop the program ending, so a top-level catch block is still how a program ends calmly.

            **Exit codes.** When a program ends, it hands its system a number: 0 for "all went well", anything else for trouble. In top-level statements, `return 1;` ends the program with exit code 1, and a top-level handler often does exactly that after its report. Sharpen shows the exit code on the Run screen.

            **Unity does part of this for you.** Unity catches an exception thrown from a script's methods, such as Update, writes it to its Console, and keeps the game running (Part 5). That's one more reason for Emberfall's plain C# rules to fail fast: a bug that only shows up as a line in the Console is easy to miss.
            """,
        Examples =
        [
            new WorkedExample(
                "The last line of defence",
                """
                Console.WriteLine("Emberfall is starting.");

                try
                {
                    Run();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Something went wrong, and Emberfall has to close.");
                    Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                }

                void Run()
                {
                    Dictionary<string, int> rooms = new()
                    {
                        ["hall"] = 1,
                        ["cellar"] = 2,
                    };

                    Console.WriteLine($"You are in room {rooms["hall"]}.");
                    Console.WriteLine($"You go down to room {rooms["celler"]}.");
                }
                """,
                """
                This prints:

                ```text
                Emberfall is starting.
                You are in room 1.
                Something went wrong, and Emberfall has to close.
                For the developer: KeyNotFoundException: The given key 'celler' was not present in the dictionary.
                ```

                The program from the Concept. Run's second line has a typo, a bug. Nothing inside Run catches it, so the exception leaves Run and arrives at the only catch block left: the top-level handler.

                The handler's first line is for the player: what happened, in the game's voice, with no class names. Its second is for you, with the exception's class and message, which together point at the bad key.

                **Try this:** fix the typo, so Run prints both rooms. The handler then does nothing at all, just as lifeboats do on a good voyage.
                """),
            new WorkedExample(
                "Two edges together",
                """
                try
                {
                    RunGame(["look", "dance", "map", "look"]);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Something went wrong, and the game has to close.");
                    Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                }

                void RunGame(string[] commands)
                {
                    Console.WriteLine("THE MILL ROAD");
                    foreach (string command in commands)
                    {
                        try
                        {
                            Console.WriteLine(Answer(command));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                }

                string Answer(string command) => command switch
                {
                    "look" => "Wheat fields, and a mill on the hill.",
                    "map" => DrawMap(),
                    _ => throw new CommandException($"I don't know how to '{command}'."),
                };

                string DrawMap()
                {
                    string[] places = ["mill", "road"];
                    return $"North: {places[0]}. South: {places[2]}.";
                }

                class CommandException(string message) : Exception(message)
                {
                }
                """,
                """
                This prints:

                ```text
                THE MILL ROAD
                Wheat fields, and a mill on the hill.
                I don't know how to 'dance'.
                Something went wrong, and the game has to close.
                For the developer: IndexOutOfRangeException: Index was outside the bounds of the array.
                ```

                Each edge catches its own kind. The loop catches CommandException, the player's typing that can't be understood: `dance` gets a message, and the game carries on. DrawMap has a bug, reading `places[2]` from an array of 2. That isn't a CommandException, so it goes straight past the loop's catch block, out of RunGame, to the top-level handler, and the game ends. The last `look` never runs.

                Lesson 4.1.11's loop also had a catch-all of its own, so a bug in one command was named and the game carried on with the next. That's a fair choice when commands don't share anything a bug could spoil. Either way, the top-level handler is still there for everything outside the loop.

                **Try this:** change `places[2]` to `places[1]`. The map is drawn, the last look runs, and the handler has nothing to do.
                """),
            new WorkedExample(
                "With Main, and a goodbye",
                """
                class Program
                {
                    static void Main()
                    {
                        try
                        {
                            Game.Start();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("The forge has gone cold. Emberfall has to close.");
                            Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                        }
                        finally
                        {
                            Console.WriteLine("Goodbye, traveller.");
                        }
                    }
                }

                static class Game
                {
                    public static void Start()
                    {
                        Console.WriteLine("Loading the item table...");
                        List<int> prices = LoadPrices(["40", "35", "eight"]);
                        Console.WriteLine($"Loaded {prices.Count} prices.");
                    }

                    private static List<int> LoadPrices(string[] rows) => rows.Select(row => int.Parse(row)).ToList();
                }
                """,
                """
                This prints:

                ```text
                Loading the item table...
                The forge has gone cold. Emberfall has to close.
                For the developer: FormatException: The input string 'eight' was not in a correct format.
                Goodbye, traveller.
                ```

                The same handler, in a program written with a Main method instead of top-level statements: the try block is the whole of Main. The item table's third row should be `8`, a mistake in the game's data, so int.Parse throws while the table loads, before the game has even begun. Only the top-level handler is there to catch it.

                The finally block runs after the handler, so the goodbye comes last, whether the game ran to the end or not.

                **Try this:** change `"eight"` to `"8"`. Now the program prints `Loaded 3 prices.` and then the goodbye: the finally block runs on a good day too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Start");

                try
                {
                    Run();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Report: {ex.GetType().Name}");
                }

                Console.WriteLine("End");

                void Run()
                {
                    Console.WriteLine("Running");
                    int[] gold = [5];
                    Console.WriteLine(gold[1]);
                    Console.WriteLine("Still running");
                }
                """,
                "What does this print?",
                ["Start, Running, Report: IndexOutOfRangeException, then End", "Start, Running, Still running, then End", "Start, Running, then it crashes", "Start, Report: IndexOutOfRangeException, then End"],
                0,
                "gold[1] throws, so Run stops before Still running. The handler catches the exception and reports it, and the program carries on after the try statement, which here only prints End."),
            new PredictQuestion(
                """
                try
                {
                    Run();
                }
                catch (FormatException)
                {
                    Console.WriteLine("Something went wrong.");
                }

                void Run()
                {
                    Dictionary<string, int> doors = new();
                    Console.WriteLine(doors["north"]);
                }
                """,
                "What happens?",
                ["It crashes with a KeyNotFoundException: the handler only catches FormatException", "It prints Something went wrong.", "It prints 0", "It prints nothing and ends quietly"],
                0,
                "A catch block only catches its own class and the classes derived from it. A handler meant to catch everything has to catch Exception."),
            new PredictQuestion(
                """
                try
                {
                    Console.WriteLine("Loading");
                    throw new InvalidOperationException("The map is missing.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Closing: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("Goodbye");
                }
                """,
                "What does this print?",
                ["Loading, Closing: The map is missing., then Goodbye", "Loading, Goodbye, then Closing: The map is missing.", "Loading, then Goodbye", "Closing: The map is missing., then Goodbye"],
                0,
                "The try block prints and throws, the catch block reports, and the finally block runs last (lesson 4.1.4)."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.2.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first top-level handler",
                Prompt = """
                    Write a program that prints `The adventure begins.`, then calls a method `void Run()` inside a try block, with a top-level handler that catches Exception. The handler prints `Something went wrong, and the game has to close.`, then `For the developer: `, the exception's class name, a colon and its Message.

                    Run makes `int[] chest = [10, 20, 30];`, prints `You open the chest.`, and then has a bug: it prints `Inside: ` and `chest[3]`, which doesn't exist:

                    ```text
                    The adventure begins.
                    You open the chest.
                    Something went wrong, and the game has to close.
                    For the developer: IndexOutOfRangeException: Index was outside the bounds of the array.
                    ```
                    """,
                ExpectedOutput = "The adventure begins.\nYou open the chest.\nSomething went wrong, and the game has to close.\nFor the developer: IndexOutOfRangeException: Index was outside the bounds of the array.",
                MustContain = ["catch (Exception ex)", "void Run()", "chest[3]"],
                MustNotContain = ["IndexOutOfRangeException:", "bounds of the array"],
                Hint = "The handler's second line is $\"For the developer: {ex.GetType().Name}: {ex.Message}\". Don't fix the bug: it's there so the handler has something to catch.",
                Solution = """
                    Console.WriteLine("The adventure begins.");

                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and the game has to close.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                    }

                    void Run()
                    {
                        int[] chest = [10, 20, 30];
                        Console.WriteLine("You open the chest.");
                        Console.WriteLine($"Inside: {chest[3]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Catch it at the top",
                Prompt = """
                    This crashes: `stops["Mil"]` is a typo, a bug, and nothing catches the KeyNotFoundException. Leave the bug as it is, and give the program a top-level handler around the call to Run, so it ends calmly:

                    ```text
                    The caravan sets off.
                    First stop in 2 days.
                    Something went wrong, and the journey has to end.
                    For the developer: KeyNotFoundException: The given key 'Mil' was not present in the dictionary.
                    ```
                    """,
                StarterCode = """
                    Run();

                    void Run()
                    {
                        Console.WriteLine("The caravan sets off.");
                        Dictionary<string, int> stops = new()
                        {
                            ["Ford"] = 2,
                            ["Mill"] = 5,
                        };

                        Console.WriteLine($"First stop in {stops["Ford"]} days.");
                        Console.WriteLine($"Next stop in {stops["Mil"]} days.");
                        Console.WriteLine("The caravan arrives.");
                    }
                    """,
                ExpectedOutput = "The caravan sets off.\nFirst stop in 2 days.\nSomething went wrong, and the journey has to end.\nFor the developer: KeyNotFoundException: The given key 'Mil' was not present in the dictionary.",
                MustContain = ["catch (Exception ex)", "stops[\"Mil\"]"],
                MustNotContain = ["KeyNotFoundException:", "catch (KeyNotFoundException"],
                Hint = "Wrap Run(); in try { } and add catch (Exception ex) with two lines: one for the player, one with ex.GetType().Name and ex.Message.",
                Solution = """
                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and the journey has to end.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                    }

                    void Run()
                    {
                        Console.WriteLine("The caravan sets off.");
                        Dictionary<string, int> stops = new()
                        {
                            ["Ford"] = 2,
                            ["Mill"] = 5,
                        };

                        Console.WriteLine($"First stop in {stops["Ford"]} days.");
                        Console.WriteLine($"Next stop in {stops["Mil"]} days.");
                        Console.WriteLine("The caravan arrives.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A goodbye that always comes",
                Prompt = """
                    Write a program whose top-level handler has a finally block that prints `The torches are put out.`

                    Inside the try block, call `void Run()`, which prints `Loading the map...` and then calls `void LoadMap()`. LoadMap stands in for a bug while loading: it throws `new InvalidOperationException("The map has no starting room.")`. The handler prints `The map can't be read, and Emberfall has to close.` and the developer's line:

                    ```text
                    Loading the map...
                    The map can't be read, and Emberfall has to close.
                    For the developer: InvalidOperationException: The map has no starting room.
                    The torches are put out.
                    ```
                    """,
                ExpectedOutput = "Loading the map...\nThe map can't be read, and Emberfall has to close.\nFor the developer: InvalidOperationException: The map has no starting room.\nThe torches are put out.",
                MustContain = ["catch (Exception ex)", "finally", "void LoadMap()"],
                MustNotContain = ["InvalidOperationException:"],
                Hint = "try, then catch (Exception ex), then finally, in that order. The finally block runs after the handler has reported.",
                Solution = """
                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The map can't be read, and Emberfall has to close.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                    }
                    finally
                    {
                        Console.WriteLine("The torches are put out.");
                    }

                    void Run()
                    {
                        Console.WriteLine("Loading the map...");
                        LoadMap();
                    }

                    void LoadMap()
                    {
                        throw new InvalidOperationException("The map has no starting room.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Don't start again",
                Prompt = """
                    This handler reports the bug, then calls Run again to start over. Run meets the same bug, and this time the exception is thrown inside the catch block, where nothing catches it, so the program crashes. A top-level handler reports and ends. Take out the restart, and give the player a calm line instead, so it prints:

                    ```text
                    You enter the crypt.
                    Something went wrong, and the game has to close.
                    For the developer: KeyNotFoundException: The given key 'east' was not present in the dictionary.
                    ```
                    """,
                StarterCode = """
                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                        Console.WriteLine("Starting again...");
                        Run();
                    }

                    void Run()
                    {
                        Console.WriteLine("You enter the crypt.");
                        Dictionary<string, string> sconces = new()
                        {
                            ["west"] = "a guttering torch",
                        };

                        Console.WriteLine($"On the east wall: {sconces["east"]}.");
                    }
                    """,
                ExpectedOutput = "You enter the crypt.\nSomething went wrong, and the game has to close.\nFor the developer: KeyNotFoundException: The given key 'east' was not present in the dictionary.",
                MustContain = ["catch (Exception ex)", "sconces[\"east\"]"],
                MustNotContain = ["Starting again"],
                Hint = "The catch block should only report: the player's line first, then the developer's. Run is called once, inside the try.",
                Solution = """
                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and the game has to close.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                    }

                    void Run()
                    {
                        Console.WriteLine("You enter the crypt.");
                        Dictionary<string, string> sconces = new()
                        {
                            ["west"] = "a guttering torch",
                        };

                        Console.WriteLine($"On the east wall: {sconces["east"]}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two edges",
                Prompt = """
                    Without looking back, write a custom exception `CommandException` (a primary constructor that passes the message on), and a program with two edges:

                    - A top-level handler around `RunGame(["look", "sing", "count", "look"])`, which prints `Something went wrong, and the game has to close.` and the developer's line.
                    - In `void RunGame(string[] commands)`, after printing `THE HOLLOW INN`, a loop that prints the answer to each command, with a catch block for CommandException that prints its Message.

                    `string Answer(string command)` gives `A fire crackles in the hearth.` for look, throws a CommandException saying `I don't know how to 'COMMAND'.` for anything it doesn't know, and for count has a bug on purpose: `int[] coins = [3, 4];` and then it gives back `$"You have {coins[0] + coins[1] + coins[2]} coins."`

                    ```text
                    THE HOLLOW INN
                    A fire crackles in the hearth.
                    I don't know how to 'sing'.
                    Something went wrong, and the game has to close.
                    For the developer: IndexOutOfRangeException: Index was outside the bounds of the array.
                    ```
                    """,
                ExpectedOutput = "THE HOLLOW INN\nA fire crackles in the hearth.\nI don't know how to 'sing'.\nSomething went wrong, and the game has to close.\nFor the developer: IndexOutOfRangeException: Index was outside the bounds of the array.",
                MustContain = ["class CommandException", "catch (CommandException ex)", "catch (Exception ex)", "coins[2]"],
                MustNotContain = ["IndexOutOfRangeException:"],
                Hint = "Answer needs a block body for count, because it declares the array. A switch statement, or ifs, both work; the CommandException goes in the default. The loop's catch block only catches CommandException, so the bug goes on to the top.",
                Solution = """
                    try
                    {
                        RunGame(["look", "sing", "count", "look"]);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and the game has to close.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                    }

                    void RunGame(string[] commands)
                    {
                        Console.WriteLine("THE HOLLOW INN");
                        foreach (string command in commands)
                        {
                            try
                            {
                                Console.WriteLine(Answer(command));
                            }
                            catch (CommandException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                    }

                    string Answer(string command)
                    {
                        switch (command)
                        {
                            case "look":
                                return "A fire crackles in the hearth.";
                            case "count":
                                int[] coins = [3, 4];
                                return $"You have {coins[0] + coins[1] + coins[2]} coins.";
                            default:
                                throw new CommandException($"I don't know how to '{command}'.");
                        }
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Every cause in the report",
                Prompt = """
                    When the exception that reaches the top wraps another (lesson 4.1.9), the developer needs both. Write a custom exception `SaveLoadException(string message, Exception inner)`, passing both on to Exception.

                    Run prints `Loading slot 2...`, then reads the level from the save `"Bram,x7"` with int.Parse, catching the FormatException and throwing a SaveLoadException saying `Slot 2 couldn't be loaded.`, with the FormatException inside it.

                    The top-level handler prints `Something went wrong, and Emberfall has to close.` and `For the developer:`, and then, with a for loop that walks InnerException, a line for each exception in the chain: two spaces, its class name, a colon and its Message:

                    ```text
                    Loading slot 2...
                    Something went wrong, and Emberfall has to close.
                    For the developer:
                      SaveLoadException: Slot 2 couldn't be loaded.
                      FormatException: The input string 'x7' was not in a correct format.
                    ```
                    """,
                ExpectedOutput = "Loading slot 2...\nSomething went wrong, and Emberfall has to close.\nFor the developer:\n  SaveLoadException: Slot 2 couldn't be loaded.\n  FormatException: The input string 'x7' was not in a correct format.",
                MustContain = ["class SaveLoadException", "catch (Exception ex)", ".InnerException", "for ("],
                MustNotContain = ["FormatException:", "SaveLoadException:"],
                Hint = "for (Exception? cause = ex; cause is not null; cause = cause.InnerException) visits the outer exception, then its inner one, then stops at null.",
                Solution = """
                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and Emberfall has to close.");
                        Console.WriteLine("For the developer:");
                        for (Exception? cause = ex; cause is not null; cause = cause.InnerException)
                        {
                            Console.WriteLine($"  {cause.GetType().Name}: {cause.Message}");
                        }
                    }

                    void Run()
                    {
                        Console.WriteLine("Loading slot 2...");
                        string save = "Bram,x7";
                        try
                        {
                            int level = int.Parse(save.Split(',')[1]);
                            Console.WriteLine($"Bram is level {level}.");
                        }
                        catch (FormatException ex)
                        {
                            throw new SaveLoadException("Slot 2 couldn't be loaded.", ex);
                        }
                    }

                    class SaveLoadException(string message, Exception inner) : Exception(message, inner)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A handler that can't fail",
                Prompt = """
                    This handler reads `ex.InnerException.Message`, but this exception has no inner exception, so the handler itself throws a NullReferenceException, and nothing is above it to catch that. (Sharpen warns first, with CS8602.) Make the last line safe with `?.` and `??`, printing `none` when there's no inner exception, so it prints:

                    ```text
                    The ferry sets out.
                    Something went wrong, and the game has to close.
                    For the developer: InvalidOperationException: The ferry has no ferryman.
                    Cause: none
                    ```
                    """,
                StarterCode = """
                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and the game has to close.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                        Console.WriteLine($"Cause: {ex.InnerException.Message}");
                    }

                    void Run()
                    {
                        Console.WriteLine("The ferry sets out.");
                        throw new InvalidOperationException("The ferry has no ferryman.");
                    }
                    """,
                ExpectedOutput = "The ferry sets out.\nSomething went wrong, and the game has to close.\nFor the developer: InvalidOperationException: The ferry has no ferryman.\nCause: none",
                MustContain = ["InnerException?.Message", "??"],
                MustNotContain = ["Cause: none"],
                Hint = "ex.InnerException?.Message is null when there's no inner exception, and ?? \"none\" gives the fallback.",
                Solution = """
                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and the game has to close.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                        Console.WriteLine($"Cause: {ex.InnerException?.Message ?? "none"}");
                    }

                    void Run()
                    {
                        Console.WriteLine("The ferry sets out.");
                        throw new InvalidOperationException("The ferry has no ferryman.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The night watch, guarded",
                Prompt = """
                    Write the night watch: a game with both edges and a goodbye.

                    - A custom exception `CommandException`.
                    - A top-level handler around `Run(["patrol gate", "patrol cellar", "rest", "report", "patrol tower"])`, printing `Something went wrong, and the watch has to stop.` and the developer's line, with a finally block that prints `The night watch ends.`
                    - `void Run(string[] commands)`, which loads the posts with `LoadPosts(["gate,3", "tower,2", "wall,4"])`, prints how many posts there are, and then answers each command in a loop, catching CommandException to print its Message.
                    - `Dictionary<string, int> LoadPosts(string[] rows)`, which reads each post and its guards.
                    - `string Answer(Dictionary<string, int> posts, string command)`: for `patrol POST` it gives `You patrol the POST with N guards.`, or throws a CommandException saying `There's no post called POST.`; for `report` it calls Report; for anything else it throws a CommandException saying `I don't know how to 'COMMAND'.`
                    - `string Report(Dictionary<string, int> posts)`, with a bug on purpose: `int[] counts = [.. posts.Values];` and then it gives back the sum of `counts[0]` to `counts[3]`, though there are only three posts.

                    ```text
                    3 posts to watch.
                    You patrol the gate with 3 guards.
                    There's no post called cellar.
                    I don't know how to 'rest'.
                    Something went wrong, and the watch has to stop.
                    For the developer: IndexOutOfRangeException: Index was outside the bounds of the array.
                    The night watch ends.
                    ```
                    """,
                ExpectedOutput = "3 posts to watch.\nYou patrol the gate with 3 guards.\nThere's no post called cellar.\nI don't know how to 'rest'.\nSomething went wrong, and the watch has to stop.\nFor the developer: IndexOutOfRangeException: Index was outside the bounds of the array.\nThe night watch ends.",
                MustContain = ["class CommandException", "catch (CommandException ex)", "catch (Exception ex)", "finally", "counts[3]"],
                MustNotContain = ["IndexOutOfRangeException:", "with 3 guards"],
                Hint = "Answer can split the command into words and switch on them with list patterns: [\"patrol\", var post] when posts.TryGetValue(post, out int guards) gives the patrol line, and a second [\"patrol\", var post] arm below it throws.",
                Solution = """
                    try
                    {
                        Run(["patrol gate", "patrol cellar", "rest", "report", "patrol tower"]);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and the watch has to stop.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                    }
                    finally
                    {
                        Console.WriteLine("The night watch ends.");
                    }

                    void Run(string[] commands)
                    {
                        Dictionary<string, int> posts = LoadPosts(["gate,3", "tower,2", "wall,4"]);
                        Console.WriteLine($"{posts.Count} posts to watch.");

                        foreach (string command in commands)
                        {
                            try
                            {
                                Console.WriteLine(Answer(posts, command));
                            }
                            catch (CommandException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                    }

                    Dictionary<string, int> LoadPosts(string[] rows)
                    {
                        Dictionary<string, int> posts = new();
                        foreach (string row in rows)
                        {
                            string[] parts = row.Split(',');
                            posts[parts[0]] = int.Parse(parts[1]);
                        }

                        return posts;
                    }

                    string Answer(Dictionary<string, int> posts, string command)
                    {
                        string[] words = command.Split(' ');
                        return words switch
                        {
                            ["patrol", var post] when posts.TryGetValue(post, out int guards) => $"You patrol the {post} with {guards} guards.",
                            ["patrol", var post] => throw new CommandException($"There's no post called {post}."),
                            ["report"] => Report(posts),
                            _ => throw new CommandException($"I don't know how to '{command}'."),
                        };
                    }

                    string Report(Dictionary<string, int> posts)
                    {
                        int[] counts = [.. posts.Values];
                        return $"Guards on duty: {counts[0] + counts[1] + counts[2] + counts[3]}";
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.2.7.d1",
                Prompt = """
                    This is meant to be a top-level handler, but the program still crashes with a KeyNotFoundException. A handler at the top has to catch every exception, not just one kind. Fix it, so it prints:

                    ```text
                    You reach the bridge.
                    Something went wrong, and the game has to close.
                    For the developer: KeyNotFoundException: The given key 'Bridge' was not present in the dictionary.
                    ```
                    """,
                BrokenCode = """
                    try
                    {
                        Run();
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine("Something went wrong, and the game has to close.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                    }

                    void Run()
                    {
                        Console.WriteLine("You reach the bridge.");
                        Dictionary<string, int> tolls = new()
                        {
                            ["bridge"] = 2,
                        };

                        Console.WriteLine($"The toll is {tolls["Bridge"]} gold.");
                    }
                    """,
                ExpectedOutput = "You reach the bridge.\nSomething went wrong, and the game has to close.\nFor the developer: KeyNotFoundException: The given key 'Bridge' was not present in the dictionary.",
                Hint = "Every exception class is derived from one class at the top of the family tree (lesson 4.1.5).",
                Solution = """
                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and the game has to close.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                    }

                    void Run()
                    {
                        Console.WriteLine("You reach the bridge.");
                        Dictionary<string, int> tolls = new()
                        {
                            ["bridge"] = 2,
                        };

                        Console.WriteLine($"The toll is {tolls["Bridge"]} gold.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.2.7.d2",
                Prompt = """
                    The handler reports the bug, then rethrows it with `throw;`, so the program crashes anyway. At the top, there's nothing above the handler to catch a rethrown exception. Make it report and end, so it prints:

                    ```text
                    The bell tolls.
                    Something went wrong, and the game has to close.
                    For the developer: InvalidOperationException: The bell rope has snapped.
                    ```
                    """,
                BrokenCode = """
                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and the game has to close.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                        throw;
                    }

                    void Run()
                    {
                        Console.WriteLine("The bell tolls.");
                        throw new InvalidOperationException("The bell rope has snapped.");
                    }
                    """,
                ExpectedOutput = "The bell tolls.\nSomething went wrong, and the game has to close.\nFor the developer: InvalidOperationException: The bell rope has snapped.",
                Hint = "Rethrowing is for passing an exception on to a caller that can deal with it (lesson 4.1.9). The top-level handler has no caller.",
                Solution = """
                    try
                    {
                        Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong, and the game has to close.");
                        Console.WriteLine($"For the developer: {ex.GetType().Name}: {ex.Message}");
                    }

                    void Run()
                    {
                        Console.WriteLine("The bell tolls.");
                        throw new InvalidOperationException("The bell rope has snapped.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a top-level handler?",
                null,
                ["One catch block around the whole program, which reports any exception nothing else caught", "The first catch block in each method", "A catch block for FormatException at the top of the file", "A finally block that runs when the program starts"],
                0,
                "It's the program's last line of defence: every exception that isn't caught deeper ends up there."),
            new QuizQuestion(
                "Why is catch (Exception) right in a top-level handler, when it's wrong deep in the code?",
                null,
                ["The top is the outermost edge: there's nothing left above it, and its job is to report everything", "Because Exception is faster to catch there", "Because deep inside, catch (Exception) won't compile", "It's wrong in both places"],
                0,
                "Deep inside, a catch-all hides bugs that should travel. At the top, there's nowhere left for them to go, so it reports them instead."),
            new QuizQuestion(
                "The top-level handler has reported a bug. What should happen next?",
                null,
                ["The program ends, calmly", "The game starts again from the beginning", "The handler saves over the player's save, then carries on", "The handler rethrows the exception"],
                0,
                "After a bug nobody expected, the game's state may be wrong. Carrying on, saving it or starting again can make things worse; rethrowing at the top just crashes."),
            new QuizQuestion(
                "The game's item table fails to load before the command loop starts. Which edge catches it?",
                null,
                ["The top-level handler", "The loop's catch block for each command", "Nothing: it can't be caught", "The finally block"],
                0,
                "The loop's catch blocks only guard the commands inside the loop. Starting up and loading happen outside it, so only the top-level handler is there."),
            new QuizQuestion(
                "What should a handler's two lines of report be?",
                null,
                ["A calm line for the player, and the exception's class and message for the developer", "The exception's message, twice", "Just the word Error", "The whole stack trace, for the player"],
                0,
                "The player needs to know the game has to stop; you need what went wrong, to fix it. The next lesson goes deeper into both."),
        ],
        RecapCards =
        [
            new RecapCard("4.2.7.c1", "What is a top-level handler?", "One catch block around the whole program, its last line of defence, which reports any exception nothing else caught."),
            new RecapCard("4.2.7.c2", "How is a program shaped for a top-level handler?", "Its work goes in a method, such as Run, called inside one try block at the top, with catch (Exception ex) and, if you like, a finally block."),
            new RecapCard("4.2.7.c3", "What does the handler do, and then what?", "It tells the player calmly that the game has to stop, keeps the details for the developer, and then the program ends."),
            new RecapCard("4.2.7.c4", "The command loop's catch blocks and the top-level handler: what does each cover?", "The loop deals with one command at a time. The top-level handler covers everything else: starting up, loading, the loop itself, and any bug that gets past the loop."),
        ],
    };

    private static LessonContent MessagesForThePlayerDetailsForYou() => new()
    {
        LessonId = "4.2.8",
        Concept = """
            Every error has two readers. The player needs to know what happened, whether their progress is safe and what to do now, in the game's own voice. You, the programmer, need the exception's class, its message, the exceptions inside it, and what the program was doing at the time. One message can't serve both. `KeyNotFoundException: The given key 'Z04-Q012' was not present in the dictionary.` means nothing to a player, and `Oops! Something went wrong.` gives you nothing to fix.

            So at each edge where exceptions are caught, the command loop and the top-level handler, translate: a message for the player and a report for you, kept apart.

            And never **swallow** an exception: catch it and do nothing with it, so the problem vanishes without a trace. It almost always hides a bug.

            **Why you'd want it.** A player who reads a calm, clear message keeps trusting the game. A programmer who reads a full report fixes the bug in minutes, instead of guessing.

            Think of a garage. The customer hears "your brakes need new pads; it'll be ready by five". The job sheet lists the part numbers, the wear measured and the mechanic's notes. One repair, two readers, two notes.

            **The smallest program:**

            ```
            Dictionary<string, string> quests = new()
            {
                ["Z04-Q011"] = "The miller's lost dog",
            };

            List<string> report = [];
            string[] commands = ["open Z04-Q011", "dance", "open Z04-Q012"];

            foreach (string command in commands)
            {
                try
                {
                    Console.WriteLine(Run(command));
                }
                catch (CommandException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("That page of your journal is torn. Your progress is safe.");
                    report.Add($"While running '{command}': {ex.GetType().Name}: {ex.Message}");
                }
            }

            Console.WriteLine("Details for the developer:");
            foreach (string line in report)
            {
                Console.WriteLine($"  {line}");
            }

            string Run(string command) => command.Split(' ') switch
            {
                ["open", var id] => $"Quest: {quests[id]}",
                _ => throw new CommandException($"I don't know how to '{command}'."),
            };

            class CommandException(string message) : Exception(message)
            {
            }
            ```

            ```text
            Quest: The miller's lost dog
            I don't know how to 'dance'.
            That page of your journal is torn. Your progress is safe.
            Details for the developer:
              While running 'open Z04-Q012': KeyNotFoundException: The given key 'Z04-Q012' was not present in the dictionary.
            ```

            **Piece by piece:**

            - The open commands come from the journal's own list of quests, so a quest the table doesn't have is a mistake in the game's data: a bug.
            - A CommandException's message was written for the player (lesson 4.1.11), so it's shown just as it is.
            - Anything else is a bug. The player gets a calm line, in the game's voice, with no class names. The details go into the report.
            - The report says what was being done, the command, as well as the class and message. Here it's a list printed at the end; a real game writes it to a log file (units 4.7 and 4.9).

            **Writing for the player:**

            - Say what happened, in the game's voice: "That page of your journal is torn."
            - Say whether their progress is safe, but only if it's true.
            - Say what to do next, if there's anything to do.
            - No class names, no stack traces, and no blame.

            **Writing for you:**

            - What was being done: the command, the save slot, the file.
            - The class and Message of the exception, and of every exception inside it (lesson 4.1.9), where the real cause usually is.
            - In a real report, the stack trace too (lesson 4.1.10).

            **Swallowing.** The worst error message is none at all:

            ```
            try
            {
                volume = ReadVolume(settings);
            }
            catch (Exception)
            {
            }
            ```

            If ReadVolume has a bug, nothing is printed, nothing is reported, and the game carries on with the old volume. The player wonders why their setting never sticks, and you have nothing to go on. Every catch block should do something with what it caught: answer the player, add to the report, or pass it on, wrapped or rethrown.

            **The rules:**

            1. Translate at the edges, where exceptions are caught.
            2. Give the player a calm message: what happened, whether progress is safe, what to do now.
            3. Keep the details for yourself: what was being done, and the class and Message of every exception in the chain.
            4. Show an exception's own Message to the player only when it was written for the player, like a CommandException's.
            5. Never swallow an exception.

            **Common mistakes:**

            - Showing a bug's Message to the player, such as `The given key 'Z04-Q012' was not present in the dictionary.`
            - An empty catch block.
            - A catch block that prints `Error.` and carries on. It's nearly as bad as swallowing: the player learns nothing useful, and neither do you.
            - A report that leaves out the inner exceptions.
            - Telling the player their progress is safe when you don't know that it is.
            """,
        UnderTheHood = """
            **Where real reports go.** A real game writes its report to a file the player can find and send you, with the date and time, the game's version, and every exception's stack trace. Units 4.7 and 4.9 show how. Unity keeps a log file of its own, Player.log, holding everything a game's Debug.Log calls wrote, for the same reason.

            **Why keep them apart.** Players' messages get rewritten for tone, and perhaps one day into other languages. Reports have to stay exact and complete. And an exception's message can hold things a player shouldn't see, such as file paths on their own computer.

            **Why swallowing is tempting.** An empty catch block makes a crash go away today. It doesn't fix anything: the bug is still there, now silent, and it usually comes back later as something stranger and harder to trace. When a catch block seems to have nothing to do, ask what really should happen when that exception is thrown.
            """,
        Examples =
        [
            new WorkedExample(
                "Two readers, two messages",
                """
                Dictionary<string, string> quests = new()
                {
                    ["Z04-Q011"] = "The miller's lost dog",
                };

                List<string> report = [];
                string[] commands = ["open Z04-Q011", "dance", "open Z04-Q012"];

                foreach (string command in commands)
                {
                    try
                    {
                        Console.WriteLine(Run(command));
                    }
                    catch (CommandException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("That page of your journal is torn. Your progress is safe.");
                        report.Add($"While running '{command}': {ex.GetType().Name}: {ex.Message}");
                    }
                }

                Console.WriteLine("Details for the developer:");
                foreach (string line in report)
                {
                    Console.WriteLine($"  {line}");
                }

                string Run(string command) => command.Split(' ') switch
                {
                    ["open", var id] => $"Quest: {quests[id]}",
                    _ => throw new CommandException($"I don't know how to '{command}'."),
                };

                class CommandException(string message) : Exception(message)
                {
                }
                """,
                """
                This prints:

                ```text
                Quest: The miller's lost dog
                I don't know how to 'dance'.
                That page of your journal is torn. Your progress is safe.
                Details for the developer:
                  While running 'open Z04-Q012': KeyNotFoundException: The given key 'Z04-Q012' was not present in the dictionary.
                ```

                The program from the Concept. The two catch blocks split the exceptions by reader. A CommandException is the player's own mistake, already explained in words meant for them. Everything else is a bug: the player gets one calm line, and the details go into the report, with the command that was running.

                The order matters, as always: CommandException is derived from Exception, so its block must come first (CS0160 otherwise).

                **Try this:** add `["Z04-Q012"] = "The drowned bell",` to the quests. The torn page is mended, and the report is empty: just the heading, with nothing under it.
                """),
            new WorkedExample(
                "Not swallowed: told and reported",
                """
                List<string> report = [];
                int textSize = 10;

                try
                {
                    textSize = ReadTextSize("size=large");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("Your settings couldn't be read, so the defaults are back.");
                    report.Add($"Reading the text size: {ex.GetType().Name}: {ex.Message}");
                }

                Console.WriteLine($"Text size: {textSize}");
                Console.WriteLine("Details for the developer:");
                foreach (string line in report)
                {
                    Console.WriteLine($"  {line}");
                }

                int ReadTextSize(string setting) => int.Parse(setting.Split('=')[1]);
                """,
                """
                This prints:

                ```text
                Your settings couldn't be read, so the defaults are back.
                Text size: 10
                Details for the developer:
                  Reading the text size: FormatException: The input string 'large' was not in a correct format.
                ```

                Falling back to the default text size is a fair way to carry on: the game is still playable. What makes this catch block right is that it tells both readers. The player knows why their setting changed, and the report says which setting, and what was wrong with it.

                Swallowed, with an empty catch block, the program would print only `Text size: 10`. The player's setting would quietly disappear every time, with no clue anywhere as to why.

                **Try this:** empty the catch block and run it, to see how little is left. Then put the two lines back.
                """),
            new WorkedExample(
                "Every cause, written down",
                """
                List<string> report = [];
                string[] saves = ["Ayla,7", "Bram,x7"];

                for (int i = 0; i < saves.Length; i++)
                {
                    try
                    {
                        Console.WriteLine($"Slot {i + 1}: {Load(saves[i])}");
                    }
                    catch (SaveLoadException ex)
                    {
                        Console.WriteLine($"Slot {i + 1} couldn't be loaded. Your other saves are untouched.");
                        report.Add($"Loading slot {i + 1}:");
                        for (Exception? cause = ex; cause is not null; cause = cause.InnerException)
                        {
                            report.Add($"  {cause.GetType().Name}: {cause.Message}");
                        }
                    }
                }

                Console.WriteLine("Details for the developer:");
                foreach (string line in report)
                {
                    Console.WriteLine(line);
                }

                string Load(string save)
                {
                    string[] parts = save.Split(',');
                    try
                    {
                        return $"{parts[0]}, level {int.Parse(parts[1])}";
                    }
                    catch (FormatException ex)
                    {
                        throw new SaveLoadException($"The save '{save}' couldn't be read.", ex);
                    }
                }

                class SaveLoadException(string message, Exception inner) : Exception(message, inner)
                {
                }
                """,
                """
                This prints:

                ```text
                Slot 1: Ayla, level 7
                Slot 2 couldn't be loaded. Your other saves are untouched.
                Details for the developer:
                Loading slot 2:
                  SaveLoadException: The save 'Bram,x7' couldn't be read.
                  FormatException: The input string 'x7' was not in a correct format.
                ```

                Load wraps int.Parse's FormatException in a SaveLoadException that says which save (lesson 4.1.9). The player's line names the slot and reassures them about the others, and nothing more.

                The report gets everything: what was being done, then a line for each exception in the chain, walked with the for loop from lesson 4.1.9. The outer one says which save; the inner one says exactly what was wrong with it.

                **Try this:** change the report to add only the outer exception's line, and read what's lost: the `x7` that tells you where to look.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 50;
                try
                {
                    gold = int.Parse("fifty");
                }
                catch (FormatException)
                {
                }

                Console.WriteLine($"Gold: {gold}");
                """,
                "What does this print?",
                ["Gold: 50, with no sign that anything went wrong", "Gold: 0", "It crashes with a FormatException", "Gold: fifty"],
                0,
                "int.Parse throws before gold is changed, and the empty catch block swallows the exception. The program carries on as if nothing happened, which is exactly the trouble with swallowing."),
            new PredictQuestion(
                """
                try
                {
                    Dictionary<string, int> prices = new();
                    Console.WriteLine(prices["rope"]);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex is CommandException ? ex.Message : "The trader looks puzzled. Try another item.");
                }

                class CommandException(string message) : Exception(message)
                {
                }
                """,
                "What does this print?",
                ["The trader looks puzzled. Try another item.", "The given key 'rope' was not present in the dictionary.", "0", "It crashes with a KeyNotFoundException"],
                0,
                "The exception is a KeyNotFoundException, not a CommandException, so the player gets the calm line, never the raw message."),
            new PredictQuestion(
                """
                List<string> report = [];
                Exception problem = new InvalidOperationException("Slot 3 couldn't be loaded.", new FormatException("Bad level."));

                for (Exception? cause = problem; cause is not null; cause = cause.InnerException)
                {
                    report.Add(cause.Message);
                }

                Console.WriteLine(string.Join(" / ", report));
                """,
                "What does this print?",
                ["Slot 3 couldn't be loaded. / Bad level.", "Slot 3 couldn't be loaded.", "Bad level. / Slot 3 couldn't be loaded.", "Bad level."],
                0,
                "The loop starts with the outer exception and follows InnerException until it reaches null, so the report has the outer message first, then the cause."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.2.8.e1",
                Tier = ExerciseTier.Core,
                Title = "A message for the player",
                Prompt = """
                    Write a custom exception `CommandException`, and a method `string ForPlayer(Exception ex)` with a switch on the exception:

                    - a CommandException gives back its own Message, which was written for the player;
                    - a KeyNotFoundException gives back `That's missing from the game's records. Your progress is safe.`;
                    - anything else gives back `Something went wrong. Your progress is safe.`

                    Test it on an array of three exceptions, made with new but not thrown: a CommandException saying `I don't know how to 'fly'.`, a KeyNotFoundException with the message `The given key 'Z01-Q009' was not present in the dictionary.`, and a DivideByZeroException:

                    ```text
                    I don't know how to 'fly'.
                    That's missing from the game's records. Your progress is safe.
                    Something went wrong. Your progress is safe.
                    ```
                    """,
                ExpectedOutput = "I don't know how to 'fly'.\nThat's missing from the game's records. Your progress is safe.\nSomething went wrong. Your progress is safe.",
                MustContain = ["string ForPlayer(Exception ex)", "class CommandException", "KeyNotFoundException =>"],
                MustNotContain = ["catch"],
                Hint = "ForPlayer is a switch expression with type patterns: CommandException => ex.Message, KeyNotFoundException => \"...\", and _ => \"...\".",
                Solution = """
                    Exception[] problems =
                    [
                        new CommandException("I don't know how to 'fly'."),
                        new KeyNotFoundException("The given key 'Z01-Q009' was not present in the dictionary."),
                        new DivideByZeroException(),
                    ];

                    foreach (Exception problem in problems)
                    {
                        Console.WriteLine(ForPlayer(problem));
                    }

                    string ForPlayer(Exception ex) => ex switch
                    {
                        CommandException => ex.Message,
                        KeyNotFoundException => "That's missing from the game's records. Your progress is safe.",
                        _ => "Something went wrong. Your progress is safe.",
                    };

                    class CommandException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Don't swallow it",
                Prompt = """
                    The empty catch block swallows the FormatException, so the volume quietly stays at 5 and the report is empty. Make the catch block tell both readers: print `Your sound settings couldn't be read, so the defaults are back.` for the player, and add `Reading the volume: ` with the exception's class and Message to the report. It should print:

                    ```text
                    Your sound settings couldn't be read, so the defaults are back.
                    Volume: 5
                    Details for the developer:
                      Reading the volume: FormatException: The input string 'loud' was not in a correct format.
                    ```
                    """,
                StarterCode = """
                    List<string> report = [];
                    int volume = 5;

                    try
                    {
                        volume = int.Parse("loud");
                    }
                    catch (FormatException)
                    {
                    }

                    Console.WriteLine($"Volume: {volume}");
                    Console.WriteLine("Details for the developer:");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }
                    """,
                ExpectedOutput = "Your sound settings couldn't be read, so the defaults are back.\nVolume: 5\nDetails for the developer:\n  Reading the volume: FormatException: The input string 'loud' was not in a correct format.",
                MustContain = ["catch (FormatException ex)", "report.Add("],
                MustNotContain = ["FormatException:", "'loud' was"],
                Hint = "Name the exception, catch (FormatException ex), so the block can read it. Then report.Add($\"Reading the volume: {ex.GetType().Name}: {ex.Message}\");.",
                Solution = """
                    List<string> report = [];
                    int volume = 5;

                    try
                    {
                        volume = int.Parse("loud");
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine("Your sound settings couldn't be read, so the defaults are back.");
                        report.Add($"Reading the volume: {ex.GetType().Name}: {ex.Message}");
                    }

                    Console.WriteLine($"Volume: {volume}");
                    Console.WriteLine("Details for the developer:");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Every cause in a list",
                Prompt = """
                    Write a method `List<string> Describe(Exception ex)` that gives back one line for each exception in the chain, the outer one first: its class name, a colon and its Message.

                    Test it on `new InvalidOperationException("Slot 2 couldn't be loaded.", new FormatException("The level 'x7' isn't a number."))`, printing each line:

                    ```text
                    InvalidOperationException: Slot 2 couldn't be loaded.
                    FormatException: The level 'x7' isn't a number.
                    ```
                    """,
                ExpectedOutput = "InvalidOperationException: Slot 2 couldn't be loaded.\nFormatException: The level 'x7' isn't a number.",
                MustContain = ["List<string> Describe(Exception ex)", ".InnerException"],
                MustNotContain = ["InvalidOperationException:", "FormatException:"],
                Hint = "A for loop from ex, following InnerException until null, adds $\"{cause.GetType().Name}: {cause.Message}\" for each one.",
                Solution = """
                    Exception problem = new InvalidOperationException("Slot 2 couldn't be loaded.", new FormatException("The level 'x7' isn't a number."));

                    foreach (string line in Describe(problem))
                    {
                        Console.WriteLine(line);
                    }

                    List<string> Describe(Exception ex)
                    {
                        List<string> lines = [];
                        for (Exception? cause = ex; cause is not null; cause = cause.InnerException)
                        {
                            lines.Add($"{cause.GetType().Name}: {cause.Message}");
                        }

                        return lines;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Not that message",
                Prompt = """
                    The trader's menu comes from the game's own data, and the lantern on it has no price: a bug in the data. But the catch block shows the player the exception's own Message, which is meant for programmers, and the report stays empty. Give the player `The trader shrugs: the ITEM has no price tag.` instead, and add `Pricing 'ITEM': ` with the class and Message to the report, so it prints:

                    ```text
                    A rope costs 3 gold.
                    The trader shrugs: the lantern has no price tag.
                    Details for the developer:
                      Pricing 'lantern': KeyNotFoundException: The given key 'lantern' was not present in the dictionary.
                    ```
                    """,
                StarterCode = """
                    List<string> report = [];
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                    };

                    string[] menu = ["rope", "lantern"];
                    foreach (string item in menu)
                    {
                        try
                        {
                            Console.WriteLine($"A {item} costs {prices[item]} gold.");
                        }
                        catch (KeyNotFoundException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }

                    Console.WriteLine("Details for the developer:");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }
                    """,
                ExpectedOutput = "A rope costs 3 gold.\nThe trader shrugs: the lantern has no price tag.\nDetails for the developer:\n  Pricing 'lantern': KeyNotFoundException: The given key 'lantern' was not present in the dictionary.",
                MustContain = ["report.Add("],
                MustNotContain = ["Console.WriteLine(ex.Message)", "the lantern has"],
                Hint = "Two lines in the catch block: a WriteLine with the trader's words, built from item, and a report.Add with item, ex.GetType().Name and ex.Message.",
                Solution = """
                    List<string> report = [];
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                    };

                    string[] menu = ["rope", "lantern"];
                    foreach (string item in menu)
                    {
                        try
                        {
                            Console.WriteLine($"A {item} costs {prices[item]} gold.");
                        }
                        catch (KeyNotFoundException ex)
                        {
                            Console.WriteLine($"The trader shrugs: the {item} has no price tag.");
                            report.Add($"Pricing '{item}': {ex.GetType().Name}: {ex.Message}");
                        }
                    }

                    Console.WriteLine("Details for the developer:");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two catch blocks, two readers",
                Prompt = """
                    Without looking back, write a custom exception `CommandException`, a report list, and a loop over the commands `look`, `fly` and `map`. Each command's answer is printed inside a try block with two catch blocks:

                    - CommandException: print its Message, which is for the player.
                    - Anything else: print `Something went wrong with that command. Your progress is safe.`, and add `While running 'COMMAND': ` with the class and Message to the report.

                    `string Run(string command)` gives `Moss on old stones.` for look, throws a CommandException saying `I don't know how to 'COMMAND'.` for anything it doesn't know, and for map has a bug on purpose: `string[] regions = [];` and then it gives back `$"You are in {regions[0]}."`. Finish by printing the report:

                    ```text
                    Moss on old stones.
                    I don't know how to 'fly'.
                    Something went wrong with that command. Your progress is safe.
                    Details for the developer:
                      While running 'map': IndexOutOfRangeException: Index was outside the bounds of the array.
                    ```
                    """,
                ExpectedOutput = "Moss on old stones.\nI don't know how to 'fly'.\nSomething went wrong with that command. Your progress is safe.\nDetails for the developer:\n  While running 'map': IndexOutOfRangeException: Index was outside the bounds of the array.",
                MustContain = ["class CommandException", "catch (CommandException ex)", "catch (Exception ex)", "report.Add(", "regions[0]"],
                MustNotContain = ["IndexOutOfRangeException:"],
                Hint = "Run needs a block body for map, because it declares the array: a switch statement works, with the throw in its default section. The CommandException block goes above the Exception one.",
                Solution = """
                    List<string> report = [];
                    string[] commands = ["look", "fly", "map"];

                    foreach (string command in commands)
                    {
                        try
                        {
                            Console.WriteLine(Run(command));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Something went wrong with that command. Your progress is safe.");
                            report.Add($"While running '{command}': {ex.GetType().Name}: {ex.Message}");
                        }
                    }

                    Console.WriteLine("Details for the developer:");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }

                    string Run(string command)
                    {
                        switch (command)
                        {
                            case "look":
                                return "Moss on old stones.";
                            case "map":
                                string[] regions = [];
                                return $"You are in {regions[0]}.";
                            default:
                                throw new CommandException($"I don't know how to '{command}'.");
                        }
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Every slot, every cause",
                Prompt = """
                    Write a custom exception `SaveLoadException(string message, Exception inner)`, and `string Load(string save)`, which reads a save such as `Ayla,7` and gives back `NAME, level N`, wrapping int.Parse's FormatException in a SaveLoadException saying `The save 'SAVE' couldn't be read.`

                    Load the saves `Ayla,7`, `Bram,x7` and `Cole,5` in a for loop, printing `Slot N: ` and the result. Catch SaveLoadException to print `Slot N couldn't be loaded. Your other saves are untouched.`, and to add `Loading slot N:` to the report, then a line for each exception in the chain, indented two spaces. Finish by printing the report:

                    ```text
                    Slot 1: Ayla, level 7
                    Slot 2 couldn't be loaded. Your other saves are untouched.
                    Slot 3: Cole, level 5
                    Details for the developer:
                    Loading slot 2:
                      SaveLoadException: The save 'Bram,x7' couldn't be read.
                      FormatException: The input string 'x7' was not in a correct format.
                    ```
                    """,
                ExpectedOutput = "Slot 1: Ayla, level 7\nSlot 2 couldn't be loaded. Your other saves are untouched.\nSlot 3: Cole, level 5\nDetails for the developer:\nLoading slot 2:\n  SaveLoadException: The save 'Bram,x7' couldn't be read.\n  FormatException: The input string 'x7' was not in a correct format.",
                MustContain = ["class SaveLoadException", "catch (SaveLoadException ex)", ".InnerException", "report.Add("],
                MustNotContain = ["SaveLoadException:", "FormatException:"],
                Hint = "The slot number is i + 1. Inside the catch block, a for loop over the chain adds $\"  {cause.GetType().Name}: {cause.Message}\" for each exception.",
                Solution = """
                    List<string> report = [];
                    string[] saves = ["Ayla,7", "Bram,x7", "Cole,5"];

                    for (int i = 0; i < saves.Length; i++)
                    {
                        try
                        {
                            Console.WriteLine($"Slot {i + 1}: {Load(saves[i])}");
                        }
                        catch (SaveLoadException ex)
                        {
                            Console.WriteLine($"Slot {i + 1} couldn't be loaded. Your other saves are untouched.");
                            report.Add($"Loading slot {i + 1}:");
                            for (Exception? cause = ex; cause is not null; cause = cause.InnerException)
                            {
                                report.Add($"  {cause.GetType().Name}: {cause.Message}");
                            }
                        }
                    }

                    Console.WriteLine("Details for the developer:");
                    foreach (string line in report)
                    {
                        Console.WriteLine(line);
                    }

                    string Load(string save)
                    {
                        string[] parts = save.Split(',');
                        try
                        {
                            return $"{parts[0]}, level {int.Parse(parts[1])}";
                        }
                        catch (FormatException ex)
                        {
                            throw new SaveLoadException($"The save '{save}' couldn't be read.", ex);
                        }
                    }

                    class SaveLoadException(string message, Exception inner) : Exception(message, inner)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "More than Error.",
                Prompt = """
                    This loop's catch-all prints `Error.` for everything: the player's own mistake gets no explanation, the bug gets no calm message, and the report stays empty. Give it two catch blocks: CommandException prints its own Message; anything else prints `Something went wrong with that command. Your progress is safe.` and adds `While running 'COMMAND': ` with the class and Message to the report. It should print:

                    ```text
                    You rest by the fire.
                    I don't know how to 'sing'.
                    Something went wrong with that command. Your progress is safe.
                    Details for the developer:
                      While running 'pray': KeyNotFoundException: The given key 'ash' was not present in the dictionary.
                    ```
                    """,
                StarterCode = """
                    List<string> report = [];
                    string[] commands = ["rest", "sing", "pray"];

                    foreach (string command in commands)
                    {
                        try
                        {
                            Console.WriteLine(Run(command));
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("Error.");
                        }
                    }

                    Console.WriteLine("Details for the developer:");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }

                    string Run(string command) => command switch
                    {
                        "rest" => "You rest by the fire.",
                        "pray" => Pray(),
                        _ => throw new CommandException($"I don't know how to '{command}'."),
                    };

                    string Pray()
                    {
                        Dictionary<string, string> shrines = new()
                        {
                            ["oak"] = "The old oak rustles.",
                        };

                        return shrines["ash"];
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }
                    """,
                ExpectedOutput = "You rest by the fire.\nI don't know how to 'sing'.\nSomething went wrong with that command. Your progress is safe.\nDetails for the developer:\n  While running 'pray': KeyNotFoundException: The given key 'ash' was not present in the dictionary.",
                MustContain = ["catch (CommandException ex)", "catch (Exception ex)", "report.Add(", "shrines[\"ash\"]"],
                MustNotContain = ["\"Error.\""],
                Hint = "Replace the one catch block with two: catch (CommandException ex) first, then catch (Exception ex). Leave Pray's bug as it is.",
                Solution = """
                    List<string> report = [];
                    string[] commands = ["rest", "sing", "pray"];

                    foreach (string command in commands)
                    {
                        try
                        {
                            Console.WriteLine(Run(command));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Something went wrong with that command. Your progress is safe.");
                            report.Add($"While running '{command}': {ex.GetType().Name}: {ex.Message}");
                        }
                    }

                    Console.WriteLine("Details for the developer:");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }

                    string Run(string command) => command switch
                    {
                        "rest" => "You rest by the fire.",
                        "pray" => Pray(),
                        _ => throw new CommandException($"I don't know how to '{command}'."),
                    };

                    string Pray()
                    {
                        Dictionary<string, string> shrines = new()
                        {
                            ["oak"] = "The old oak rustles.",
                        };

                        return shrines["ash"];
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The shrine keeper's ledger",
                Prompt = """
                    Put it all together. Write custom exceptions `CommandException` and `SaveLoadException(string message, Exception inner)`, and:

                    - `string Run(string command)`, splitting the command into words: `load SLOT` calls Load, `light` calls Light, and anything else throws a CommandException saying `I don't know how to 'COMMAND'.`
                    - `string Load(string slot)`, with the saves `Ayla,7` and `Bram,x7`. A slot that isn't a number from 1 to the number of saves throws a CommandException saying `There's no slot SLOT.` Otherwise it gives back `NAME is level N.`, wrapping int.Parse's FormatException in a SaveLoadException saying `The save 'SAVE' couldn't be read.`
                    - `string Light()`, with a bug on purpose: a dictionary holding `["torch"] = 2`, from which it reads `stock["candle"]`.
                    - `string ForPlayer(Exception ex)`: for a SaveLoadException, `That save couldn't be loaded. Your other saves are untouched.`; for anything else, `Something went wrong with that command. Your progress is safe.`
                    - `List<string> Describe(Exception ex)`: a line for each exception in the chain.

                    Run the commands `load 1`, `load 2`, `light`, `load 9` and `pray`. A CommandException prints its Message. Anything else prints ForPlayer's line, counts a problem, and adds `While running 'COMMAND':` to the report, then each of Describe's lines indented two spaces. Finish with how many problems there were, then the report:

                    ```text
                    Ayla is level 7.
                    That save couldn't be loaded. Your other saves are untouched.
                    Something went wrong with that command. Your progress is safe.
                    There's no slot 9.
                    I don't know how to 'pray'.
                    2 problems for the developer:
                    While running 'load 2':
                      SaveLoadException: The save 'Bram,x7' couldn't be read.
                      FormatException: The input string 'x7' was not in a correct format.
                    While running 'light':
                      KeyNotFoundException: The given key 'candle' was not present in the dictionary.
                    ```
                    """,
                ExpectedOutput = "Ayla is level 7.\nThat save couldn't be loaded. Your other saves are untouched.\nSomething went wrong with that command. Your progress is safe.\nThere's no slot 9.\nI don't know how to 'pray'.\n2 problems for the developer:\nWhile running 'load 2':\n  SaveLoadException: The save 'Bram,x7' couldn't be read.\n  FormatException: The input string 'x7' was not in a correct format.\nWhile running 'light':\n  KeyNotFoundException: The given key 'candle' was not present in the dictionary.",
                MustContain = ["string ForPlayer(Exception ex)", "List<string> Describe(Exception ex)", "catch (CommandException ex)", "catch (Exception ex)", "stock[\"candle\"]"],
                MustNotContain = ["SaveLoadException:", "2 problems"],
                Hint = "Load checks the slot with int.TryParse and the range first, throwing a CommandException. Then it splits the save and puts int.Parse inside a try, with a catch for FormatException that throws the SaveLoadException.",
                Solution = """
                    List<string> report = [];
                    int problems = 0;
                    string[] saves = ["Ayla,7", "Bram,x7"];
                    string[] commands = ["load 1", "load 2", "light", "load 9", "pray"];

                    foreach (string command in commands)
                    {
                        try
                        {
                            Console.WriteLine(Run(command));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ForPlayer(ex));
                            problems++;
                            report.Add($"While running '{command}':");
                            foreach (string line in Describe(ex))
                            {
                                report.Add($"  {line}");
                            }
                        }
                    }

                    Console.WriteLine($"{problems} problems for the developer:");
                    foreach (string entry in report)
                    {
                        Console.WriteLine(entry);
                    }

                    string Run(string command)
                    {
                        string[] words = command.Split(' ');
                        return words switch
                        {
                            ["load", var slot] => Load(slot),
                            ["light"] => Light(),
                            _ => throw new CommandException($"I don't know how to '{command}'."),
                        };
                    }

                    string Load(string slot)
                    {
                        if (!int.TryParse(slot, out int number) || number < 1 || number > saves.Length)
                        {
                            throw new CommandException($"There's no slot {slot}.");
                        }

                        string save = saves[number - 1];
                        string[] parts = save.Split(',');
                        try
                        {
                            return $"{parts[0]} is level {int.Parse(parts[1])}.";
                        }
                        catch (FormatException ex)
                        {
                            throw new SaveLoadException($"The save '{save}' couldn't be read.", ex);
                        }
                    }

                    string Light()
                    {
                        Dictionary<string, int> stock = new()
                        {
                            ["torch"] = 2,
                        };

                        return $"You light one of your {stock["candle"]} candles.";
                    }

                    string ForPlayer(Exception ex) => ex switch
                    {
                        SaveLoadException => "That save couldn't be loaded. Your other saves are untouched.",
                        _ => "Something went wrong with that command. Your progress is safe.",
                    };

                    List<string> Describe(Exception ex)
                    {
                        List<string> lines = [];
                        for (Exception? cause = ex; cause is not null; cause = cause.InnerException)
                        {
                            lines.Add($"{cause.GetType().Name}: {cause.Message}");
                        }

                        return lines;
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }

                    class SaveLoadException(string message, Exception inner) : Exception(message, inner)
                    {
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.2.8.d1",
                Prompt = """
                    The quest table has no reward for The drowned bell, a gap in the game's data, but the empty catch block swallows the KeyNotFoundException, so nobody would ever know. Report it instead: add `Reward for 'QUEST': ` with the class and Message to the report, so it prints:

                    ```text
                    Rewards: 20 gold
                    Problems reported: 1
                      Reward for 'The drowned bell': KeyNotFoundException: The given key 'The drowned bell' was not present in the dictionary.
                    ```
                    """,
                BrokenCode = """
                    List<string> report = [];
                    Dictionary<string, int> rewards = new()
                    {
                        ["Wolves at the mill"] = 20,
                    };

                    string[] finished = ["Wolves at the mill", "The drowned bell"];
                    int total = 0;
                    foreach (string quest in finished)
                    {
                        try
                        {
                            total += rewards[quest];
                        }
                        catch (KeyNotFoundException)
                        {
                        }
                    }

                    Console.WriteLine($"Rewards: {total} gold");
                    Console.WriteLine($"Problems reported: {report.Count}");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }
                    """,
                ExpectedOutput = "Rewards: 20 gold\nProblems reported: 1\n  Reward for 'The drowned bell': KeyNotFoundException: The given key 'The drowned bell' was not present in the dictionary.",
                Hint = "A catch block that does nothing swallows the problem. Name the exception, and give the block a report.Add line.",
                Solution = """
                    List<string> report = [];
                    Dictionary<string, int> rewards = new()
                    {
                        ["Wolves at the mill"] = 20,
                    };

                    string[] finished = ["Wolves at the mill", "The drowned bell"];
                    int total = 0;
                    foreach (string quest in finished)
                    {
                        try
                        {
                            total += rewards[quest];
                        }
                        catch (KeyNotFoundException ex)
                        {
                            report.Add($"Reward for '{quest}': {ex.GetType().Name}: {ex.Message}");
                        }
                    }

                    Console.WriteLine($"Rewards: {total} gold");
                    Console.WriteLine($"Problems reported: {report.Count}");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.2.8.d2",
                Prompt = """
                    The report only notes the outer exception, so the real cause, the FormatException inside it, is lost. Walk the whole chain, so it prints:

                    ```text
                    Something went wrong. Your progress is safe.
                    Details for the developer:
                      InvalidOperationException: The map row 'B4:deep' couldn't be read.
                      FormatException: The input string 'deep' was not in a correct format.
                    ```
                    """,
                BrokenCode = """
                    List<string> report = [];

                    try
                    {
                        Console.WriteLine($"Depth: {ReadDepth("B4:deep")}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong. Your progress is safe.");
                        report.Add($"{ex.GetType().Name}: {ex.Message}");
                    }

                    Console.WriteLine("Details for the developer:");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }

                    int ReadDepth(string row)
                    {
                        try
                        {
                            return int.Parse(row.Split(':')[1]);
                        }
                        catch (FormatException ex)
                        {
                            throw new InvalidOperationException($"The map row '{row}' couldn't be read.", ex);
                        }
                    }
                    """,
                ExpectedOutput = "Something went wrong. Your progress is safe.\nDetails for the developer:\n  InvalidOperationException: The map row 'B4:deep' couldn't be read.\n  FormatException: The input string 'deep' was not in a correct format.",
                Hint = "Replace the one report.Add with a for loop that starts at ex and follows InnerException until it's null, adding a line for each.",
                Solution = """
                    List<string> report = [];

                    try
                    {
                        Console.WriteLine($"Depth: {ReadDepth("B4:deep")}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Something went wrong. Your progress is safe.");
                        for (Exception? cause = ex; cause is not null; cause = cause.InnerException)
                        {
                            report.Add($"{cause.GetType().Name}: {cause.Message}");
                        }
                    }

                    Console.WriteLine("Details for the developer:");
                    foreach (string line in report)
                    {
                        Console.WriteLine($"  {line}");
                    }

                    int ReadDepth(string row)
                    {
                        try
                        {
                            return int.Parse(row.Split(':')[1]);
                        }
                        catch (FormatException ex)
                        {
                            throw new InvalidOperationException($"The map row '{row}' couldn't be read.", ex);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to swallow an exception?",
                null,
                ["To catch it and do nothing with it, so the problem vanishes without a trace", "To catch it and rethrow it", "To let it reach the top-level handler", "To wrap it in another exception"],
                0,
                "An empty catch block is the usual way. The program carries on as if nothing happened, and the bug hides until it turns up somewhere stranger."),
            new QuizQuestion(
                "A bug's KeyNotFoundException reaches the command loop. What should the player see?",
                null,
                ["A calm line in the game's voice, such as: That page of your journal is torn. Your progress is safe.", "The given key 'Z04-Q012' was not present in the dictionary.", "KeyNotFoundException", "Nothing: the loop should swallow it"],
                0,
                "The exception's own message is written for programmers. The player gets what happened, in plain words, and whether progress is safe; the details go in the report."),
            new QuizQuestion(
                "When is it right to show the player an exception's own Message?",
                null,
                ["When the message was written for the player, like a CommandException's", "Always: it's the most accurate", "Never", "Only for exceptions from .NET"],
                0,
                "Your own exceptions for the player's typing carry messages meant for the player. .NET's messages, and bugs' messages, are for you."),
            new QuizQuestion(
                "What belongs in the developer's report?",
                null,
                ["What was being done, and the class and Message of every exception in the chain", "Only the player's message", "Only the outer exception's class", "Nothing: a report is only for crashes"],
                0,
                "The inner exceptions usually hold the real cause, and knowing what the program was doing tells you where to start looking."),
            new QuizQuestion(
                "Why is a catch block that prints Error. and carries on nearly as bad as an empty one?",
                null,
                ["The player learns nothing useful and you get no details, so the bug still hides", "Because Error. is too long", "Because it rethrows the exception", "It's fine: the player has been told"],
                0,
                "It tells nobody anything they can act on. A good catch block answers the player calmly and keeps the details."),
        ],
        RecapCards =
        [
            new RecapCard("4.2.8.c1", "What does it mean to swallow an exception, and why is it bad?", "To catch it and do nothing with it. The problem vanishes without a trace, so the bug hides and turns up later as something stranger."),
            new RecapCard("4.2.8.c2", "What does the player's message say?", "What happened, in the game's voice; whether their progress is safe, if that's true; and what to do now. No class names or stack traces."),
            new RecapCard("4.2.8.c3", "What does the developer's report hold?", "What was being done, and the class and Message of every exception in the chain, and in a real game the stack trace too."),
            new RecapCard("4.2.8.c4", "Where are exceptions translated into the two messages?", "At the edges where they're caught: the command loop and the top-level handler."),
        ],
    };

    private static LessonContent ProjectTheBlacksmithsOrderDesk() => new()
    {
        LessonId = "4.2.9",
        Concept = """
            **What you'll build:** the order desk at Emberfall's forge, where the player orders weapons, tools and armour from the smith. It puts the whole unit to work: a recipe and a smithy that refuse bad values, argument checks that fail fast, an UnreachableException for a kind nobody planned for, a Try method that finds a recipe, a Result chain that judges every order, a command reader whose refusals are messages for the player, and a top-level handler that reports anything else, with every cause, for you.

            **The forge.** The smith has 20 iron, and you have 40 gold. Her recipes come from the game's recipe table: nails (1 iron, 2 gold, a tool), swords (6 iron, 15 gold, a weapon), axes (5 iron, 12 gold, a weapon) and helms (4 iron, 10 gold, armour). She makes 1 to 10 of a thing at a time.

            **The commands:**

            - `look` shows the smith's iron and your gold.
            - `order ITEM COUNT` judges the order and, if it passes every check, makes it: the iron and the gold are spent, and the work goes on its rack.
            - `quit` leaves the forge. Capitals don't matter in any command.

            **A sample run.** The desk asks with `> `, written with Write, so the sample shows only what it prints. If the player types `look`, `order nails 4`, `order sword 2`, `order sword 3`, `order helm 1`, `order helm lots`, `order lantern 1`, `order nails 12`, `order`, an empty line, `dance`, `order nails 1`, `look` and `quit`, it prints:

            ```text
            THE BLACKSMITH'S ORDER DESK
            Type look, order ITEM COUNT or quit.
            > The smith has 20 iron. You have 40 gold.
            > The smith makes nails x4 for 8 gold, and hangs them on the tool wall.
            > The smith makes sword x2 for 30 gold, and hangs them on the weapon rack.
            > There isn't enough iron for that.
            > You can't afford that.
            > 'lots' isn't a number.
            > The smith doesn't make lantern.
            > She makes 10 at most.
            > Order what? Type order, an item and a number, such as order nails 4.
            > Type look, order ITEM COUNT or quit.
            > I don't know how to 'dance'. Type look, order ITEM COUNT or quit.
            > The smith makes nails x1 for 2 gold, and hangs them on the tool wall.
            > The smith has 3 iron. You have 0 gold.
            > You leave with 0 gold. The smith has 3 iron left.
            The smith banks the fire.
            ```

            **The pieces:**

            - ItemKind and Recipe: what the smith can make. A recipe refuses a blank name, no iron or a negative price, and knows which rack its work hangs on.
            - Smithy: the smith's iron, your purse and the recipes. TryFindRecipe follows the Try pattern. Make fails fast if it's handed a job it can't do, because the checks before it should have stopped that job.
            - Job: one order's recipe and count, with the iron and gold it takes.
            - The result records and ResultExtensions, as in lesson 4.2.6.
            - Desk: Judge runs an order through its chain of checks, and Run turns a line of typing into an answer, or throws a CommandException.
            - The loop and the top-level handler: the program's two edges.

            **The plan:**

            1. The recipe.
            2. The smithy.
            3. Making a job.
            4. Judging an order.
            5. The reader.
            6. The loop.
            7. Loading the table, guarded.
            8. The finished desk.

            Each step starts from your code for the step before. Steps 1 to 5 test the new part with a few lines at the top, which each step replaces. From step 6, the player types. As in lesson 4.1.11, read each line with `Console.ReadLine() ?? "quit"`: when the checks run out of lines to type, ReadLine gives back null, and treating that as quit ends the loop.
            """,
        UnderTheHood = """
            **Sort the problems first.** Before writing a line, list everything that can go wrong at the desk, and give each kind its place:

            - A mistake in the game's own data, such as a recipe row that can't be read: fail fast while loading, wrapped with the row it came from, for the top-level handler to report.
            - Typing the desk can't understand: a CommandException, caught by the loop, whose message is for the player.
            - An order the smith can't make, for want of iron or gold: normal play, so the Result chain answers with a reason.
            - A bug in your own code: argument checks and UnreachableException fail fast, and the top-level handler reports them.

            **Each layer trusts the one before, and still checks.** Judge checks everything an order needs, so in a correct program Make's checks never fire. They stay anyway: if a later change lets a bad job through, Make stops it on the spot, instead of leaving the smith with negative iron.

            **Test the failures.** The sample run tries every way an order can be refused, not only the ones that work. Step 7 goes further and loads a broken table on purpose, so you see the top-level handler do its job before you ever need it. Bugs live at the edges, and so do the checks that catch them.

            **A step at a time.** Run the program after every step. Each step's test lines use what that step added, so when something prints the wrong thing, it's in the code you just wrote.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller desk: the fletcher",
                """
                using System.Diagnostics;

                int arrows = 30;
                string[] typed = ["buy 10", "buy lots", "buy 40", "sell 2", "buy 20"];

                foreach (string line in typed)
                {
                    try
                    {
                        Console.WriteLine($"> {line}: {Answer(line)}");
                    }
                    catch (CommandException ex)
                    {
                        Console.WriteLine($"> {line}: {ex.Message}");
                    }
                }

                string Answer(string line) => line.Split(' ') switch
                {
                    ["buy", var count] => Judge(count).Match(wanted => Sell(wanted), reason => reason.Message),
                    _ => throw new CommandException("The fletcher only sells. Type buy and a number."),
                };

                Result<int> Judge(string text) =>
                    ReadCount(text)
                        .Ensure(count => count >= 1, new Error("too-few", "Buy at least one."))
                        .Ensure(count => count <= arrows, new Error("too-many", "He hasn't that many."));

                Result<int> ReadCount(string text) =>
                    int.TryParse(text, out int count)
                        ? new Ok<int>(count)
                        : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                string Sell(int count)
                {
                    ArgumentOutOfRangeException.ThrowIfGreaterThan(count, arrows);
                    arrows -= count;
                    return $"You buy {count} arrows. {arrows} left in the barrel.";
                }

                static class ResultExtensions
                {
                    public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                    {
                        Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                        _ => result,
                    };

                    public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                    {
                        Ok<T>(var value) => ok(value),
                        Failed<T>(var reason) => failed(reason),
                        _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                    };
                }

                abstract record Result<T>;
                sealed record Ok<T>(T Value) : Result<T>;
                sealed record Failed<T>(Error Reason) : Result<T>;

                record Error(string Code, string Message);

                class CommandException(string message) : Exception(message)
                {
                }
                """,
                """
                This prints:

                ```text
                > buy 10: You buy 10 arrows. 20 left in the barrel.
                > buy lots: 'lots' isn't a number.
                > buy 40: He hasn't that many.
                > sell 2: The fletcher only sells. Type buy and a number.
                > buy 20: You buy 20 arrows. 0 left in the barrel.
                ```

                The shape of steps 4 and 5, for a fletcher instead of a smith. Answer reads the words with a list pattern, and throws a CommandException for anything it can't understand. Judge's chain gives every order that can't be sold a reason. Sell fails fast if it's ever handed more arrows than the barrel holds, which the chain should already have stopped.

                The rule `count <= arrows` reads arrows when the order is judged, so the second buy of 20 is fine: the barrel holds exactly 20 by then.

                **Try this:** add `"buy 1"` at the end. The barrel is empty, so the chain answers `He hasn't that many.`, and Sell is never called.
                """),
            new WorkedExample(
                "Loading a table, guarded",
                """
                string[] herbs = ["sage,3", "mint,2", "rue,two"];

                try
                {
                    Dictionary<string, int> prices = LoadHerbs(herbs);
                    Console.WriteLine($"The apothecary opens with {prices.Count} herbs.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("The apothecary's shutters stay closed today.");
                    Console.WriteLine("Details for the developer:");
                    for (Exception? cause = ex; cause is not null; cause = cause.InnerException)
                    {
                        Console.WriteLine($"  {cause.GetType().Name}: {cause.Message}");
                    }
                }
                finally
                {
                    Console.WriteLine("The street goes quiet.");
                }

                Dictionary<string, int> LoadHerbs(string[] rows)
                {
                    Dictionary<string, int> prices = new();
                    for (int i = 0; i < rows.Length; i++)
                    {
                        string[] parts = rows[i].Split(',');
                        try
                        {
                            prices[parts[0]] = int.Parse(parts[1]);
                        }
                        catch (FormatException ex)
                        {
                            throw new HerbDataException($"Row {i + 1} of the herb table can't be read: '{rows[i]}'.", ex);
                        }
                    }

                    return prices;
                }

                class HerbDataException(string message, Exception inner) : Exception(message, inner)
                {
                }
                """,
                """
                This prints:

                ```text
                The apothecary's shutters stay closed today.
                Details for the developer:
                  HerbDataException: Row 3 of the herb table can't be read: 'rue,two'.
                  FormatException: The input string 'two' was not in a correct format.
                The street goes quiet.
                ```

                The shape of step 7. The herb table is the game's own data, so a row that can't be read is a mistake to fail fast on. LoadHerbs catches int.Parse's FormatException where it happens, and wraps it with the one thing int.Parse didn't know: which row of which table. Nothing else catches it, so it reaches the top-level handler, which gives the player one calm line and you the whole chain.

                The finally block says goodbye either way.

                **Try this:** change `"rue,two"` to `"rue,2"`. The shop opens with 3 herbs, and the street still goes quiet at the end.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] words = ["order", "nails"];
                string answer = words switch
                {
                    ["order", var item, var count] => $"Order {count} {item}",
                    ["order", ..] => "Order what?",
                    _ => "Unknown.",
                };
                Console.WriteLine(answer);
                """,
                "What does this print?",
                ["Order what?", "Order  nails", "Unknown.", "Order nails"],
                0,
                "The first arm needs exactly three words, so two don't match it. The slice in [\"order\", ..] matches order followed by anything, so that's the arm that runs. It's how Run tells an order with something missing from a whole one."),
            new PredictQuestion(
                """
                // The smith has only 3 iron left, and you have 40 gold.
                // Judge checks, in order: a number, at least 1, at most 10,
                // a recipe, enough iron, enough gold.
                string verdict = Desk.Judge(smithy, "nails", "12").Match(job => "Yes", reason => reason.Message);
                Console.WriteLine(verdict);
                """,
                "With this project's Judge, what does this print?",
                ["She makes 10 at most.", "There isn't enough iron for that.", "Yes", "She makes 10 at most. There isn't enough iron for that."],
                0,
                "12 nails break two rules, but the count is checked before the iron. The first rule to fail turns the result into a failure, and every check after it lets that failure past."),
            new PredictQuestion(
                """
                try
                {
                    Console.WriteLine("The desk opens.");
                }
                catch (Exception)
                {
                    Console.WriteLine("The forge has gone cold.");
                }
                finally
                {
                    Console.WriteLine("The smith banks the fire.");
                }
                """,
                "What does this print?",
                ["The desk opens., then The smith banks the fire.", "The desk opens.", "The desk opens., The forge has gone cold., then The smith banks the fire.", "The smith banks the fire."],
                0,
                "Nothing goes wrong, so the catch block is skipped. The finally block runs anyway, which is why the desk's goodbye is the last line of every run."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.2.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the recipe",
                Prompt = """
                    Without looking back, start the program with the comment `// The blacksmith's order desk` and `using System.Diagnostics;`. Those stay in every step from now on.

                    Write `enum ItemKind` with Weapon, Tool and Armour, and a class `Recipe` with:

                    - a constructor `public Recipe(string name, int iron, int price, ItemKind kind)` that refuses, with helpers, a blank name, iron of 0 or less and a negative price, before setting anything;
                    - get-only properties `Name`, `Iron`, `Price` and `Kind`;
                    - `public string Rack()`, a switch on Kind giving `the weapon rack`, `the tool wall` or `the armour stand`, whose `_` arm throws an UnreachableException.

                    After the usings, test it with these lines:

                    ```
                    Recipe nails = new Recipe("nails", 1, 2, ItemKind.Tool);
                    Recipe sword = new Recipe("sword", 6, 15, ItemKind.Weapon);
                    Console.WriteLine($"{nails.Name}: {nails.Iron} iron, {nails.Price} gold, for {nails.Rack()}");
                    Console.WriteLine($"{sword.Name}: {sword.Iron} iron, {sword.Price} gold, for {sword.Rack()}");

                    try
                    {
                        Recipe anvil = new Recipe("anvil", 0, 50, ItemKind.Tool);
                        Console.WriteLine(anvil.Name);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                    }
                    ```

                    It should print:

                    ```text
                    nails: 1 iron, 2 gold, for the tool wall
                    sword: 6 iron, 15 gold, for the weapon rack
                    Refused: iron was 0
                    ```
                    """,
                ExpectedOutput = "nails: 1 iron, 2 gold, for the tool wall\nsword: 6 iron, 15 gold, for the weapon rack\nRefused: iron was 0",
                MustContain = ["// The blacksmith's order desk", "using System.Diagnostics;", "enum ItemKind", "public Recipe(string name, int iron, int price, ItemKind kind)", "public string Rack()", "throw new UnreachableException(", "ThrowIfNegativeOrZero(iron)"],
                MustNotContain = ["1 iron, 2 gold", "iron was"],
                Hint = "Three helper lines open the constructor: ThrowIfNullOrWhiteSpace(name), ThrowIfNegativeOrZero(iron) and ThrowIfNegative(price). Rack is public string Rack() => Kind switch { ... };.",
                Solution = """
                    // The blacksmith's order desk

                    using System.Diagnostics;

                    Recipe nails = new Recipe("nails", 1, 2, ItemKind.Tool);
                    Recipe sword = new Recipe("sword", 6, 15, ItemKind.Weapon);
                    Console.WriteLine($"{nails.Name}: {nails.Iron} iron, {nails.Price} gold, for {nails.Rack()}");
                    Console.WriteLine($"{sword.Name}: {sword.Iron} iron, {sword.Price} gold, for {sword.Rack()}");

                    try
                    {
                        Recipe anvil = new Recipe("anvil", 0, 50, ItemKind.Tool);
                        Console.WriteLine(anvil.Name);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the smithy",
                Prompt = """
                    Now the smithy. Add `using System.Diagnostics.CodeAnalysis;` under the first using, and write a class `Smithy`, above Recipe, with:

                    - a private readonly `Dictionary<string, Recipe>` called `_recipes`;
                    - a constructor `public Smithy(int iron, int purse)` that refuses negative iron or gold, then sets `Iron` and `Purse`, int properties only the class can set;
                    - `public string Look()`, giving back `The smith has I iron. You have G gold.`;
                    - `public void Add(Recipe recipe)`, which refuses null with a helper and stores the recipe by its name;
                    - a Try method, `public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe)`.

                    Replace the test lines with these:

                    ```
                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));
                    Console.WriteLine(smithy.Look());

                    string[] wanted = ["sword", "lantern"];
                    foreach (string name in wanted)
                    {
                        if (smithy.TryFindRecipe(name, out Recipe? recipe))
                        {
                            Console.WriteLine($"{recipe.Name} goes on {recipe.Rack()}.");
                        }
                        else
                        {
                            Console.WriteLine($"No recipe for {name}.");
                        }
                    }
                    ```

                    It should print:

                    ```text
                    The smith has 20 iron. You have 40 gold.
                    sword goes on the weapon rack.
                    No recipe for lantern.
                    ```
                    """,
                StarterCode = """
                    // The blacksmith's order desk

                    using System.Diagnostics;

                    Recipe nails = new Recipe("nails", 1, 2, ItemKind.Tool);
                    Recipe sword = new Recipe("sword", 6, 15, ItemKind.Weapon);
                    Console.WriteLine($"{nails.Name}: {nails.Iron} iron, {nails.Price} gold, for {nails.Rack()}");
                    Console.WriteLine($"{sword.Name}: {sword.Iron} iron, {sword.Price} gold, for {sword.Rack()}");

                    try
                    {
                        Recipe anvil = new Recipe("anvil", 0, 50, ItemKind.Tool);
                        Console.WriteLine(anvil.Name);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Refused: {ex.ParamName} was {ex.ActualValue}");
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }
                    """,
                ExpectedOutput = "The smith has 20 iron. You have 40 gold.\nsword goes on the weapon rack.\nNo recipe for lantern.",
                MustContain = ["using System.Diagnostics.CodeAnalysis;", "class Smithy", "public Smithy(int iron, int purse)", "ArgumentNullException.ThrowIfNull(recipe)", "public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe)"],
                MustNotContain = ["20 iron. You", "goes on the weapon"],
                Hint = "TryFindRecipe can be one line: => _recipes.TryGetValue(name, out recipe);. TryGetValue already promises what NotNullWhen(true) says.",
                Solution = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));
                    Console.WriteLine(smithy.Look());

                    string[] wanted = ["sword", "lantern"];
                    foreach (string name in wanted)
                    {
                        if (smithy.TryFindRecipe(name, out Recipe? recipe))
                        {
                            Console.WriteLine($"{recipe.Name} goes on {recipe.Rack()}.");
                        }
                        else
                        {
                            Console.WriteLine($"No recipe for {name}.");
                        }
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: making a job",
                Prompt = """
                    Now the work. Write a class `Job`, after Recipe, whose constructor `public Job(Recipe plan, int count)` refuses a null plan and a count of 0 or less, with get-only `Plan` and `Count`, and computed properties `Iron` (the recipe's iron times the count) and `Cost` (its price times the count).

                    Then add `public string Make(Job job)` to Smithy, after TryFindRecipe. Its preconditions: the job isn't null, its iron isn't more than the smith's, and its cost isn't more than your purse, each checked with a helper. Something else will check orders before they reach Make, so a job that fails these is a bug. Then it spends the iron and the gold, and gives back `The smith makes NAME xCOUNT for COST gold, and hangs them on RACK.`

                    Replace the test lines with these:

                    ```
                    Smithy smithy = new Smithy(20, 40);
                    Recipe sword = new Recipe("sword", 6, 15, ItemKind.Weapon);
                    smithy.Add(sword);
                    Console.WriteLine(smithy.Make(new Job(sword, 2)));
                    Console.WriteLine(smithy.Look());

                    try
                    {
                        Console.WriteLine(smithy.Make(new Job(sword, 2)));
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.ParamName} was {ex.ActualValue}");
                    }
                    ```

                    It should print:

                    ```text
                    The smith makes sword x2 for 30 gold, and hangs them on the weapon rack.
                    The smith has 8 iron. You have 10 gold.
                    Bug found: job.Iron was 12
                    ```
                    """,
                StarterCode = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));
                    Console.WriteLine(smithy.Look());

                    string[] wanted = ["sword", "lantern"];
                    foreach (string name in wanted)
                    {
                        if (smithy.TryFindRecipe(name, out Recipe? recipe))
                        {
                            Console.WriteLine($"{recipe.Name} goes on {recipe.Rack()}.");
                        }
                        else
                        {
                            Console.WriteLine($"No recipe for {name}.");
                        }
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }
                    """,
                ExpectedOutput = "The smith makes sword x2 for 30 gold, and hangs them on the weapon rack.\nThe smith has 8 iron. You have 10 gold.\nBug found: job.Iron was 12",
                MustContain = ["class Job", "public Job(Recipe plan, int count)", "public string Make(Job job)", "ThrowIfGreaterThan(job.Iron, Iron)", "ThrowIfGreaterThan(job.Cost, Purse)"],
                MustNotContain = ["job.Iron was", "record Job"],
                Hint = "The computed properties are public int Iron => Plan.Iron * Count; and public int Cost => Plan.Price * Count;. In Make, ThrowIfGreaterThan(job.Iron, Iron) names job.Iron in its report.",
                Solution = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    Smithy smithy = new Smithy(20, 40);
                    Recipe sword = new Recipe("sword", 6, 15, ItemKind.Weapon);
                    smithy.Add(sword);
                    Console.WriteLine(smithy.Make(new Job(sword, 2)));
                    Console.WriteLine(smithy.Look());

                    try
                    {
                        Console.WriteLine(smithy.Make(new Job(sword, 2)));
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.ParamName} was {ex.ActualValue}");
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.2.9.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: judging an order",
                Prompt = """
                    Now the checks, as a chain. At the bottom of the file, add the result records with an Error, and ResultExtensions with Bind, Ensure and Match, as in lesson 4.2.6.

                    Then write `static class Desk`, at the top of the classes, with:

                    - `public static Result<Job> Judge(Smithy smithy, string item, string countText)`: ReadCount, then Ensures for `too-few` (`Order at least one.`) and `too-many` (`She makes 10 at most.`), then a Bind to FindJob, then Ensures for `no-iron` (`There isn't enough iron for that.`) and `too-poor` (`You can't afford that.`);
                    - `private static Result<int> ReadCount(string text)`, failing with `not-a-number` and `'TEXT' isn't a number.`;
                    - `private static Result<Job> FindJob(Smithy smithy, string item, int count)`, using TryFindRecipe, and failing with `unknown-item` and `The smith doesn't make ITEM.`

                    Replace the test lines with these:

                    ```
                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));

                    (string Item, string Count)[] orders = [("nails", "4"), ("sword", "4"), ("sword", "3"), ("helm", "1"), ("nails", "x"), ("nails", "0")];
                    foreach ((string item, string count) in orders)
                    {
                        string verdict = Desk.Judge(smithy, item, count).Match(job => $"Yes: {job.Iron} iron, {job.Cost} gold.", reason => reason.Message);
                        Console.WriteLine($"{item} {count}: {verdict}");
                    }
                    ```

                    It should print:

                    ```text
                    nails 4: Yes: 4 iron, 8 gold.
                    sword 4: There isn't enough iron for that.
                    sword 3: You can't afford that.
                    helm 1: The smith doesn't make helm.
                    nails x: 'x' isn't a number.
                    nails 0: Order at least one.
                    ```
                    """,
                StarterCode = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    Smithy smithy = new Smithy(20, 40);
                    Recipe sword = new Recipe("sword", 6, 15, ItemKind.Weapon);
                    smithy.Add(sword);
                    Console.WriteLine(smithy.Make(new Job(sword, 2)));
                    Console.WriteLine(smithy.Look());

                    try
                    {
                        Console.WriteLine(smithy.Make(new Job(sword, 2)));
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.ParamName} was {ex.ActualValue}");
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }
                    """,
                ExpectedOutput = "nails 4: Yes: 4 iron, 8 gold.\nsword 4: There isn't enough iron for that.\nsword 3: You can't afford that.\nhelm 1: The smith doesn't make helm.\nnails x: 'x' isn't a number.\nnails 0: Order at least one.",
                MustContain = ["static class Desk", "public static Result<Job> Judge(Smithy smithy, string item, string countText)", "static class ResultExtensions", ".Bind(", ".Ensure("],
                MustNotContain = ["Yes: 4 iron", "if ("],
                Hint = "Judge is one chain, written with =>. The iron and gold rules read smithy.Iron and smithy.Purse, so they're judged against what's in the forge right now.",
                Solution = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));

                    (string Item, string Count)[] orders = [("nails", "4"), ("sword", "4"), ("sword", "3"), ("helm", "1"), ("nails", "x"), ("nails", "0")];
                    foreach ((string item, string count) in orders)
                    {
                        string verdict = Desk.Judge(smithy, item, count).Match(job => $"Yes: {job.Iron} iron, {job.Cost} gold.", reason => reason.Message);
                        Console.WriteLine($"{item} {count}: {verdict}");
                    }

                    static class Desk
                    {
                        public static Result<Job> Judge(Smithy smithy, string item, string countText) =>
                            ReadCount(countText)
                                .Ensure(count => count >= 1, new Error("too-few", "Order at least one."))
                                .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                                .Bind(count => FindJob(smithy, item, count))
                                .Ensure(job => job.Iron <= smithy.Iron, new Error("no-iron", "There isn't enough iron for that."))
                                .Ensure(job => job.Cost <= smithy.Purse, new Error("too-poor", "You can't afford that."));

                        private static Result<int> ReadCount(string text) =>
                            int.TryParse(text, out int count)
                                ? new Ok<int>(count)
                                : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                        private static Result<Job> FindJob(Smithy smithy, string item, int count) =>
                            smithy.TryFindRecipe(item, out Recipe? recipe)
                                ? new Ok<Job>(new Job(recipe, count))
                                : new Failed<Job>(new Error("unknown-item", $"The smith doesn't make {item}."));
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the reader",
                Prompt = """
                    Now the reader. Write a custom exception `CommandException`, after ItemKind. Then add to the top of Desk:

                    - `public const string Help = "Type look, order ITEM COUNT or quit.";`
                    - `public static string Run(Smithy smithy, string line)`, which trims the line, makes it lower case and splits it into words with `StringSplitOptions.RemoveEmptyEntries`. A switch with list patterns gives back `smithy.Look()` for look; for `order ITEM COUNT`, Judge's result, ended with a Match that makes the job or gives back the reason's Message; and throws a CommandException for `order` with anything else after it (`Order what? Type order, an item and a number, such as order nails 4.`), for no words at all (the Help text), and for anything else (`I don't know how to 'WORD'.`, a space, and the Help text).

                    Replace the test lines with these:

                    ```
                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));

                    string[] tests = ["look", "ORDER nails 4", "order sword 9", "order", "", "dance", "look"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Desk.Run(smithy, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }
                    ```

                    It should print:

                    ```text
                    The smith has 20 iron. You have 40 gold.
                    The smith makes nails x4 for 8 gold, and hangs them on the tool wall.
                    There isn't enough iron for that.
                    Refused: Order what? Type order, an item and a number, such as order nails 4.
                    Refused: Type look, order ITEM COUNT or quit.
                    Refused: I don't know how to 'dance'. Type look, order ITEM COUNT or quit.
                    The smith has 16 iron. You have 32 gold.
                    ```
                    """,
                StarterCode = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));

                    (string Item, string Count)[] orders = [("nails", "4"), ("sword", "4"), ("sword", "3"), ("helm", "1"), ("nails", "x"), ("nails", "0")];
                    foreach ((string item, string count) in orders)
                    {
                        string verdict = Desk.Judge(smithy, item, count).Match(job => $"Yes: {job.Iron} iron, {job.Cost} gold.", reason => reason.Message);
                        Console.WriteLine($"{item} {count}: {verdict}");
                    }

                    static class Desk
                    {
                        public static Result<Job> Judge(Smithy smithy, string item, string countText) =>
                            ReadCount(countText)
                                .Ensure(count => count >= 1, new Error("too-few", "Order at least one."))
                                .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                                .Bind(count => FindJob(smithy, item, count))
                                .Ensure(job => job.Iron <= smithy.Iron, new Error("no-iron", "There isn't enough iron for that."))
                                .Ensure(job => job.Cost <= smithy.Purse, new Error("too-poor", "You can't afford that."));

                        private static Result<int> ReadCount(string text) =>
                            int.TryParse(text, out int count)
                                ? new Ok<int>(count)
                                : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                        private static Result<Job> FindJob(Smithy smithy, string item, int count) =>
                            smithy.TryFindRecipe(item, out Recipe? recipe)
                                ? new Ok<Job>(new Job(recipe, count))
                                : new Failed<Job>(new Error("unknown-item", $"The smith doesn't make {item}."));
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
                ExpectedOutput = "The smith has 20 iron. You have 40 gold.\nThe smith makes nails x4 for 8 gold, and hangs them on the tool wall.\nThere isn't enough iron for that.\nRefused: Order what? Type order, an item and a number, such as order nails 4.\nRefused: Type look, order ITEM COUNT or quit.\nRefused: I don't know how to 'dance'. Type look, order ITEM COUNT or quit.\nThe smith has 16 iron. You have 32 gold.",
                MustContain = ["class CommandException", "public const string Help", "public static string Run(Smithy smithy, string line)", "[\"order\", var item, var count]", "[\"order\", ..]"],
                MustNotContain = ["Refused: Order what", "16 iron"],
                Hint = "The order arm is Judge(smithy, item, count).Match(job => smithy.Make(job), reason => reason.Message). Put [\"order\", var item, var count] above [\"order\", ..], or the slice would catch every order.",
                Solution = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));

                    string[] tests = ["look", "ORDER nails 4", "order sword 9", "order", "", "dance", "look"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Desk.Run(smithy, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    static class Desk
                    {
                        public const string Help = "Type look, order ITEM COUNT or quit.";

                        public static string Run(Smithy smithy, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => smithy.Look(),
                                ["order", var item, var count] => Judge(smithy, item, count).Match(job => smithy.Make(job), reason => reason.Message),
                                ["order", ..] => throw new CommandException("Order what? Type order, an item and a number, such as order nails 4."),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        public static Result<Job> Judge(Smithy smithy, string item, string countText) =>
                            ReadCount(countText)
                                .Ensure(count => count >= 1, new Error("too-few", "Order at least one."))
                                .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                                .Bind(count => FindJob(smithy, item, count))
                                .Ensure(job => job.Iron <= smithy.Iron, new Error("no-iron", "There isn't enough iron for that."))
                                .Ensure(job => job.Cost <= smithy.Purse, new Error("too-poor", "You can't afford that."));

                        private static Result<int> ReadCount(string text) =>
                            int.TryParse(text, out int count)
                                ? new Ok<int>(count)
                                : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                        private static Result<Job> FindJob(Smithy smithy, string item, int count) =>
                            smithy.TryFindRecipe(item, out Recipe? recipe)
                                ? new Ok<Job>(new Job(recipe, count))
                                : new Failed<Job>(new Error("unknown-item", $"The smith doesn't make {item}."));
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the loop",
                Prompt = """
                    Now the player types. Replace the test lines: make the smithy with 20 iron and 40 gold, and add four recipes: nails (1, 2, Tool), sword (6, 15, Weapon), axe (5, 12, Weapon) and helm (4, 10, Armour). Print `THE BLACKSMITH'S ORDER DESK` and the Help text.

                    Then loop: write `> `, read a line with `Console.ReadLine() ?? "quit"`, and stop on `quit`, whatever its capitals. Otherwise print Desk.Run's answer, catching CommandException to print its Message. The loop catches nothing else: anything else is a bug. After the loop, print `You leave with G gold. The smith has I iron left.`

                    The check types `look`, `order nails 4`, `order sword 2`, `order helm 1`, `dance` and `quit`:

                    ```text
                    THE BLACKSMITH'S ORDER DESK
                    Type look, order ITEM COUNT or quit.
                    > The smith has 20 iron. You have 40 gold.
                    > The smith makes nails x4 for 8 gold, and hangs them on the tool wall.
                    > The smith makes sword x2 for 30 gold, and hangs them on the weapon rack.
                    > You can't afford that.
                    > I don't know how to 'dance'. Type look, order ITEM COUNT or quit.
                    > You leave with 2 gold. The smith has 4 iron left.
                    ```
                    """,
                StarterCode = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));

                    string[] tests = ["look", "ORDER nails 4", "order sword 9", "order", "", "dance", "look"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Desk.Run(smithy, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    static class Desk
                    {
                        public const string Help = "Type look, order ITEM COUNT or quit.";

                        public static string Run(Smithy smithy, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => smithy.Look(),
                                ["order", var item, var count] => Judge(smithy, item, count).Match(job => smithy.Make(job), reason => reason.Message),
                                ["order", ..] => throw new CommandException("Order what? Type order, an item and a number, such as order nails 4."),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        public static Result<Job> Judge(Smithy smithy, string item, string countText) =>
                            ReadCount(countText)
                                .Ensure(count => count >= 1, new Error("too-few", "Order at least one."))
                                .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                                .Bind(count => FindJob(smithy, item, count))
                                .Ensure(job => job.Iron <= smithy.Iron, new Error("no-iron", "There isn't enough iron for that."))
                                .Ensure(job => job.Cost <= smithy.Purse, new Error("too-poor", "You can't afford that."));

                        private static Result<int> ReadCount(string text) =>
                            int.TryParse(text, out int count)
                                ? new Ok<int>(count)
                                : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                        private static Result<Job> FindJob(Smithy smithy, string item, int count) =>
                            smithy.TryFindRecipe(item, out Recipe? recipe)
                                ? new Ok<Job>(new Job(recipe, count))
                                : new Failed<Job>(new Error("unknown-item", $"The smith doesn't make {item}."));
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
                ExpectedOutput = "THE BLACKSMITH'S ORDER DESK\nType look, order ITEM COUNT or quit.\n> The smith has 20 iron. You have 40 gold.\n> The smith makes nails x4 for 8 gold, and hangs them on the tool wall.\n> The smith makes sword x2 for 30 gold, and hangs them on the weapon rack.\n> You can't afford that.\n> I don't know how to 'dance'. Type look, order ITEM COUNT or quit.\n> You leave with 2 gold. The smith has 4 iron left.",
                Input = ["look", "order nails 4", "order sword 2", "order helm 1", "dance", "quit"],
                MustContain = ["Console.ReadLine() ?? \"quit\"", "catch (CommandException ex)", "Desk.Help"],
                MustNotContain = ["string[] tests", "You leave with 2", "catch (Exception"],
                Hint = "while (true), with Console.Write(\"> \") at the top. Check line.Trim().ToLower() == \"quit\" and break before calling Run.",
                Solution = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));
                    smithy.Add(new Recipe("axe", 5, 12, ItemKind.Weapon));
                    smithy.Add(new Recipe("helm", 4, 10, ItemKind.Armour));

                    Console.WriteLine("THE BLACKSMITH'S ORDER DESK");
                    Console.WriteLine(Desk.Help);

                    while (true)
                    {
                        Console.Write("> ");
                        string line = Console.ReadLine() ?? "quit";
                        if (line.Trim().ToLower() == "quit")
                        {
                            break;
                        }

                        try
                        {
                            Console.WriteLine(Desk.Run(smithy, line));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }

                    Console.WriteLine($"You leave with {smithy.Purse} gold. The smith has {smithy.Iron} iron left.");

                    static class Desk
                    {
                        public const string Help = "Type look, order ITEM COUNT or quit.";

                        public static string Run(Smithy smithy, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => smithy.Look(),
                                ["order", var item, var count] => Judge(smithy, item, count).Match(job => smithy.Make(job), reason => reason.Message),
                                ["order", ..] => throw new CommandException("Order what? Type order, an item and a number, such as order nails 4."),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        public static Result<Job> Judge(Smithy smithy, string item, string countText) =>
                            ReadCount(countText)
                                .Ensure(count => count >= 1, new Error("too-few", "Order at least one."))
                                .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                                .Bind(count => FindJob(smithy, item, count))
                                .Ensure(job => job.Iron <= smithy.Iron, new Error("no-iron", "There isn't enough iron for that."))
                                .Ensure(job => job.Cost <= smithy.Purse, new Error("too-poor", "You can't afford that."));

                        private static Result<int> ReadCount(string text) =>
                            int.TryParse(text, out int count)
                                ? new Ok<int>(count)
                                : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                        private static Result<Job> FindJob(Smithy smithy, string item, int count) =>
                            smithy.TryFindRecipe(item, out Recipe? recipe)
                                ? new Ok<Job>(new Job(recipe, count))
                                : new Failed<Job>(new Error("unknown-item", $"The smith doesn't make {item}."));
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.9.e7",
                Tier = ExerciseTier.Challenge,
                Title = "Step 7: loading the table, guarded",
                Prompt = """
                    In the game, recipes come from the recipe table, and the whole desk sits inside a top-level handler.

                    - Write a custom exception `RecipeDataException`, after CommandException, with two constructors: one taking a message, and one taking a message and an inner exception.
                    - Write `void LoadRecipes(Smithy smithy, string[] rows)`. For each row, such as `nails,1,2,Tool`, it splits on commas, turns the fourth part into an ItemKind with a switch, throwing a RecipeDataException saying `Row N has an unknown kind: 'KIND'.` for any other, and adds the recipe. It catches int.Parse's FormatException and throws a RecipeDataException saying `Row N of the recipe table can't be read: 'ROW'.`, with the FormatException inside.
                    - Move the desk into `void Open(string[] rows)`: it makes the smithy, calls LoadRecipes instead of adding recipes by hand, and then runs the heading lines, the loop and the last line, as before.
                    - The top-level statements make the table, call `Open(table)` inside a try block, and catch Exception, printing `The forge has gone cold, and the order desk can't go on.`, `Details for the developer:` and a line for each exception in the chain, indented two spaces. A finally block prints `The smith banks the fire.`

                    To see the handler work, start with a mistake in the table's last row:

                    ```
                    string[] table = ["nails,1,2,Tool", "sword,6,15,Weapon", "axe,5,12,Weapon", "helm,four,10,Armour"];
                    ```

                    The desk never opens, and it prints:

                    ```text
                    The forge has gone cold, and the order desk can't go on.
                    Details for the developer:
                      RecipeDataException: Row 4 of the recipe table can't be read: 'helm,four,10,Armour'.
                      FormatException: The input string 'four' was not in a correct format.
                    The smith banks the fire.
                    ```
                    """,
                StarterCode = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    Smithy smithy = new Smithy(20, 40);
                    smithy.Add(new Recipe("nails", 1, 2, ItemKind.Tool));
                    smithy.Add(new Recipe("sword", 6, 15, ItemKind.Weapon));
                    smithy.Add(new Recipe("axe", 5, 12, ItemKind.Weapon));
                    smithy.Add(new Recipe("helm", 4, 10, ItemKind.Armour));

                    Console.WriteLine("THE BLACKSMITH'S ORDER DESK");
                    Console.WriteLine(Desk.Help);

                    while (true)
                    {
                        Console.Write("> ");
                        string line = Console.ReadLine() ?? "quit";
                        if (line.Trim().ToLower() == "quit")
                        {
                            break;
                        }

                        try
                        {
                            Console.WriteLine(Desk.Run(smithy, line));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }

                    Console.WriteLine($"You leave with {smithy.Purse} gold. The smith has {smithy.Iron} iron left.");

                    static class Desk
                    {
                        public const string Help = "Type look, order ITEM COUNT or quit.";

                        public static string Run(Smithy smithy, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => smithy.Look(),
                                ["order", var item, var count] => Judge(smithy, item, count).Match(job => smithy.Make(job), reason => reason.Message),
                                ["order", ..] => throw new CommandException("Order what? Type order, an item and a number, such as order nails 4."),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        public static Result<Job> Judge(Smithy smithy, string item, string countText) =>
                            ReadCount(countText)
                                .Ensure(count => count >= 1, new Error("too-few", "Order at least one."))
                                .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                                .Bind(count => FindJob(smithy, item, count))
                                .Ensure(job => job.Iron <= smithy.Iron, new Error("no-iron", "There isn't enough iron for that."))
                                .Ensure(job => job.Cost <= smithy.Purse, new Error("too-poor", "You can't afford that."));

                        private static Result<int> ReadCount(string text) =>
                            int.TryParse(text, out int count)
                                ? new Ok<int>(count)
                                : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                        private static Result<Job> FindJob(Smithy smithy, string item, int count) =>
                            smithy.TryFindRecipe(item, out Recipe? recipe)
                                ? new Ok<Job>(new Job(recipe, count))
                                : new Failed<Job>(new Error("unknown-item", $"The smith doesn't make {item}."));
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
                ExpectedOutput = "The forge has gone cold, and the order desk can't go on.\nDetails for the developer:\n  RecipeDataException: Row 4 of the recipe table can't be read: 'helm,four,10,Armour'.\n  FormatException: The input string 'four' was not in a correct format.\nThe smith banks the fire.",
                Input = ["look", "quit"],
                MustContain = ["class RecipeDataException", "void LoadRecipes(Smithy smithy, string[] rows)", "void Open(string[] rows)", "catch (Exception ex)", "finally", "\"helm,four,10,Armour\""],
                MustNotContain = ["smithy.Add(new Recipe(\"nails\"", "RecipeDataException:"],
                Hint = "Inside LoadRecipes, put the switch and the Add in a try block with catch (FormatException ex). The handler's loop is for (Exception? cause = ex; cause is not null; cause = cause.InnerException).",
                Solution = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    string[] table = ["nails,1,2,Tool", "sword,6,15,Weapon", "axe,5,12,Weapon", "helm,four,10,Armour"];

                    try
                    {
                        Open(table);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The forge has gone cold, and the order desk can't go on.");
                        Console.WriteLine("Details for the developer:");
                        for (Exception? cause = ex; cause is not null; cause = cause.InnerException)
                        {
                            Console.WriteLine($"  {cause.GetType().Name}: {cause.Message}");
                        }
                    }
                    finally
                    {
                        Console.WriteLine("The smith banks the fire.");
                    }

                    void Open(string[] rows)
                    {
                        Smithy smithy = new Smithy(20, 40);
                        LoadRecipes(smithy, rows);

                        Console.WriteLine("THE BLACKSMITH'S ORDER DESK");
                        Console.WriteLine(Desk.Help);

                        while (true)
                        {
                            Console.Write("> ");
                            string line = Console.ReadLine() ?? "quit";
                            if (line.Trim().ToLower() == "quit")
                            {
                                break;
                            }

                            try
                            {
                                Console.WriteLine(Desk.Run(smithy, line));
                            }
                            catch (CommandException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }

                        Console.WriteLine($"You leave with {smithy.Purse} gold. The smith has {smithy.Iron} iron left.");
                    }

                    void LoadRecipes(Smithy smithy, string[] rows)
                    {
                        for (int i = 0; i < rows.Length; i++)
                        {
                            string[] parts = rows[i].Split(',');
                            try
                            {
                                ItemKind kind = parts[3] switch
                                {
                                    "Weapon" => ItemKind.Weapon,
                                    "Tool" => ItemKind.Tool,
                                    "Armour" => ItemKind.Armour,
                                    _ => throw new RecipeDataException($"Row {i + 1} has an unknown kind: '{parts[3]}'."),
                                };
                                smithy.Add(new Recipe(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), kind));
                            }
                            catch (FormatException ex)
                            {
                                throw new RecipeDataException($"Row {i + 1} of the recipe table can't be read: '{rows[i]}'.", ex);
                            }
                        }
                    }

                    static class Desk
                    {
                        public const string Help = "Type look, order ITEM COUNT or quit.";

                        public static string Run(Smithy smithy, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => smithy.Look(),
                                ["order", var item, var count] => Judge(smithy, item, count).Match(job => smithy.Make(job), reason => reason.Message),
                                ["order", ..] => throw new CommandException("Order what? Type order, an item and a number, such as order nails 4."),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        public static Result<Job> Judge(Smithy smithy, string item, string countText) =>
                            ReadCount(countText)
                                .Ensure(count => count >= 1, new Error("too-few", "Order at least one."))
                                .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                                .Bind(count => FindJob(smithy, item, count))
                                .Ensure(job => job.Iron <= smithy.Iron, new Error("no-iron", "There isn't enough iron for that."))
                                .Ensure(job => job.Cost <= smithy.Purse, new Error("too-poor", "You can't afford that."));

                        private static Result<int> ReadCount(string text) =>
                            int.TryParse(text, out int count)
                                ? new Ok<int>(count)
                                : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                        private static Result<Job> FindJob(Smithy smithy, string item, int count) =>
                            smithy.TryFindRecipe(item, out Recipe? recipe)
                                ? new Ok<Job>(new Job(recipe, count))
                                : new Failed<Job>(new Error("unknown-item", $"The smith doesn't make {item}."));
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }

                    class RecipeDataException : Exception
                    {
                        public RecipeDataException(string message)
                            : base(message)
                        {
                        }

                        public RecipeDataException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new Exercise
            {
                Id = "4.2.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the finished desk",
                Prompt = """
                    Fix the table's last row to `helm,4,10,Armour`. That's the finished project: the handler stays, ready for the next mistake, and does nothing on a good day.

                    The check types the whole sample run: `look`, `order nails 4`, `order sword 2`, `order sword 3`, `order helm 1`, `order helm lots`, `order lantern 1`, `order nails 12`, `order`, an empty line, `dance`, `order nails 1`, `look` and `quit`:

                    ```text
                    THE BLACKSMITH'S ORDER DESK
                    Type look, order ITEM COUNT or quit.
                    > The smith has 20 iron. You have 40 gold.
                    > The smith makes nails x4 for 8 gold, and hangs them on the tool wall.
                    > The smith makes sword x2 for 30 gold, and hangs them on the weapon rack.
                    > There isn't enough iron for that.
                    > You can't afford that.
                    > 'lots' isn't a number.
                    > The smith doesn't make lantern.
                    > She makes 10 at most.
                    > Order what? Type order, an item and a number, such as order nails 4.
                    > Type look, order ITEM COUNT or quit.
                    > I don't know how to 'dance'. Type look, order ITEM COUNT or quit.
                    > The smith makes nails x1 for 2 gold, and hangs them on the tool wall.
                    > The smith has 3 iron. You have 0 gold.
                    > You leave with 0 gold. The smith has 3 iron left.
                    The smith banks the fire.
                    ```
                    """,
                StarterCode = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    string[] table = ["nails,1,2,Tool", "sword,6,15,Weapon", "axe,5,12,Weapon", "helm,four,10,Armour"];

                    try
                    {
                        Open(table);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The forge has gone cold, and the order desk can't go on.");
                        Console.WriteLine("Details for the developer:");
                        for (Exception? cause = ex; cause is not null; cause = cause.InnerException)
                        {
                            Console.WriteLine($"  {cause.GetType().Name}: {cause.Message}");
                        }
                    }
                    finally
                    {
                        Console.WriteLine("The smith banks the fire.");
                    }

                    void Open(string[] rows)
                    {
                        Smithy smithy = new Smithy(20, 40);
                        LoadRecipes(smithy, rows);

                        Console.WriteLine("THE BLACKSMITH'S ORDER DESK");
                        Console.WriteLine(Desk.Help);

                        while (true)
                        {
                            Console.Write("> ");
                            string line = Console.ReadLine() ?? "quit";
                            if (line.Trim().ToLower() == "quit")
                            {
                                break;
                            }

                            try
                            {
                                Console.WriteLine(Desk.Run(smithy, line));
                            }
                            catch (CommandException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }

                        Console.WriteLine($"You leave with {smithy.Purse} gold. The smith has {smithy.Iron} iron left.");
                    }

                    void LoadRecipes(Smithy smithy, string[] rows)
                    {
                        for (int i = 0; i < rows.Length; i++)
                        {
                            string[] parts = rows[i].Split(',');
                            try
                            {
                                ItemKind kind = parts[3] switch
                                {
                                    "Weapon" => ItemKind.Weapon,
                                    "Tool" => ItemKind.Tool,
                                    "Armour" => ItemKind.Armour,
                                    _ => throw new RecipeDataException($"Row {i + 1} has an unknown kind: '{parts[3]}'."),
                                };
                                smithy.Add(new Recipe(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), kind));
                            }
                            catch (FormatException ex)
                            {
                                throw new RecipeDataException($"Row {i + 1} of the recipe table can't be read: '{rows[i]}'.", ex);
                            }
                        }
                    }

                    static class Desk
                    {
                        public const string Help = "Type look, order ITEM COUNT or quit.";

                        public static string Run(Smithy smithy, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => smithy.Look(),
                                ["order", var item, var count] => Judge(smithy, item, count).Match(job => smithy.Make(job), reason => reason.Message),
                                ["order", ..] => throw new CommandException("Order what? Type order, an item and a number, such as order nails 4."),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        public static Result<Job> Judge(Smithy smithy, string item, string countText) =>
                            ReadCount(countText)
                                .Ensure(count => count >= 1, new Error("too-few", "Order at least one."))
                                .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                                .Bind(count => FindJob(smithy, item, count))
                                .Ensure(job => job.Iron <= smithy.Iron, new Error("no-iron", "There isn't enough iron for that."))
                                .Ensure(job => job.Cost <= smithy.Purse, new Error("too-poor", "You can't afford that."));

                        private static Result<int> ReadCount(string text) =>
                            int.TryParse(text, out int count)
                                ? new Ok<int>(count)
                                : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                        private static Result<Job> FindJob(Smithy smithy, string item, int count) =>
                            smithy.TryFindRecipe(item, out Recipe? recipe)
                                ? new Ok<Job>(new Job(recipe, count))
                                : new Failed<Job>(new Error("unknown-item", $"The smith doesn't make {item}."));
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }

                    class RecipeDataException : Exception
                    {
                        public RecipeDataException(string message)
                            : base(message)
                        {
                        }

                        public RecipeDataException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
                ExpectedOutput = "THE BLACKSMITH'S ORDER DESK\nType look, order ITEM COUNT or quit.\n> The smith has 20 iron. You have 40 gold.\n> The smith makes nails x4 for 8 gold, and hangs them on the tool wall.\n> The smith makes sword x2 for 30 gold, and hangs them on the weapon rack.\n> There isn't enough iron for that.\n> You can't afford that.\n> 'lots' isn't a number.\n> The smith doesn't make lantern.\n> She makes 10 at most.\n> Order what? Type order, an item and a number, such as order nails 4.\n> Type look, order ITEM COUNT or quit.\n> I don't know how to 'dance'. Type look, order ITEM COUNT or quit.\n> The smith makes nails x1 for 2 gold, and hangs them on the tool wall.\n> The smith has 3 iron. You have 0 gold.\n> You leave with 0 gold. The smith has 3 iron left.\nThe smith banks the fire.",
                Input = ["look", "order nails 4", "order sword 2", "order sword 3", "order helm 1", "order helm lots", "order lantern 1", "order nails 12", "order", "", "dance", "order nails 1", "look", "quit"],
                MustContain = ["\"helm,4,10,Armour\"", "catch (Exception ex)", "catch (CommandException ex)", "void LoadRecipes(Smithy smithy, string[] rows)"],
                MustNotContain = ["helm,four", "You leave with 0"],
                Hint = "Only the table changes. Then follow the gold: 40, less 8 for the nails and 30 for the swords, leaves 2, which is why the helm is refused.",
                Solution = """
                    // The blacksmith's order desk

                    using System.Diagnostics;
                    using System.Diagnostics.CodeAnalysis;

                    string[] table = ["nails,1,2,Tool", "sword,6,15,Weapon", "axe,5,12,Weapon", "helm,4,10,Armour"];

                    try
                    {
                        Open(table);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The forge has gone cold, and the order desk can't go on.");
                        Console.WriteLine("Details for the developer:");
                        for (Exception? cause = ex; cause is not null; cause = cause.InnerException)
                        {
                            Console.WriteLine($"  {cause.GetType().Name}: {cause.Message}");
                        }
                    }
                    finally
                    {
                        Console.WriteLine("The smith banks the fire.");
                    }

                    void Open(string[] rows)
                    {
                        Smithy smithy = new Smithy(20, 40);
                        LoadRecipes(smithy, rows);

                        Console.WriteLine("THE BLACKSMITH'S ORDER DESK");
                        Console.WriteLine(Desk.Help);

                        while (true)
                        {
                            Console.Write("> ");
                            string line = Console.ReadLine() ?? "quit";
                            if (line.Trim().ToLower() == "quit")
                            {
                                break;
                            }

                            try
                            {
                                Console.WriteLine(Desk.Run(smithy, line));
                            }
                            catch (CommandException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }

                        Console.WriteLine($"You leave with {smithy.Purse} gold. The smith has {smithy.Iron} iron left.");
                    }

                    void LoadRecipes(Smithy smithy, string[] rows)
                    {
                        for (int i = 0; i < rows.Length; i++)
                        {
                            string[] parts = rows[i].Split(',');
                            try
                            {
                                ItemKind kind = parts[3] switch
                                {
                                    "Weapon" => ItemKind.Weapon,
                                    "Tool" => ItemKind.Tool,
                                    "Armour" => ItemKind.Armour,
                                    _ => throw new RecipeDataException($"Row {i + 1} has an unknown kind: '{parts[3]}'."),
                                };
                                smithy.Add(new Recipe(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), kind));
                            }
                            catch (FormatException ex)
                            {
                                throw new RecipeDataException($"Row {i + 1} of the recipe table can't be read: '{rows[i]}'.", ex);
                            }
                        }
                    }

                    static class Desk
                    {
                        public const string Help = "Type look, order ITEM COUNT or quit.";

                        public static string Run(Smithy smithy, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => smithy.Look(),
                                ["order", var item, var count] => Judge(smithy, item, count).Match(job => smithy.Make(job), reason => reason.Message),
                                ["order", ..] => throw new CommandException("Order what? Type order, an item and a number, such as order nails 4."),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        public static Result<Job> Judge(Smithy smithy, string item, string countText) =>
                            ReadCount(countText)
                                .Ensure(count => count >= 1, new Error("too-few", "Order at least one."))
                                .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                                .Bind(count => FindJob(smithy, item, count))
                                .Ensure(job => job.Iron <= smithy.Iron, new Error("no-iron", "There isn't enough iron for that."))
                                .Ensure(job => job.Cost <= smithy.Purse, new Error("too-poor", "You can't afford that."));

                        private static Result<int> ReadCount(string text) =>
                            int.TryParse(text, out int count)
                                ? new Ok<int>(count)
                                : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                        private static Result<Job> FindJob(Smithy smithy, string item, int count) =>
                            smithy.TryFindRecipe(item, out Recipe? recipe)
                                ? new Ok<Job>(new Job(recipe, count))
                                : new Failed<Job>(new Error("unknown-item", $"The smith doesn't make {item}."));
                    }

                    class Smithy
                    {
                        private readonly Dictionary<string, Recipe> _recipes = new();

                        public Smithy(int iron, int purse)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(purse);

                            Iron = iron;
                            Purse = purse;
                        }

                        public int Iron { get; private set; }
                        public int Purse { get; private set; }

                        public string Look() => $"The smith has {Iron} iron. You have {Purse} gold.";

                        public void Add(Recipe recipe)
                        {
                            ArgumentNullException.ThrowIfNull(recipe);
                            _recipes[recipe.Name] = recipe;
                        }

                        public bool TryFindRecipe(string name, [NotNullWhen(true)] out Recipe? recipe) => _recipes.TryGetValue(name, out recipe);

                        public string Make(Job job)
                        {
                            ArgumentNullException.ThrowIfNull(job);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Iron, Iron);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(job.Cost, Purse);

                            Iron -= job.Iron;
                            Purse -= job.Cost;
                            return $"The smith makes {job.Plan.Name} x{job.Count} for {job.Cost} gold, and hangs them on {job.Plan.Rack()}.";
                        }
                    }

                    class Recipe
                    {
                        public Recipe(string name, int iron, int price, ItemKind kind)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iron);
                            ArgumentOutOfRangeException.ThrowIfNegative(price);

                            Name = name;
                            Iron = iron;
                            Price = price;
                            Kind = kind;
                        }

                        public string Name { get; }
                        public int Iron { get; }
                        public int Price { get; }
                        public ItemKind Kind { get; }

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    class Job
                    {
                        public Job(Recipe plan, int count)
                        {
                            ArgumentNullException.ThrowIfNull(plan);
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

                            Plan = plan;
                            Count = count;
                        }

                        public Recipe Plan { get; }
                        public int Count { get; }
                        public int Iron => Plan.Iron * Count;
                        public int Cost => Plan.Price * Count;
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }

                    class CommandException(string message) : Exception(message)
                    {
                    }

                    class RecipeDataException : Exception
                    {
                        public RecipeDataException(string message)
                            : base(message)
                        {
                        }

                        public RecipeDataException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }

                    static class ResultExtensions
                    {
                        public static Result<TResult> Bind<T, TResult>(this Result<T> result, Func<T, Result<TResult>> next) => result switch
                        {
                            Ok<T>(var value) => next(value),
                            Failed<T>(var reason) => new Failed<TResult>(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };

                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.2.9.d1",
                Prompt = """
                    This prints one line, then crashes with an ArgumentOutOfRangeException from MakeSwords. MakeSwords is right to refuse: the smith hasn't the iron for 3 swords, and a job like that should never reach it. The bug is in the chain, which forgot to check the iron. Add the missing Ensure, with the code `no-iron` and the message `There isn't enough iron for that.`, so it prints:

                    ```text
                    The smith makes sword x1. Iron left: 4.
                    There isn't enough iron for that.
                    ```
                    """,
                BrokenCode = """
                    using System.Diagnostics;

                    Forge forge = new Forge(10);
                    string[] counts = ["1", "3"];

                    foreach (string text in counts)
                    {
                        string line = ReadCount(text)
                            .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                            .Match(count => forge.MakeSwords(count), reason => reason.Message);
                        Console.WriteLine(line);
                    }

                    Result<int> ReadCount(string text) =>
                        int.TryParse(text, out int count)
                            ? new Ok<int>(count)
                            : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                    class Forge(int iron)
                    {
                        private const int IronPerSword = 6;

                        public int Iron { get; private set; } = iron;

                        public string MakeSwords(int count)
                        {
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(count * IronPerSword, Iron);
                            Iron -= count * IronPerSword;
                            return $"The smith makes sword x{count}. Iron left: {Iron}.";
                        }
                    }

                    static class ResultExtensions
                    {
                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
                ExpectedOutput = "The smith makes sword x1. Iron left: 4.\nThere isn't enough iron for that.",
                Hint = "The new step goes between the existing Ensure and Match. Its rule is count => count * 6 <= forge.Iron.",
                Solution = """
                    using System.Diagnostics;

                    Forge forge = new Forge(10);
                    string[] counts = ["1", "3"];

                    foreach (string text in counts)
                    {
                        string line = ReadCount(text)
                            .Ensure(count => count <= 10, new Error("too-many", "She makes 10 at most."))
                            .Ensure(count => count * 6 <= forge.Iron, new Error("no-iron", "There isn't enough iron for that."))
                            .Match(count => forge.MakeSwords(count), reason => reason.Message);
                        Console.WriteLine(line);
                    }

                    Result<int> ReadCount(string text) =>
                        int.TryParse(text, out int count)
                            ? new Ok<int>(count)
                            : new Failed<int>(new Error("not-a-number", $"'{text}' isn't a number."));

                    class Forge(int iron)
                    {
                        private const int IronPerSword = 6;

                        public int Iron { get; private set; } = iron;

                        public string MakeSwords(int count)
                        {
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(count * IronPerSword, Iron);
                            Iron -= count * IronPerSword;
                            return $"The smith makes sword x{count}. Iron left: {Iron}.";
                        }
                    }

                    static class ResultExtensions
                    {
                        public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> rule, Error error) => result switch
                        {
                            Ok<T>(var value) when !rule(value) => new Failed<T>(error),
                            _ => result,
                        };

                        public static TResult Match<T, TResult>(this Result<T> result, Func<T, TResult> ok, Func<Error, TResult> failed) => result switch
                        {
                            Ok<T>(var value) => ok(value),
                            Failed<T>(var reason) => failed(reason),
                            _ => throw new UnreachableException($"A result nobody planned for: {result}."),
                        };
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(Error Reason) : Result<T>;

                    record Error(string Code, string Message);
                    """,
            },
            new DebugDrill
            {
                Id = "4.2.9.d2",
                Prompt = """
                    This prints one line, then crashes with `UnreachableException: A kind nobody planned for: Armour.`: armour was added to ItemKind, and Rack was never told. The alarm did its job. Give Rack the arm it's missing, `the armour stand`, so it prints:

                    ```text
                    nails: the tool wall
                    helm: the armour stand
                    ```
                    """,
                BrokenCode = """
                    using System.Diagnostics;

                    Recipe[] recipes = [new Recipe("nails", ItemKind.Tool), new Recipe("helm", ItemKind.Armour)];
                    foreach (Recipe recipe in recipes)
                    {
                        Console.WriteLine($"{recipe.Name}: {recipe.Rack()}");
                    }

                    class Recipe(string name, ItemKind kind)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }
                    """,
                ExpectedOutput = "nails: the tool wall\nhelm: the armour stand",
                Hint = "Keep the _ arm as it is: it's what found this bug. The new arm goes above it.",
                Solution = """
                    using System.Diagnostics;

                    Recipe[] recipes = [new Recipe("nails", ItemKind.Tool), new Recipe("helm", ItemKind.Armour)];
                    foreach (Recipe recipe in recipes)
                    {
                        Console.WriteLine($"{recipe.Name}: {recipe.Rack()}");
                    }

                    class Recipe(string name, ItemKind kind)
                    {
                        public string Name { get; } = name;
                        public ItemKind Kind { get; } = kind;

                        public string Rack() => Kind switch
                        {
                            ItemKind.Weapon => "the weapon rack",
                            ItemKind.Tool => "the tool wall",
                            ItemKind.Armour => "the armour stand",
                            _ => throw new UnreachableException($"A kind nobody planned for: {Kind}."),
                        };
                    }

                    enum ItemKind
                    {
                        Weapon,
                        Tool,
                        Armour,
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A row of the recipe table can't be read. Where does that problem end up?",
                null,
                ["Wrapped in a RecipeDataException by LoadRecipes, and reported by the top-level handler", "In the loop's catch block, as a message for the player", "In the Result chain, as a reason", "Nowhere: LoadRecipes skips the row"],
                0,
                "A mistake in the game's own data fails fast while loading. LoadRecipes adds which row it was, and since the desk can't open without its recipes, only the top-level handler is left to report it."),
            new QuizQuestion(
                "Why is You can't afford that. an answer from the chain, and not an exception?",
                null,
                ["Running short of gold is normal play, so it's handed back as a reason", "Because exceptions can't hold numbers", "Because Make can't throw", "Because the loop has no catch block"],
                0,
                "Ask whether it could happen when every line of code is right. It could: players run out of gold all the time. So it's an outcome, not a bug."),
            new QuizQuestion(
                "Judge already checks the iron and the gold. Why does Make check them again?",
                null,
                ["So that if a later change lets a bad job through, Make fails fast instead of leaving negative iron", "Because Judge's checks don't work", "To give the player a second message", "It shouldn't: the checks are dead code"],
                0,
                "In a correct program Make's checks never fire. They're preconditions: cheap insurance that turns a future bug into an exception at the right place."),
            new QuizQuestion(
                "Which exception does the loop catch, and why only that one?",
                null,
                ["CommandException: it means the player's typing couldn't be understood, and its message is for them. Anything else is a bug for the top-level handler", "Exception, so nothing can end the desk", "FormatException, for numbers the player types", "None: the top-level handler catches everything"],
                0,
                "Each edge catches what it can deal with. The loop can answer the player and carry on; a bug means the desk's state may be wrong, so it goes to the top."),
            new QuizQuestion(
                "What does the finally block at the top do?",
                null,
                ["Says goodbye, whether the desk ran to the end or the handler stopped it", "Catches the exceptions the handler missed", "Runs only when there's a bug", "Runs before the try block"],
                0,
                "A finally block always runs as the try statement is left, so the smith banks the fire on a good day and a bad one."),
        ],
        RecapCards =
        [
            new RecapCard("4.2.9.c1", "At the order desk, where does each kind of problem go?", "Data mistakes fail fast while loading and reach the top-level handler; typing the desk can't understand is a CommandException for the loop; orders that can't be made are reasons from the chain; bugs fail fast and reach the top-level handler."),
            new RecapCard("4.2.9.c2", "Why did Make keep its checks when Judge checked first?", "They're preconditions: they never fire in a correct program, and if a later change lets a bad job through, they stop it at once."),
            new RecapCard("4.2.9.c3", "How did the desk report a broken recipe table?", "LoadRecipes wrapped the FormatException in a RecipeDataException naming the row, and the top-level handler printed a calm line for the player and every exception in the chain for the developer."),
            new RecapCard("4.2.9.c4", "What were the desk's two edges?", "The loop, which caught CommandException around each command and carried on, and the top-level handler around everything, which reported anything else and ended."),
        ],
    };
}
