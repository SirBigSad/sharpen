namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 3.5, Delegates: values that hold methods. Delegate types of your own, and calling a delegate; swapping and
/// emptying one, with Invoke and ?.Invoke; method groups, including instance methods and List&lt;T&gt;.Sort with a
/// Comparison&lt;T&gt;; .NET's Func and Action, and List&lt;T&gt;.ForEach; Predicate&lt;T&gt; with Find, FindAll, FindIndex,
/// Exists, TrueForAll and RemoveAll; methods of your own with delegate parameters; multicast delegates; and callbacks,
/// ending with abilities as delegates in a training yard. It's for someone who has finished Parts 1 and 2 and units 3.1
/// to 3.4. Delegates hold named methods only, passed by name as method groups from lesson 3.5.3: lambdas come in unit
/// 3.6, events in 3.7 and LINQ in 3.8. Every program prints the same thing on every run.
/// </summary>
internal static class Unit_3_5
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        DelegatesMethodsInVariables(),
        SwappingAndEmptyingADelegate(),
        MethodGroups(),
        FuncAndAction(),
        PredicateFindAndRemoveAll(),
        DelegatesAsParameters(),
        MulticastDelegates(),
        Callbacks(),
        ProjectAbilitiesAsDelegates(),
    ];

    private static LessonContent DelegatesMethodsInVariables() => new()
    {
        LessonId = "3.5.1",
        Concept = """
            Every variable so far has held a value: a number, some text, an object, a list. A variable can hold a method, too. A **delegate** is a value that holds a method, so a variable can keep a method and call it later.

            **Why you'd want it.** Think of the action bar in a game. Slot 1 holds whichever attack the player put there: a slash today, a fireball tomorrow. The code for a round doesn't care which. It says "use what's in slot 1". Without delegates, that code would need an if or a switch over every attack in the game, and every new attack would mean changing it. With a delegate, the slot holds the attack itself.

            Think of a spell scroll. A wizard writes a spell into it, and whoever reads it later casts that spell without needing to know it. Each scroll is made for one kind of spell: a scroll for spells cast on one target won't take a spell that needs two.

            **The smallest program with a delegate:**

            ```
            Attack attack = new Attack(Slash);
            Console.WriteLine(attack(10));

            int Slash(int power) => power + 2;

            delegate int Attack(int power);
            ```

            ```text
            12
            ```

            **Piece by piece:**

            - `delegate int Attack(int power);` declares a **delegate type**: a type declared with the delegate keyword, which says the parameters and return type its methods must have. It reads like the first line of a method, with `delegate` in front and a semicolon instead of a body. This one is called Attack, and it holds methods that take one int and give back an int.
            - It's a type, like a class or a record, so it goes at the bottom of the file, after the statements and the methods.
            - `int Slash(int power) => power + 2;` is an ordinary method. It fits Attack: one int in, one int back.
            - `new Attack(Slash)` makes a delegate of type Attack that holds Slash. Look closely: `Slash` has no brackets. You aren't calling it here, you're naming it, so the delegate can call it later.
            - `Attack attack = ...` keeps the delegate in a variable of type Attack, like any other value.
            - `attack(10)` calls whatever method the delegate holds, and hands it 10. It holds Slash, so Slash runs and gives back 12. Calling through a delegate looks just like calling a method.

            **What fits.** A delegate type only holds methods of its shape: the same parameter types, in the same order, and the same return type. Names don't matter. Attack can hold Slash, or Stab, or a method whose parameter is called strength. It can't hold a method that takes a string, takes two ints, or gives back nothing.

            **Same type, different methods.** Two delegates of one type can hold two different methods:

            ```
            Attack slash = new Attack(Slash);
            Attack stab = new Attack(Stab);
            Console.WriteLine($"Slash: {slash(10)}");
            Console.WriteLine($"Stab: {stab(10)}");

            int Slash(int power) => power + 2;
            int Stab(int power) => power * 2;

            delegate int Attack(int power);
            ```

            ```text
            Slash: 12
            Stab: 20
            ```

            Code that is handed an Attack can use either one without knowing which it has. That's the action bar: each slot is an Attack.

            **Delegates are values.** Like any value, a delegate can go in a variable, an array, a list, a field or a property. An array of Attacks is a row of slots: `Attack[] bar = [new Attack(Slash), new Attack(Stab)];`, and `bar[1](10)` calls the method in the second slot.

            **The rules:**

            1. Declare a delegate type with `delegate`, a return type, a name and the parameters, ending with a semicolon. Put it at the bottom of the file, with your other types.
            2. A delegate of that type can hold any method with the same parameter types, in the same order, and the same return type.
            3. `new Attack(Slash)` makes one. The method's name goes in the brackets, with no brackets of its own.
            4. Call the delegate as you'd call a method: `attack(10)`.
            5. A delegate is a value: keep it in a variable, an array, a list, a field or a property.

            **Common mistakes:**

            - Calling the method instead of naming it: `new Attack(Slash(10))` runs Slash and hands its answer, an int, to new. That's **CS0149**, Method name expected.
            - A method whose parameters don't fit: `new Attack(Shout)`, when Shout takes a string, is **CS0123**, No overload for 'Shout' matches delegate 'Attack'.
            - A method whose parameters fit but whose return type doesn't, such as one that gives back nothing: **CS0407**, the method has the wrong return type.
            - Declaring the delegate type above the top-level statements: **CS8803**, Top-level statements must precede namespace and type declarations.
            - Calling the delegate with the wrong arguments: `attack("ten")` is **CS1503**, just as it would be for the method itself.
            """,
        UnderTheHood = """
            **A delegate type is a class.** The line `delegate int Attack(int power);` makes the compiler write a whole class called Attack for you. It's sealed (lesson 2.8.8) and based on a .NET class called MulticastDelegate; lesson 3.5.7 shows what the "multicast" is for. So Attack is a reference type: `new Attack(Slash)` makes an object on the heap, and the variable holds a reference to it (unit 2.5). Copy the variable, and both copies refer to the same delegate.

            **What's inside.** A delegate object remembers which method to call. When the method is an instance method, it also remembers which object to call it on. Lesson 3.5.3 puts that to work.

            **Checked before it runs.** The compiler checks every delegate against its type before the program runs, so a delegate can only ever hold a method that its calls fit. Calling `attack(10)` always hands the method exactly one int, and always gets an int back. That's why delegates are called type-safe.

            **Calling it.** `attack(10)` looks like calling a method, and it is. The compiler gives every delegate type a method that calls whatever the delegate holds, and turns `attack(10)` into a call to it. The next lesson shows that method by name.
            """,
        Examples =
        [
            new WorkedExample(
                "One attack in a variable",
                """
                Attack attack = new Attack(Slash);

                Console.WriteLine($"You slash for {attack(10)} damage.");
                Console.WriteLine($"You slash again for {attack(15)} damage.");

                int Slash(int power) => power + 2;

                delegate int Attack(int power);
                """,
                """
                This prints:

                ```text
                You slash for 12 damage.
                You slash again for 17 damage.
                ```

                The last line declares the delegate type Attack: methods that take an int and give back an int. Slash fits. The first line makes an Attack that holds Slash, without calling it, and keeps it in `attack`. Each `attack(...)` then calls Slash with its number: 10 + 2 is 12, and 15 + 2 is 17.

                **Try this:** change Slash to give back `power * 3`. Both lines change, and neither call has to.
                """),
            new WorkedExample(
                "Three methods, one type",
                """
                Attack slash = new Attack(Slash);
                Attack stab = new Attack(Stab);
                Attack bash = new Attack(Bash);

                Console.WriteLine($"Slash: {slash(10)}");
                Console.WriteLine($"Stab: {stab(10)}");
                Console.WriteLine($"Bash: {bash(10)}");

                int Slash(int power) => power + 2;
                int Stab(int power) => power * 2;
                int Bash(int power) => power - 1;

                delegate int Attack(int power);
                """,
                """
                This prints:

                ```text
                Slash: 12
                Stab: 20
                Bash: 9
                ```

                All three methods take an int and give back an int, so all three fit Attack. Each variable holds a different one, and the calls look the same: a variable, brackets and a number. Which method runs depends only on what the variable holds.

                **Try this:** add a fourth method, `int Kick(int power) => power + 5;`, and an Attack called `kick` that holds it.
                """),
            new WorkedExample(
                "An action bar",
                """
                Attack[] bar = [new Attack(Slash), new Attack(Stab), new Attack(Bash)];
                string[] names = ["Slash", "Stab", "Bash"];

                for (int slot = 0; slot < bar.Length; slot++)
                {
                    Console.WriteLine($"{slot + 1}. {names[slot]}: {bar[slot](10)} damage");
                }

                int Slash(int power) => power + 2;
                int Stab(int power) => power * 2;
                int Bash(int power) => power - 1;

                delegate int Attack(int power);
                """,
                """
                This prints:

                ```text
                1. Slash: 12 damage
                2. Stab: 20 damage
                3. Bash: 9 damage
                ```

                `bar` is an array of Attacks: a row of slots, each holding a method. `bar[slot]` reads one slot, like any array item, and the brackets after it, `(10)`, call the method it holds. The loop doesn't name a single attack; it just presses each slot in turn. A second array holds the names to print, in the same order.

                **Try this:** swap the first and last delegates in `bar`, but not in `names`. The damage moves and the names don't, because each slot holds its own method.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Attack attack = new Attack(Triple);
                Console.WriteLine(attack(4) + 1);

                int Triple(int power) => power * 3;

                delegate int Attack(int power);
                """,
                "What does this print?",
                ["13", "12", "15", "Triple"],
                0,
                "attack holds Triple, so attack(4) calls Triple(4) and gives back 12. Adding 1 makes 13."),
            new PredictQuestion(
                """
                Attack attack = new Attack(Roar);
                Console.WriteLine(attack(3));

                void Roar(int power) => Console.WriteLine("Raargh!");

                delegate int Attack(int power);
                """,
                "What happens?",
                ["It doesn't compile: CS0407, because Roar gives back nothing and an Attack must give back an int", "It prints Raargh! and then 3", "It prints Raargh! and then 0", "It prints nothing"],
                0,
                "Roar's parameter fits, but its return type doesn't. An Attack gives back an int, so it can only hold methods that do."),
            new PredictQuestion(
                """
                Attack[] bar = [new Attack(Half), new Attack(Twice)];
                Console.WriteLine(bar[1](bar[0](10)));

                int Half(int power) => power / 2;
                int Twice(int power) => power * 2;

                delegate int Attack(int power);
                """,
                "What does this print?",
                ["10", "5", "20", "40"],
                0,
                "Work from the inside out. bar[0] holds Half, so bar[0](10) is 5. bar[1] holds Twice, so bar[1](5) is 10."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.5.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A healing potion",
                Prompt = """
                    Write a program with a delegate type `Heal` that takes an int, the hero's health, and gives back an int, the health after healing. Write a method `Potion` that fits it and adds 20. Make a Heal that holds Potion, and use it, not Potion, to heal from 30 and then from 75:

                    ```text
                    From 30: 50
                    From 75: 95
                    ```
                    """,
                ExpectedOutput = "From 30: 50\nFrom 75: 95",
                MustContain = ["delegate int Heal(int", "new Heal(Potion)"],
                MustNotContain = ["Potion(30)", "Potion(75)", "50", "95"],
                Hint = "Three parts, as in the first example: the delegate type at the bottom, the method above it, and Heal heal = new Heal(Potion); at the top. Then heal(30) calls Potion through the delegate.",
                Solution = """
                    Heal heal = new Heal(Potion);

                    Console.WriteLine($"From 30: {heal(30)}");
                    Console.WriteLine($"From 75: {heal(75)}");

                    int Potion(int health) => health + 20;

                    delegate int Heal(int health);
                    """,
            },
            new Exercise
            {
                Id = "3.5.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Make the delegate",
                Prompt = """
                    This program has a delegate type and a method that fits it, but nothing uses them yet. Make a `Shout` that holds WarCry, and use it, not WarCry, to print the cry of Ayla and then Bram:

                    ```text
                    Ayla roars!
                    Bram roars!
                    ```
                    """,
                StarterCode = """
                    // Make a Shout that holds WarCry here, then use it twice.

                    string WarCry(string name) => $"{name} roars!";

                    delegate string Shout(string name);
                    """,
                ExpectedOutput = "Ayla roars!\nBram roars!",
                MustContain = ["new Shout(WarCry)"],
                MustNotContain = ["WarCry(\"", "Ayla roars", "Bram roars"],
                Hint = "Shout shout = new Shout(WarCry); keeps the method in a variable. shout(\"Ayla\") calls it and gives back the text, ready for Console.WriteLine.",
                Solution = """
                    Shout shout = new Shout(WarCry);

                    Console.WriteLine(shout("Ayla"));
                    Console.WriteLine(shout("Bram"));

                    string WarCry(string name) => $"{name} roars!";

                    delegate string Shout(string name);
                    """,
            },
            new Exercise
            {
                Id = "3.5.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Two attacks, one type",
                Prompt = """
                    Write a delegate type `Attack` that takes an int, the power, and gives back an int, the damage. Write two methods that fit it: `Slash`, which gives back power + 2, and `Stab`, which gives back power × 2. Make one Attack for each, and use them to print the damage at power 7:

                    ```text
                    Slash: 9
                    Stab: 14
                    ```
                    """,
                ExpectedOutput = "Slash: 9\nStab: 14",
                MustContain = ["delegate int Attack(int", "new Attack(Slash)", "new Attack(Stab)"],
                MustNotContain = ["Slash: 9", "Stab: 14", "Slash(7)", "Stab(7)"],
                Hint = "One delegate type, two methods and two variables: Attack slash = new Attack(Slash); and Attack stab = new Attack(Stab);. Call each variable with 7.",
                Solution = """
                    Attack slash = new Attack(Slash);
                    Attack stab = new Attack(Stab);

                    Console.WriteLine($"Slash: {slash(7)}");
                    Console.WriteLine($"Stab: {stab(7)}");

                    int Slash(int power) => power + 2;
                    int Stab(int power) => power * 2;

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Choose once",
                Prompt = """
                    This program checks the weapon again for every power, and calls a method by name in each branch. Change it so it chooses once: before the loop, make an Attack called `attack` that holds Thrust when the weapon is `"spear"` and Slash otherwise, using if and else. Then the loop needs one line, which calls `attack`. With the spear, it prints:

                    ```text
                    Power 4: 8 damage
                    Power 6: 12 damage
                    Power 9: 18 damage
                    ```
                    """,
                StarterCode = """
                    string weapon = "spear";
                    int[] powers = [4, 6, 9];

                    foreach (int power in powers)
                    {
                        if (weapon == "spear")
                        {
                            Console.WriteLine($"Power {power}: {Thrust(power)} damage");
                        }
                        else
                        {
                            Console.WriteLine($"Power {power}: {Slash(power)} damage");
                        }
                    }

                    int Slash(int power) => power + 2;
                    int Thrust(int power) => power * 2;

                    delegate int Attack(int power);
                    """,
                ExpectedOutput = "Power 4: 8 damage\nPower 6: 12 damage\nPower 9: 18 damage",
                MustContain = ["new Attack(Thrust)", "new Attack(Slash)", "attack(power)"],
                MustNotContain = ["Thrust(power)", "Slash(power)"],
                Hint = "Declare Attack attack; before the if, and give it new Attack(Thrust) in one branch and new Attack(Slash) in the other. Inside the loop, attack(power) calls whichever it holds.",
                Solution = """
                    string weapon = "spear";
                    int[] powers = [4, 6, 9];

                    Attack attack;
                    if (weapon == "spear")
                    {
                        attack = new Attack(Thrust);
                    }
                    else
                    {
                        attack = new Attack(Slash);
                    }

                    foreach (int power in powers)
                    {
                        Console.WriteLine($"Power {power}: {attack(power)} damage");
                    }

                    int Slash(int power) => power + 2;
                    int Thrust(int power) => power * 2;

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The action bar",
                Prompt = """
                    Write a delegate type `Attack` and three methods that fit it: `Slash` (power + 2), `Stab` (power × 2) and `Bash` (power − 1). Put an Attack for each, in that order, in an array called `bar`. Then, with a for loop, print each slot's damage at power 8, numbering the slots from 1:

                    ```text
                    Slot 1: 10 damage
                    Slot 2: 16 damage
                    Slot 3: 7 damage
                    ```
                    """,
                ExpectedOutput = "Slot 1: 10 damage\nSlot 2: 16 damage\nSlot 3: 7 damage",
                MustContain = ["Attack[] bar", "bar[", "for ("],
                MustNotContain = ["Slot 1", "Slash(8)", "Stab(8)", "Bash(8)"],
                Hint = "Attack[] bar = [new Attack(Slash), new Attack(Stab), new Attack(Bash)];. In the loop, bar[slot] is a delegate, and bar[slot](8) calls it. The slot's number is slot + 1.",
                Solution = """
                    Attack[] bar = [new Attack(Slash), new Attack(Stab), new Attack(Bash)];

                    for (int slot = 0; slot < bar.Length; slot++)
                    {
                        Console.WriteLine($"Slot {slot + 1}: {bar[slot](8)} damage");
                    }

                    int Slash(int power) => power + 2;
                    int Stab(int power) => power * 2;
                    int Bash(int power) => power - 1;

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: buying and selling",
                Prompt = """
                    Without looking back, write a delegate type `Trade` that takes two ints, a price and a count, and gives back an int, the gold. Write `Buy`, which gives back price × count, and `Sell`, which gives back half of that, in whole gold. Use a Trade for each to print:

                    ```text
                    Buy 3 at 8: 24 gold
                    Sell 3 at 8: 12 gold
                    ```
                    """,
                ExpectedOutput = "Buy 3 at 8: 24 gold\nSell 3 at 8: 12 gold",
                MustContain = ["delegate int Trade(int", "new Trade(Buy)", "new Trade(Sell)"],
                MustNotContain = ["24 gold", "12 gold", "Buy(8", "Sell(8"],
                Hint = "A delegate type can have two parameters, like a method: delegate int Trade(int price, int count);. Sell can give back price * count / 2, and whole-number division drops any half. Call the delegates with two arguments: buy(8, 3).",
                Solution = """
                    Trade buy = new Trade(Buy);
                    Trade sell = new Trade(Sell);

                    Console.WriteLine($"Buy 3 at 8: {buy(8, 3)} gold");
                    Console.WriteLine($"Sell 3 at 8: {sell(8, 3)} gold");

                    int Buy(int price, int count) => price * count;
                    int Sell(int price, int count) => price * count / 2;

                    delegate int Trade(int price, int count);
                    """,
            },
            new Exercise
            {
                Id = "3.5.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Weapons that carry their attack",
                Prompt = """
                    A weapon can carry its attack with it. This program loops over a rack of weapons, but the rack and the weapons don't exist yet. Add a record `Weapon(string Name, Attack Hit)` at the bottom, and at the top a `List<Weapon>` called `rack` holding a Sword with Slash, a Spear with Thrust and a Maul with Smash. It should print:

                    ```text
                    Sword: 12 damage
                    Spear: 20 damage
                    Maul: 25 damage
                    ```
                    """,
                StarterCode = """
                    // Add the list of weapons here, and the record Weapon at the bottom.

                    foreach (Weapon weapon in rack)
                    {
                        Console.WriteLine($"{weapon.Name}: {weapon.Hit(10)} damage");
                    }

                    int Slash(int power) => power + 2;
                    int Thrust(int power) => power * 2;
                    int Smash(int power) => power * 3 - 5;

                    delegate int Attack(int power);
                    """,
                ExpectedOutput = "Sword: 12 damage\nSpear: 20 damage\nMaul: 25 damage",
                MustContain = ["record Weapon(string Name, Attack Hit)", "new Attack(Slash)", "new Attack(Thrust)", "new Attack(Smash)"],
                MustNotContain = ["Sword: 12", "Slash(10)"],
                Hint = "A record's property can be a delegate, like any value: new Weapon(\"Sword\", new Attack(Slash)). weapon.Hit is then that weapon's Attack, and weapon.Hit(10) calls it.",
                Solution = """
                    List<Weapon> rack =
                    [
                        new Weapon("Sword", new Attack(Slash)),
                        new Weapon("Spear", new Attack(Thrust)),
                        new Weapon("Maul", new Attack(Smash))
                    ];

                    foreach (Weapon weapon in rack)
                    {
                        Console.WriteLine($"{weapon.Name}: {weapon.Hit(10)} damage");
                    }

                    int Slash(int power) => power + 2;
                    int Thrust(int power) => power * 2;
                    int Smash(int power) => power * 3 - 5;

                    record Weapon(string Name, Attack Hit);

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The training dummy",
                Prompt = """
                    Write the training ground. Declare `Attack` and the methods `Slash` (power + 2), `Stab` (power × 2) and `Bash` (power − 1), and put an Attack for each, in that order, in an array `bar`. A training dummy has 40 health. Each round, use the next slot at power 6: slot 1, then 2, then 3, then back to 1. Keep going until the dummy's health is 0, never letting it go below 0, and print each round, then how many rounds it took:

                    ```text
                    Round 1: 8 damage, 32 left
                    Round 2: 12 damage, 20 left
                    Round 3: 5 damage, 15 left
                    Round 4: 8 damage, 7 left
                    Round 5: 12 damage, 0 left
                    The dummy breaks after 5 rounds.
                    ```
                    """,
                ExpectedOutput = "Round 1: 8 damage, 32 left\nRound 2: 12 damage, 20 left\nRound 3: 5 damage, 15 left\nRound 4: 8 damage, 7 left\nRound 5: 12 damage, 0 left\nThe dummy breaks after 5 rounds.",
                MustContain = ["Attack[] bar", "bar[", "while ("],
                MustNotContain = ["Round 1:", "5 rounds", "Slash(6)"],
                Hint = "Count the rounds from 0. While the health is above 0, the slot to use is round % bar.Length (lesson 1.10.1), which goes 0, 1, 2, 0, 1. Math.Max(0, health - damage) stops the health going below 0.",
                Solution = """
                    Attack[] bar = [new Attack(Slash), new Attack(Stab), new Attack(Bash)];
                    int health = 40;
                    int round = 0;

                    while (health > 0)
                    {
                        Attack attack = bar[round % bar.Length];
                        int damage = attack(6);
                        health = Math.Max(0, health - damage);
                        round++;
                        Console.WriteLine($"Round {round}: {damage} damage, {health} left");
                    }

                    Console.WriteLine($"The dummy breaks after {round} rounds.");

                    int Slash(int power) => power + 2;
                    int Stab(int power) => power * 2;
                    int Bash(int power) => power - 1;

                    delegate int Attack(int power);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.5.1.d1",
                Prompt = """
                    This program should print `Slash: 12`, but it doesn't compile: error **CS0149**, Method name expected. Fix the line that makes the delegate.
                    """,
                BrokenCode = """
                    Attack attack = new Attack(Slash(10));
                    Console.WriteLine($"Slash: {attack(10)}");

                    int Slash(int power) => power + 2;

                    delegate int Attack(int power);
                    """,
                ExpectedOutput = "Slash: 12",
                Hint = "With brackets, Slash(10) calls the method and gives back an int. A delegate needs the method itself: its name, with no brackets.",
                Solution = """
                    Attack attack = new Attack(Slash);
                    Console.WriteLine($"Slash: {attack(10)}");

                    int Slash(int power) => power + 2;

                    delegate int Attack(int power);
                    """,
            },
            new DebugDrill
            {
                Id = "3.5.1.d2",
                Prompt = """
                    This program should print `Slash: 12`, but it doesn't compile: error **CS0407** says Slash has the wrong return type. Fix the method, not the delegate type, so the program prints the line.
                    """,
                BrokenCode = """
                    Attack attack = new Attack(Slash);
                    Console.WriteLine($"Slash: {attack(10)}");

                    void Slash(int power)
                    {
                        Console.WriteLine(power + 2);
                    }

                    delegate int Attack(int power);
                    """,
                ExpectedOutput = "Slash: 12",
                Hint = "An Attack gives back an int, so the method it holds must give back an int too, instead of printing it.",
                Solution = """
                    Attack attack = new Attack(Slash);
                    Console.WriteLine($"Slash: {attack(10)}");

                    int Slash(int power) => power + 2;

                    delegate int Attack(int power);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a delegate?",
                null,
                ["A value that holds a method, so a variable can keep the method and call it later", "A method that calls itself", "A class with only one method in it", "A variable that can never change"],
                0,
                "A delegate holds a method the way an int variable holds a number. Calling the delegate calls the method it holds."),
            new QuizQuestion(
                "Which of these methods can an Attack hold?",
                "delegate int Attack(int power);",
                ["int Kick(int strength)", "int Kick(string power)", "void Kick(int power)", "int Kick(int power, int bonus)"],
                0,
                "The shape has to match: one int in and an int back. Names don't count, so strength is fine. The others take a string, give back nothing, or take two ints."),
            new QuizQuestion(
                "What does new Attack(Slash) do?",
                null,
                ["Makes a delegate of type Attack that holds Slash, without calling it", "Calls Slash and keeps its answer", "Renames Slash to Attack", "Makes a copy of the method's code"],
                0,
                "Slash without brackets names the method. The delegate keeps it, and calls it each time the delegate is called."),
            new QuizQuestion(
                "In a program of top-level statements, where does delegate int Attack(int power); go?",
                null,
                ["At the bottom, after the statements and methods, with the other types", "At the very top, before any statements", "Inside the method it will hold", "Anywhere at all: C# doesn't mind"],
                0,
                "A delegate type is a type, like a class or a record. Above the top-level statements, it's error CS8803."),
            new QuizQuestion(
                "What's wrong with this line?",
                "Attack attack = new Attack(Slash(10));",
                ["Slash(10) calls Slash and hands new an int, not a method: error CS0149", "Nothing: it makes an Attack holding Slash", "The variable needs to be called Slash", "Delegates can't be made with new"],
                0,
                "Brackets call a method. To hand a method to a delegate, name it without brackets: new Attack(Slash)."),
        ],
        RecapCards =
        [
            new RecapCard("3.5.1.c1", "What is a delegate?", "A value that holds a method. Keep it in a variable, then call the variable as you'd call a method."),
            new RecapCard("3.5.1.c2", "What does delegate int Attack(int power); declare?", "A delegate type called Attack, which can hold any method that takes one int and gives back an int."),
            new RecapCard("3.5.1.c3", "Which methods fit a delegate type?", "Those with the same parameter types, in the same order, and the same return type. The names don't matter."),
            new RecapCard("3.5.1.c4", "What's the difference between Slash and Slash(10)?", "Slash names the method, so a delegate can hold it. Slash(10) calls it and gives back its answer."),
        ],
    };

    private static LessonContent SwappingAndEmptyingADelegate() => new()
    {
        LessonId = "3.5.2",
        Concept = """
            A delegate variable is a variable like any other, so what it holds can change. Give it a new delegate, and the next call runs the new method. That's how the action bar works: when the hero picks up a bow, slot 1 stops slashing and starts shooting, and the code that uses slot 1 doesn't change at all.

            **Swapping the method:**

            ```
            Attack attack = new Attack(Slash);
            Console.WriteLine(attack(10));

            attack = new Attack(Shoot);
            Console.WriteLine(attack(10));

            int Slash(int power) => power + 2;
            int Shoot(int power) => power + 5;

            delegate int Attack(int power);
            ```

            ```text
            12
            15
            ```

            The second `attack(10)` is the same call as the first, but the variable now holds Shoot, so Shoot runs.

            **Emptying it.** A slot can be empty, too. A delegate type is a reference type, so a delegate variable can hold null (lesson 2.5.4): no method at all. Declare it with a question mark, `Attack?`, as for any reference that might be null (lesson 2.5.6).

            Calling a delegate that holds null is like using any null reference: the program stops with a NullReferenceException. The compiler warns you first, with warning **CS8602**, Dereference of a possibly null reference.

            **Invoke.** Every delegate has a method called **Invoke**, which calls whatever the delegate holds. `attack(10)` is shorthand for `attack.Invoke(10)`: the two do exactly the same thing. There's one place where you must spell it out: after `?.` (lesson 2.5.7), which needs a member name after it. So `special?.Invoke(10)` calls the method if special holds one, and does nothing at all if it's null.

            Think of the hotkeys on an action bar. Drag a new skill onto slot 1, and pressing 1 uses that skill instead. Clear the slot, and pressing 1 should do nothing, but only because the game checks the slot before it uses it. `?.Invoke` is that check.

            **What ?.Invoke gives back.** When the delegate gives back a value, `?.Invoke` still has to give back something when nothing was called. So its answer is nullable: for an Attack, an `int?`, which is null when the slot was empty. Add `??` (lesson 1.3.1) for a value to use instead:

            ```
            Attack? special = null;
            Console.WriteLine($"Special: {special?.Invoke(10) ?? 0}");

            special = new Attack(Fireball);
            Console.WriteLine($"Special: {special?.Invoke(10) ?? 0}");

            int Fireball(int power) => power * 3;

            delegate int Attack(int power);
            ```

            ```text
            Special: 0
            Special: 30
            ```

            For a delegate that gives back nothing, `?.Invoke` makes a whole statement on its own: `greet?.Invoke("Ayla");` calls it, or quietly skips it.

            **The rules:**

            1. Assign a new delegate to swap the method. Every call after that runs the new one.
            2. A delegate variable can hold null. Declare it with ? when it might be empty: `Attack? special`.
            3. `d.Invoke(...)` is the same as `d(...)`.
            4. `d?.Invoke(...)` calls only when d isn't null. If the delegate gives back a value, the answer is nullable: null when nothing was called. Use ?? for a value instead.
            5. Calling a null delegate any other way stops the program with a NullReferenceException.

            **Common mistakes:**

            - Calling `special(10)` when special might be null: warning **CS8602**, and a NullReferenceException if it is null.
            - Storing the nullable answer in an int: `int damage = special?.Invoke(10);` is **CS0266**, Cannot implicitly convert type 'int?' to 'int'. Add `?? 0`.
            - Writing `special?(10)`. A ?. needs a member name after it, so this doesn't compile. Write `special?.Invoke(10)`.
            - Expecting a copy to follow a swap. After `Attack backup = attack;` and then `attack = new Attack(Shoot);`, backup still holds the old method.
            """,
        UnderTheHood = """
            **Each type gets its own Invoke.** The compiler writes Invoke into every delegate type, with exactly that type's parameters and return type. Attack's is `int Invoke(int power)`. A call such as `attack(10)` becomes a call to it, which is how the compiler checks your arguments against the delegate type.

            **Delegates never change.** Swapping doesn't change the delegate object. `attack = new Attack(Shoot);` makes a new one and points the variable at it, the way giving a string variable new text points it at a new string. A delegate is immutable: it holds the same method for as long as it lives. So another variable that still holds the old delegate still calls the old method.

            **What ?. skips.** `special?.Invoke(10)` reads special once and checks it. When it's null, the whole rest of the expression is skipped, arguments and all: anything inside the brackets isn't even worked out.

            **Swapping through a property.** A property of a delegate type, with a set accessor, can be swapped from outside the object, like any other property. The third example does that with a hero's stance.
            """,
        Examples =
        [
            new WorkedExample(
                "Picking up a bow",
                """
                Attack attack = new Attack(Slash);
                Console.WriteLine($"With the sword: {attack(10)} damage");

                attack = new Attack(Shoot);
                Console.WriteLine($"With the bow: {attack(10)} damage");

                int Slash(int power) => power + 2;
                int Shoot(int power) => power + 5;

                delegate int Attack(int power);
                """,
                """
                This prints:

                ```text
                With the sword: 12 damage
                With the bow: 15 damage
                ```

                One variable, two methods, one after the other. The first call runs Slash. Then the variable is given a new delegate holding Shoot, and the same kind of call runs Shoot.

                **Try this:** add a third method, `int Punch(int power) => power / 2;`, and a third swap, for when the bow breaks.
                """),
            new WorkedExample(
                "An empty slot",
                """
                Attack? special = null;
                Console.WriteLine($"Before: {special?.Invoke(10) ?? 0} damage");

                special = new Attack(Fireball);
                Console.WriteLine($"After learning Fireball: {special?.Invoke(10) ?? 0} damage");

                special = null;
                Console.WriteLine($"After forgetting it: {special?.Invoke(10) ?? 0} damage");

                int Fireball(int power) => power * 3;

                delegate int Attack(int power);
                """,
                """
                This prints:

                ```text
                Before: 0 damage
                After learning Fireball: 30 damage
                After forgetting it: 0 damage
                ```

                special is an `Attack?`, so it can be empty, and it starts that way. Each line uses `special?.Invoke(10)`: when special is null, nothing is called and the answer is null, so `?? 0` gives 0. Once it holds Fireball, the same expression calls it and gives back 30. Setting it back to null empties the slot again.

                **Try this:** change the first line to `special(10)` instead of `special?.Invoke(10)`. The compiler warns CS8602, and the program stops with a NullReferenceException.
                """),
            new WorkedExample(
                "A stance that changes",
                """
                Hero ayla = new("Ayla", new Attack(Steady));
                Console.WriteLine($"{ayla.Name} hits for {ayla.Stance(10)}.");

                ayla.Stance = new Attack(Reckless);
                Console.WriteLine($"{ayla.Name} hits for {ayla.Stance(10)}.");

                int Steady(int power) => power;
                int Reckless(int power) => power * 2;

                class Hero(string name, Attack stance)
                {
                    public string Name { get; } = name;
                    public Attack Stance { get; set; } = stance;
                }

                delegate int Attack(int power);
                """,
                """
                This prints:

                ```text
                Ayla hits for 10.
                Ayla hits for 20.
                ```

                Stance is a property whose type is Attack. Ayla is made with a Steady stance, and `ayla.Stance(10)` calls the delegate the property holds. Because Stance has a set accessor, the program can give her a new stance from outside, and her next hit uses it.

                **Try this:** make a second hero, Bram, with a Reckless stance from the start, and print his hit too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Attack first = new Attack(Slash);
                Attack second = first;
                first = new Attack(Shoot);
                Console.WriteLine($"{first(10)} {second(10)}");

                int Slash(int power) => power + 2;
                int Shoot(int power) => power + 5;

                delegate int Attack(int power);
                """,
                "What does this print?",
                ["15 12", "15 15", "12 12", "12 15"],
                0,
                "second was given the delegate holding Slash. Pointing first at a new delegate doesn't change second, so second still calls Slash."),
            new PredictQuestion(
                """
                Attack? special = null;
                Console.WriteLine($"[{special?.Invoke(4)}]");

                delegate int Attack(int power);
                """,
                "What does this print?",
                ["[]", "[0]", "[null]", "Nothing: it stops with a NullReferenceException"],
                0,
                "special is null, so ?.Invoke calls nothing and gives back null. Null in an interpolated string prints as nothing at all."),
            new PredictQuestion(
                """
                Attack? special = new Attack(Fireball);
                special = null;
                Console.WriteLine(special?.Invoke(5) ?? -1);

                int Fireball(int power) => power * 3;

                delegate int Attack(int power);
                """,
                "What does this print?",
                ["-1", "15", "0", "Nothing: it stops with a NullReferenceException"],
                0,
                "The slot was emptied before the call, so ?.Invoke gives back null and ?? uses -1 instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.5.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Swap the weapon",
                Prompt = """
                    Write a delegate type `Attack` (an int power in, an int damage out) and two methods: `Slash`, power + 2, and `Shoot`, power + 5. Use one variable, `attack`. Make it hold Slash and print the damage at power 7, then give it Shoot and print again:

                    ```text
                    Sword: 9 damage
                    Bow: 12 damage
                    ```
                    """,
                ExpectedOutput = "Sword: 9 damage\nBow: 12 damage",
                MustContain = ["Attack attack = new Attack(Slash)", "attack = new Attack(Shoot)"],
                MustNotContain = ["Sword: 9", "Bow: 12", "Slash(7)", "Shoot(7)"],
                Hint = "Declare attack once with Attack in front. The swap is a plain assignment, without the type: attack = new Attack(Shoot);.",
                Solution = """
                    Attack attack = new Attack(Slash);
                    Console.WriteLine($"Sword: {attack(7)} damage");

                    attack = new Attack(Shoot);
                    Console.WriteLine($"Bow: {attack(7)} damage");

                    int Slash(int power) => power + 2;
                    int Shoot(int power) => power + 5;

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Learning a spell",
                Prompt = """
                    Write a program where the hero's special attack starts empty: `Attack? special = null;`. Print its damage at power 8, counting an empty slot as 0, then put a `Fireball` in it (power × 3) and print again:

                    ```text
                    Special: 0 damage
                    Special: 24 damage
                    ```
                    """,
                ExpectedOutput = "Special: 0 damage\nSpecial: 24 damage",
                MustContain = ["Attack? special = null", "?.Invoke(8)", "?? 0"],
                MustNotContain = ["24 damage", "Fireball(8)"],
                Hint = "special?.Invoke(8) gives back an int?, null while the slot is empty, and ?? 0 turns that null into 0. Use the same expression for both lines.",
                Solution = """
                    Attack? special = null;
                    Console.WriteLine($"Special: {special?.Invoke(8) ?? 0} damage");

                    special = new Attack(Fireball);
                    Console.WriteLine($"Special: {special?.Invoke(8) ?? 0} damage");

                    int Fireball(int power) => power * 3;

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Change stance",
                Prompt = """
                    Bram fights steadily. Give him the Reckless stance by setting his Stance property, then print the same line again. It should print:

                    ```text
                    Bram hits for 12.
                    Bram hits for 24.
                    ```
                    """,
                StarterCode = """
                    Hero bram = new("Bram", new Attack(Steady));
                    Console.WriteLine($"{bram.Name} hits for {bram.Stance(12)}.");

                    // Swap Bram's stance to Reckless here, then print the same line again.

                    int Steady(int power) => power;
                    int Reckless(int power) => power * 2;

                    class Hero(string name, Attack stance)
                    {
                        public string Name { get; } = name;
                        public Attack Stance { get; set; } = stance;
                    }

                    delegate int Attack(int power);
                    """,
                ExpectedOutput = "Bram hits for 12.\nBram hits for 24.",
                MustContain = ["bram.Stance = new Attack(Reckless)"],
                MustNotContain = ["24.", "Reckless(12)"],
                Hint = "Stance has a set accessor, so bram.Stance = new Attack(Reckless); swaps it. Then copy the WriteLine line.",
                Solution = """
                    Hero bram = new("Bram", new Attack(Steady));
                    Console.WriteLine($"{bram.Name} hits for {bram.Stance(12)}.");

                    bram.Stance = new Attack(Reckless);
                    Console.WriteLine($"{bram.Name} hits for {bram.Stance(12)}.");

                    int Steady(int power) => power;
                    int Reckless(int power) => power * 2;

                    class Hero(string name, Attack stance)
                    {
                        public string Name { get; } = name;
                        public Attack Stance { get; set; } = stance;
                    }

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A greeting that may be missing",
                Prompt = """
                    Write a delegate type `Greet` that takes a string, a name, and gives back nothing. Make a `Greet? greet` that starts null. Print `The door opens.` and call greet with `"Ayla"` using ?.Invoke, so nothing happens. Then make it hold `Innkeeper`, which prints `Welcome back, NAME!`, and do both again:

                    ```text
                    The door opens.
                    The door opens.
                    Welcome back, Ayla!
                    ```
                    """,
                ExpectedOutput = "The door opens.\nThe door opens.\nWelcome back, Ayla!",
                MustContain = ["delegate void Greet(string", "Greet? greet = null", "greet?.Invoke(\"Ayla\")"],
                MustNotContain = ["Welcome back, Ayla", "Innkeeper(\"Ayla\")"],
                Hint = "A delegate type that gives back nothing starts delegate void. greet?.Invoke(\"Ayla\"); is a statement on its own: it calls Innkeeper when greet holds it, and does nothing while greet is null.",
                Solution = """
                    Greet? greet = null;
                    Console.WriteLine("The door opens.");
                    greet?.Invoke("Ayla");

                    greet = new Greet(Innkeeper);
                    Console.WriteLine("The door opens.");
                    greet?.Invoke("Ayla");

                    void Innkeeper(string name) => Console.WriteLine($"Welcome back, {name}!");

                    delegate void Greet(string name);
                    """,
            },
            new Exercise
            {
                Id = "3.5.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Empty slots on the bar",
                Prompt = """
                    The action bar has three slots, and the middle one is empty. Write the loop that prints each slot at power 10, numbered from 1: the damage when the slot holds an attack, or `empty` when it doesn't. Use ?.Invoke, so the empty slot is never called. It should print:

                    ```text
                    Slot 1: 12 damage
                    Slot 2: empty
                    Slot 3: 15 damage
                    ```
                    """,
                StarterCode = """
                    Attack?[] bar = [new Attack(Slash), null, new Attack(Shoot)];

                    // Print each slot here.

                    int Slash(int power) => power + 2;
                    int Shoot(int power) => power + 5;

                    delegate int Attack(int power);
                    """,
                ExpectedOutput = "Slot 1: 12 damage\nSlot 2: empty\nSlot 3: 15 damage",
                MustContain = ["?.Invoke(10)"],
                MustNotContain = ["Slot 1:", "Slot 2: empty", "Slash(10)"],
                Hint = "Keep the answer of bar[slot]?.Invoke(10) in an int? variable. If it's null, the slot was empty; otherwise it's the damage.",
                Solution = """
                    Attack?[] bar = [new Attack(Slash), null, new Attack(Shoot)];

                    for (int slot = 0; slot < bar.Length; slot++)
                    {
                        int? damage = bar[slot]?.Invoke(10);
                        if (damage is null)
                        {
                            Console.WriteLine($"Slot {slot + 1}: empty");
                        }
                        else
                        {
                            Console.WriteLine($"Slot {slot + 1}: {damage} damage");
                        }
                    }

                    int Slash(int power) => power + 2;
                    int Shoot(int power) => power + 5;

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three weapons in turn",
                Prompt = """
                    Without looking back, write a program that walks through the weapons `sword`, `bow` and `staff`. For each one, choose its Attack with a switch expression: `bow` uses Shoot (power + 5), `staff` uses Zap (power × 3), and anything else uses Slash (power + 2). Print the damage at power 6:

                    ```text
                    sword: 8 damage
                    bow: 11 damage
                    staff: 18 damage
                    ```
                    """,
                ExpectedOutput = "sword: 8 damage\nbow: 11 damage\nstaff: 18 damage",
                MustContain = ["switch", "new Attack(Zap)", "new Attack(Shoot)", "new Attack(Slash)"],
                MustNotContain = ["8 damage", "11 damage", "18 damage"],
                Hint = "A switch expression (lesson 1.12.2) can give back a delegate like any other value: \"bow\" => new Attack(Shoot), with _ => new Attack(Slash) last.",
                Solution = """
                    string[] weapons = ["sword", "bow", "staff"];

                    foreach (string weapon in weapons)
                    {
                        Attack attack = weapon switch
                        {
                            "bow" => new Attack(Shoot),
                            "staff" => new Attack(Zap),
                            _ => new Attack(Slash),
                        };
                        Console.WriteLine($"{weapon}: {attack(6)} damage");
                    }

                    int Slash(int power) => power + 2;
                    int Shoot(int power) => power + 5;
                    int Zap(int power) => power * 3;

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Spell slots",
                Prompt = """
                    A spellbook has three slots, all empty to begin with: `Attack?[] slots = new Attack?[3];`. Write a method `Total` that takes the slots and a power, and gives back the damage of every spell in them added up, counting empty slots as 0. Print the total at power 5 while the slots are empty, after putting `Fireball` (power × 3) in slot 1 and `Frost` (power + 4) in slot 3, and after emptying slot 1 again:

                    ```text
                    Empty slots: 0 damage
                    Fireball and Frost: 24 damage
                    Frost only: 9 damage
                    ```
                    """,
                ExpectedOutput = "Empty slots: 0 damage\nFireball and Frost: 24 damage\nFrost only: 9 damage",
                MustContain = ["new Attack?[3]", "?.Invoke("],
                MustNotContain = ["24 damage", "9 damage", "Fireball(5)", "Frost(5)"],
                Hint = "In Total, a foreach over the slots adds spell?.Invoke(power) ?? 0 to a running total. Slot 1 is slots[0] and slot 3 is slots[2]. Emptying a slot is slots[0] = null;.",
                Solution = """
                    Attack?[] slots = new Attack?[3];
                    Console.WriteLine($"Empty slots: {Total(slots, 5)} damage");

                    slots[0] = new Attack(Fireball);
                    slots[2] = new Attack(Frost);
                    Console.WriteLine($"Fireball and Frost: {Total(slots, 5)} damage");

                    slots[0] = null;
                    Console.WriteLine($"Frost only: {Total(slots, 5)} damage");

                    int Total(Attack?[] spells, int power)
                    {
                        int total = 0;
                        foreach (Attack? spell in spells)
                        {
                            total += spell?.Invoke(power) ?? 0;
                        }

                        return total;
                    }

                    int Fireball(int power) => power * 3;
                    int Frost(int power) => power + 4;

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Disarmed!",
                Prompt = """
                    Write a fight against a bandit with 30 health. The hero's weapon is an `Attack?` called `weapon`, which starts as Slash (power + 2). Each round, at power 5, the hero deals the weapon's damage, or 1 with bare fists when the weapon is null. At the start of round 3 the blade is knocked away, so the weapon becomes null; at the start of round 5 the hero grabs a club, Club (power × 2). Never let the health go below 0, and stop when it reaches 0:

                    ```text
                    Round 1: 7 damage, 23 left
                    Round 2: 7 damage, 16 left
                    The blade is knocked away!
                    Round 3: 1 damage, 15 left
                    Round 4: 1 damage, 14 left
                    You grab a club.
                    Round 5: 10 damage, 4 left
                    Round 6: 10 damage, 0 left
                    The bandit falls after 6 rounds.
                    ```
                    """,
                ExpectedOutput = "Round 1: 7 damage, 23 left\nRound 2: 7 damage, 16 left\nThe blade is knocked away!\nRound 3: 1 damage, 15 left\nRound 4: 1 damage, 14 left\nYou grab a club.\nRound 5: 10 damage, 4 left\nRound 6: 10 damage, 0 left\nThe bandit falls after 6 rounds.",
                MustContain = ["Attack? weapon", "= null;", "?.Invoke(5)"],
                MustNotContain = ["Round 1:", "6 rounds", "Slash(5)", "Club(5)"],
                Hint = "Add 1 to the round at the top of the loop, then check for rounds 3 and 5 before the hit. The damage is weapon?.Invoke(5) ?? 1.",
                Solution = """
                    Attack? weapon = new Attack(Slash);
                    int health = 30;
                    int round = 0;

                    while (health > 0)
                    {
                        round++;
                        if (round == 3)
                        {
                            weapon = null;
                            Console.WriteLine("The blade is knocked away!");
                        }
                        else if (round == 5)
                        {
                            weapon = new Attack(Club);
                            Console.WriteLine("You grab a club.");
                        }

                        int damage = weapon?.Invoke(5) ?? 1;
                        health = Math.Max(0, health - damage);
                        Console.WriteLine($"Round {round}: {damage} damage, {health} left");
                    }

                    Console.WriteLine($"The bandit falls after {round} rounds.");

                    int Slash(int power) => power + 2;
                    int Club(int power) => power * 2;

                    delegate int Attack(int power);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.5.2.d1",
                Prompt = """
                    An empty special slot should count as 0 damage, so this program should print `Special: 0 damage` and then `Special: 30 damage`. Instead the compiler warns **CS8602**, Dereference of a possibly null reference, and the program stops with a NullReferenceException on its second line. Fix the call that runs while the slot is empty.
                    """,
                BrokenCode = """
                    Attack? special = null;
                    Console.WriteLine($"Special: {special(10)} damage");

                    special = new Attack(Fireball);
                    Console.WriteLine($"Special: {special(10)} damage");

                    int Fireball(int power) => power * 3;

                    delegate int Attack(int power);
                    """,
                ExpectedOutput = "Special: 0 damage\nSpecial: 30 damage",
                Hint = "Calling a null delegate stops the program. ?.Invoke calls only when there's a method, and ?? gives a value to use when there isn't.",
                Solution = """
                    Attack? special = null;
                    Console.WriteLine($"Special: {special?.Invoke(10) ?? 0} damage");

                    special = new Attack(Fireball);
                    Console.WriteLine($"Special: {special(10)} damage");

                    int Fireball(int power) => power * 3;

                    delegate int Attack(int power);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does attack.Invoke(10) do?",
                null,
                ["The same as attack(10): it calls the method the delegate holds, with 10", "It makes a new delegate", "It checks whether attack is null", "It swaps the method attack holds"],
                0,
                "Invoke is the method that calls whatever a delegate holds. attack(10) is shorthand for it."),
            new QuizQuestion(
                "What happens when a program calls special(10) and special holds null?",
                null,
                ["It stops with a NullReferenceException", "Nothing happens", "It gives back 0", "It calls the last method special held"],
                0,
                "Calling a null delegate is using a null reference. Use special?.Invoke(10) when the slot might be empty."),
            new QuizQuestion(
                "special is an Attack?, and Attack gives back an int. What type is special?.Invoke(10)?",
                null,
                ["int?, which is null when special is null", "int, which is 0 when special is null", "Attack", "bool"],
                0,
                "?.Invoke must give back something when nothing is called, so its answer is nullable. ?? turns it into an int."),
            new QuizQuestion(
                "What does this print?",
                "Attack attack = new Attack(Slash);\nAttack backup = attack;\nattack = new Attack(Shoot);\nConsole.WriteLine(backup(10));\n\nint Slash(int power) => power + 2;\nint Shoot(int power) => power + 5;\n\ndelegate int Attack(int power);",
                ["12, because backup still holds the delegate with Slash", "15, because backup follows attack", "10", "Nothing: backup is null"],
                0,
                "Assigning attack a new delegate changes only the attack variable. backup still refers to the old delegate, which never changes."),
            new QuizQuestion(
                "Why write special?.Invoke(10), and not special?(10)?",
                null,
                ["?. needs a member name after it, and Invoke is the method that calls the delegate", "Because Invoke is quicker", "Because special?(10) would call the method twice", "There's no difference: both work"],
                0,
                "?. reaches a member, such as a method or a property. A delegate's calling method is Invoke."),
        ],
        RecapCards =
        [
            new RecapCard("3.5.2.c1", "How do you swap the method a delegate variable holds?", "Assign it a new delegate: attack = new Attack(Shoot);. Every call after that runs the new method."),
            new RecapCard("3.5.2.c2", "What is Invoke?", "The method that calls whatever a delegate holds. attack(10) and attack.Invoke(10) do the same thing."),
            new RecapCard("3.5.2.c3", "How do you call a delegate that might be null?", "With ?.Invoke: special?.Invoke(10). If it gives back a value, the answer is nullable, so add ?? for a value to use instead."),
            new RecapCard("3.5.2.c4", "What happens when you call a null delegate directly?", "The program stops with a NullReferenceException. The compiler warns CS8602 first."),
        ],
    };

    private static LessonContent MethodGroups() => new()
    {
        LessonId = "3.5.3",
        Concept = """
            Writing `new Attack(Slash)` every time is a lot of typing for a simple idea. C# lets you leave it out: `Attack attack = Slash;` means exactly the same thing. The name on its own, `Slash`, is a **method group**: a method's name written without brackets, which C# turns into a delegate for that method.

            You've met the phrase before. In lessons 1.4.9 and 1.7.1, leaving the brackets off a call gave error CS0428, Cannot convert method group 'ToUpper' to non-delegate type 'string'. Now the message makes sense: `name.ToUpper` without brackets is a method group, and the only thing a method group can become is a delegate. A string isn't one.

            Think of a contact list. Writing "Ayla" on a note doesn't ring her; it says who to ring. `Slash` is the name on the note, and `Slash(10)` is the call.

            **The action bar, shorter:**

            ```
            Attack[] bar = [Slash, Stab, Bash];
            foreach (Attack attack in bar)
            {
                Console.WriteLine(attack(10));
            }

            int Slash(int power) => power + 2;
            int Stab(int power) => power * 2;
            int Bash(int power) => power - 1;

            delegate int Attack(int power);
            ```

            ```text
            12
            20
            9
            ```

            The array is made of Attacks, so C# knows the delegate type each item needs, and turns each name into an Attack.

            **Anywhere a delegate is wanted.** A method group works wherever C# knows which delegate type it needs: a variable, an array, a list, a property, or an argument to a method. Without that, it has nothing to turn the name into.

            **Why "group".** One name can belong to several methods: the overloads of lesson 1.13.2. Console.WriteLine is a whole group of them, one taking a string, one an int, and so on. When a method group becomes a delegate, C# picks the overload whose parameters fit the delegate type:

            ```
            Speak say = Console.WriteLine;
            say("To arms!");

            delegate void Speak(string line);
            ```

            A Speak takes a string and gives back nothing, so C# picks the WriteLine that takes a string, and this prints `To arms!`.

            **Methods that belong to an object.** `ayla.Strike` names the Strike method of one particular object. The delegate remembers both: the method, and the object to call it on. Calling it runs Strike on Ayla, with Ayla's own fields:

            ```
            Hero ayla = new(4);
            Hero bram = new(7);

            Attack first = ayla.Strike;
            Attack second = bram.Strike;
            Console.WriteLine($"{first(10)} {second(10)}");

            class Hero(int might)
            {
                public int Strike(int power) => power + might;
            }

            delegate int Attack(int power);
            ```

            ```text
            14 17
            ```

            A static method is named through its class, as when you call it: `Moves.Slash`.

            **Handing a method to .NET.** Many of .NET's methods take a delegate, so you can hand them a method group. List<T>'s Sort has one that takes a `Comparison<T>`: .NET's delegate type for a method that is given two items and gives back an int, negative if the first comes first, just like a comparer's Compare (lesson 3.1.6). So instead of writing a comparer class, hand Sort a method:

            ```
            List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];
            party.Sort(ByLevel);

            foreach (Hero hero in party)
            {
                Console.WriteLine($"{hero.Name}, level {hero.Level}");
            }

            int ByLevel(Hero a, Hero b) => a.Level.CompareTo(b.Level);

            record Hero(string Name, int Level);
            ```

            ```text
            Bram, level 3
            Cole, level 5
            Ayla, level 7
            ```

            Comparison's parameters aren't marked with ?, so ByLevel needs no null checks, unlike a comparer's Compare.

            **The rules:**

            1. A method's name without brackets is a method group. Where a delegate is wanted, C# makes one from it: `Attack a = Slash;` is short for `Attack a = new Attack(Slash);`.
            2. It works anywhere C# knows the delegate type: a variable, an array or list, a property, an argument.
            3. When a name has overloads, C# picks the one whose parameters fit the delegate type.
            4. `ayla.Strike` makes a delegate that calls Strike on ayla. A static method is named through its class.
            5. `list.Sort(ByLevel)` sorts with a method that compares two items.

            **Common mistakes:**

            - Calling instead of naming: `Attack a = Slash(10);` hands over an int, which is **CS0029**, Cannot implicitly convert type 'int' to 'Attack'.
            - Leaving the brackets off where a value is wanted: `int damage = Slash;` is **CS0428**, because an int can't hold a method.
            - A method that doesn't fit: `Attack a = Shout;`, when Shout takes a string, is **CS0123**, as in lesson 3.5.1.
            - An instance method named through its class: `Attack a = Hero.Strike;` is **CS0120**, An object reference is required for the non-static field, method, or property 'Hero.Strike(int)'. Strike needs an object, so name it through one: `ayla.Strike`.
            """,
        UnderTheHood = """
            **The same object as new.** `Attack a = Slash;` builds the same thing as `new Attack(Slash)`: a delegate object holding Slash. The short form is called a method group conversion, and C# has had it since C# 2, in 2005, so you'll rarely see the long form in modern code.

            **How C# picks an overload.** It does what it would do for a call whose arguments had the delegate's parameter types: for a Speak, a call with one string. Whichever overload that call would pick is the one the delegate holds. Then it checks that the overload's return type fits too.

            **A little give.** A method group can fit a delegate type loosely, the way lesson 3.4.8 showed for interfaces. The method may take a more general parameter than the delegate's, which is **contravariance**: a method that describes any Monster fits a delegate for describing wolves, since every wolf is a monster. Or it may give back something more specific, which is **covariance**: a method that gives back a Wolf fits a delegate that promises a Monster. As with interfaces, this only works for reference types. A method that takes a long doesn't fit a delegate that passes an int, though an int converts to a long.

            **The object stays alive.** A delegate made from `ayla.Strike` holds a reference to Ayla's object. As long as the delegate is kept somewhere, the garbage collector (lesson 2.11.2) can't remove her object, even if nothing else uses it. Unit 3.7 comes back to why that matters.
            """,
        Examples =
        [
            new WorkedExample(
                "The bar, with no new",
                """
                Attack[] bar = [Slash, Stab, Bash];
                string[] names = ["Slash", "Stab", "Bash"];

                for (int slot = 0; slot < bar.Length; slot++)
                {
                    Console.WriteLine($"{names[slot]}: {bar[slot](10)}");
                }

                int Slash(int power) => power + 2;
                int Stab(int power) => power * 2;
                int Bash(int power) => power - 1;

                delegate int Attack(int power);
                """,
                """
                This prints:

                ```text
                Slash: 12
                Stab: 20
                Bash: 9
                ```

                The same action bar as lesson 3.5.1, with method groups instead of `new Attack(...)`. The array's type is `Attack[]`, so C# knows each item must be an Attack, and turns each method's name into one. Look at the two arrays side by side: `Slash` without quotes is a method, and `"Slash"` with quotes is just text.

                **Try this:** add `Slash` to the array a second time, and "Slash" to the names. One method can be held by any number of delegates.
                """),
            new WorkedExample(
                "Methods that belong to an object",
                """
                Hero ayla = new(4);
                Hero bram = new(7);

                Attack[] strikes = [ayla.Strike, bram.Strike];
                foreach (Attack strike in strikes)
                {
                    Console.WriteLine(strike(10));
                }

                ayla.Might = 9;
                Console.WriteLine($"After training: {strikes[0](10)}");

                class Hero(int might)
                {
                    public int Might { get; set; } = might;

                    public int Strike(int power) => power + Might;
                }

                delegate int Attack(int power);
                """,
                """
                This prints:

                ```text
                14
                17
                After training: 19
                ```

                `ayla.Strike` and `bram.Strike` name the same method, but on two different objects, so each delegate adds its own hero's Might. The delegate holds Ayla's object itself, not a copy of it, so when her Might goes up to 9, the delegate in `strikes[0]` sees it at once.

                **Try this:** make a third hero, Cole, with a Might of 1, and add his Strike to the array.
                """),
            new WorkedExample(
                "Sorting with a method",
                """
                List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3)];

                party.Sort(ByLevel);
                Console.WriteLine($"By level: {Names(party)}");

                party.Sort(ByName);
                Console.WriteLine($"By name: {Names(party)}");

                int ByLevel(Hero a, Hero b) => a.Level.CompareTo(b.Level);
                int ByName(Hero a, Hero b) => string.Compare(a.Name, b.Name, StringComparison.Ordinal);

                string Names(List<Hero> heroes)
                {
                    List<string> names = [];
                    foreach (Hero hero in heroes)
                    {
                        names.Add(hero.Name);
                    }

                    return string.Join(", ", names);
                }

                record Hero(string Name, int Level);
                """,
                """
                This prints:

                ```text
                By level: Bram, Cole, Ayla
                By name: Ayla, Bram, Cole
                ```

                Each sort order is a method that takes two heroes and gives back an int, which fits `Comparison<Hero>`. Sort calls it on pairs of heroes until the list is in order. Two orders, two small methods, and no comparer class at all.

                **Try this:** write `int HighestFirst(Hero a, Hero b)`, which compares b's level with a's, and sort with it. Ayla comes first.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hero ayla = new(3);
                Attack strike = ayla.Strike;
                ayla.Might = 5;
                Console.WriteLine(strike(10));

                class Hero(int might)
                {
                    public int Might { get; set; } = might;

                    public int Strike(int power) => power + Might;
                }

                delegate int Attack(int power);
                """,
                "What does this print?",
                ["15", "13", "10", "It doesn't compile: CS0120, because Strike needs an object"],
                0,
                "The delegate holds Ayla's object, not a copy. By the time it's called, her Might is 5, so Strike gives back 10 + 5."),
            new PredictQuestion(
                """
                int damage = Slash;
                Console.WriteLine(damage);

                int Slash(int power) => power + 2;
                """,
                "What happens?",
                ["It doesn't compile: CS0428, because a method group can't become an int", "It prints 2", "It prints 0", "It prints Slash"],
                0,
                "Without brackets, Slash is a method group, and a method group can only become a delegate. To get a number, call it: Slash(10)."),
            new PredictQuestion(
                """
                List<int> rolls = [4, 9, 2];
                rolls.Sort(HighestFirst);
                Console.WriteLine(string.Join(", ", rolls));

                int HighestFirst(int a, int b) => b.CompareTo(a);
                """,
                "What does this print?",
                ["9, 4, 2", "2, 4, 9", "4, 9, 2", "It doesn't compile: Sort needs a comparer made with new"],
                0,
                "HighestFirst compares b with a, the other way round, so the biggest roll comes first. Sort takes the method group as a Comparison<int>."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.5.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Drop the new",
                Prompt = """
                    This program works, but it makes its delegates the long way. Rewrite its first two lines with method groups, so there's no `new Attack(` left. It should still print:

                    ```text
                    Slash: 12
                    Stab: 20
                    ```
                    """,
                StarterCode = """
                    Attack slash = new Attack(Slash);
                    Attack stab = new Attack(Stab);

                    Console.WriteLine($"Slash: {slash(10)}");
                    Console.WriteLine($"Stab: {stab(10)}");

                    int Slash(int power) => power + 2;
                    int Stab(int power) => power * 2;

                    delegate int Attack(int power);
                    """,
                ExpectedOutput = "Slash: 12\nStab: 20",
                MustContain = ["Attack slash = Slash;", "Attack stab = Stab;"],
                MustNotContain = ["new Attack("],
                Hint = "Attack slash = Slash; means the same as Attack slash = new Attack(Slash);. The variable's type tells C# what to turn the name into.",
                Solution = """
                    Attack slash = Slash;
                    Attack stab = Stab;

                    Console.WriteLine($"Slash: {slash(10)}");
                    Console.WriteLine($"Stab: {stab(10)}");

                    int Slash(int power) => power + 2;
                    int Stab(int power) => power * 2;

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A combo of moves",
                Prompt = """
                    Write a delegate type `Attack`, with `Slash` (power + 2) and `Stab` (power × 2). Make a `List<Attack>` called `combo` from method groups: Slash, Stab, then Slash again. Add up the combo's damage at power 5 with a foreach, and print:

                    ```text
                    Combo of 3 moves: 24 damage
                    ```
                    """,
                ExpectedOutput = "Combo of 3 moves: 24 damage",
                MustContain = ["List<Attack> combo = [Slash, Stab, Slash]", "foreach ("],
                MustNotContain = ["new Attack(", "24 damage", "3 moves"],
                Hint = "A list of delegates can be made from method groups, like an array: List<Attack> combo = [Slash, Stab, Slash];. Add move(5) to a total for each move, and use combo.Count for the number of moves.",
                Solution = """
                    List<Attack> combo = [Slash, Stab, Slash];

                    int total = 0;
                    foreach (Attack move in combo)
                    {
                        total += move(5);
                    }

                    Console.WriteLine($"Combo of {combo.Count} moves: {total} damage");

                    int Slash(int power) => power + 2;
                    int Stab(int power) => power * 2;

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Loud and quiet",
                Prompt = """
                    Write a delegate type `Speak` that takes a string, a line, and gives back nothing. Make `Speak loud = Console.WriteLine;` and `Speak quiet = Whisper;`, where Whisper prints the line in lower case between three dots on each side. Say `To arms!` with both:

                    ```text
                    To arms!
                    ...to arms!...
                    ```
                    """,
                ExpectedOutput = "To arms!\n...to arms!...",
                MustContain = ["delegate void Speak(string", "Speak loud = Console.WriteLine;", "Speak quiet = Whisper;"],
                MustNotContain = ["...to arms!...", "Whisper(\"To"],
                Hint = "Console.WriteLine has many overloads; C# picks the one that takes a string, because that's what a Speak takes. Whisper can print $\"...{line.ToLower()}...\".",
                Solution = """
                    Speak loud = Console.WriteLine;
                    Speak quiet = Whisper;

                    loud("To arms!");
                    quiet("To arms!");

                    void Whisper(string line) => Console.WriteLine($"...{line.ToLower()}...");

                    delegate void Speak(string line);
                    """,
            },
            new Exercise
            {
                Id = "3.5.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Sort the party by level",
                Prompt = """
                    Write a record `Hero(string Name, int Level)` and a list of Cole (5), Ayla (7), Bram (3) and Dara (6). Write a method `ByLevel` that compares two heroes by level, lowest first, and sort the list with `party.Sort(ByLevel)`. Print each hero:

                    ```text
                    Bram (3)
                    Cole (5)
                    Dara (6)
                    Ayla (7)
                    ```
                    """,
                ExpectedOutput = "Bram (3)\nCole (5)\nDara (6)\nAyla (7)",
                MustContain = ["Sort(ByLevel)", "record Hero(string Name, int Level)"],
                MustNotContain = ["IComparer", "Bram (3)"],
                Hint = "int ByLevel(Hero a, Hero b) => a.Level.CompareTo(b.Level);. Sort takes the name, without brackets.",
                Solution = """
                    List<Hero> party = [new Hero("Cole", 5), new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Dara", 6)];
                    party.Sort(ByLevel);

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name} ({hero.Level})");
                    }

                    int ByLevel(Hero a, Hero b) => a.Level.CompareTo(b.Level);

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.5.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Each hero's own strike",
                Prompt = """
                    Write a class `Hero` with a primary constructor that takes a might, and a method `int Strike(int power)` that gives back power + might. Make three heroes, ayla (might 4), bram (7) and cole (2), and an array of Attacks holding their three Strikes, as method groups. Print each strike's damage at power 10, and the total:

                    ```text
                    Strike 1: 14
                    Strike 2: 17
                    Strike 3: 12
                    Together: 43
                    ```
                    """,
                ExpectedOutput = "Strike 1: 14\nStrike 2: 17\nStrike 3: 12\nTogether: 43",
                MustContain = ["ayla.Strike", "bram.Strike", "cole.Strike", "delegate int Attack(int"],
                MustNotContain = ["new Attack(", "Together: 43", "Strike 1:"],
                Hint = "Attack[] strikes = [ayla.Strike, bram.Strike, cole.Strike];. Each delegate remembers its own hero, so the same method gives three different answers.",
                Solution = """
                    Hero ayla = new(4);
                    Hero bram = new(7);
                    Hero cole = new(2);

                    Attack[] strikes = [ayla.Strike, bram.Strike, cole.Strike];
                    int total = 0;
                    for (int i = 0; i < strikes.Length; i++)
                    {
                        int damage = strikes[i](10);
                        total += damage;
                        Console.WriteLine($"Strike {i + 1}: {damage}");
                    }

                    Console.WriteLine($"Together: {total}");

                    class Hero(int might)
                    {
                        public int Strike(int power) => power + might;
                    }

                    delegate int Attack(int power);
                    """,
            },
            new Exercise
            {
                Id = "3.5.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: richest first",
                Prompt = """
                    Without looking back, write a record `Trader(string Name, int Gold)` and a list of Mira (40), Oswin (75), Hale (40) and Tamsin (12). Write a method `ByGold` that puts the most gold first and, between traders with the same gold, sorts by name A to Z. Sort the list with it, and print:

                    ```text
                    Oswin: 75 gold
                    Hale: 40 gold
                    Mira: 40 gold
                    Tamsin: 12 gold
                    ```
                    """,
                ExpectedOutput = "Oswin: 75 gold\nHale: 40 gold\nMira: 40 gold\nTamsin: 12 gold",
                MustContain = ["Sort(ByGold)"],
                MustNotContain = ["IComparer", "Oswin: 75", "Hale: 40"],
                Hint = "Compare b's gold with a's for most first. If that gives 0, it's a tie, so give back string.Compare(a.Name, b.Name, StringComparison.Ordinal) instead.",
                Solution = """
                    List<Trader> traders = [new Trader("Mira", 40), new Trader("Oswin", 75), new Trader("Hale", 40), new Trader("Tamsin", 12)];
                    traders.Sort(ByGold);

                    foreach (Trader trader in traders)
                    {
                        Console.WriteLine($"{trader.Name}: {trader.Gold} gold");
                    }

                    int ByGold(Trader a, Trader b)
                    {
                        int byGold = b.Gold.CompareTo(a.Gold);
                        if (byGold != 0)
                        {
                            return byGold;
                        }

                        return string.Compare(a.Name, b.Name, StringComparison.Ordinal);
                    }

                    record Trader(string Name, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.5.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "From comparer to method",
                Prompt = """
                    This program sorts the stock with a comparer class, which is a lot of code for one order. Replace the class with a method `ByPrice` that compares two items by price, cheapest first, and sort with `stock.Sort(ByPrice)`. It should still print:

                    ```text
                    Bread: 1 gold
                    Rope: 3 gold
                    Lantern: 12 gold
                    ```
                    """,
                StarterCode = """
                    List<Item> stock = [new Item("Rope", 3), new Item("Lantern", 12), new Item("Bread", 1)];
                    stock.Sort(new ByPrice());

                    foreach (Item item in stock)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                    }

                    record Item(string Name, int Price);

                    class ByPrice : IComparer<Item>
                    {
                        public int Compare(Item? x, Item? y)
                        {
                            if (x is null)
                            {
                                return y is null ? 0 : -1;
                            }

                            if (y is null)
                            {
                                return 1;
                            }

                            return x.Price.CompareTo(y.Price);
                        }
                    }
                    """,
                ExpectedOutput = "Bread: 1 gold\nRope: 3 gold\nLantern: 12 gold",
                MustContain = ["Sort(ByPrice)", "int ByPrice(Item a, Item b)"],
                MustNotContain = ["IComparer", "new ByPrice"],
                Hint = "The method takes two Items and gives back a.Price.CompareTo(b.Price). Comparison<Item>'s parameters can't be null, so the null checks go too. Write it with the other methods, before the record.",
                Solution = """
                    List<Item> stock = [new Item("Rope", 3), new Item("Lantern", 12), new Item("Bread", 1)];
                    stock.Sort(ByPrice);

                    foreach (Item item in stock)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                    }

                    int ByPrice(Item a, Item b) => a.Price.CompareTo(b.Price);

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.5.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Moves by name",
                Prompt = """
                    Write a program that runs a combo typed as words. Keep the moves in a `Dictionary<string, Attack>`: `slash` is Slash (power + 2), `stab` is Stab (power × 2) and `bash` is Bash (power − 1), each added as a method group. Split the combo `"slash stab kick bash slash"` into words. For each word, look it up with TryGetValue: a known move deals its damage at power 6 and prints it; anything else prints `fumble`. Then print the total:

                    ```text
                    slash: 8
                    stab: 12
                    kick: fumble
                    bash: 5
                    slash: 8
                    Total: 33 damage
                    ```
                    """,
                ExpectedOutput = "slash: 8\nstab: 12\nkick: fumble\nbash: 5\nslash: 8\nTotal: 33 damage",
                MustContain = ["Dictionary<string, Attack>", "TryGetValue(", "Split("],
                MustNotContain = ["new Attack(", "Total: 33", "slash: 8"],
                Hint = "A dictionary's values can be delegates: [\"slash\"] = Slash in its initializer. TryGetValue(word, out Attack? move) gives you the move when the word is known, and inside that branch move(6) is safe to call.",
                Solution = """
                    Dictionary<string, Attack> moves = new()
                    {
                        ["slash"] = Slash,
                        ["stab"] = Stab,
                        ["bash"] = Bash,
                    };

                    string combo = "slash stab kick bash slash";
                    int total = 0;

                    foreach (string word in combo.Split(' '))
                    {
                        if (moves.TryGetValue(word, out Attack? move))
                        {
                            int damage = move(6);
                            total += damage;
                            Console.WriteLine($"{word}: {damage}");
                        }
                        else
                        {
                            Console.WriteLine($"{word}: fumble");
                        }
                    }

                    Console.WriteLine($"Total: {total} damage");

                    int Slash(int power) => power + 2;
                    int Stab(int power) => power * 2;
                    int Bash(int power) => power - 1;

                    delegate int Attack(int power);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.5.3.d1",
                Prompt = """
                    This program should print `Ayla strikes for 14.`, but it doesn't compile: error **CS0120**, An object reference is required for the non-static field, method, or property 'Hero.Strike(int)'. Fix the line that makes the delegate.
                    """,
                BrokenCode = """
                    Hero ayla = new(4);
                    Attack strike = Hero.Strike;
                    Console.WriteLine($"Ayla strikes for {strike(10)}.");

                    class Hero(int might)
                    {
                        public int Strike(int power) => power + might;
                    }

                    delegate int Attack(int power);
                    """,
                ExpectedOutput = "Ayla strikes for 14.",
                Hint = "Strike isn't static: it uses one hero's might. Name it through the object whose might it should use.",
                Solution = """
                    Hero ayla = new(4);
                    Attack strike = ayla.Strike;
                    Console.WriteLine($"Ayla strikes for {strike(10)}.");

                    class Hero(int might)
                    {
                        public int Strike(int power) => power + might;
                    }

                    delegate int Attack(int power);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In Attack attack = Slash;, what is Slash?",
                null,
                ["A method group: the method's name without brackets, which C# turns into an Attack", "A call to Slash, with no arguments", "A string holding the word Slash", "A new type called Slash"],
                0,
                "A name without brackets names the method. Because the variable is an Attack, C# makes an Attack delegate that holds it."),
            new QuizQuestion(
                "Which line does the same as Attack a = new Attack(Slash);?",
                null,
                ["Attack a = Slash;", "Attack a = Slash();", "Attack a = new Slash();", "Attack a = Attack(Slash);"],
                0,
                "A method group becomes a delegate wherever the delegate type is known. Slash() would call the method instead."),
            new QuizQuestion(
                "What does a delegate made from ayla.Strike remember?",
                null,
                ["The Strike method, and Ayla's object to call it on", "Only the Strike method", "A copy of Ayla, made when the delegate was", "Only the answer Strike gave back"],
                0,
                "A delegate from an instance method keeps the object too, so later changes to Ayla's fields show up in its calls."),
            new QuizQuestion(
                "Console.WriteLine has many overloads. Why does Speak say = Console.WriteLine; work?",
                "delegate void Speak(string line);",
                ["C# picks the overload whose parameters fit Speak: the one that takes a string", "C# picks the first overload it finds", "It doesn't work: a method group must have only one method", "C# makes a delegate that holds every overload"],
                0,
                "The delegate type says what fits. Only one overload takes a single string, so that's the one the delegate holds."),
            new QuizQuestion(
                "What must ByLevel be, for party.Sort(ByLevel) to compile when party is a List<Hero>?",
                null,
                ["A method that takes two Heroes and gives back an int", "A class that implements IComparer<Hero>", "A method that takes one Hero and gives back its level", "A property of Hero"],
                0,
                "This Sort takes a Comparison<Hero>, a delegate for methods that compare two Heroes and give back an int."),
        ],
        RecapCards =
        [
            new RecapCard("3.5.3.c1", "What is a method group?", "A method's name written without brackets. Where a delegate is wanted, C# turns it into a delegate for that method: Attack a = Slash;."),
            new RecapCard("3.5.3.c2", "What does a delegate made from ayla.Strike hold?", "The Strike method and Ayla's object, so calling it runs Strike on Ayla, with her own fields."),
            new RecapCard("3.5.3.c3", "How does C# choose between overloads for a method group?", "It picks the overload whose parameters fit the delegate type, as a call with those types of argument would."),
            new RecapCard("3.5.3.c4", "How can you sort a list without a comparer class?", "Write a method that takes two items and gives back an int, and pass its name: party.Sort(ByLevel)."),
        ],
    };

    private static LessonContent FuncAndAction() => new()
    {
        LessonId = "3.5.4",
        Concept = """
            Every delegate so far started with a delegate type of your own: Attack, Heal, Greet, Trade. Most of them say nothing more than their shape: an int in, an int out. So .NET comes with generic delegate types for every shape, and you rarely need to declare your own.

            - **Func** is a delegate type .NET gives you for methods that return a value. Its last type argument is the type they return.
            - **Action** is a delegate type .NET gives you for methods that return nothing.

            **Func and Action at work:**

            ```
            Func<int, int> attack = Slash;
            Action<string> say = Announce;

            say($"You hit for {attack(10)}.");

            int Slash(int power) => power + 2;
            void Announce(string line) => Console.WriteLine($"> {line}");
            ```

            ```text
            > You hit for 12.
            ```

            **Piece by piece:**

            - `Func<int, int>` is a Func whose first type argument is the parameter, an int, and whose last is the return type, also an int. It's the same shape as Attack, so it can hold Slash.
            - `Action<string>` holds methods that take one string and give back nothing, such as Announce.
            - There's no `delegate` line at the bottom. Func and Action are part of .NET, in the System namespace, which every program already uses.
            - They're called exactly like your own delegates: `attack(10)`, `say(...)`.

            **Reading them.** The type arguments are the parameters, in order. For a Func, the last one is what comes back:

            - `Func<int>` takes nothing and gives back an int.
            - `Func<int, int>` takes an int and gives back an int.
            - `Func<string, int, string>` takes a string and an int, and gives back a string.
            - `Action` takes nothing and gives back nothing.
            - `Action<string>` takes a string.
            - `Action<Hero, int>` takes a Hero and an int.

            Each goes up to 16 parameters, far more than you'll need.

            **Why you'd want them.** There's no declaration to write or to hunt for, and anyone reading `Func<Hero, int>` knows straight away which methods fit. .NET's own methods use them, too. A List<T> has `ForEach`, which takes an `Action<T>` and calls it once for each item, in order:

            ```
            List<string> party = ["Ayla", "Bram", "Cole"];
            party.ForEach(Greet);

            void Greet(string name) => Console.WriteLine($"Welcome, {name}.");
            ```

            ```text
            Welcome, Ayla.
            Welcome, Bram.
            Welcome, Cole.
            ```

            Think of plug sockets. Every lamp in the country fits the same sockets, so nobody designs a new socket for each new lamp. Func and Action are the standard sockets for methods.

            **Same shape, different type.** A Func<int, int> and an Attack can both hold Slash, but they're different types, so one can't be stored in the other: with `attack` a Func<int, int>, `Attack a = attack;` is **CS0029**. A method group turns into either, so with named methods it rarely matters.

            **When your own type is better.** A name can say more than a shape. `delegate int Damage(int power, int armour);` tells the reader which int is which, and `Func<int, int, int>` doesn't. Most code uses Func and Action; declare your own when the names help. .NET has a few older types of its own as well, such as lesson 3.5.3's Comparison<T> and the next lesson's Predicate<T>.

            **The rules:**

            1. `Func<..., TResult>` holds methods that give back a value. The last type argument is the type of that value; the others are the parameters.
            2. `Action<...>` holds methods that give back nothing. A plain `Action` takes no parameters.
            3. Both go up to 16 parameters.
            4. A method group turns into any Func or Action whose types it fits.
            5. Func and Action are types of their own: a Func<int, int> isn't an Attack, even with the same shape.
            6. `list.ForEach(method)` calls the method once for each item, in order.

            **Common mistakes:**

            - Putting the return type first: `Func<string, int> describe = Describe;`, when Describe takes an int and gives back a string, is **CS0123**, because no Describe takes a string. The return type goes last: `Func<int, string>`.
            - A Func for a method that gives back nothing: `Func<string> cheer = Cheer;`, when Cheer is void, is **CS0407**, the wrong return type. Use an Action.
            - An Action for a method that gives back a value: `Action<int> hit = Slash;` is **CS0407** too. Use a Func<int, int>.
            - Forgetting that `Func<int>` takes nothing. It can't hold Slash, which takes an int.
            - Adding to or removing from a list inside its own ForEach. It stops with an InvalidOperationException, as foreach does (lesson 3.1.7).
            """,
        UnderTheHood = """
            **Declared like yours.** Func and Action are ordinary delegate types, declared in the System namespace with the delegate keyword, just like Attack. The Func with one parameter is declared like this:

            ```
            public delegate TResult Func<in T, out TResult>(T arg);
            ```

            There are 17 Funcs, from Func<TResult> with no parameters to one with 16, and 17 Actions. As lesson 2.13.6 explained, a generic type's number of type parameters is part of what it is, so each of them is a type of its own.

            **The in and the out.** Those are the variance of lesson 3.4.8. A Func's parameters are marked in and its result out, so a Func<Monster, string> can be used as a Func<Wolf, string>: anything that can describe any monster can describe a wolf. And a Func<Wolf> can be used as a Func<Monster>, because a wolf is a monster. As with interfaces, it only works for reference types.

            **From one type to another.** To keep a Func<int, int> in an Attack, hand over its Invoke method as a method group: `Attack a = attack.Invoke;`. That makes an Attack that calls the Func, which calls Slash.

            **ForEach is a loop.** List<T>'s ForEach is a for loop over the list's items that calls your Action on each one. It checks the list hasn't changed after every call, which is why changing the list inside it stops the program.
            """,
        Examples =
        [
            new WorkedExample(
                "Func in place of Attack",
                """
                Func<int, int>[] bar = [Slash, Stab, Bash];
                string[] names = ["Slash", "Stab", "Bash"];

                for (int slot = 0; slot < bar.Length; slot++)
                {
                    Console.WriteLine($"{names[slot]}: {bar[slot](10)}");
                }

                int Slash(int power) => power + 2;
                int Stab(int power) => power * 2;
                int Bash(int power) => power - 1;
                """,
                """
                This prints:

                ```text
                Slash: 12
                Stab: 20
                Bash: 9
                ```

                The action bar again, with no delegate type of its own. `Func<int, int>[]` is an array of Funcs that take an int and give back an int, and the three method groups fit. The loop is unchanged: `bar[slot](10)` calls whatever the slot holds.

                **Try this:** add `int Kick(int power) => power + 5;` to the bar and to the names. Nothing else needs to change.
                """),
            new WorkedExample(
                "Actions: methods that give back nothing",
                """
                Action ring = RingBell;
                Action<string> cry = Announce;
                Action<string, int> pay = Pay;

                ring();
                cry("The market is open.");
                pay("Ayla", 12);

                void RingBell() => Console.WriteLine("Dong!");
                void Announce(string line) => Console.WriteLine($"Crier: {line}");
                void Pay(string name, int gold) => Console.WriteLine($"{name} pays {gold} gold.");
                """,
                """
                This prints:

                ```text
                Dong!
                Crier: The market is open.
                Ayla pays 12 gold.
                ```

                A plain `Action` holds a method with no parameters, so `ring()` has empty brackets. `Action<string>` holds a method that takes a string, and `Action<string, int>` one that takes a string and then an int, in that order. None of them gives anything back, so none of them can go inside a WriteLine.

                **Try this:** swap the type arguments, `Action<int, string> pay = Pay;`. The compiler refuses with CS0123, because Pay takes a string first.
                """),
            new WorkedExample(
                "ForEach over a party",
                """
                List<string> party = ["Ayla", "Bram", "Cole"];

                party.ForEach(Greet);
                party.ForEach(Console.WriteLine);

                void Greet(string name) => Console.WriteLine($"Welcome, {name}.");
                """,
                """
                This prints:

                ```text
                Welcome, Ayla.
                Welcome, Bram.
                Welcome, Cole.
                Ayla
                Bram
                Cole
                ```

                ForEach takes an `Action<string>` here, because the list holds strings. Greet fits, so ForEach calls it once for each name. The second line hands it Console.WriteLine itself: C# picks the overload that takes a string, and each name is printed as it is.

                **Try this:** make a `List<int>` of rolls and call ForEach(Console.WriteLine) on it. This time C# picks the overload that takes an int.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Func<int, string> describe = Describe;
                Console.WriteLine(describe(3));

                string Describe(int level) => level >= 5 ? "veteran" : "novice";
                """,
                "What does this print?",
                ["novice", "veteran", "3", "It doesn't compile: the return type must come first"],
                0,
                "Func<int, string> takes an int and gives back a string, the last type argument. Describe(3) gives back novice, because 3 is below 5."),
            new PredictQuestion(
                """
                Func<int> roll = RollSix;
                Console.WriteLine(roll() + roll());

                int RollSix() => 6;
                """,
                "What does this print?",
                ["12", "66", "6", "It doesn't compile: a Func needs at least one parameter"],
                0,
                "Func<int> takes nothing and gives back an int. Each roll() gives back 6, and two ints added together make 12."),
            new PredictQuestion(
                """
                List<int> rolls = [2, 5];
                rolls.ForEach(Shout);

                void Shout(int roll) => Console.WriteLine($"Rolled {roll * 10}!");
                """,
                "What does this print?",
                ["Rolled 20! and then Rolled 50!", "Rolled 70!", "Rolled 2! and then Rolled 5!", "Nothing: ForEach gives back a new list"],
                0,
                "ForEach calls Shout once for each roll, in order, and Shout prints ten times the roll."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.5.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Swap in a Func",
                Prompt = """
                    This program declares a delegate type of its own for a very common shape. Change `heal` to a `Func<int, int>` and delete the delegate type, so the program has no `delegate` line at all. It should still print:

                    ```text
                    From 30: 50
                    From 75: 95
                    ```
                    """,
                StarterCode = """
                    Heal heal = Potion;
                    Console.WriteLine($"From 30: {heal(30)}");
                    Console.WriteLine($"From 75: {heal(75)}");

                    int Potion(int health) => health + 20;

                    delegate int Heal(int health);
                    """,
                ExpectedOutput = "From 30: 50\nFrom 75: 95",
                MustContain = ["Func<int, int> heal = Potion;"],
                MustNotContain = ["delegate "],
                Hint = "Potion takes an int and gives back an int, so it fits Func<int, int>: the parameter first, the return type last.",
                Solution = """
                    Func<int, int> heal = Potion;
                    Console.WriteLine($"From 30: {heal(30)}");
                    Console.WriteLine($"From 75: {heal(75)}");

                    int Potion(int health) => health + 20;
                    """,
            },
            new Exercise
            {
                Id = "3.5.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The town crier",
                Prompt = """
                    Write a method `Cry` that takes a piece of news and prints `Hear ye! ` followed by it. Keep it in an `Action<string>` called `crier`, and use crier to announce two pieces of news:

                    ```text
                    Hear ye! The bridge is open.
                    Hear ye! Wolves near the mill.
                    ```
                    """,
                ExpectedOutput = "Hear ye! The bridge is open.\nHear ye! Wolves near the mill.",
                MustContain = ["Action<string> crier = Cry;"],
                MustNotContain = ["Hear ye! The", "Hear ye! Wolves", "delegate ", "Cry(\""],
                Hint = "Cry gives back nothing, so its delegate type is an Action. void Cry(string news) => Console.WriteLine($\"Hear ye! {news}\");.",
                Solution = """
                    Action<string> crier = Cry;

                    crier("The bridge is open.");
                    crier("Wolves near the mill.");

                    void Cry(string news) => Console.WriteLine($"Hear ye! {news}");
                    """,
            },
            new Exercise
            {
                Id = "3.5.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Describe a hero",
                Prompt = """
                    Write a method `Describe` that takes a name and a level and gives back text such as `Ayla (level 7)`. Keep it in a `Func<string, int, string>` called `describe`, and use it to print two heroes:

                    ```text
                    Ayla (level 7)
                    Bram (level 3)
                    ```
                    """,
                ExpectedOutput = "Ayla (level 7)\nBram (level 3)",
                MustContain = ["Func<string, int, string> describe = Describe;"],
                MustNotContain = ["Ayla (level", "Bram (level", "delegate "],
                Hint = "In Func<string, int, string>, the string and the int are the parameters and the last string is what comes back. string Describe(string name, int level) => $\"{name} (level {level})\";.",
                Solution = """
                    Func<string, int, string> describe = Describe;

                    Console.WriteLine(describe("Ayla", 7));
                    Console.WriteLine(describe("Bram", 3));

                    string Describe(string name, int level) => $"{name} (level {level})";
                    """,
            },
            new Exercise
            {
                Id = "3.5.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Roll call",
                Prompt = """
                    Write a program with a `List<string>` of Ayla, Bram and Cole, and a method `Present` that prints a name followed by `: here.`. Call it for every name with the list's ForEach, without writing a loop:

                    ```text
                    Ayla: here.
                    Bram: here.
                    Cole: here.
                    ```
                    """,
                ExpectedOutput = "Ayla: here.\nBram: here.\nCole: here.",
                MustContain = [".ForEach(Present)"],
                MustNotContain = ["foreach", "for (", "Ayla: here"],
                Hint = "ForEach takes an Action<string> for a list of strings, and Present fits it. Hand it the method's name: party.ForEach(Present);.",
                Solution = """
                    List<string> party = ["Ayla", "Bram", "Cole"];
                    party.ForEach(Present);

                    void Present(string name) => Console.WriteLine($"{name}: here.");
                    """,
            },
            new Exercise
            {
                Id = "3.5.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a turn counter",
                Prompt = """
                    Without looking back, write a class `Counter` with a private int field and a method `Next` that adds 1 to it and gives back the new value. Make a Counter called `turns`, and keep its Next method in a `Func<int>` called `nextTurn`. Call nextTurn three times in a loop:

                    ```text
                    Turn 1
                    Turn 2
                    Turn 3
                    ```
                    """,
                ExpectedOutput = "Turn 1\nTurn 2\nTurn 3",
                MustContain = ["Func<int> nextTurn = turns.Next;", "class Counter"],
                MustNotContain = ["Turn 1", "Turn 2", "turns.Next()"],
                Hint = "Next takes nothing and gives back an int, so it fits Func<int>. turns.Next without brackets is a method group that remembers the turns object, so each call counts on from the last.",
                Solution = """
                    Counter turns = new();
                    Func<int> nextTurn = turns.Next;

                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine($"Turn {nextTurn()}");
                    }

                    class Counter
                    {
                        private int count;

                        public int Next()
                        {
                            count++;
                            return count;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Blows against armour",
                Prompt = """
                    Write a method `Hit` that takes damage and armour and gives back the damage left after the armour, but never less than 1. Keep it in a `Func<int, int, int>` called `hit`. Use it on each blow in this list, which holds tuples:

                    ```
                    List<(int Damage, int Armour)> blows = [(12, 4), (6, 9), (20, 0)];
                    ```

                    ```text
                    12 against 4 armour: 8
                    6 against 9 armour: 1
                    20 against 0 armour: 20
                    ```
                    """,
                ExpectedOutput = "12 against 4 armour: 8\n6 against 9 armour: 1\n20 against 0 armour: 20",
                MustContain = ["Func<int, int, int> hit = Hit;", "hit("],
                MustNotContain = ["armour: 8", "armour: 1", "delegate "],
                Hint = "Math.Max(1, damage - armour) never goes below 1. A foreach can take each tuple apart as it goes: foreach ((int damage, int armour) in blows).",
                Solution = """
                    Func<int, int, int> hit = Hit;
                    List<(int Damage, int Armour)> blows = [(12, 4), (6, 9), (20, 0)];

                    foreach ((int damage, int armour) in blows)
                    {
                        Console.WriteLine($"{damage} against {armour} armour: {hit(damage, armour)}");
                    }

                    int Hit(int damage, int armour) => Math.Max(1, damage - armour);
                    """,
            },
            new Exercise
            {
                Id = "3.5.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Level up with ForEach",
                Prompt = """
                    This program levels up the party and then shows it, with two foreach loops. Replace both loops with ForEach, handing it two new methods: `LevelUp`, which adds 1 to a hero's level, and `Show`, which prints the line. It should still print:

                    ```text
                    Ayla is now level 7.
                    Bram is now level 3.
                    ```
                    """,
                StarterCode = """
                    List<Hero> party = [new Hero("Ayla", 6), new Hero("Bram", 2)];

                    foreach (Hero hero in party)
                    {
                        hero.Level++;
                    }

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name} is now level {hero.Level}.");
                    }

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; set; } = level;
                    }
                    """,
                ExpectedOutput = "Ayla is now level 7.\nBram is now level 3.",
                MustContain = [".ForEach(LevelUp)", ".ForEach(Show)"],
                MustNotContain = ["foreach"],
                Hint = "Both methods take a Hero and give back nothing, so both fit the Action<Hero> that ForEach wants: void LevelUp(Hero hero) => hero.Level++;.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 6), new Hero("Bram", 2)];

                    party.ForEach(LevelUp);
                    party.ForEach(Show);

                    void LevelUp(Hero hero) => hero.Level++;
                    void Show(Hero hero) => Console.WriteLine($"{hero.Name} is now level {hero.Level}.");

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; set; } = level;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The camp's commands",
                Prompt = """
                    Write a camp the player runs with typed commands. A class `Camp` has a private fire, starting at 2, and private rations, starting at 3, and three methods that take nothing and give back nothing:

                    - `Look` prints `The fire is at F. Rations left: R.`;
                    - `Stoke` adds 1 to the fire and prints `You add wood. The fire is at F.`;
                    - `Eat` takes one ration and prints `You eat. Rations left: R.`, or prints `There's nothing left to eat.` when there are none.

                    Make a Camp called `camp`, and keep the commands in a `Dictionary<string, Action>`: `look`, `stoke` and `eat`, each holding the camp's method. In a loop, print `What now?` and read a line, `sleep` if there's none. `sleep` leaves the loop; a known command runs its Action; anything else prints `Try look, stoke, eat or sleep.`. After the loop, print `You sleep by the fire.`. With the player typing `look`, `stoke`, `eat`, `dance`, `eat`, `eat`, `eat`, `look` and `sleep`, it prints:

                    ```text
                    What now?
                    The fire is at 2. Rations left: 3.
                    What now?
                    You add wood. The fire is at 3.
                    What now?
                    You eat. Rations left: 2.
                    What now?
                    Try look, stoke, eat or sleep.
                    What now?
                    You eat. Rations left: 1.
                    What now?
                    You eat. Rations left: 0.
                    What now?
                    There's nothing left to eat.
                    What now?
                    The fire is at 3. Rations left: 0.
                    What now?
                    You sleep by the fire.
                    ```
                    """,
                ExpectedOutput = "What now?\nThe fire is at 2. Rations left: 3.\nWhat now?\nYou add wood. The fire is at 3.\nWhat now?\nYou eat. Rations left: 2.\nWhat now?\nTry look, stoke, eat or sleep.\nWhat now?\nYou eat. Rations left: 1.\nWhat now?\nYou eat. Rations left: 0.\nWhat now?\nThere's nothing left to eat.\nWhat now?\nThe fire is at 3. Rations left: 0.\nWhat now?\nYou sleep by the fire.",
                Input = ["look", "stoke", "eat", "dance", "eat", "eat", "eat", "look", "sleep"],
                MustContain = ["Dictionary<string, Action>", "camp.Look", "camp.Stoke", "camp.Eat", "TryGetValue("],
                MustNotContain = ["The fire is at 2", "Rations left: 3"],
                Hint = "Build the dictionary with camp.Look and the others as method groups: each delegate remembers the camp. In the loop, if commands.TryGetValue(command, out Action? run) is true, call run().",
                Solution = """
                    Camp camp = new();
                    Dictionary<string, Action> commands = new()
                    {
                        ["look"] = camp.Look,
                        ["stoke"] = camp.Stoke,
                        ["eat"] = camp.Eat,
                    };

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        string command = Console.ReadLine() ?? "sleep";
                        if (command == "sleep")
                        {
                            break;
                        }

                        if (commands.TryGetValue(command, out Action? run))
                        {
                            run();
                        }
                        else
                        {
                            Console.WriteLine("Try look, stoke, eat or sleep.");
                        }
                    }

                    Console.WriteLine("You sleep by the fire.");

                    class Camp
                    {
                        private int fire = 2;
                        private int rations = 3;

                        public void Look() => Console.WriteLine($"The fire is at {fire}. Rations left: {rations}.");

                        public void Stoke()
                        {
                            fire++;
                            Console.WriteLine($"You add wood. The fire is at {fire}.");
                        }

                        public void Eat()
                        {
                            if (rations == 0)
                            {
                                Console.WriteLine("There's nothing left to eat.");
                                return;
                            }

                            rations--;
                            Console.WriteLine($"You eat. Rations left: {rations}.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.5.4.d1",
                Prompt = """
                    This program should print `Level 7 hero`, but it doesn't compile: error **CS0123** says no overload for Describe matches the delegate. Describe takes an int and gives back a string. Fix the delegate's type.
                    """,
                BrokenCode = """
                    Func<string, int> describe = Describe;
                    Console.WriteLine(describe(7));

                    string Describe(int level) => $"Level {level} hero";
                    """,
                ExpectedOutput = "Level 7 hero",
                Hint = "In a Func, the parameters come first and the return type comes last.",
                Solution = """
                    Func<int, string> describe = Describe;
                    Console.WriteLine(describe(7));

                    string Describe(int level) => $"Level {level} hero";
                    """,
            },
            new DebugDrill
            {
                Id = "3.5.4.d2",
                Prompt = """
                    This program should print `Dong!`, but it doesn't compile: error **CS0407** says RingBell has the wrong return type. RingBell gives back nothing. Fix the delegate's type, not the method.
                    """,
                BrokenCode = """
                    Func<string> ring = RingBell;
                    ring();

                    void RingBell() => Console.WriteLine("Dong!");
                    """,
                ExpectedOutput = "Dong!",
                Hint = "A Func holds methods that give back a value. Which delegate type from .NET holds methods that take nothing and give back nothing?",
                Solution = """
                    Action ring = RingBell;
                    ring();

                    void RingBell() => Console.WriteLine("Dong!");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What can a Func<string, int> hold?",
                null,
                ["Methods that take a string and give back an int", "Methods that take an int and give back a string", "Methods that take a string and an int, and give back nothing", "Only methods called Func"],
                0,
                "A Func's last type argument is what it gives back. The ones before it are the parameters."),
            new QuizQuestion(
                "Which delegate type holds void Rest(Hero hero, int hours)?",
                null,
                ["Action<Hero, int>", "Func<Hero, int>", "Func<Hero, int, void>", "Action<int, Hero>"],
                0,
                "Rest gives back nothing, so it's an Action, with its parameters in order: a Hero, then an int."),
            new QuizQuestion(
                "What does party.ForEach(Greet) do?",
                null,
                ["Calls Greet once for each item in party, in order", "Gives back a new list of greetings", "Calls Greet once, with the whole list", "Removes the items Greet says no to"],
                0,
                "ForEach takes an Action<T> and calls it on each item in turn."),
            new QuizQuestion(
                "attack is a Func<int, int>. Why is Attack a = attack; an error, when Attack is delegate int Attack(int power)?",
                null,
                ["They're different types, even with the same shape, so one can't be stored in the other", "Because a Func can't hold a method that takes an int", "Because Attack needs a method group made with new", "It isn't an error: the shapes match"],
                0,
                "Each delegate type is a class of its own. A method group turns into either one, but a delegate of one type isn't a delegate of the other."),
            new QuizQuestion(
                "When is a delegate type of your own better than a Func?",
                null,
                ["When its name and parameter names explain more than the shape does", "Always: Func is slower", "Never: Func can hold anything", "When the method gives back nothing"],
                0,
                "delegate int Damage(int power, int armour) says which int is which. Func<int, int, int> only says there are two."),
        ],
        RecapCards =
        [
            new RecapCard("3.5.4.c1", "What is a Func?", "A delegate type .NET gives you for methods that give back a value. The last type argument is what comes back: Func<int, string> takes an int and gives back a string."),
            new RecapCard("3.5.4.c2", "What is an Action?", "A delegate type .NET gives you for methods that give back nothing. Action<string> takes a string; a plain Action takes nothing."),
            new RecapCard("3.5.4.c3", "What does list.ForEach(method) do?", "It calls the method once for each item in the list, in order. The method must fit Action<T>."),
            new RecapCard("3.5.4.c4", "Are a Func<int, int> and your own delegate int Attack(int power) the same type?", "No. Both can hold the same methods, but a delegate of one type can't be stored in a variable of the other."),
        ],
    };

    private static LessonContent PredicateFindAndRemoveAll() => new()
    {
        LessonId = "3.5.5",
        Concept = """
            Many questions about a list are one question asked of each item in turn. Is this foe still standing? Is this item cheap enough? Does this name start with B? A method that answers one of them is a **predicate**: a method that answers true or false about a value, such as whether a monster is still alive.

            `bool IsDown(Foe foe) => foe.Health <= 0;` is a predicate. .NET has a delegate type for predicates, `Predicate<T>`, which takes a T and gives back a bool. And List<T> has methods that take one, and ask it about the items for you:

            - `Find(match)` gives back the first item the predicate says true to, or the type's default value (lesson 2.13.9) if there's none: null for a class or a record.
            - `FindAll(match)` gives back a new List<T> of every item it says true to, in order.
            - `FindIndex(match)` gives back the index of the first one, or -1.
            - `Exists(match)` gives back true if it says true to any item.
            - `TrueForAll(match)` gives back true if it says true to every item.
            - `RemoveAll(match)` removes every item it says true to, and gives back how many it removed.

            **Why you'd want them.** After a battle, the fallen foes leave the list. Lesson 3.1.7 did that with a for loop running backwards, so that removing an item didn't make the loop skip the next one. Now it's one line, and it can't skip anything: `foes.RemoveAll(IsDown);`.

            Think of a guard at a gate with a rule on a card: only travellers with a red seal may pass. The guard doesn't make the rule; she applies it to each traveller in turn. Find, RemoveAll and the rest are the guard. Your predicate is the card.

            **A predicate at work:**

            ```
            List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30)];

            int fallen = foes.RemoveAll(IsDown);
            Console.WriteLine($"{fallen} fell, {foes.Count} left.");

            Foe? strong = foes.Find(IsStrong);
            Console.WriteLine($"First strong foe: {strong?.Name ?? "none"}");

            bool IsDown(Foe foe) => foe.Health <= 0;
            bool IsStrong(Foe foe) => foe.Health >= 20;

            record Foe(string Name, int Health);
            ```

            ```text
            2 fell, 2 left.
            First strong foe: Bear
            ```

            **Piece by piece:**

            - IsDown and IsStrong each take a Foe and give back a bool, so each fits `Predicate<Foe>`, which is what these methods of a List<Foe> want. They're passed as method groups.
            - RemoveAll asks IsDown about every foe and removes the Rat and the Bandit. It gives back 2, the number removed.
            - Find asks IsStrong about each foe left, from the start, and stops at the first true: the Bear.
            - Find's answer is a `Foe?`, because when nothing matches it gives back null. `?.` and `??` (unit 2.5) deal with that.

            **Find and 0.** For a List<int>, the default value is 0, so Find gives back 0 when nothing matches. But 0 might be a real item, such as a free price. When it could be, use FindIndex, which gives back -1 for "not found", or Exists.

            **Predicate<T> or Func<T, bool>?** They're the same shape, but different types (lesson 3.5.4). List<T>'s methods want a Predicate<T>. A method group turns into either, so with named methods you'll rarely notice the difference; but a Func<Foe, bool> variable can't be passed where a Predicate<Foe> is wanted.

            **The rules:**

            1. A predicate takes one value and gives back a bool. `Predicate<T>` is .NET's delegate type for one.
            2. Find gives back the first match, or the default: null for classes and records, 0 for ints.
            3. FindAll gives back a new list of every match; FindIndex the first match's index, or -1.
            4. Exists says whether any item matches; TrueForAll whether every item does.
            5. RemoveAll removes every match, in one pass, and gives back how many it removed.

            **Common mistakes:**

            - Using Find's answer without checking it: `Foe strong = foes.Find(IsStrong);` gives warning **CS8600**, Converting null literal or possible null value to non-nullable type. If nothing matched, `strong.Name` then stops the program with a NullReferenceException. Make it a `Foe?` and check.
            - Trusting Find on a list of numbers. A 0 from Find might mean "found a 0" or "found nothing".
            - Calling the predicate instead of naming it: `foes.RemoveAll(IsDown())` doesn't compile. Pass `IsDown`, with no brackets.
            - Passing a Func: with `test` a Func<Foe, bool>, `foes.Find(test)` is **CS1503**, cannot convert from 'System.Func<Foe, bool>' to 'System.Predicate<Foe>'.
            """,
        UnderTheHood = """
            **The type itself.** Predicate<T> is declared in the System namespace like this:

            ```
            public delegate bool Predicate<in T>(T obj);
            ```

            One parameter in, a bool out. The in is the contravariance of lesson 3.4.8: a predicate about any Monster works as a predicate about Wolves.

            **They're linear searches.** Find, FindIndex and Exists ask the predicate about each item from the start, as lesson 3.1.5's linear search did, and stop at the first true. FindAll and RemoveAll always look at every item, and TrueForAll looks until the first false.

            **RemoveAll is quick.** It walks the list once, sliding each item it keeps down to fill the gaps, then cuts the leftover places off the end. Each item moves at most once. Removing the same items one at a time, with Remove or RemoveAt, would move every item after each one removed, every time (lesson 3.1.4).

            **Empty lists.** TrueForAll on an empty list gives back true, because no item breaks the rule. Exists on an empty list gives back false, because no item matches.

            **Arrays too.** Arrays have the same searches as static methods of the Array class, with the array first: `Array.Find(rolls, IsSix)`, `Array.FindAll`, `Array.FindIndex`, `Array.Exists` and `Array.TrueForAll`. There's no RemoveAll, because an array can't change its length.

            **And for a name you only know later.** A predicate takes just one value. To find the hero whose name the player typed, the predicate needs the name as well. One way is an instance method of a small object that holds it (lesson 3.5.3), as the third example shows. Unit 3.6 has a much shorter way.
            """,
        Examples =
        [
            new WorkedExample(
                "Clearing the fallen",
                """
                List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30)];

                int fallen = foes.RemoveAll(IsDown);
                Console.WriteLine($"{fallen} foes fell.");

                foreach (Foe foe in foes)
                {
                    Console.WriteLine($"{foe.Name} is still standing, with {foe.Health} health.");
                }

                bool IsDown(Foe foe) => foe.Health <= 0;

                record Foe(string Name, int Health);
                """,
                """
                This prints:

                ```text
                2 foes fell.
                Wolf is still standing, with 12 health.
                Bear is still standing, with 30 health.
                ```

                IsDown is the predicate: it answers one question about one foe. RemoveAll asks it about every foe, removes each one it says true to, and gives back how many that was. The foes left keep their order.

                **Try this:** change IsDown to `foe.Health < 20`. Now the Wolf goes too, and 3 foes fall.
                """),
            new WorkedExample(
                "Finding, and not finding",
                """
                List<Hero> party = [new Hero("Ayla", 40), new Hero("Bram", 12), new Hero("Cole", 8)];

                Hero? wounded = party.Find(IsWounded);
                Console.WriteLine($"First wounded: {wounded?.Name ?? "nobody"}");
                Console.WriteLine($"Their place in the party: {party.FindIndex(IsWounded)}");

                Hero? fallen = party.Find(IsFallen);
                Console.WriteLine($"First fallen: {fallen?.Name ?? "nobody"}");
                Console.WriteLine($"Their place in the party: {party.FindIndex(IsFallen)}");

                bool IsWounded(Hero hero) => hero.Health < 20;
                bool IsFallen(Hero hero) => hero.Health <= 0;

                record Hero(string Name, int Health);
                """,
                """
                This prints:

                ```text
                First wounded: Bram
                Their place in the party: 1
                First fallen: nobody
                Their place in the party: -1
                ```

                Find and FindIndex both stop at the first match. Bram and Cole are both wounded, but Bram comes first, at index 1. Nobody has fallen, so Find gives back null, which `?? "nobody"` replaces, and FindIndex gives back -1.

                **Try this:** use `party.FindAll(IsWounded)` and print its Count. It holds both Bram and Cole.
                """),
            new WorkedExample(
                "A predicate that knows a name",
                """
                List<Hero> party = [new Hero("Ayla", 40), new Hero("Bram", 12), new Hero("Cole", 8)];
                string[] wanted = ["Cole", "Dara"];

                foreach (string name in wanted)
                {
                    NameIs check = new(name);
                    Hero? hero = party.Find(check.Matches);
                    Console.WriteLine(hero is null ? $"{name} isn't in the party." : $"{hero.Name} has {hero.Health} health.");
                }

                record Hero(string Name, int Health);

                class NameIs(string name)
                {
                    public bool Matches(Hero hero) => hero.Name == name;
                }
                """,
                """
                This prints:

                ```text
                Cole has 8 health.
                Dara isn't in the party.
                ```

                A predicate gets only the item. Here it also needs the name to look for, which the program only knows as it runs. So the predicate is an instance method, Matches, of a small NameIs object that holds the name. `check.Matches` is a method group that remembers its object (lesson 3.5.3), so Find asks Cole's NameIs about each hero.

                **Try this:** add `"Ayla"` to the names wanted.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<int> prices = [12, 7, 30];
                Console.WriteLine(prices.Find(IsFree));

                bool IsFree(int price) => price == 0;
                """,
                "What does this print?",
                ["0", "-1", "Nothing: an empty line", "It stops with a NullReferenceException"],
                0,
                "No price is free, so Find gives back the default value for an int, which is 0. That's why FindIndex or Exists is safer for numbers."),
            new PredictQuestion(
                """
                List<string> bag = ["herb", "rock", "herb", "bone", "rock"];
                int dropped = bag.RemoveAll(IsRock);
                Console.WriteLine($"{dropped} {bag.Count}");

                bool IsRock(string item) => item == "rock";
                """,
                "What does this print?",
                ["2 3", "3 2", "1 4", "True 3"],
                0,
                "RemoveAll removes both rocks and gives back how many it removed, 2. Three items are left."),
            new PredictQuestion(
                """
                List<int> healths = [];
                Console.WriteLine(healths.TrueForAll(IsAlive));

                bool IsAlive(int health) => health > 0;
                """,
                "What does this print?",
                ["True", "False", "0", "It stops with an exception, because the list is empty"],
                0,
                "With no items, nothing breaks the rule, so TrueForAll gives back true. Exists on an empty list would give back false."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.5.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Clear the field",
                Prompt = """
                    Write a record `Foe(string Name, int Health)` and a list of foes: Rat (0), Wolf (12), Bandit (0), Bear (30) and Crow (0). Write a predicate `IsDown`, true when a foe's health is 0 or less, and use RemoveAll with it. Print how many fell, then the names of the foes still standing:

                    ```text
                    3 foes fell.
                    Still standing: Wolf, Bear
                    ```
                    """,
                ExpectedOutput = "3 foes fell.\nStill standing: Wolf, Bear",
                MustContain = [".RemoveAll(IsDown)"],
                MustNotContain = ["3 foes", "Wolf, Bear", "RemoveAt"],
                Hint = "RemoveAll gives back how many it removed, so keep its answer in an int. For the names, add each foe's Name to a List<string> and string.Join them.",
                Solution = """
                    List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30), new Foe("Crow", 0)];

                    int fallen = foes.RemoveAll(IsDown);
                    Console.WriteLine($"{fallen} foes fell.");

                    List<string> names = [];
                    foreach (Foe foe in foes)
                    {
                        names.Add(foe.Name);
                    }

                    Console.WriteLine($"Still standing: {string.Join(", ", names)}");

                    bool IsDown(Foe foe) => foe.Health <= 0;

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.5.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The first bargain",
                Prompt = """
                    Write a record `Item(string Name, int Price)` and a list of the trader's stock: Lantern (12), Rope (3), Map (8) and Bread (1). Use Find with two predicates: `IsBargain`, true for a price of 5 or less, and `IsFree`, true for a price of 0. Print each answer's name, or `none`:

                    ```text
                    First bargain: Rope
                    First free item: none
                    ```
                    """,
                ExpectedOutput = "First bargain: Rope\nFirst free item: none",
                MustContain = [".Find(IsBargain)", ".Find(IsFree)"],
                MustNotContain = ["First bargain: Rope", "foreach"],
                Hint = "Find gives back an Item?, null when nothing matches, so keep it in an Item? variable and print found?.Name ?? \"none\".",
                Solution = """
                    List<Item> stock = [new Item("Lantern", 12), new Item("Rope", 3), new Item("Map", 8), new Item("Bread", 1)];

                    Item? bargain = stock.Find(IsBargain);
                    Item? free = stock.Find(IsFree);

                    Console.WriteLine($"First bargain: {bargain?.Name ?? "none"}");
                    Console.WriteLine($"First free item: {free?.Name ?? "none"}");

                    bool IsBargain(Item item) => item.Price <= 5;
                    bool IsFree(Item item) => item.Price == 0;

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.5.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Is anyone wounded?",
                Prompt = """
                    This program checks the party's health with a loop and a flag. Replace the loop and the flag with one call to `Exists`, using the predicate that's already there. It should still print:

                    ```text
                    Someone needs healing: True
                    ```
                    """,
                StarterCode = """
                    List<int> healths = [40, 12, 35];

                    bool anyWounded = false;
                    foreach (int health in healths)
                    {
                        if (IsWounded(health))
                        {
                            anyWounded = true;
                        }
                    }

                    Console.WriteLine($"Someone needs healing: {anyWounded}");

                    bool IsWounded(int health) => health < 20;
                    """,
                ExpectedOutput = "Someone needs healing: True",
                MustContain = [".Exists(IsWounded)"],
                MustNotContain = ["foreach", "= false"],
                Hint = "healths.Exists(IsWounded) gives back true if IsWounded says true to any item. Keep it in the bool.",
                Solution = """
                    List<int> healths = [40, 12, 35];

                    bool anyWounded = healths.Exists(IsWounded);
                    Console.WriteLine($"Someone needs healing: {anyWounded}");

                    bool IsWounded(int health) => health < 20;
                    """,
            },
            new Exercise
            {
                Id = "3.5.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Just the potions",
                Prompt = """
                    Write a program with this bag, and a predicate `IsPotion` that's true when an item starts with `potion`. Use FindAll to get a new list of just the potions, then print how many there are and each one:

                    ```
                    List<string> bag = ["potion of healing", "rope", "potion of speed", "bread", "potion of sight"];
                    ```

                    ```text
                    3 potions:
                    potion of healing
                    potion of speed
                    potion of sight
                    ```
                    """,
                ExpectedOutput = "3 potions:\npotion of healing\npotion of speed\npotion of sight",
                MustContain = [".FindAll(IsPotion)"],
                MustNotContain = ["3 potions", "RemoveAll"],
                Hint = "List<string> potions = bag.FindAll(IsPotion); leaves bag as it was. IsPotion can use item.StartsWith(\"potion\").",
                Solution = """
                    List<string> bag = ["potion of healing", "rope", "potion of speed", "bread", "potion of sight"];

                    List<string> potions = bag.FindAll(IsPotion);
                    Console.WriteLine($"{potions.Count} potions:");
                    foreach (string potion in potions)
                    {
                        Console.WriteLine(potion);
                    }

                    bool IsPotion(string item) => item.StartsWith("potion");
                    """,
            },
            new Exercise
            {
                Id = "3.5.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: where is the first trap?",
                Prompt = """
                    Without looking back, write a record `Room(string Name, bool Trapped)` and a method `Report` that takes a title and a `List<Room>`. It uses FindIndex with a predicate `IsTrapped` to find the first trapped room, and prints its number, counting from 1, and its name, or `no traps`. Report on these two lists:

                    ```
                    List<Room> path = [new Room("Gate", false), new Room("Hall", false), new Room("Crypt", true), new Room("Vault", true)];
                    List<Room> garden = [new Room("Lawn", false), new Room("Pond", false)];
                    ```

                    ```text
                    The path: first trap in room 3, the Crypt
                    The garden: no traps
                    ```
                    """,
                ExpectedOutput = "The path: first trap in room 3, the Crypt\nThe garden: no traps",
                MustContain = [".FindIndex(IsTrapped)", "-1"],
                MustNotContain = ["room 3", "the Crypt"],
                Hint = "FindIndex gives back -1 when no room matches; otherwise the index, so the room's number is index + 1 and its name is rooms[index].Name.",
                Solution = """
                    List<Room> path = [new Room("Gate", false), new Room("Hall", false), new Room("Crypt", true), new Room("Vault", true)];
                    List<Room> garden = [new Room("Lawn", false), new Room("Pond", false)];

                    Report("The path", path);
                    Report("The garden", garden);

                    void Report(string title, List<Room> rooms)
                    {
                        int index = rooms.FindIndex(IsTrapped);
                        if (index == -1)
                        {
                            Console.WriteLine($"{title}: no traps");
                        }
                        else
                        {
                            Console.WriteLine($"{title}: first trap in room {index + 1}, the {rooms[index].Name}");
                        }
                    }

                    bool IsTrapped(Room room) => room.Trapped;

                    record Room(string Name, bool Trapped);
                    """,
            },
            new Exercise
            {
                Id = "3.5.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Out with the rubbish",
                Prompt = """
                    This program drops the junk from a bag with a for loop that runs backwards. Replace the loop with one call to RemoveAll, keeping IsJunk. It should still print:

                    ```text
                    Dropped 4. Kept: gem, coin
                    ```
                    """,
                StarterCode = """
                    List<string> bag = ["bone", "gem", "rag", "coin", "bone", "rag"];

                    int dropped = 0;
                    for (int i = bag.Count - 1; i >= 0; i--)
                    {
                        if (IsJunk(bag[i]))
                        {
                            bag.RemoveAt(i);
                            dropped++;
                        }
                    }

                    Console.WriteLine($"Dropped {dropped}. Kept: {string.Join(", ", bag)}");

                    bool IsJunk(string item) => item == "bone" || item == "rag";
                    """,
                ExpectedOutput = "Dropped 4. Kept: gem, coin",
                MustContain = [".RemoveAll(IsJunk)"],
                MustNotContain = ["for (", "RemoveAt", "dropped++"],
                Hint = "RemoveAll does the loop, the removing and the counting: int dropped = bag.RemoveAll(IsJunk);.",
                Solution = """
                    List<string> bag = ["bone", "gem", "rag", "coin", "bone", "rag"];

                    int dropped = bag.RemoveAll(IsJunk);
                    Console.WriteLine($"Dropped {dropped}. Kept: {string.Join(", ", bag)}");

                    bool IsJunk(string item) => item == "bone" || item == "rag";
                    """,
            },
            new Exercise
            {
                Id = "3.5.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ready to set out?",
                Prompt = """
                    Write a record `Hero(string Name, int Health, bool HasTorch)` and a party: Ayla (30, with a torch), Bram (8, with a torch) and Cole (25, with a torch). Write three predicates, `IsHealthy` (health 10 or more), `CarriesTorch` and `NeedsRest` (health below 10), and use TrueForAll twice and FindAll once to print:

                    ```text
                    Everyone is healthy: False
                    Everyone has a torch: True
                    Needs rest: Bram
                    ```
                    """,
                ExpectedOutput = "Everyone is healthy: False\nEveryone has a torch: True\nNeeds rest: Bram",
                MustContain = [".TrueForAll(IsHealthy)", ".TrueForAll(CarriesTorch)", ".FindAll(NeedsRest)"],
                MustNotContain = ["healthy: False", "torch: True", "Needs rest: Bram"],
                Hint = "TrueForAll gives back a bool, which prints as True or False. FindAll gives back a list of heroes; collect their names in a List<string> and string.Join them.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 30, true), new Hero("Bram", 8, true), new Hero("Cole", 25, true)];

                    Console.WriteLine($"Everyone is healthy: {party.TrueForAll(IsHealthy)}");
                    Console.WriteLine($"Everyone has a torch: {party.TrueForAll(CarriesTorch)}");

                    List<string> resting = [];
                    foreach (Hero hero in party.FindAll(NeedsRest))
                    {
                        resting.Add(hero.Name);
                    }

                    Console.WriteLine($"Needs rest: {string.Join(", ", resting)}");

                    bool IsHealthy(Hero hero) => hero.Health >= 10;
                    bool CarriesTorch(Hero hero) => hero.HasTorch;
                    bool NeedsRest(Hero hero) => hero.Health < 10;

                    record Hero(string Name, int Health, bool HasTorch);
                    """,
            },
            new Exercise
            {
                Id = "3.5.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Clearing the barrow",
                Prompt = """
                    Write a class `Foe` with a Name and a Health that can change, and a list of foes: Skeleton (12), Ghoul (20), Rat (5) and Bat (6). Each round the hero's cleave hits every foe for 7. Then use FindAll with `IsDown` (health 0 or less) to get the fallen, RemoveAll with the same predicate to take them away, and print who went down and how many are left. Keep going until no foes are left:

                    ```text
                    Round 1: down went Rat, Bat. 2 left.
                    Round 2: down went Skeleton. 1 left.
                    Round 3: down went Ghoul. 0 left.
                    The barrow is clear after 3 rounds.
                    ```
                    """,
                ExpectedOutput = "Round 1: down went Rat, Bat. 2 left.\nRound 2: down went Skeleton. 1 left.\nRound 3: down went Ghoul. 0 left.\nThe barrow is clear after 3 rounds.",
                MustContain = [".FindAll(IsDown)", ".RemoveAll(IsDown)", "class Foe"],
                MustNotContain = ["Round 1:", "3 rounds", "RemoveAt"],
                Hint = "Changing each foe's Health inside a foreach is fine: only adding or removing items breaks a foreach. Call FindAll before RemoveAll, while the fallen are still in the list. A small method can turn a list of foes into their names, joined with commas.",
                Solution = """
                    List<Foe> foes = [new Foe("Skeleton", 12), new Foe("Ghoul", 20), new Foe("Rat", 5), new Foe("Bat", 6)];
                    int round = 0;

                    while (foes.Count > 0)
                    {
                        round++;
                        foreach (Foe foe in foes)
                        {
                            foe.Health -= 7;
                        }

                        List<Foe> fallen = foes.FindAll(IsDown);
                        foes.RemoveAll(IsDown);
                        Console.WriteLine($"Round {round}: down went {Names(fallen)}. {foes.Count} left.");
                    }

                    Console.WriteLine($"The barrow is clear after {round} rounds.");

                    string Names(List<Foe> group)
                    {
                        List<string> names = [];
                        foreach (Foe foe in group)
                        {
                            names.Add(foe.Name);
                        }

                        return string.Join(", ", names);
                    }

                    bool IsDown(Foe foe) => foe.Health <= 0;

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; set; } = health;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.5.5.d1",
                Prompt = """
                    No price in this list is over 100, so the program should print `No price over 100.`. Instead it prints `First price over 100: 0`, because Find gives back 0 when nothing matches. Fix it so "found nothing" can't be mistaken for a price, using FindIndex.
                    """,
                BrokenCode = """
                    List<int> prices = [12, 40, 7];

                    int costly = prices.Find(IsCostly);
                    Console.WriteLine($"First price over 100: {costly}");

                    bool IsCostly(int price) => price > 100;
                    """,
                ExpectedOutput = "No price over 100.",
                Hint = "FindIndex gives back -1 when nothing matches, and -1 can never be a real index. Check for it before reading prices[index].",
                Solution = """
                    List<int> prices = [12, 40, 7];

                    int index = prices.FindIndex(IsCostly);
                    if (index == -1)
                    {
                        Console.WriteLine("No price over 100.");
                    }
                    else
                    {
                        Console.WriteLine($"First price over 100: {prices[index]}");
                    }

                    bool IsCostly(int price) => price > 100;
                    """,
            },
            new DebugDrill
            {
                Id = "3.5.5.d2",
                Prompt = """
                    This program should print `Boss: none`, because there's no boss among these foes. Instead the compiler warns, starting with **CS8600**, and the program stops with a NullReferenceException. Fix it so a missing boss is handled.
                    """,
                BrokenCode = """
                    List<Foe> foes = [new Foe("Rat", 3), new Foe("Wolf", 12)];

                    Foe boss = foes.Find(IsBoss);
                    Console.WriteLine($"Boss: {boss.Name}");

                    bool IsBoss(Foe foe) => foe.Health >= 100;

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "Boss: none",
                Hint = "Find gives back null when nothing matches, so its answer is a Foe?. ?. and ?? turn a missing boss into the word none.",
                Solution = """
                    List<Foe> foes = [new Foe("Rat", 3), new Foe("Wolf", 12)];

                    Foe? boss = foes.Find(IsBoss);
                    Console.WriteLine($"Boss: {boss?.Name ?? "none"}");

                    bool IsBoss(Foe foe) => foe.Health >= 100;

                    record Foe(string Name, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a predicate?",
                null,
                ["A method that answers true or false about a value", "A method that changes every item in a list", "A list of the items that passed a test", "A method that gives back the first item of a list"],
                0,
                "IsDown, IsWounded and IsBargain are predicates: each takes one value and gives back a bool."),
            new QuizQuestion(
                "What does foes.RemoveAll(IsDown) give back?",
                null,
                ["How many foes it removed", "The list of foes removed", "true if it removed any", "Nothing: it's void"],
                0,
                "RemoveAll removes every foe IsDown says true to, and tells you how many that was."),
            new QuizQuestion(
                "Why can Find be misleading on a List<int>?",
                null,
                ["When nothing matches it gives back 0, which might also be a real item", "It only works on lists of strings", "It gives back -1 when nothing matches", "It sorts the list first"],
                0,
                "Find gives back the default value when nothing matches, and an int's default is 0. FindIndex's -1 can't be mistaken for an index."),
            new QuizQuestion(
                "Which method tells you whether every hero carries a torch?",
                null,
                ["party.TrueForAll(CarriesTorch)", "party.Exists(CarriesTorch)", "party.Find(CarriesTorch)", "party.FindAll(CarriesTorch)"],
                0,
                "TrueForAll is true only if the predicate says true to every item. Exists is true if it says true to any."),
            new QuizQuestion(
                "test is a Func<Foe, bool>. What happens with foes.Find(test)?",
                null,
                ["Error CS1503: a Func<Foe, bool> can't be passed where a Predicate<Foe> is wanted", "It works, because the shapes match", "It finds every foe", "It stops with a NullReferenceException"],
                0,
                "Same shape, different types. A method group would turn into a Predicate<Foe>, but a Func variable is already a Func."),
        ],
        RecapCards =
        [
            new RecapCard("3.5.5.c1", "What is a predicate, and what's .NET's delegate type for one?", "A method that answers true or false about a value. Predicate<T> takes a T and gives back a bool."),
            new RecapCard("3.5.5.c2", "What do Find, FindAll and FindIndex give back?", "Find: the first match, or the default (null, or 0 for an int). FindAll: a new list of every match. FindIndex: the first match's index, or -1."),
            new RecapCard("3.5.5.c3", "How do you remove every item that passes a test?", "list.RemoveAll(Test). It removes them all in one pass and gives back how many it removed."),
            new RecapCard("3.5.5.c4", "What's the difference between Exists and TrueForAll?", "Exists is true if any item matches. TrueForAll is true only if every item does, and it's true for an empty list."),
        ],
    };

    private static LessonContent DelegatesAsParameters() => new()
    {
        LessonId = "3.5.6",
        Concept = """
            So far you've handed methods to .NET's methods: Sort, ForEach, Find and RemoveAll all take a delegate and call it. Your own methods can do the same. A parameter can have a delegate type, just as it can be an int or a string, and inside the method you call it like any other method.

            **A method that takes a test:**

            ```
            List<int> rolls = [3, 8, 6, 12, 7];
            Console.WriteLine($"High rolls: {Count(rolls, IsHigh)}");
            Console.WriteLine($"Even rolls: {Count(rolls, IsEven)}");

            int Count(List<int> numbers, Predicate<int> test)
            {
                int count = 0;
                foreach (int number in numbers)
                {
                    if (test(number))
                    {
                        count++;
                    }
                }

                return count;
            }

            bool IsHigh(int roll) => roll >= 8;
            bool IsEven(int roll) => roll % 2 == 0;
            ```

            ```text
            High rolls: 2
            Even rolls: 3
            ```

            **Piece by piece:**

            - `Predicate<int> test` is a parameter whose type is a delegate type. Whoever calls Count must hand it a method that takes an int and gives back a bool.
            - Inside, `test(number)` calls whatever method was handed in. Count doesn't know or care which.
            - The calls pass method groups: `Count(rolls, IsHigh)`. Count runs once with IsHigh as its test, and once with IsEven.

            **Why you'd want it.** Some methods are the same apart from one small part. Counting high rolls and counting even rolls both walk the list and add 1; only the test is different. So write the walk once, and take the part that differs as a delegate. A new kind of count is then a new small method, with no change to Count at all: the open-closed principle of lesson 2.19.2, at work.

            Think of a smith casting metal. Heating it and pouring it work the same way every time; the mould handed to the smith decides whether a sword or a horseshoe comes out. Count is the smith, and the predicate is the mould.

            **Any delegate type.** Pick the one that fits what the method needs from its caller:

            - a `Predicate<T>` or a `Func<T, bool>` for a test;
            - a `Func<T, TResult>` for a value worked out from each item, such as a score;
            - an `Action<T>` for something to do to each item.

            For example, this method finds the best hero by any measure it's handed:

            ```
            Hero Best(List<Hero> party, Func<Hero, int> score)
            {
                Hero best = party[0];
                foreach (Hero hero in party)
                {
                    if (score(hero) > score(best))
                    {
                        best = hero;
                    }
                }

                return best;
            }
            ```

            `Best(party, LevelOf)` gives back the highest level, and `Best(party, GoldOf)` the richest, with `int LevelOf(Hero hero) => hero.Level;` and the like.

            **Generic methods.** Give the method a type parameter (lesson 2.13.2), and one method works for items of any type:

            ```
            int Count<T>(IEnumerable<T> items, Predicate<T> test)
            ```

            For `Count(rolls, IsHigh)`, C# works out from the first argument that T is int, and then turns IsHigh into a Predicate<int>. The same Count now works on a list of names, an array of rooms or any other sequence.

            **The rules:**

            1. A parameter can have any delegate type: Func, Action, Predicate, or one of your own.
            2. Inside the method, call it like a method, as often as you need.
            3. The caller passes a method group, without brackets.
            4. Keep what's always the same in the method, and take what changes as a delegate.
            5. A generic method with a delegate parameter works for items of any type.

            **Common mistakes:**

            - Calling the method in the argument: `Count(rolls, IsHigh(8))` hands Count a bool. That's **CS1503**, cannot convert from 'bool' to 'System.Predicate<int>'.
            - Passing a method that doesn't fit, such as one that takes a string where a Predicate<int> is wanted. It doesn't compile.
            - Taking a delegate and forgetting to call it, or calling it with the wrong value, such as `test(count)` instead of `test(number)`. It compiles, but the answers are wrong.
            """,
        UnderTheHood = """
            **Only a reference travels.** Passing a delegate passes a reference to the delegate object (unit 2.5), so it costs no more than passing any other object. The method's code isn't copied anywhere.

            **Delegate or interface?** Unit 2.10 could do the same job with an interface and a class for each test:

            ```
            interface IRollTest
            {
                bool Check(int roll);
            }
            ```

            A delegate needs no class at all: any method that fits will do, including one that belongs to another object. Use an interface when the behaviour needs several methods, or data and methods together; use a delegate when it's one method.

            **How LINQ is built.** Unit 3.8's LINQ methods are written just like Count: each takes a sequence and a delegate, and calls the delegate for each item. When you meet them, you'll know what they do inside.
            """,
        Examples =
        [
            new WorkedExample(
                "One count, many tests",
                """
                List<int> rolls = [3, 8, 6, 12, 7];

                Console.WriteLine($"High rolls: {Count(rolls, IsHigh)}");
                Console.WriteLine($"Even rolls: {Count(rolls, IsEven)}");
                Console.WriteLine($"Lucky sevens: {Count(rolls, IsSeven)}");

                int Count(List<int> numbers, Predicate<int> test)
                {
                    int count = 0;
                    foreach (int number in numbers)
                    {
                        if (test(number))
                        {
                            count++;
                        }
                    }

                    return count;
                }

                bool IsHigh(int roll) => roll >= 8;
                bool IsEven(int roll) => roll % 2 == 0;
                bool IsSeven(int roll) => roll == 7;
                """,
                """
                This prints:

                ```text
                High rolls: 2
                Even rolls: 3
                Lucky sevens: 1
                ```

                One Count, three tests. The third count needed no change to Count: just a new predicate, IsSeven, and a new call.

                **Try this:** write `bool IsLow(int roll) => roll <= 3;` and count the low rolls.
                """),
            new WorkedExample(
                "An effect for the whole party",
                """
                List<Hero> party = [new Hero("Ayla", 40), new Hero("Bram", 90)];

                Apply(party, "potion", Potion);
                Apply(party, "poison", Poison);

                void Apply(List<Hero> heroes, string effectName, Func<int, int> effect)
                {
                    foreach (Hero hero in heroes)
                    {
                        hero.Health = effect(hero.Health);
                        Console.WriteLine($"{hero.Name} after the {effectName}: {hero.Health}");
                    }
                }

                int Potion(int health) => Math.Min(100, health + 20);
                int Poison(int health) => health - 5;

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; set; } = health;
                }
                """,
                """
                This prints:

                ```text
                Ayla after the potion: 60
                Bram after the potion: 100
                Ayla after the poison: 55
                Bram after the poison: 95
                ```

                Apply walks the party and gives each hero a new health; the effect it's handed says what the new health is. A potion adds 20 but stops at 100, which is why Bram only reaches 100. A poison takes 5. Apply has no idea which effect it was given.

                **Try this:** write a `Bless` effect that doubles a hero's health, up to 100, and apply it after the poison.
                """),
            new WorkedExample(
                "The best by any measure",
                """
                List<Hero> party = [new Hero("Ayla", 7, 40), new Hero("Bram", 3, 95), new Hero("Cole", 5, 60)];

                Console.WriteLine($"Highest level: {Best(party, LevelOf).Name}");
                Console.WriteLine($"Richest: {Best(party, GoldOf).Name}");

                Hero Best(List<Hero> heroes, Func<Hero, int> score)
                {
                    Hero best = heroes[0];
                    foreach (Hero hero in heroes)
                    {
                        if (score(hero) > score(best))
                        {
                            best = hero;
                        }
                    }

                    return best;
                }

                int LevelOf(Hero hero) => hero.Level;
                int GoldOf(Hero hero) => hero.Gold;

                record Hero(string Name, int Level, int Gold);
                """,
                """
                This prints:

                ```text
                Highest level: Ayla
                Richest: Bram
                ```

                Best keeps the best hero so far, starting with the first, and swaps when a hero scores higher. What "scores higher" means is up to the Func: LevelOf scores by level, GoldOf by gold. Best calls `score` twice in each comparison, once for each hero.

                **Try this:** write `int Wealth(Hero hero) => hero.Gold * hero.Level;` and find the best by that.
                """),
            new WorkedExample(
                "A count for any sequence",
                """
                string[] names = ["Ayla", "Bramwell", "Cole"];
                List<int> rolls = [3, 8, 6, 12, 7];

                Console.WriteLine($"Short names: {Count(names, IsShort)}");
                Console.WriteLine($"High rolls: {Count(rolls, IsHigh)}");

                int Count<T>(IEnumerable<T> items, Predicate<T> test)
                {
                    int count = 0;
                    foreach (T item in items)
                    {
                        if (test(item))
                        {
                            count++;
                        }
                    }

                    return count;
                }

                bool IsShort(string name) => name.Length <= 4;
                bool IsHigh(int roll) => roll >= 8;
                """,
                """
                This prints:

                ```text
                Short names: 2
                High rolls: 2
                ```

                Count is now generic. For the first call, C# sees a string[], works out that T is string, and turns IsShort into a Predicate<string>. For the second, T is int. One method counts anything, in any sequence (lesson 3.4.1).

                **Try this:** count the names that start with C, with a predicate of your own.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Twice(AddThree, 4));

                int Twice(Func<int, int> change, int value) => change(change(value));
                int AddThree(int value) => value + 3;
                """,
                "What does this print?",
                ["10", "7", "14", "13"],
                0,
                "Twice calls change on the value, then again on the answer: 4 + 3 is 7, and 7 + 3 is 10."),
            new PredictQuestion(
                """
                List<string> names = ["Ayla", "Bramwell", "Cole", "Dara"];
                Console.WriteLine(Count(names, IsShort));

                int Count(List<string> items, Predicate<string> test)
                {
                    int count = 0;
                    foreach (string item in items)
                    {
                        if (test(item))
                        {
                            count++;
                        }
                    }

                    return count;
                }

                bool IsShort(string name) => name.Length <= 4;
                """,
                "What does this print?",
                ["3", "1", "4", "0"],
                0,
                "Count asks IsShort about each name. Ayla, Cole and Dara have 4 letters; Bramwell has 8."),
            new PredictQuestion(
                """
                List<int> rolls = [3, 8, 6];
                Console.WriteLine(Count(rolls, IsHigh(8)));

                int Count(List<int> numbers, Predicate<int> test)
                {
                    int count = 0;
                    foreach (int number in numbers)
                    {
                        if (test(number))
                        {
                            count++;
                        }
                    }

                    return count;
                }

                bool IsHigh(int roll) => roll >= 8;
                """,
                "What happens?",
                ["It doesn't compile: CS1503, because IsHigh(8) is a bool, not a Predicate<int>", "It prints 1", "It prints 3", "It prints 0"],
                0,
                "IsHigh(8) calls IsHigh and gives back true. Count wants the method itself: IsHigh, with no brackets."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.5.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Count with any test",
                Prompt = """
                    Write a method `CountWhere` that takes a `List<int>` and a `Predicate<int>`, and gives back how many numbers the predicate says true to. Use it with two predicates on these rolls: `IsCritical` (18 or more) and `IsMiss` (2 or less):

                    ```
                    List<int> rolls = [20, 1, 14, 18, 2, 9, 2];
                    ```

                    ```text
                    Critical hits: 2
                    Misses: 3
                    ```
                    """,
                ExpectedOutput = "Critical hits: 2\nMisses: 3",
                MustContain = ["Predicate<int>", "CountWhere(rolls, IsCritical)", "CountWhere(rolls, IsMiss)"],
                MustNotContain = ["Critical hits: 2", "Misses: 3", "FindAll", "Exists"],
                Hint = "Inside CountWhere, a foreach over the numbers adds 1 to a count whenever test(number) is true. Pass the predicates by name.",
                Solution = """
                    List<int> rolls = [20, 1, 14, 18, 2, 9, 2];

                    Console.WriteLine($"Critical hits: {CountWhere(rolls, IsCritical)}");
                    Console.WriteLine($"Misses: {CountWhere(rolls, IsMiss)}");

                    int CountWhere(List<int> numbers, Predicate<int> test)
                    {
                        int count = 0;
                        foreach (int number in numbers)
                        {
                            if (test(number))
                            {
                                count++;
                            }
                        }

                        return count;
                    }

                    bool IsCritical(int roll) => roll >= 18;
                    bool IsMiss(int roll) => roll <= 2;
                    """,
            },
            new Exercise
            {
                Id = "3.5.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Apply to all",
                Prompt = """
                    This program calls `ApplyAll`, but the method isn't written yet. Write `List<int> ApplyAll(List<int> values, Func<int, int> change)`, which gives back a new list holding change's answer for each value, in order, and leaves the old list alone. It should print:

                    ```text
                    60, 95, 100
                    35, 70, 85
                    ```
                    """,
                StarterCode = """
                    List<int> healths = [40, 75, 90];

                    Console.WriteLine(string.Join(", ", ApplyAll(healths, Potion)));
                    Console.WriteLine(string.Join(", ", ApplyAll(healths, Poison)));

                    // Write ApplyAll here.

                    int Potion(int health) => Math.Min(100, health + 20);
                    int Poison(int health) => health - 5;
                    """,
                ExpectedOutput = "60, 95, 100\n35, 70, 85",
                MustContain = ["Func<int, int> change"],
                MustNotContain = ["60, 95", "ConvertAll"],
                Hint = "Start with an empty List<int>, and for each value add change(value) to it. Give back the new list.",
                Solution = """
                    List<int> healths = [40, 75, 90];

                    Console.WriteLine(string.Join(", ", ApplyAll(healths, Potion)));
                    Console.WriteLine(string.Join(", ", ApplyAll(healths, Poison)));

                    List<int> ApplyAll(List<int> values, Func<int, int> change)
                    {
                        List<int> changed = [];
                        foreach (int value in values)
                        {
                            changed.Add(change(value));
                        }

                        return changed;
                    }

                    int Potion(int health) => Math.Min(100, health + 20);
                    int Poison(int health) => health - 5;
                    """,
            },
            new Exercise
            {
                Id = "3.5.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Again and again",
                Prompt = """
                    Write a method `void Repeat(int times, Action action)` that calls the Action that many times. Use it to hammer three times and to hiss twice, with two methods, `Hammer` and `Hiss`:

                    ```text
                    Clang!
                    Clang!
                    Clang!
                    Hiss!
                    Hiss!
                    ```
                    """,
                ExpectedOutput = "Clang!\nClang!\nClang!\nHiss!\nHiss!",
                MustContain = ["Action action", "Repeat(3, Hammer)", "Repeat(2, Hiss)"],
                MustNotContain = ["Hammer();", "Hiss();"],
                Hint = "void Repeat(int times, Action action) runs a for loop that calls action() each time round. Hammer and Hiss take nothing and give back nothing, so they fit a plain Action.",
                Solution = """
                    Repeat(3, Hammer);
                    Repeat(2, Hiss);

                    void Repeat(int times, Action action)
                    {
                        for (int i = 0; i < times; i++)
                        {
                            action();
                        }
                    }

                    void Hammer() => Console.WriteLine("Clang!");
                    void Hiss() => Console.WriteLine("Hiss!");
                    """,
            },
            new Exercise
            {
                Id = "3.5.6.e4",
                Tier = ExerciseTier.Core,
                Title = "One total, many measures",
                Prompt = """
                    TotalHealth and TotalGold are the same method apart from one line. Replace both with one method, `Total`, that takes the heroes and a `Func<Hero, int>` saying what to add up. Add two small methods, `HealthOf` and `GoldOf`, to pass to it. It should still print:

                    ```text
                    Health: 155
                    Gold: 49
                    ```
                    """,
                StarterCode = """
                    List<Hero> party = [new Hero("Ayla", 40, 12), new Hero("Bram", 65, 30), new Hero("Cole", 50, 7)];

                    Console.WriteLine($"Health: {TotalHealth(party)}");
                    Console.WriteLine($"Gold: {TotalGold(party)}");

                    int TotalHealth(List<Hero> heroes)
                    {
                        int total = 0;
                        foreach (Hero hero in heroes)
                        {
                            total += hero.Health;
                        }

                        return total;
                    }

                    int TotalGold(List<Hero> heroes)
                    {
                        int total = 0;
                        foreach (Hero hero in heroes)
                        {
                            total += hero.Gold;
                        }

                        return total;
                    }

                    record Hero(string Name, int Health, int Gold);
                    """,
                ExpectedOutput = "Health: 155\nGold: 49",
                MustContain = ["Func<Hero, int>", "Total(party, HealthOf)", "Total(party, GoldOf)"],
                MustNotContain = ["TotalHealth", "TotalGold"],
                Hint = "In Total, the one line that differed becomes total += measure(hero);. int HealthOf(Hero hero) => hero.Health; is all a measure needs.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 40, 12), new Hero("Bram", 65, 30), new Hero("Cole", 50, 7)];

                    Console.WriteLine($"Health: {Total(party, HealthOf)}");
                    Console.WriteLine($"Gold: {Total(party, GoldOf)}");

                    int Total(List<Hero> heroes, Func<Hero, int> measure)
                    {
                        int total = 0;
                        foreach (Hero hero in heroes)
                        {
                            total += measure(hero);
                        }

                        return total;
                    }

                    int HealthOf(Hero hero) => hero.Health;
                    int GoldOf(Hero hero) => hero.Gold;

                    record Hero(string Name, int Health, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.5.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: keep what passes",
                Prompt = """
                    Without looking back, write a method `Keep` that takes a `List<string>` and a `Predicate<string>`, and gives back a new list of just the items the predicate says true to. Don't use FindAll: write the loop yourself. Use it on this bag with `IsBlade` (ends with `sword`) and `IsShortName` (5 letters or fewer):

                    ```
                    List<string> bag = ["short sword", "bread", "long sword", "rope", "war axe"];
                    ```

                    ```text
                    Blades: short sword, long sword
                    Short names: bread, rope
                    ```
                    """,
                ExpectedOutput = "Blades: short sword, long sword\nShort names: bread, rope",
                MustContain = ["Predicate<string>", "Keep(bag, IsBlade)", "Keep(bag, IsShortName)"],
                MustNotContain = ["FindAll", "short sword, long", "bread, rope"],
                Hint = "Start with an empty List<string> and add each item for which test(item) is true. IsBlade can use item.EndsWith(\"sword\").",
                Solution = """
                    List<string> bag = ["short sword", "bread", "long sword", "rope", "war axe"];

                    Console.WriteLine($"Blades: {string.Join(", ", Keep(bag, IsBlade))}");
                    Console.WriteLine($"Short names: {string.Join(", ", Keep(bag, IsShortName))}");

                    List<string> Keep(List<string> items, Predicate<string> test)
                    {
                        List<string> kept = [];
                        foreach (string item in items)
                        {
                            if (test(item))
                            {
                                kept.Add(item);
                            }
                        }

                        return kept;
                    }

                    bool IsBlade(string item) => item.EndsWith("sword");
                    bool IsShortName(string item) => item.Length <= 5;
                    """,
            },
            new Exercise
            {
                Id = "3.5.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The best of anything",
                Prompt = """
                    Write a generic method `T Best<T>(List<T> items, Func<T, int> score)` that gives back the item with the highest score; when two are level, keep the first. Use it to find the highest-level hero and the longest spell name, with two small methods, `LevelOf` and `LengthOf`:

                    ```
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 9), new Hero("Cole", 5)];
                    List<string> spells = ["fire", "thunder", "ice"];
                    ```

                    ```text
                    Highest level: Bram
                    Longest spell: thunder
                    ```
                    """,
                ExpectedOutput = "Highest level: Bram\nLongest spell: thunder",
                MustContain = ["Best<T>(List<T> items, Func<T, int> score)", "Best(party, LevelOf)", "Best(spells, LengthOf)"],
                MustNotContain = ["Highest level: Bram", "Longest spell: thunder"],
                Hint = "Start with T best = items[0];, and replace it whenever score(item) > score(best). C# works out T from the list you pass in.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 7), new Hero("Bram", 9), new Hero("Cole", 5)];
                    List<string> spells = ["fire", "thunder", "ice"];

                    Console.WriteLine($"Highest level: {Best(party, LevelOf).Name}");
                    Console.WriteLine($"Longest spell: {Best(spells, LengthOf)}");

                    T Best<T>(List<T> items, Func<T, int> score)
                    {
                        T best = items[0];
                        foreach (T item in items)
                        {
                            if (score(item) > score(best))
                            {
                                best = item;
                            }
                        }

                        return best;
                    }

                    int LevelOf(Hero hero) => hero.Level;
                    int LengthOf(string word) => word.Length;

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.5.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Treat those who need it",
                Prompt = """
                    Write a method `TreatIf` that takes the party, a `Predicate<Hero>` saying who needs treating, and an `Action<Hero>` saying what to do to them. Hero is a class whose Health can change, and `party` is a `List<Hero>` of Ayla (12), Bram (40) and Cole (8). Call TreatIf twice: first with `IsWounded` (health below 20) and `Bandage`, which adds 10 health and prints the new health; then with `IsStrong` (health 30 or more) and `Train`, which prints that the hero trains:

                    ```text
                    Bandaging Ayla: 22
                    Bandaging Cole: 18
                    Bram trains.
                    ```
                    """,
                ExpectedOutput = "Bandaging Ayla: 22\nBandaging Cole: 18\nBram trains.",
                MustContain = ["Predicate<Hero>", "Action<Hero>", "TreatIf(party, IsWounded, Bandage)", "TreatIf(party, IsStrong, Train)"],
                MustNotContain = ["Bandaging Ayla", "Bram trains."],
                Hint = "TreatIf has two delegate parameters. For each hero, if needs(hero) is true, call treat(hero). Bandage changes hero.Health, so the second call sees the new values.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 12), new Hero("Bram", 40), new Hero("Cole", 8)];

                    TreatIf(party, IsWounded, Bandage);
                    TreatIf(party, IsStrong, Train);

                    void TreatIf(List<Hero> heroes, Predicate<Hero> needs, Action<Hero> treat)
                    {
                        foreach (Hero hero in heroes)
                        {
                            if (needs(hero))
                            {
                                treat(hero);
                            }
                        }
                    }

                    bool IsWounded(Hero hero) => hero.Health < 20;
                    bool IsStrong(Hero hero) => hero.Health >= 30;

                    void Bandage(Hero hero)
                    {
                        hero.Health += 10;
                        Console.WriteLine($"Bandaging {hero.Name}: {hero.Health}");
                    }

                    void Train(Hero hero) => Console.WriteLine($"{hero.Name} trains.");

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; set; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Which tactic wins fastest?",
                Prompt = """
                    Write a method `RoundsToWin` that takes a foe's health and a `Func<int, int>` tactic, which is given the round number, starting at 1, and gives back that round's damage. It fights until the foe's health is 0 or less, and gives back how many rounds that took. Write three tactics: `Steady` (always 6), `BuildUp` (the round × 3) and `Burst` (15 in round 1, then 2). Keep them in an array of Funcs, with their names in an array of strings, and against a foe with 30 health print each one's rounds, then the quickest:

                    ```text
                    Steady: 5 rounds
                    Build up: 4 rounds
                    Burst: 9 rounds
                    Quickest: Build up
                    ```
                    """,
                ExpectedOutput = "Steady: 5 rounds\nBuild up: 4 rounds\nBurst: 9 rounds\nQuickest: Build up",
                MustContain = ["Func<int, int> tactic", "Func<int, int>[]", "RoundsToWin(30, "],
                MustNotContain = ["5 rounds", "4 rounds", "Quickest: Build"],
                Hint = "In RoundsToWin, add 1 to the round and take tactic(round) from the health, while the health is above 0. For the quickest, keep the fewest rounds so far, starting at int.MaxValue, and the index of the tactic that took them.",
                Solution = """
                    string[] names = ["Steady", "Build up", "Burst"];
                    Func<int, int>[] tactics = [Steady, BuildUp, Burst];

                    int quickest = 0;
                    int fewest = int.MaxValue;
                    for (int i = 0; i < tactics.Length; i++)
                    {
                        int rounds = RoundsToWin(30, tactics[i]);
                        Console.WriteLine($"{names[i]}: {rounds} rounds");
                        if (rounds < fewest)
                        {
                            fewest = rounds;
                            quickest = i;
                        }
                    }

                    Console.WriteLine($"Quickest: {names[quickest]}");

                    int RoundsToWin(int foeHealth, Func<int, int> tactic)
                    {
                        int round = 0;
                        while (foeHealth > 0)
                        {
                            round++;
                            foeHealth -= tactic(round);
                        }

                        return round;
                    }

                    int Steady(int round) => 6;
                    int BuildUp(int round) => round * 3;
                    int Burst(int round) => round == 1 ? 15 : 2;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.5.6.d1",
                Prompt = """
                    This program should print `High rolls: 2`, but it doesn't compile: error **CS1503**, Argument 2: cannot convert from 'bool' to 'System.Predicate<int>'. Fix the call.
                    """,
                BrokenCode = """
                    List<int> rolls = [3, 8, 6, 12, 7];
                    Console.WriteLine($"High rolls: {Count(rolls, IsHigh(8))}");

                    int Count(List<int> numbers, Predicate<int> test)
                    {
                        int count = 0;
                        foreach (int number in numbers)
                        {
                            if (test(number))
                            {
                                count++;
                            }
                        }

                        return count;
                    }

                    bool IsHigh(int roll) => roll >= 8;
                    """,
                ExpectedOutput = "High rolls: 2",
                Hint = "IsHigh(8) calls IsHigh and hands Count its answer, a bool. Count wants the method itself, to call on each roll.",
                Solution = """
                    List<int> rolls = [3, 8, 6, 12, 7];
                    Console.WriteLine($"High rolls: {Count(rolls, IsHigh)}");

                    int Count(List<int> numbers, Predicate<int> test)
                    {
                        int count = 0;
                        foreach (int number in numbers)
                        {
                            if (test(number))
                            {
                                count++;
                            }
                        }

                        return count;
                    }

                    bool IsHigh(int roll) => roll >= 8;
                    """,
            },
            new DebugDrill
            {
                Id = "3.5.6.d2",
                Prompt = """
                    This program should print `Health: 155` and then `Gold: 49`, but it prints `Health: 120` and `Gold: 36`. Total is handed the right measures, but it doesn't use them properly. Find the mistake.
                    """,
                BrokenCode = """
                    List<Hero> party = [new Hero("Ayla", 40, 12), new Hero("Bram", 65, 30), new Hero("Cole", 50, 7)];

                    Console.WriteLine($"Health: {Total(party, HealthOf)}");
                    Console.WriteLine($"Gold: {Total(party, GoldOf)}");

                    int Total(List<Hero> heroes, Func<Hero, int> measure)
                    {
                        int total = 0;
                        foreach (Hero hero in heroes)
                        {
                            total += measure(heroes[0]);
                        }

                        return total;
                    }

                    int HealthOf(Hero hero) => hero.Health;
                    int GoldOf(Hero hero) => hero.Gold;

                    record Hero(string Name, int Health, int Gold);
                    """,
                ExpectedOutput = "Health: 155\nGold: 49",
                Hint = "120 is three times Ayla's health, and 36 three times her gold. Which hero is measure being handed each time round the loop?",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 40, 12), new Hero("Bram", 65, 30), new Hero("Cole", 50, 7)];

                    Console.WriteLine($"Health: {Total(party, HealthOf)}");
                    Console.WriteLine($"Gold: {Total(party, GoldOf)}");

                    int Total(List<Hero> heroes, Func<Hero, int> measure)
                    {
                        int total = 0;
                        foreach (Hero hero in heroes)
                        {
                            total += measure(hero);
                        }

                        return total;
                    }

                    int HealthOf(Hero hero) => hero.Health;
                    int GoldOf(Hero hero) => hero.Gold;

                    record Hero(string Name, int Health, int Gold);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a parameter of type Predicate<int> ask the caller for?",
                null,
                ["A method that takes an int and gives back a bool", "A bool", "A list of ints", "An int that's checked to be true"],
                0,
                "A delegate parameter is filled with a method, usually passed as a method group. The method then calls it."),
            new QuizQuestion(
                "Why write one Count with a delegate parameter, rather than CountHigh and CountEven?",
                null,
                ["The walk through the list is written once, and each new test is just a small new method", "Because a method can't have two loops", "Because delegates make the count faster", "Because CountHigh and CountEven would need to be generic"],
                0,
                "Keep what's the same in the method, and take what differs as a delegate. New behaviour is added without changing Count."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(Twice(Halve, 20));\n\nint Twice(Func<int, int> change, int value) => change(change(value));\nint Halve(int value) => value / 2;",
                ["5", "10", "40", "20"],
                0,
                "Twice calls Halve on 20, giving 10, then on 10, giving 5."),
            new QuizQuestion(
                "In Count(rolls, IsHigh), with int Count<T>(IEnumerable<T> items, Predicate<T> test), how does C# know what T is?",
                null,
                ["From rolls: a List<int> is a sequence of ints, so T is int", "From IsHigh's name", "It doesn't: you must always write Count<int>", "T is always object"],
                0,
                "C# works out T from the argument it can read a type from, then turns the method group into a Predicate<int>."),
            new QuizQuestion(
                "When is an interface a better choice than a delegate parameter?",
                null,
                ["When the behaviour needs several methods, or data and methods together", "Never: delegates can do everything", "When the behaviour is a single method", "When the method gives back a bool"],
                0,
                "A delegate is one method. An interface can promise several, implemented by a class with its own fields."),
        ],
        RecapCards =
        [
            new RecapCard("3.5.6.c1", "How do you write a method that takes a method?", "Give it a parameter of a delegate type, such as Predicate<int> test, and call it inside: test(number)."),
            new RecapCard("3.5.6.c2", "Which part of a method should become a delegate parameter?", "The part that changes from call to call, such as the test or the measure. What's always the same stays in the method."),
            new RecapCard("3.5.6.c3", "What's wrong with Count(rolls, IsHigh(8))?", "IsHigh(8) calls IsHigh and passes its bool answer. Pass the method itself: Count(rolls, IsHigh)."),
            new RecapCard("3.5.6.c4", "How can one method with a delegate parameter work for any type of item?", "Make it generic: int Count<T>(IEnumerable<T> items, Predicate<T> test). C# works out T from the items."),
        ],
    };

    private static LessonContent MulticastDelegates() => new()
    {
        LessonId = "3.5.7",
        Concept = """
            So far each delegate has held one method. A delegate can hold several. `+=` adds a method to it, and calling the delegate then calls every method it holds, one after another, in the order they were added. A **multicast delegate** is a delegate that holds several methods and calls them all, in the order they were added.

            **Why you'd want it.** When the hero reaches a new level, several things should happen: the log records it, health refills, the town cheers. Each of those belongs to a different part of the game. With a multicast delegate, each part adds its own method, and the levelling code makes one call, without knowing who's listening.

            Think of a message sent to a whole group. You send it once, and everyone on the list gets it, in the order they joined.

            **One call, three methods:**

            ```
            Action<string> onLevelUp = WriteLog;
            onLevelUp += RefillHealth;
            onLevelUp += Cheer;

            onLevelUp("Ayla");

            void WriteLog(string name) => Console.WriteLine($"Log: {name} reached a new level.");
            void RefillHealth(string name) => Console.WriteLine($"{name}'s health is full again.");
            void Cheer(string name) => Console.WriteLine($"The town cheers for {name}!");
            ```

            ```text
            Log: Ayla reached a new level.
            Ayla's health is full again.
            The town cheers for Ayla!
            ```

            **Piece by piece:**

            - The first line makes an Action<string> holding WriteLog, as before.
            - `onLevelUp += RefillHealth;` adds RefillHealth after it, and the next line adds Cheer after that.
            - `onLevelUp("Ayla")` is one call, and it calls all three methods, in order, each with `"Ayla"`.

            The methods a delegate holds, in the order it calls them, are its **invocation list**. To invoke is to call, so it's the list of methods to call.

            **Taking one off.** `-=` removes a method. If the method is in the list more than once, the last one goes; if it isn't there at all, nothing happens. Remove every method, and the delegate becomes null, so a delegate you take methods off should be nullable, and called with ?.Invoke (lesson 3.5.2):

            ```
            Action<string>? onLevelUp = WriteLog;
            onLevelUp += Cheer;
            onLevelUp -= Cheer;
            onLevelUp -= WriteLog;

            onLevelUp?.Invoke("Bram");
            Console.WriteLine(onLevelUp is null ? "Nobody is listening." : "Someone is listening.");
            ```

            prints `Nobody is listening.`, and calls nothing.

            **Starting empty.** `+=` works on a null delegate too: it gives back a delegate holding just the one method. So a list of listeners can start empty, as `Action<string>? onLevelUp = null;`, and fill up later.

            **What about the answers?** A multicast Func calls every method, but you only get the last method's answer; the others are thrown away. Multicast is for methods that do something, which is why it's almost always used with Actions.

            **The rules:**

            1. `d += Method` adds a method at the end of the invocation list. `d -= Method` removes the last place it appears.
            2. Calling d calls every method in the list, in order, with the same arguments.
            3. A multicast Func gives back only the last method's answer.
            4. `d = Method` replaces the whole list with just that method.
            5. += works on a null delegate. Removing the last method leaves null, so use ? and ?.Invoke.

            **Common mistakes:**

            - Writing `=` where you meant `+=`. `onLevelUp = Cheer;` throws away every method added before, with no error.
            - Calling the delegate directly after taking methods off. If nothing's left, it's null, and the program stops with a NullReferenceException.
            - Adding the same method twice by accident. It's then called twice.
            - Expecting every answer from a Func. Only the last method's comes back.
            - Expecting the later methods to run when one of them stops the program with an exception. They don't: the calls happen one at a time, and the program stops there.
            """,
        UnderTheHood = """
            **A new delegate every time.** Delegates never change (lesson 3.5.2). `onLevelUp += Cheer;` uses .NET's Delegate.Combine to make a new delegate whose list is the old list with Cheer on the end, and stores that in the variable. `-=` uses Delegate.Remove to make one without it. Any other variable that still holds the old delegate keeps the old list.

            **That's the "multi".** Every delegate type is based on MulticastDelegate, as lesson 3.5.1 said, because any delegate can hold a list. A delegate holding one method just has a list of one.

            **Seeing the list.** `GetInvocationList()` gives back the list as an array of Delegate, .NET's base class for every delegate. Its Length is how many methods the delegate holds, counting repeats:

            ```
            Action<string> onLevelUp = WriteLog;
            onLevelUp += Cheer;
            Console.WriteLine(onLevelUp.GetInvocationList().Length);
            ```

            prints 2. Each item is a Delegate, and a cast (lesson 2.9.5) turns it back into an Action<string> you can call: `((Action<string>)method)("Ayla")`.

            **How -= finds its method.** Two delegates are equal when they hold the same method on the same object. -= looks from the end of the list for one equal to the delegate it's given. So `-= ayla.Wake` removes Ayla's Wake, and leaves Bram's alone.

            **Coming up.** Unit 3.7's events are built on multicast delegates, with rules about who may add, remove and call.
            """,
        Words =
        [
            new GlossaryWord("invocation list", "The methods a delegate holds, in the order it calls them. GetInvocationList gives them back as an array."),
        ],
        Examples =
        [
            new WorkedExample(
                "Level up: one call, three methods",
                """
                Action<string> onLevelUp = WriteLog;
                onLevelUp += RefillHealth;
                onLevelUp += Cheer;

                onLevelUp("Ayla");
                onLevelUp("Bram");

                void WriteLog(string name) => Console.WriteLine($"Log: {name} reached a new level.");
                void RefillHealth(string name) => Console.WriteLine($"{name}'s health is full again.");
                void Cheer(string name) => Console.WriteLine($"The town cheers for {name}!");
                """,
                """
                This prints:

                ```text
                Log: Ayla reached a new level.
                Ayla's health is full again.
                The town cheers for Ayla!
                Log: Bram reached a new level.
                Bram's health is full again.
                The town cheers for Bram!
                ```

                Each call runs all three methods, in the order they were added. The code that calls `onLevelUp` doesn't know there are three; adding a fourth would change nothing here.

                **Try this:** move `onLevelUp += Cheer;` up, so it's added before RefillHealth. The town now cheers before the health is refilled.
                """),
            new WorkedExample(
                "Coming and going",
                """
                Action<string>? onHit = null;
                Console.WriteLine($"Listening: {Count(onHit)}");

                onHit += Flash;
                onHit += Shake;
                Console.WriteLine($"Listening: {Count(onHit)}");
                onHit?.Invoke("Wolf");

                onHit -= Flash;
                Console.WriteLine($"Listening: {Count(onHit)}");
                onHit?.Invoke("Bear");

                onHit -= Shake;
                Console.WriteLine($"Listening: {Count(onHit)}");
                onHit?.Invoke("Rat");

                int Count(Action<string>? listeners) => listeners?.GetInvocationList().Length ?? 0;

                void Flash(string foe) => Console.WriteLine($"The {foe} flashes red.");
                void Shake(string foe) => Console.WriteLine($"The screen shakes as the {foe} is hit.");
                """,
                """
                This prints:

                ```text
                Listening: 0
                Listening: 2
                The Wolf flashes red.
                The screen shakes as the Wolf is hit.
                Listening: 1
                The screen shakes as the Bear is hit.
                Listening: 0
                ```

                onHit starts null, with nobody listening, and `+=` fills it. Count uses the invocation list to say how many methods it holds, and treats null as 0. Once both methods are taken off, onHit is null again, and `?.Invoke("Rat")` calls nothing.

                **Try this:** add Flash twice before the Wolf is hit. It flashes twice, and Count says 3.
                """),
            new WorkedExample(
                "Only the last answer",
                """
                Func<int> bonus = SwordBonus;
                bonus += RingBonus;
                bonus += BlessingBonus;

                Console.WriteLine($"Calling it: {bonus()}");

                int total = 0;
                foreach (Delegate method in bonus.GetInvocationList())
                {
                    total += ((Func<int>)method)();
                }

                Console.WriteLine($"Adding each one: {total}");

                int SwordBonus() => 4;
                int RingBonus() => 3;
                int BlessingBonus() => 2;
                """,
                """
                This prints:

                ```text
                Calling it: 2
                Adding each one: 9
                ```

                Calling `bonus()` runs all three methods, but only BlessingBonus's answer, the last, comes back. To use every answer, walk the invocation list yourself: each item is a Delegate, and the cast turns it back into a Func<int> you can call.

                **Try this:** add RingBonus a second time. The total becomes 12, and `bonus()` gives back 3.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Action alarm = Bell;
                alarm += Horn;
                alarm += Bell;
                alarm();

                void Bell() => Console.WriteLine("Bell");
                void Horn() => Console.WriteLine("Horn");
                """,
                "What does this print?",
                ["Bell, Horn and Bell, on three lines", "Bell and Horn, on two lines", "Horn and Bell, on two lines", "Bell, on one line"],
                0,
                "Adding a method that's already there adds it again. The delegate calls all three, in the order they were added."),
            new PredictQuestion(
                """
                Action alarm = Bell;
                alarm += Horn;
                alarm = Drum;
                alarm();

                void Bell() => Console.WriteLine("Bell");
                void Horn() => Console.WriteLine("Horn");
                void Drum() => Console.WriteLine("Drum");
                """,
                "What does this print?",
                ["Drum", "Bell, Horn and Drum, on three lines", "Bell and Horn, on two lines", "Nothing"],
                0,
                "= replaces the whole invocation list with just Drum. Only += adds."),
            new PredictQuestion(
                """
                Func<int> roll = RollTwo;
                roll += RollFive;
                Console.WriteLine(roll());

                int RollTwo() => 2;
                int RollFive() => 5;
                """,
                "What does this print?",
                ["5", "7", "2", "25"],
                0,
                "Both methods run, but a multicast Func gives back only the last method's answer."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.5.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Three things at dawn",
                Prompt = """
                    Write three methods that take nothing and give back nothing: `Rooster`, `Bell` and `Yawn`. Make an `Action` called `onDawn` that holds Rooster, add the other two with +=, and call onDawn once:

                    ```text
                    The rooster crows.
                    The temple bell rings.
                    Ayla yawns.
                    ```
                    """,
                ExpectedOutput = "The rooster crows.\nThe temple bell rings.\nAyla yawns.",
                MustContain = ["Action onDawn = Rooster;", "onDawn += Bell;", "onDawn += Yawn;", "onDawn();"],
                MustNotContain = ["Rooster();", "Bell();", "Yawn();"],
                Hint = "Each += adds a method to the end of the list. One call, onDawn();, then runs all three in that order.",
                Solution = """
                    Action onDawn = Rooster;
                    onDawn += Bell;
                    onDawn += Yawn;

                    onDawn();

                    void Rooster() => Console.WriteLine("The rooster crows.");
                    void Bell() => Console.WriteLine("The temple bell rings.");
                    void Yawn() => Console.WriteLine("Ayla yawns.");
                    """,
            },
            new Exercise
            {
                Id = "3.5.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Take one off",
                Prompt = """
                    After Ayla's level up, the healer goes home. Take RefillHealth off onLevelUp, then call onLevelUp for Bram. It should print:

                    ```text
                    Log: Ayla reached a new level.
                    Ayla's health is full again.
                    The town cheers for Ayla!
                    Log: Bram reached a new level.
                    The town cheers for Bram!
                    ```
                    """,
                StarterCode = """
                    Action<string>? onLevelUp = WriteLog;
                    onLevelUp += RefillHealth;
                    onLevelUp += Cheer;

                    onLevelUp?.Invoke("Ayla");

                    // Take RefillHealth off here, then level up Bram.

                    void WriteLog(string name) => Console.WriteLine($"Log: {name} reached a new level.");
                    void RefillHealth(string name) => Console.WriteLine($"{name}'s health is full again.");
                    void Cheer(string name) => Console.WriteLine($"The town cheers for {name}!");
                    """,
                ExpectedOutput = "Log: Ayla reached a new level.\nAyla's health is full again.\nThe town cheers for Ayla!\nLog: Bram reached a new level.\nThe town cheers for Bram!",
                MustContain = ["onLevelUp -= RefillHealth;", "onLevelUp?.Invoke(\"Bram\")"],
                MustNotContain = ["Bram reached", "RefillHealth(\"", "Cheer(\""],
                Hint = "-= takes a method off the invocation list. onLevelUp is nullable, so call it with ?.Invoke.",
                Solution = """
                    Action<string>? onLevelUp = WriteLog;
                    onLevelUp += RefillHealth;
                    onLevelUp += Cheer;

                    onLevelUp?.Invoke("Ayla");

                    onLevelUp -= RefillHealth;
                    onLevelUp?.Invoke("Bram");

                    void WriteLog(string name) => Console.WriteLine($"Log: {name} reached a new level.");
                    void RefillHealth(string name) => Console.WriteLine($"{name}'s health is full again.");
                    void Cheer(string name) => Console.WriteLine($"The town cheers for {name}!");
                    """,
            },
            new Exercise
            {
                Id = "3.5.7.e3",
                Tier = ExerciseTier.Core,
                Title = "From nothing and back",
                Prompt = """
                    Write a program with `Action<string>? onHit = null;` and two methods that take a foe's name: `Flash` and `Shake`. Add both, hit a Wolf with ?.Invoke, then take both off and hit a Bear the same way, which calls nothing. Finally, if onHit is null, print `Nothing is listening.`:

                    ```text
                    The Wolf flashes red.
                    The screen shakes.
                    Nothing is listening.
                    ```
                    """,
                ExpectedOutput = "The Wolf flashes red.\nThe screen shakes.\nNothing is listening.",
                MustContain = ["Action<string>? onHit = null;", "onHit -= Flash;", "onHit -= Shake;", "onHit?.Invoke(\"Bear\")", "is null"],
                MustNotContain = ["The Wolf flashes", "Flash(\"Wolf\")"],
                Hint = "+= works on a null delegate. After both -=, the list is empty, so onHit is null again: ?.Invoke(\"Bear\") skips the call, and onHit is null is true.",
                Solution = """
                    Action<string>? onHit = null;
                    onHit += Flash;
                    onHit += Shake;
                    onHit?.Invoke("Wolf");

                    onHit -= Flash;
                    onHit -= Shake;
                    onHit?.Invoke("Bear");

                    if (onHit is null)
                    {
                        Console.WriteLine("Nothing is listening.");
                    }

                    void Flash(string foe) => Console.WriteLine($"The {foe} flashes red.");
                    void Shake(string foe) => Console.WriteLine("The screen shakes.");
                    """,
            },
            new Exercise
            {
                Id = "3.5.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Damage tells everyone",
                Prompt = """
                    Write an `Action<int>` called `onDamage` holding three methods that take the damage: `ShowDamage`, which prints it; `Grunt`, which prints `Oof!`; and `CheckArmour`, which prints `Your armour cracks.` only when the damage is over 10. Call it with 7, then with 12:

                    ```text
                    You take 7 damage.
                    Oof!
                    You take 12 damage.
                    Oof!
                    Your armour cracks.
                    ```
                    """,
                ExpectedOutput = "You take 7 damage.\nOof!\nYou take 12 damage.\nOof!\nYour armour cracks.",
                MustContain = ["Action<int> onDamage", "+= Grunt", "+= CheckArmour", "onDamage(7)", "onDamage(12)"],
                MustNotContain = ["You take 7", "You take 12"],
                Hint = "All three methods take an int and give back nothing, so they fit Action<int>. CheckArmour gets the damage too, and checks it with an if.",
                Solution = """
                    Action<int> onDamage = ShowDamage;
                    onDamage += Grunt;
                    onDamage += CheckArmour;

                    onDamage(7);
                    onDamage(12);

                    void ShowDamage(int damage) => Console.WriteLine($"You take {damage} damage.");
                    void Grunt(int damage) => Console.WriteLine("Oof!");

                    void CheckArmour(int damage)
                    {
                        if (damage > 10)
                        {
                            Console.WriteLine("Your armour cracks.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: counting the listeners",
                Prompt = """
                    Without looking back, write a program with `Action? onOpen = Creak;`, and a method `Count` that takes an `Action?` and gives back how many methods it holds, 0 for null, using GetInvocationList. Print the count, then add Whoosh and Creak again and print it, then take Creak off once and print it. Finally, call onOpen with ?.Invoke:

                    ```text
                    Listeners: 1
                    Listeners: 3
                    Listeners: 2
                    The door creaks.
                    A cold wind blows.
                    ```
                    """,
                ExpectedOutput = "Listeners: 1\nListeners: 3\nListeners: 2\nThe door creaks.\nA cold wind blows.",
                MustContain = [".GetInvocationList().Length", "onOpen -= Creak;", "onOpen?.Invoke()"],
                MustNotContain = ["Listeners: 1", "Listeners: 3"],
                Hint = "int Count(Action? listeners) => listeners?.GetInvocationList().Length ?? 0;. -= removes the last Creak, so the list left is Creak, then Whoosh.",
                Solution = """
                    Action? onOpen = Creak;
                    Console.WriteLine($"Listeners: {Count(onOpen)}");

                    onOpen += Whoosh;
                    onOpen += Creak;
                    Console.WriteLine($"Listeners: {Count(onOpen)}");

                    onOpen -= Creak;
                    Console.WriteLine($"Listeners: {Count(onOpen)}");

                    onOpen?.Invoke();

                    int Count(Action? listeners) => listeners?.GetInvocationList().Length ?? 0;

                    void Creak() => Console.WriteLine("The door creaks.");
                    void Whoosh() => Console.WriteLine("A cold wind blows.");
                    """,
            },
            new Exercise
            {
                Id = "3.5.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Every bonus counts",
                Prompt = """
                    The hero's bonuses are held in one multicast Func, but calling it only gives the last bonus. Add up every bonus instead: walk `bonus.GetInvocationList()` with a foreach, cast each Delegate to a `Func<int>`, call it, and add its answer to a total. It should print:

                    ```text
                    Calling it: 2
                    Adding each one: 9
                    ```
                    """,
                StarterCode = """
                    Func<int> bonus = SwordBonus;
                    bonus += RingBonus;
                    bonus += BlessingBonus;

                    Console.WriteLine($"Calling it: {bonus()}");

                    // Add up every bonus here, and print the total.

                    int SwordBonus() => 4;
                    int RingBonus() => 3;
                    int BlessingBonus() => 2;
                    """,
                ExpectedOutput = "Calling it: 2\nAdding each one: 9",
                MustContain = ["GetInvocationList()", "(Func<int>)"],
                MustNotContain = ["Adding each one: 9", "SwordBonus() +", "+ RingBonus()"],
                Hint = "foreach (Delegate method in bonus.GetInvocationList()) gives you each method as a Delegate. ((Func<int>)method)() casts it, then calls it.",
                Solution = """
                    Func<int> bonus = SwordBonus;
                    bonus += RingBonus;
                    bonus += BlessingBonus;

                    Console.WriteLine($"Calling it: {bonus()}");

                    int total = 0;
                    foreach (Delegate method in bonus.GetInvocationList())
                    {
                        total += ((Func<int>)method)();
                    }

                    Console.WriteLine($"Adding each one: {total}");

                    int SwordBonus() => 4;
                    int RingBonus() => 3;
                    int BlessingBonus() => 2;
                    """,
            },
            new Exercise
            {
                Id = "3.5.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The night watch",
                Prompt = """
                    Write a class `Guard` with a primary constructor that takes a name, and a method `Wake` that prints `NAME wakes up.`. Make two guards, hale (Hale) and mira (Mira), and an `Action? alarm` that starts null. Add both guards' Wake methods, sound the alarm with ?.Invoke, then take Hale's off and sound it again:

                    ```text
                    Hale wakes up.
                    Mira wakes up.
                    Mira wakes up.
                    ```
                    """,
                ExpectedOutput = "Hale wakes up.\nMira wakes up.\nMira wakes up.",
                MustContain = ["alarm += hale.Wake;", "alarm += mira.Wake;", "alarm -= hale.Wake;", "alarm?.Invoke()"],
                MustNotContain = ["Hale wakes up.", "Mira wakes up."],
                Hint = "hale.Wake and mira.Wake are the same method on two objects, so they're two different delegates. -= hale.Wake removes only Hale's.",
                Solution = """
                    Guard hale = new("Hale");
                    Guard mira = new("Mira");

                    Action? alarm = null;
                    alarm += hale.Wake;
                    alarm += mira.Wake;
                    alarm?.Invoke();

                    alarm -= hale.Wake;
                    alarm?.Invoke();

                    class Guard(string name)
                    {
                        public void Wake() => Console.WriteLine($"{name} wakes up.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Effects that come and go",
                Prompt = """
                    Write a class `Hero` whose Health and Might can change, and three effects that take a Hero: `Regenerate` (+3 health), `Rage` (+2 might) and `Poison` (−4 health). The hero starts with 20 health and 5 might. Keep the effects in an `Action<Hero>? onTurn`, starting null, and run 4 turns. At the start of turn 1, add Regenerate and Poison; of turn 2, add Rage; of turn 3, take Poison off; of turn 4, take Regenerate and Rage off. Then, each turn, call onTurn on the hero with ?.Invoke and print the hero and how many effects are running, using a `Count` method like the one in this lesson's examples:

                    ```text
                    Turn 1: health 19, might 5, effects 2
                    Turn 2: health 18, might 7, effects 3
                    Turn 3: health 21, might 9, effects 2
                    Turn 4: health 21, might 9, effects 0
                    ```
                    """,
                ExpectedOutput = "Turn 1: health 19, might 5, effects 2\nTurn 2: health 18, might 7, effects 3\nTurn 3: health 21, might 9, effects 2\nTurn 4: health 21, might 9, effects 0",
                MustContain = ["Action<Hero>? onTurn", "onTurn += Rage;", "onTurn -= Poison;", "?.Invoke(", "GetInvocationList()"],
                MustNotContain = ["Turn 1: health", "health 19"],
                Hint = "Inside a for loop over the turns, an if and else if chain makes each turn's changes. After them, onTurn?.Invoke(hero) runs whatever effects are left, in the order they were added.",
                Solution = """
                    Hero ayla = new(20, 5);
                    Action<Hero>? onTurn = null;

                    for (int turn = 1; turn <= 4; turn++)
                    {
                        if (turn == 1)
                        {
                            onTurn += Regenerate;
                            onTurn += Poison;
                        }
                        else if (turn == 2)
                        {
                            onTurn += Rage;
                        }
                        else if (turn == 3)
                        {
                            onTurn -= Poison;
                        }
                        else
                        {
                            onTurn -= Regenerate;
                            onTurn -= Rage;
                        }

                        onTurn?.Invoke(ayla);
                        Console.WriteLine($"Turn {turn}: health {ayla.Health}, might {ayla.Might}, effects {Count(onTurn)}");
                    }

                    int Count(Action<Hero>? effects) => effects?.GetInvocationList().Length ?? 0;

                    void Regenerate(Hero hero) => hero.Health += 3;
                    void Rage(Hero hero) => hero.Might += 2;
                    void Poison(Hero hero) => hero.Health -= 4;

                    class Hero(int health, int might)
                    {
                        public int Health { get; set; } = health;
                        public int Might { get; set; } = might;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.5.7.d1",
                Prompt = """
                    Levelling up should log it, refill health and make the town cheer, so this program should print three lines. It prints only `The town cheers for Ayla!`. Find the line that throws the other methods away.
                    """,
                BrokenCode = """
                    Action<string> onLevelUp = WriteLog;
                    onLevelUp += RefillHealth;
                    onLevelUp = Cheer;

                    onLevelUp("Ayla");

                    void WriteLog(string name) => Console.WriteLine($"Log: {name} reached a new level.");
                    void RefillHealth(string name) => Console.WriteLine($"{name}'s health is full again.");
                    void Cheer(string name) => Console.WriteLine($"The town cheers for {name}!");
                    """,
                ExpectedOutput = "Log: Ayla reached a new level.\nAyla's health is full again.\nThe town cheers for Ayla!",
                Hint = "= gives a delegate variable a new delegate, throwing away the old invocation list. += adds to it.",
                Solution = """
                    Action<string> onLevelUp = WriteLog;
                    onLevelUp += RefillHealth;
                    onLevelUp += Cheer;

                    onLevelUp("Ayla");

                    void WriteLog(string name) => Console.WriteLine($"Log: {name} reached a new level.");
                    void RefillHealth(string name) => Console.WriteLine($"{name}'s health is full again.");
                    void Cheer(string name) => Console.WriteLine($"The town cheers for {name}!");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a multicast delegate?",
                null,
                ["A delegate that holds several methods and calls them all, in the order they were added", "A delegate that can hold methods of any shape", "A delegate that calls one method several times", "A delegate that runs its methods all at the same moment"],
                0,
                "+= adds methods to a delegate's invocation list, and one call runs them all, one after another."),
            new QuizQuestion(
                "What does onLevelUp -= Cheer; do when Cheer was added twice?",
                null,
                ["Removes the last Cheer, and leaves the first", "Removes both", "Removes the first, and leaves the last", "Nothing: it's an error to add a method twice"],
                0,
                "-= removes the last place the method appears. Removing a method that isn't there does nothing."),
            new QuizQuestion(
                "A Func<int> holds two methods. One gives back 2 and the other, added after it, gives back 5. What does calling it give back?",
                null,
                ["5", "7", "2", "An array of both answers"],
                0,
                "Both methods run, but only the last answer comes back. Walk the invocation list to use every answer."),
            new QuizQuestion(
                "Why declare a delegate as Action? when you'll take methods off it?",
                null,
                ["Removing the last method leaves null, and ?.Invoke must then skip the call", "Because -= only works on nullable delegates", "Because ? makes the methods run in order", "Because += needs a nullable delegate"],
                0,
                "An empty invocation list is null. A nullable delegate, called with ?.Invoke, copes with that."),
            new QuizQuestion(
                "What's wrong with this?",
                "Action alarm = Bell;\nalarm += Horn;\nalarm = Drum;",
                ["= replaces Bell and Horn with Drum: it should be +=", "Nothing: alarm now holds Bell, Horn and Drum", "Drum must be added before Horn", "An Action can only hold two methods"],
                0,
                "= sets the variable to a new delegate holding just Drum. Only += adds."),
        ],
        RecapCards =
        [
            new RecapCard("3.5.7.c1", "What is a multicast delegate?", "A delegate that holds several methods and calls them all, in the order they were added. += adds one, -= removes one."),
            new RecapCard("3.5.7.c2", "What is a delegate's invocation list?", "The methods it holds, in the order it calls them. GetInvocationList() gives them back as an array."),
            new RecapCard("3.5.7.c3", "What does a multicast Func give back?", "Only the last method's answer. The others run, but their answers are thrown away."),
            new RecapCard("3.5.7.c4", "What happens when you remove a delegate's last method?", "It becomes null. Declare it nullable and call it with ?.Invoke."),
        ],
    };

    private static LessonContent Callbacks() => new()
    {
        LessonId = "3.5.8",
        Concept = """
            In lesson 3.5.6, the delegate you handed a method was part of its work: the test it counted with, or the measure it added up. Sometimes you hand over a method for a different reason: so that you're told when the work is done, or when something happens along the way. A **callback** is a method you hand to other code for it to call later, when something is done or has happened. The code doing the work "calls you back".

            **Why you'd want it.** The blacksmith's forging code knows when a sword is finished. What should happen then depends on who asked: the shop puts it on the shelf, the quest marks a step done, the log writes a line. The forging code shouldn't have to know about any of them. It just calls the method it was handed.

            Think of leaving your name with the blacksmith: "send word when the sword's ready". You get on with your day, and she sends word when it's done. She doesn't need to know what you'll do with the sword.

            **A callback when the work is done:**

            ```
            Forge("Iron sword", 3, Announce);

            void Forge(string item, int blows, Action<string> onDone)
            {
                for (int blow = 1; blow <= blows; blow++)
                {
                    Console.WriteLine($"Clang {blow}");
                }

                onDone(item);
            }

            void Announce(string item) => Console.WriteLine($"The {item} is ready!");
            ```

            ```text
            Clang 1
            Clang 2
            Clang 3
            The Iron sword is ready!
            ```

            **Piece by piece:**

            - `Action<string> onDone` is the callback: a delegate parameter, like those of lesson 3.5.6.
            - Forge does all its work first, then calls `onDone(item)` to say it's finished, and which item it made.
            - The caller decides what "finished" means to it. Here it hands over Announce, which prints a line. Another caller could hand over a method that adds the sword to a shop's shelf, and Forge wouldn't change.
            - Callbacks are usually named for when they're called: onDone, onComplete, onArrive, onDeath.

            **Called later, from somewhere else.** A callback doesn't have to be called by the method it was handed to. An object can keep one in a field and call it much later, from another method, when the moment comes:

            ```
            Quest wolves = new("Wolves at the mill", 2, Reward);
            wolves.Progress();
            wolves.Progress();

            void Reward(string quest) => Console.WriteLine($"Quest complete: {quest}!");

            class Quest(string name, int goal, Action<string> onComplete)
            {
                private int done;

                public void Progress()
                {
                    done++;
                    Console.WriteLine($"{name}: {done}/{goal}");
                    if (done == goal)
                    {
                        onComplete(name);
                    }
                }
            }
            ```

            ```text
            Wolves at the mill: 1/2
            Wolves at the mill: 2/2
            Quest complete: Wolves at the mill!
            ```

            The quest keeps its callback from the moment it's made. Nothing happens until the second Progress, and only then is Reward called.

            **Optional callbacks.** When a caller might not want to be told, make the parameter nullable with a default of null (lesson 1.7.10), and call it with ?.Invoke: `Action<int>? onWake = null`, then `onWake?.Invoke(hours);`.

            **In Unity.** Callbacks are everywhere in game engines. When you build Emberfall's screens in Unity, you'll hand each button the method to call back when it's clicked (unit 5.8).

            **The rules:**

            1. A callback is a delegate, often an Action, that the code doing the work calls when something is done or happens.
            2. The code doing the work decides when to call it. The caller decides what it does.
            3. To call a callback later, from another method, keep it in a field.
            4. An optional callback is nullable, defaults to null, and is called with ?.Invoke.
            5. Name callbacks for when they're called: onDone, onComplete, onDeath.

            **Common mistakes:**

            - Calling the callback in the wrong place, such as inside the loop instead of after it, so it's called too early or too often.
            - Calling an optional callback directly when it might be null: warning **CS8602**, and a NullReferenceException.
            - Passing `Announce()` instead of `Announce`. That calls Announce straight away, instead of handing it over to be called later, and it doesn't compile.
            - Forgetting to call the callback at all. Nothing tells you: the caller just never hears back.
            """,
        UnderTheHood = """
            **Who calls whom.** Normally your code calls a method and waits for its answer. With a callback, the method you call ends up calling your code, at a moment it chooses. People sometimes call this "don't call us, we'll call you". It lets the code doing the work stay ignorant of everything that reacts to it, which keeps it small and reusable.

            **Callbacks with answers.** A callback can be a Func, too, when the worker needs the caller to decide something along the way: a shop could hand its haggling code a `Func<int, bool>` that's asked whether each offer is acceptable. That's the same thing as lesson 3.5.6's delegate parameters; what makes something a callback is mostly why it's there.

            **Many listeners.** A callback kept in a field can be a multicast delegate (lesson 3.5.7), so that several parts of the game hear about the same moment. That's exactly what unit 3.7's events are: callbacks that any number of listeners can add themselves to, with rules about who may call them.

            **Callbacks keep objects alive.** A stored callback made from an instance method, such as `ledger.Add`, holds a reference to its object (lesson 3.5.3). As long as the quest keeps the callback, the ledger can't be collected. Unit 3.7 returns to this.

            **Later still.** Parts of a program that wait, such as loading a save file without freezing the game, also tell you when they've finished. Unit 9.2's async and await is a tidier way to write that kind of code.
            """,
        Examples =
        [
            new WorkedExample(
                "Send word when it's ready",
                """
                Forge("Iron sword", 2, Announce);
                Forge("Horseshoe", 1, Shelve);

                void Forge(string item, int blows, Action<string> onDone)
                {
                    for (int blow = 1; blow <= blows; blow++)
                    {
                        Console.WriteLine($"Clang {blow}");
                    }

                    onDone(item);
                }

                void Announce(string item) => Console.WriteLine($"The {item} is ready!");
                void Shelve(string item) => Console.WriteLine($"The {item} goes on the shelf.");
                """,
                """
                This prints:

                ```text
                Clang 1
                Clang 2
                The Iron sword is ready!
                Clang 1
                The Horseshoe goes on the shelf.
                ```

                Forge does the same work both times, and calls back when it's finished. What happens next is up to each caller: the first wants an announcement, the second wants the item shelved.

                **Try this:** write a third callback, `Gift`, which prints that the item is wrapped as a present, and forge a ring with it.
                """),
            new WorkedExample(
                "A quest that calls back later",
                """
                Quest wolves = new("Wolves at the mill", 3, Reward);

                wolves.Progress();
                wolves.Progress();
                wolves.Progress();
                wolves.Progress();

                void Reward(string quest) => Console.WriteLine($"Quest complete: {quest}. You earn 50 gold.");

                class Quest(string name, int goal, Action<string> onComplete)
                {
                    private int done;

                    public void Progress()
                    {
                        if (done == goal)
                        {
                            Console.WriteLine($"{name} is already complete.");
                            return;
                        }

                        done++;
                        Console.WriteLine($"{name}: {done}/{goal}");
                        if (done == goal)
                        {
                            onComplete(name);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Wolves at the mill: 1/3
                Wolves at the mill: 2/3
                Wolves at the mill: 3/3
                Quest complete: Wolves at the mill. You earn 50 gold.
                Wolves at the mill is already complete.
                ```

                The callback is handed over when the quest is made, and kept by the primary constructor's parameter for as long as the quest lives. Progress calls it once, at the moment the goal is reached. The guard at the top of Progress makes sure it's never called twice.

                **Try this:** make a second quest, "Herbs for the healer", with a goal of 1 and a different callback of your own.
                """),
            new WorkedExample(
                "News along the way, if you want it",
                """
                Travel("Ashby", 3, ReportStep);
                Travel("Millford", 2);

                void Travel(string town, int days, Action<int, int>? onDay = null)
                {
                    for (int day = 1; day <= days; day++)
                    {
                        onDay?.Invoke(day, days);
                    }

                    Console.WriteLine($"You reach {town}.");
                }

                void ReportStep(int day, int days) => Console.WriteLine($"Day {day} of {days} on the road.");
                """,
                """
                This prints:

                ```text
                Day 1 of 3 on the road.
                Day 2 of 3 on the road.
                Day 3 of 3 on the road.
                You reach Ashby.
                You reach Millford.
                ```

                onDay is a callback for news along the way, not at the end: Travel calls it once a day, with the day and the total. It's optional, so the second journey passes nothing, onDay is null, and `?.Invoke` skips it every day.

                **Try this:** write a callback that prints a line only on the last day, when day equals days, and pass it on the second journey.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Brew("tonic", Bottle);
                Console.WriteLine("Done.");

                void Brew(string potion, Action<string> onReady)
                {
                    Console.WriteLine("Stirring...");
                    onReady(potion);
                    Console.WriteLine("Cleaning the pot.");
                }

                void Bottle(string potion) => Console.WriteLine($"Bottling the {potion}.");
                """,
                "What does this print?",
                ["Stirring..., Bottling the tonic., Cleaning the pot., Done. on four lines", "Stirring..., Cleaning the pot., Bottling the tonic., Done. on four lines", "Bottling the tonic., Stirring..., Cleaning the pot., Done. on four lines", "Stirring..., Cleaning the pot., Done. on three lines"],
                0,
                "Brew calls back in the middle of its work, so Bottle runs between the stirring and the cleaning. Done. is printed after Brew has finished."),
            new PredictQuestion(
                """
                Trap trap = new(2, Spring);
                trap.Tick();
                trap.Tick();
                trap.Tick();

                void Spring() => Console.WriteLine("Snap!");

                class Trap(int turns, Action onSpring)
                {
                    private int left = turns;

                    public void Tick()
                    {
                        left--;
                        if (left == 0)
                        {
                            onSpring();
                        }
                    }
                }
                """,
                "How many times does it print Snap!?",
                ["Once", "Twice", "Three times", "Never"],
                0,
                "left goes from 2 to 1, then to 0, which calls the callback, then to -1, which doesn't equal 0."),
            new PredictQuestion(
                """
                Rest(4);

                void Rest(int hours, Action<int>? onWake = null)
                {
                    Console.WriteLine($"You rest for {hours} hours.");
                    onWake?.Invoke(hours);
                }
                """,
                "What does this print?",
                ["You rest for 4 hours.", "You rest for 4 hours. and then 4", "Nothing: onWake is null", "It stops with a NullReferenceException"],
                0,
                "No callback was passed, so onWake is null, and ?.Invoke skips it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.5.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Brewing",
                Prompt = """
                    Write a method `Brew` that takes a potion's name, a number of stirs, and an `Action<string>` called `onReady`. It prints `Stir 1`, `Stir 2` and so on, then calls onReady with the potion's name. Call it for a Healing draught with 2 stirs, handing it a method `Bottle` that prints `Bottling the NAME.`:

                    ```text
                    Stir 1
                    Stir 2
                    Bottling the Healing draught.
                    ```
                    """,
                ExpectedOutput = "Stir 1\nStir 2\nBottling the Healing draught.",
                MustContain = ["Action<string> onReady", "Brew(\"Healing draught\", 2, Bottle)", "onReady("],
                MustNotContain = ["Bottling the Healing", "Bottle(\""],
                Hint = "The for loop prints the stirs. After the loop, not inside it, onReady(potion); calls back.",
                Solution = """
                    Brew("Healing draught", 2, Bottle);

                    void Brew(string potion, int stirs, Action<string> onReady)
                    {
                        for (int stir = 1; stir <= stirs; stir++)
                        {
                            Console.WriteLine($"Stir {stir}");
                        }

                        onReady(potion);
                    }

                    void Bottle(string potion) => Console.WriteLine($"Bottling the {potion}.");
                    """,
            },
            new Exercise
            {
                Id = "3.5.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Tell me when it's sharp",
                Prompt = """
                    Hone sharpens a blade, but it tells nobody when it's finished. Give it a third parameter, `Action<string> onDone`, and call it with the blade after the last pass. Then pass a method `Admire`, which prints `The BLADE gleams.`. It should print:

                    ```text
                    Pass 1 on the axe
                    Pass 2 on the axe
                    Pass 3 on the axe
                    The axe gleams.
                    ```
                    """,
                StarterCode = """
                    Hone("axe", 3);

                    void Hone(string blade, int passes)
                    {
                        for (int pass = 1; pass <= passes; pass++)
                        {
                            Console.WriteLine($"Pass {pass} on the {blade}");
                        }
                    }
                    """,
                ExpectedOutput = "Pass 1 on the axe\nPass 2 on the axe\nPass 3 on the axe\nThe axe gleams.",
                MustContain = ["Action<string> onDone", "Hone(\"axe\", 3, Admire)", "onDone(blade)"],
                MustNotContain = ["The axe gleams", "Admire(\""],
                Hint = "Add the parameter after passes, call onDone(blade); after the loop, and pass Admire, without brackets, in the call at the top.",
                Solution = """
                    Hone("axe", 3, Admire);

                    void Hone(string blade, int passes, Action<string> onDone)
                    {
                        for (int pass = 1; pass <= passes; pass++)
                        {
                            Console.WriteLine($"Pass {pass} on the {blade}");
                        }

                        onDone(blade);
                    }

                    void Admire(string blade) => Console.WriteLine($"The {blade} gleams.");
                    """,
            },
            new Exercise
            {
                Id = "3.5.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Wake me, if you like",
                Prompt = """
                    Write a method `Rest` that takes a number of hours and an optional callback, `Action<int>? onWake = null`. It prints `You rest for N hours.`, then calls onWake with the hours using ?.Invoke. Call Rest(2) with no callback, then Rest(8) with a method `Stretch` that prints `After N hours you feel ready.`:

                    ```text
                    You rest for 2 hours.
                    You rest for 8 hours.
                    After 8 hours you feel ready.
                    ```
                    """,
                ExpectedOutput = "You rest for 2 hours.\nYou rest for 8 hours.\nAfter 8 hours you feel ready.",
                MustContain = ["Action<int>? onWake = null", "onWake?.Invoke(hours)", "Rest(2);", "Rest(8, Stretch)"],
                MustNotContain = ["After 8 hours", "You rest for 2"],
                Hint = "A default of null makes the parameter optional, so Rest(2) is allowed. ?.Invoke skips the call when it's null.",
                Solution = """
                    Rest(2);
                    Rest(8, Stretch);

                    void Rest(int hours, Action<int>? onWake = null)
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                        onWake?.Invoke(hours);
                    }

                    void Stretch(int hours) => Console.WriteLine($"After {hours} hours you feel ready.");
                    """,
            },
            new Exercise
            {
                Id = "3.5.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Digging for treasure",
                Prompt = """
                    Write a method `Dig` that takes a depth in metres and an `Action<int, int>` called `onProgress`, and calls onProgress after each metre with the metres dug so far and the depth. Pass a method `Report` that prints `Dug N of D metres`. After Dig is done, print `The chest is found.`:

                    ```text
                    Dug 1 of 3 metres
                    Dug 2 of 3 metres
                    Dug 3 of 3 metres
                    The chest is found.
                    ```
                    """,
                ExpectedOutput = "Dug 1 of 3 metres\nDug 2 of 3 metres\nDug 3 of 3 metres\nThe chest is found.",
                MustContain = ["Action<int, int> onProgress", "Dig(3, Report)"],
                MustNotContain = ["Dug 1 of", "Report(1"],
                Hint = "This callback is called once a metre, inside the loop: onProgress(metre, depth);. The last line is printed by the caller, after Dig.",
                Solution = """
                    Dig(3, Report);
                    Console.WriteLine("The chest is found.");

                    void Dig(int depth, Action<int, int> onProgress)
                    {
                        for (int metre = 1; metre <= depth; metre++)
                        {
                            onProgress(metre, depth);
                        }
                    }

                    void Report(int dug, int depth) => Console.WriteLine($"Dug {dug} of {depth} metres");
                    """,
            },
            new Exercise
            {
                Id = "3.5.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: quests that call back",
                Prompt = """
                    Without looking back, write a class `Quest` with a primary constructor that takes a name, a goal and an `Action<string>` to call when the quest is complete. Its method `Progress` adds 1, prints `NAME: DONE/GOAL`, and calls the callback with the name when the goal is reached. Make two quests with different callbacks: "Herbs for the healer" (goal 2, calling `Thank`) and "Rats in the cellar" (goal 1, calling `Pay`). Progress the herbs twice, then the rats once:

                    ```text
                    Herbs for the healer: 1/2
                    Herbs for the healer: 2/2
                    Done: Herbs for the healer. The healer smiles.
                    Rats in the cellar: 1/1
                    Done: Rats in the cellar. You earn 10 gold.
                    ```
                    """,
                ExpectedOutput = "Herbs for the healer: 1/2\nHerbs for the healer: 2/2\nDone: Herbs for the healer. The healer smiles.\nRats in the cellar: 1/1\nDone: Rats in the cellar. You earn 10 gold.",
                MustContain = ["class Quest(", "Action<string>", "Thank)", "Pay)"],
                MustNotContain = ["Herbs for the healer: 1/2", "Done: Rats", "Done: Herbs"],
                Hint = "The callback is a primary constructor parameter, so every method of Quest can call it. Thank and Pay each take the quest's name and print their own line.",
                Solution = """
                    Quest herbs = new("Herbs for the healer", 2, Thank);
                    Quest rats = new("Rats in the cellar", 1, Pay);

                    herbs.Progress();
                    herbs.Progress();
                    rats.Progress();

                    void Thank(string quest) => Console.WriteLine($"Done: {quest}. The healer smiles.");
                    void Pay(string quest) => Console.WriteLine($"Done: {quest}. You earn 10 gold.");

                    class Quest(string name, int goal, Action<string> onComplete)
                    {
                        private int done;

                        public void Progress()
                        {
                            done++;
                            Console.WriteLine($"{name}: {done}/{goal}");
                            if (done == goal)
                            {
                                onComplete(name);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Same work, different news",
                Prompt = """
                    Forge calls back when an item is made. The sword is announced, but the smith wants the next two items written in a ledger instead. Make a `List<string>` called `ledger`, forge a Shield and then a Helm, handing Forge the ledger's own Add method as the callback, and print the ledger:

                    ```text
                    Hammering the Sword...
                    The Sword is ready!
                    Hammering the Shield...
                    Hammering the Helm...
                    Ledger: Shield, Helm
                    ```
                    """,
                StarterCode = """
                    Forge("Sword", Announce);

                    void Forge(string item, Action<string> onDone)
                    {
                        Console.WriteLine($"Hammering the {item}...");
                        onDone(item);
                    }

                    void Announce(string item) => Console.WriteLine($"The {item} is ready!");
                    """,
                ExpectedOutput = "Hammering the Sword...\nThe Sword is ready!\nHammering the Shield...\nHammering the Helm...\nLedger: Shield, Helm",
                MustContain = ["Forge(\"Shield\", ledger.Add)", "Forge(\"Helm\", ledger.Add)"],
                MustNotContain = ["Ledger: Shield", "ledger.Add(\""],
                Hint = "A List<string>'s Add takes a string and gives back nothing, so ledger.Add is a method group that fits Action<string>. Forge doesn't know or care that it's filling a list.",
                Solution = """
                    List<string> ledger = [];

                    Forge("Sword", Announce);
                    Forge("Shield", ledger.Add);
                    Forge("Helm", ledger.Add);

                    Console.WriteLine($"Ledger: {string.Join(", ", ledger)}");

                    void Forge(string item, Action<string> onDone)
                    {
                        Console.WriteLine($"Hammering the {item}...");
                        onDone(item);
                    }

                    void Announce(string item) => Console.WriteLine($"The {item} is ready!");
                    """,
            },
            new Exercise
            {
                Id = "3.5.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A trap that springs",
                Prompt = """
                    Write a class `Trap` with a primary constructor that takes a number of turns and an `Action` called `onSpring`. Its method `Tick` counts one turn down, and calls onSpring when the count reaches 0. After that, ticking does nothing. Make a trap that springs after 3 turns, calling a method `Spring`, and tick it 4 times, printing `Tick N` before each:

                    ```text
                    Tick 1
                    Tick 2
                    Tick 3
                    Snap! The trap springs.
                    Tick 4
                    ```
                    """,
                ExpectedOutput = "Tick 1\nTick 2\nTick 3\nSnap! The trap springs.\nTick 4",
                MustContain = ["Action onSpring", ".Tick()"],
                MustNotContain = ["Tick 1", "Tick 4"],
                Hint = "Keep the turns left in a private field, set from the constructor's parameter. In Tick, return straight away if it's already 0; otherwise take 1 off, and if that makes 0, call onSpring().",
                Solution = """
                    Trap trap = new(3, Spring);

                    for (int tick = 1; tick <= 4; tick++)
                    {
                        Console.WriteLine($"Tick {tick}");
                        trap.Tick();
                    }

                    void Spring() => Console.WriteLine("Snap! The trap springs.");

                    class Trap(int turns, Action onSpring)
                    {
                        private int left = turns;

                        public void Tick()
                        {
                            if (left == 0)
                            {
                                return;
                            }

                            left--;
                            if (left == 0)
                            {
                                onSpring();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The caravan",
                Prompt = """
                    Write a record `Stop(string Name, int Danger)` and a method `Travel` that takes a list of stops and two callbacks: `Action<Stop> onDanger`, called for each stop with a danger of 3 or more, and `Action<string, int> onArrive`, called at the end with the last stop's name and the number of days. Travel prints `Day N: NAME` for each stop. Hand it two methods of your own, `WarnGuards` and `Arrive`, and send the caravan along this route:

                    ```
                    List<Stop> route = [new Stop("Millford", 1), new Stop("Old bridge", 4), new Stop("Pine pass", 2), new Stop("Wolf hollow", 5), new Stop("Ashby", 0)];
                    ```

                    ```text
                    Day 1: Millford
                    Day 2: Old bridge
                      Guards draw their swords at Old bridge.
                    Day 3: Pine pass
                    Day 4: Wolf hollow
                      Guards draw their swords at Wolf hollow.
                    Day 5: Ashby
                    The caravan reaches Ashby after 5 days.
                    ```
                    """,
                ExpectedOutput = "Day 1: Millford\nDay 2: Old bridge\n  Guards draw their swords at Old bridge.\nDay 3: Pine pass\nDay 4: Wolf hollow\n  Guards draw their swords at Wolf hollow.\nDay 5: Ashby\nThe caravan reaches Ashby after 5 days.",
                MustContain = ["Action<Stop> onDanger", "Action<string, int> onArrive", "Travel(route, WarnGuards, Arrive)"],
                MustNotContain = ["Day 1:", "after 5 days", "at Old bridge"],
                Hint = "Loop over the days from 1 to stops.Count; the stop for a day is stops[day - 1]. After the loop, stops[^1] is the last stop.",
                Solution = """
                    List<Stop> route = [new Stop("Millford", 1), new Stop("Old bridge", 4), new Stop("Pine pass", 2), new Stop("Wolf hollow", 5), new Stop("Ashby", 0)];

                    Travel(route, WarnGuards, Arrive);

                    void Travel(List<Stop> stops, Action<Stop> onDanger, Action<string, int> onArrive)
                    {
                        for (int day = 1; day <= stops.Count; day++)
                        {
                            Stop stop = stops[day - 1];
                            Console.WriteLine($"Day {day}: {stop.Name}");
                            if (stop.Danger >= 3)
                            {
                                onDanger(stop);
                            }
                        }

                        onArrive(stops[^1].Name, stops.Count);
                    }

                    void WarnGuards(Stop stop) => Console.WriteLine($"  Guards draw their swords at {stop.Name}.");
                    void Arrive(string town, int days) => Console.WriteLine($"The caravan reaches {town} after {days} days.");

                    record Stop(string Name, int Danger);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.5.8.d1",
                Prompt = """
                    The potion should be bottled once, when the brewing is done, so this program should print `Stir 1`, `Stir 2`, `Stir 3` and then `Bottling the Healing draught.`. Instead it bottles after every stir. Fix it.
                    """,
                BrokenCode = """
                    Brew("Healing draught", 3, Bottle);

                    void Brew(string potion, int stirs, Action<string> onReady)
                    {
                        for (int stir = 1; stir <= stirs; stir++)
                        {
                            Console.WriteLine($"Stir {stir}");
                            onReady(potion);
                        }
                    }

                    void Bottle(string potion) => Console.WriteLine($"Bottling the {potion}.");
                    """,
                ExpectedOutput = "Stir 1\nStir 2\nStir 3\nBottling the Healing draught.",
                Hint = "A callback for \"done\" belongs after the work, not in the middle of it. Where does the loop end?",
                Solution = """
                    Brew("Healing draught", 3, Bottle);

                    void Brew(string potion, int stirs, Action<string> onReady)
                    {
                        for (int stir = 1; stir <= stirs; stir++)
                        {
                            Console.WriteLine($"Stir {stir}");
                        }

                        onReady(potion);
                    }

                    void Bottle(string potion) => Console.WriteLine($"Bottling the {potion}.");
                    """,
            },
            new DebugDrill
            {
                Id = "3.5.8.d2",
                Prompt = """
                    Resting with no callback should just rest, so this program should print `You rest for 2 hours.`. Instead the compiler warns **CS8602**, and the program stops with a NullReferenceException. Fix the call to the optional callback.
                    """,
                BrokenCode = """
                    Rest(2);

                    void Rest(int hours, Action<int>? onWake = null)
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                        onWake(hours);
                    }
                    """,
                ExpectedOutput = "You rest for 2 hours.",
                Hint = "An optional callback is null when nobody passes one. ?.Invoke calls it only when it's there.",
                Solution = """
                    Rest(2);

                    void Rest(int hours, Action<int>? onWake = null)
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                        onWake?.Invoke(hours);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a callback?",
                null,
                ["A method you hand to other code for it to call later, when something is done or has happened", "A method that calls itself again", "A method that gives back a delegate", "A method that undoes the last thing it did"],
                0,
                "You hand it over, and the code doing the work calls you back at the moment it chooses."),
            new QuizQuestion(
                "Forge(string item, Action<string> onDone) calls onDone when the item is made. Who decides what happens then?",
                null,
                ["The caller, by choosing which method to hand over", "Forge, which must print the item's name", "The item itself", "Nobody: an Action can't do anything"],
                0,
                "Forge only decides when. What happens is whatever the method handed in does."),
            new QuizQuestion(
                "How can a Quest call its callback in Progress, long after the quest was made?",
                null,
                ["It keeps the callback, from its constructor, in a field or a primary constructor parameter", "It can't: a callback must be called in the method it was handed to", "It makes a new callback each time", "It looks the method up by its name"],
                0,
                "A delegate is a value, so an object can keep it and call it whenever the moment comes."),
            new QuizQuestion(
                "What's the safe way to call an optional callback, Action<int>? onWake = null?",
                null,
                ["onWake?.Invoke(hours);", "onWake(hours);", "onWake.Invoke(hours);", "Invoke(onWake, hours);"],
                0,
                "When nobody passes a callback, it's null. ?.Invoke skips the call instead of stopping the program."),
        ],
        RecapCards =
        [
            new RecapCard("3.5.8.c1", "What is a callback?", "A method you hand to other code for it to call later, when something is done or has happened, such as onDone or onComplete."),
            new RecapCard("3.5.8.c2", "Who decides what happens when a callback is called?", "The caller, by choosing the method it hands over. The code doing the work only decides when to call it."),
            new RecapCard("3.5.8.c3", "How do you make a callback optional?", "Make it nullable with a default of null, such as Action<int>? onWake = null, and call it with onWake?.Invoke(...)."),
            new RecapCard("3.5.8.c4", "How can an object call a callback later, from another method?", "Keep it from the constructor, in a field or a primary constructor parameter, and call it when the moment comes."),
        ],
    };

    private static LessonContent ProjectAbilitiesAsDelegates() => new()
    {
        LessonId = "3.5.9",
        Concept = """
            **What you'll build:** a training yard, where the hero practises abilities on a dummy. Each ability carries its effect as a delegate. The player lists the abilities, asks which they have the focus for, uses them by number, rests to win focus back, changes stance, and reads a journal of what happened. Every idea in this unit has a job: a Func in a record, method groups everywhere, a predicate that belongs to an object, a stance that can be swapped and emptied, a multicast log, and a callback for victory.

            **The yard.** The dummy has 30 health and the hero has 4 focus. There are three abilities, at a power of 4: Strike costs 0 focus and deals the power, Lunge costs 3 and deals twice the power, and Flurry costs 5 and deals three times the power. Resting gives back 2 focus. A stance changes every hit: reckless doubles it, precise adds 3, and calm means no stance at all. The dummy never goes below 0 health; when it reaches 0, it falls apart.

            **A sample run.** The prompts are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `list`, `ready`, `use 3`, `use 2`, `ready`, `reckless`, `use 1`, `rest`, `rest`, `precise`, `use 2`, `journal`, `calm`, `use 1`, `use 1`, `use 4`, `dance` and `done`, it prints:

            ```text
            Command?
            1. Strike (0 focus)
            2. Lunge (3 focus)
            3. Flurry (5 focus)
            Command?
            Ready: Strike, Lunge
            Command?
            Not enough focus for Flurry.
            Command?
            Lunge deals 8. Dummy: 22. Focus: 1.
            Command?
            Ready: Strike
            Command?
            You fight recklessly.
            Command?
            Strike deals 8. Dummy: 14. Focus: 1.
            Command?
            You catch your breath. Focus: 3.
            Command?
            You catch your breath. Focus: 5.
            Command?
            You fight precisely.
            Command?
            Lunge deals 11. Dummy: 3. Focus: 2.
            Command?
            Journal:
            1. Not enough focus for Flurry.
            2. Lunge deals 8. Dummy: 22. Focus: 1.
            3. Strike deals 8. Dummy: 14. Focus: 1.
            4. You catch your breath. Focus: 3.
            5. You catch your breath. Focus: 5.
            6. Lunge deals 11. Dummy: 3. Focus: 2.
            Command?
            You calm down.
            Command?
            Strike deals 4. Dummy: 0. Focus: 2.
            The dummy falls apart! Training complete.
            Command?
            The dummy is already in pieces.
            Command?
            No ability in slot 4.
            Command?
            Try list, ready, use N, rest, reckless, precise, calm, journal or done.
            Command?
            You leave the yard. The journal has 8 lines.
            ```

            **The pieces:**

            - `record Ability(string Name, int Cost, Func<int, int> Damage)`: an ability's Damage is a Func that turns the power into damage.
            - Strike, Lunge and Flurry: the methods that are the abilities' effects, passed to the record as method groups. Reckless and Precise: the stances.
            - `class Duel`, which keeps the dummy's health and the hero's focus. Its CanAfford method is a predicate, used with FindAll. Its Stance is a `Func<int, int>?` that can be swapped or emptied. Its Log is a multicast `Action<string>?`, which prints each line and writes it in the journal. And it's handed an Action to call back when the dummy falls.
            - Local functions: Names, ShowJournal, ShowAbilities and Victory.
            - The command loop, which reads what the player types and calls the rest.

            **The plan:**

            1. The abilities: the record, the effects and Names.
            2. The duel: focus, and a predicate for what the hero can afford.
            3. Using an ability, with a log that might be empty.
            4. Stances: a Func that can be swapped, or emptied.
            5. The journal: a log with two listeners.
            6. Victory: a callback for when the dummy falls.
            7. Resting.
            8. The player's commands.

            Steps 1 to 7 test the program with a few lines after the setup, which each step replaces. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Plan from the outside in.** Start from the sample run, and for each line ask what it needs. `Ready: Strike` needs a test of each ability against the hero's focus right now, so the test belongs to the duel, which knows the focus: an instance method, handed to FindAll as a method group. `Lunge deals 11` needs the stance to change the damage, or to leave it alone when there's no stance, which is what `?.Invoke` and `??` do together. The journal needs every log line twice over, on the screen and in a list, which is a delegate with two methods.

            **Give each delegate one job.** Each delegate in the program answers one question for the duel. Damage: how hard does this ability hit? Stance: how does the way you fight change it? Log: who wants to hear about it? onDefeated: who wants to know when it's over? The duel never needs to know the answers in advance, so adding a fourth ability, a third stance or a second listener changes nothing inside Duel.

            **Who's in charge.** The duel owns its numbers: DummyHealth and Focus have private set accessors, so only Use and Rest change them. Everything that reacts to the duel, printing, the journal and the victory line, is handed to it from outside.

            **Test the edges.** Each step's tests try more than the easy path: an empty list, which Names shows as nothing; not enough focus; a stance set to null; a hit that would take the dummy below 0; a dummy that's already in pieces; and a command or a slot number the program doesn't know.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller record with a delegate: the tool rack",
                """
                List<Tool> rack = [new Tool("Hammer", Pound), new Tool("Chisel", Carve)];

                foreach (Tool tool in rack)
                {
                    Console.WriteLine($"{tool.Name}: a block of 10 becomes {tool.Work(10)}");
                }

                int Pound(int stone) => stone - 4;
                int Carve(int stone) => stone / 2;

                record Tool(string Name, Func<int, int> Work);
                """,
                """
                This prints:

                ```text
                Hammer: a block of 10 becomes 6
                Chisel: a block of 10 becomes 5
                ```

                The same shape as step 1. Each Tool carries its effect as a `Func<int, int>`, given as a method group when the tool is made, and `tool.Work(10)` calls whichever effect that tool carries.

                **Try this:** add a third tool, a File, with an effect of your own.
                """),
            new WorkedExample(
                "A smaller command loop: the lantern",
                """
                List<string> notes = [];
                Lantern lantern = new(Empty);
                lantern.Log += Console.WriteLine;
                lantern.Log += notes.Add;

                while (true)
                {
                    Console.WriteLine("Command?");
                    string command = Console.ReadLine() ?? "done";
                    if (command == "done")
                    {
                        break;
                    }

                    if (command == "light")
                    {
                        lantern.Burn();
                    }
                    else if (command == "notes")
                    {
                        Console.WriteLine($"Notes so far: {notes.Count}");
                    }
                    else
                    {
                        Console.WriteLine("Try light, notes or done.");
                    }
                }

                void Empty() => Console.WriteLine("The lantern sputters out of oil.");

                class Lantern(Action onEmpty)
                {
                    private int oil = 2;

                    public Action<string>? Log { get; set; }

                    public void Burn()
                    {
                        if (oil == 0)
                        {
                            Log?.Invoke("Nothing happens.");
                            return;
                        }

                        oil--;
                        Log?.Invoke($"The lantern burns. Oil left: {oil}.");
                        if (oil == 0)
                        {
                            onEmpty();
                        }
                    }
                }
                """,
                """
                The shape of steps 5, 6 and 8, smaller. The lantern has a multicast Log, which prints each line and keeps it in a list of notes, and a callback, onEmpty, which it calls once, when the oil runs out.

                Run it and type `light`, `light`, `light`, `notes` and `done`. After each `Command?`, it prints `The lantern burns. Oil left: 1.`, then `The lantern burns. Oil left: 0.` and `The lantern sputters out of oil.`, then `Nothing happens.`, then `Notes so far: 3`.

                **Try this:** add a command `read`, which prints every note, numbered from 1.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Func<int, int>? stance = null;
                int damage = 8;
                damage = stance?.Invoke(damage) ?? damage;
                Console.WriteLine(damage);
                """,
                "What does this print?",
                ["8", "0", "Nothing: an empty line", "It stops with a NullReferenceException"],
                0,
                "With no stance, ?.Invoke calls nothing and gives back null, so ?? keeps the damage as it was."),
            new PredictQuestion(
                """
                Purse purse = new(3);
                List<int> prices = [1, 4, 2, 6];
                Console.WriteLine(prices.FindAll(purse.CanAfford).Count);

                purse.Gold = 5;
                Console.WriteLine(prices.FindAll(purse.CanAfford).Count);

                class Purse(int gold)
                {
                    public int Gold { get; set; } = gold;

                    public bool CanAfford(int price) => price <= Gold;
                }
                """,
                "What does this print?",
                ["2, then 3", "2, then 2", "3, then 3", "4, then 4"],
                0,
                "purse.CanAfford is a predicate that remembers the purse, so it checks against the gold the purse holds at the moment it's asked."),
            new PredictQuestion(
                """
                List<string> journal = [];
                Action<string> log = Console.WriteLine;
                log += journal.Add;

                log("Strike deals 4.");
                log("Lunge deals 8.");
                Console.WriteLine(journal.Count);
                """,
                "What does this print?",
                ["Strike deals 4., Lunge deals 8. and 2, on three lines", "Strike deals 4., Lunge deals 8. and 0, on three lines", "Only 2", "Each line twice, then 2"],
                0,
                "log holds two methods: WriteLine prints each line, and journal.Add keeps it. Each call runs both, so two lines are printed and two are kept."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.5.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the abilities",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// Abilities as delegates` and has:

                    - a record `Ability(string Name, int Cost, Func<int, int> Damage)`;
                    - three methods that take a power and give back damage: `Strike` (the power), `Lunge` (power × 2) and `Flurry` (power × 3);
                    - `known`, a `List<Ability>` of Strike (cost 0), Lunge (cost 3) and Flurry (cost 5), in that order, each made with its method as a method group;
                    - a method `Names` that takes a `List<Ability>` and gives back their names joined with commas, or `nothing` when there are none.

                    Test it with these lines:

                    ```
                    Console.WriteLine($"Abilities: {Names(known)}");
                    Console.WriteLine($"{known[1].Name} costs {known[1].Cost} focus and deals {known[1].Damage(4)} damage.");
                    Console.WriteLine($"Nothing: {Names([])}");
                    ```

                    ```text
                    Abilities: Strike, Lunge, Flurry
                    Lunge costs 3 focus and deals 8 damage.
                    Nothing: nothing
                    ```
                    """,
                ExpectedOutput = "Abilities: Strike, Lunge, Flurry\nLunge costs 3 focus and deals 8 damage.\nNothing: nothing",
                MustContain = ["// Abilities as delegates", "record Ability(string Name, int Cost, Func<int, int> Damage)", "new Ability(\"Strike\", 0, Strike)", "string Names(List<Ability>"],
                MustNotContain = ["Abilities: Strike", "Nothing: nothing", "new Func<"],
                Hint = "Each ability is made with its effect's name, without brackets: new Ability(\"Lunge\", 3, Lunge). known[1].Damage(4) calls Lunge through the record. Names collects the names in a List<string>; if its Count is 0, give back \"nothing\".",
                Solution = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    Console.WriteLine($"Abilities: {Names(known)}");
                    Console.WriteLine($"{known[1].Name} costs {known[1].Cost} focus and deals {known[1].Damage(4)} damage.");
                    Console.WriteLine($"Nothing: {Names([])}");

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);
                    """,
            },
            new Exercise
            {
                Id = "3.5.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the duel",
                Prompt = """
                    Add a class after the record:

                    ```
                    class Duel(int dummyHealth, int focus)
                    ```

                    It has two properties with private set accessors, `DummyHealth` and `Focus`, set from those parameters, and a predicate `public bool CanAfford(Ability ability)`, which is true when the ability costs no more than the focus. Replace the test lines with these, which hand each duel's CanAfford to FindAll as a method group:

                    ```
                    Duel fresh = new(30, 5);
                    Duel tired = new(30, 2);
                    Console.WriteLine($"With {fresh.Focus} focus: {Names(known.FindAll(fresh.CanAfford))}");
                    Console.WriteLine($"With {tired.Focus} focus: {Names(known.FindAll(tired.CanAfford))}");
                    ```

                    It should print:

                    ```text
                    With 5 focus: Strike, Lunge, Flurry
                    With 2 focus: Strike
                    ```
                    """,
                StarterCode = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    Console.WriteLine($"Abilities: {Names(known)}");
                    Console.WriteLine($"{known[1].Name} costs {known[1].Cost} focus and deals {known[1].Damage(4)} damage.");
                    Console.WriteLine($"Nothing: {Names([])}");

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);
                    """,
                ExpectedOutput = "With 5 focus: Strike, Lunge, Flurry\nWith 2 focus: Strike",
                MustContain = ["class Duel(int dummyHealth, int focus)", "public bool CanAfford(Ability ability)", "known.FindAll(fresh.CanAfford)", "known.FindAll(tired.CanAfford)"],
                MustNotContain = ["With 5 focus: Strike", "Strike, Lunge, Flurry"],
                Hint = "public int Focus { get; private set; } = focus;. CanAfford compares ability.Cost with Focus. fresh.CanAfford is a method group that remembers the fresh duel, so FindAll checks each ability against its focus.",
                Solution = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    Duel fresh = new(30, 5);
                    Duel tired = new(30, 2);
                    Console.WriteLine($"With {fresh.Focus} focus: {Names(known.FindAll(fresh.CanAfford))}");
                    Console.WriteLine($"With {tired.Focus} focus: {Names(known.FindAll(tired.CanAfford))}");

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus)
                    {
                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: using an ability",
                Prompt = """
                    Give Duel a `private const int Power = 4;`, a property `public Action<string>? Log { get; set; }`, and a method `public void Use(Ability ability)`:

                    - if the hero can't afford the ability, it logs `Not enough focus for NAME.` and stops;
                    - otherwise it takes the cost from Focus, works out the damage by calling the ability's Damage with Power, takes the damage from DummyHealth, never going below 0, and logs `NAME deals D. Dummy: H. Focus: F.`.

                    Every line goes through `Log?.Invoke(...)`, so a duel with no log stays quiet. Replace the test lines with these:

                    ```
                    Duel duel = new(30, 4);
                    duel.Log = Console.WriteLine;
                    duel.Use(known[1]);
                    duel.Use(known[1]);
                    duel.Use(known[0]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    ```

                    It should print:

                    ```text
                    Lunge deals 8. Dummy: 22. Focus: 1.
                    Not enough focus for Lunge.
                    Strike deals 4. Dummy: 18. Focus: 1.
                    Ready: Strike
                    ```
                    """,
                StarterCode = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    Duel fresh = new(30, 5);
                    Duel tired = new(30, 2);
                    Console.WriteLine($"With {fresh.Focus} focus: {Names(known.FindAll(fresh.CanAfford))}");
                    Console.WriteLine($"With {tired.Focus} focus: {Names(known.FindAll(tired.CanAfford))}");

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus)
                    {
                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;
                    }
                    """,
                ExpectedOutput = "Lunge deals 8. Dummy: 22. Focus: 1.\nNot enough focus for Lunge.\nStrike deals 4. Dummy: 18. Focus: 1.\nReady: Strike",
                MustContain = ["public Action<string>? Log { get; set; }", "public void Use(Ability ability)", "ability.Damage(Power)", "Log?.Invoke(", "duel.Log = Console.WriteLine;"],
                MustNotContain = ["Lunge deals 8", "Not enough focus for Lunge"],
                Hint = "Use starts with if (!CanAfford(ability)) and a return. Math.Max(0, DummyHealth - damage) keeps the health at 0 or above. duel.Log = Console.WriteLine; gives the log a method that prints.",
                Solution = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    Duel duel = new(30, 4);
                    duel.Log = Console.WriteLine;
                    duel.Use(known[1]);
                    duel.Use(known[1]);
                    duel.Use(known[0]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: stances",
                Prompt = """
                    Add the stances: two methods, `Reckless`, which doubles the damage, and `Precise`, which adds 3, and a property on Duel, `public Func<int, int>? Stance { get; set; }`. In Use, straight after the damage is worked out, let the stance change it, or leave it as it is when there's no stance. Replace the test lines with these:

                    ```
                    Duel duel = new(40, 10);
                    duel.Log = Console.WriteLine;
                    duel.Use(known[0]);
                    duel.Stance = Reckless;
                    duel.Use(known[0]);
                    duel.Stance = Precise;
                    duel.Use(known[0]);
                    duel.Stance = null;
                    duel.Use(known[0]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    ```

                    It should print:

                    ```text
                    Strike deals 4. Dummy: 36. Focus: 10.
                    Strike deals 8. Dummy: 28. Focus: 10.
                    Strike deals 7. Dummy: 21. Focus: 10.
                    Strike deals 4. Dummy: 17. Focus: 10.
                    Ready: Strike, Lunge, Flurry
                    ```
                    """,
                StarterCode = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    Duel duel = new(30, 4);
                    duel.Log = Console.WriteLine;
                    duel.Use(known[1]);
                    duel.Use(known[1]);
                    duel.Use(known[0]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                        }
                    }
                    """,
                ExpectedOutput = "Strike deals 4. Dummy: 36. Focus: 10.\nStrike deals 8. Dummy: 28. Focus: 10.\nStrike deals 7. Dummy: 21. Focus: 10.\nStrike deals 4. Dummy: 17. Focus: 10.\nReady: Strike, Lunge, Flurry",
                MustContain = ["public Func<int, int>? Stance { get; set; }", "Stance?.Invoke(damage) ?? damage", "int Reckless(int", "int Precise(int"],
                MustNotContain = ["Strike deals 8", "Dummy: 36"],
                Hint = "damage = Stance?.Invoke(damage) ?? damage; calls the stance if there is one, and keeps the damage as it was if there isn't. Setting Stance to null empties it again.",
                Solution = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    Duel duel = new(40, 10);
                    duel.Log = Console.WriteLine;
                    duel.Use(known[0]);
                    duel.Stance = Reckless;
                    duel.Use(known[0]);
                    duel.Stance = Precise;
                    duel.Use(known[0]);
                    duel.Stance = null;
                    duel.Use(known[0]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    int Reckless(int damage) => damage * 2;
                    int Precise(int damage) => damage + 3;

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Func<int, int>? Stance { get; set; }
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            damage = Stance?.Invoke(damage) ?? damage;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the journal",
                Prompt = """
                    Every log line should be printed and also kept in a journal. Add a method `void ShowJournal(List<string> lines)`, which prints `The journal is empty.` when there are no lines, and otherwise `Journal:` and each line, numbered from 1. Then replace the test lines with these, which give the log two methods: Console.WriteLine and the journal's own Add.

                    ```
                    List<string> journal = [];
                    Duel duel = new(30, 4);
                    duel.Log += Console.WriteLine;
                    duel.Log += journal.Add;

                    ShowJournal(journal);
                    duel.Stance = Reckless;
                    duel.Use(known[1]);
                    duel.Stance = Precise;
                    duel.Use(known[2]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    ShowJournal(journal);
                    ```

                    It should print:

                    ```text
                    The journal is empty.
                    Lunge deals 16. Dummy: 14. Focus: 1.
                    Not enough focus for Flurry.
                    Ready: Strike
                    Journal:
                    1. Lunge deals 16. Dummy: 14. Focus: 1.
                    2. Not enough focus for Flurry.
                    ```
                    """,
                StarterCode = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    Duel duel = new(40, 10);
                    duel.Log = Console.WriteLine;
                    duel.Use(known[0]);
                    duel.Stance = Reckless;
                    duel.Use(known[0]);
                    duel.Stance = Precise;
                    duel.Use(known[0]);
                    duel.Stance = null;
                    duel.Use(known[0]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    int Reckless(int damage) => damage * 2;
                    int Precise(int damage) => damage + 3;

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Func<int, int>? Stance { get; set; }
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            damage = Stance?.Invoke(damage) ?? damage;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                        }
                    }
                    """,
                ExpectedOutput = "The journal is empty.\nLunge deals 16. Dummy: 14. Focus: 1.\nNot enough focus for Flurry.\nReady: Strike\nJournal:\n1. Lunge deals 16. Dummy: 14. Focus: 1.\n2. Not enough focus for Flurry.",
                MustContain = ["duel.Log += Console.WriteLine;", "duel.Log += journal.Add;", "void ShowJournal(List<string> lines)"],
                MustNotContain = ["Lunge deals 16", "1. Lunge"],
                Hint = "+= on the nullable Log adds each method in turn, so every Log?.Invoke now calls both. ShowJournal is like the journal of lesson 3.4.9: a for loop that prints i + 1 and the line.",
                Solution = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    List<string> journal = [];
                    Duel duel = new(30, 4);
                    duel.Log += Console.WriteLine;
                    duel.Log += journal.Add;

                    ShowJournal(journal);
                    duel.Stance = Reckless;
                    duel.Use(known[1]);
                    duel.Stance = Precise;
                    duel.Use(known[2]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    ShowJournal(journal);

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    int Reckless(int damage) => damage * 2;
                    int Precise(int damage) => damage + 3;

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowJournal(List<string> lines)
                    {
                        if (lines.Count == 0)
                        {
                            Console.WriteLine("The journal is empty.");
                            return;
                        }

                        Console.WriteLine("Journal:");
                        for (int i = 0; i < lines.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {lines[i]}");
                        }
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Func<int, int>? Stance { get; set; }
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            damage = Stance?.Invoke(damage) ?? damage;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: victory",
                Prompt = """
                    When the dummy falls, the duel should call back. Give Duel a third parameter, `Action onDefeated`, and add a method `Victory` that prints `The dummy falls apart! Training complete.`. In Use:

                    - first, if DummyHealth is already 0, log `The dummy is already in pieces.` and stop;
                    - at the end, if the hit took DummyHealth to 0, call onDefeated.

                    Replace the test lines with these:

                    ```
                    List<string> journal = [];
                    Duel duel = new(10, 6, Victory);
                    duel.Log += Console.WriteLine;
                    duel.Log += journal.Add;

                    duel.Stance = Precise;
                    duel.Use(known[1]);
                    duel.Stance = Reckless;
                    duel.Use(known[0]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    ShowJournal(journal);
                    ```

                    It should print:

                    ```text
                    Lunge deals 11. Dummy: 0. Focus: 3.
                    The dummy falls apart! Training complete.
                    The dummy is already in pieces.
                    Ready: Strike, Lunge
                    Journal:
                    1. Lunge deals 11. Dummy: 0. Focus: 3.
                    2. The dummy is already in pieces.
                    ```
                    """,
                StarterCode = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    List<string> journal = [];
                    Duel duel = new(30, 4);
                    duel.Log += Console.WriteLine;
                    duel.Log += journal.Add;

                    ShowJournal(journal);
                    duel.Stance = Reckless;
                    duel.Use(known[1]);
                    duel.Stance = Precise;
                    duel.Use(known[2]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    ShowJournal(journal);

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    int Reckless(int damage) => damage * 2;
                    int Precise(int damage) => damage + 3;

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowJournal(List<string> lines)
                    {
                        if (lines.Count == 0)
                        {
                            Console.WriteLine("The journal is empty.");
                            return;
                        }

                        Console.WriteLine("Journal:");
                        for (int i = 0; i < lines.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {lines[i]}");
                        }
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Func<int, int>? Stance { get; set; }
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            damage = Stance?.Invoke(damage) ?? damage;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                        }
                    }
                    """,
                ExpectedOutput = "Lunge deals 11. Dummy: 0. Focus: 3.\nThe dummy falls apart! Training complete.\nThe dummy is already in pieces.\nReady: Strike, Lunge\nJournal:\n1. Lunge deals 11. Dummy: 0. Focus: 3.\n2. The dummy is already in pieces.",
                MustContain = ["class Duel(int dummyHealth, int focus, Action onDefeated)", "onDefeated();", "new(10, 6, Victory)", "void Victory()"],
                MustNotContain = ["Lunge deals 11", "Ready: Strike, Lunge"],
                Hint = "The callback is a primary constructor parameter, so Use can call it. The victory line is printed by Victory itself, not logged, so it isn't in the journal.",
                Solution = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    List<string> journal = [];
                    Duel duel = new(10, 6, Victory);
                    duel.Log += Console.WriteLine;
                    duel.Log += journal.Add;

                    duel.Stance = Precise;
                    duel.Use(known[1]);
                    duel.Stance = Reckless;
                    duel.Use(known[0]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    ShowJournal(journal);

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    int Reckless(int damage) => damage * 2;
                    int Precise(int damage) => damage + 3;

                    void Victory() => Console.WriteLine("The dummy falls apart! Training complete.");

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowJournal(List<string> lines)
                    {
                        if (lines.Count == 0)
                        {
                            Console.WriteLine("The journal is empty.");
                            return;
                        }

                        Console.WriteLine("Journal:");
                        for (int i = 0; i < lines.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {lines[i]}");
                        }
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus, Action onDefeated)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Func<int, int>? Stance { get; set; }
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (DummyHealth == 0)
                            {
                                Log?.Invoke("The dummy is already in pieces.");
                                return;
                            }

                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            damage = Stance?.Invoke(damage) ?? damage;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                            if (DummyHealth == 0)
                            {
                                onDefeated();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: resting",
                Prompt = """
                    Add a method to Duel, `public void Rest()`, which gives back 2 focus and logs `You catch your breath. Focus: F.`. Replace the test lines with these:

                    ```
                    List<string> journal = [];
                    Duel duel = new(30, 1, Victory);
                    duel.Log += Console.WriteLine;
                    duel.Log += journal.Add;

                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    duel.Rest();
                    duel.Rest();
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    duel.Stance = Reckless;
                    duel.Use(known[2]);
                    duel.Stance = Precise;
                    duel.Use(known[0]);
                    ShowJournal(journal);
                    ```

                    It should print:

                    ```text
                    Ready: Strike
                    You catch your breath. Focus: 3.
                    You catch your breath. Focus: 5.
                    Ready: Strike, Lunge, Flurry
                    Flurry deals 24. Dummy: 6. Focus: 0.
                    Strike deals 7. Dummy: 0. Focus: 0.
                    The dummy falls apart! Training complete.
                    Journal:
                    1. You catch your breath. Focus: 3.
                    2. You catch your breath. Focus: 5.
                    3. Flurry deals 24. Dummy: 6. Focus: 0.
                    4. Strike deals 7. Dummy: 0. Focus: 0.
                    ```
                    """,
                StarterCode = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    List<string> journal = [];
                    Duel duel = new(10, 6, Victory);
                    duel.Log += Console.WriteLine;
                    duel.Log += journal.Add;

                    duel.Stance = Precise;
                    duel.Use(known[1]);
                    duel.Stance = Reckless;
                    duel.Use(known[0]);
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    ShowJournal(journal);

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    int Reckless(int damage) => damage * 2;
                    int Precise(int damage) => damage + 3;

                    void Victory() => Console.WriteLine("The dummy falls apart! Training complete.");

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowJournal(List<string> lines)
                    {
                        if (lines.Count == 0)
                        {
                            Console.WriteLine("The journal is empty.");
                            return;
                        }

                        Console.WriteLine("Journal:");
                        for (int i = 0; i < lines.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {lines[i]}");
                        }
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus, Action onDefeated)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Func<int, int>? Stance { get; set; }
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (DummyHealth == 0)
                            {
                                Log?.Invoke("The dummy is already in pieces.");
                                return;
                            }

                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            damage = Stance?.Invoke(damage) ?? damage;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                            if (DummyHealth == 0)
                            {
                                onDefeated();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ready: Strike\nYou catch your breath. Focus: 3.\nYou catch your breath. Focus: 5.\nReady: Strike, Lunge, Flurry\nFlurry deals 24. Dummy: 6. Focus: 0.\nStrike deals 7. Dummy: 0. Focus: 0.\nThe dummy falls apart! Training complete.\nJournal:\n1. You catch your breath. Focus: 3.\n2. You catch your breath. Focus: 5.\n3. Flurry deals 24. Dummy: 6. Focus: 0.\n4. Strike deals 7. Dummy: 0. Focus: 0.",
                MustContain = ["public void Rest()", "duel.Rest();"],
                MustNotContain = ["You catch your breath. Focus: 3", "Flurry deals 24"],
                Hint = "Rest changes Focus inside the class, which its private set accessor allows, then logs. The second Ready line shows that duel.CanAfford checks the focus as it is now.",
                Solution = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    List<string> journal = [];
                    Duel duel = new(30, 1, Victory);
                    duel.Log += Console.WriteLine;
                    duel.Log += journal.Add;

                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    duel.Rest();
                    duel.Rest();
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    duel.Stance = Reckless;
                    duel.Use(known[2]);
                    duel.Stance = Precise;
                    duel.Use(known[0]);
                    ShowJournal(journal);

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    int Reckless(int damage) => damage * 2;
                    int Precise(int damage) => damage + 3;

                    void Victory() => Console.WriteLine("The dummy falls apart! Training complete.");

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowJournal(List<string> lines)
                    {
                        if (lines.Count == 0)
                        {
                            Console.WriteLine("The journal is empty.");
                            return;
                        }

                        Console.WriteLine("Journal:");
                        for (int i = 0; i < lines.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {lines[i]}");
                        }
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus, Action onDefeated)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Func<int, int>? Stance { get; set; }
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (DummyHealth == 0)
                            {
                                Log?.Invoke("The dummy is already in pieces.");
                                return;
                            }

                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            damage = Stance?.Invoke(damage) ?? damage;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                            if (DummyHealth == 0)
                            {
                                onDefeated();
                            }
                        }

                        public void Rest()
                        {
                            Focus += 2;
                            Log?.Invoke($"You catch your breath. Focus: {Focus}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.5.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the player's commands",
                Prompt = """
                    Replace the test lines with the player's commands. Make the journal and a duel with 30 health, 4 focus and Victory, and give its log the same two methods. Add a method `void ShowAbilities(List<Ability> abilities)` that prints each one as `N. NAME (COST focus)`, numbered from 1. Then, in a loop, print `Command?` and read a line, `done` if there's none:

                    - `done` leaves the loop;
                    - `list` shows the abilities;
                    - `ready` prints `Ready: ` and the names of the abilities the hero can afford;
                    - `use N`, where N is a number, uses ability N, or prints `No ability in slot N.` when there isn't one;
                    - `rest` rests;
                    - `reckless` and `precise` set the stance and print `You fight recklessly.` or `You fight precisely.`;
                    - `calm` empties the stance and prints `You calm down.`;
                    - `journal` shows the journal;
                    - anything else prints `Try list, ready, use N, rest, reckless, precise, calm, journal or done.`

                    After the loop, print `You leave the yard. The journal has N lines.`. With the player typing `list`, `ready`, `use 3`, `use 2`, `ready`, `reckless`, `use 1`, `rest`, `rest`, `precise`, `use 2`, `journal`, `calm`, `use 1`, `use 1`, `use 4`, `dance` and `done`, it prints:

                    ```text
                    Command?
                    1. Strike (0 focus)
                    2. Lunge (3 focus)
                    3. Flurry (5 focus)
                    Command?
                    Ready: Strike, Lunge
                    Command?
                    Not enough focus for Flurry.
                    Command?
                    Lunge deals 8. Dummy: 22. Focus: 1.
                    Command?
                    Ready: Strike
                    Command?
                    You fight recklessly.
                    Command?
                    Strike deals 8. Dummy: 14. Focus: 1.
                    Command?
                    You catch your breath. Focus: 3.
                    Command?
                    You catch your breath. Focus: 5.
                    Command?
                    You fight precisely.
                    Command?
                    Lunge deals 11. Dummy: 3. Focus: 2.
                    Command?
                    Journal:
                    1. Not enough focus for Flurry.
                    2. Lunge deals 8. Dummy: 22. Focus: 1.
                    3. Strike deals 8. Dummy: 14. Focus: 1.
                    4. You catch your breath. Focus: 3.
                    5. You catch your breath. Focus: 5.
                    6. Lunge deals 11. Dummy: 3. Focus: 2.
                    Command?
                    You calm down.
                    Command?
                    Strike deals 4. Dummy: 0. Focus: 2.
                    The dummy falls apart! Training complete.
                    Command?
                    The dummy is already in pieces.
                    Command?
                    No ability in slot 4.
                    Command?
                    Try list, ready, use N, rest, reckless, precise, calm, journal or done.
                    Command?
                    You leave the yard. The journal has 8 lines.
                    ```
                    """,
                StarterCode = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    List<string> journal = [];
                    Duel duel = new(30, 1, Victory);
                    duel.Log += Console.WriteLine;
                    duel.Log += journal.Add;

                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    duel.Rest();
                    duel.Rest();
                    Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                    duel.Stance = Reckless;
                    duel.Use(known[2]);
                    duel.Stance = Precise;
                    duel.Use(known[0]);
                    ShowJournal(journal);

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    int Reckless(int damage) => damage * 2;
                    int Precise(int damage) => damage + 3;

                    void Victory() => Console.WriteLine("The dummy falls apart! Training complete.");

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowJournal(List<string> lines)
                    {
                        if (lines.Count == 0)
                        {
                            Console.WriteLine("The journal is empty.");
                            return;
                        }

                        Console.WriteLine("Journal:");
                        for (int i = 0; i < lines.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {lines[i]}");
                        }
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus, Action onDefeated)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Func<int, int>? Stance { get; set; }
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (DummyHealth == 0)
                            {
                                Log?.Invoke("The dummy is already in pieces.");
                                return;
                            }

                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            damage = Stance?.Invoke(damage) ?? damage;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                            if (DummyHealth == 0)
                            {
                                onDefeated();
                            }
                        }

                        public void Rest()
                        {
                            Focus += 2;
                            Log?.Invoke($"You catch your breath. Focus: {Focus}.");
                        }
                    }
                    """,
                ExpectedOutput = "Command?\n1. Strike (0 focus)\n2. Lunge (3 focus)\n3. Flurry (5 focus)\nCommand?\nReady: Strike, Lunge\nCommand?\nNot enough focus for Flurry.\nCommand?\nLunge deals 8. Dummy: 22. Focus: 1.\nCommand?\nReady: Strike\nCommand?\nYou fight recklessly.\nCommand?\nStrike deals 8. Dummy: 14. Focus: 1.\nCommand?\nYou catch your breath. Focus: 3.\nCommand?\nYou catch your breath. Focus: 5.\nCommand?\nYou fight precisely.\nCommand?\nLunge deals 11. Dummy: 3. Focus: 2.\nCommand?\nJournal:\n1. Not enough focus for Flurry.\n2. Lunge deals 8. Dummy: 22. Focus: 1.\n3. Strike deals 8. Dummy: 14. Focus: 1.\n4. You catch your breath. Focus: 3.\n5. You catch your breath. Focus: 5.\n6. Lunge deals 11. Dummy: 3. Focus: 2.\nCommand?\nYou calm down.\nCommand?\nStrike deals 4. Dummy: 0. Focus: 2.\nThe dummy falls apart! Training complete.\nCommand?\nThe dummy is already in pieces.\nCommand?\nNo ability in slot 4.\nCommand?\nTry list, ready, use N, rest, reckless, precise, calm, journal or done.\nCommand?\nYou leave the yard. The journal has 8 lines.",
                Input = ["list", "ready", "use 3", "use 2", "ready", "reckless", "use 1", "rest", "rest", "precise", "use 2", "journal", "calm", "use 1", "use 1", "use 4", "dance", "done"],
                MustContain = ["while (true)", "Console.ReadLine()", "void ShowAbilities(List<Ability> abilities)", "known.FindAll(duel.CanAfford)", "duel.Stance = null;", "ShowJournal(journal)"],
                MustNotContain = ["1. Strike (0 focus)", "Ready: Strike, Lunge", "No ability in slot 4"],
                Hint = "Each command is one branch of an if and else if chain, calling what steps 1 to 7 built. For use, check command.StartsWith(\"use \") && int.TryParse(command.Substring(4), out int slot) in one condition; inside, check the slot is from 1 to known.Count before using known[slot - 1].",
                Solution = """
                    // Abilities as delegates

                    List<Ability> known = [new Ability("Strike", 0, Strike), new Ability("Lunge", 3, Lunge), new Ability("Flurry", 5, Flurry)];

                    List<string> journal = [];
                    Duel duel = new(30, 4, Victory);
                    duel.Log += Console.WriteLine;
                    duel.Log += journal.Add;

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "done";
                        if (command == "done")
                        {
                            break;
                        }

                        if (command == "list")
                        {
                            ShowAbilities(known);
                        }
                        else if (command == "ready")
                        {
                            Console.WriteLine($"Ready: {Names(known.FindAll(duel.CanAfford))}");
                        }
                        else if (command.StartsWith("use ") && int.TryParse(command.Substring(4), out int slot))
                        {
                            if (slot >= 1 && slot <= known.Count)
                            {
                                duel.Use(known[slot - 1]);
                            }
                            else
                            {
                                Console.WriteLine($"No ability in slot {slot}.");
                            }
                        }
                        else if (command == "rest")
                        {
                            duel.Rest();
                        }
                        else if (command == "reckless")
                        {
                            duel.Stance = Reckless;
                            Console.WriteLine("You fight recklessly.");
                        }
                        else if (command == "precise")
                        {
                            duel.Stance = Precise;
                            Console.WriteLine("You fight precisely.");
                        }
                        else if (command == "calm")
                        {
                            duel.Stance = null;
                            Console.WriteLine("You calm down.");
                        }
                        else if (command == "journal")
                        {
                            ShowJournal(journal);
                        }
                        else
                        {
                            Console.WriteLine("Try list, ready, use N, rest, reckless, precise, calm, journal or done.");
                        }
                    }

                    Console.WriteLine($"You leave the yard. The journal has {journal.Count} lines.");

                    int Strike(int power) => power;
                    int Lunge(int power) => power * 2;
                    int Flurry(int power) => power * 3;

                    int Reckless(int damage) => damage * 2;
                    int Precise(int damage) => damage + 3;

                    void Victory() => Console.WriteLine("The dummy falls apart! Training complete.");

                    void ShowAbilities(List<Ability> abilities)
                    {
                        for (int i = 0; i < abilities.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {abilities[i].Name} ({abilities[i].Cost} focus)");
                        }
                    }

                    string Names(List<Ability> abilities)
                    {
                        List<string> names = [];
                        foreach (Ability ability in abilities)
                        {
                            names.Add(ability.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowJournal(List<string> lines)
                    {
                        if (lines.Count == 0)
                        {
                            Console.WriteLine("The journal is empty.");
                            return;
                        }

                        Console.WriteLine("Journal:");
                        for (int i = 0; i < lines.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {lines[i]}");
                        }
                    }

                    record Ability(string Name, int Cost, Func<int, int> Damage);

                    class Duel(int dummyHealth, int focus, Action onDefeated)
                    {
                        private const int Power = 4;

                        public int DummyHealth { get; private set; } = dummyHealth;
                        public int Focus { get; private set; } = focus;
                        public Func<int, int>? Stance { get; set; }
                        public Action<string>? Log { get; set; }

                        public bool CanAfford(Ability ability) => ability.Cost <= Focus;

                        public void Use(Ability ability)
                        {
                            if (DummyHealth == 0)
                            {
                                Log?.Invoke("The dummy is already in pieces.");
                                return;
                            }

                            if (!CanAfford(ability))
                            {
                                Log?.Invoke($"Not enough focus for {ability.Name}.");
                                return;
                            }

                            Focus -= ability.Cost;
                            int damage = ability.Damage(Power);
                            damage = Stance?.Invoke(damage) ?? damage;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Log?.Invoke($"{ability.Name} deals {damage}. Dummy: {DummyHealth}. Focus: {Focus}.");
                            if (DummyHealth == 0)
                            {
                                onDefeated();
                            }
                        }

                        public void Rest()
                        {
                            Focus += 2;
                            Log?.Invoke($"You catch your breath. Focus: {Focus}.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.5.9.d1",
                Prompt = """
                    With no stance, a hit should deal its damage unchanged, so this program should print `Deals 4. Dummy: 26.` and then, with the stance that doubles, `Deals 8. Dummy: 18.`. Instead the first hit deals 0. Fix the line that applies the stance.
                    """,
                BrokenCode = """
                    Duel duel = new(30);
                    duel.Use(4);
                    duel.Stance = Twice;
                    duel.Use(4);

                    int Twice(int damage) => damage * 2;

                    class Duel(int dummyHealth)
                    {
                        public int DummyHealth { get; private set; } = dummyHealth;
                        public Func<int, int>? Stance { get; set; }

                        public void Use(int damage)
                        {
                            damage = Stance?.Invoke(damage) ?? 0;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Console.WriteLine($"Deals {damage}. Dummy: {DummyHealth}.");
                        }
                    }
                    """,
                ExpectedOutput = "Deals 4. Dummy: 26.\nDeals 8. Dummy: 18.",
                Hint = "When Stance is null, ?.Invoke gives back null, and ?? decides what to use instead. What should the damage be when there's no stance?",
                Solution = """
                    Duel duel = new(30);
                    duel.Use(4);
                    duel.Stance = Twice;
                    duel.Use(4);

                    int Twice(int damage) => damage * 2;

                    class Duel(int dummyHealth)
                    {
                        public int DummyHealth { get; private set; } = dummyHealth;
                        public Func<int, int>? Stance { get; set; }

                        public void Use(int damage)
                        {
                            damage = Stance?.Invoke(damage) ?? damage;
                            DummyHealth = Math.Max(0, DummyHealth - damage);
                            Console.WriteLine($"Deals {damage}. Dummy: {DummyHealth}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is CanAfford a method of Duel, rather than a method at the bottom of the file?",
                null,
                ["A predicate gets only the ability; as an instance method, duel.CanAfford can also see the duel's focus", "Because FindAll only takes methods of classes", "Because methods at the bottom of the file can't give back a bool", "So that it can change the focus"],
                0,
                "The method group duel.CanAfford remembers the duel, so each check uses the focus the hero has right now."),
            new QuizQuestion(
                "How does the journal get every log line, without Duel knowing about it?",
                null,
                ["Log is a multicast delegate holding Console.WriteLine and journal.Add, so each line goes to both", "Duel adds each line to the journal itself", "ShowJournal reads the console", "The journal is a field of Duel"],
                0,
                "Duel only calls Log?.Invoke. Who's listening is decided outside, with +=."),
            new QuizQuestion(
                "What does damage = Stance?.Invoke(damage) ?? damage; do when there's no stance?",
                null,
                ["Leaves the damage as it was", "Sets the damage to 0", "Stops with a NullReferenceException", "Doubles the damage"],
                0,
                "?.Invoke gives back null when Stance is null, and ?? falls back to the damage itself."),
            new QuizQuestion(
                "Why is the victory handled by a callback, onDefeated, handed to the duel?",
                null,
                ["The duel knows when the dummy falls, but what should happen then is up to whoever made the duel", "Because a class can't call Console.WriteLine", "So that the dummy can never be hit again", "Because Use can't have an if"],
                0,
                "The duel decides when; the code that made it decides what. A different game could hand it a different method."),
        ],
        RecapCards =
        [
            new RecapCard("3.5.9.c1", "How did each ability carry its effect?", "As a Func<int, int> in the Ability record, given as a method group when the ability was made, and called with ability.Damage(Power)."),
            new RecapCard("3.5.9.c2", "How did the duel apply a stance that might not be there?", "damage = Stance?.Invoke(damage) ?? damage;. With no stance, the damage stays as it was."),
            new RecapCard("3.5.9.c3", "How did one log reach both the screen and the journal?", "Log was a multicast Action<string>?, with Console.WriteLine and journal.Add added to it with +=."),
        ],
    };
}
